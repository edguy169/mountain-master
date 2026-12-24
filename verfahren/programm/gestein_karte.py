"""Gestein und Festigkeit einer Karte an einer Stelle. In der Konfig unter gestein stehen standard und fest (0 fest, 1 meist fest, 2 brüchig, 3 sehr brüchig), dazu beliebig viele Zusätze, spätere gehen vor:
  linie      {punkte, nord, nord_fest}                       nördlich einer Linie das zweite Gestein
  flaechen   [{gestein, fest, umkreis:[lat,lon,m]}]          Kreis um einen Berg, bei mehreren gilt die nähere Mitte
             [{gestein, fest, boden:[...]}]                  Gestein nach dem Untergrund (Asche am Vulkan), wird beim Feld gesetzt (bau.py)
  gebiete    [{gestein, fest, umriss|umkreis, z:[von,bis], bankung, gelb}]   Umriss oder Kreis, auf Wunsch nur zwischen zwei Höhen. Ohne umriss und umkreis gilt die Höhe überall
  karte: true  dazu gestein.npz aus der freien geologischen Weltkarte (geologie.py), liegt unter den übrigen Angaben"""
import os,json,numpy as np,cv2
def namen(K,A=None):
    """Verzeichnis der Gesteine einer Karte. A ist der Arbeitsordner, dort liegt die Liste der geologischen Karte, wenn es eine gibt"""
    g=K['gestein'];n=json.load(open(A+'gestein_liste.json',encoding='utf8')) if A and os.path.exists(A+'gestein_liste.json') else [g['standard']]
    for q in ([dict(gestein=g['linie']['nord'])] if g.get('linie') else [])+(g.get('flaechen') or [])+(g.get('gebiete') or []):
        if q['gestein'] not in n:n.append(q['gestein'])
    return n
def gelb(K,A=None):
    """Platz des gelben, glatten Gesteins (Eintrag in flaechen ohne Ort), sonst 0"""
    q=next((q for q in K['gestein'].get('flaechen') or [] if not q.get('umkreis') and not q.get('boden')),None);return namen(K,A).index(q['gestein']) if q else 0
def karten(s):
    """(Gestein als Platz in namen, Festigkeit, Bankung ja oder nein) je Gitterpunkt, None wenn überall dasselbe liegt"""
    g_=s.K['gestein'];li=g_.get('linie');fl=[q for q in g_.get('flaechen') or [] if q.get('umkreis')];ge=g_.get('gebiete') or [];kf=s.A+'gestein.npz'
    if not (li or fl or ge or os.path.exists(kf)):return None
    na=namen(s.K,s.A);sh=s.z.shape;g=np.zeros(sh,'u1');f=np.full(sh,g_.get('fest',1),'u1');ba=np.zeros(sh,bool);res=s.res
    if os.path.exists(kf):
        q=np.load(kf);k=int(q['k']);g=s.raster(q['gestein'],k).astype('u1').copy();f=s.raster(q['fest'],k).astype('u1').copy()
    if li:
        q=sorted(s.lokal(la,lo) for la,lo in li['punkte']);yl=np.interp(np.arange(s.nx)*res,[a for a,_ in q],[b for _,b in q]);m=(np.arange(s.ny)[:,None]*res)<yl[None,:];g[m]=na.index(li['nord']);f[m]=li.get('nord_fest',2)
    if fl:
        best=np.full(sh,np.inf,'f4');yy,xx=np.ogrid[:s.ny,:s.nx]
        for q in fl:
            x,y=s.lokal(*q['umkreis'][:2]);d=np.sqrt((xx*res-x)**2+(yy*res-y)**2).astype('f4');m=(d<=q['umkreis'][2])&(d<best);g[m]=na.index(q['gestein']);f[m]=q['fest'];best[m]=d[m]
    for q in ge:
        if q.get('umriss'):
            m=np.zeros(sh,'u1');cv2.fillPoly(m,[np.array([[x/res,y/res] for x,y in (s.lokal(la,lo) for la,lo in q['umriss'])]).round().astype(np.int32).reshape(-1,1,2)],1);m=m>0
        elif q.get('umkreis'):
            x,y=s.lokal(*q['umkreis'][:2]);r=q['umkreis'][2]/res;yy,xx=np.ogrid[:s.ny,:s.nx];m=(yy-y/res)**2+(xx-x/res)**2<=r*r
        else:m=np.ones(sh,bool)
        if q.get('z'):m&=(s.z>=q['z'][0])&(s.z<q['z'][1])
        g[m]=na.index(q['gestein']);f[m]=q['fest'];ba[m]=bool(q.get('bankung'))
    return g,f,ba
