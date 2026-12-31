"""Was ein Vulkan zusätzlich braucht (Musterkarte Cotopaxi, Stück 110.1).
schaerfen()  zieht verwaschene Felswände in groben Höhen (30 m) wieder auf ihre echte Steilheit zusammen, ohne ihre Höhe zu ändern
kraterlinie() findet die Mitte der Kraterwand rundherum selbst aus den Höhen
eis_heute()  Gletscherumriss aus dem Archiv, beschnitten auf das, was die Satellitenbilder heute als Eis zeigen
asche()      Untergrund am Kegel: loses Material (Asche, Schlacke, Schutt) statt Fels, wo es flach genug dafür ist"""
import math,numpy as np
from scipy import ndimage as ndi
from scipy.spatial import cKDTree
def dicht(P,schritt=2.):
    """Linie (x,y in Metern) alle schritt Meter, dazu der Weg entlang der Linie"""
    P=np.asarray(P,'f8');s=np.r_[0,np.cumsum(np.hypot(*np.diff(P,axis=0).T))];q=np.arange(0,s[-1]+schritt/2,schritt);return np.stack([np.interp(q,s,P[:,0]),np.interp(q,s,P[:,1])],1),q
def schaerfen(z,res,P,halb,grad,weit,zu=False,auslauf=60.):
    """P: Mitte der Wand als Linie in Metern des Gitters (x nach Osten, y nach Süden). In den groben Höhen ist die Wand über 2 mal halb Meter Breite verwaschen.
    Der Streifen wird waagerecht auf die Breite zusammengezogen, die zu ihrer Höhe und der Steilheit grad gehört, was davor und dahinter liegt, rückt bis weit Meter
    Abstand nach. Alle Höhen kommen aus den Daten, nur der Ort verschiebt sich (höchstens halb Meter). An den Enden der Linie läuft das über auslauf Meter aus."""
    Q,s=dicht(P);hol=lambda x,y:ndi.map_coordinates(z,[y/res,x/res],order=1,mode='nearest')
    tan=np.gradient(ndi.gaussian_filter1d(Q,8,axis=0,mode='wrap' if zu else 'nearest'),axis=0);tan/=np.hypot(*tan.T)[:,None]+1e-9;nor=np.stack([tan[:,1],-tan[:,0]],1)
    H=np.abs(hol(*(Q+nor*halb).T)-hol(*(Q-nor*halb).T));H=ndi.gaussian_filter1d(H,6,mode='wrap' if zu else 'nearest');w=np.clip(H/2/math.tan(math.radians(grad)),1.,halb*.95)      # halbe Breite der echten Wand
    st=np.ones(len(Q)) if zu else np.clip(np.minimum(s,s[-1]-s)/auslauf,0,1)
    x0,y0=Q.min(0)-weit;x1,y1=Q.max(0)+weit;i0,i1=max(0,int(y0/res)),min(z.shape[0],int(y1/res)+2);j0,j1=max(0,int(x0/res)),min(z.shape[1],int(x1/res)+2);jj,ii=np.meshgrid(np.arange(j0,j1),np.arange(i0,i1));X,Y=jj*res,ii*res
    d,k=cKDTree(Q).query(np.stack([X.ravel(),Y.ravel()],1));d=d.reshape(X.shape);k=k.reshape(X.shape);wk=w[k];n=np.where(d<=wk,d*halb/wk,halb+(d-wk)*(weit-halb)/np.maximum(weit-wk,1e-3));n=d+(n-d)*st[k];n=np.where(d<weit,n,d);f=n/np.maximum(d,1e-6)
    qx,qy=Q[k][...,0],Q[k][...,1];neu=z.copy();neu[i0:i1,j0:j1]=np.where(d<weit,hol(qx+(X-qx)*f,qy+(Y-qy)*f),z[i0:i1,j0:j1]);return neu.astype('f4'),float(np.median(H[st>.9])) if (st>.9).any() else float(np.median(H))
