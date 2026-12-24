"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):
    K=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(nr)),encoding='utf8'))
    if os.environ.get('MM_PROBE'):K['ordner']='probe_'+os.environ['MM_PROBE']      # kleiner Ausschnitt zum Ausprobieren (ausschnitt.py), eigener Arbeitsordner und eigener Ausgabeordner
    return K
def arbeit(nr):
    p=os.path.expanduser('~/mm_arbeit/%02d%s/'%(int(nr),os.environ.get('MM_PROBE','')));os.makedirs(p,exist_ok=True);return p
def laden(nr,neu=False):
    import daten as d,laender
    K=konfig(nr);A=arbeit(nr);B=K['grenzen'];ziel,form=d.gitter(*B,K['epsg'],K['res'])
    json.dump(dict(ziel=list(ziel)[:6],form=list(form)),open(A+'gitter.json','w'))
    if neu or not os.path.exists(A+'z.npy'):
        if K.get('hoehen') and hasattr(laender,K['hoehen']):   # eine Quelle direkt, ohne Angleichung an Copernicus (die ist an steilen Waenden falsch)
            z=getattr(laender,K['hoehen'])(B,K['epsg'],ziel,form,K['res']).astype('f4')
            if np.isnan(z).any():
                z0,_,_=d.dem(*B,K['epsg'],K['res']);z[np.isnan(z)]=z0[np.isnan(z)]
        else:z=laender.beste_hoehen(*B,K['epsg'],K['res'])[0]
        np.save(A+'z.npy',z.astype('f4'));print('Hoehen',z.shape,float(np.nanmin(z)),float(np.nanmax(z)),flush=True)
    if neu or not os.path.exists(A+'bild.npy'):
        try:
            info={};b=d.bild(*B,K['epsg'],ziel,form,monate=K.get('bild_monate'),info=info);np.save(A+'bild.npy',b);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(b,'shape',None),flush=True)
        except Exception as e:print('Bild geht nicht',repr(e)[:200],flush=True)
    if neu or not os.path.exists(A+'osm.json'):
        try:
            o=d.osm_alles(*B);json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k:len(v) for k,v in o.items()} if isinstance(o,dict) else type(o),flush=True)
        except Exception as e:print('OSM geht nicht',repr(e)[:200],flush=True)

