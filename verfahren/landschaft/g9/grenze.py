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
sys.path.insert(0,H)
from laden import konfig,recherchedateien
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
    A=os.path.expanduser('~/mm_arbeit/%s/'%nr);K=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));ML=json.load(open(os.path.join(H,'..','..','..','daten','massivliste.json')))
    S={s['nr']:s for g in K['gebiete'] for s in g['stuecke']};ich=next(s for s in S.values() if s['nr']==konfig(nr)['stueck'])
    def ziele(s):return json.loads(s['ziele']) if isinstance(s['ziele'],str) else s['ziele']
    pos={}
    def sammle(o):
        if isinstance(o,dict):
            if 'id' in o and ('lat' in o or 'breite' in o):pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')),o.get('hoehe',o.get('z')))
            for v in o.values():sammle(v)
        elif isinstance(o,list):
            for v in o:sammle(v)
    sammle(ML);G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');z=np.where(np.isfinite(z),z,0);x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];KF=json.load(open(os.path.join(H,'..','..','konfig','massiv_%s.json'%nr)));EP=KF['epsg'];T=Transformer.from_crs(4326,EP,always_xy=True)
    def rc(la,lo):
        x,y=T.transform(lo,la);return int((y1-y)/res),int((x-x0)/res)
    zs=ndi.gaussian_filter(z,2);k=3;zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];P=selbstaendig(zk,PROM)
    # G9: die Gletscher Alaskas sind so lang und die selbständigen Berge so weit weg, dass die Tallinie zwischen ihnen 3.500 km² umschlösse. Deshalb ein Ring:
    # innen alles, was die Recherche braucht (jeder Punkt mit kern_m Umkreis, Buchten bis schliessen_m gefüllt), außen ab weit_m Abstand nichts mehr. Dazwischen läuft die Grenze im Tal
    R_=KF['grenze_ring'];kern=np.zeros(z.shape,bool)
    for f_ in recherchedateien(nr):
        D=json.load(open(f_,encoding='utf8'))
        for p in D.get('orte',[])+[p for r in D.get('routen',[]) for p in r.get('wegpunkte',[])]+[D]:
            r,c=rc(p['lat'],p['lon'])
            if 0<=r<z.shape[0] and 0<=c<z.shape[1]:kern[r,c]=True
    zi=[rc(d_['lat'],d_['lon']) for d_ in (json.load(open(f_,encoding='utf8')) for f_ in recherchedateien(nr))];drin={0}
    while len(drin)<len(zi):      # die Ziele hängen zusammen (kürzestes Netz), alles Gelände zwischen ihnen gehört zum Stück
        i,j=min(((i,j) for i in drin for j in range(len(zi)) if j not in drin),key=lambda q:np.hypot(zi[q[0]][0]-zi[q[1]][0],zi[q[0]][1]-zi[q[1]][1]));drin.add(j);n_=2000
        kern[np.linspace(zi[i][0],zi[j][0],n_).astype(int),np.linspace(zi[i][1],zi[j][1],n_).astype(int)]=True
    dt=lambda m:ndi.distance_transform_edt(~m)*res;kern=dt(kern)<=R_['kern_m']+R_['schliessen_m'];kern=ndi.distance_transform_edt(kern)*res>R_['schliessen_m'];kern=ndi.binary_fill_holes(kern);M=np.zeros(z.shape,np.int32);M[kern]=1;M[dt(kern)>R_['weit_m']]=2;info=[]
    W=watershed(-zs,M);st=W==1;st=ndi.gaussian_filter(st.astype('f4'),4)>.5
    st=ndi.binary_fill_holes(st);lab_,n_=ndi.label(st);st=lab_==np.bincount(lab_[st]).argmax()
    np.save(A+'stueck.npy',st);km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::4];Ti=Transformer.from_crs(EP,4326,always_xy=True)
    lo,la=Ti.transform(x0+c[:,1]*res,y1-c[:,0]*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=ich['nr'],km2=round(km2,1),regel='Tallinie in einem Ring um alle Ziele, Routen und Lager',quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'))
    rr,cc=np.nonzero(st);la0,lo0=Ti.transform(x0+cc.min()*res,y1-rr.max()*res)[::-1];la1,lo1=Ti.transform(x0+cc.max()*res,y1-rr.min()*res)[::-1]
    print('Stück',ich['nr'],'km²',round(km2),'Kasten',round(la0,3),round(lo0,3),round(la1,3),round(lo1,3),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()),'selbständige Berge',len(P),'innen',sum(1 for x in info if x[2]));print(sorted(info,reverse=True)[:60])
    return st
if __name__=='__main__':stueck(sys.argv[1])
