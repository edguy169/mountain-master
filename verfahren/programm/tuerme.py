"""Granitnadeln nach Beschreibung formen: python3 tuerme.py NN  (liest ~/mm_arbeit/NN/z_roh.npy, schreibt z.npy und turm.npz)
Das 30-m-Höhenmodell zeigt die Türme als runde Hügel, dem Fitz Roy fehlen dort 530 m und dem Cerro Torre 580 m. Deshalb steht jeder Turm in der Konfig (tuerme) mit
Gipfel und einem Querschnitt je Himmelsrichtung: Paare aus Abstand vom Gipfel und Höhe, aus den Höhen, Lagen und Steilheiten der Recherche. Ein Strich (null) am Ende heißt:
hier trifft der Turm das Höhenmodell. Zwischen den Richtungen wird der Umriss je Höhe überblendet, so entstehen Kanten, wo der Turm weiter hinausreicht.
Senkrechte Pfeiler und Rinnen und waagerechte Absätze kommen als festes Muster dazu, zum Gipfel hin schwächer. Außerhalb der Türme bleibt das Höhenmodell,
am Rand läuft der Unterschied weich aus."""
import sys,os,json,math,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit
DH=2.;UNTEN=math.tan(math.radians(62))
def rausch1(x,saat,periode):      # glattes Zufallsmuster auf einem Kreis (periode Stuetzstellen)
    r=np.random.default_rng(saat).uniform(-1,1,periode);i=np.floor(x).astype(int);f=x-i;f=f*f*(3-2*f);return r[i%periode]*(1-f)+r[(i+1)%periode]*f
def rausch2(x,y,saat):      # glattes Zufallsmuster in der Ebene, -1 bis 1
    import cv2
    x0,y0=np.floor(x.min())-1,np.floor(y.min())-1;r=np.random.default_rng(saat).uniform(-1,1,(int(y.max()-y0)+3,int(x.max()-x0)+3)).astype('f4');return ndi.map_coordinates(r,[y-y0,x-x0],order=3,mode='nearest')
