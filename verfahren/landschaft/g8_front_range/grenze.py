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
    KF=json.load(open(os.path.join(H,'..','..','konfig','massiv_%s.json'%nr)));A=os.path.expanduser('~/mm_arbeit/%s/'%nr);K=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));ML=json.load(open(os.path.join(H,'..','..','..','daten','massivliste.json')))
    S={s['nr']:s for g in K['gebiete'] for s in g['stuecke']};ich=S[KF['stueck']]
    def ziele(s):return json.loads(s['ziele']) if isinstance(s['ziele'],str) else s['ziele']
    pos={}
    def sammle(o):
        if isinstance(o,dict):
            if 'id' in o and ('lat' in o or 'breite' in o):pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')),o.get('hoehe',o.get('z')))
            for v in o.values():sammle(v)
        elif isinstance(o,list):
            for v in o:sammle(v)
    sammle(ML);G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');z=np.where(np.isfinite(z),z,0);x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];EP=KF['epsg'];T=Transformer.from_crs(4326,EP,always_xy=True)
    def rc(la,lo):
        x,y=T.transform(lo,la);return int((y1-y)/res),int((x-x0)/res)
    zs=ndi.gaussian_filter(z,2);k=3;zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];GK=KF.get('grenze',{});PROM_=GK.get('prom',PROM);P=selbstaendig(zk,PROM_)
    # G6: Die Sierra ist ein langer Kamm fast ohne selbständige Berge ab 600 m. Mit grenze.prom in der Konfig zählen kleinere Berge, mit grenze.kasten ist drin, was im Kasten der Kartenliste liegt (sonst wie bisher zwischen den Zielen),
    # die Grenze läuft dann durch die Täler und über die Scharten zu den Bergen ausserhalb. grenze.vorland_z: flaches Vorland darunter gehört nicht dazu, die Grenze liegt am Bergfuss
    KB=ich['grenzen'];TI_=Transformer.from_crs(EP,4326,always_xy=True)
    from matplotlib.path import Path
    UM=Path([rc(la,lo) for la,lo in GK['umriss']]) if GK.get('umriss') else None      # grobe Linie um die Berge, die dazugehören, von Hand. Die Grenze selbst rechnet das Programm
    im_umriss=lambda R,C:bool(UM.contains_point((R,C)))
    NM=None
    if GK.get('nachbarkarte'):      # G6: ein schon gebautes Nachbarstück, das noch ein Rechteck ist (Yosemite-Tal). Es gehört nie dazu, das Gelände bis an seinen Rand schon
        kn=json.load(open(os.path.join(H,'..','..','..','massive',GK['nachbarkarte'],'massiv.json')));u=kn['ursprung'];gn=kn['groesse'];rn=kn['raster']['res'];NM=np.zeros(z.shape,bool);NM[int(round((y1-u[1]-rn/2)/res)):int(round((y1-u[1]+gn[1]+rn/2)/res)),int(round((u[0]-rn/2-x0)/res)):int(round((u[0]+gn[0]+rn/2-x0)/res))]=True
    def im_kasten(R,C):
        lo,la=TI_.transform(x0+(C+.5)*res,y1-(R+.5)*res);return KB[0]<=la<=KB[2] and KB[1]<=lo<=KB[3]
    eig=[rc(*pos[i][:2]) for i in ziele(ich)];nb={n['stueck']:[rc(*pos[i][:2]) for i in ziele(S[n['stueck']]) if i in pos] for n in ich.get('nachbarn',[])}
    hull=None if GK.get('kasten') or GK.get('umriss') else Delaunay(np.array(eig,float));M=np.zeros(z.shape,np.int32);lab={};info=[]
    def setz(r,c,l):
        if 0<=r<z.shape[0] and 0<=c<z.shape[1]:
            a=zs[max(r-12,0):r+13,max(c-12,0):c+13];i,j=np.unravel_index(a.argmax(),a.shape);M[max(r-12,0)+i,max(c-12,0)+j]=l
    for (r,c),hz,p in P:      # selbstaendige Berge: innen (zwischen den Zielen) gehoeren sie zum Stueck, sonst nach draussen
        R,C=r*k+k//2,c*k+k//2;innen=im_umriss(R,C) if GK.get('umriss') else im_kasten(R,C) if GK.get('kasten') else hull.find_simplex(np.array([[R,C]],float))[0]>=0;setz(R,C,50 if NM is not None and NM[R,C] else 1 if innen else 2);info.append((round(hz),round(p),bool(innen)))
    for r,c in eig:setz(r,c,1)
    for i,(s,L) in enumerate(nb.items()):
        for r,c in L:setz(r,c,3+i)
    W=watershed(-zs,M);st=W==1
    if GK.get('vorland_z'):
        zg=ndi.gaussian_filter(z,300/res);gy,gx=np.gradient(zg,res);fl=(np.hypot(gx,gy)<np.tan(np.radians(GK.get('vorland_grad',8))))&(z<GK['vorland_z']);lb,_=ndi.label(fl);r_=np.unique(np.r_[lb[0],lb[-1],lb[:,0],lb[:,-1]]);vl=np.isin(lb,r_[r_>0]);st&=~vl
        st=ndi.gaussian_filter(st.astype('f4'),4)>.5
    if NM is not None:      # Hänge der Berge im Nachbarstück, die über dessen Rand hinausreichen, füllen die Lücke bis zu ihm (nur wo grenze.luecke liegt: Süd, West, Nord, Ost)
        q=GK['luecke'];a_,b_=rc(q[2],q[1]),rc(q[0],q[3]);lu=np.zeros(z.shape,bool);lu[max(a_[0],0):b_[0],max(a_[1],0):b_[1]]=True;st|=(W==50)&lu;st&=~NM
    r_=int(GK.get('glatt_m',0)/res)
    if r_:      # keine dünnen Zungen: was schmaler als zweimal glatt_m ist, fällt weg, Buchten werden zu
        sb=st|(NM if NM is not None else False);dt=lambda m:ndi.distance_transform_edt(m);sb=dt(~(dt(sb)>r_))<=r_;sb=~(dt(sb|(dt(~sb)<=r_))<=r_)|sb;st=sb&~NM if NM is not None else sb
    st=ndi.binary_fill_holes(st)&(~NM if NM is not None else True);lab_,n_=ndi.label(st);st=lab_==np.bincount(lab_[st]).argmax()
    rd=int(st[0].sum()+st[-1].sum()+st[:,0].sum()+st[:,-1].sum())
    if rd:print('ACHTUNG, das Stück stößt an den Rand der groben Höhen, Zellen:',rd,flush=True)
    np.save(A+'stueck.npy',st);km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::4];Ti=Transformer.from_crs(EP,4326,always_xy=True)
    lo,la=Ti.transform(x0+c[:,1]*res,y1-c[:,0]*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=ich['nr'],km2=round(km2,1),regel='Tallinie zwischen den eigenen Bergen und dem nächsten selbständigen Berg (ab %d m Schartenhöhe) außerhalb'%PROM_,quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'))
    rr,cc=np.nonzero(st);la0,lo0=Ti.transform(x0+cc.min()*res,y1-rr.max()*res)[::-1];la1,lo1=Ti.transform(x0+cc.max()*res,y1-rr.min()*res)[::-1]
    print('Stück',ich['nr'],'km²',round(km2),'Kasten',round(la0,3),round(lo0,3),round(la1,3),round(lo1,3),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()),'selbständige Berge',len(P),'innen',sum(1 for x in info if x[2]));print(sorted(info,reverse=True)[:60])
    return st
if __name__=='__main__':stueck(sys.argv[1])
