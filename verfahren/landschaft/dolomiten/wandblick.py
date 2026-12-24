"""Eine Wand von vorn aus dem Höhenmodell ansehen, um Routen darin zu setzen: python3 wandblick.py NN WAND aus.png   (Wände stehen in lage.json)
Jede Säule s (Meter entlang der Wand von links nach rechts) wird waagerecht von vorn abgetastet, für jede Höhe zählt der erste Punkt des Geländes, der so hoch ist."""
import sys,os,json,math,numpy as np
from scipy import ndimage as ndi
from pyproj import Transformer
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
class Wand:
    """links und rechts: zwei Punkte (Breite, Länge) VOR der Wand, von vorn gesehen. tief: wie weit in den Berg geschaut wird"""
    def __init__(s,z,aff,epsg,W):
        s.z=z;s.aff=aff;T=Transformer.from_crs(4326,epsg,always_xy=True);s.TI=Transformer.from_crs(epsg,4326,always_xy=True);s.T=lambda la,lo:T.transform(lo,la);a=np.array(T.transform(*W['links'][::-1]));b=np.array(T.transform(*W['rechts'][::-1]))
        s.L=float(np.hypot(*(b-a)));s.e=(b-a)/s.L;s.d=np.array([-s.e[1],s.e[0]]);s.a=a;s.tief=float(W.get('tief',500));s.t=np.arange(0,s.tief,2.)      # links nach rechts gesehen liegt der Berg links der Laufrichtung (gegen den Uhrzeiger)
    def hoehe(s,X,Y):return ndi.map_coordinates(s.z,[(Y-s.aff[5])/s.aff[4]-.5,(X-s.aff[2])/s.aff[0]-.5],order=1,mode='nearest')
    def saeule(s,q):
        p=s.a+s.e*q;X=p[0]+s.d[0]*s.t;Y=p[1]+s.d[1]*s.t;return X,Y,s.hoehe(X,Y)
    def fuss_kante(s,q,steil=52.):
        """steiler Teil der Säule (im Mittel über steil Grad): Stelle von Fuß und Oberkante"""
        X,Y,Z=s.saeule(q);g=np.r_[0,np.cumsum(np.diff(Z)-2*math.tan(math.radians(steil)))];mn=np.minimum.accumulate(g);b=int(np.argmax(g-mn));a=int(np.argmin(g[:b+1]));return a,b,X,Y,Z
    def punkt(s,q,z,von=0):
        """erster Punkt der Säule q, der mindestens z hoch ist"""
        X,Y,Z=s.saeule(q);k=np.flatnonzero(Z[von:]>=z);k=von+int(k[0]) if len(k) else int(np.argmax(Z));lo,la=s.TI.transform(X[k],Y[k]);return la,lo,float(Z[k])
    def bild(s,ds=4,dh=4):
        S=np.arange(0,s.L,ds);C=[s.saeule(q)[2] for q in S];z0=min(c.min() for c in C);z1=max(c.max() for c in C);h=np.arange(z0,z1,dh);T=np.full((len(h),len(S)),np.nan)
        for j,c in enumerate(C):
            m=np.maximum.accumulate(c)+1e-6*np.arange(len(c));v=np.interp(h,m,s.t);v[(h>m[-1])|(h<c[0])]=np.nan;T[:,j]=v
        return S,h,T
def zeichnen(w,aus,routen=(),titel=''):
    import matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as p
    S,h,T=w.bild();gy,gx=np.gradient(T,4.);n=np.sqrt(1+gx**2+gy**2);li=np.clip((.55-.5*gx*-1+.45*gy)/n,0,1.2);f,a=p.subplots(figsize=(max(8,len(S)*4/70),max(6,len(h)*4/70)));a.imshow(li,origin='lower',extent=(0,S[-1],h[0],h[-1]),cmap='gray',vmin=0,vmax=1);a.contour(S,h,T,levels=np.arange(0,w.tief,25),colors='c',linewidths=.35)
    for i,(n_,P) in enumerate(routen):P=np.array(P);a.plot(P[:,0],P[:,1],'-o',ms=3,lw=1.3,color=p.cm.tab20(i%20));a.text(P[len(P)//2,0],P[len(P)//2,1],n_,fontsize=8,color='yellow')
    a.set_xticks(range(0,int(S[-1])+1,50));a.tick_params(axis='x',rotation=90,labelsize=8);a.grid(alpha=.25);a.set_title(titel);p.tight_layout();p.savefig(aus,dpi=70);p.close()
def pruefbild(nr,name,aus):
    """die Wand mit allen Routen, die lage.json in sie setzt"""
    import laden
    A=os.path.expanduser('~/mm_arbeit/%02d/'%int(nr));z=np.load(A+'z.npy',mmap_mode='r');G=json.load(open(A+'gitter.json'))['ziel'];L=json.load(open(os.path.join(H,'lage.json'),encoding='utf8'));w=Wand(z,G,laden.konfig(nr)['epsg'],L['waende'][name]);R=[]
    for D in laden.recherche(nr):
        for r in D['routen']:
            e=L['routen'].get(r['id'])
            if e and (e.get('wand')==name or name in e.get('zeigen',[])):
                P=[]
                for p in r['wegpunkte'][e.get('fuss',1):]:x,y=w.T(p['lat'],p['lon']);P.append((float((x-w.a[0])*w.e[0]+(y-w.a[1])*w.e[1]),p['z']))
                R.append((r['name'][:22],P))
    zeichnen(w,aus,R,name)
if __name__=='__main__':
    if len(sys.argv)>4:pruefbild(sys.argv[1],sys.argv[2],sys.argv[3]);sys.exit()
    nr=sys.argv[1];A=os.path.expanduser('~/mm_arbeit/%02d/'%int(nr));z=np.load(A+'z.npy');G=json.load(open(A+'gitter.json'))['ziel'];L=json.load(open(os.path.join(H,'lage.json'),encoding='utf8'));zeichnen(Wand(z,G,32632,L['waende'][sys.argv[2]]),sys.argv[3],titel=sys.argv[2])
