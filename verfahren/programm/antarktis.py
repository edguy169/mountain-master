"""Antarktis: Auf dem Festland gibt es im Gletscherarchiv (RGI) keine Umrisse, dort ist alles Eis, was kein Fels ist. Südlich von 82,5 Grad gibt es kein Satellitenbild (Sentinel-2).
Schalter eis_antarktis (setzt neu.py südlich von 60 Grad): true oder {fels_ab_grad: 58, hell: .42}
  eis()          Eis = alles außer Fels. Fels ist, was OpenStreetMap als bare_rock führt (stammt aus der amtlichen Karte der Antarktis) und im Bild nicht weiß ist, was im Bild dunkel und nicht bläulich ist, und was zu steil für Schnee ist
  bild_ersatz()  ohne Satellitenbild: Schnee und Fels aus denselben Umrissen und der Steilheit gemalt, steht so in den Quellen der Karte"""
import os,json,math,numpy as np
from scipy import ndimage as ndi
def fels_osm(B,epsg,ziel,form):
    """Felsflächen aus OpenStreetMap als Raster"""
    import daten as d,xml.etree.ElementTree as E
    from pyproj import Transformer
    from rasterio.features import rasterize
    T=Transformer.from_crs(4326,epsg,always_xy=True);N={};W={};R={};n=max(1,math.ceil(max((B[2]-B[0])/.25,(B[3]-B[1])/.8)))
    def kachel(b,tiefe=0):
        r=d.requests.get('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%b),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=120)
        if r.status_code!=200:
            if tiefe<3:
                mx,my=(b[0]+b[2])/2,(b[1]+b[3])/2
                for q in((b[0],b[1],mx,my),(mx,b[1],b[2],my),(b[0],my,mx,b[3]),(mx,my,b[2],b[3])):kachel(q,tiefe+1)
            return
        X=E.fromstring(r.content);N.update({q.get('id'):(float(q.get('lon')),float(q.get('lat'))) for q in X.findall('node')})
        for w in X.findall('way'):W[w.get('id')]=([q.get('ref') for q in w.findall('nd')],{t.get('k'):t.get('v') for t in w.findall('tag')})
        for q in X.findall('relation'):
            t={x.get('k'):x.get('v') for x in q.findall('tag')}
            if t.get('natural')=='bare_rock':R[q.get('id')]=[(m.get('ref'),m.get('role')) for m in q.findall('member') if m.get('type')=='way']
    for i in range(n):
        for j in range(n):kachel((B[1]+(B[3]-B[1])*i/n,B[0]+(B[2]-B[0])*j/n,B[1]+(B[3]-B[1])*(i+1)/n,B[0]+(B[2]-B[0])*(j+1)/n))
    xy=lambda l:[T.transform(*N[k]) for k in l if k in N]
    def raster(L):
        G=[dict(type='Polygon',coordinates=[p if p[0]==p[-1] else p+[p[0]]]) for p in L if len(p)>3];return rasterize(G,out_shape=form,transform=ziel,dtype='uint8')>0 if G else np.zeros(form,bool)
    def ringe(ids):      # Umrisse, die aus mehreren Wegen bestehen, zusammensetzen
        S=[list(W[k][0]) for k in ids if k in W];o=[]
        while S:
            a=S.pop()
            while a[0]!=a[-1]:
                k=next((i for i,b in enumerate(S) if a[-1] in(b[0],b[-1])),None)
                if k is None:break
                b=S.pop(k);a+=b[1:] if b[0]==a[-1] else b[::-1][1:]
            o.append(xy(a))
        return o
    f=raster([xy(l) for l,t in W.values() if t.get('natural')=='bare_rock' and len(l)>3 and l[0]==l[-1]])
    for M in R.values():f|=raster(ringe([k for k,r in M if r!='inner']))&~raster(ringe([k for k,r in M if r=='inner']))
    return f
def steil(z,res):
    zg=ndi.gaussian_filter(np.asarray(z,'f4'),max(1.,8./res));gy,gx=np.gradient(zg,res);return np.degrees(np.arctan(np.hypot(gx,gy)))
def eis(K,A,B,ziel,form):
    P=K['eis_antarktis'] if isinstance(K['eis_antarktis'],dict) else {};res=K['res'];st=steil(np.load(A+'z.npy',mmap_mode='r'),res);f=fels_osm(B,K['epsg'],ziel,form);g=st>P.get('fels_ab_grad',58);ersatz=json.load(open(A+'bild.json')).get('ersatz') if os.path.exists(A+'bild.json') else True;osm=float(f.mean())
    if not ersatz:
        b=np.load(A+'bild.npy',mmap_mode='r');kb=int(round(K.get('bild_res',res)/res));gr=lambda a:np.pad(np.kron(a,np.ones((kb,kb),a.dtype))[:form[0],:form[1]],((0,max(0,form[0]-a.shape[0]*kb)),(0,max(0,form[1]-a.shape[1]*kb))),mode='edge');h=np.asarray(b).mean(2);rot,bl=np.asarray(b[...,0]),np.asarray(b[...,2]);hell=P.get('hell',.42)
        da=h>0;dunkel=gr(da&(h<hell)&(bl<1.18*rot));weiss=gr(h>max(hell,.5));schatten=gr(da&(h>P.get('schatten',.17))&(bl>1.35*rot));f=(f&~weiss&~schatten)|(dunkel&(st>22))|(g&~weiss)      # Schnee im Schatten ist deutlich blau, Fels nicht
    else:f|=g
    meer=np.zeros(f.shape,bool)
    if not ersatz:      # Meer: tiefer als 3 m und im Bild überwiegend dunkel. Treibeis darin zählt dazu, wasser.py übernimmt es aus meer.npy
        m=ndi.binary_opening(np.asarray(np.load(A+'z.npy',mmap_mode='r'))<3,np.ones((5,5)));lab,n=ndi.label(m)
        if n:
            c=np.bincount(lab.ravel(),minlength=n+1)*res*res;du=np.bincount(lab.ravel(),weights=gr(h<.2).ravel(),minlength=n+1)*res*res;gut=(c>=2e5)&(du>.5*c);gut[0]=False;meer=gut[lab]
            if meer.any():np.save(A+'meer.npy',meer);print('Meer %.1f km²'%(meer.sum()*res*res/1e6),flush=True)
    f=ndi.binary_opening(f,np.ones((3,3)));print('Fels %.1f %% der Fläche, davon laut OpenStreetMap %.1f %%'%(100*f.mean(),100*osm),flush=True);return ~f&~meer
def bild_ersatz(K,A,B,xa,yb,h,w,res):
    from rasterio.transform import from_origin
    form=(h,w);z=np.load(A+'z.npy',mmap_mode='r');f=fels_osm(B,K['epsg'],from_origin(xa,yb,res,res),form)|(steil(z,res)>50);kb=int(round(K.get('bild_res',res)/res));f=ndi.gaussian_filter(f.astype('f4'),1.)[::kb,::kb][:int(h*res//(kb*res)),:int(w*res//(kb*res))]
    r=np.random.default_rng(int(K['nr']));m=ndi.gaussian_filter(r.normal(0,1,f.shape).astype('f4'),3);m/=m.std();s=np.array([.86,.89,.93],'f4')*(1+.015*m[...,None]);g=np.array([.24,.22,.20],'f4')*(1+.12*m[...,None]);b=(s*(1-f[...,None])+g*f[...,None]).astype('f4')
    np.save(A+'bild.npy',b);json.dump(dict(aufnahmen=[],ersatz=True,datum='kein Satellitenbild südlich von 82,5 Grad, Farben aus Felsumrissen und Steilheit'),open(A+'bild.json','w'),ensure_ascii=False);print('Kein Satellitenbild so weit im Süden, Farben gemalt',b.shape,flush=True)
