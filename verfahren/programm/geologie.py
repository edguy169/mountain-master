"""Gestein aus der freien geologischen Weltkarte Macrostrat (CC BY 4.0), wie das Konzept es will: python3 geologie.py KARTE (Schalter gestein.karte)
Abgefragt wird alle 1,2 km, dazwischen gilt der nächste Punkt. Die genaueste Karte, die dort etwas sagt, zählt (1056 Österreich 1:1 Mio., 49 und 147 Europa).
Aus dem Namen wird eines der Gesteine des Spiels mit seiner Festigkeit (0 fest bis 3 sehr brüchig). Bekannte Berge verbessert die Konfig von Hand (gestein.hand: Umriss, Gestein, Festigkeit, Quelle).
Ergebnis ~/mm_arbeit/NN/gestein.npz mit gestein (Nummer in der Liste) und fest, je Punkt auf 50 m, die Liste in gestein_liste.json. Die Abfragen liegen in konfig/geologie_SCHLUESSEL.json."""
import sys,os,json,time,numpy as np,requests
from concurrent.futures import ThreadPoolExecutor
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit,probe
from pyproj import Transformer
from scipy.spatial import cKDTree
QUELLEN=(1056,49,147)
def art(n,l):
    """(Gestein des Spiels, Festigkeit) aus Name und Beschreibung"""
    t=(n+' '+l).lower();j=lambda *w:any(q in t for q in w)
    if j('tonalit','granit','granodior','diorit') and not j('gneis'):return 'Granit',1
    if j('orthogneiss','migmatit','zentralgneis'):return 'Gneis',1
    if j('serpentinit','amphibolit','greenschist','prasinit','eclogit','metabas','basalt','gabbro') and not j('phyllit'):return 'Schiefer',1      # Grünschiefer und verwandte, fester als Glimmerschiefer
    if j('mica schist','phyllit','schist','metasomatic','slate','schiefer','shale','marl'):return 'Schiefer',2
    if j('dolom'):return 'Dolomit',2
    if j('marble') and j('mesozoic'):return 'Schiefer',2      # im Tauernfenster ist das Kalkglimmerschiefer (die Bratschen)
    if j('marble','limestone','kalk','carbonat'):return 'Kalk',2
    if j('gneis'):return 'Gneis',1
    return None
def rechnen(nr):
    K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'gitter.json'));dom=np.load(A+'dom.npy',mmap_mode='r');x0,y1,res=G['ziel'][2],G['ziel'][5],G['ziel'][0];Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);T=Transformer.from_crs(4326,K['epsg'],always_xy=True);f=os.path.join(H,'..','konfig','geologie_%s.json'%K['_schluessel']);f=f if os.path.exists(f) or not K['_alt'].get('geologie') else os.path.join(H,'..',K['_alt']['geologie']);D=json.load(open(f)) if os.path.exists(f) else {}
    st=int(1200/res);P=[(x0+(j+.5)*res,y1-(i+.5)*res) for i in range(st//2,dom.shape[0],st) for j in range(st//2,dom.shape[1],st) if dom[max(i-st,0):i+st:20,max(j-st,0):j+st:20].any()]
    def hol(p):
        k='%d_%d'%p
        if k in D:return
        lo,la=Ti.transform(*p)
        for v in range(5):
            try:
                r=requests.get('https://macrostrat.org/api/geologic_units/map',params=dict(lat=round(la,5),lng=round(lo,5)),timeout=60).json()['success']['data'];D[k]=[[q.get('source_id'),(q.get('name') or '')[:80],(q.get('lith') or '')[:80]] for q in r if q.get('source_id') in QUELLEN];return
            except Exception:time.sleep(2*(v+1))
    with ThreadPoolExecutor(6) as p:list(p.map(hol,P))
    alt_=os.path.exists(f) and len(json.load(open(f)))==len(D);z_=A+'geologie.json' if probe() else os.path.join(H,'..','konfig','geologie_%s.json'%K['_schluessel']);None if alt_ else json.dump(D,open(z_,'w'),ensure_ascii=False,indent=0);W=[];X=[]
    for p in P:
        d=D.get('%d_%d'%p)
        if not d:continue
        for s in QUELLEN:
            a=next((art(q[1],q[2]) for q in d if q[0]==s and art(q[1],q[2])),None)
            if a:W.append(a);X.append(p);break
    st0=(K['gestein']['standard'],K['gestein'].get('fest',1));hand=K['gestein'].get('hand',[]);L=[st0[0]]
    for g in [w[0] for w in W]+[h['gestein'] for h in hand]:
        if g not in L:L.append(g)
    k=int(50/res);h,w=dom.shape[0]//k+1,dom.shape[1]//k+1;xx=x0+(np.arange(w)+.5)*50;yy=y1-(np.arange(h)+.5)*50;YY,XX=np.meshgrid(yy,xx,indexing='ij')
    # der Rand zwischen zwei Gesteinen ist unregelmäßig, sonst sähe man die Punkte der Abfrage als Kästchen
    dx=300*np.sin(XX/410+YY/730)+200*np.sin(YY/270-XX/900);dy=300*np.sin(YY/390-XX/610)+200*np.sin(XX/310+YY/800);_,ix=cKDTree(np.array(X)).query(np.stack([(XX+dx).ravel(),(YY+dy).ravel()],1));ge=np.array([L.index(q[0]) for q in W],'u1')[ix].reshape(h,w);fe=np.array([q[1] for q in W],'u1')[ix].reshape(h,w)
    import cv2
    for q in hand:
        m=np.zeros((h,w),'u1');pl=np.array([[(X_-x0)/50,(y1-Y_)/50] for X_,Y_ in (T.transform(lo,la) for la,lo in q['umriss'])],np.int32);cv2.fillPoly(m,[pl],1);ge[m>0]=L.index(q['gestein']);fe[m>0]=q['fest']
    np.savez_compressed(A+'gestein.npz',gestein=ge,fest=fe,k=np.array(k));json.dump(L,open(A+'gestein_liste.json','w'),ensure_ascii=False);d1=np.asarray(dom[::k,::k])==1;q=ge[:d1.shape[0],:d1.shape[1]][d1];u=fe[:d1.shape[0],:d1.shape[1]][d1]
    print('Gestein',len(X),'Punkte',{L[i]:round(float((q==i).mean()),2) for i in range(len(L))},'Festigkeit 0 bis 3',np.round(np.bincount(u,minlength=4)/len(u),2).tolist())
if __name__=='__main__':rechnen(sys.argv[1])
