"""Baut ein Massiv: python3 verfahren/bau.py NN   (Schritte 2 bis 5 aus BAUPLAN.md, Schritt 1 ist laden.py)
Gelaende von oben als ein Netz, steile Waende zusaetzlich als Wandnetz von vorn (Saeule entlang des Wandfusses mal Hoehe).
Jeder Punkt des Gelaendes und jeder Punkt jedes Wandnetzes hat genau ein Feld."""
import math,sys,os,json,gzip,struct,ctypes,glob,numpy as np,cv2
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
    v=np.select([griffe==1,griffe==2,griffe==4,griffe==5],[-2,-1,1,2],0)
    w=np.clip(g+v,1,8)
    return np.where((griffe==5)&(steil>=70),np.where(steil>=83,10,9),w).astype('u1')      # spiegelglatter Fels ab 70 Grad ist frei 9 oder 10 (P128)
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
        K=s.K;z=s.z;res=s.res;gy,gx=np.gradient(z,res);s.zlo=((z+ndi.minimum_filter(z,3))/2).astype('f4');s.zhi=((z+ndi.maximum_filter(z,3))/2).astype('f4')      # ein Punkt steht fuer seine Zelle, sie reicht bis zur Mitte zum Nachbarn
        s.steil=np.degrees(np.arctan(np.hypot(gx,gy))).astype('f4')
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
            wm=(w>0)&(s.steil<20);lw,_=ndi.label(wm,np.ones((3,3)));wm&=np.bincount(lw.ravel())[lw]*res*res>=400;bo[wm]=7;s.hat_wasser=True;w[:]=0      # Wasserflecken unter rund 400 m2 gehoeren zum Feld drumherum
            for f in o.get('wege',[]):cv2.polylines(w,[pl(f['linie'])],False,1,2)
            bo[(w>0)&(bo!=7)&(s.steil<50)]=8;s.orte_osm=o.get('punkte',[])
        s.boden=bo
        c=ndi.gaussian_filter(z,8/res)-ndi.gaussian_filter(z,32/res);g=(c>4.5)&(c>=.75*ndi.maximum_filter(c,5))&(bo<7)&(s.steil<50)      # ein Grat faellt nach beiden Seiten ab und man geht oben entlang. Eine steile Pfeilerkante ist kein Grat
        lab,n=ndi.label(g,np.ones((3,3)));cnt=np.bincount(lab.ravel());g&=cnt[lab]>=25;s.grat=ndi.binary_dilation(g,ndi.generate_binary_structure(2,1))&(bo<7)&(s.steil<58)   # rund 12 m breit und zusammenhaengend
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
        for v in range(nv):      # nach dem Randfilter noch einmal: schmale Schlitze (bis 3 Punkte) schliessen, die neuen Punkte liegen auf dem Gelaende
            k=np.flatnonzero(g[v])
            for a_,b_ in zip(k[:-1],k[1:]):
                if 1<b_-a_<=4:
                    f=np.arange(a_+1,b_);tq=np.arange(-12,13,1.);PX=np.interp(f,[a_,b_],[WX[v,a_],WX[v,b_]])[:,None]+nor[f,0][:,None]*tq;PY=np.interp(f,[a_,b_],[WY[v,a_],WY[v,b_]])[:,None]+nor[f,1][:,None]*tq
                    j=np.argmin(np.abs(s.zbei(PX,PY)-hh[v])+.2*np.abs(tq)[None,:],1);WX[v,f]=PX[np.arange(len(f)),j];WY[v,f]=PY[np.arange(len(f)),j];WT[v,f]=WT[v,a_];g[v,f]=True
        loch=ndi.binary_fill_holes(g)&~g      # Loecher und Schlitze mitten in der Wand aus den Nachbarn schliessen
        for v in np.flatnonzero(loch.any(1)):
            k=np.flatnonzero(g[v]);f=np.flatnonzero(loch[v]);WX[v,f]=np.interp(f,k,WX[v,k]);WY[v,f]=np.interp(f,k,WY[v,k]);WT[v,f]=np.interp(f,k,WT[v,k]);g[v,f]=True
        return s.wandfertig(W,wi,WX,WY,WT,g,hh,ss,s0,tan,nor)
    def wandfertig(s,W,wi,WX,WY,WT,g,hh,ss,s0,tan,nor):
        res=s.res;ds=dh=4.;nv,nu=WX.shape;h0=hh[0];WZ=np.broadcast_to(hh[:,None],WX.shape).astype('f4')
        # Flaechenrichtung, Steilheit und Groesse je Punkt
        def abl(A,ax):
            B=np.where(g,A,np.nan);d=np.full(A.shape,np.nan,'f4');sl=[slice(None)]*2
            v=np.moveaxis(B,ax,0);o=np.moveaxis(d,ax,0);o[1:-1]=(v[2:]-v[:-2])/2;e=np.isnan(o[1:-1]);o[1:-1][e]=(v[2:]-v[1:-1])[e];e=np.isnan(o[1:-1]);o[1:-1][e]=(v[1:-1]-v[:-2])[e];o[0]=v[1]-v[0];o[-1]=v[-1]-v[-2];return np.nan_to_num(d)
        dux,duy=abl(WX,1),abl(WY,1);dvx,dvy=abl(WX,0),abl(WY,0);duz=0*dux;dvz=np.full(WX.shape,dh,'f4')
        dux[(dux==0)&(duy==0)]=1e-3;cx=duy*dvz-duz*dvy;cy=duz*dvx-dux*dvz;cz=dux*dvy-duy*dvx;ln=np.sqrt(cx*cx+cy*cy+cz*cz)+1e-6
        steil=np.degrees(np.arccos(np.clip(np.abs(cz)/ln,0,1))).astype('f4');steil[~g]=0;pix=np.sqrt(np.clip(ln,4,400)).astype('f4')
        st_gl=ndi.uniform_filter(np.where(g,steil,70),5);tg=np.where(g,WT,np.nan);tf=np.where(g,WT,np.nanmedian(WT))
        # tiefer als die Umgebung = Verschneidung, weiter vorn = Pfeiler. Gemittelt wird nur ueber Punkte der Wand, sonst sieht jeder Rand eines Netzes wie eine Verschneidung aus
        g_=g.astype('f4');t0=np.where(g,WT,0).astype('f4');mittel=lambda sg:ndi.gaussian_filter1d(t0,sg,axis=1)/np.maximum(ndi.gaussian_filter1d(g_,sg,axis=1),1e-3);form=np.where(g,mittel(3)-mittel(12),0).astype('f4')
        kl=np.ones(WX.shape,np.int32);kl[st_gl<52]=2   # Risse, Verschneidungen und Pfeiler sind Eigenschaften des Felds, keine eigenen Felder
        riss=rausch(((ss-s0)[None,:]+0*WZ)/14,WZ/170,s.K['nr']+wi)*.75+rausch(((ss-s0)[None,:]+0*WZ)/45,WZ/60,s.K['nr']+9)*.25;w_riss=riss
        ar=np.zeros(WX.shape,bool)      # im Wandnetz gibt es keine Gratfelder, eine Pfeilerkante ist kein Grat
        gest=np.zeros(WX.shape,'u1');fest=np.full(WX.shape,s.K['gestein'].get('fest',1),'u1');sm=(ss-s0)[None,:]+0*WZ
        for i,fl in enumerate(s.K['gestein'].get('flaechen',[])):
            if fl.get('wand')==W['name']:
                m=(sm>=fl['s'][0])&(sm<=fl['s'][1])&(WZ>=fl['z'][0])&(WZ<=fl['z'][1]);kl[m&~ar]+=32*(i+1);gest[m]=i+1;fest[m]=fl.get('fest',1)
        kl[~g]=0;S=np.where(kl==16,60,45).astype('f4');lab=np.zeros(WX.shape,np.int32)
        # kein Schachbrett: die Felder folgen den senkrechten Risssystemen des Gesteins, dafuer wird der Ort fuer das Zusammenwachsen leicht verzogen
        vz=rausch(sm/38,WZ/26,s.K['nr']+3)-.5;vs=rausch(sm/30,WZ/95,s.K['nr']+5)-.5;tx=tan[None,:,0]+0*WZ;ty=tan[None,:,1]+0*WZ
        n=L.felder(nv,nu,f32(np.nan_to_num(WX)+tx*vs*34),f32(np.nan_to_num(WY)+ty*vs*34),f32(WZ*.85+vz*26),f32(cx/ln),f32(cy/ln),f32(cz/ln),np.ascontiguousarray(kl,np.int32),f32(S),f32(pix),lab,4,1.0,6,10)
        return dict(riss=w_riss,name=W['name'],kurz=W['kurz'],W=W,nu=nu,nv=nv,ds=ds,dh=dh,h0=float(h0),s0=float(-s0),X=WX,Y=WY,Z=WZ,g=g,lab=lab,n=n,steil=steil,flaeche=ln.astype('f4'),kl=kl,form=form,grat=ar,gest=gest,fest=fest,sm=sm.astype('f4'),nor=nor,wi=wi)
    # ---------- Waende selbst finden ----------
    def fuellen(s,mk,w):
        res=s.res;g=w['g'];q=g[:-1,:-1]&g[1:,:-1]&g[:-1,1:]&g[1:,1:];vv,uu=np.nonzero(q);px=lambda dv,du:np.stack([w['X'][vv+dv,uu+du]/res,w['Y'][vv+dv,uu+du]/res],1)
        if len(vv):cv2.fillPoly(mk,list(np.round(np.stack([px(0,0),px(0,1),px(1,1),px(1,0)],1)).astype(np.int32)),1)
        mk[np.clip(np.round(w['Y'][g]/res).astype(int),0,s.ny-1),np.clip(np.round(w['X'][g]/res).astype(int),0,s.nx-1)]=1
    def waende_auto(s,mk):
        """findet alle hohen Waende selbst (ab rund 70 Grad und 80 m) und legt je Wandstueck ein Wandnetz von vorn an.
        Ein Stueck ist ein zusammenhaengender Teil der Wand, der ungefaehr in eine Richtung schaut. Es wird gerade von vorn angeschaut, die Saeulen laufen also nie ineinander."""
        res=s.res;A=dict(steil=65,hoch=80,stueck=40);A.update(s.K['waende_auto'] if isinstance(s.K.get('waende_auto'),dict) else {})
        gp=[(q['name'],)+tuple(s.lokal(q['lat'],q['lon'])) for q in s.K.get('gipfel',[])];zahl={}
        for w in s.W:      # Namen der Waende von Hand und ihrer Ansichten sind vergeben
            for nm in [w['name']]+[a['name'] for a in w['W'].get('ansichten',[])]:zahl[nm]=1
        for durchgang in range(3):
            # Blickrichtung aus der geglaetteten Flaechennormale. In den spaeteren Durchgaengen weniger geglaettet, damit auch schmale Seitenwaende ihre eigene Richtung bekommen
            gl=(6,2,1)[durchgang];gx=ndi.gaussian_filter(s.n[0],gl);gy=ndi.gaussian_filter(s.n[1],gl);ln=np.hypot(gx,gy)+1e-6;s.gnx=gx/ln;s.gny=gy/ln;win=np.degrees(np.arctan2(s.gny,s.gnx))
            bel=mk>0;st=(s.steil>=A['steil'])&~bel&(s.boden!=7);st=ndi.binary_closing(st,np.ones((3,3)))&~bel;lab,n=ndi.label(st,np.ones((3,3)))
            if not n:break
            idx=np.arange(1,n+1);hz=np.r_[0,ndi.maximum(s.zhi,lab,idx)-ndi.minimum(s.zlo,lab,idx)];ii,jj=np.nonzero((hz>=A['hoch'])[lab]&(lab>0))
            reg=lab[ii,jj];o=np.argsort(reg,kind='stable');ii,jj,reg=ii[o],jj[o],reg[o];gr=np.r_[0,np.flatnonzero(np.diff(reg))+1,len(reg)];stk=[]
            for a_,b_ in zip(gr[:-1],gr[1:]):
                i_,j_=ii[a_:b_],jj[a_:b_];w_=win[i_,j_];rest=np.ones(len(i_),bool);kl=np.zeros(len(i_),int);mitten=[]
                while rest.sum()>max(A['stueck'],.05*len(i_)) and len(mitten)<8:      # die haeufigste Blickrichtung zuerst, dazu alles bis 50 Grad daneben
                    h=np.bincount(((w_[rest]+180)//5).astype(int)%72,minlength=72);c=int(sum(np.roll(h,q) for q in range(-9,10)).argmax())*5-177.5
                    sel=rest&(np.abs((w_-c+180)%360-180)<=50);kl[sel]=len(mitten);rest&=~sel;mitten.append(c)
                if rest.any() and mitten:kl[rest]=np.abs((w_[rest,None]-np.array(mitten)[None,:]+180)%360-180).argmin(1)
                i0,j0=i_.min(),j_.min();bild=np.zeros((i_.max()-i0+1,j_.max()-j0+1),np.int32);bild[i_-i0,j_-j0]=kl+1
                for q in range(max(len(mitten),1)):
                    cl,nc=ndi.label(bild==q+1,np.ones((3,3)))
                    for c in range(1,nc+1):
                        pi,pj=np.nonzero(cl==c)
                        if len(pi)>=A['stueck'] or float((s.zhi[pi+i0,pj+j0]-s.zlo[pi+i0,pj+j0]).sum())*res>=2400:stk.append((pi+i0,pj+j0))      # eine senkrechte Wand hat von oben fast keine Flaeche, deshalb zaehlt auch ihre Flaeche von vorn
            stk.sort(key=lambda t:-len(t[0]));neu=0
            for pi,pj in stk:
                w=s.wandstueck(pi,pj,len(s.W),cv2.erode(mk,np.ones((3,3),'u1'))>0,gp,zahl)
                if w:s.W.append(w);s.fuellen(mk,w);neu+=1
            print('Wände selbst gefunden, Durchgang',durchgang+1,'Stücke',len(stk),'Netze',neu,flush=True)
            if not neu:break
    def wandstueck(s,pi,pj,wi,bel,gp,zahl):
        res=s.res;ds=dh=4.;d=-np.array([s.gnx[pi,pj].mean(),s.gny[pi,pj].mean()]);d/=np.hypot(*d)+1e-9;e=np.array([-d[1],d[0]]);x=pj*res;y=pi*res      # d zeigt in den Berg, e laengs der Wand
        a=x*e[0]+y*e[1];b=x*d[0]+y*d[1];a0=np.floor(a.min()/ds)*ds-ds;nu=int((a.max()-a0)/ds)+3;ui=np.round((a-a0)/ds).astype(int);bmin=np.full(nu,1e9);bmax=np.full(nu,-1e9);np.minimum.at(bmin,ui,b);np.maximum.at(bmax,ui,b)
        bmin=np.minimum(bmin,np.minimum(np.r_[bmin[1:],1e9],np.r_[1e9,bmin[:-1]]));bmax=np.maximum(bmax,np.maximum(np.r_[bmax[1:],-1e9],np.r_[-1e9,bmax[:-1]]));da=bmax>=bmin
        if da.sum()<6:return None
        rand=16.;tt=np.arange(0,float((bmax-bmin)[da].max())+2*rand+1,1.);aa=a0+np.arange(nu)*ds;b0=np.where(da,bmin-rand,0.);pts=aa[:,None]*e[None,:]+b0[:,None]*d[None,:]
        X=pts[:,0,None]+d[0]*tt;Y=pts[:,1,None]+d[1]*tt;Z=s.zbei(X,Y).astype('f8')
        aus=(X<0)|(Y<0)|(X>(s.nx-1)*res)|(Y>(s.ny-1)*res)|(tt[None,:]>np.where(da,bmax-bmin+2*rand,0)[:,None]);aus|=Z<np.maximum.accumulate(Z,1)-30;aus=np.maximum.accumulate(aus,1)
        fa=np.full(nu,np.nan);fb=fa.copy();ia=np.zeros(nu,int);ib=np.zeros(nu,int);mm=np.zeros(nu,int);kk=np.tan(np.radians(55))
        for u in np.flatnonzero(da):
            m=int(np.argmax(aus[u])) if aus[u].any() else len(tt)
            mm[u]=m
            if m<6:continue
            G=np.r_[0,np.cumsum(np.diff(Z[u,:m])-kk)];mn=np.minimum.accumulate(G);b_=int(np.argmax(G-mn));a_=int(np.argmin(G[:b_+1]))
            if Z[u,b_]-Z[u,a_]<24:continue
            ia[u],ib[u]=a_,b_;fa[u],fb[u]=Z[u,a_],Z[u,b_]
        ok=np.isfinite(fa)
        if ok.sum()<6 or np.nanmax(fb-fa)<80:return None
        h0=np.floor(np.nanmin(fa)/dh)*dh;nv=int(np.ceil((np.nanmax(fb)-h0)/dh))+1;hh=h0+np.arange(nv)*dh;WX=np.full((nv,nu),np.nan,'f4');WY=WX.copy();WT=WX.copy()
        # Kerben: eine Saeule endet nicht tiefer als ihre Nachbarn (bis 3 Saeulen breit), sonst hat die Wand von vorn Schlitze
        fb2=np.maximum(fb,ndi.grey_closing(np.where(ok,fb,-1e9),size=4));fa2=np.minimum(fa,ndi.grey_opening(np.where(ok,fa,1e9),size=4))
        for u in np.flatnonzero(ok):
            a_,b_,m=ia[u],ib[u],mm[u];zz=np.maximum.accumulate(Z[u,a_:m])+1e-4*np.arange(m-a_);sel=(hh>=fa[u])&(hh<=min(fb2[u],zz[-1]));tv=np.interp(hh[sel],zz,tt[a_:m]);WX[sel,u]=pts[u,0]+d[0]*tv;WY[sel,u]=pts[u,1]+d[1]*tv;WT[sel,u]=b0[u]+tv
            if fa2[u]<fa[u]-1e-6:
                zd=np.minimum.accumulate(Z[u,a_::-1])-1e-4*np.arange(a_+1);sel=(hh>=max(fa2[u],zd[-1]))&(hh<fa[u])
                if sel.any():tv=np.interp(hh[sel],zd[::-1],tt[:a_+1]);WX[sel,u]=pts[u,0]+d[0]*tv;WY[sel,u]=pts[u,1]+d[1]*tv;WT[sel,u]=b0[u]+tv
        for _ in range(3):      # nachziehen, bis jeder Punkt genau auf der Gelaendeflaeche liegt (an Zellgrenzen in sehr steilem Fels liegt er sonst daneben)
            da_=np.isfinite(WX);x=WX[da_].astype('f8');y=WY[da_].astype('f8');hz=np.broadcast_to(hh[:,None],WX.shape)[da_];stg=(s.zbei(x+d[0]*.25,y+d[1]*.25)-s.zbei(x-d[0]*.25,y-d[1]*.25))/.5
            dt=np.clip((hz-s.zbei(x,y))/np.maximum(stg,.2),-1,1);WX[da_]=x+d[0]*dt;WY[da_]=y+d[1]*dt;WT[da_]+=dt
        g=np.isfinite(WX);g&=~bel[np.clip(np.round(np.nan_to_num(WY)/res).astype(int),0,s.ny-1),np.clip(np.round(np.nan_to_num(WX)/res).astype(int),0,s.nx-1)]      # was schon ein anderes Wandnetz zeigt, nicht doppelt
        g=ndi.binary_opening(g,np.ones((3,5)))      # Arme unter 5 Saeulen Breite (20 m) und Zipfel unter 3 Punkten Hoehe gehoeren nicht ins Netz, sie bleiben Gelaende oder kommen zum Nachbarnetz
        cl,nc=ndi.label(g)
        if nc>1:gr=np.bincount(cl.ravel());gr[0]=0;g&=cl==gr.argmax()
        if g.sum()<150 or g.any(0).sum()<6 or g.sum(0).max()*dh<80:return None
        vs=np.flatnonzero(g.any(1));us=np.flatnonzero(g.any(0));sl=(slice(vs[0],vs[-1]+1),slice(us[0],us[-1]+1));g=g[sl].copy();WX=np.where(g,WX[sl],np.nan).astype('f4');WY=np.where(g,WY[sl],np.nan).astype('f4');WT=np.where(g,WT[sl],np.nan).astype('f4');hh=hh[sl[0]];aa=aa[sl[1]];nu=len(aa)
        mx,my=float(np.nanmean(WX)),float(np.nanmean(WY));nah=min(gp,key=lambda t:np.hypot(t[1]-mx,t[2]-my)) if gp else None
        ri=['Nord','Nordost','Ost','Südost','Süd','Südwest','West','Nordwest'][int(round((np.degrees(np.arctan2(-d[0],d[1]))%360)/45))%8]
        name=(nah[0]+', ' if nah and np.hypot(nah[1]-mx,nah[2]-my)<2500 else '')+ri+'wand';zahl[name]=zahl.get(name,0)+1;name+=' %d'%zahl[name] if zahl[name]>1 else ''
        W=dict(name=name,kurz='a%03d'%wi,selbst=True)
        if g.sum()<2500:W['ansichten']=[]      # kleine Waende stehen nicht in der Liste fuer die Wand von vorn
        return s.wandfertig(W,wi,WX,WY,WT,g,hh,aa-aa[0],0.,np.tile(e,(nu,1)),np.tile(d,(nu,1)))
    # ---------- alles zusammen ----------
    def bauen(s):
        K=s.K;res=s.res;s.gelaende();s.W=[w for w in (s.wand(W,i) for i,W in enumerate(K.get('waende',[]))) if w]
        # Wandmaske auf dem Gelaendegitter: was ein Wandnetz abdeckt, gehoert dessen Feldern
        mk=np.zeros(s.z.shape,'u1')
        for w in s.W:s.fuellen(mk,w)
        if K.get('waende_auto',True) is not False:s.waende_auto(mk)
        if mk.any():      # fast senkrechte Zellen direkt am Rand eines Wandnetzes gehoeren dazu, ebenso kleine Inseln zwischen den Netzen. Von oben waeren das einzelne Zellen mit ueber 100 m Hoehe
            for _ in range(4):
                dazu=(mk==0)&(cv2.dilate(mk,np.ones((3,3),'u1'))>0)&(s.zhi-s.zlo>40)
                if not dazu.any():break
                mk[dazu]=1
            mk[:]=cv2.morphologyEx(mk,cv2.MORPH_CLOSE,np.ones((5,5),'u1'))      # Rinnen bis rund 15 m Breite zwischen zwei Wandnetzen gehoeren zur Wand
            insel,_=ndi.label(mk==0);mk[(np.bincount(insel.ravel())<40)[insel]&(mk==0)]=1
            # die Hoehe einer Gelaendezelle reicht nur bis zur Mitte zu Nachbarn, die selbst Gelaende sind. Den Rest der Wand zeigt das Wandnetz
            s.zlo=np.where(mk>0,s.zlo,(s.z+ndi.minimum_filter(np.where(mk>0,1e9,s.z),3))/2).astype('f4');s.zhi=np.where(mk>0,s.zhi,(s.z+ndi.maximum_filter(np.where(mk>0,-1e9,s.z),3))/2).astype('f4')
        s.maske=mk>0;s.maske_bild=np.where(cv2.erode(mk,np.ones((5,5),'u1'))>0,255,np.where(mk>0,160,0)).astype('u1')      # 255: die Ansicht blendet das Gelaende darunter aus, 160: gehoert nur zum Wandnetz
        # Kanten ueber Waenden sind Gratfelder (P114): flaches Gelaende direkt oberhalb der Wandmaske
        rand=cv2.dilate(mk,np.ones((7,7),'u1'))>0;s.grat|=ndi.binary_opening(rand&~s.maske&(s.steil<45)&(s.z>ndi.maximum_filter(np.where(s.maske,s.z,-1e9),7)-6)&(s.boden<7),np.ones((2,2)))
        # Weitab grosse Felder (REGELN Abschnitt 2): Gehgelaende, das mehr als rund 300 m von jeder Wand, jeder Route, jedem Weg, Lagerplatz und Gipfel entfernt ist
        nah=(mk>0)|(s.boden==8);pk=[s.lokal(q['lat'],q['lon']) for q in K.get('gipfel',[])]
        for D in s.recherche_alle():pk+=[s.lokal(o['lat'],o['lon']) for o in D.get('orte',[])]+[s.lokal(p_['lat'],p_['lon']) for r in D.get('routen',[]) for p_ in r.get('wegpunkte',[])]
        for x,y in pk:
            i,j=int(round(y/res)),int(round(x/res))
            if 0<=i<s.ny and 0<=j<s.nx:nah[i,j]=True
        s.weitab=(ndi.distance_transform_edt(~nah)*res>300)&(ndi.uniform_filter(s.steil,9)<30)&~np.isin(s.boden,(4,5,7,8))
        if s.weitab.any():      # dort zaehlt nur, was sich wirklich aendert: Untergrund ueber rund 140 m gemittelt, keine Gratfelder
            anteil=np.stack([ndi.uniform_filter((s.boden==c).astype('f4'),35) for c in (0,1,2,3,6)]);s.boden[s.weitab]=np.array([0,1,2,3,6],'u1')[anteil.argmax(0)][s.weitab];s.grat&=~s.weitab
        kl=(1+s.boden.astype(np.int32))+16*s.grat;kl[(s.boden>=7)]=1+s.boden[s.boden>=7];kl[s.maske]=0
        S=np.clip(300-(s.steil-10)*10,100,300);S[s.boden==0]=100;S[s.grat]=100;S[s.boden==8]=150;S[s.boden==7]=300;S[s.weitab]=300
        xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);pix=res/np.maximum(s.n[2],.08);lab=np.zeros(s.z.shape,np.int32)
        n0=L.felder(s.ny,s.nx,f32(xx),f32(yy),f32(s.z),s.n[0],s.n[1],s.n[2],np.ascontiguousarray(kl,np.int32),f32(S),f32(pix),lab,4,.8,5,6);s.lab=lab;s.n0=n0;print('Gelaendefelder',n0,flush=True)
        off=n0
        for w in s.W:w['off']=off;off+=w['n'];print('Wand',w['name'],'Felder',w['n'],'Punkte',int(w['g'].sum()),flush=True)
        s.nf=off;s.steinlast();s.routen();s.formen(True);s.weitab_zusammen()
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
        verlauf=[]
        for runde in range(8):      # Schluss: bis nichts mehr umschlossen ist und kein Streifen ohne Form mehr an einem Wandnetz haengt
            a_=s.umschlossen_weg();verlauf.append(s.umschl)
            if a_:s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
            b_=s.rand_an_netz()
            if not(a_ or b_):break
            if not b_ and len(verlauf)>=3 and verlauf[-1]==verlauf[-2]==verlauf[-3]:      # dreht sich im Kreis: aufhoeren, solange nichts umschlossen ist
                print('Schluss nach',runde+1,'Runden, es bleiben einzelne Felder, die sich nicht loesen lassen',flush=True);break
            s.formen(True,10);s.formen(False,60);s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
        s.routen_felder();s.waende_sperren()
        np.savez(s.A+'stand.npz',lab=s.lab,maske=s.maske,grat=s.grat,boden=s.boden)      # zum Nachsehen, wird nicht hochgeladen
    # ---------- Ansicht von vorn fuer selbst gefundene Waende ----------
    def ansicht_bild(s,w,baum,aid,ast,ids):
        """Bild von vorn fuer eine selbst gefundene Wand: das eigene Netz, dazu aus derselben Richtung gesehen die Nachbarnetze und das Gelaende davor und dahinter.
        Je Saeule und Hoehe der erste Punkt der Gelaendeflaeche, den ein Blick gerade in den Berg trifft. Sein Feld ist das des naechsten Wandpunkts (bis 7 m), sonst das Gelaendefeld. Felder und Netze bleiben, wie sie sind."""
        res=s.res;g=w['g'];nv,nu=g.shape;d=w['nor'][0].astype('f8');e=np.array([-d[1],d[0]]);ds,dh=w['ds'],w['dh'];X=w['X'].astype('f8');Y=w['Y'].astype('f8')
        A=np.where(g,X*e[0]+Y*e[1],np.nan);B=np.where(g,X*d[0]+Y*d[1],np.nan);a0=float(np.nanmedian(A[:,0]));mu=max(12,nu//4);mo=max(12,nv//4);mun=max(8,nv//6)
        au=a0+ds*np.arange(-mu,nu+mu);hh=w['h0']+dh*np.arange(-mun,nv+mo);NU,NV=len(au),len(hh);bmax=float(np.nanmax(B))
        def blick(bs):      # je Saeule von bs aus gerade in den Berg: bei welcher Tiefe erreicht das Gelaende jede Hoehe zum ersten Mal
            tt=np.arange(0,bmax-float(bs.min())+400,2.);PX=au[:,None]*e[0]+(bs[:,None]+tt[None,:])*d[0];PY=au[:,None]*e[1]+(bs[:,None]+tt[None,:])*d[1];aus=(PX<0)|(PY<0)|(PX>(s.nx-1)*res)|(PY>(s.ny-1)*res)
            Z=s.zbei(PX,PY).astype('f8');b=np.full((NV,NU),np.nan)
            for u in range(NU):
                k=np.flatnonzero(~aus[u])
                if not len(k):continue
                z=Z[u,k[0]:k[-1]+1];env=np.maximum.accumulate(z)+1e-4*np.arange(len(z));ok=(hh>env[0])&(hh<=env[-1])      # beginnt der Blick ausserhalb der Daten, zaehlt der erste Punkt darin
                if ok.any():b[ok,u]=bs[u]+np.interp(hh[ok],env,tt[k[0]:k[-1]+1])
            return b
        vorn=np.nanmin(B,0);vorn=np.r_[np.full(mu,vorn[0]),vorn,np.full(mu,vorn[-1])];t=blick(np.full(NU,float(np.nanmin(B))-150.))
        nah=blick(ndi.minimum_filter1d(vorn,31,mode='nearest')-20.);t=np.where(np.isfinite(t),t,nah)      # was 150 m vor der Wand schon im Boden steckt, noch einmal von dicht vor der Wand aus
        for u in range(NU):      # zwischen dem untersten und dem obersten Punkt einer Saeule gibt es keine Luecke
            k=np.flatnonzero(np.isfinite(t[:,u]))
            if len(k)>1 and k[-1]-k[0]+1>len(k):f=np.arange(k[0],k[-1]+1);t[f,u]=np.interp(f,k,t[k,u])
        b0=0.
        feld=np.full((NV,NU),0xFFFFFFFF,np.uint32);steil=np.zeros((NV,NU),'u1');vv,uu=np.nonzero(np.isfinite(t));x=au[uu]*e[0]+(b0+t[vv,uu])*d[0];y=au[uu]*e[1]+(b0+t[vv,uu])*d[1]
        dq,k=baum.query(np.stack([x,y,hh[vv]],1),distance_upper_bound=7.,workers=2);nah=np.isfinite(dq);k=np.minimum(k,len(aid)-1);ii=np.clip(np.round(y/res).astype(int),0,s.ny-1);jj=np.clip(np.round(x/res).astype(int),0,s.nx-1)
        feld[vv,uu]=np.where(nah,aid[k],ids[ii,jj]);steil[vv,uu]=np.where(nah,ast[k],np.clip(s.steil[ii,jj],0,90))
        feld[mun:mun+nv,mu:mu+nu][g]=(w['lab'][g]+w['off']).astype(np.uint32);steil[mun:mun+nv,mu:mu+nu][g]=np.clip(w['steil'][g],0,90)
        return dict(nu=NU,nv=NV,ds=ds,dh=dh,h0=float(hh[0]),s0=float(w['s0']-mu*ds),feld=feld,steil=steil)
    # ---------- Routen ueber selbst gefundene Waende und ueber das Gelaende ----------
    def routen_felder(s):
        """Alle recherchierten Routen, die nicht ueber das Pixelverfahren einer Handwand laufen. Zwischen den Wegpunkten wird alle paar Meter der naechste Wandpunkt gesucht
        (die Hoehe zaehlt dreifach), sonst das Gelaende darunter. Die Felder darunter sind die Kette, Luecken schliesst der kuerzeste Weg ueber Nachbarn, die Route ist also auch
        am Rand und ueber zwei Netze durchgehend. Auf den Kletterfeldern der Kette zaehlt der Grad des Abschnitts (REGELN Abschnitt 6). Teilen sich mehrere Routen ein Feld,
        zaehlt die leichteste, und jede Route bekommt ihre schwerste Stelle auf einem Feld, das sie mit keiner leichteren teilt."""
        F=s.F;res=s.res;hand={w['D']['ziel'] for w in s.W if 'D' in w};s.routen_warn=[];F0=F['fels'].copy()
        if s.W:
            g_=[w['g'] for w in s.W];WX=np.concatenate([w['X'][g] for w,g in zip(s.W,g_)]);WY=np.concatenate([w['Y'][g] for w,g in zip(s.W,g_)]);WZ=np.concatenate([w['Z'][g] for w,g in zip(s.W,g_)])
            WF=np.concatenate([w['lab'][g]+w['off'] for w,g in zip(s.W,g_)]);WI=np.concatenate([np.full(int(g.sum()),i) for i,g in enumerate(g_)]);WU=np.concatenate([np.nonzero(g)[1] for g in g_]);baum=cKDTree(np.stack([WX,WY,WZ*3],1))
        nb={}
        for a,b in s.P.tolist():nb.setdefault(a,[]).append(b);nb.setdefault(b,[]).append(a)
        def bfs(a,b):
            vor={a:None};q=[a]
            for x in q:
                if x==b:break
                for y in nb.get(x,()):
                    if y not in vor:vor[y]=x;q.append(y)
            w=[b]
            while vor.get(w[-1]) is not None:w.append(vor[w[-1]])
            return w[::-1]
        def punkt(x,y,z,gel):      # Feld, Ort und (Netz, Saeule) unter einem Punkt der Linie
            i=int(np.clip(round(y/res),0,s.ny-1));j=int(np.clip(round(x/res),0,s.nx-1));zg=float(s.z[i,j])
            if s.W and not gel:
                d,k=baum.query([x,y,z*3])
                if d<60 or s.maske[i,j]:return int(WF[k]),(float(WX[k]),float(WY[k]),float(WZ[k])),(int(WI[k]),int(WU[k]))
            return int(s.feld_bei(i,j)),(x,y,zg),None
        alle=[]
        for D in s.recherche_alle():
            for r in D.get('routen',[]):
                if D['ziel'] in hand and r.get('verlauf')!='gelaende':continue
                gel=r.get('verlauf')=='gelaende';wp=[(*s.lokal(p['lat'],p['lon']),float(p['z'])) for p in r['wegpunkte']];ket=[];lin=[];net=[]
                for (x0,y0,z0),(x1,y1,z1) in zip(wp,wp[1:]):
                    m=max(2,int(math.sqrt((x1-x0)**2+(y1-y0)**2+(z1-z0)**2)/6))
                    for q in range(m+1):
                        f,o,nu_=punkt(x0+(x1-x0)*q/m,y0+(y1-y0)*q/m,z0+(z1-z0)*q/m,gel)
                        if not ket:ket.append(f)
                        elif ket[-1]!=f:
                            if f not in nb.get(ket[-1],()):ket+=bfs(ket[-1],f)[1:-1]
                            ket.append(f)
                        if not lin or lin[-1]!=o:lin.append(o);net.append(nu_)
                k2=[]      # keine Schleifen: kommt ein Feld noch einmal, faellt der Umweg dazwischen weg
                for f in ket:
                    if f in k2:del k2[k2.index(f)+1:]
                    else:k2.append(f)
                if gel:      # ein Weg ueber das Gelaende endet am Rand einer Wand, nicht auf ihrem obersten Feld (der Gipfelpunkt liegt oft unter dem Wandnetz)
                    while len(k2)>2 and F['wand'][k2[-1]]>0 and F['steil'][k2[-1]]>60:k2.pop()
                    while len(k2)>2 and F['wand'][k2[0]]>0 and F['steil'][k2[0]]>60:k2.pop(0)
                ket=k2;ab=r['abschnitte'];ob=np.array([a['bis_z'] for a in ab]);sek=np.maximum.accumulate(np.clip(np.searchsorted(ob,F['z'][ket],side='left'),0,len(ab)-1))
                # Abseilen hat nichts mit der Kletterschwierigkeit zu tun (Nachtrag 2): Abseilstelle ist jeder Abschnitt mit abseilen aus der Recherche und auf Wegen ueber das Gelaende jedes Feld ueber 60 Grad ohne belegten Klettergrad
                r['_abm']=np.array([bool(ab[j_].get('abseilen')) or (gel and F['steil'][f]>60 and (ab[j_].get('fels') or 0)<4) for f,j_ in zip(ket,sek)])
                alle.append((D,r,ket,lin,net,sek))
        # Werte: je Feld der leichteste Abschnitt aller Routen, die darueber laufen
        rang={'A':0,'B':1,'C':2};fw={};alt=F['routen']>0      # Felder echter Routen der Handwand bleiben
        ortf={int(o['feld']) for o in s.orte if o['art']!='gipfel'};s.geh_zu_klettern=0
        for D in s.recherche_alle():      # eingetragene Orte dieser Dateien (Baender, Lager) bleiben, was sie sind
            if D.get('ziel') in hand:continue
            for o in D.get('orte',[]):
                if o['art']!='gipfel':ortf.add(punkt(*s.lokal(o['lat'],o['lon']),float(o['z']),o['art'] not in ('scharte','lager','markant'))[0])
        for n_,(D,r,ket,lin,net,sek) in enumerate(alle):
            ab=r['abschnitte']
            for q_,(f,j_) in enumerate(zip(ket,sek)):
                a=ab[int(j_)]
                if alt[f] or not a.get('fels') or r['_abm'][q_]:continue      # an einer Abseilstelle behaelt das Feld seine eigene Schwierigkeit (Nachtrag 2)
                if r.get('verlauf')=='gelaende' and a['fels']<4 and F['steil'][f]>60:continue      # ein Weg ueber das Gelaende macht keine steile Wand leicht: ohne belegten Grad zaehlt die Schaetzung aus der Steilheit
                if F['art'][f]!=2:      # Gehfeld in einem Abschnitt ab Fels 3: der Wert des Abschnitts muss im Feld stehen (Nachtrag 17.12.2026)
                    if a['fels']<3 or F['art'][f]==3 or f in ortf or F['h_lager'][f]==1:continue
                    F['art'][f]=2;s.geh_zu_klettern+=1
                    if F['boden'][f]==8:F['boden'][f]=0
                e=(int(a['fels']),rang.get(r.get('wichtig','C'),2),n_,a);fw[f]=min(fw.get(f,e),e,key=lambda e:e[:3])
        def setze(f,wert,a):
            F['fels'][f]=wert;F['h_fels'][f]=1;st=int(F['steil'][f])
            if a.get('baustein') in BAUSTEIN:F['baustein'][f]=BAUSTEIN.index(a['baustein'])
            b=int(F['baustein'][f])
            if b==0:b=10
            if b==17 and st<75:F['steil'][f]=95;F['steil_schwer'][f]=max(F['steil_schwer'][f],95)      # das Hoehenmodell zeigt keine Daecher
            if b==16 and st<60:b=12
            if b==10 and (wert>5 or st>75):b=16 if st>=60 else 12
            F['baustein'][f]=b;F['griffe'][f]=1+int(np.argmin([abs(int(wert_fels(np.array([float(st)]),np.array([q]))[0])-wert)+.01*abs(q-3) for q in range(1,6)]));F['h_griffe'][f]=3
            hk=int(a.get('haken') or 0) if wert>=6 else 0
            if wert>=6 and hk==0:hk=2
            if b in (13,15) and hk>2:hk=2
            F['haken'][f]=hk;F['h_haken'][f]=1 if a.get('haken') else 3
        for f,e in fw.items():setze(f,e[0],e[3])
        # schwerste Stelle je Route
        aufw={}
        for n_,(D,r,ket,lin,net,sek) in enumerate(alle):
            for f,m_ in zip(ket,r['_abm']):
                if not m_:aufw.setdefault(f,[]).append(int(r.get('wert_fels') or 0))
        for n_,(D,r,ket,lin,net,sek) in sorted(enumerate(alle),key=lambda x:-(x[1][1].get('wert_fels') or 0)):
            w_=int(r.get('wert_fels') or 0);ab=r['abschnitte'];ob=np.array([a['bis_z'] for a in ab]);ket_=[f for f,m_ in zip(ket,r['_abm']) if not m_];kl=[f for f in ket_ if F['art'][f]==2];mx=max([int(F['fels'][f]) for f in ket_]+[0])      # Abseilabschnitte zaehlen im Wert der Route nicht mit
            if mx>w_:
                for f in kl:      # ein Feld der Kette ist schwerer als die Route: nur moeglich auf Feldern einer anderen echten Route
                    if F['fels'][f]>w_ and not alt[f] and f in fw:setze(f,w_,ab[int(np.clip(np.searchsorted(ob,F['z'][f],side='left'),0,len(ab)-1))])
                mx=max([int(F['fels'][f]) for f in ket_]+[0])
            if mx<w_ and kl:
                kand=[f for f in kl if not alt[f] and min(aufw[f])>=w_]
                if kand:
                    sek=lambda f:ab[int(np.clip(np.searchsorted(ob,F['z'][f],side='left'),0,len(ab)-1))];f=max(kand,key=lambda f:(int(sek(f).get('fels') or 0)==w_,int(F['wand'][f])==0,-abs(int(F0[f])-w_),int(F['steil'][f])));setze(f,w_,sek(f));mx=w_      # am liebsten im passenden Abschnitt, sonst abseits der Wandnetze dort, wo das Gelände dem Wert am nächsten kommt
            r['_wert']=max([int(F['fels'][f]) for f in ket_]+[0])
            if r['_wert']!=w_:s.routen_warn.append((r['name'],w_,r['_wert']))
        # Ausgabe
        for D,r,ket,lin,net,sek in alle:
            abm=r['_abm'];F['routen'][np.unique(np.array(ket)[~abm])]+=1;wz=np.bincount(F['wand'][ket].astype(int),minlength=len(s.W)+1);wi=int(np.argmax(wz[1:]))+1 if wz[1:].sum()>0 else 0;w=s.W[wi-1] if wi else None;st=max(1,len(lin)//300)
            L_=[[round(x,1),round(y,1),round(z,1)] for x,y,z in lin[::st]]+[[round(v,1) for v in lin[-1]]]
            lw=[[round(float(w['sm'][int(round((o[2]-w['h0'])/w['dh'])),nu_[1]]) if not w['W'].get('selbst') else w['s0']+nu_[1]*w['ds'],1),round(o[2],1)] for o,nu_ in zip(lin,net) if nu_ is not None and nu_[0]==wi-1][::st] if w is not None else []
            hz=np.array([F['z'][f] for f in ket]);ab=[]
            lauf=[]      # Stuecke der Kette mit gleichem Abschnitt, Abseilstellen als eigene Stuecke
            for i_,(j_,m_) in enumerate(zip(sek,abm)):
                if lauf and lauf[-1][1]==bool(m_) and (m_ or lauf[-1][0]==int(j_)):      # Abseilstellen direkt hintereinander sind eine
                    lauf[-1][3]=i_
                    if m_ and r['abschnitte'][int(j_)].get('abseilen'):lauf[-1][0]=int(j_)
                else:lauf.append([int(j_),bool(m_),i_,i_])
            for j_,a in enumerate(r['abschnitte']):
                st_=[l for l in lauf if l[0]==j_]
                if not st_:ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=0,felder_bis=-1,**(dict(abseilen=True,hoehe_m=int(a.get('hoehe_m') or 0)) if a.get('abseilen') else {})))
                for _,m_,v_,b_ in st_:
                    if m_:
                        fu,fo=ket[v_],ket[b_];un=[round(float(F['x'][fu]),1),round(float(F['y'][fu]),1),round(float(F['zmin'][fu]),1)];ob_=[round(float(F['x'][fo]),1),round(float(F['y'][fo]),1),round(float(F['zmax'][fo]),1)]
                        ab.append(dict(name=a['name'] if a.get('abseilen') else 'Abseilstelle',von=int(un[2]),bis=int(ob_[2]),baustein='Steile Wand',fels=0,eis=0,haken=0,markant=False,felder_von=v_,felder_bis=b_,abseilen=True,hoehe_m=int(round(ob_[2]-un[2])),unten=un,oben=ob_))
                    else:ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=v_,felder_bis=b_))
            pk=[punkt(*s.lokal(p['lat'],p['lon']),float(p['z']),r.get('verlauf')=='gelaende')[1] for p in r['wegpunkte']]
            s.routen_out.append(dict(id=r['id'],ziel=D['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=r.get('erstbegeher'),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r['_wert'] if (r.get('verlauf')=='gelaende' and (r.get('wert_fels') or 0)<=2) else r.get('wert_fels'),wert_eis=r.get('wert_eis',0),stufe=r.get('stufe'),wand=w['kurz'] if w is not None else None,
                laenge_m=int(sum(math.sqrt((b[0]-a[0])**2+(b[1]-a[1])**2+(b[2]-a[2])**2) for a,b in zip(L_,L_[1:]))),hoehenmeter=int(L_[-1][2]-L_[0][2]),felder=[int(f) for f in ket],wegpunkte=[dict(name=p.get('name'),x=round(o[0],1),y=round(o[1],1),z=p['z'],lat=p['lat'],lon=p['lon'],genau=p.get('genau')) for p,o in zip(r['wegpunkte'],pk)],
                abschnitte=ab,linie=L_,linie_wand=lw,quellen=r.get('quellen',[]),offen=r.get('offen','')+('' if r['_wert']==(r.get('wert_fels') or 0) else ' Im Modell ist die schwerste Stelle %d statt %d.'%(r['_wert'],r.get('wert_fels') or 0))))
        # Orte der Recherche ohne Handwand
        for D in s.recherche_alle():
            if D.get('ziel') in hand:continue
            for o in D.get('orte',[]):
                if o['art']=='gipfel' and any(q['art']=='gipfel' and q['name']==o['name'] for q in s.orte):continue
                x,y=s.lokal(o['lat'],o['lon']);f,p_,_=punkt(x,y,float(o['z']),o['art'] not in ('scharte','lager','markant'))
                if o.get('lager') is not None:F['lager'][f]=int(o['lager']);F['h_lager'][f]=1
                e=dict(art=o['art'],name=o['name'],x=round(p_[0],1),y=round(p_[1],1),z=o['z'],feld=f,hoehe_echt=o['z'],hoehe_modell=round(float(F['z'][f])),baujahr=o.get('baujahr'),lager=o.get('lager'),quelle=o.get('quelle'),herkunft='belegt' if o.get('genau')=='belegt' else 'geschätzt')
                if o.get('dienst'):e['dienst']=o['dienst']
                s.orte.append(e)
        print('Routen über Felder',len(alle),'Gehfelder zu Kletterfeldern',s.geh_zu_klettern,'Orte',len(s.orte),'schwerste Stelle passt nicht',s.routen_warn,flush=True)
    # ---------- keine Wand zu leicht ----------
    def wandname(s,w):      # wie in widerspruch.py: der Name der ersten Ansicht, sonst das Kuerzel
        a=w['W'].get('ansichten');return (a[0]['name'] if a else w['kurz']) if a is not None else w['name']
    def waende_sperren(s):
        """Keine Wand zu leicht (REGELN Abschnitt 8, Punkt 10). Durch jede Wand ab 150 m darf frei kein Weg fuehren, der leichter ist als der Vergleichswert
        (Konfig leichteste_frei, sonst die leichteste echte Route dort, sonst geschaetzt aus der mittleren Steilheit). Zu leichte Wege werden mit glatten Stellen versperrt:
        gesucht wird das kleinste Band von Feldern quer durch die Wand, das alle zu leichten Wege trennt. Ab 70 Grad werden diese Felder spiegelglatt (frei 9 oder 10, nur mit Bohrhaken),
        wo die Wand flacher ist, werden die Griffe so viel schlechter wie noetig. Felder auf echten Routen bleiben. Ein freier Weg mit genau dem Vergleichswert bleibt uebrig."""
        import heapq
        from scipy.sparse import csr_matrix
        from scipy.sparse.csgraph import maximum_flow,breadth_first_order
        F=s.F;P=s.P;kfg=s.K.get('leichteste_frei',{});routen=[np.array(r['felder']) for r in s.routen_out if r.get('art')!='ATTEMPT'];UN=10**6;s.sperren=dict(waende=0,felder=0,tore=0,offen=[])
        wp=F['wand'][P[:,0]];PA=P[(wp>0)&(wp==F['wand'][P[:,1]])]
        def engpass(Wm,nb,start,ziel):      # leichtester Weg von unten nach oben: wie schwer ist seine schwerste Stelle
            dist={int(i):int(Wm[i]) for i in np.flatnonzero(start)};q=[(d,i) for i,d in dist.items()];heapq.heapify(q)
            while q:
                d,i=heapq.heappop(q)
                if d!=dist[i]:continue
                if ziel[i]:return d
                for j in nb[i]:
                    e=max(d,int(Wm[j]))
                    if j not in dist or e<dist[j]:dist[j]=e;heapq.heappush(q,(e,j))
            return 99
        for wi,w in enumerate(s.W):
            off,nn=w['off'],w['n'];m=np.arange(off,off+nn)
            if not nn:continue
            z0,z1=float(F['zmin'][m].min()),float(F['zmax'][m].max());H=z1-z0
            if H<150:continue
            Wg=np.maximum(F['fels'],F['eis']).astype(int);name=s.wandname(w)
            if name in kfg:soll=int(kfg[name])
            else:
                r=[int(Wg[q].max()) for q in routen if len(q) and (F['wand'][q]==wi+1).mean()>.5 and F['zmax'][q[F['wand'][q]==wi+1]].max()>z1-.12*H]      # nur Routen, die oben ankommen
                if r:soll=min(r)
                else:
                    st_=np.average(F['steil'][m],weights=np.maximum(F['flaeche'][m],1));soll=8 if st_>=80 else 7 if st_>=75 else 6 if st_>=70 else 5
            pp=PA[(PA[:,0]>=off)&(PA[:,0]<off+nn)]-off;nb=[[] for _ in range(nn)]
            for a,b in pp.tolist():nb[a].append(b);nb[b].append(a)
            start=F['zmin'][m]<z0+.15*H;ziel=F['zmax'][m]>z1-.12*H;Wm=Wg[m].copy()
            if engpass(Wm,nb,start,ziel)>=soll:continue
            st=F['steil'][m].astype('f4');g0=F['griffe'][m].astype(int);bs0=F['baustein'][m].copy();fest=(F['routen'][m]>0)|(F['h_fels'][m]==1)|(F['art'][m]!=2);L=Wm<soll
            stufen=np.stack([wert_fels(st,np.full(nn,q)) for q in range(1,6)],1).astype(int)      # Wert je Feld bei Griffen 1 bis 5
            if soll>=8:stufen[(st>60)&(st<70),4]=8      # Vergleichswert 8 in einer Wand um 65 Grad: spiegelglatt ist dort drei über dem Grundwert (Konzept: Griffe verschieben um bis zu 3 schwerer), sonst gäbe es keine Sperre
            ab=np.arange(1,6)[None,:]>=np.maximum(g0,1)[:,None];flach_g=np.where((ab&(stufen>=soll)).any(1),(ab&(stufen>=soll)).argmax(1)+1,0);genau_g=np.where((ab&(stufen==soll)).any(1),(ab&(stufen==soll)).argmax(1)+1,0)
            glatt=st>=70;kann=L&~fest&(glatt|(flach_g>0));riss=np.isin(bs0,(13,14,15))
            # kleinstes Band: jedes Feld ist eine Kante von seinem Eingang zu seinem Ausgang. Zwischen Rissen ist die Sperre billiger als auf einem Riss, flache Felder kosten etwas mehr
            kap=np.where(kann,np.where(glatt,np.where(riss,1200,1000),1100)-np.where(genau_g>0,40,0),UN);idx=np.flatnonzero(L);S_,T_=2*nn,2*nn+1;zz=[];ss=[]
            for a,b in pp.tolist():
                if L[a] and L[b]:zz+=[2*a+1,2*b+1];ss+=[2*b,2*a]
            for i in idx:
                if start[i]:zz.append(S_);ss.append(2*i)
                if ziel[i]:zz.append(2*i+1);ss.append(T_)
            def schnitt(kp):      # kleinstes Band bei diesen Kosten, None wenn es keins gibt
                C=csr_matrix((np.r_[kp[idx],np.full(len(zz),UN)].astype(np.int32),(np.r_[2*idx,zz],np.r_[2*idx+1,ss])),shape=(2*nn+2,2*nn+2));C.sum_duplicates();fl=maximum_flow(C,S_,T_)
                if fl.flow_value>=UN:return None
                R=(C-fl.flow).tocsr();R.data=(R.data>0).astype(np.int8);R.eliminate_zeros();er=np.zeros(2*nn+2,bool);er[breadth_first_order(R,S_,return_predecessors=False)]=True;return idx[er[2*idx]&~er[2*idx+1]]
            sperr_g=np.where(glatt,5,flach_g)
            def probe(bd,tor):      # leichtester Weg, wenn dieses Band gesperrt ist und tor genau den Vergleichswert bekommt
                Wt=Wm.copy();Wt[bd]=stufen[bd,sperr_g[bd]-1]
                if tor is not None:Wt[tor]=soll
                return engpass(Wt,nb,start,ziel)
            band=schnitt(kap)
            if band is None:      # ein zu leichter Weg fuehrt nur ueber Felder, die bleiben muessen (echte Routen, Baender) oder zu flach sind
                s.sperren['offen'].append((name,soll,'geht nicht zu sperren'));continue
            tor=None;e=probe(band,None)
            if e>soll:      # kein freier Weg mehr: ein Feld des Bands bekommt genau den Vergleichswert und bleibt als Durchschlupf, am liebsten an einem Riss
                for i in sorted(band[genau_g[band]>0],key=lambda i:(not riss[i],-st[i])):
                    if probe(band,i)==soll:tor=i;e=soll;break
            if e>soll:      # im Band geht das nicht: einen Weg von unten nach oben festhalten, auf ihm ein Feld als Durchschlupf setzen und das Band um diesen Weg herum neu suchen
                def kette(von,nach,erlaubt):      # kuerzester Weg ueber erlaubte Felder
                    vor={int(i):-1 for i in von};q=list(vor)
                    for i in q:
                        if nach[i]:
                            k_=[i]
                            while vor[k_[-1]]>=0:k_.append(vor[k_[-1]])
                            return k_[::-1]
                        for j_ in nb[i]:
                            if erlaubt[j_] and j_ not in vor:vor[j_]=i;q.append(j_)
                    return None
                xyz=np.stack([F['x'][m],F['y'][m],F['z'][m]],1);kand=np.flatnonzero(L&~fest&(genau_g>0)&~np.isin(np.arange(nn),band))
                if len(kand):kand=kand[np.argsort(cKDTree(xyz[band]).query(xyz[kand])[0])][:40]      # am liebsten nah am gefundenen Band
                best=None
                for x in kand:
                    nur=np.zeros(nn,bool);nur[x]=True;q1=kette(np.flatnonzero(start&L),nur,L)
                    if q1 is None:continue
                    frei_=L.copy();frei_[q1[:-1]]=False;q2=kette([int(x)],ziel,frei_)
                    if q2 is None:continue
                    k2=kap.copy();k2[q1]=UN;k2[q2]=UN;k2[x]=0;b2=schnitt(k2)
                    if b2 is None:continue
                    b2=b2[b2!=x]
                    if (best is None or len(b2)<len(best[0])) and probe(b2,x)==soll:best=(b2,x)
                if best:band,tor=best;e=soll
            def setze(i,g):
                j=off+i;F['griffe'][j]=g;F['fels'][j]=stufen[i,g-1];F['haken'][j]=0 if F['fels'][j]<6 else (1,1,2,3,4)[g-1]
                if ((F['haken'][j]>=3 or g>=4) and bs0[i] in (13,14,15)) or (bs0[i]==10 and (F['fels'][j]>5 or st[i]>75)):F['baustein'][j]=16 if st[i]>=70 else 12      # ein glattes Feld ist kein Riss mehr
            for i in band:
                if i!=tor:setze(i,sperr_g[i])
            if tor is not None:setze(tor,genau_g[tor]);s.sperren['tore']+=1
            s.sperren['waende']+=1;s.sperren['felder']+=len(set(band.tolist())|({int(tor)} if tor is not None else set()))
            if e!=soll:s.sperren['offen'].append((name,soll,'leichtester Weg jetzt %d'%e))
        print('Wände gesperrt',s.sperren['waende'],'Felder glatter',s.sperren['felder'],'Durchschlupf gesetzt',s.sperren['tore'],'offen',len(s.sperren['offen']),s.sperren['offen'][:12],flush=True)
    def weitab_zusammen(s):
        """Weitab grosse Felder: benachbarte Felder weitab mit gleichem Untergrund paarweise zusammenlegen, solange das neue Feld hoechstens rund 300 mal 300 m gross,
        hoechstens 100 m hoch und nicht zu lang ist. Mehrere Runden, jede Runde hoechstens ein Partner je Feld."""
        if not s.weitab.any():return
        res=s.res;xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);area=(res*res/np.maximum(s.n[2],.05)).astype('f4');s.lab[s.maske]=-1
        for runde in range(9):
            n=form.cc(s.lab);g=s.lab>=0;l=s.lab[g];S,lo,hi=form.summen(l,xx[g],yy[g],s.z[g],area[g],n);lo,hi=form.spanne(l,s.zlo[g],s.zhi[g],n);N=np.maximum(S[:,0],1)
            wt=np.bincount(l,s.weitab[g],n)/N>.5;bo=np.array([np.bincount(l,(s.boden[g]==c),n) for c in range(9)]).argmax(0);P=[]
            for a,b in ((s.lab[:,:-1],s.lab[:,1:]),(s.lab[:-1],s.lab[1:])):
                m=(a!=b)&(a>=0)&(b>=0);m[m]=wt[a[m]]&wt[b[m]]&(bo[a[m]]==bo[b[m]]);P.append(np.stack([np.minimum(a[m],b[m]),np.maximum(a[m],b[m])],1))
            P=np.concatenate(P).astype(np.int64)
            if not len(P):break
            u,c=np.unique(P[:,0]*n+P[:,1],return_counts=True);a=u//n;b=u%n;Mz=form.masse(S[a]+S[b],np.minimum(lo[a],lo[b]),np.maximum(hi[a],hi[b]))
            ok=(Mz['A']<=90000)&(Mz['H']<=104)&(Mz['L']/Mz['W']<=2.85)&(Mz['W']>=form.BREIT+2);a,b,c=a[ok],b[ok],c[ok];o=np.argsort(-c);frei=np.ones(n,bool);ziel=np.arange(n);k=0
            for i in o:      # laengste gemeinsame Grenze zuerst
                if frei[a[i]] and frei[b[i]]:frei[a[i]]=frei[b[i]]=False;ziel[b[i]]=a[i];k+=1
            if not k:break
            s.lab[g]=ziel[l].astype(np.int32)
        print('weitab zusammengelegt, Felder weitab jetzt',int(wt.sum()),flush=True)
    def rand_an_netz(s):
        res=s.res;n=s.n0;g=~s.maske;l=s.lab[g];xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);area=(res*res/np.maximum(s.n[2],.05)).astype('f4')
        S,lo,hi=form.summen(l,xx[g],yy[g],s.z[g],area[g],n);lo,hi=form.spanne(l,s.zlo[g],s.zhi[g],n);F=s.F;frei=(F['grat'][:n]==1)|(F['art'][:n]==3)|(F['art'][:n]==0);freih=F['art'][:n]==3
        ort=[o['feld'] for o in s.orte if o['art']!='gipfel' and o['feld']<n];frei[ort]=True;freih[ort]=True;eng,hoch=form.verstoss(form.masse(S,lo,hi),frei,freih)
        an=np.zeros(n,bool);m=(s.P[:,0]<n)&(s.P[:,1]>=n);an[s.P[m,0]]=True;ohne=np.ones(n,bool);m2=(s.P[:,0]<n)&(s.P[:,1]<n);ohne[s.P[m2,0]]=False;ohne[s.P[m2,1]]=False;weg=(eng|hoch)&an&((F['steil'][:n]>=40)|ohne)      # steil oder ganz ohne Nachbarn im Gelaende
        if not weg.any():return False
        px=np.zeros(s.z.shape,bool);px[g]=weg[l];s.maske[px]=True;s.maske_bild[px]=np.maximum(s.maske_bild[px],160);print('Streifen am Rand von Wandnetzen an die Netze gegeben',int(weg.sum()),flush=True);return True
    def formen(s,teilen,runden=44):
        # Formregeln (form.py): keine schmalen Streifen, hoechstens rund 100 m hoch
        res=s.res;xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);area=(res*res/np.maximum(s.n[2],.05)).astype('f4')
        s.lab[s.maske]=-1;fp=np.where(s.boden==7,2,np.where(s.boden==8,3,s.grat.astype('u1'))).astype('u1');s.n0=form.formen(s.lab,xx,yy,s.z,area,s.steil,fp,teilen=teilen,runden=runden,zr=(s.zlo,s.zhi));s.grat=fp==1;s.boden[fp==3]=8
        for w in s.W:
            pk=[]
            if 'D' in w:
                g=w['g'];vu=np.argwhere(g);b3=cKDTree(np.stack([w['X'][g],w['Y'][g],w['Z'][g]*3],1))
                for o in w['D'].get('orte',[]):
                    if o['art']=='gipfel':continue
                    x,y=s.lokal(o['lat'],o['lon']);q=b3.query([x,y,o['z']*3])
                    if q[0]<120:pk.append(tuple(vu[q[1]]))
            fp=w['grat'].astype('u1');w['flaeche']=form.wandflaeche(w['X'],w['Y'],w['g'],w['ds'],w['dh']);w['n']=form.formen(w['lab'],np.nan_to_num(w['X']),np.nan_to_num(w['Y']),w['Z'],w['flaeche'],w['steil'],fp,w.get('RW'),pk,teilen=teilen,runden=runden,pfad=w.get('RP'),mit=(w['RW'],w['RA']) if 'RW' in w else (),zr=(w['Z']-w['dh']/2,w['Z']+w['dh']/2));w['grat']=fp==1
    def nummern(s):
        s.lab[s.maske]=-1;s.n0=form.cc(s.lab);off=s.n0
        for w in s.W:w['lab'][~w['g']]=-1;w['n']=form.cc(w['lab']);w['off']=off;off+=w['n']
        s.nf=off
    def umschlossen_weg(s):
        # keine Felder in Feldern: was ganz in einem einzigen Feld steckt, gehoert dazu. Ausnahmen sind Wasser und die Orte aus der Recherche
        ids=np.where(s.maske,s.masken_feld,s.lab);rand=np.zeros(s.nf,bool);rand[np.unique(np.r_[ids[0],ids[-1],ids[:,0],ids[:,-1]])]=True
        wa=s.F['art']==3;wn=np.zeros(s.nf,bool);mw=wa[s.P[:,0]]&wa[s.P[:,1]];wn[s.P[mw,0]]=True;wn[s.P[mw,1]]=True;frei=wa&((s.F['flaeche']>=400)|wn);frei[[o['feld'] for o in s.orte if o['art']!='gipfel']]=True;ziel=form.umschlossen(s.P,s.nf,rand,frei);n=0
        m=np.arange(s.nf);ok=(ziel>=0)&(m<s.n0)&(ziel<s.n0)
        # Kuppe: wuerde das Feld drumherum mit dem umschlossenen zusammen zu hoch, wird nicht zusammengelegt (das Teilen nach der Hoehe macht sonst wieder eine Kuppe im Ring).
        # Stattdessen wird das Feld drumherum durch die Mitte des umschlossenen in zwei Haelften geteilt, dann grenzt es an zwei Felder
        F=s.F;zu=np.maximum(F['zmax'],F['zmax'][np.maximum(ziel,0)])-np.minimum(F['zmin'],F['zmin'][np.maximum(ziel,0)])>form.HOCH-5;kuppe=np.flatnonzero(ok&zu);gm=~s.maske;erledigt=set();haelften=[]
        for e in kuppe:
            Z=int(ziel[e])
            if Z in erledigt:continue
            erledigt.add(Z);ii,jj=np.nonzero((s.lab==Z)&gm)
            if not len(ii):continue
            quer=(jj.max()-jj.min())>=(ii.max()-ii.min());seite=(jj*s.res>F['x'][e]) if quer else (ii*s.res>F['y'][e])
            if seite.any() and not seite.all():haelften.append((ii[seite],jj[seite]));n+=1
        ok&=~np.isin(ziel,list(erledigt));m[ok]=ziel[ok];n+=int(ok.sum());s.lab[gm]=m[s.lab[gm]]
        for k,(ii,jj) in enumerate(haelften):s.lab[ii,jj]=s.nf+k      # neue Nummer, nummern() zaehlt danach neu durch
        for w in s.W:
            a,e=w['off'],w['off']+w['n'];mw=np.arange(s.nf);ok=(ziel>=0)&(mw>=a)&(mw<e)&(ziel>=a)&(ziel<e);mw[ok]=ziel[ok];n+=int(ok.sum());g=w['g'];w['lab'][g]=(mw[w['lab'][g]+a]-a).astype(np.int32)
        kr=(ziel>=s.n0)&(np.arange(s.nf)<s.n0)      # Gelaendefeld, das ganz in einem Feld eines Wandnetzes steckt: es gehoert zum Netz
        if kr.any():
            px=kr[np.where(s.maske,0,s.lab)]&~s.maske;s.maske[px]=True;s.maske_bild[px]=np.maximum(s.maske_bild[px],160);n+=int(kr.sum())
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
                if r.get('verlauf')=='gelaende':continue      # laeuft neben der Wand ueber das Gelaende: routen_felder()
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
                ai=np.maximum.accumulate(ai);nr0=len(w['abs']);w['abs']+=[dict(a,_r=r['id']) for a in ab];w.setdefault('pfad_ai',{})[r['id']]=ai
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
        for k,t in [('x','f4'),('y','f4'),('z','f4'),('flaeche','f4'),('zmin','f4'),('zmax','f4'),('serac','f4'),('stein','f4'),('law_hang','u4'),('law_1','u2'),('law_2','u2'),('law_3','u2'),('law_4','u2'),('routen','u2'),('wand','u2')]:F[k]=neu(t)
        for k in 'steil steil_leicht steil_schwer richtung art baustein boden gletscher gestein griffe haken fest fels eis anteil_eis lager law_richtung law_wand spalten spalten_richtung randkluft h_spalten grat wechte wechte_richtung wechte_mittel wechte_gross gefahr_law gefahr_stein gefahr_serac h_griffe h_haken h_fels h_eis h_fest h_gestein h_lager h_wechte weitab'.split():F[k]=neu('u1')
        F['spalten_richtung'][:]=255;F['wechte_richtung'][:]=255;F['h_spalten'][:]=3;F['h_wechte'][:]=3;F['h_griffe'][:]=3;F['h_haken'][:]=3;F['h_fels'][:]=2;F['h_fest'][:]=3;F['h_gestein'][:]=1;F['h_lager'][:]=2
        saat=s.K['nr']
        def teil(lab,gm,off,nn,X,Y,Z,steil,area,richt,zlo,zhi):
            l=lab[gm];c=np.bincount(l,minlength=nn).astype('f8');c[c==0]=1;mit=lambda a:np.bincount(l,a[gm].astype('f8'),nn)/c
            F['x'][off:off+nn]=mit(X);F['y'][off:off+nn]=mit(Y);F['z'][off:off+nn]=mit(Z);F['steil'][off:off+nn]=np.round(mit(steil))
            F['flaeche'][off:off+nn]=np.bincount(l,area[gm].astype('f8'),nn);o=np.argsort(l,kind='stable');ls=l[o];gr=np.r_[0,np.flatnonzero(np.diff(ls))+1,len(ls)]
            st=steil[gm][o];ids=ls[gr[:-1]];F['zmin'][off+ids]=np.minimum.reduceat(zlo[gm][o],gr[:-1]);F['zmax'][off+ids]=np.maximum.reduceat(zhi[gm][o],gr[:-1])
            # 30 und 90 Prozent der Steilheit je Feld
            o2=np.lexsort((st,ls));st2=st[o2];anz=np.diff(gr);F['steil_leicht'][off+ids]=np.round(st2[gr[:-1]+(anz*.3).astype(int)]);F['steil_schwer'][off+ids]=np.round(st2[gr[:-1]+np.minimum((anz*.9).astype(int),anz-1)])
            F['steil_leicht'][off:off+nn]=np.minimum(F['steil_leicht'][off:off+nn],F['steil'][off:off+nn]);F['steil_schwer'][off:off+nn]=np.maximum(F['steil_schwer'][off:off+nn],F['steil'][off:off+nn])      # die mittlere Steilheit liegt immer zwischen der leichten und der steilen Stelle
            if richt is not None:
                si=np.bincount(l,np.sin(np.radians(richt[gm])),nn);co=np.bincount(l,np.cos(np.radians(richt[gm])),nn);F['richtung'][off:off+nn]=np.round((np.degrees(np.arctan2(si,co))%360)/2)%180
            return l,c,mit
        gm=~s.maske;area=(res*res/np.maximum(s.n[2],.05)).astype('f4');xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res)
        l,c,mit=teil(s.lab,gm,0,s.n0,xx,yy,s.z,s.steil,area,s.richt,s.zlo,s.zhi);n0=s.n0;sl=slice(0,n0)
        mehr=lambda a,k:np.array([np.bincount(l,(a[gm]==i).astype('f8'),n0) for i in range(k)]).argmax(0)
        bo=mehr(s.boden,9).astype('u1');F['boden'][sl]=bo;F['weitab'][sl]=mit(s.weitab)>.5;F['grat'][sl]=(mit(s.grat)>.5)&(F['steil'][sl]<=65);F['gestein'][sl]=0;F['fest'][sl]=s.K['gestein'].get('fest',1)
        gf=np.select([(v:=rausch(F['x'][sl]/60,F['y'][sl]/60,saat))<.15,v<.55,v<.88],[2,3,4],5).astype('u1')
        stl,stm=F['steil_leicht'][sl].astype('f4'),F['steil'][sl].astype('f4');bo[np.isin(bo,(1,2,3,6))&(stm>65)]=0;bo[(bo==8)&(stm>50)]=0;F['boden'][sl]=bo      # so steil haelt kein Wald, kein Geroell und kein Weg
        fels_b=bo==0;geh=np.where(fels_b|(bo==1),stl<35,stl<32)&(stm<=50)
        art=np.where(bo==7,3,np.where(bo==8,0,np.where(geh,1,2))).astype('u1');F['art'][sl]=art;kl=art==2
        F['griffe'][sl]=np.where(kl,gf,0);F['fels'][sl]=np.where(kl,wert_fels(stm,gf),0)
        F['baustein'][sl]=np.select([art!=2,F['grat'][sl]==1,stm<55,stm<70],[0,11,10,12],16)
        F['lager'][sl]=np.select([(stm<8)&(F['flaeche'][sl]>400),stm<15,stm<30],[3,2,1],0);F['lager'][sl][bo==7]=0
        rl=mit(s.R);F['stein'][sl]=rl*.002;F['gefahr_stein'][sl]=np.select([rl>STEIN[2],rl>STEIN[1],rl>STEIN[0]],[3,2,1],0)
        for w in s.W:
            off,nn=w['off'],w['n'];g=w['g'];l,c,mit=teil(w['lab'],g,off,nn,w['X'],w['Y'],w['Z'],w['steil'],w['flaeche'],None,w['Z']-w['dh']/2,w['Z']+w['dh']/2);sl=slice(off,off+nn);F['wand'][sl]=w['wi']+1
            az=(np.degrees(np.arctan2(-w['nor'][:,0],w['nor'][:,1]))%360)[None,:]+0*w['Z'];si=np.bincount(l,np.sin(np.radians(az[g])),nn);co=np.bincount(l,np.cos(np.radians(az[g])),nn);F['richtung'][sl]=np.round((np.degrees(np.arctan2(si,co))%360)/2)%180
            F['grat'][sl]=mit(w['grat'])>.5;F['gestein'][sl]=np.round(mit(w['gest']));F['fest'][sl]=np.round(mit(w['fest']));sm=mit(w['sm']);fo=mit(w['form']);stm=F['steil'][sl].astype('f4');stl=F['steil_leicht'][sl].astype('f4')
            v=mit(w['riss']);gf=np.select([v<.2,v<.52,v<.8],[2,3,4],5);gf=np.where(fo>2,np.maximum(gf-1,1),gf);gf=np.where(stl<52,2,gf);tief=fo>max(2.5,float(np.percentile(fo,85))) if nn else fo>2.5;gf=np.where(tief,np.minimum(gf,3),gf).astype('u1');      # Verschneidung ist nur, was deutlich tiefer liegt als der Rest der Wand: mindestens 2,5 m und das tiefste Siebtel der Felder
            F['art'][sl]=2;F['boden'][sl]=0;F['griffe'][sl]=gf;F['fels'][sl]=wert_fels(stm,gf)
            F['baustein'][sl]=np.select([stm<55,tief,gf<=2,stm<70],[10,15,13,12],16);F['lager'][sl]=np.where((stl<45)&(stm<=55)&(F['flaeche'][sl]>120),2,np.where(stl<52,1,0))
            ry=np.clip(np.round(np.nan_to_num(w['Y'])/res).astype(int),0,s.ny-1);rx=np.clip(np.round(np.nan_to_num(w['X'])/res).astype(int),0,s.nx-1);rw=s.R[ry,rx];rl=mit(rw);F['stein'][sl]=rl*.002;F['gefahr_stein'][sl]=np.select([rl>STEIN[2],rl>STEIN[1],rl>STEIN[0]],[3,2,1],0)
            # echte Routen: Werte der Recherche auf die Felder der Kette
            kmax=np.zeros(nn,np.int64);band=[]
            if 'RW' in w:
                np.maximum.at(kmax,l,(w['RW'].astype(np.int64)*100000+w['RA'])[g]);hat=np.zeros(nn,bool);hat[np.unique(l[w['RP'][g]>0])]=True;kmax[~hat]=0      # Werte der Recherche gelten nur, wo die Route wirklich durchlaeuft
            for Lb in np.flatnonzero(kmax>0):
                a=w['abs'][int(kmax[Lb]%100000)-1];i=off+Lb;F['fels'][i]=kmax[Lb]//100000;F['h_fels'][i]=1
                if a.get('baustein') in BAUSTEIN:F['baustein'][i]=BAUSTEIN.index(a['baustein'])
                if a.get('griffe'):F['griffe'][i]=a['griffe'];F['h_griffe'][i]=1
                if a.get('haken') and F['fels'][i]>=6:F['haken'][i]=a['haken'];F['h_haken'][i]=1
                if a.get('fest') in FEST:F['fest'][i]=FEST.index(a['fest']);F['h_fest'][i]=1
                # Beschreibung und Hoehenmodell muessen zusammenpassen. Das Hoehenmodell zeigt weder Daecher noch schmale Baender
                if F['baustein'][i]==17:F['steil'][i]=max(F['steil'][i],95);F['steil_schwer'][i]=max(F['steil_schwer'][i],95)
                if F['baustein'][i]==10 and (F['fels'][i]>5 or F['steil'][i]>75):F['baustein'][i]=16 if F['steil'][i]>=60 else 12
                if F['fels'][i]==0:band.append(i)
            vu=np.argwhere(g)
            if 'D' in w:
                for o in w['D'].get('orte',[]):
                    v,u=(None,None)
                    if v is None:
                        x,y=s.lokal(o['lat'],o['lon']);q=cKDTree(np.stack([w['X'][g],w['Y'][g],w['Z'][g]*3],1)).query([x,y,o['z']*3])
                        v,u=vu[q[1]] if q[0]<120 and o['art']!='gipfel' else (None,None)
                    fi=off+int(w['lab'][v,u]) if v is not None else int(s.feld_bei(int(np.clip(round(s.lokal(o['lat'],o['lon'])[1]/res),0,s.ny-1)),int(np.clip(round(s.lokal(o['lat'],o['lon'])[0]/res),0,s.nx-1))))
                    if o.get('lager') is not None and v is not None:
                        F['lager'][fi]=int(o['lager']);F['h_lager'][fi]=1
                        if o['lager']>=2 and F['zmax'][fi]-F['zmin'][fi]<12:band.append(fi)      # das Feld ist nur das Band selbst
                    x,y=(float(w['X'][v,u]),float(w['Y'][v,u])) if v is not None else s.lokal(o['lat'],o['lon'])
                    s.orte.append(dict(art=o['art'],name=o['name'],x=round(x,1),y=round(y,1),z=o['z'],feld=fi,hoehe_echt=o['z'],hoehe_modell=round(float(F['z'][fi])),baujahr=o.get('baujahr'),lager=o.get('lager'),quelle=o.get('quelle'),herkunft='belegt' if o.get('genau')=='belegt' else 'geschätzt'))
            for i in band:      # belegtes Band oder Lagerplatz, auf dem man steht und geht
                F['art'][i]=1;F['fels'][i]=0;F['baustein'][i]=0;F['griffe'][i]=0;F['haken'][i]=0;F['steil'][i]=min(F['steil'][i],35);F['steil_leicht'][i]=min(F['steil_leicht'][i],F['steil'][i])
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
    def recherche_alle(s):      # alle Recherchedateien des Massivs
        if not hasattr(s,'_rech'):
            import glob
            s._rech=[json.load(open(f,encoding='utf8')) for f in sorted(glob.glob(os.path.join(H,'..','recherche','massiv_%02d'%s.K['nr'],'*.json')))]
        return s._rech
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
            WP=np.concatenate(gp);WI=np.concatenate(gid);d,k=cKDTree(tp).query(WP,k=3,distance_upper_bound=12.)
            for c in range(3):
                m=np.isfinite(d[:,c]);P.append(np.stack([WI[m],tid[k[m,c]]],1))
            bw=cKDTree(WP);pr=bw.query_pairs(6.,output_type='ndarray');m=WI[pr[:,0]]!=WI[pr[:,1]];P.append(np.stack([WI[pr[m,0]],WI[pr[m,1]]],1))
        if s.W:      # Nachbarn auch ueber das Gitter von oben: wem die Zellen unter den Wandnetzen gehoeren, der grenzt an das Feld daneben, wenn die Hoehen zusammenpassen
            ids=np.where(s.maske,s.masken_feld,s.lab)
            for a,b,ma,mb in ((ids[:,:-1],ids[:,1:],s.maske[:,:-1],s.maske[:,1:]),(ids[:-1],ids[1:],s.maske[:-1],s.maske[1:])):
                m=(a!=b)&(ma|mb)&(a>=0)&(b>=0);q=np.unique(np.stack([a[m],b[m]],1),axis=0)
                if len(q):P.append(q[np.maximum(s.F['zmin'][q[:,0]],s.F['zmin'][q[:,1]])-np.minimum(s.F['zmax'][q[:,0]],s.F['zmax'][q[:,1]])<=15])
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
                ket=[];sek=[];pa=w['pfad_ai'][r['id']]
                for q_,(v,u) in enumerate(weg):
                    f=int(w['lab'][v,u])+w['off']
                    if not ket:ket.append(f);sek.append(int(pa[min(q_,len(pa)-1)]))
                    elif ket[-1]!=f:
                        if f not in nb.get(ket[-1],()):
                            br=bfs(ket[-1],f)[1:-1];ket+=br;sek+=[int(pa[min(q_,len(pa)-1)])]*len(br)
                        ket.append(f);sek.append(int(pa[min(q_,len(pa)-1)]))
                kette=ket;sek=np.array(sek);F['routen'][np.unique(kette)]+=1
                lin=[[round(float(w['X'][v,u]),1),round(float(w['Y'][v,u]),1),round(float(w['Z'][v,u]),1)] for v,u in weg[::max(1,len(weg)//300)]]+[[round(float(w['X'][weg[-1]]),1),round(float(w['Y'][weg[-1]]),1),round(float(w['Z'][weg[-1]]),1)]]
                lw=[[round(float(w['sm'][v,u]),1),round(float(w['Z'][v,u]),1)] for v,u in weg[::max(1,len(weg)//300)]]
                wp=[dict(name=p['name'],x=round(float(w['X'][w['pixel'](p)]),1),y=round(float(w['Y'][w['pixel'](p)]),1),z=p['z'],lat=p['lat'],lon=p['lon'],genau=p.get('genau')) for p in r['wegpunkte']]
                hz=np.array([F['z'][f] for f in kette]);ab=[]
                for j_,a in enumerate(r['abschnitte']):
                    ix=np.flatnonzero(sek==j_);ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=int(ix[0]) if len(ix) else 0,felder_bis=int(ix[-1]) if len(ix) else -1))
                s.routen_out.append(dict(id=r['id'],ziel=w['D']['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=r.get('erstbegeher'),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r.get('wert_fels'),wert_eis=r.get('wert_eis',0),stufe=r.get('stufe'),wand=w['kurz'],
                    laenge_m=int(sum(np.hypot(np.hypot(b[0]-a[0],b[1]-a[1]),b[2]-a[2]) for a,b in zip(lin,lin[1:]))),hoehenmeter=int(lin[-1][2]-lin[0][2]),felder=[int(f) for f in kette],wegpunkte=wp,abschnitte=ab,linie=lin,linie_wand=lw,quellen=r.get('quellen',[]),offen=r.get('offen','')))
if __name__=='__main__':
    nr=int(sys.argv[1]);laden(nr);M=Massiv(nr);M.bauen()
    import ausgabe;ausgabe.schreiben(M)
