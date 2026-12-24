"""Setzt die Normalwege und Klettersteige auf das Gelände: Zwischen bekannten Punkten wird der günstigste Weg gesucht, Wege und Klettersteige aus OpenStreetMap sind dabei am billigsten, steiles Gelände ist teuer.
Wegpunkte ohne bekannte Lage kommen dorthin, wo der gefundene Weg ihre Höhe erreicht. Ergebnis steht danach als "punkte" in lage.json.   python3 wegsuche.py NN wege.json"""
import os,sys,json,numpy as np
from pyproj import Transformer
from skimage.graph import MCP_Geometric
from skimage.draw import line
H=os.path.dirname(os.path.abspath(__file__));nr=int(sys.argv[1]);A=os.path.expanduser('~/mm_arbeit/%02d/'%nr);z=np.load(A+'z.npy',mmap_mode='r');G=json.load(open(A+'gitter.json'))['ziel'];O=json.load(open(A+'osm.json'));T=Transformer.from_crs(4326,32632,always_xy=True)
def px(la,lo):x,y=T.transform(lo,la);return (G[5]-y)/G[0]-.5,(x-G[2])/G[0]-.5
def gr(i,j):lo,la=T.transform(G[2]+(j+.5)*G[0],G[5]-(i+.5)*G[0],direction='INVERSE');return round(float(la),6),round(float(lo),6)
WEG=[np.array([px(*v) for v in w['linie']]) for w in O['wege'] if w['art'] in('path','via_ferrata','track','steps','footway','service','unclassified')]
def suche(P,frei):
    p=np.array([px(*q) for q in P]);a=np.floor(p.min(0)-160).astype(int);b=np.ceil(p.max(0)+160).astype(int);Z=np.array(z[a[0]:b[0],a[1]:b[1]]);gy,gx=np.gradient(Z,5.);t=np.hypot(gx,gy);C=4+22*np.clip(t-.5,0,None)**2
    if not frei:
        for l in WEG:
            if (l.max(0)<a).any() or (l.min(0)>b).any():continue
            for u,v in zip(l[:-1],l[1:]):
                r,c=line(*np.rint(u-a).astype(int),*np.rint(v-a).astype(int));m=(r>=0)&(c>=0)&(r<Z.shape[0])&(c<Z.shape[1]);C[r[m],c[m]]=1
    out=[]
    for u,v in zip(p[:-1],p[1:]):
        u,v=np.rint(u-a).astype(int),np.rint(v-a).astype(int);M=MCP_Geometric(C);M.find_costs([tuple(u)],[tuple(v)]);W=M.traceback(tuple(v));out+=W if not out else W[1:]
    W=np.array(out);return W+a,Z[W[:,0],W[:,1]]
def main():
    E=json.load(open(sys.argv[2]));L=json.load(open(H+'/lage.json'));V={}
    import glob
    for f in glob.glob(H+'/../../../recherche/massiv_%02d/*.json'%nr):
        for r in json.load(open(f))['routen']:V[r['id']]=r['wegpunkte']
    for n,e in E.items():
        W=V[n];P=e['p'];w,h=suche([q[1:3] for q in P],e.get('frei'));s=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))*5];pos={}
        k=0
        for q in P:
            i=k+int(np.argmin(((w[k:]-np.array(px(*q[1:3])))**2).sum(1)));k=i
            if q[0] is not None:pos[q[0]]=i
        fest=sorted(pos)
        for i in range(len(W)):
            if i in pos:continue
            u=max(q for q in pos if q<i);v=min(q for q in pos if q>i and q in fest);a,b=pos[u],pos[v];zi=W[i]['z'];m=np.arange(a+1,b);d=np.abs(h[m]-zi)
            n_=v-u;soll=a+(b-a)*(i-u)/n_;pos[i]=int(m[np.argmin(d+np.abs(m-soll)*.02)])
        punkte=[(pos[i],i) for i in sorted(pos)]
        assert all(x[0]<y[0] for x,y in zip(punkte,punkte[1:])),(n,punkte)
        # Zwischenpunkte: Linie vereinfachen, höchstens 60 m Abstand vom Weg, höchstens 250 m Länge
        drin={a:i for a,i in punkte}
        def teile(a,b):
            if b-a<2:return
            u,v=w[a].astype(float),w[b].astype(float);d=v-u;ll=np.hypot(*d)+1e-9;q=w[a+1:b]-u;ab=np.abs(q[:,0]*d[1]-q[:,1]*d[0])/ll*5;hz=np.abs(h[a+1:b]-np.interp(s[a+1:b],[s[a],s[b]],[h[a],h[b]]));g=ab/e.get('eng',18)+hz/45
            if g.max()>1:k=a+1+int(np.argmax(g));drin[k]=None;teile(a,k);teile(k,b)
        for x,y in zip(punkte,punkte[1:]):teile(x[0],y[0])
        L['routen'][n]=dict(punkte=[[drin[k],*gr(*w[k])] for k in sorted(drin)],grund=e.get('grund','Der Weg folgt den Wegen aus OpenStreetMap und dem günstigsten Gelände.'))
        for q in e.get('auch',[]):L['routen'][q]=L['routen'][n]
        print(n,'Punkte',len(drin),'Länge',round(s[-1]),'Höhen',[(W[i]['z'],round(float(h[a]))) for a,i in punkte],'tiefste/höchste',round(float(h.min())),round(float(h.max())))
    json.dump(L,open(H+'/lage.json','w'),ensure_ascii=False,indent=0,separators=(',',':'))
def zustiege():
    """Zustieg jeder Wandroute vom letzten Punkt davor bis zum Wandfuß auf Wegen und gutem Gelände, höchstens 40 m neben dem gefundenen Weg"""
    import laden
    L=json.load(open(H+'/lage.json'))
    for e in L['routen'].values():e.pop('zustieg',None)
    json.dump(L,open(H+'/lage.json','w'),ensure_ascii=False,indent=0,separators=(',',':'));fertig={}
    for D in laden.recherche(nr):
        for r in D['routen']:
            e=L['routen'].get(r['id'])
            if not e or 'wand' not in e or not e.get('fuss',1):continue
            f=e.get('fuss',1);a,b=[(r['wegpunkte'][q]['lat'],r['wegpunkte'][q]['lon']) for q in (f-1,f)];k=(a,b);ue=[tuple(q) for q in e.get('ueber',[])]
            if k not in fertig:
                w,h=suche([a]+ue+[b],False);s=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))*5];drin=set()
                def teile(x,y):
                    if y-x<2:return
                    u,v=w[x].astype(float),w[y].astype(float);d=v-u;ll=np.hypot(*d)+1e-9;q=w[x+1:y]-u;g=np.abs(q[:,0]*d[1]-q[:,1]*d[0])/ll*5/40+np.abs(h[x+1:y]-np.interp(s[x+1:y],[s[x],s[y]],[h[x],h[y]]))/60
                    if g.max()>1:m=x+1+int(np.argmax(g));drin.add(m);teile(x,m);teile(m,y)
                teile(0,len(w)-1);fertig[k]=[list(gr(*w[m])) for m in sorted(drin)];print(r['name'][:60],'Zustieg',round(s[-1]),'m, Punkte',len(drin),'Höhen',round(float(h[0])),round(float(h.max())),round(float(h[-1])),flush=True)
            e['zustieg']=fertig[k]
    json.dump(L,open(H+'/lage.json','w'),ensure_ascii=False,indent=0,separators=(',',':'))
if sys.argv[2]=='zustiege':zustiege()
else:main()
