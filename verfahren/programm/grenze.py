"""Grenze eines Stücks (P312, REGELN Abschnitt 1): im tiefen Tal, nie auf einem Grat: python3 grenze.py KARTE   schreibt grenze.json (Randlinie) und stueck.npy (grobes Raster).
Aus groben Höhen (Copernicus, 30 m). Vier Wege, der Schalter in der Konfig entscheidet:
  (nichts)        Jeder selbständige Berg (ab grenze_prom, sonst 600 m über der Scharte zum nächsten höheren) bekommt das Gelände, von dem aus man bergauf zu ihm kommt. Zum Stück gehören die eigenen Ziele
                  und alle selbständigen Berge zwischen ihnen. Dazu: grenze_dazu, grenze_aussen (Punkte), ziel_nah_m, hulle_spiel_m, selbstaendig_ab und selbstaendig_aussen (flache Gegenden),
                  grenze.umriss oder grenze.kasten (was drin liegt, gehört dazu), grenze.vorland_z, grenze.glatt_m
  grenze.dazu/weg/fein   dasselbe nur mit Schartenhöhe grenze.prom, einzelne Gebiete von Hand dazu oder weg (weg_fein, dazu_fein für kleine Nebenberge)
  grenze_punkte   Punkte im Tal und auf Pässen, dazwischen sucht sich die Grenze den tiefsten Weg. art tal rückt den Punkt in den Talgrund, art pass führt genau über die tiefste Stelle des Kamms
  grenze_ring     Ring um alles, was die Recherche braucht (kern_m, schliessen_m, weit_m), für Gegenden mit sehr langen Gletschern
Fertige Nachbarn stehen fest, das neue Stück schließt daran an (nachbar.py)."""
import sys,os,json,math,numpy as np
from scipy import ndimage as ndi
from skimage.segmentation import watershed
from skimage import measure
from laden import konfig,arbeit,ziele,stueck_daten,P as WURZEL
PROM=600
def talrand(z,P):
    """Rand durch die Täler: zwischen den Punkten (grenze_linie in der Konfig, rundherum) der Weg, der am tiefsten im Gelände liegt. Grate werden nur an ihrer niedrigsten Stelle gekreuzt. Zwei Zellen als eine gerechnet"""
    from skimage.graph import route_through_array
    from skimage.draw import polygon
    k=2;q=z[::k,::k];h=q-ndi.minimum_filter(q,31);c=1+(h/300)**1.5;R=[]
    for (i,j),(m,n) in zip(P,P[1:]+P[:1]):w,_=route_through_array(c,(i//k,j//k),(m//k,n//k),fully_connected=True,geometric=True);R+=w[:-1]
    R=np.array(R)*k;st=np.zeros(z.shape,bool);st[polygon(R[:,0],R[:,1],z.shape)]=True;st=ndi.binary_opening(st,iterations=3);return st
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
class Lage:
    def __init__(s,nr):
        from pyproj import Transformer
        s.nr=nr;s.K=K=konfig(nr);s.A=arbeit(nr);G=json.load(open(s.A+'grob.json'));z=np.load(s.A+'grob.npy');s.z=z[tuple(ndi.distance_transform_edt(~np.isfinite(z),return_distances=False,return_indices=True))] if not np.isfinite(z).all() else z
        s.x0,s.y1,s.res=G['ziel'][2],G['ziel'][5],G['ziel'][0];s.T=Transformer.from_crs(4326,K['epsg'],always_xy=True);s.Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);s.zs=ndi.gaussian_filter(s.z,2);s.ich=stueck_daten(K['stueck'])
    def rc(s,la,lo):x,y=s.T.transform(lo,la);return int((s.y1-y)/s.res),int((x-s.x0)/s.res)
    def gipfel(s,prom):k=3;zk=ndi.maximum_filter(s.zs,k)[k//2::k,k//2::k];return [((r*k+k//2,c*k+k//2),h,p) for (r,c),h,p in selbstaendig(zk,prom)]
    def orte(s):
        """Lage aller Ziele der Liste und der Konfig nach Kennung"""
        pos={}
        def sammle(o):
            if isinstance(o,dict):
                if 'id' in o and o.get('lat',o.get('breite')) is not None:pos[o['id']]=(o.get('lat',o.get('breite')),o.get('lon',o.get('laenge')))
                for v in o.values():sammle(v)
            elif isinstance(o,list):
                for v in o:sammle(v)
        sammle(json.load(open(os.path.join(WURZEL,'daten','massivliste.json'),encoding='utf8')));pos.update({q['id']:(q['lat'],q['lon']) for q in s.K.get('gipfel',[]) if q.get('id')});return pos
    def fertig(s,st,regel):
        st=ndi.binary_fill_holes(st);lab,_=ndi.label(st);st=lab==np.bincount(lab[st]).argmax();rd=int(st[0].sum()+st[-1].sum()+st[:,0].sum()+st[:,-1].sum())
        if rd:print('ACHTUNG, das Stück stößt an den Rand der groben Höhen, Zellen:',rd,'(grob_rand in der Konfig vergrößern)',flush=True)
        np.save(s.A+'stueck.npy',st);km2=float(st.sum()*s.res**2/1e6);c=max(measure.find_contours(np.pad(st.astype(float),1),.5),key=len)-1;c=np.clip(np.vstack([c[::4],c[:1]]),0,np.array(st.shape)-1)
        lo,la=s.Ti.transform(s.x0+(c[:,1]+.5)*s.res,s.y1-(c[:,0]+.5)*s.res);hz=ndi.map_coordinates(s.z,[c[:,0],c[:,1]],order=1);json.dump(dict(stueck=s.ich['nr'],km2=round(km2,1),regel=s.K.get('grenze_regel') or regel,quelle='Copernicus DEM 30 m',linie=[[round(float(a),5),round(float(b),5),int(h)] for a,b,h in zip(la,lo,hz)]),open(s.A+'grenze.json','w'),ensure_ascii=False)
        def drin(q):r,c_=s.rc(q['lat'],q['lon']);return 0<=r<st.shape[0] and 0<=c_<st.shape[1] and st[r,c_]
        if km2<.6*float(s.ich.get('km2') or 0):print('ACHTUNG, das Stück ist mit %d km² viel kleiner als in der Kartenliste (%s). Grenze am Bild ansehen, sie kann mitten über den Berg laufen. Mit grenze_ring in der Konfig: Schalter löschen, dann läuft sie im Tal'%(round(km2),s.ich.get('km2')),flush=True)
        print('Stück',s.ich['nr'],'km²',round(km2),'(Liste %s)'%s.ich.get('km2'),'Kasten',round(la.min(),3),round(lo.min(),3),round(la.max(),3),round(lo.max(),3),'Rand höchster Punkt',int(hz.max()),'tiefster',int(hz.min()),'Ziele außerhalb',[q['name'] for q in s.K.get('gipfel',[]) if not drin(q)],flush=True);return st
    def nachbarn(s,M=None):
        """Gebiet fertiger Nachbarn auf dem groben Raster"""
        import nachbar,cv2
        fest=np.zeros(s.z.shape,bool)
        for i,n in enumerate(nachbar.nummern(s.K)):
            o=nachbar.ordner(n)
            if o is None or o[1]['epsg']!=s.K['epsg']:continue
            KN=o[1];rn=KN['raster']['res'];sg=KN.get('stueck');g=cv2.imread(o[0]+sg['gebiet'],0)>127 if isinstance(sg,dict) and sg.get('gebiet') else np.ones((KN['raster']['ny'],KN['raster']['nx']),bool)
            rr=((KN['ursprung'][1]-(s.y1-(np.arange(s.z.shape[0])+.5)*s.res))/rn).round().astype(int);cc=((s.x0+(np.arange(s.z.shape[1])+.5)*s.res-KN['ursprung'][0])/rn).round().astype(int);t=np.zeros(s.z.shape,bool);a=(rr>=0)&(rr<g.shape[0]);b=(cc>=0)&(cc<g.shape[1]);t[np.ix_(a,b)]=g[np.ix_(rr[a],cc[b])]
            fest|=t
            if M is not None:M[t]=3+i
            print('Nachbar',n,'ist fertig,',int(t.sum()*s.res**2/1e6),'km² im Kasten',flush=True)
        return fest
    def rest_dazu(s,W,st,fest):
        """Gelände, das zum Berg des fertigen Nachbarn gehört, aber nicht in seinem Gebiet liegt: grenzt es an dieses Stück, kommt es hierher, sonst bliebe ein Loch"""
        q,_=ndi.label((W>=3)&~fest)
        for k,sl in enumerate(ndi.find_objects(q),1):
            sl=tuple(slice(max(a.start-1,0),a.stop+1) for a in sl);m=q[sl]==k;an=ndi.binary_dilation(m);f=float(m.sum()*s.res**2/1e6)
            if (an&(W[sl]==1)).any() and (an&fest[sl]).any():
                if f>.1:print('   Rest am Nachbarn',round(f,2),'km²',flush=True)
                if f<s.K.get('rest_km2',15):st[sl]|=m
        return st
def berge(s):
    from scipy.spatial import Delaunay
    K=s.K;GK=K.get('grenze') or {};pos=s.orte();res=s.res;z,zs=s.z,s.zs;PR=GK.get('prom',K.get('grenze_prom',K.get('selbstaendig_ab',PROM)));P=s.gipfel(K.get('selbstaendig_aussen',PR));eig=[s.rc(*pos[i]) for i in ziele(K) if i in pos];flachland='selbstaendig_ab' in K and len(eig)<3
    ep=np.array(eig,float);ep=np.concatenate([ep+np.array(q) for q in ((-3,-3),(-3,3),(3,-3),(3,3))]) if len(ep)<3 else ep;hu=Delaunay(ep);sp=float(K.get('hulle_spiel_m',0))/res;kb=s.ich['grenzen'];ecke=(*s.rc(kb[2],kb[1]),*s.rc(kb[0],kb[3]));um=None
    if GK.get('umriss'):from matplotlib.path import Path;um=Path([s.rc(la,lo) for la,lo in GK['umriss']])      # grobe Linie von Hand um die Berge, die dazugehören. Die Grenze selbst rechnet das Programm
    im_kasten=lambda R,C:ecke[0]<=R<=ecke[2] and ecke[1]<=C<=ecke[3]
    def innen(R,C):
        if um is not None:return bool(um.contains_point((R,C)))
        if GK.get('kasten') or flachland:return im_kasten(R,C)
        if any(hu.find_simplex(np.array([[R+sp*math.sin(w),C+sp*math.cos(w)]]))[0]>=0 for w in (np.arange(16)*math.pi/8 if sp else (0.,))):return True
        return min((R-e[0])**2+(C-e[1])**2 for e in eig)*res*res<K.get('ziel_nah_m',0)**2
    M=np.zeros(z.shape,np.int32);info=[]
    def setz(r,c,l):
        if 0<=r<z.shape[0] and 0<=c<z.shape[1]:a=zs[max(r-12,0):r+13,max(c-12,0):c+13];i,j=np.unravel_index(a.argmax(),a.shape);M[max(r-12,0)+i,max(c-12,0)+j]=l
    for (R,C),hz,p in P:
        inn=innen(R,C)
        if flachland and inn and p<PR:continue      # kleine Berge im Kasten: die Tallinie entscheidet, wohin sie gehören
        setz(R,C,1 if inn else 2);info.append((round(hz),round(p),bool(inn),*[round(float(v),3) for v in s.Ti.transform(s.x0+C*res,s.y1-R*res)[::-1]]))
    for q in K.get('grenze_aussen',[]):setz(*s.rc(*(q if isinstance(q,list) else (q['lat'],q['lon']))),2)      # Berge ohne Ziel weit draußen, die nicht mehr zum Stück gehören
    for q in K.get('grenze_dazu',[]):setz(*s.rc(*(q if isinstance(q,list) else (q['lat'],q['lon']))),1)      # Berge ohne eigenes Ziel, deren Gelände dazugehört
    for r,c in eig:setz(r,c,1)
    for i,n in enumerate(n['stueck'] for n in s.ich.get('nachbarn',[])):
        zn=stueck_daten(n)['ziele']
        for j in json.loads(zn) if isinstance(zn,str) else zn:
            if j in pos:setz(*s.rc(*pos[j]),3+i)
    if flachland:      # was deutlich außerhalb des Kastens der Liste liegt und ebener Sand ist, gehört nicht dazu, sonst liefe die Tallinie kilometerweit weiter. Ein Fels wird nie mitten durch geschnitten
        q=int(K.get('kasten_rand_m',800)/res);fern=np.ones(z.shape,bool);fern[max(ecke[0]-q,0):ecke[2]+q,max(ecke[1]-q,0):ecke[3]+q]=False;gz,gs=np.gradient(zs,res);M[fern&(M!=1)&(ndi.uniform_filter((np.hypot(gz,gs)<.12).astype('f4'),9)>.9)]=2
    for L_ in K.get('grenze_linien',[]):      # Schnitt quer durch lange Ausläufer ohne Ziel (von Tal zu Tal): was dahinter liegt, gehört nicht mehr zum Stück
        for p,q in zip(L_,L_[1:]):
            (r0,c0),(r1,c1)=s.rc(*p),s.rc(*q);n_=2*max(abs(r1-r0),abs(c1-c0))+1;rr,cc=np.linspace(r0,r1,n_).round().astype(int),np.linspace(c0,c1,n_).round().astype(int);i_=(rr>=0)&(rr<z.shape[0]-1)&(cc>=0)&(cc<z.shape[1]);M[rr[i_],cc[i_]]=2;M[rr[i_]+1,cc[i_]]=2
    fest=s.nachbarn(M);W=watershed(-zs,M);st=W==1
    if fest.any():st=s.rest_dazu(W,st,fest)
    if K.get('grenze_linie'):st=talrand(zs,[tuple(int(v) for v in s.rc(*p[:2])) for p in K['grenze_linie']])&~fest      # Grenze von Punkt zu Punkt (rundherum) durch die Täler, wo Kämme sonst ohne Ende auslaufen
    st=ndi.binary_fill_holes(st)&~fest
    if GK.get('vorland_z'):      # flaches Vorland gehört nicht dazu, die Grenze liegt am Bergfuß
        zg=ndi.gaussian_filter(z,300/res);gy,gx=np.gradient(zg,res);lb,_=ndi.label((np.hypot(gx,gy)<np.tan(np.radians(GK.get('vorland_grad',8))))&(z<GK['vorland_z']));r_=np.unique(np.r_[lb[0],lb[-1],lb[:,0],lb[:,-1]]);st&=~np.isin(lb,r_[r_>0]);st=(ndi.gaussian_filter(st.astype('f4'),4)>.5)&~fest
    if flachland:st=(ndi.gaussian_filter(st.astype('f4'),6)>.5)&~fest      # keine schmalen Zipfel im flachen Sand
    r_=int(GK.get('glatt_m',0)/res)
    if r_:sb=st|fest;dt=ndi.distance_transform_edt;sb=dt(~(dt(sb)>r_))<=r_;sb=~(dt(sb|(dt(~sb)<=r_))<=r_)|sb;st=sb&~fest      # keine dünnen Zungen, Buchten werden zu
    print('selbständige Berge',len(P),'innen',sum(1 for x in info if x[2]),sorted(info,reverse=True)[:40],flush=True);return s.fertig(st,'Tallinie zwischen den eigenen Bergen und dem nächsten selbständigen Berg (ab %d m Schartenhöhe) außerhalb'%PR)
def gebiete(s):
    """Mit kleineren Bergen folgt die Grenze den Seitentälern, einzelne Gebiete kommen von Hand dazu oder fallen weg (Punkt in Länge und Breite)"""
    from shapely.geometry import MultiPoint,Point
    G=s.K['grenze'];pos=s.orte();eig=[s.rc(*pos[i]) for i in ziele(s.K) if i in pos]
    def teilen(prom):
        P=s.gipfel(prom);M=np.zeros(s.z.shape,np.int32)
        for n,((r,c),h,p) in enumerate(P):M[r,c]=n+1
        return P,watershed(-s.zs,M)
    P,W=teilen(G['prom']);hu=MultiPoint(eig).convex_hull;bei=lambda q:int(W[s.rc(*q[:2])]);wahl=({int(W[q]) for q in eig}|{n+1 for n,(q,_,_) in enumerate(P) if hu.contains(Point(q))}|{bei(q) for q in G.get('dazu',[])})-{bei(q) for q in G.get('weg',[])};st=np.isin(W,sorted(wahl))
    if G.get('weg_fein'):_,W2=teilen(G.get('fein_prom',90));st&=~np.isin(W2,[int(W2[s.rc(*q[:2])]) for q in G['weg_fein']])
    if G.get('dazu_fein'):_,W2=teilen(50);st|=np.isin(W2,[int(W2[s.rc(*q[:2])]) for q in G['dazu_fein']])      # kleine Nebenberge, auf denen eine Hütte oder der Anfang einer Route liegt
    fest=s.nachbarn();st&=~fest;st=ndi.binary_fill_holes(ndi.binary_opening(st,iterations=3))&~fest;return s.fertig(st,'Tallinie zwischen den eigenen Bergen und den nächsten Bergen außerhalb (ab %d m Schartenhöhe)'%G['prom'])
def punkte(s):
    from skimage.graph import route_through_array
    from skimage.draw import polygon
    import cv2
    z,res=s.z,s.res;Q=s.K['grenze_punkte'];zs=ndi.gaussian_filter(z,1);gy,gx=np.gradient(zs,res);kost=1+(zs-ndi.minimum_filter(zs,33))/8+(np.hypot(gx,gy)/.2)**2;P=[];art=[q.get('art') for q in Q];paesse='pass' in art or any(a not in (None,'tal') for a in art)
    for q in Q:
        r,c=s.rc(q['lat'],q['lon'])
        if q.get('art')=='tal' and paesse:w=12;a=zs[r-w:r+w+1,c-w:c+w+1];i,j=np.unravel_index(a.argmin(),a.shape);r,c=r-w+int(i),c-w+int(j)
        P.append((r,c));print('  Grenzpunkt %-28s %5.0f m'%(q.get('name',''),z[r,c]))
    L=[];n=len(P);von=[i for i in range(n) if art[i]=='tal'] if paesse else list(range(n))
    for u,i in enumerate(von):      # von Tal zu Tal. Liegt ein Pass dazwischen, zählt fast nur die Höhe: der Weg geht über die tiefste Stelle des Kamms in seiner Nähe
        j=von[(u+1)%len(von)];zw=[(i+k)%n for k in range(1,(j-i)%n)]
        if zw:      # höchstens 1,2 km neben der Linie Tal, Pass, Tal
            O=[P[i]]+[P[q] for q in zw]+[P[j]];r0,r1=max(min(p[0] for p in O)-60,0),max(p[0] for p in O)+60;c0,c1=max(min(p[1] for p in O)-60,0),max(p[1] for p in O)+60;zc=z[r0:r1,c0:c1];ko=np.zeros(zc.shape,'u1');cv2.polylines(ko,[np.array([[p[1]-c0,p[0]-r0] for p in O],np.int32).reshape(-1,1,2)],False,1,80)
            k_=np.where(ko>0,1+np.exp(np.clip((zc-max(z[P[q]] for q in zw)+200)/40,-20,10))+kost[r0:r1,c0:c1]*.3,1e7);w=[(p[0]+r0,p[1]+c0) for p in route_through_array(k_,(P[i][0]-r0,P[i][1]-c0),(P[j][0]-r0,P[j][1]-c0),fully_connected=True,geometric=True)[0]];print('  über den Kamm bei %.0f m (%s)'%(max(z[p] for p in w),', '.join(Q[q].get('name','') for q in zw)))
        else:w=route_through_array(kost,P[i],P[j],fully_connected=True,geometric=True)[0]
        L+=w[:-1]
    L=np.array(L);st=np.zeros(z.shape,bool);r,c=polygon(L[:,0],L[:,1],z.shape);st[r,c]=True;st=ndi.binary_opening(st,iterations=2);st&=~s.nachbarn();return s.fertig(st,'Tallinie, über die Kämme nur an Pässen: '+', '.join(q.get('name','') for q in Q))
def ring(s):
    from recherche import recherche
    z,res,R=s.z,s.res,s.K['grenze_ring'];kern=np.zeros(z.shape,bool);D_=recherche(s.K);zi=[]
    for D in D_:
        for p in D.get('orte',[])+[p for r in D.get('routen',[]) for p in r.get('wegpunkte',[])]+[D]:
            r,c=s.rc(p['lat'],p['lon'])
            if 0<=r<z.shape[0] and 0<=c<z.shape[1]:kern[r,c]=True
        zi.append(s.rc(D['lat'],D['lon']))
    drin={0}
    while len(drin)<len(zi):      # die Ziele hängen zusammen (kürzestes Netz), alles Gelände zwischen ihnen gehört zum Stück
        i,j=min(((i,j) for i in drin for j in range(len(zi)) if j not in drin),key=lambda q:np.hypot(zi[q[0]][0]-zi[q[1]][0],zi[q[0]][1]-zi[q[1]][1]));drin.add(j);kern[np.linspace(zi[i][0],zi[j][0],2000).astype(int),np.linspace(zi[i][1],zi[j][1],2000).astype(int)]=True
    dt=lambda m:ndi.distance_transform_edt(~m)*res;kern=dt(kern)<=R['kern_m']+R['schliessen_m'];kern=ndi.binary_fill_holes(ndi.distance_transform_edt(kern)*res>R['schliessen_m']);M=np.zeros(z.shape,np.int32);M[kern]=1;M[dt(kern)>R['weit_m']]=2;fest=s.nachbarn(M);st=watershed(-s.zs,M)==1
    st=(ndi.gaussian_filter(st.astype('f4'),4)>.5)&~fest;return s.fertig(st,'Tallinie in einem Ring um alle Ziele, Routen und Lager')
def stueck(nr):
    s=Lage(nr);g=s.K.get('grenze') or {}
    if s.K.get('grenze_punkte'):return punkte(s)
    if s.K.get('grenze_ring'):return ring(s)
    return gebiete(s) if any(k in g for k in ('dazu','weg','weg_fein','dazu_fein')) else berge(s)
if __name__=='__main__':stueck(sys.argv[1])