def turm(t,X,Y,zdem,res,n):
    """Höhe des Turms auf einem Fenster, dazu ob der Punkt im Fuß liegt. X, Y Meter vom Gipfel nach Osten und Norden"""
    zg=float(t['z']);AZ=[];R=[];FUSS=[];FD=[];hmin=min(q[1] for _,p in t['profil'] for q in p if q[1] is not None)-700;hh=np.arange(zg,hmin,-DH)
    for az,p in t['profil']:
        p=[list(q) for q in p];a=math.radians(az)
        if p[-1][1] is None:p[-1][1]=min(zdem(p[-1][0]*math.sin(a),p[-1][0]*math.cos(a)),p[-2][1]-2.)
        d=np.array([0.]+[q[0] for q in p]);z=np.array([zg]+[q[1] for q in p],float);z=np.minimum.accumulate(z)-1e-3*np.arange(len(z));z[0]=zg
        FUSS.append(z[-1]);FD.append(d[-1]);d=np.r_[d,d[-1]+(z[-1]-hmin+50)/UNTEN];z=np.r_[z,hmin-50];AZ.append(az);R.append(np.interp(-hh,-z,d))
    AZ=np.array(AZ,float);R=np.array(R);k=360;w=np.arange(k,dtype=float);ap=np.r_[AZ[-1]-360,AZ,AZ[0]+360];ii=np.searchsorted(ap,w,side='right')-1;f=(w-ap[ii])/(ap[ii+1]-ap[ii]);RP=np.vstack([R[-1:],R,R[:1]]);RR=RP[ii]*(1-f)[:,None]+RP[ii+1]*f[:,None]      # Umriss je Grad und Hoehe
    fp=np.r_[FD[-1],FD,FD[0]];ff=fp[ii]*(1-f)+fp[ii+1]*f;RR=ndi.gaussian_filter1d(RR,2.,axis=0,mode='wrap')
    # Muster: Pfeiler und Rinnen (senkrecht, ueber die Hoehe durchgehend, leicht wandernd), Absaetze (waagerecht)
    tief=np.clip((zg-hh)/120.,0,1)[None,:];rm=np.maximum(RR.mean(1).mean(),60.);saat=int(1000*abs(t['lat']*7+t['lon']))%100000
    m1=max(6,int(2*math.pi*rm/60.));m2=max(10,int(2*math.pi*rm/28.));wd=.25*np.sin(hh/90.)[None,:]
    ph=lambda m:(w[:,None]*m/360.+wd)%m
    muster=2.5*rausch1(ph(m1),saat+1,m1)+1.*rausch1(ph(m2),saat+2,m2)
    li=np.interp(hh,np.arange(hmin-100,zg+100,38.)[::1],np.cumsum(np.random.default_rng(saat+3).uniform(-1,1,len(np.arange(hmin-100,zg+100,38.))))*0+np.random.default_rng(saat+3).uniform(-1,1,len(np.arange(hmin-100,zg+100,38.))));absatz=4.*li[None,:]*(.6+.4*rausch1((w*9/360.)[:,None]%9,saat+4,9))
    # Absaetze und Schultern: in echt schraeg und unregelmaessig, nie eine waagerechte Platte. Der Umriss wird ueber die Hoehe verschliffen (je Himmelsrichtung verschieden stark) und rund um den Turm in der Hoehe verschoben.
    # Gipfel (oberste 40 m) und Fuss bleiben, wo sie sind
    ob=np.clip((zg-hh-40)/160.,0,1)[None,:];g1=ndi.gaussian_filter1d(RR,11.,axis=1,mode='nearest');g2=ndi.gaussian_filter1d(RR,26.,axis=1,mode='nearest');mw=.5+.5*rausch1((w*7/360.)[:,None]%7,saat+5,7);fl=np.gradient(RR,DH,axis=1)>1/math.tan(math.radians(48));fl=np.clip(ndi.gaussian_filter(ndi.maximum_filter1d(fl.astype('f4'),31,axis=1),(3,9),mode=('wrap','nearest'))*1.4,.12,1);ob2=ob*fl;RR=RR*(1-ob2)+(g1*(1-mw)+g2*mw)*ob2      # nur wo ein Absatz ist, steile Waende behalten ihre Kanten
    hub=(26.*rausch1(w*5/360.,saat+6,5)+16.*rausch1(w*13/360.,saat+7,13)+8.*rausch1(w*31/360.,saat+8,31));fw_=np.clip((ff[:,None]-RR)/120.,0,1)*ob;RR=np.array([np.interp(np.arange(len(hh))+hub[n_]*fw_[n_]/DH*n,np.arange(len(hh)),q) for n_,q in enumerate(RR)])
    unten=np.clip((RR<ff[:,None])*1.,0,1);nah=np.clip((ff[:,None]-RR)/40.,0,1)*unten      # am Fuss laeuft das Muster aus
    RR=np.maximum(RR+(muster+absatz)*tief*nah*np.clip(RR/45.,0,1)*n,RR*.55);RR=np.maximum.accumulate(RR,1)+1e-4*np.arange(len(hh))[None,:]
    # Pfeiler, Kanten und Rinnen des Granits: der Ort wird verzogen, ueberall gleich auf jeder Hoehe, deshalb laufen sie senkrecht durch die Wand. Am Gipfel und am Fuss schwaecher
    D0=np.hypot(X,Y);W0=np.degrees(np.arctan2(X,Y))%360;rf=np.interp(W0,np.arange(k+1),np.r_[ff,ff[0]]);st=np.clip(D0/60.,0,1)*np.clip((rf-D0)/70.,0,1)*n;VX=np.zeros(X.shape);VY=np.zeros(X.shape)
    for q,(la_,am_) in enumerate(((150.,15.),(70.,9.),(32.,4.5))):VX+=am_*rausch2(X/la_,Y/la_,saat+20+q);VY+=am_*rausch2(X/la_,Y/la_,saat+40+q)
    XF,YF=X,Y;X=X+VX*st;Y=Y+VY*st
    D=np.hypot(X,Y);W=np.degrees(np.arctan2(X,Y))%360;w0=np.floor(W).astype(int)%k;fw=(W-np.floor(W)).astype('f8');Z=np.full(X.shape,-1e9);o=np.argsort(w0.ravel(),kind='stable');ws=w0.ravel()[o];g=np.searchsorted(ws,np.arange(k+1));ZR=np.empty(X.size);DR=D.ravel();FW=fw.ravel()
    for q in range(k):
        s=o[g[q]:g[q+1]]
        if not len(s):continue
        a_=np.interp(DR[s],RR[q],hh);b_=np.interp(DR[s],RR[(q+1)%k],hh);ZR[s]=a_*(1-FW[s])+b_*FW[s]
    ZR=ZR.reshape(X.shape);wg=np.clip((zg-ZR-40)/220.,0,1)*np.clip((rf-D0)/90.,0,1)*n;ZR=ZR+wg*(15.*rausch2(XF/95.,YF/95.,saat+60)+7.*rausch2(XF/38.,YF/38.,saat+61))      # auch in der Flaeche geneigt und buckelig
    return ZR,D0<=rf
