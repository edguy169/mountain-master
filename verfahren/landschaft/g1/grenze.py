"""Grenze eines Stücks (P312, REGELN Abschnitt 1): im tiefen Tal, nie auf einem Grat.
Aus groben Höhen (Copernicus, 30 m). Jeder selbständige Berg (mindestens 600 m über der Scharte zum nächsten höheren) bekommt das Gelände, von dem aus
man bergauf zu ihm kommt. Die Grenzen zwischen diesen Gebieten liegen von selbst in den Tälern. Zum Stück gehören die Gebiete der eigenen Ziele und
aller selbständigen Berge, die zwischen ihnen liegen. Berge mit weniger als 600 m gehören zu dem Nachbarn, zu dem ihre höchste Scharte führt.
Aufruf: python3 verfahren/grenze.py 6   schreibt ~/mm_arbeit/06/grenze.json (Randlinie in Länge und Breite) und stueck.npy (Raster)"""
import sys,os,json,math,numpy as np,heapq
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
    S={s['nr']:s for g in K['gebiete'] for s in g['stuecke']};ich=next(s for s in S.values() if nr in s['massivliste'] and s['nr']==KARTE[nr])
    def ziele(s):return json.loads(s['ziele']) if isinstance(s['ziele'],str) else s['ziele']
    pos={}
    def sammle(o):
        if isinstance(o,dict):
            if 'id' in o and ('lat' in o or 'breite' in o):pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')),o.get('hoehe',o.get('z')))
            for v in o.values():sammle(v)
        elif isinstance(o,list):
            for v in o:sammle(v)
    sammle(ML);G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');z=np.where(np.isfinite(z),z,0);x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];EK=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr)));EP=EK['epsg'];T=Transformer.from_crs(4326,EP,always_xy=True)
    def rc(la,lo):
        x,y=T.transform(lo,la);return int((y1-y)/res),int((x-x0)/res)
    zs=ndi.gaussian_filter(z,2);k=3;zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];P=selbstaendig(zk,PROM)
    eig=[rc(*pos[i][:2]) for i in ziele(ich)];nb={n['stueck']:[rc(*pos[i][:2]) for i in ziele(S[n['stueck']]) if i in pos] for n in ich.get('nachbarn',[])}
    spiel=float(EK.get('hulle_spiel_m',0))/res;hull=Delaunay(np.array(eig,float));innen_=lambda R,C:any(hull.find_simplex(np.array([[R+spiel*math.sin(w),C+spiel*math.cos(w)]]))[0]>=0 for w in (np.arange(16)*math.pi/8 if spiel else (0.,)));M=np.zeros(z.shape,np.int32);lab={};info=[]
    def setz(r,c,l):
        if 0<=r<z.shape[0] and 0<=c<z.shape[1]:
            a=zs[max(r-12,0):r+13,max(c-12,0):c+13];i,j=np.unravel_index(a.argmax(),a.shape);M[max(r-12,0)+i,max(c-12,0)+j]=l
    for (r,c),hz,p in P:      # selbstaendige Berge: innen (zwischen den Zielen) gehoeren sie zum Stueck, sonst nach draussen
        R,C=r*k+k//2,c*k+k//2;innen=innen_(R,C);setz(R,C,1 if innen else 2);info.append((round(hz),round(p),bool(innen),*[round(float(v),3) for v in Transformer.from_crs(EP,4326,always_xy=True).transform(x0+C*res,y1-R*res)[::-1]]))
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
def stueck_punkte(nr):
    """Grenze aus Punkten der Konfig (grenze_punkte): im Tal und auf den tiefsten Pässen, dazwischen sucht sich die Grenze den tiefsten Weg. Die Mont-Blanc-Gruppe und die Combin-Gruppe
    hängen nur über niedrige Berge zusammen, mit der Regel der selbständigen Berge zerfiel das Stück in zwei Teile und lief im Westen aus dem Kasten."""
    from pyproj import Transformer
    from skimage.graph import route_through_array
    A=os.path.expanduser('~/mm_arbeit/%02d%s/'%(nr,os.environ.get('MM_PROBE','')));K=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr)));G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0]
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);zs=ndi.gaussian_filter(z,1);tief=zs-ndi.minimum_filter(zs,33);gy,gx=np.gradient(zs,res);kost=1+tief/8+(np.hypot(gx,gy)/.2)**2
    P=[(int((y1-y)/res),int((x-x0)/res)) for x,y in (T.transform(q['lon'],q['lat']) for q in K['grenze_punkte'])];L=[]
    for a,b in zip(P,P[1:]+P[:1]):L+=route_through_array(kost,a,b,fully_connected=True,geometric=True)[0][:-1]
    from skimage.draw import polygon
    L=np.array(L);st=np.zeros(z.shape,bool);r,c=polygon(L[:,0],L[:,1],z.shape);st[r,c]=True;st=ndi.binary_opening(st,iterations=2);lab,_=ndi.label(st);st=lab==np.bincount(lab[st]).argmax();st=ndi.binary_fill_holes(st);np.save(A+'stueck.npy',st)
    km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::4];c=np.vstack([c,c[:1]]);lo,la=Ti.transform(x0+(c[:,1]+.5)*res,y1-(c[:,0]+.5)*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=KARTE[nr],km2=round(km2,1),regel=K['grenze_regel'],quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'))
    print('Stück',KARTE[nr],'km²',round(km2,1),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()))
KARTE={6:'3.2',9:'5.1',5:'3.1'}
if __name__=='__main__':stueck(int(sys.argv[1]))
