"""Baut ein Massiv: python3 verfahren/bau.py NN   (Schritte 2 bis 5 aus BAUPLAN.md, Schritt 1 ist laden.py)
Gelaende von oben als ein Netz, steile Waende zusaetzlich als Wandnetz von vorn (Saeule entlang des Wandfusses mal Hoehe).
Jeder Punkt des Gelaendes und jeder Punkt jedes Wandnetzes hat genau ein Feld."""
import sys,os,json,gzip,struct,ctypes,glob,numpy as np,cv2
from scipy import ndimage as ndi
from scipy.spatial import cKDTree
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit,laden
import form
from pyproj import Transformer
L=ctypes.CDLL(os.path.join(H,'kern.so'))
FP=np.ctypeslib.ndpointer(np.float32,flags='C');IP=np.ctypeslib.ndpointer(np.int32,flags='C')
L.felder.argtypes=[ctypes.c_int,ctypes.c_int,FP,FP,FP,FP,FP,FP,IP,FP,FP,IP,ctypes.c_int,ctypes.c_float,ctypes.c_int,ctypes.c_int];L.felder.restype=ctypes.c_int
L.steinschlag.argtypes=[ctypes.c_int,ctypes.c_int,FP,ctypes.c_float,FP,FP,ctypes.c_int,ctypes.c_uint32]
BODEN=["Fels","Geröll","Wiese","Wald","Firn","Eis","Moräne","Wasser","Weg"]
BAUSTEIN=["Weg und Geröll","Flacher Gletscher","Gletscherbruch","Randkluft","Firnhang","Firngrat","Eiswand","Rinne","Steiles und dünnes Eis","Raueis und Eispilz","Leichter Fels","Felsgrat","Platte","Riss","Kamin","Verschneidung","Steile Wand","Dach und Überhang","Quergang","Fels mit Schnee und Eis"]
ART=["Wanderweg","Gehgelände","Klettern","Wasser"];FEST=["fest","normal","brüchig","sehr brüchig"];HERK=["gemessen","belegt","berechnet","geschätzt"]
f32=lambda a:np.ascontiguousarray(a,np.float32)
STEIN=(8.,30.,90.)   # Grenzen der Steinlast fuer die drei Stufen der Anzeige, fuer alle Massive gleich (noch nicht an Unfallzahlen geeicht)
def rausch(a,b,saat):
    ia=np.floor(a);ib=np.floor(b);fa=a-ia;fb=b-ib;fa=fa*fa*(3-2*fa);fb=fb*fb*(3-2*fb)
    hsh=lambda i,j:(np.sin(i*127.1+j*311.7+saat*74.7)*43758.5453)%1
    return (hsh(ia,ib)*(1-fa)+hsh(ia+1,ib)*fa)*(1-fb)+(hsh(ia,ib+1)*(1-fa)+hsh(ia+1,ib+1)*fa)*fb
def wert_fels(steil,griffe):
    """Konzept, Wie schwer ein Feld ist: Steilheit gibt den Grundwert, Griffe verschieben ihn"""
    g=np.select([steil<=35,steil<=45,steil<=60,steil<68,steil<=75,steil<83,steil<=89.5],[1,2,3,4,5,6,7],8)
    v=np.select([griffe==1,griffe==2,griffe==4,griffe==5],[-2,-1,1,np.where(steil>=85,3,2)],0)
    return np.clip(g+v,1,8).astype('u1')
