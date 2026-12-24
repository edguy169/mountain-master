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
def talrand(z,P):
    """Rand durch die Täler: zwischen den Punkten (grenze_linie in der Konfig, rundherum) der Weg, der am tiefsten im Gelände liegt. Grate werden nur an ihrer niedrigsten Stelle gekreuzt. Zwei Zellen als eine gerechnet"""
    from skimage.graph import route_through_array
    from skimage.draw import polygon
    k=2;q=z[::k,::k];h=q-ndi.minimum_filter(q,31);c=1+(h/300)**1.5;R=[]
    for (i,j),(m,n) in zip(P,P[1:]+P[:1]):w,_=route_through_array(c,(i//k,j//k),(m//k,n//k),fully_connected=True,geometric=True);R+=w[:-1]
    R=np.array(R)*k;st=np.zeros(z.shape,bool);st[polygon(R[:,0],R[:,1],z.shape)]=True;st=ndi.binary_opening(st,iterations=3);return st
def stueck(nr,rand_km=2.0):
    import daten as d
    from pyproj import Transformer
    A=os.path.expanduser('~/mm_arbeit/%02d/'%nr);K=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));ML=json.load(open(os.path.join(H,'..','..','..','daten','massivliste.json')))
    S={s['nr']:s for g in K['gebiete'] for s in g['stuecke']};KF=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr),encoding='utf8'));ich=S[str(KF['stueck'])];PR=KF.get('grenze_prom',PROM)
    def ziele(s):return json.loads(s['ziele']) if isinstance(s['ziele'],str) else s['ziele']
    pos={}
    def sammle(o):
        if isinstance(o,dict):
            if 'id' in o and ('lat' in o or 'breite' in o):pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')),o.get('hoehe',o.get('z')))
            for v in o.values():sammle(v)
        elif isinstance(o,list):
            for v in o:sammle(v)
    sammle(ML);pos.update({q['id']:(q['lat'],q['lon'],q['z']) for q in KF.get('gipfel',[])});G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');z=np.where(np.isfinite(z),z,0);x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];EP=KF['epsg'];T=Transformer.from_crs(4326,EP,always_xy=True)
    def rc(la,lo):
        x,y=T.transform(lo,la);return int((y1-y)/res),int((x-x0)/res)
    zs=ndi.gaussian_filter(z,2);k=3;zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];P=selbstaendig(zk,PR)
    eig=[rc(*pos[i][:2]) for i in ziele(ich)];nb={n['stueck']:[rc(*pos[i][:2]) for i in ziele(S[n['stueck']]) if i in pos] for n in ich.get('nachbarn',[])}
    ep=np.array(eig,float)
    if len(ep)<3:ep=np.concatenate([ep+np.array(q) for q in ((-3,-3),(-3,3),(3,-3),(3,3))])      # ein oder zwei Ziele geben keine Fläche
    hull=Delaunay(ep);M=np.zeros(z.shape,np.int32);lab={};info=[]
    def setz(r,c,l):
        if 0<=r<z.shape[0] and 0<=c<z.shape[1]:
            a=zs[max(r-12,0):r+13,max(c-12,0):c+13];i,j=np.unravel_index(a.argmax(),a.shape);M[max(r-12,0)+i,max(c-12,0)+j]=l
    for (r,c),hz,p in P:      # selbstaendige Berge: innen (zwischen den Zielen) gehoeren sie zum Stueck, sonst nach draussen
        R,C=r*k+k//2,c*k+k//2;innen=hull.find_simplex(np.array([[R,C]],float))[0]>=0 or min((R-e[0])**2+(C-e[1])**2 for e in eig)*res*res<KF.get('ziel_nah_m',0)**2;setz(R,C,1 if innen else 2);info.append((round(hz),round(p),bool(innen)))
    for la,lo in KF.get('grenze_aussen',[]):setz(*rc(la,lo),2)      # Berge ohne Ziel weit draußen, die nicht mehr zum Stück gehören (Khumbu: der Kamm südlich des Mera Peak)
    for la,lo in KF.get('grenze_dazu',[]):setz(*rc(la,lo),1)      # Berge ohne eigenes Ziel, deren Gelände dazugehört
    for r,c in eig:setz(r,c,1)
    for i,(s,L) in enumerate(nb.items()):
        for r,c in L:setz(r,c,3+i)
    fest=np.zeros(z.shape,bool);import nachbar      # fertige Nachbarn (P312): ihr Gebiet steht fest, das neue Stueck schliesst genau daran an
    for i,s in enumerate(nb):
        o=nachbar.ordner(s)
        if o is None:continue
        import cv2
        KN=o[1];g=cv2.imread(o[0]+KN['stueck']['gebiet'],0)>127;rn=KN['raster']['res'];rr=((KN['ursprung'][1]-(y1-(np.arange(z.shape[0])+.5)*res))/rn).round().astype(int);cc=((x0+(np.arange(z.shape[1])+.5)*res-KN['ursprung'][0])/rn).round().astype(int)
        t=np.zeros(z.shape,bool);okr=(rr>=0)&(rr<g.shape[0]);okc=(cc>=0)&(cc<g.shape[1]);t[np.ix_(okr,okc)]=g[np.ix_(rr[okr],cc[okc])];fest|=t;M[t]=3+i;print('Nachbar',s,'ist fertig,',int(t.sum()*res*res/1e6),'km² im Kasten')
    np.save(A+'fest_grob.npy',fest)
    W=watershed(-zs,M);st=W==1
    if fest.any():      # Gelaende, das zum Berg des fertigen Nachbarn gehoert, aber nicht in seinem Gebiet liegt: grenzt es an dieses Stueck, kommt es hierher, sonst bliebe ein Loch
        q,nq=ndi.label((W>=3)&~fest)
        for k_,sl in enumerate(ndi.find_objects(q),1):
            sl=tuple(slice(max(a.start-1,0),a.stop+1) for a in sl);m_=q[sl]==k_;an=ndi.binary_dilation(m_);f_=float(m_.sum()*res*res/1e6)
            if (an&(W[sl]==1)).any() and (an&fest[sl]).any():
                if f_>.1:print('   Rest am Nachbarn',round(f_,2),'km²',flush=True)
                if f_<KF.get('rest_km2',15):st[sl]|=m_
    if KF.get('grenze_linie'):st=talrand(zs,[rc(*p[:2]) for p in KF['grenze_linie']])&~fest      # Grenze von Punkt zu Punkt durch die Täler
    st=ndi.binary_fill_holes(st)&~fest;lab_,n_=ndi.label(st);st=lab_==np.bincount(lab_[st]).argmax()
    np.save(A+'stueck.npy',st);km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::4];Ti=Transformer.from_crs(EP,4326,always_xy=True)
    lo,la=Ti.transform(x0+c[:,1]*res,y1-c[:,0]*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=ich['nr'],km2=round(km2,1),regel='Tallinie zwischen den eigenen Bergen und dem nächsten selbständigen Berg (ab %d m Schartenhöhe) außerhalb'%PR,quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'))
    rr,cc=np.nonzero(st);la0,lo0=Ti.transform(x0+cc.min()*res,y1-rr.max()*res)[::-1];la1,lo1=Ti.transform(x0+cc.max()*res,y1-rr.min()*res)[::-1]
    print('Stück',ich['nr'],'km²',round(km2),'Kasten',round(la0,3),round(lo0,3),round(la1,3),round(lo1,3),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()),'selbständige Berge',len(P),'innen',sum(1 for x in info if x[2]));print(sorted(info,reverse=True)[:60])
    return st
if __name__=='__main__':stueck(int(sys.argv[1]))