def kraterlinie(z,res,mx,my,r0,r1,glatt=12):
    """geschlossene Linie um (mx,my): je Richtung der Abstand zwischen r0 und r1 Metern, bei dem es nach außen am steilsten bergauf geht"""
    a=np.radians(np.arange(0,360,3));r=np.arange(r0,r1+1,2.);X=mx+np.sin(a)[:,None]*r;Y=my-np.cos(a)[:,None]*r;Z=ndi.map_coordinates(z,[Y/res,X/res],order=1);g=ndi.gaussian_filter1d(np.gradient(Z,2.,axis=1),4,axis=1)
    # der beste geschlossene Weg: steil, und von Richtung zu Richtung höchstens wenige Meter Sprung
    n,m=g.shape;best=None
    kost=-g;C=kost.copy();
    for lauf in range(2):
        for i in range(n):
            v=C[i-1];C[i]=kost[i]+np.minimum.reduce([np.roll(v,q)+.01*abs(q)+(1e3 if False else 0) for q in range(-3,4)])
    j=int(C[-1].argmin());weg=[j]
    for i in range(n-2,-1,-1):
        c=[(C[i][(j+q)] if 0<=j+q<m else 1e9)+.01*abs(q) for q in range(-3,4)];j=j+int(np.argmin(c))-3;weg.append(j)
    R=ndi.gaussian_filter1d(r[np.array(weg[::-1])],glatt/6,mode='wrap');P=np.stack([mx+np.sin(a)*R,my-np.cos(a)*R],1);return np.vstack([P,P[:1]]),R
def formen(z,res,K,lokal):
    """alle Einträge aus formen in der Konfig nacheinander, Bericht je Wand"""
    B=[]
    for f in K.get('formen',[]):
        if f.get('krater'):
            P,R=kraterlinie(z,res,*lokal(*f['krater']),*f['radius']);zu=True
        else:P=[lokal(la,lo) for la,lo in f['linie']];zu=False
        z,H=schaerfen(z,res,P,f['halb'],f['grad'],f['weit'],zu);B.append((f['name'],round(H)));print('Nachgeformt',f['name'],'Wandhöhe in den Daten',round(H),'m, auf',f['grad'],'Grad'+(', Radius %d bis %d m'%(R.min(),R.max()) if zu else ''),flush=True)
    return z,B
def eis_heute(eis,bild,z,res,hell=.42,klein=20000.,zunge=(.145,.84)):
    """eis: Umriss aus dem Gletscherarchiv, bild: Mittel der Aufnahmen (rot, grün, blau). Eis bleibt, wo beides zusammenkommt. Flecken unter klein m² fallen weg, Löcher unter 3.000 m² werden geschlossen.
    zunge: blankes, schmutziges Eis am unteren Rand ist grau statt weiß. Es zählt mit, wenn es heller als der erste Wert ist, blau geteilt durch rot über dem zweiten liegt (Schutt und Asche sind bräunlich) und am hellen Eis hängt. None lässt es weg
    Konfig: vulkan.eis_heute true, false oder {"hell": .42, "zunge": [.145, .84], "klein": 20000}"""
    import cv2
    b=cv2.resize(bild.astype('f4').mean(2),(eis.shape[1],eis.shape[0]),interpolation=cv2.INTER_LINEAR);m=eis&(cv2.GaussianBlur(b,(0,0),10/res)>hell);m=ndi.binary_opening(m,np.ones((5,5)))
    if zunge:
        G=cv2.GaussianBlur(cv2.resize(bild.astype('f4'),(eis.shape[1],eis.shape[0]),interpolation=cv2.INTER_LINEAR),(0,0),15/res);n=max(3,int(round(45/res)));zu=ndi.binary_opening(eis&(G.mean(2)>zunge[0])&(G[...,2]>zunge[1]*np.maximum(G[...,0],.01)),np.ones((n,n)));del G
        lab,_=ndi.label(m|zu,np.ones((3,3)));ok=np.unique(lab[m]);m=np.isin(lab,ok[ok>0])
    lab,_=ndi.label(m);m&=np.bincount(lab.ravel())[lab]*res*res>=klein;lab,_=ndi.label(~m);m|=(np.bincount(lab.ravel())[lab]*res*res<3000)&(lab>0)&~m
    gy,gx=np.gradient(z,res);m&=np.hypot(gx,gy)<math.tan(math.radians(58));return m      # an den nachgeformten Wänden steht Fels