class Massiv:
    def __init__(s,nr):
        s.K=konfig(nr);s.A=arbeit(nr);s.res=float(s.K['res']);g=json.load(open(s.A+'gitter.json'));s.aff=g['ziel']
        s.z=np.load(s.A+'z.npy').astype('f4');s.ny,s.nx=s.z.shape
        s.T=Transformer.from_crs(4326,s.K['epsg'],always_xy=True);s.TI=Transformer.from_crs(s.K['epsg'],4326,always_xy=True)
    def lokal(s,lat,lon):
        X,Y=s.T.transform(lon,lat);a=s.aff;return ((X-a[2])/a[0]-.5)*s.res,((Y-a[5])/a[4]-.5)*s.res
    def welt(s,x,y):
        a=s.aff;lon,lat=s.TI.transform((x/s.res+.5)*a[0]+a[2],(y/s.res+.5)*a[4]+a[5]);return lat,lon
    def zbei(s,x,y):return ndi.map_coordinates(s.z,[np.asarray(y)/s.res,np.asarray(x)/s.res],order=1,mode='nearest')
    # ---------- Gelaende von oben ----------
    def gelaende(s):
        K=s.K;z=s.z;res=s.res;gy,gx=np.gradient(z,res);s.steil=np.degrees(np.arctan(np.hypot(gx,gy))).astype('f4')
        nz=1/np.sqrt(1+gx*gx+gy*gy);s.n=(f32(-gx*nz),f32(-gy*nz),f32(nz));s.richt=(np.degrees(np.arctan2(-gx,gy))%360).astype('f4')
        bo=np.zeros(z.shape,'u1')
        if os.path.exists(s.A+'bild.npy'):
            b=np.load(s.A+'bild.npy')[:s.ny,:s.nx];r,g,bl=b[...,0],b[...,1],b[...,2];hell=(r+g+bl)/3;exg=(2*g-r-bl)/(r+g+bl+1e-6)
            veg=exg>.03;bo[veg&(hell<np.percentile(hell[veg],60) if veg.any() else False)]=3;bo[veg&(bo==0)]=2;bo[(~veg)&(s.steil>25)&(s.steil<38)&(hell<np.percentile(hell,50))]=1
            bo[s.steil>45]=0;bo=cv2.medianBlur(bo,5);s.bild=b
        else:s.bild=None
        s.hat_wasser=False
        if os.path.exists(s.A+'osm.json'):
            o=json.load(open(s.A+'osm.json'));pl=lambda l:np.array([[x/res,y/res] for x,y in (s.lokal(la,lo) for la,lo in l)],np.int32).reshape(-1,1,2)
            w=np.zeros(z.shape,'u1')
            for f in o.get('wasser_flaechen',[]):cv2.fillPoly(w,[pl(f)],1)
            for f in o.get('wasser_linien',[]):
                if f.get('art') in('river',):cv2.polylines(w,[pl(f['linie'])],False,1,3)
            bo[(w>0)&(s.steil<20)]=7;s.hat_wasser=True;w[:]=0
            for f in o.get('wege',[]):cv2.polylines(w,[pl(f['linie'])],False,1,2)
            bo[(w>0)&(bo!=7)&(s.steil<50)]=8;s.orte_osm=o.get('punkte',[])
        s.boden=bo
        c=ndi.gaussian_filter(z,8/res)-ndi.gaussian_filter(z,32/res);g=(c>4.5)&(c>=.75*ndi.maximum_filter(c,5))&(bo<7)
        lab,n=ndi.label(g,np.ones((3,3)));cnt=np.bincount(lab.ravel());g&=cnt[lab]>=25;s.grat=ndi.binary_dilation(g,ndi.generate_binary_structure(2,1))&(bo<7)   # rund 12 m breit und zusammenhaengend
    # ---------- Wandnetz von vorn ----------
    def wand(s,W,wi):
        res=s.res;ds=dh=4.;P=np.array([s.lokal(la,lo) for la,lo in W['fuss']]);seg=np.hypot(*np.diff(P,axis=0).T);cum=np.r_[0,np.cumsum(seg)];s0=cum[W.get('null_ecke',0)]
        ss=np.arange(0,cum[-1],ds);k=np.clip(np.searchsorted(cum,ss,side='right')-1,0,len(P)-2);t=((ss-cum[k])/seg[k])[:,None];pts=P[k]+(P[k+1]-P[k])*t
        tan=np.gradient(ndi.uniform_filter1d(pts,int(W.get('glatt_m',500)/ds)|1,axis=0,mode='nearest'),axis=0);tan/=np.hypot(tan[:,0],tan[:,1])[:,None];nor=np.stack([tan[:,1],-tan[:,0]],1)
        if np.median(s.zbei(*(pts+nor*40).T)-s.zbei(*(pts-nor*40).T))<0:nor=-nor
        tt=np.arange(-60,700,1.);X=pts[:,0,None]+nor[:,0,None]*tt;Y=pts[:,1,None]+nor[:,1,None]*tt;Z=s.zbei(X,Y).astype('f8')
        nu=len(ss);aus=(X<0)|(Y<0)|(X>(s.nx-1)*res)|(Y>(s.ny-1)*res)
        aus|=Z<np.maximum.accumulate(Z,1)-30;aus=np.maximum.accumulate(aus,1);kante_schnitt=np.zeros(nu,bool)
        fa=np.full(nu,np.nan);fb=np.full(nu,np.nan);ia=np.zeros(nu,int);ib=np.zeros(nu,int);kk=np.tan(np.radians(55))
        for u in range(nu):
            m=int(np.argmax(aus[u])) if aus[u].any() else len(tt)
            if m<40:continue
            G=np.r_[0,np.cumsum(np.diff(Z[u,:m])-kk)];mn=np.minimum.accumulate(G);b=int(np.argmax(G-mn));a=int(np.argmin(G[:b+1]))
            if Z[u,b]-Z[u,a]<80:continue
            ia[u],ib[u]=a,b;fa[u],fb[u]=Z[u,a],Z[u,b];kante_schnitt[u]=(b>=m-3)and m<len(tt)
        ok=np.isfinite(fa)
        if ok.sum()<10:return None
        h0=np.floor(np.nanmin(fa)/dh)*dh;nv=int(np.ceil((np.nanmax(fb)-h0)/dh))+1;hh=h0+np.arange(nv)*dh
        WX=np.full((nv,nu),np.nan,'f4');WY=WX.copy();WT=WX.copy()
        for u in np.flatnonzero(ok):
            a,b=ia[u],ib[u];zz=np.maximum.accumulate(Z[u,a:b+1])+1e-4*np.arange(b-a+1);sel=(hh>=fa[u])&(hh<=fb[u]);tv=np.interp(hh[sel],zz,tt[a:b+1])
            WX[sel,u]=pts[u,0]+nor[u,0]*tv;WY[sel,u]=pts[u,1]+nor[u,1]*tv;WT[sel,u]=tv
        g=np.isfinite(WX);WZ=np.broadcast_to(hh[:,None],WX.shape).astype('f4')
        # wo sich Saeulen doch ueberholen, zaehlt die Wand nicht doppelt
        vor=np.zeros(WX.shape,bool);vor[:,1:]=((WX[:,1:]-WX[:,:-1])*tan[1:,0]+(WY[:,1:]-WY[:,:-1])*tan[1:,1])<.4;g&=~np.nan_to_num(vor,nan=0).astype(bool);WX[~g]=np.nan;WY[~g]=np.nan;WT[~g]=np.nan
        # nur der Teil der Wand, in dem Routen laufen (s_bereich). Dann fehlende Saeulen und Loecher aus den Nachbarn und dem Hoehenmodell auffuellen,
        # denn an Ecken der Fusslinie faellt sonst echter Fels aus der Wand von vorn
        sv=ss-s0;ber=W.get('s_bereich')
        if ber:
            aus_s=(sv<ber[0])|(sv>ber[1]);g[:,aus_s]=False;WX[:,aus_s]=np.nan;WY[:,aus_s]=np.nan;WT[:,aus_s]=np.nan
        for durchgang in range(2):
            hat=g.any(0);cols=np.flatnonzero(hat)
            if len(cols)<2:break
            unten=g.argmax(0).astype('f8');oben=(nv-1-g[::-1].argmax(0)).astype('f8');alle=np.arange(cols[0],cols[-1]+1)
            soll=np.zeros(g.shape,bool);vv=np.arange(nv)[:,None];soll[:,alle]=(vv>=np.round(np.interp(alle,cols,unten[cols]))[None,:])&(vv<=np.round(np.interp(alle,cols,oben[cols]))[None,:]);fehl=soll&~g
            if not fehl.any():break
            for v in np.flatnonzero(fehl.any(1)):
                k=np.flatnonzero(g[v])
                if len(k)<2:continue
                f=np.flatnonzero(fehl[v]);f=f[(f>k[0])&(f<k[-1])];WX[v,f]=np.interp(f,k,WX[v,k]);WY[v,f]=np.interp(f,k,WY[v,k])
            neu=fehl&np.isfinite(WX)
            if not neu.any():break
            vi,ui=np.nonzero(neu);tq=np.arange(-40,41,1.);PX=WX[vi,ui][:,None]+nor[ui,0][:,None]*tq;PY=WY[vi,ui][:,None]+nor[ui,1][:,None]*tq;PZ=np.maximum.accumulate(s.zbei(PX,PY),1);j=np.argmin(np.abs(PZ-hh[vi][:,None]),1)
            WX[vi,ui]=PX[np.arange(len(vi)),j];WY[vi,ui]=PY[np.arange(len(vi)),j];g|=neu;WT[neu]=np.nanmedian(WT)
            if True:
                daneben=np.abs(PZ[np.arange(len(vi)),j]-hh[vi])>3;rnd=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0);w_=daneben&rnd[vi,ui];g[vi[w_],ui[w_]]=False;WX[vi[w_],ui[w_]]=np.nan;WY[vi[w_],ui[w_]]=np.nan
        for v in range(nv):      # schmale Schlitze in einer Zeile (bis 5 Punkte) schliessen
            k=np.flatnonzero(g[v])
            if len(k)<2:continue
            for a_,b_ in zip(k[:-1],k[1:]):
                if 1<b_-a_<=6:
                    f=np.arange(a_+1,b_);WX[v,f]=np.interp(f,[a_,b_],[WX[v,a_],WX[v,b_]]);WY[v,f]=np.interp(f,[a_,b_],[WY[v,a_],WY[v,b_]]);WT[v,f]=WT[v,a_];g[v,f]=True
        for _ in range(5):      # mehrmals, weil nach dem Wegnehmen neue Randpunkte entstehen
            ii=np.clip(np.floor(np.nan_to_num(WY)/res).astype(int),0,s.ny-2);jj=np.clip(np.floor(np.nan_to_num(WX)/res).astype(int),0,s.nx-2);q4=np.stack([s.z[ii,jj],s.z[ii+1,jj],s.z[ii,jj+1],s.z[ii+1,jj+1]])
            weg=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0)&((hh[:,None]<q4.min(0)-6)|(hh[:,None]>q4.max(0)+6));g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan      # Randpunkte muessen auf der Gelaendeflaeche liegen
        cl,nc=ndi.label(g)      # nur das groesste zusammenhaengende Stueck ist die Wand, einzelne Stuecke daneben bleiben Gelaende
        if nc>1:
            gr=np.bincount(cl.ravel());gr[0]=0;weg=g&(cl!=gr.argmax());g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan
        # Flaechenrichtung, Steilheit und Groesse je Punkt
        def abl(A,ax):
            B=np.where(g,A,np.nan);d=np.full(A.shape,np.nan,'f4');sl=[slice(None)]*2
            v=np.moveaxis(B,ax,0);o=np.moveaxis(d,ax,0);o[1:-1]=(v[2:]-v[:-2])/2;e=np.isnan(o[1:-1]);o[1:-1][e]=(v[2:]-v[1:-1])[e];e=np.isnan(o[1:-1]);o[1:-1][e]=(v[1:-1]-v[:-2])[e];o[0]=v[1]-v[0];o[-1]=v[-1]-v[-2];return np.nan_to_num(d)
        dux,duy=abl(WX,1),abl(WY,1);dvx,dvy=abl(WX,0),abl(WY,0);duz=0*dux;dvz=np.full(WX.shape,dh,'f4')
        dux[(dux==0)&(duy==0)]=1e-3;cx=duy*dvz-duz*dvy;cy=duz*dvx-dux*dvz;cz=dux*dvy-duy*dvx;ln=np.sqrt(cx*cx+cy*cy+cz*cz)+1e-6
        steil=np.degrees(np.arccos(np.clip(np.abs(cz)/ln,0,1))).astype('f4');steil[~g]=0;pix=np.sqrt(np.clip(ln,4,400)).astype('f4')
        st_gl=ndi.uniform_filter(np.where(g,steil,70),5);tg=np.where(g,WT,np.nan);tf=np.where(g,WT,np.nanmedian(WT))
        form=ndi.gaussian_filter1d(tf,3,axis=1)-ndi.gaussian_filter1d(tf,12,axis=1)     # tiefer als die Umgebung = Verschneidung, weiter vorn = Pfeiler
        kl=np.ones(WX.shape,np.int32);kl[st_gl<52]=2   # Risse, Verschneidungen und Pfeiler sind Eigenschaften des Felds, keine eigenen Felder
        riss=rausch(((ss-s0)[None,:]+0*WZ)/14,WZ/170,s.K['nr']+wi)*.75+rausch(((ss-s0)[None,:]+0*WZ)/45,WZ/60,s.K['nr']+9)*.25;w_riss=riss
        ar=g&(form<-9)&(ndi.uniform_filter1d(form,3,axis=1)<=ndi.minimum_filter1d(form,9,axis=1)+1.5);kl[ar]=16;gest=np.zeros(WX.shape,'u1');fest=np.full(WX.shape,s.K['gestein'].get('fest',1),'u1');sm=(ss-s0)[None,:]+0*WZ
        for i,fl in enumerate(s.K['gestein'].get('flaechen',[])):
            if fl.get('wand')==W['name']:
                m=(sm>=fl['s'][0])&(sm<=fl['s'][1])&(WZ>=fl['z'][0])&(WZ<=fl['z'][1]);kl[m&~ar]+=32*(i+1);gest[m]=i+1;fest[m]=fl.get('fest',1)
        kl[~g]=0;S=np.where(kl==16,60,45).astype('f4');lab=np.zeros(WX.shape,np.int32)
        # kein Schachbrett: die Felder folgen den senkrechten Risssystemen des Gesteins, dafuer wird der Ort fuer das Zusammenwachsen leicht verzogen
        vz=rausch(sm/38,WZ/26,s.K['nr']+3)-.5;vs=rausch(sm/30,WZ/95,s.K['nr']+5)-.5;tx=tan[None,:,0]+0*WZ;ty=tan[None,:,1]+0*WZ
        n=L.felder(nv,nu,f32(np.nan_to_num(WX)+tx*vs*34),f32(np.nan_to_num(WY)+ty*vs*34),f32(WZ*.85+vz*26),f32(cx/ln),f32(cy/ln),f32(cz/ln),np.ascontiguousarray(kl,np.int32),f32(S),f32(pix),lab,4,1.0,6,10)
        return dict(riss=w_riss,name=W['name'],kurz=W['kurz'],W=W,nu=nu,nv=nv,ds=ds,dh=dh,h0=float(h0),s0=float(-s0),X=WX,Y=WY,Z=WZ,g=g,lab=lab,n=n,steil=steil,flaeche=ln.astype('f4'),kl=kl,form=form,grat=ar,gest=gest,fest=fest,sm=sm.astype('f4'),nor=nor,wi=wi)
    # ---------- alles zusammen ----------
    def bauen(s):
        K=s.K;res=s.res;s.gelaende();s.W=[w for w in (s.wand(W,i) for i,W in enumerate(K.get('waende',[]))) if w]
        # Wandmaske auf dem Gelaendegitter
        mk=np.zeros(s.z.shape,'u1')
        for w in s.W:
            g=w['g'];q=g[:-1,:-1]&g[1:,:-1]&g[:-1,1:]&g[1:,1:];vv,uu=np.nonzero(q);px=lambda dv,du:np.stack([w['X'][vv+dv,uu+du]/res,w['Y'][vv+dv,uu+du]/res],1)
            cv2.fillPoly(mk,list(np.round(np.stack([px(0,0),px(0,1),px(1,1),px(1,0)],1)).astype(np.int32)),1)
        mk=cv2.erode(mk,np.ones((5,5),'u1'));s.maske=mk>0
        # Kanten ueber Waenden sind Gratfelder (P114): flaches Gelaende direkt oberhalb der Wandmaske
        rand=cv2.dilate(mk,np.ones((7,7),'u1'))>0;s.grat|=ndi.binary_opening(rand&~s.maske&(s.steil<45)&(s.z>ndi.maximum_filter(np.where(s.maske,s.z,-1e9),7)-6)&(s.boden<7),np.ones((2,2)))
        kl=(1+s.boden.astype(np.int32))+16*s.grat;kl[(s.boden>=7)]=1+s.boden[s.boden>=7];kl[s.maske]=0
        S=np.clip(300-(s.steil-10)*10,100,300);S[s.boden==0]=100;S[s.grat]=100;S[s.boden==8]=150;S[s.boden==7]=300
        xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);pix=res/np.maximum(s.n[2],.08);lab=np.zeros(s.z.shape,np.int32)
        n0=L.felder(s.ny,s.nx,f32(xx),f32(yy),f32(s.z),s.n[0],s.n[1],s.n[2],np.ascontiguousarray(kl,np.int32),f32(S),f32(pix),lab,4,.8,5,6);s.lab=lab;s.n0=n0;print('Gelaendefelder',n0,flush=True)
        off=n0
        for w in s.W:w['off']=off;off+=w['n'];print('Wand',w['name'],'Felder',w['n'],'Punkte',int(w['g'].sum()),flush=True)
        s.nf=off;s.steinlast();s.routen();s.formen(True)
        for runde in range(12):
            s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
            if not s.umschlossen_weg():break
            s.formen(False)      # danach nur noch zusammenlegen, sonst entstehen beim Teilen wieder Felder in Feldern
        else:
            s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
        for nach in range(6):      # Nachlese: was das Zusammenlegen zu hoch oder zu lang gemacht hat, noch einmal teilen
            s.formen(True,10);s.formen(False,60);s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
            if not s.umschlossen_weg():break
            s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
    def formen(s,teilen,runden=44):
        # Formregeln (form.py): keine schmalen Streifen, hoechstens rund 100 m hoch
        res=s.res;xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);area=(res*res/np.maximum(s.n[2],.05)).astype('f4')
        s.lab[s.maske]=-1;fp=np.where(s.boden==7,2,np.where(s.boden==8,3,s.grat.astype('u1'))).astype('u1');s.n0=form.formen(s.lab,xx,yy,s.z,area,s.steil,fp,teilen=teilen,runden=runden);s.grat=fp==1;s.boden[fp==3]=8
        for w in s.W:
            pk=[]
            if 'D' in w:
                g=w['g'];vu=np.argwhere(g);b3=cKDTree(np.stack([w['X'][g],w['Y'][g],w['Z'][g]*3],1))
                for o in w['D'].get('orte',[]):
                    if o['art']=='gipfel':continue
                    x,y=s.lokal(o['lat'],o['lon']);q=b3.query([x,y,o['z']*3])
                    if q[0]<120:pk.append(tuple(vu[q[1]]))
            fp=w['grat'].astype('u1');w['flaeche']=form.wandflaeche(w['X'],w['Y'],w['g'],w['ds'],w['dh']);w['n']=form.formen(w['lab'],np.nan_to_num(w['X']),np.nan_to_num(w['Y']),w['Z'],w['flaeche'],w['steil'],fp,w.get('RW'),pk,teilen=teilen,runden=runden,pfad=w.get('RP'),mit=(w['RW'],w['RA']) if 'RW' in w else ());w['grat']=fp==1
    def nummern(s):
        s.lab[s.maske]=-1;s.n0=form.cc(s.lab);off=s.n0
        for w in s.W:w['lab'][~w['g']]=-1;w['n']=form.cc(w['lab']);w['off']=off;off+=w['n']
        s.nf=off
    def umschlossen_weg(s):
        # keine Felder in Feldern: was ganz in einem einzigen Feld steckt, gehoert dazu. Ausnahmen sind Wasser und die Orte aus der Recherche
        ids=np.where(s.maske,s.masken_feld,s.lab);rand=np.zeros(s.nf,bool);rand[np.unique(np.r_[ids[0],ids[-1],ids[:,0],ids[:,-1]])]=True
        frei=s.F['art']==3;frei[[o['feld'] for o in s.orte if o['art']!='gipfel']]=True;ziel=form.umschlossen(s.P,s.nf,rand,frei);n=0
        m=np.arange(s.nf);ok=(ziel>=0)&(m<s.n0)&(ziel<s.n0);m[ok]=ziel[ok];n+=int(ok.sum());gm=~s.maske;s.lab[gm]=m[s.lab[gm]]
        for w in s.W:
            a,e=w['off'],w['off']+w['n'];mw=np.arange(s.nf);ok=(ziel>=0)&(mw>=a)&(mw<e)&(ziel>=a)&(ziel<e);mw[ok]=ziel[ok];n+=int(ok.sum());g=w['g'];w['lab'][g]=(mw[w['lab'][g]+a]-a).astype(np.int32)
        s.umschl=int((ziel>=0).sum());print('umschlossen',s.umschl,'zusammengelegt',n,flush=True);return n>0
    def steinlast(s):
        gew=np.where((s.boden==0)&(s.steil>45),np.clip((s.steil-40)/20,.25,1.5),0).astype('f4');R=np.zeros(s.z.shape,'f4');L.steinschlag(s.ny,s.nx,f32(s.z),s.res,gew,R,6,7);s.R=R
    # ---------- Routen ----------
    def routen(s):
        s.routen_out=[];s.orte=[];s.fest_feld={}
        for w in s.W:
            f=os.path.join(H,'..','recherche','massiv_%02d'%s.K['nr'],w['W'].get('recherche','')+'.json');w['wert']={}
            if not os.path.exists(f):continue
            D=json.load(open(f));lab=w['lab'];g=w['g'];nv,nu=lab.shape;w['D']=D
            vu=np.argwhere(g);baum=cKDTree(np.stack([vu[:,1]*w['ds'],vu[:,0]*w['dh']],1));b3=cKDTree(np.stack([w['X'][g],w['Y'][g],w['Z'][g]*3],1))
            def pixel(p):
                x,y=s.lokal(p['lat'],p['lon']);return tuple(vu[b3.query([x,y,p['z']*3])[1]])   # naechster Wandpunkt im Raum, die Hoehe zaehlt dreifach
            w['pixel']=pixel
            def neu_feld(maske):
                lab[maske]=w['n'];w['n']+=1;return w['n']-1
            rang={'A':0,'B':1,'C':2};pfade=[]
            for r in sorted(D['routen'],key=lambda r:rang.get(r.get('wichtig','C'),2)):
                px=[pixel(p) for p in r['wegpunkte']];weg=[]
                for (v0,u0),(v1,u1) in zip(px,px[1:]):
                    m=max(abs(v1-v0),abs(u1-u0),1)
                    for i in range(m):
                        v=int(round(v0+(v1-v0)*i/m));u=int(round(u0+(u1-u0)*i/m))
                        if not g[v,u]:v,u=vu[baum.query([u*w['ds'],v*w['dh']])[1]]
                        if not weg or weg[-1]!=(v,u):weg.append((int(v),int(u)))
                weg.append(px[-1]);pfade.append((r,weg))
            nu_=lab.shape[1];RW=np.zeros(lab.shape,'u1');RA=np.zeros(lab.shape,np.int32);RP=np.zeros(lab.shape,'u1');w['abs']=[]
            for r,weg in pfade:
                ab=r['abschnitte'];hz=np.array([w['h0']+v*w['dh'] for v,u in weg]);ai=np.clip(np.searchsorted([a['bis_z'] for a in ab],hz,side='left'),0,len(ab)-1)
                ai=np.maximum.accumulate(ai);nr0=len(w['abs']);w['abs']+=[dict(a,_r=r['id']) for a in ab]
                for k,(v,u) in enumerate(weg):
                    a=ab[ai[k]];d=int(a['fels'])
                    Lb=int(lab[v,u]);alt=int(RW[v,u]);ia=nr0+int(ai[k])+1
                    if alt==0:
                        mf=lab==Lb;RW[mf]=d;RA[mf]=ia
                    elif alt!=d:
                        mf=lab==Lb
                        if w['abs'][RA[v,u]-1]['_r']==r['id']:mm=mf&(np.arange(nv)[:,None]>=v)      # neuer Abschnitt derselben Route: in der Hoehe teilen
                        else:                                                                    # andere Route: das Feld zwischen beiden Linien teilen
                            pn=np.array([weg[kk] for kk in range(len(weg)) if ai[kk]==ai[k] and lab[weg[kk]]==Lb]);po=np.argwhere(mf&(RP>0));pm=np.argwhere(mf)
                            mm=np.zeros(lab.shape,bool)
                            if len(po):
                                nah=cKDTree(pn).query(pm)[0]<cKDTree(po).query(pm)[0];mm[pm[nah,0],pm[nah,1]]=True
                            if not mm[v,u]:mm=mf&(np.abs(np.arange(nv)[:,None]-v)<=2)&(np.abs(np.arange(nu_)[None,:]-u)<=1)      # Kreuzung zweier Routen: eine kleine eigene Stelle
                        if mm.sum()==0 or mm.sum()==mf.sum():
                            if d>alt:RW[mf]=d;RA[mf]=ia
                        else:lab[mm]=w['n'];w['n']+=1;RW[mm]=d;RA[mm]=ia
                    RP[v,u]=1
            w['RW']=RW;w['RA']=RA;w['RP']=RP
            w['pfade']=pfade
        off=s.n0
        for w in s.W:w['off']=off;off+=w['n']
        s.nf=off
    # ---------- Angaben je Feld ----------
    def statistik(s):
        s.orte=[];n=s.nf;res=s.res;F={};neu=lambda t:np.zeros(n,t)
        for k,t in [('x','f4'),('y','f4'),('z','f4'),('flaeche','f4'),('zmin','f4'),('zmax','f4'),('serac','f4'),('stein','f4'),('law_hang','u4'),('law_1','u2'),('law_2','u2'),('law_3','u2'),('law_4','u2'),('routen','u2')]:F[k]=neu(t)
        for k in 'steil steil_leicht steil_schwer richtung art baustein boden gletscher gestein griffe haken fest fels eis anteil_eis lager law_richtung law_wand spalten spalten_richtung randkluft h_spalten grat wechte wechte_richtung wechte_mittel wechte_gross gefahr_law gefahr_stein gefahr_serac h_griffe h_haken h_fels h_eis h_fest h_gestein h_lager h_wechte wand'.split():F[k]=neu('u1')
        F['spalten_richtung'][:]=255;F['wechte_richtung'][:]=255;F['h_spalten'][:]=3;F['h_wechte'][:]=3;F['h_griffe'][:]=3;F['h_haken'][:]=3;F['h_fels'][:]=2;F['h_fest'][:]=3;F['h_gestein'][:]=1;F['h_lager'][:]=2
        saat=s.K['nr']
        def teil(lab,gm,off,nn,X,Y,Z,steil,area,richt):
            l=lab[gm];c=np.bincount(l,minlength=nn).astype('f8');c[c==0]=1;mit=lambda a:np.bincount(l,a[gm].astype('f8'),nn)/c
            F['x'][off:off+nn]=mit(X);F['y'][off:off+nn]=mit(Y);F['z'][off:off+nn]=mit(Z);F['steil'][off:off+nn]=np.round(mit(steil))
            F['flaeche'][off:off+nn]=np.bincount(l,area[gm].astype('f8'),nn);o=np.argsort(l,kind='stable');ls=l[o];gr=np.r_[0,np.flatnonzero(np.diff(ls))+1,len(ls)]
            zs=Z[gm][o];st=steil[gm][o];ids=ls[gr[:-1]];F['zmin'][off+ids]=np.minimum.reduceat(zs,gr[:-1]);F['zmax'][off+ids]=np.maximum.reduceat(zs,gr[:-1])
            # 30 und 90 Prozent der Steilheit je Feld
            o2=np.lexsort((st,ls));st2=st[o2];anz=np.diff(gr);F['steil_leicht'][off+ids]=np.round(st2[gr[:-1]+(anz*.3).astype(int)]);F['steil_schwer'][off+ids]=np.round(st2[gr[:-1]+np.minimum((anz*.9).astype(int),anz-1)])
            if richt is not None:
                si=np.bincount(l,np.sin(np.radians(richt[gm])),nn);co=np.bincount(l,np.cos(np.radians(richt[gm])),nn);F['richtung'][off:off+nn]=np.round((np.degrees(np.arctan2(si,co))%360)/2)%180
            return l,c,mit
        gm=~s.maske;area=(res*res/np.maximum(s.n[2],.05)).astype('f4');xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res)
        l,c,mit=teil(s.lab,gm,0,s.n0,xx,yy,s.z,s.steil,area,s.richt);n0=s.n0;sl=slice(0,n0)
        mehr=lambda a,k:np.array([np.bincount(l,(a[gm]==i).astype('f8'),n0) for i in range(k)]).argmax(0)
        bo=mehr(s.boden,9).astype('u1');F['boden'][sl]=bo;F['grat'][sl]=mit(s.grat)>.5;F['gestein'][sl]=0;F['fest'][sl]=s.K['gestein'].get('fest',1)
        gf=np.select([(v:=rausch(F['x'][sl]/60,F['y'][sl]/60,saat))<.15,v<.55,v<.88],[2,3,4],5).astype('u1')
        stl,stm=F['steil_leicht'][sl].astype('f4'),F['steil'][sl].astype('f4');fels_b=bo==0;geh=np.where(fels_b|(bo==1),stl<35,stl<32)
        art=np.where(bo==7,3,np.where(bo==8,0,np.where(geh,1,2))).astype('u1');F['art'][sl]=art;kl=art==2
        F['griffe'][sl]=np.where(kl,gf,0);F['fels'][sl]=np.where(kl,wert_fels(np.maximum(stl,stm-8),gf),0)
        F['baustein'][sl]=np.select([art!=2,F['grat'][sl]==1,stm<55,stm<70],[0,11,10,12],16)
        F['lager'][sl]=np.select([(stm<8)&(F['flaeche'][sl]>400),stm<15,stm<30],[3,2,1],0);F['lager'][sl][bo==7]=0
        rl=mit(s.R);F['stein'][sl]=rl*.002;F['gefahr_stein'][sl]=np.select([rl>STEIN[2],rl>STEIN[1],rl>STEIN[0]],[3,2,1],0)
        for w in s.W:
            off,nn=w['off'],w['n'];g=w['g'];l,c,mit=teil(w['lab'],g,off,nn,w['X'],w['Y'],w['Z'],w['steil'],w['flaeche'],None);sl=slice(off,off+nn);F['wand'][sl]=w['wi']+1
            az=(np.degrees(np.arctan2(-w['nor'][:,0],w['nor'][:,1]))%360)[None,:]+0*w['Z'];si=np.bincount(l,np.sin(np.radians(az[g])),nn);co=np.bincount(l,np.cos(np.radians(az[g])),nn);F['richtung'][sl]=np.round((np.degrees(np.arctan2(si,co))%360)/2)%180
            F['grat'][sl]=mit(w['grat'])>.5;F['gestein'][sl]=np.round(mit(w['gest']));F['fest'][sl]=np.round(mit(w['fest']));sm=mit(w['sm']);fo=mit(w['form']);stm=F['steil'][sl].astype('f4');stl=F['steil_leicht'][sl].astype('f4')
            v=mit(w['riss']);gf=np.select([v<.2,v<.52,v<.8],[2,3,4],5);gf=np.where(fo>2,np.maximum(gf-1,1),gf);gf=np.where(stl<52,2,gf).astype('u1')
            F['art'][sl]=2;F['boden'][sl]=0;F['griffe'][sl]=gf;F['fels'][sl]=wert_fels(stm,gf)
            F['baustein'][sl]=np.select([stl<52,fo>2.5,gf<=2,stm<70],[10,15,13,12],16);F['lager'][sl]=np.where((stl<45)&(F['flaeche'][sl]>120),2,np.where(stl<52,1,0))
            ry=np.clip(np.round(np.nan_to_num(w['Y'])/res).astype(int),0,s.ny-1);rx=np.clip(np.round(np.nan_to_num(w['X'])/res).astype(int),0,s.nx-1);rw=s.R[ry,rx];rl=mit(rw);F['stein'][sl]=rl*.002;F['gefahr_stein'][sl]=np.select([rl>STEIN[2],rl>STEIN[1],rl>STEIN[0]],[3,2,1],0)
            # echte Routen: Werte der Recherche auf die Felder der Kette
            kmax=np.zeros(nn,np.int64)
            if 'RW' in w:np.maximum.at(kmax,l,(w['RW'].astype(np.int64)*100000+w['RA'])[g])
            for Lb in np.flatnonzero(kmax>0):
                a=w['abs'][int(kmax[Lb]%100000)-1];i=off+Lb;F['fels'][i]=kmax[Lb]//100000;F['h_fels'][i]=1
                if a.get('baustein') in BAUSTEIN:F['baustein'][i]=BAUSTEIN.index(a['baustein'])
                if a.get('griffe'):F['griffe'][i]=a['griffe'];F['h_griffe'][i]=1
                if a.get('haken'):F['haken'][i]=a['haken'];F['h_haken'][i]=1
                if a.get('fest') in FEST:F['fest'][i]=FEST.index(a['fest']);F['h_fest'][i]=1
            vu=np.argwhere(g)
            if 'D' in w:
                for o in w['D'].get('orte',[]):
                    v,u=(None,None)
                    if v is None:
                        x,y=s.lokal(o['lat'],o['lon']);q=cKDTree(np.stack([w['X'][g],w['Y'][g],w['Z'][g]*3],1)).query([x,y,o['z']*3])
                        v,u=vu[q[1]] if q[0]<120 and o['art']!='gipfel' else (None,None)
                    fi=off+int(w['lab'][v,u]) if v is not None else int(s.feld_bei(int(np.clip(round(s.lokal(o['lat'],o['lon'])[1]/res),0,s.ny-1)),int(np.clip(round(s.lokal(o['lat'],o['lon'])[0]/res),0,s.nx-1))))
                    if o.get('lager') is not None and v is not None:F['lager'][fi]=int(o['lager']);F['h_lager'][fi]=1
                    x,y=(float(w['X'][v,u]),float(w['Y'][v,u])) if v is not None else s.lokal(o['lat'],o['lon'])
                    s.orte.append(dict(art=o['art'],name=o['name'],x=round(x,1),y=round(y,1),z=o['z'],feld=fi,hoehe_echt=o['z'],hoehe_modell=round(float(F['z'][fi])),baujahr=o.get('baujahr'),lager=o.get('lager'),quelle=o.get('quelle'),herkunft='belegt' if o.get('genau')=='belegt' else 'geschätzt'))
        hk=(F['fels']>=6)&(F['art']==2)&(F['haken']==0);F['haken'][hk]=np.select([F['griffe'][hk]<=2,F['griffe'][hk]==3,F['griffe'][hk]==4],[1,2,3],4)
        F['fels'][(F['art']!=2)]=0;s.F=F
        for gp in s.K.get('gipfel',[]):
            x,y=s.lokal(gp['lat'],gp['lon']);i,j=int(round(y/res)),int(round(x/res));her='belegt'
            for r in (5,15,60,200):
                sub=s.z[max(i-r,0):i+r+1,max(j-r,0):j+r+1];hoch=(sub==ndi.maximum_filter(sub,9))&(np.abs(sub-gp['z'])<=30)
                if hoch.any():
                    c=np.argwhere(hoch);di,dj=c[np.argmin(np.hypot(c[:,0]-min(i,r),c[:,1]-min(j,r)))];break
                di,dj=np.unravel_index(np.argmax(sub),sub.shape)
            if r>15:her='geschätzt'
            ii,jj=max(i-r,0)+di,max(j-r,0)+dj;sub=s.z[ii:ii+1,jj:jj+1]
            if not any(o['name']==gp['name'] for o in s.orte):s.orte.append(dict(art='gipfel',name=gp['name'],x=jj*res,y=ii*res,z=gp['z'],feld=int(s.feld_bei(ii,jj)),hoehe_echt=gp['z'],hoehe_modell=round(float(sub.max())),baujahr=None,lager=None,quelle='Massivliste',herkunft=her))
    def feld_bei(s,i,j):
        if not s.maske[i,j]:return s.lab[i,j]
        return s.masken_feld[i,j]
    def maskenfelder(s):
        # Felder unter der Wandmaske im Gelaenderaster: naechster Wandpunkt im Raum
        res=s.res;s.masken_feld=np.zeros(s.z.shape,np.int32)
        if s.W:
            alle=np.concatenate([np.stack([w['X'][w['g']],w['Y'][w['g']],w['Z'][w['g']]],1) for w in s.W]);aid=np.concatenate([(w['lab'][w['g']]+w['off']) for w in s.W]);ii,jj=np.nonzero(s.maske)
            s.masken_feld[ii,jj]=aid[cKDTree(alle).query(np.stack([jj*res,ii*res,s.z[ii,jj]],1))[1]]
    # ---------- Nachbarn ----------
    def nachbarn(s):
        P=[];res=s.res;lab=np.where(s.maske,-1,s.lab)
        for a,b in ((lab[:,:-1],lab[:,1:]),(lab[:-1],lab[1:])):
            m=(a!=b)&(a>=0)&(b>=0);P.append(np.stack([a[m],b[m]],1))
        gp=[];gid=[]
        for w in s.W:
            l=np.where(w['g'],w['lab']+w['off'],-1)
            for a,b in ((l[:,:-1],l[:,1:]),(l[:-1],l[1:])):
                m=(a!=b)&(a>=0)&(b>=0);P.append(np.stack([a[m],b[m]],1))
            g=w['g'];rd=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0);gp.append(np.stack([w['X'][rd],w['Y'][rd],w['Z'][rd]],1));gid.append(l[rd])
        if s.W:
            # Wandrand an Gelaende und an andere Wandraender, ueber die Naehe im Raum
            rm=cv2.dilate(s.maske.astype('u1'),np.ones((3,3),'u1')).astype(bool)&~s.maske;ii,jj=np.nonzero(rm);tp=np.stack([jj*res,ii*res,s.z[ii,jj]],1);tid=s.lab[ii,jj]
            WP=np.concatenate(gp);WI=np.concatenate(gid);d,k=cKDTree(tp).query(WP,k=3,distance_upper_bound=9.)
            for c in range(3):
                m=np.isfinite(d[:,c]);P.append(np.stack([WI[m],tid[k[m,c]]],1))
            bw=cKDTree(WP);pr=bw.query_pairs(6.,output_type='ndarray');m=WI[pr[:,0]]!=WI[pr[:,1]];P.append(np.stack([WI[pr[m,0]],WI[pr[m,1]]],1))
        P=np.concatenate(P).astype(np.int64);P.sort(1);P=np.unique(P[P[:,0]!=P[:,1]],axis=0)
        # ein Stueck? Einzelne Reste an das naechste Feld haengen und zaehlen
        from scipy.sparse import coo_matrix;from scipy.sparse.csgraph import connected_components
        def stuecke(P):return connected_components(coo_matrix((np.ones(len(P)),(P[:,0],P[:,1])),shape=(s.nf,s.nf)),directed=False)
        nc,cl=stuecke(P);s.reste=0
        if nc>1:
            gr=np.bincount(cl);haupt=int(np.argmax(gr));xyz=np.stack([s.F['x'],s.F['y'],s.F['z']],1);hb=cKDTree(xyz[cl==haupt]);hi=np.flatnonzero(cl==haupt);zus=[]
            for c in range(nc):
                if c==haupt:continue
                mi=np.flatnonzero(cl==c);d,k=hb.query(xyz[mi]);j=int(np.argmin(d));zus.append(sorted((int(mi[j]),int(hi[k[j]]))))
            s.reste=len(zus);P=np.unique(np.concatenate([P,np.array(zus)]),axis=0)
        F=s.F;dx=F['x'][P[:,1]]-F['x'][P[:,0]];dy=F['y'][P[:,1]]-F['y'][P[:,0]];dz=F['z'][P[:,1]]-F['z'][P[:,0]];s.P=P;s.Pl=np.clip(np.sqrt(dx*dx+dy*dy+dz*dz),1,65535).astype('u2');s.Pdz=np.clip(np.round(dz),-32768,32767).astype('i2')
        # Routen als Ketten von Feldern
        s.routen_out=[]
        from scipy.sparse.csgraph import shortest_path
        nb={};[nb.setdefault(int(a),set()).add(int(b)) or nb.setdefault(int(b),set()).add(int(a)) for a,b in P]
        def bfs(a,b):
            vor={a:None};q=[a]
            for x in q:
                if x==b:break
                for y in nb.get(x,()):
                    if y not in vor:vor[y]=x;q.append(y)
            w=[b]
            while vor.get(w[-1]) is not None:w.append(vor[w[-1]])
            return w[::-1]
        for w in s.W:
            for r,weg in w.get('pfade',[]):
                ket=[]
                for v,u in weg:
                    f=int(w['lab'][v,u])+w['off']
                    if not ket:ket.append(f)
                    elif ket[-1]!=f:
                        if f not in nb.get(ket[-1],()):ket+=bfs(ket[-1],f)[1:-1]
                        ket.append(f)
                kette=[ket[0]]+[b for a,b in zip(ket,ket[1:]) if a!=b];F['routen'][np.unique(kette)]+=1
                lin=[[round(float(w['X'][v,u]),1),round(float(w['Y'][v,u]),1),round(float(w['Z'][v,u]),1)] for v,u in weg[::max(1,len(weg)//300)]]+[[round(float(w['X'][weg[-1]]),1),round(float(w['Y'][weg[-1]]),1),round(float(w['Z'][weg[-1]]),1)]]
                lw=[[round(float(w['sm'][v,u]),1),round(float(w['Z'][v,u]),1)] for v,u in weg[::max(1,len(weg)//300)]]
                wp=[dict(name=p['name'],x=round(float(w['X'][w['pixel'](p)]),1),y=round(float(w['Y'][w['pixel'](p)]),1),z=p['z'],lat=p['lat'],lon=p['lon'],genau=p.get('genau')) for p in r['wegpunkte']]
                hz=np.array([F['z'][f] for f in kette]);ab=[]
                for a in r['abschnitte']:
                    ix=np.flatnonzero((hz>=a['von_z']-25)&(hz<=a['bis_z']+25));ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=int(ix[0]) if len(ix) else 0,felder_bis=int(ix[-1]) if len(ix) else 0))
                s.routen_out.append(dict(id=r['id'],ziel=w['D']['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=r.get('erstbegeher'),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r.get('wert_fels'),wert_eis=r.get('wert_eis',0),stufe=r.get('stufe'),wand=w['kurz'],
                    laenge_m=int(sum(np.hypot(np.hypot(b[0]-a[0],b[1]-a[1]),b[2]-a[2]) for a,b in zip(lin,lin[1:]))),hoehenmeter=int(lin[-1][2]-lin[0][2]),felder=[int(f) for f in kette],wegpunkte=wp,abschnitte=ab,linie=lin,linie_wand=lw,quellen=r.get('quellen',[]),offen=r.get('offen','')))
if __name__=='__main__':
    nr=int(sys.argv[1]);laden(nr);M=Massiv(nr);M.bauen()
    import ausgabe;ausgabe.schreiben(M)