def recherche_dateien(K):
    """Alle Recherchedateien des Stücks. Ein Stück kann mehrere alte Nummern haben (Konfig `recherche`), und eine alte Nummer kann auf mehrere Stücke verteilt sein: dann zählen nur die eigenen Ziele aus daten/karten.json"""
    import glob
    W=os.path.join(H,'..','..','..');L=[f for n in K.get('recherche',[K['nr']]) for f in sorted(glob.glob(os.path.join(W,'recherche','massiv_%02d'%n,'*.json')))]
    if not K.get('stueck'):return L
    KA=json.load(open(os.path.join(W,'daten','karten.json'),encoding='utf8'));Z=set(next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck'])['ziele'])
    return [f for f in L if json.load(open(f,encoding='utf8')).get('ziel') in Z]
def nachbar(K,A,name,form=None):
    """Raster eines schon gebauten Nachbarstücks (Konfig grenze.nachbar_gebaut) auf dem eigenen Gitter: beide Gitter haben dieselben Punkte (Ursprung auf 100 m, gleiches EPSG). Null, wo der Nachbar nichts hat"""
    n=(K.get('grenze') or {}).get('nachbar_gebaut')
    if not n or os.environ.get('MM_PROBE'):return None
    A2=os.path.expanduser('~/mm_arbeit/%02d/'%n);g=json.load(open(A+'gitter.json'));h=json.load(open(A2+'gitter.json'));r=g['ziel'][0];dj=(h['ziel'][2]-g['ziel'][2])/r;di=(g['ziel'][5]-h['ziel'][5])/r
    assert abs(dj-round(dj))<1e-6 and abs(di-round(di))<1e-6 and konfig(n)['epsg']==K['epsg'],'Gitter der Nachbarn passen nicht aufeinander'
    di,dj=int(round(di)),int(round(dj));a=np.load(A2+name,mmap_mode='r');ny,nx=g['form'];o=np.zeros((ny,nx),a.dtype);i0,i1,j0,j1=max(di,0),min(di+a.shape[0],ny),max(dj,0),min(dj+a.shape[1],nx)
    if i1>i0 and j1>j0:o[i0:i1,j0:j1]=a[i0-di:i1-di,j0-dj:j1-dj]
    return o
def anschluss(K,A,dom):
    """Das eigene Stück schließt genau an das gebaute Nachbarstück an (P312): keine Zelle doppelt, keine Lücke bis 60 m dazwischen"""
    import cv2
    N=nachbar(K,A,'dom.npy')
    if N is None:return dom
    N=N==1;kr=np.ones((25,25),'u1');dom[N]=2;nah=cv2.dilate((dom==1).astype('u1'),kr)>0;nah&=cv2.dilate(N.astype('u1'),kr)>0;nah&=~N;zahl=int((nah&(dom!=1)).sum());dom[nah]=1;print('Anschluss an das Nachbarstück: Lücke geschlossen mit',zahl,'Punkten',flush=True);return dom
def bild_streifen(d,B,K,xa,yb,rb,fb,info,breit=3000):
    """Satellitenbild in senkrechten Streifen, ein so großes Stück passt sonst nicht in den Speicher. Je Streifen dieselben besten Aufnahmen je Kachel"""
    from rasterio.transform import from_origin
    from pyproj import Transformer
    Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);aus=np.zeros(fb+(3,),'f4');A=[];sperre=set();import re
    alt=d.requests.post
    def post(*a,**k):
        r=alt(*a,**k);j=r.json
        def gefiltert():
            o=j()
            if 'features' in o:o['features']=[f for f in o['features'] if not any(q and q in f['id'] for q in sperre)]
            return o
        r.json=gefiltert;return r
    d.requests.post=post
    for j in range(0,fb[1],breit):
        w=min(breit,fb[1]-j);x=xa+j*rb;E=[Ti.transform(X,Y) for X in (x,x+w*rb) for Y in (yb,yb-fb[0]*rb)];i_={}
        
        for versuch in range(25):      # eine einzelne Aufnahme fehlt manchmal im Archiv, dann ohne sie
            try:aus[:,j:j+w]=d.bild(min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E),K['epsg'],from_origin(x,yb,rb,rb),(fb[0],w),monate=K.get('bild_monate'),info=i_);break
            except Exception as e_:
                m_=re.search(r'tiles/(\d+)/([A-Z])/([A-Z]+)/(\d+)/(\d+)/(\d+)',str(e_));print('Bild, neuer Versuch',repr(e_)[:160],flush=True)
                sperre.add('_%04d%02d%02d_'%(int(m_[4]),int(m_[5]),int(m_[6])) if m_ else '')
        else:raise RuntimeError('Bild geht nicht')
        A+=i_.get('aufnahmen',[]);print('Bild Streifen',j,flush=True)
    info['aufnahmen']=A;t=sorted(a['datum'] for a in A);info['datum']='%s bis %s, Juli bis September'%(t[0][:4],t[-1][:4]) if t else '';return aus
def laden_30m(K,B,ziel,form):
    """Copernicus 30 m auf das feine Gitter. Kubisch und danach leicht geglättet (15 m), sonst sieht man in steilen Flanken die Treppen der 30-m-Zellen"""
    import daten as d
    from scipy import ndimage as ndi
    from rasterio.merge import merge
    import rasterio
    from rasterio.warp import Resampling
    m=.02;fs=[rasterio.open(f) for f in d.copernicus(B[0]-m,B[1]-m,B[2]+m,B[3]+m)];a,at=merge(fs,bounds=(B[1]-m,B[0]-m,B[3]+m,B[2]+m));z=d.auf(a[0],'EPSG:4326',at,ziel,K['epsg'],form,None,Resampling.cubic_spline)
    return ndi.gaussian_filter(z,1.5).astype('f4')