def asche(bo,z,steil,eis,K):
    """bo: Untergrund nach dem gemeinsamen Verfahren. Kahler Boden ohne Pflanzen ist an einem jungen Kegel Asche, Schlacke und Schutt, nackter Fels steht erst ab dem
    Schüttwinkel an (asche_bis Grad). Rücken aus alter Lava, die aus dem Hang heraustreten, bleiben schon ab lava_ab Grad Fels."""
    A=K['vulkan'];res=float(K['res']);form=ndi.gaussian_filter(z,15/res)-ndi.gaussian_filter(z,60/res);lava=(form>A.get('lava_hoch',3.))&(steil>A.get('lava_ab',28))
    m=(bo==0)&(steil<A.get('asche_bis',40))&~lava&~eis;bo[m]=1;hoch=z>A.get('gras_bis',4700);bo[hoch&np.isin(bo,(2,3))&(steil<A.get('asche_bis',40))]=1;bo[hoch&np.isin(bo,(2,3))]=0;return bo      # so hoch wächst nichts mehr, dunkle Schatten sehen im Bild wie Gras aus
def spalten(z,eis,bild,res,P):
    """Spalten ohne gemessene Fließgeschwindigkeit. Eis reißt, wo es über eine Kuppe oder eine Stufe fließt, und im Satellitenbild (10 m) sieht man Spaltenfelder als
    unruhige Streifen. Beides zusammen gibt eine Reihenfolge, die Anteile je Stufe stehen in der Konfig (P: anteil 0, 1, 2, der Rest ist 3). Flaches Eis hat höchstens
    wenige Spalten, ab 50 Grad ist es Eiswand. Die Risse laufen quer zum Hang. Randkluft wie in werkzeug/spalten.py."""
    h,w=z.shape;b=np.asarray(bild[:h,:w]).astype('f4').mean(2);b=np.pad(b,((0,h-b.shape[0]),(0,w-b.shape[1])),mode='edge');e=eis.astype('f4');G=ndi.gaussian_filter
    innen=ndi.binary_erosion(eis,iterations=2);ei=innen.astype('f4');mit=lambda a,s:G(a*ei,s)/np.maximum(G(ei,s),1e-3);hp=np.where(innen,b-mit(b,2.5),0);unruhe=np.sqrt(np.maximum(mit(hp*hp,4),0))/np.maximum(mit(b,4),.05)
    zs=G(z,50/res);gy,gx=np.gradient(zs,res);st=np.degrees(np.arctan(np.hypot(gx,gy)));kr=-(np.gradient(gx,res)[1]+np.gradient(gy,res)[0]);rang=lambda a:np.argsort(np.argsort(a[eis]))/max(int(eis.sum())-1,1)
    s=np.zeros(z.shape,'f4');s[eis]=.65*rang(unruhe)+.35*rang(kr);s=np.where(eis,G(s,2)/np.maximum(G(e,2),1e-3),0);q=np.quantile(s[eis],np.cumsum(P['anteil'][:3]));stufe=np.where(eis,np.digitize(s,q),0);stufe=np.where(st<12,np.minimum(stufe,1),stufe)
    fein=G(z,15/res);g2y,g2x=np.gradient(fein,res);s2=np.degrees(np.arctan(np.hypot(g2x,g2y)));stufe=np.where(s2>50,0,stufe);stufe=np.where(ndi.distance_transform_edt(eis)*res<80,np.minimum(stufe,2),stufe);ri=np.round((np.degrees(np.arctan2(-gx,gy))+90)%180)%180
    n=max(1,int(30/res));flach=eis&(s2<P.get('flach',36));lab,_=ndi.label(flach);flach&=np.bincount(lab.ravel())[lab]*res*res>40000;r,c=np.indices(z.shape).astype('f4')
    kluft=flach&ndi.binary_dilation(s2>P.get('steil',48),iterations=n)&(ndi.map_coordinates(z,[r+np.sign(g2y)*n,c+np.sign(g2x)*n],order=1,mode='nearest')>z+8)
    return dict(stufe=stufe.astype('u1'),richtung=ri,kluft=kluft)
