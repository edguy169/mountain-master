"""Grenze eines Stücks (P312, REGELN Abschnitt 1): im tiefen Tal, nie auf einem Grat.
Aus groben Höhen (Copernicus, 30 m). Jeder selbständige Berg (mindestens 600 m über der Scharte zum nächsten höheren) bekommt das Gelände, von dem aus
man bergauf zu ihm kommt. Die Grenzen zwischen diesen Gebieten liegen von selbst in den Tälern. Zum Stück gehören die Gebiete der eigenen Ziele und
aller selbständigen Berge, die zwischen ihnen liegen. Berge mit weniger als 600 m gehören zu dem Nachbarn, zu dem ihre höchste Scharte führt.
Aufruf: python3 verfahren/grenze.py 6   schreibt ~/mm_arbeit/06/grenze.json (Randlinie in Länge und Breite) und stueck.npy (Raster)"""
import sys,os,json,numpy as np,heapq
from scipy import ndimage as ndi
from skimage.segmentation import watershed
from skimage import measure
from scipy.spatial import ConvexHull,Delaunay
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
PROM=600
def selbstaendig(z,prom):
    """Gipfel mit mindestens prom Metern Schartenhöhe, auf einem Raster. Zellen von oben nach unten vereinigen."""
    h,w=z.shape;n=h*w;zz=z.ravel();o=np.argsort(-zz,kind='stable');el=np.full(n,-1,np.int64);gip=np.full(n,-1,np.int64);out={}
    def find(a):
        while el[a]!=a:el[a]=el[el[a]];a=el[a]
        return a
    for i in o.tolist():
        el[i]=i;gip[i]=i;r,c=divmod(i,w)
        for j in ((i-w) if r else -1,(i+w) if r<h-1 else -1,(i-1) if c else -1,(i+1) if c<w-1 else -1):
            if j<0 or el[j]<0:continue
            a,b=find(i),find(j)
            if a==b:continue
            ga,gb=gip[a],gip[b]
            if zz[ga]<zz[gb]:a,b,ga,gb=b,a,gb,ga      # a hat den hoeheren Gipfel
            p=zz[gb]-zz[i]
            if p>=prom:out[gb]=float(p)
            el[b]=a
    top=int(o[0]);out[top]=float(zz[top]-zz.min());return [(divmod(g,w),float(zz[g]),p) for g,p in out.items()]