def laden_stueck(nr,was=('z','eis','bild','osm')):
    """Ein Stück aus daten/karten.json (P312): Grenze im Tal aus groben Höhen, dazu 2 km Streifen der Nachbarn. Alles als Raster in ~/mm_arbeit/NN/.
    dom.npy: 1 eigenes Stück, 2 Streifen der Nachbarn (wird mitgerechnet, aber nicht gespeichert), 0 außerhalb."""
    import daten as d,laender,grenze
    from scipy import ndimage as ndi
    from rasterio.features import rasterize
    from rasterio.transform import from_origin
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));st=next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck']);b=st['grenzen']
    if not os.path.exists(A+'grob.npy'):
        B0=(b[0]-.2,b[1]-.25,b[2]+.2,b[3]+.25);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False);np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
    if not os.path.exists(A+'grenze.json'):grenze.stueck(nr)
    G=json.load(open(A+'grob.json'));stg=np.load(A+'stueck.npy');x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];fern=ndi.distance_transform_edt(~stg)*rg<=2000;rr,cc=np.nonzero(fern)
    Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
    xa,xb,ya,yb=x0+cc.min()*rg-100,x0+cc.max()*rg+100,y1-rr.max()*rg-100,y1-rr.min()*rg+100;res=K['res'];xa,yb=math.floor(xa/100)*100,math.ceil(yb/100)*100;w,h=int((xb-xa)//res),int((yb-ya)//res);ziel=from_origin(xa,yb,res,res);form=(h,w)
    mj=os.path.join(H,'..','..','..','massive',K['ordner'],'massiv.json')
    if os.path.exists(mj):      # Neubau: dasselbe Gitter wie der gespeicherte Stand, damit Felder und ihre Nummern an derselben Stelle bleiben
        M0=json.load(open(mj))
        if M0.get('raster',{}).get('res')==res:xa,yb=M0['ursprung'][0]-res/2,M0['ursprung'][1]+res/2;w,h=M0['raster']['nx'],M0['raster']['ny'];xb,ya=xa+w*res,yb-h*res;ziel=from_origin(xa,yb,res,res);form=(h,w)
    E=[Ti.transform(x,y) for x in (xa,xb) for y in (ya,yb)];B=(min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E))
    json.dump(dict(ziel=list(ziel)[:6],form=list(form),B=B),open(A+'gitter.json','w'));print('Gitter',form,'Kasten',[round(v,4) for v in B],flush=True)
    if not os.path.exists(A+'dom.npy'):
        L=json.load(open(A+'grenze.json'))['linie'];xy=[T.transform(lo,la) for la,lo,_ in L];dom=rasterize([dict(type='Polygon',coordinates=[xy+[xy[0]]])],out_shape=form,transform=ziel,dtype='uint8')
        k=6;kl=dom[::k,::k]>0;str_=(ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl;dom[np.kron(str_,np.ones((k,k),bool))[:h,:w]&(dom==0)]=2;dom=anschluss(K,A,dom);np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        if K.get('hoehen')=='oesterreich_suedtirol':
            import alpen_ost;z=alpen_ost.hoehen(K,A,B,ziel,form,res,np.load(A+'dom.npy'))
        elif K.get('hoehen')=='copernicus':      # 30 m auf 5 m, danach die Türme nach Beschreibung nachformen (tuerme.py)
            z=laden_30m(K,B,ziel,form);np.save(A+'z_roh.npy',z)
            if os.path.exists(os.path.join(H,'tuerme.py')):
                import tuerme;z=tuerme.formen(nr,z)
        else:z=laender.schweiz(B,K['epsg'],ziel,form,res)
        print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand außerhalb der Schweiz oder fehlende Kachel: aus den groben Höhen
            zg=np.load(A+'grob.npy');i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(i+.5)*res))/rg-.5),((xa+(j+.5)*res-x0)/rg-.5)],order=1)
        N=nachbar(K,A,'dom.npy')
        if N is not None:N=N>0;Z2=nachbar(K,A,'z.npy');print('Höhen gegen das Nachbarstück, größter Unterschied vor dem Angleichen',round(float(np.abs(z[N]-Z2[N]).max()),2),flush=True);z[N]=Z2[N];del Z2,N      # am Rand genau dieselben Höhen
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
        if K.get('tuerme'):
            import tuerme;tuerme.eis_setzen(nr)
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        try:
            rb=K.get('bild_res',res);zb=from_origin(xa,yb,rb,rb);fb=(int(h*res//rb),int(w*res//rb));info={};bi=bild_streifen(d,B,K,xa,yb,rb,fb,info);np.save(A+'bild.npy',bi);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(bi,'shape',None),getattr(bi,'dtype',None),flush=True)
        except Exception as e_:print('Bild geht nicht',repr(e_)[:300],flush=True)
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        try:
            hol_=d.requests.get
            def geduldig(*a_,**k_):      # sagt der Server „zu viele Anfragen“ (429), warten und noch einmal, sonst fehlt ein Kasten auf der Karte
                import time
                for _ in range(20):
                    r_=hol_(*a_,**k_)
                    if r_.status_code!=429:return r_
                    print('OSM wartet',flush=True);time.sleep(45)
                return r_
            d.requests.get=geduldig;o=d.osm_alles(*B,teile=8,name='osm_%02d.json'%int(nr));json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
        except Exception as e_:print('OSM geht nicht',repr(e_)[:300],flush=True)
if __name__=='__main__':
    if konfig(sys.argv[1]).get('stueck') and konfig(sys.argv[1]).get('kachel_km'):laden_stueck(int(sys.argv[1]),tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
    else:laden(sys.argv[1],'neu' in sys.argv)