def formen(nr,z):
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);TU=[t for t in K['tuerme'] if 'profil' in t];G=json.load(open(A+'gitter.json'));x0,y1,res=G['ziel'][2],G['ziel'][5],float(K['res']);T=Transformer.from_crs(4326,K['epsg'],always_xy=True);z=z.astype('f4').copy();ny,nx=z.shape
    def fenster(la,lo,r):
        X,Y=T.transform(lo,la);c=(X-x0)/res-.5;i=(y1-Y)/res-.5;i0,i1,j0,j1=max(0,int(i-r/res)),min(ny,int(i+r/res)+1),max(0,int(c-r/res)),min(nx,int(c+r/res)+1);yy,xx=np.mgrid[i0:i1,j0:j1];return (slice(i0,i1),slice(j0,j1)),(xx-c)*res,(i-yy)*res,(i,c)
    def drin(q,r):      # liegt der Turm auf diesem Gitter? (bei einer Probe oft nicht)
        X,Y=T.transform(q['lon'],q['lat']);return -r<X-x0<nx*res+r and -r<y1-Y<ny*res+r
    TU=[t for t in TU if drin(t,0)];K['gipfel_anheben']=[q for q in K.get('gipfel_anheben',[]) if drin(q,0)]
    for q in K.get('gipfel_anheben',[]):      # benannte Nebengipfel: runder Aufsatz bis zur Hoehe der Karte
        sl,X,Y,_=fenster(q['lat'],q['lon'],400);sub=z[sl];nah=np.hypot(X,Y)<130;i,j=np.unravel_index(np.argmax(np.where(nah,sub,-1e9)),sub.shape);d=q['z']-float(sub[i,j])
        if 5<d<300:
            r=np.hypot(X-X[i,j],Y-Y[i,j]);b=max(45.,d*.55);z[sl]=sub+(d*np.exp(-(r/b)**1.35)).astype('f4')
        print('Nebengipfel',q['name'],'fehlten',round(d),'m',flush=True)
    if not TU:e=np.zeros(z.shape,bool);np.savez_compressed(A+'turm.npz',wer=e.astype('u1'),fuss=e,eis=e,pilz=e);return z
    basis=z.copy();oben=np.full(z.shape,-1e9,'f4');fuss=np.zeros(z.shape,bool);wer=np.zeros(z.shape,'u1');eis=np.zeros(z.shape,bool);pilz=np.zeros(z.shape,bool)
    for n,t in enumerate(TU,1):
        r=max(q[0] for _,p in t['profil'] for q in p)+30;sl,X,Y,(ci,cj)=fenster(t['lat'],t['lon'],r);zdem=lambda x,y:float(ndi.map_coordinates(basis,[[ci-y/res],[cj+x/res]],order=1)[0])
        Z,F=turm(t,X,Y,zdem,res,float(K.get('turm_muster',1.)));neu=Z>oben[sl];oben[sl]=np.where(neu,Z,oben[sl]);wer[sl]=np.where(neu&F,n,wer[sl]);fuss[sl]|=F
        W=np.degrees(np.arctan2(X,Y))%360;D=np.hypot(X,Y)
        if t.get('kappe'):eis[sl]|=(D<=t['kappe']*1.9);pilz[sl]|=(D<=t['kappe']*1.9)      # Gipfel aus Raueis und Eispilzen
        zn=70*rausch2(X/80.,Y/80.,91)+30*rausch2(X/25.,Y/25.,92)      # der Eisrand verlaeuft unregelmaessig
        for a,b in t.get('eis') or []:eis[sl]|=F&(W>=a)&(W<=b)&(D<680+zn)&(Z>=t['z']-650+zn)&neu;pilz[sl]|=F&(W>=a)&(W<=b)&(D<330)&(Z>=t.get('pilz_ab',t['z']-280))&neu      # vereiste Seiten (Westseite des Cerro Torre)
    neu=np.where(fuss,oben,basis);dd=np.where(fuss,oben-basis,0);rand=fuss&~ndi.binary_erosion(fuss);sm=ndi.gaussian_filter(np.where(rand,dd,0),4);sw=ndi.gaussian_filter(rand.astype('f4'),4);dg=np.where(sw>1e-6,sm/np.maximum(sw,1e-6),0)
    # am Fuss: der Unterschied zum Hoehenmodell laeuft aus wie eine gespannte Haut (Laplace mit Abklingen, mal ueber 50 m, mal ueber 140 m, damit der Fuss unregelmaessig ist), gerechnet auf 10 m
    from scipy.sparse import coo_matrix
    from scipy.sparse.linalg import spsolve
    dist,ix=ndi.distance_transform_edt(~fuss,return_indices=True);dist=dist*res;h2,w2=ny//2,nx//2;fk=fuss[:h2*2,:w2*2].reshape(h2,2,w2,2).any((1,3));_,ik=ndi.distance_transform_edt(~rand,return_indices=True);wk=dg[ik[0],ik[1]][:h2*2,:w2*2].reshape(h2,2,w2,2).mean((1,3));del ik
    un=(~fk)&(ndi.distance_transform_edt(~fk)*2*res<700);nr_=np.full((h2,w2),-1,np.int64);nr_[un]=np.arange(un.sum());ii,jj=np.nonzero(un);c0=np.arange(len(ii));yq,xq=ii*2*res,jj*2*res;k2=(2*res/(95.+45.*rausch2(xq/130.,yq/130.,77)))**2;R_=[c0];C_=[c0];V_=[4+k2];rs=np.zeros(len(ii))
    for di,dj in ((1,0),(-1,0),(0,1),(0,-1)):
        a_,b_=np.clip(ii+di,0,h2-1),np.clip(jj+dj,0,w2-1);m_=nr_[a_,b_]>=0;R_.append(c0[m_]);C_.append(nr_[a_,b_][m_]);V_.append(np.full(int(m_.sum()),-1.));q_=fk[a_,b_];rs[q_]+=wk[a_,b_][q_]
    U=np.where(fk,wk,0).astype('f8');U[un]=spsolve(coo_matrix((np.concatenate(V_),(np.concatenate(R_),np.concatenate(C_))),shape=(len(ii),len(ii))).tocsr(),rs)
    auss=~fuss&(dist<700);i_,j_=np.nonzero(auss);neu[i_,j_]=basis[i_,j_]+ndi.map_coordinates(U,[(i_-.5)/2,(j_-.5)/2],order=1,mode='nearest')
    schmal=ndi.gaussian_filter(neu,1.0);naht=(dist>0)&(dist<40)|(ndi.distance_transform_edt(fuss)*res<12)&fuss;neu=np.where(naht,schmal,neu).astype('f4')
    for t in TU:      # die Gipfel haben genau ihre Hoehe
        sl,X,Y,(ci,cj)=fenster(t['lat'],t['lon'],12);neu[sl]=np.maximum(neu[sl],np.where(np.hypot(X,Y)<=6,t['z']-np.hypot(X,Y)*.3,-1e9));neu[int(round(ci)),int(round(cj))]=t['z']
    np.savez_compressed(A+'turm.npz',wer=wer,fuss=fuss,eis=eis,pilz=pilz);print('Türme',len(TU),'Fläche km²',round(float(fuss.sum())*res*res/1e6,2),'höchste Hebung',round(float((neu-z).max())),'tiefste Senkung',round(float((neu-z).min())),flush=True)
    return neu