def stueck(nr,rand_km=2.0):
    import daten as d
    from pyproj import Transformer
    A=os.path.expanduser('~/mm_arbeit/%02d%s/'%(nr,os.environ.get('MM_PROBE','')));K=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));ML=json.load(open(os.path.join(H,'..','..','..','daten','massivliste.json')))
    S={s['nr']:s for g in K['gebiete'] for s in g['stuecke']};ich=S[json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr)))['stueck']]
    def ziele(s):return json.loads(s['ziele']) if isinstance(s['ziele'],str) else s['ziele']
    pos={}
    def sammle(o):
        if isinstance(o,dict):
            if 'id' in o and ('lat' in o or 'breite' in o):pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')),o.get('hoehe',o.get('z')))
            for v in o.values():sammle(v)
        elif isinstance(o,list):
            for v in o:sammle(v)
    sammle(ML);G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');z=np.where(np.isfinite(z),z,0);x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];EP=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr)))['epsg'];T=Transformer.from_crs(4326,EP,always_xy=True)
    def rc(la,lo):
        x,y=T.transform(lo,la);return int((y1-y)/res),int((x-x0)/res)
    zs=ndi.gaussian_filter(z,2);k=3;zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k]
    KF=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr),encoding='utf8'));GK=KF.get('grenze')
    if GK:      # G4: nur 600 m Schartenhöhe gäbe hier 4.679 km². Mit kleineren Bergen (Konfig grenze.prom) folgt die Grenze den Seitentälern, einzelne Berge kommen dazu oder fallen weg (Punkt in Länge und Breite)
        from shapely.geometry import MultiPoint,Point
        P=selbstaendig(zk,GK['prom']);M=np.zeros(z.shape,np.int32);pk=[]
        for n,((r,c),h_,p_) in enumerate(P):M[r*k+1,c*k+1]=n+1;pk.append((r*k+1,c*k+1))
        W=watershed(-zs,M);eig=[rc(*pos[i][:2]) for i in ziele(ich)];hu=MultiPoint(eig).convex_hull;bei=lambda q:int(W[rc(*q)])
        wahl=({int(W[q]) for q in eig}|{n+1 for n,q in enumerate(pk) if hu.contains(Point(q))}|{bei(q) for q in GK.get('dazu',[])})-{bei(q) for q in GK.get('weg',[])}
        st=np.isin(W,sorted(wahl))
        if GK.get('weg_fein'):
            P2=selbstaendig(zk,GK.get('fein_prom',90));M2=np.zeros(z.shape,np.int32)
            for n,((r,c),h_,p_) in enumerate(P2):M2[r*k+1,c*k+1]=n+1
            W2=watershed(-zs,M2);st&=~np.isin(W2,[int(W2[rc(*q)]) for q in GK['weg_fein']])
        if GK.get('dazu_fein'):      # kleine Nebenberge, auf denen eine Hütte oder der Anfang einer Route liegt
            P2=selbstaendig(zk,50);M2=np.zeros(z.shape,np.int32)
            for n,((r,c),h_,p_) in enumerate(P2):M2[r*k+1,c*k+1]=n+1
            W2=watershed(-zs,M2);st|=np.isin(W2,[int(W2[rc(*q[:2])]) for q in GK['dazu_fein']])
        if GK.get('nachbar_gebaut'):st&=~nachbar_maske(GK['nachbar_gebaut'],G,z.shape,EP)
        st=ndi.binary_opening(st,iterations=3);st=ndi.binary_fill_holes(st)
        if GK.get('nachbar_gebaut'):st&=~nachbar_maske(GK['nachbar_gebaut'],G,z.shape,EP)
        return schreiben(A,st,z,ich,res,x0,y1,EP,'Tallinie zwischen den eigenen Bergen und den nächsten Bergen außerhalb (ab %d m Schartenhöhe)'%GK['prom'],len(P),len(wahl))
    P=selbstaendig(zk,PROM)
    eig=[rc(*pos[i][:2]) for i in ziele(ich)];nb={n['stueck']:[rc(*pos[i][:2]) for i in ziele(S[n['stueck']]) if i in pos] for n in ich.get('nachbarn',[])}
    hull=Delaunay(np.array(eig,float));M=np.zeros(z.shape,np.int32);lab={};info=[]
    def setz(r,c,l):
        if 0<=r<z.shape[0] and 0<=c<z.shape[1]:
            a=zs[max(r-12,0):r+13,max(c-12,0):c+13];i,j=np.unravel_index(a.argmax(),a.shape);M[max(r-12,0)+i,max(c-12,0)+j]=l
    for (r,c),hz,p in P:      # selbstaendige Berge: innen (zwischen den Zielen) gehoeren sie zum Stueck, sonst nach draussen
        R,C=r*k+k//2,c*k+k//2;innen=hull.find_simplex(np.array([[R,C]],float))[0]>=0;setz(R,C,1 if innen else 2);info.append((round(hz),round(p),bool(innen)))
    for r,c in eig:setz(r,c,1)
    for i,(s,L) in enumerate(nb.items()):
        for r,c in L:setz(r,c,3+i)
    W=watershed(-zs,M);st=W==1
    st=ndi.binary_fill_holes(st);lab_,n_=ndi.label(st);st=lab_==np.bincount(lab_[st]).argmax()
    np.save(A+'stueck.npy',st);km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::4];Ti=Transformer.from_crs(EP,4326,always_xy=True)
    lo,la=Ti.transform(x0+c[:,1]*res,y1-c[:,0]*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=ich['nr'],km2=round(km2,1),regel='Tallinie zwischen den eigenen Bergen und dem nächsten selbständigen Berg (ab %d m Schartenhöhe) außerhalb'%PROM,quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'))
    rr,cc=np.nonzero(st);la0,lo0=Ti.transform(x0+cc.min()*res,y1-rr.max()*res)[::-1];la1,lo1=Ti.transform(x0+cc.max()*res,y1-rr.min()*res)[::-1]
    print('Stück',ich['nr'],'km²',round(km2),'Kasten',round(la0,3),round(lo0,3),round(la1,3),round(lo1,3),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()),'selbständige Berge',len(P),'innen',sum(1 for x in info if x[2]));print(sorted(info,reverse=True)[:60])
    return st
def nachbar_maske(nr2,G,form,EP):
    """Wo das schon gebaute Nachbarstück liegt (sein genaues Gebiet), auf dem groben Raster"""
    A2=os.path.expanduser('~/mm_arbeit/%02d/'%nr2);dom=np.load(A2+'dom.npy',mmap_mode='r');g=json.load(open(A2+'gitter.json'));r=g['ziel'][0]
    y=G['ziel'][5]-(np.arange(form[0])+.5)*G['ziel'][0];x=G['ziel'][2]+(np.arange(form[1])+.5)*G['ziel'][0];i=((g['ziel'][5]-y)/r).astype(int);j=((x-g['ziel'][2])/r).astype(int);oi=(i>=0)&(i<dom.shape[0]);oj=(j>=0)&(j<dom.shape[1]);m=np.zeros(form,bool)
    m[np.ix_(oi,oj)]=np.asarray(dom)[np.ix_(i[oi],j[oj])]==1;return m
def schreiben(A,st,z,ich,res,x0,y1,EP,regel,np_,nw):
    from pyproj import Transformer
    lab_,_=ndi.label(st);st=lab_==np.bincount(lab_[st]).argmax();assert not (st[0].any() or st[-1].any() or st[:,0].any() or st[:,-1].any()),'Stück stößt an den Rand der groben Höhen'
    np.save(A+'stueck.npy',st);km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::3];c=np.vstack([c,c[:1]]);Ti=Transformer.from_crs(EP,4326,always_xy=True)
    lo,la=Ti.transform(x0+(c[:,1]+.5)*res,y1-(c[:,0]+.5)*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=ich['nr'],km2=round(km2,1),regel=regel,quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'))
    print('Stück',ich['nr'],'km²',round(km2),'Kasten',round(la.min(),3),round(lo.min(),3),round(la.max(),3),round(lo.max(),3),'Rand höchster Punkt',int(hz.max()),'Mitte',int(np.median(hz)),'tiefster',int(hz.min()),'Berge',np_,'davon im Stück',nw);return st
KARTE={24:'18.2',43:'18.1'}
if __name__=='__main__':stueck(int(sys.argv[1]))
