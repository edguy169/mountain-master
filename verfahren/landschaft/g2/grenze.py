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
    from laden import arbeit
    A=arbeit(nr);K=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));ML=json.load(open(os.path.join(H,'..','..','..','daten','massivliste.json')))
    S={s['nr']:s for g in K['gebiete'] for s in g['stuecke']};ich=S[KARTE[nr]]
    def ziele(s):return json.loads(s['ziele']) if isinstance(s['ziele'],str) else s['ziele']
    pos={}
    def sammle(o):
        if isinstance(o,dict):
            if 'id' in o and o.get('lat',o.get('breite')) is not None:pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')),o.get('hoehe',o.get('z')))
            for v in o.values():sammle(v)
        elif isinstance(o,list):
            for v in o:sammle(v)
    sammle(ML);G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');z=np.where(np.isfinite(z),z,0);x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];EP=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr)))['epsg'];T=Transformer.from_crs(4326,EP,always_xy=True)
    def rc(la,lo):
        x,y=T.transform(lo,la);return int((y1-y)/res),int((x-x0)/res)
    zs=ndi.gaussian_filter(z,2);k=3;zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];P=selbstaendig(zk,PROM)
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
def stueck_punkte(nr):
    """Rund um die Walliser Alpen gibt es südlich und nördlich lange Seitenkämme, das Gebiet nach selbständigen Bergen wird je nach Schwelle 1.100 oder 3.800 km² groß (Grenze P312: 1.600).
    Deshalb nennt die Konfig Punkte im Tal und auf den Pässen dazwischen (grenze_punkte), dazwischen sucht sich die Grenze den tiefsten Weg. Über einen Kamm geht sie nur an einem Pass."""
    from pyproj import Transformer
    from skimage.graph import route_through_array
    from skimage.draw import polygon
    from laden import arbeit
    A=arbeit(nr);K=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr),encoding='utf8'));G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0]
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);zs=ndi.gaussian_filter(z,1);tief=zs-ndi.minimum_filter(zs,33);gy,gx=np.gradient(zs,res);kost=1+tief/8+(np.hypot(gx,gy)/.2)**2;P=[]
    for q in K['grenze_punkte']:
        x,y=T.transform(q['lon'],q['lat']);r,c=int((y1-y)/res),int((x-x0)/res)
        if q['art']=='tal':w=12;a=zs[r-w:r+w+1,c-w:c+w+1];i,j=np.unravel_index(a.argmin(),a.shape);r,c=r-w+int(i),c-w+int(j)
        P.append((r,c));la_=Ti.transform(x0+c*res,y1-r*res);print('  Grenzpunkt %-28s %5.0f m  %.4f %.4f'%(q['name'],z[r,c],la_[1],la_[0]))
    L=[];n=len(P);art=[q['art'] for q in K['grenze_punkte']];from_=[i for i in range(n) if art[i]=='tal']
    for u,i in enumerate(from_):      # von Tal zu Tal. Liegt ein Pass dazwischen, zählt fast nur die Höhe: der Weg geht über die tiefste Stelle des Kamms in seiner Nähe
        j=from_[(u+1)%len(from_)];zw=[(i+k)%n for k in range(1,(j-i)%n)];k_=kost
        if zw:
            import cv2      # höchstens 1,2 km neben der Linie Tal, Pass, Tal
            Q=[P[i]]+[P[q] for q in zw]+[P[j]];r0,r1=min(p[0] for p in Q)-60,max(p[0] for p in Q)+60;c0,c1=min(p[1] for p in Q)-60,max(p[1] for p in Q)+60;ko=np.zeros((r1-r0,c1-c0),'u1');cv2.polylines(ko,[np.array([[p[1]-c0,p[0]-r0] for p in Q],np.int32).reshape(-1,1,2)],False,1,80)
            zc=z[r0:r1,c0:c1];k_=np.where(ko>0,1+np.exp(np.clip((zc-max(z[P[q]] for q in zw)+200)/40,-20,10))+kost[r0:r1,c0:c1]*.3,1e7);w=[(p[0]+r0,p[1]+c0) for p in route_through_array(k_,(P[i][0]-r0,P[i][1]-c0),(P[j][0]-r0,P[j][1]-c0),fully_connected=True,geometric=True)[0]]
        else:w=route_through_array(kost,P[i],P[j],fully_connected=True,geometric=True)[0]
        if zw:m=max(w,key=lambda p:z[p]);la_=Ti.transform(x0+m[1]*res,y1-m[0]*res);print('  über den Kamm bei %.0f m  %.4f %.4f  (%s)'%(z[m],la_[1],la_[0],', '.join(K['grenze_punkte'][q]['name'] for q in zw)))
        L+=w[:-1]
    L=np.array(L);st=np.zeros(z.shape,bool);r,c=polygon(L[:,0],L[:,1],z.shape);st[r,c]=True;st=ndi.binary_opening(st,iterations=2);lab,_=ndi.label(st);st=lab==np.bincount(lab[st]).argmax();st=ndi.binary_fill_holes(st);np.save(A+'stueck.npy',st)
    km2=float(st.sum()*res*res/1e6);c=max(measure.find_contours(st.astype(float),.5),key=len)[::4];c=np.vstack([c,c[:1]]);lo,la=Ti.transform(x0+(c[:,1]+.5)*res,y1-(c[:,0]+.5)*res);hz=ndi.map_coordinates(z,[c[:,0],c[:,1]],order=1)
    json.dump(dict(stueck=K['stueck'],km2=round(km2,1),regel='Tallinie, über die Kämme nur an Pässen: '+', '.join(q['name'] for q in K['grenze_punkte']),quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(A+'grenze.json','w'),ensure_ascii=False)
    aus=[q['name'] for q in K['gipfel'] if not st[(lambda p:(int((y1-p[1])/res),int((p[0]-x0)/res)))(T.transform(q['lon'],q['lat']))]]
    print('Stück',K['stueck'],'km²',round(km2,1),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()),'Ziele außerhalb',aus)
KARTE={6:'3.2',7:'3.4',9:'5.1',305:'3.5'}
if __name__=='__main__':stueck_punkte(int(sys.argv[1]))