def eis_setzen(nr):
    """Das Gletscherarchiv zählt die Türme samt ihren Felswänden zum Eis. An den Türmen ist Eis nur auf flachen Absätzen (unter 45 Grad), auf den Gipfelpilzen und an der Westseite des Cerro Torre"""
    A=arbeit(nr);roh=A+'eis_roh.npy'
    if not os.path.exists(roh):os.replace(A+'eis.npy',roh)
    from skimage.morphology import remove_small_objects
    e=np.load(roh).astype(bool);t=np.load(A+'turm.npz');z=np.asarray(np.load(A+'z.npy',mmap_mode='r'));res=float(konfig(nr)['res']);f=t['fuss'];zg=ndi.gaussian_filter(z,2.5);gy,gx=np.gradient(zg,res);st=np.degrees(np.arctan(np.hypot(gx,gy)))
    # Schnee haelt sich am Turm nur, wo es flach genug ist und er liegen bleibt: in Mulden und unter Waenden bis rund 45 Grad, auf Ruecken und Kanten nur bis rund 30 Grad, dazu unregelmaessig
    mul=np.clip((ndi.gaussian_filter(z,9)-zg)/12.,-1,1);r=ndi.gaussian_filter(np.random.default_rng(9).normal(0,1,z.shape).astype('f4'),3);r/=r.std();flach=st<37+8*mul+3*r
    s=f&(e&flach);s=remove_small_objects(ndi.binary_opening(s,np.ones((3,3))),max_size=int(1200/res/res));e=np.where(f,s,e)|t['eis'];np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),'davon an Türmen',round(float((e&f).sum())*res*res/1e6,2),flush=True)
if __name__=='__main__':
    nr=sys.argv[1];A=arbeit(nr);z=formen(nr,np.load(A+'z_roh.npy'));np.save(A+'z.npy',z.astype('f4'));eis_setzen(nr)
