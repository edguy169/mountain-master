"""Baut ein Massiv: python3 verfahren/bau.py NN   (Schritte 2 bis 5 aus BAUPLAN.md, Schritt 1 ist laden.py)
Gelaende von oben als ein Netz, steile Waende zusaetzlich als Wandnetz von vorn (Saeule entlang des Wandfusses mal Hoehe).
Jeder Punkt des Gelaendes und jeder Punkt jedes Wandnetzes hat genau ein Feld."""
import math,sys,os,json,gzip,struct,ctypes,glob,numpy as np,cv2
from scipy import ndimage as ndi
from scipy.spatial import cKDTree
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit,laden,recherche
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
SERAC=(1/2000.,1/300.,1/60.)      # Treffer je Tag durch Eisschlag fuer die drei Stufen der Anzeige, fuer alle Massive gleich
LEICHT_ABSTIEG=('Leichtester Weg','Üblicher Abstieg','Leichteste Route')
def leicht_abstieg(r):return str(r['name']).startswith(LEICHT_ABSTIEG) or str(r['id']).endswith(('LEICHTESTER_WEG','ABSTIEG'))      # G6: viele heissen nach ihrem Verlauf (Wanderweg über Trail Crest), die Kennung sagt es sicher
STEIN_FEST=(.005,.025,.12,.5)      # P103: getroffen je Stunde in Prozent bei einem halben Hektar steilem Fels darueber, nach der Festigkeit (fest, normal, bruechig, sehr bruechig)
STEIN_BREIT=25.      # Breite der Bahn in Metern, fuer die das gilt (Gitter der Eichung am Gouter in referenz/rechnung/stein.py)
STEIN=(.01,.04,.12)   # Grenzen der drei Stufen der Anzeige in Prozent je Stunde, fuer alle Massive gleich: 3 ab dem Wert fuer bruechigen Fels unter einem halben Hektar
# Anzeige der Lawinengefahr (Schritt 4c, A18): wie oft es in einem Winter von selbst kommt oder man es beim Queren auslöst.
# Je Tag und Hang von selbst und je Querung selbst ausgelöst nach Konzept P101, Anteil der Stufen im Alpenwinter aus referenz/rechnung/lawine.py,
# 150 Wintertage. Stufe der Anzeige 1 ab einmal in rund 7 Wintern, 2 ab einmal in 2,5 Wintern, 3 ab einmal je Winter. Geeicht am Eiger (Schritt 4c).
LAW_ANTEIL=np.array([.433,.406,.129,.032]);LAW_VON=np.array([1e-5,1e-4,1e-3,1e-2]);LAW_AUS=np.array([1/20000,1/5000,1/1000,1/200]);LAW_GRENZE=(.15,.4,1.)
def lawine_haeufig(im_hang,law,steil):
    """Lawinen je Winter in einem Feld. im_hang: Feld gehört zu einem Hang, law: Zahl der Hänge je Stufe (law_1 bis law_4), steil: Steilheit des Felds"""
    st=np.asarray(steil,'f4');hf=np.select([st<30,st<35,st<40,st<50],[0,.25,1,2],.5);v=LAW_ANTEIL*LAW_VON
    e=sum(v[q]*np.asarray(law[q],'f8') for q in range(4))+np.where(im_hang,hf-1,0)*v.sum()+np.where(im_hang,hf,0)*(LAW_ANTEIL*LAW_AUS).sum()
    return 150*e
def lawine_stufe(im_hang,law,steil):
    e=lawine_haeufig(im_hang,law,steil);return np.select([e>=LAW_GRENZE[2],e>=LAW_GRENZE[1],e>=LAW_GRENZE[0]],[3,2,1],0).astype('u1')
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
    def __init__(s,nr,einheit=None):
        s.nr=nr;s.K=konfig(nr);s.A=arbeit(nr);s.res=float(s.K['res']);g=json.load(open(s.A+'gitter.json'));s.aff=list(g['ziel']);s.einheit=einheit;s.fen=None
        if einheit:      # eine Einheit eines grossen Stuecks (stueck.py): Fenster mit Rand, alles ausserhalb der Einheit bekommt keine Felder
            E=np.load(s.A+'einheit.npy',mmap_mode='r');inf=json.load(open(s.A+'einheiten.json'))[einheit-1];rd=int(s.K.get('kachel_rand_km',2)*1000/s.res);i0,i1,j0,j1=max(0,inf['zeilen'][0]-rd),min(E.shape[0],inf['zeilen'][1]+rd),max(0,inf['spalten'][0]-rd),min(E.shape[1],inf['spalten'][1]+rd)
            s.fen=(i0,i1,j0,j1);s.z=np.array(np.load(s.A+'z.npy',mmap_mode='r')[i0:i1,j0:j1],'f4');s.aus=np.array(E[i0:i1,j0:j1])!=einheit;s.aff[2]+=j0*s.aff[0];s.aff[5]+=i0*s.aff[4]
        else:
            s.z=np.load(s.A+'z.npy').astype('f4');s.aus=np.zeros(s.z.shape,bool)
        s.ny,s.nx=s.z.shape;s.T=Transformer.from_crs(4326,s.K['epsg'],always_xy=True);s.TI=Transformer.from_crs(s.K['epsg'],4326,always_xy=True)
    def dichte(s):
        """Raster: wie viele recherchierte Routen in der Nähe (30 m) laufen, nur an den Bergen selbst (bis 700 m vom Gipfel)"""
        if not hasattr(s,'_dichte'):
            q=np.zeros(s.z.shape,'u1')
            for D in s.recherche_alle():
                gx,gy=s.lokal(D['lat'],D['lon'])
                for r in D.get('routen',[]):
                    if str(r['name']).startswith(LEICHT_ABSTIEG):continue
                    P=[p_ for p_ in (s.lokal(p['lat'],p['lon']) for p in r['wegpunkte']) if math.hypot(p_[0]-gx,p_[1]-gy)<700];m=np.zeros(s.z.shape,'u1') if False else None
                    if len(P)<2:continue
                    A_=np.array(P)/s.res;i0,j0=np.floor(A_[:,::-1].min(0)).astype(int)-10;i1,j1=np.ceil(A_[:,::-1].max(0)).astype(int)+11;i0,j0=max(i0,0),max(j0,0);i1,j1=min(i1,s.ny),min(j1,s.nx)
                    if i1<=i0 or j1<=j0:continue
                    m=np.zeros((i1-i0,j1-j0),'u1');cv2.polylines(m,[np.round(A_-[j0,i0]).astype(np.int32).reshape(-1,1,2)],False,1,int(60/s.res));q[i0:i1,j0:j1]+=m
            s._dichte=q
        return s._dichte
    def raster(s,a,k=1):
        """Ausschnitt eines Rasters des ganzen Stuecks (k-mal groeber als das Gitter) in der Groesse des Fensters, naechster Wert"""
        i0,i1,j0,j1=s.fen if s.fen else (0,s.ny,0,s.nx);r=np.minimum(np.arange(i0,i1)//k,a.shape[0]-1);c=np.minimum(np.arange(j0,j1)//k,a.shape[1]-1);return np.asarray(a[r[0]:r[-1]+1,c[0]:c[-1]+1])[np.ix_(r-r[0],c-c[0])]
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
            kb=int(round(s.K.get('bild_res',res)/res));b=s.raster(np.load(s.A+'bild.npy',mmap_mode='r'),kb).astype('f4')
            if kb>1:b=cv2.blur(b,(kb+1,kb+1))
            r,g,bl=b[...,0],b[...,1],b[...,2];hell=(r+g+bl)/3;exg=(2*g-r-bl)/(r+g+bl+1e-6)
            veg=(exg>.03)&(z<K.get('baumgrenze',9999)+400);bo[veg&(hell<np.percentile(hell[veg],60) if veg.any() else False)]=3;bo[veg&(bo==0)]=2;bo[(~veg)&(s.steil>25)&(s.steil<38)&(hell<np.percentile(hell,50))]=1
            bo[(bo==3)&(z>K.get('baumgrenze',9999)+100)]=2;bo[s.steil>45]=0;bo=cv2.medianBlur(bo,5);s.bild=b
        else:s.bild=None;hell=np.zeros(z.shape,'f4')
        # Gletscher, Firn und Moraene (Gletscherumrisse aus dem Randolph Glacier Inventory, Firn ueber der Schneegrenze)
        s.eis=s.raster(np.load(s.A+'eis.npy',mmap_mode='r')).astype(bool) if os.path.exists(s.A+'eis.npy') else np.zeros(z.shape,bool);sg=K.get('schneegrenze',9999);t_=np.load(s.A+'turm.npz') if os.path.exists(s.A+'turm.npz') else None;s.turm_eis=s.raster(t_['eis']) if t_ is not None else np.zeros(z.shape,bool);s.pilz=s.raster(t_['pilz']) if t_ is not None else np.zeros(z.shape,bool);s.turm=s.raster(t_['fuss']) if t_ is not None else np.zeros(z.shape,bool)
        if s.eis.any() or (z>sg).any():
            fels_im_eis=s.eis&(s.steil>60)&(hell<.3)&~s.turm_eis;bo[s.eis&(z<sg)&~fels_im_eis]=5;bo[s.eis&(z>=sg)&~fels_im_eis]=4;bo[(~s.eis)&(hell>.45)&(z>sg-200)&(s.steil<55)&(s.bild[...,2]>.92*s.bild[...,0] if s.bild is not None else True)]=4      # Schnee ist weiß oder bläulich, heller Granit gelblich (aus G5)
            nahe=cv2.dilate(s.eis.astype('u1'),np.ones((2*int(150/res)+1,)*2,'u1'))>0;bo[(~s.eis)&(bo<=1)&(s.steil<35)&nahe&(z<sg+100)]=6;bo=cv2.medianBlur(bo,5)
        # Gefahren des ganzen Stuecks (gefahren.py) als Ausschnitt
        s.gf={}
        if os.path.exists(s.A+'gefahr.npz'):
            G_=np.load(s.A+'gefahr.npz');k25=int(G_['k25']) if 'k25' in G_ else 5;k10=int(G_['k10']) if 'k10' in G_ else 2      # Zellen der Gefahren in Gitterpunkten (5 und 2 bei 5 m)
            for n_,k_ in (('law_hang',k25),('law_richtung',k25),('law_wand',k25),('serac',k25),('wechte_mittel',k25),('wechte_gross',k25),('spalten',k10),('spalten_richtung',k10),('randkluft',k10),('spalten_quelle',k10),('wechte',k10),('wechte_richtung',k10)):
                if n_ in G_:s.gf[n_]=s.raster(G_[n_],k_)
            if 'law' in G_:
                for q_ in range(4):s.gf['law_%d'%(q_+1)]=s.raster(G_['law'][q_],k25)
        if K.get('spalten_hoechstens') is not None and 'spalten' in s.gf:s.gf['spalten']=np.minimum(s.gf['spalten'],K['spalten_hoechstens']).astype(s.gf['spalten'].dtype)      # kleine Resteisflächen ohne Fließmessung (Konfig, mit Grund)
        for q_ in K.get('eis_dazu',[]):      # eine Eisrinne hat keine Spalten
            if 'spalten' in s.gf:
                t_=np.zeros(z.shape,'u1');cv2.polylines(t_,[np.array([[x/res,y/res] for x,y in (s.lokal(la,lo) for la,lo in q_['linie'])],np.int32).reshape(-1,1,2)],False,1,int(q_['breite']/res)+4);s.gf['spalten']=np.where(t_>0,0,s.gf['spalten']).astype(s.gf['spalten'].dtype)
        s.hat_wasser=False
        if os.path.exists(s.A+'osm.json'):
            o=json.load(open(s.A+'osm.json'));pl=lambda l:np.array([[x/res,y/res] for x,y in (s.lokal(la,lo) for la,lo in l)],np.int32).reshape(-1,1,2)
            w=np.zeros(z.shape,'u1')
            for f in o.get('wasser_flaechen',[]):cv2.fillPoly(w,[pl(f)],1)
            for f in o.get('wasser_linien',[]):
                if f.get('art') in('river',):cv2.polylines(w,[pl(f['linie'])],False,1,3)
            wm=(w>0)&(s.steil<20);lw,_=ndi.label(wm,np.ones((3,3)));wm&=np.bincount(lw.ravel())[lw]*res*res>=400;bo[wm]=7;s.hat_wasser=True;w[:]=0      # Wasserflecken unter rund 400 m2 gehoeren zum Feld drumherum
            for f in o.get('wege',[]):
                if f.get('name') not in K.get('osm_ohne',[]):cv2.polylines(w,[pl(f['linie'])],False,1,2)      # markierte Kletterstellen (Keyhole Route ab der Keyhole) sind kein Wanderweg
            bo[(w>0)&(bo!=7)&(s.steil<50)&~s.eis]=8;s.orte_osm=o.get('punkte',[])
        s.boden=bo
        c=ndi.gaussian_filter(z,8/res)-ndi.gaussian_filter(z,32/res);g=(c>4.5)&(c>=.75*ndi.maximum_filter(c,5))&(bo<7)&(s.steil<50)      # ein Grat faellt nach beiden Seiten ab und man geht oben entlang. Eine steile Pfeilerkante ist kein Grat
        lab,n=ndi.label(g,np.ones((3,3)));cnt=np.bincount(lab.ravel());g&=cnt[lab]>=25;s.grat=ndi.binary_dilation(g,ndi.generate_binary_structure(2,1))&(bo<7)&(s.steil<58)   # rund 12 m breit und zusammenhaengend
    # ---------- Wandnetz von vorn ----------
    def fein(s,W):
        """Hoehen aus dem Laserscan mit 1 m fuer eine schmale Nadel (Konfig der Wand: fein = Halbmesser in m um die Mitte der Fusslinie). Im Gitter von 4 m ist die Spitze des Petit Grepon nur zwei Punkte breit.
        Rueckgabe wie zbei, ausserhalb des Ausschnitts gilt das Gitter"""
        import rasterio
        from rasterio.windows import from_bounds
        P=np.array([s.lokal(la,lo) for la,lo in W['fuss']]);R=int(W['fein']);cx,cy=np.round((P.min(0)+P.max(0))/2);xw=(cx/s.res+.5)*s.aff[0]+s.aff[2];yw=(cy/s.res+.5)*s.aff[4]+s.aff[5];b=(round(xw)-R,round(yw)-R,round(xw)+R,round(yw)+R);A=np.full((2*R,2*R),np.nan,'f4')
        for t in s.K['laserscan']:
            with rasterio.open(os.path.expanduser('~/mm_arbeit/usgs/')+t) as q:
                if b[0]>=q.bounds.right or b[2]<=q.bounds.left or b[1]>=q.bounds.top or b[3]<=q.bounds.bottom:continue
                a=q.read(1,window=from_bounds(*b,q.transform).round_offsets().round_lengths(),boundless=True,fill_value=q.nodata).astype('f4');a[(a==q.nodata)|(a<500)]=np.nan;m=np.isnan(A);A[m]=a[m]
        x0=cx-R+(round(xw)-xw)+.5;y0=cy-R+(yw-round(yw))+.5
        def f(x,y):
            x=np.asarray(x,'f8');y=np.asarray(y,'f8');i=y-y0;j=x-x0;z=ndi.map_coordinates(A,[i,j],order=1,mode='constant',cval=np.nan);d=np.minimum(np.minimum(i,j),2*R-1-np.maximum(i,j));g=s.zbei(x,y);t=np.clip(d/12,0,1);return np.where(np.isfinite(z)&(d>0),np.nan_to_num(z)*t+g*(1-t),g)
        return f
    def wand(s,W,wi):
        res=s.res;ds=dh=float(W.get('netz_m',4.));zb=s.fein(W) if W.get('fein') else s.zbei;fn=bool(W.get('fein'));P=np.array([s.lokal(la,lo) for la,lo in W['fuss']]);seg=np.hypot(*np.diff(P,axis=0).T);cum=np.r_[0,np.cumsum(seg)];s0=cum[W.get('null_ecke',0)]
        ss=np.arange(0,cum[-1],ds);k=np.clip(np.searchsorted(cum,ss,side='right')-1,0,len(P)-2);t=((ss-cum[k])/seg[k])[:,None];pts=P[k]+(P[k+1]-P[k])*t
        tan=np.gradient(ndi.uniform_filter1d(pts,int(W.get('glatt_m',500)/ds)|1,axis=0,mode='nearest'),axis=0);tan/=np.hypot(tan[:,0],tan[:,1])[:,None];nor=np.stack([tan[:,1],-tan[:,0]],1)
        if not fn and np.median(s.zbei(*(pts+nor*40).T)-s.zbei(*(pts-nor*40).T))<0:nor=-nor
        if fn and W.get('links'):nor=-nor
        tt=np.arange(-12,120,.5) if fn else np.arange(-60,700,1.);X=pts[:,0,None]+nor[:,0,None]*tt;Y=pts[:,1,None]+nor[:,1,None]*tt;Z=zb(X,Y).astype('f8')
        nu=len(ss);aus=(X<0)|(Y<0)|(X>(s.nx-1)*res)|(Y>(s.ny-1)*res)
        aus|=Z<np.maximum.accumulate(Z,1)-30;aus=np.maximum.accumulate(aus,1);kante_schnitt=np.zeros(nu,bool)
        fa=np.full(nu,np.nan);fb=np.full(nu,np.nan);ia=np.zeros(nu,int);ib=np.zeros(nu,int);kk=np.tan(np.radians(W.get('ab_grad',55)))*(tt[1]-tt[0])
        for u in range(nu):
            m=int(np.argmax(aus[u])) if aus[u].any() else len(tt)
            if m<(8 if fn else 40):continue
            G=np.r_[0,np.cumsum(np.diff(Z[u,:m])-kk)];mn=np.minimum.accumulate(G);b=int(np.argmax(G-mn));a=int(np.argmin(G[:b+1]))
            if Z[u,b]-Z[u,a]<W.get('hoch',80):continue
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
            vi,ui=np.nonzero(neu);tq=np.arange(-40,41,1.);PX=WX[vi,ui][:,None]+nor[ui,0][:,None]*tq;PY=WY[vi,ui][:,None]+nor[ui,1][:,None]*tq;PZ=np.maximum.accumulate(zb(PX,PY),1);j=np.argmin(np.abs(PZ-hh[vi][:,None]),1)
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
            weg=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0)&((hh[:,None]<q4.min(0)-dh-2)|(hh[:,None]>q4.max(0)+dh+2));g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan      # Randpunkte muessen auf der Gelaendeflaeche liegen
        cl,nc=ndi.label(g)      # nur das groesste zusammenhaengende Stueck ist die Wand, einzelne Stuecke daneben bleiben Gelaende
        if nc>1:
            gr=np.bincount(cl.ravel());gr[0]=0;weg=g&(cl!=gr.argmax());g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan
        for v in range(nv):      # nach dem Randfilter noch einmal: schmale Schlitze (bis 3 Punkte) schliessen, die neuen Punkte liegen auf dem Gelaende
            k=np.flatnonzero(g[v])
            for a_,b_ in zip(k[:-1],k[1:]):
                if 1<b_-a_<=4:
                    f=np.arange(a_+1,b_);tq=np.arange(-12,13,1.);PX=np.interp(f,[a_,b_],[WX[v,a_],WX[v,b_]])[:,None]+nor[f,0][:,None]*tq;PY=np.interp(f,[a_,b_],[WY[v,a_],WY[v,b_]])[:,None]+nor[f,1][:,None]*tq
                    j=np.argmin(np.abs(zb(PX,PY)-hh[v])+.2*np.abs(tq)[None,:],1);WX[v,f]=PX[np.arange(len(f)),j];WY[v,f]=PY[np.arange(len(f)),j];WT[v,f]=WT[v,a_];g[v,f]=True
        loch=ndi.binary_fill_holes(g)&~g      # Loecher und Schlitze mitten in der Wand aus den Nachbarn schliessen
        for v in np.flatnonzero(loch.any(1)):
            k=np.flatnonzero(g[v]);f=np.flatnonzero(loch[v]);WX[v,f]=np.interp(f,k,WX[v,k]);WY[v,f]=np.interp(f,k,WY[v,k]);WT[v,f]=np.interp(f,k,WT[v,k]);g[v,f]=True
        return s.wandfertig(W,wi,WX,WY,WT,g,hh,ss,s0,tan,nor)
    def nadel(s,W,wi):
        """Schmale Nadel als ein einziges Netz rundherum (Konfig: art nadel, schneide = Gipfelschneide von der freien Seite bis dorthin, wo die Nadel mit dem Berg zusammenhaengt).
        Von der Schneide laufen Strahlen nach beiden Seiten und um das freie Ende herum. Je Strahl und Hoehe liegt der Punkt dort, wo der Fels (Laserscan, 1 m) zuletzt so hoch ist, bis zum tiefsten Punkt der Rinne davor.
        So gibt es weder Loecher noch abstehende Stuecke, wie sie einzelne Netze von vorn an so schmalem Fels haben"""
        P=np.array([s.lokal(la,lo) for la,lo in W['schneide']]);i_,j_=np.round(P[1][::-1]/s.res).astype(int)
        if not(0<=i_<s.ny and 0<=j_<s.nx) or s.aus[i_,j_]:return None      # steht in einer anderen Einheit
        ds=dh=float(W.get('netz_m',2.));zb=s.fein(dict(W,fuss=W['schneide']));seg=np.hypot(*np.diff(P,axis=0).T);cum=np.r_[0,np.cumsum(seg)];q=np.arange(0,cum[-1]+1e-6,ds);Q=np.stack([np.interp(q,cum,P[:,k]) for k in (0,1)],1)
        ax=ndi.uniform_filter1d(np.gradient(Q,axis=0),9,axis=0,mode='nearest');ax/=np.hypot(ax[:,0],ax[:,1])[:,None];li=np.stack([ax[:,1],-ax[:,0]],1);w0=np.arctan2(-li[0,1],-li[0,0]);n_=int(180/W.get('faecher_grad',4.))      # li: vom freien Ende aus gesehen links, y zeigt nach Sueden
        fw=[w0+np.pi*k/n_ for k in range(1,n_)];fm=[(math.cos(v),math.sin(v)) for v in fw]
        if fm[len(fm)//2][0]*ax[0,0]+fm[len(fm)//2][1]*ax[0,1]>0:fm=[(math.cos(v),math.sin(v)) for v in (w0-np.pi*k/n_ for k in range(1,n_))]
        O=np.r_[Q[::-1],np.repeat(Q[:1],len(fm),0),Q];E=np.r_[-li[::-1],np.array(fm),li];tt=np.arange(0,W.get('weit',90),.5);nu=len(O);X=O[:,0,None]+E[:,0,None]*tt;Y=O[:,1,None]+E[:,1,None]*tt;Z=zb(X,Y);ob=np.zeros(nu);un=np.zeros(nu);TT=[]
        for u in range(nu):
            z=Z[u];mn=np.minimum.accumulate(z);st=np.flatnonzero(z>mn+W.get('rinne_m',4.));e=int(st[0]) if len(st) else len(z);flach=np.flatnonzero((np.arange(len(z))>=16)&(z-np.r_[z[16:],np.full(16,z[-1])]<8*math.tan(math.radians(W.get('fuss_grad',45))))&(z<z.max()-W.get('fuss_tief',60)));e=min(e,int(flach[0])+1) if len(flach) else e;e=max(e,3)
            e=int(np.argmin(z[:e]))+1;h=np.maximum.accumulate(z[:e][::-1])[::-1];TT.append(h);ob[u]=h[0];un[u]=h[-1]
        un=ndi.grey_closing(un,15,mode='nearest');un=np.maximum(un,ndi.gaussian_filter1d(un,2.5,mode='nearest'))      # unterer Rand ohne Zipfel
        for _ in range(nu):      # der Fuß springt von Säule zu Säule höchstens so weit, sonst steht dort ein abgeschnittener Absatz
            m_=np.maximum(np.r_[un[1:],un[-1]],np.r_[un[0],un[:-1]])-W.get('fuss_sprung',1.5)*ds
            if not (m_>un).any():break
            un=np.maximum(un,m_)
        tief=W.get('schuerze_m',3.);h0=np.floor((un.min()-tief)/dh)*dh;nv=int(np.ceil((ob.max()-h0)/dh))+2;hh=h0+np.arange(nv)*dh;WX=np.full((nv,nu),np.nan,'f4');WY=WX.copy();WT=WX.copy()
        # Oben laufen beide Seiten auf der Schneide in denselben Punkten zusammen (auch eine Stufe hoeher, wenn die Saeule daneben hoeher ist), so ist die Spitze zu. Unten reicht das Netz als Schuerze gerade in den Boden
        kap=np.ceil(ob/dh-1e-6)*dh;kap=np.maximum(kap,ndi.grey_closing(kap,7,mode='nearest')-2*dh);kap=ndi.maximum_filter1d(kap,3,mode='nearest')      # enge Kerben hoechstens zwei Punkte tief, sonst zaehlen sie als Schlitze
        for u in range(nu):
            h=TT[u];sel=(hh>=un[u]-tief)&(hh<=np.maximum(kap[u],un[u]+dh)+.01);k=np.interp(-np.clip(hh[sel],un[u],h[0]),-(h-1e-4*np.arange(len(h))),tt[:len(h)]);k[hh[sel]>=h[0]-1e-3]=0.;WX[sel,u]=O[u,0]+E[u,0]*k;WY[sel,u]=O[u,1]+E[u,1]*k;WT[sel,u]=-k
        g=np.isfinite(WX);res=s.res
        for _ in range(14):
            ii=np.clip(np.floor(np.nan_to_num(WY)/res).astype(int),0,s.ny-2);jj=np.clip(np.floor(np.nan_to_num(WX)/res).astype(int),0,s.nx-2);q4=np.stack([s.z[ii,jj],s.z[ii+1,jj],s.z[ii,jj+1],s.z[ii+1,jj+1]])
            weg=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0)&((hh[:,None]<q4.min(0)-dh-2.9)|(hh[:,None]>q4.max(0)+dh+2.9));g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan
            if not weg.any():break
        fu=g.argmax(0).astype(float)
        for _ in range(nu):      # nach dem Randfilter noch einmal: der untere Rand springt nicht, sonst bleiben Schlitze
            m_=np.maximum(np.r_[fu[1:],fu[-1]],np.r_[fu[0],fu[:-1]])-W.get('fuss_sprung',1.5)*ds/dh
            if not (m_>fu).any():break
            fu=np.maximum(fu,m_)
        weg=g&(np.arange(nv)[:,None]<np.round(fu)[None,:]);g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan;un=np.maximum(un,h0+np.round(fu)*dh+tief-dh)
        cl,nc=ndi.label(g)
        if nc>1:gr=np.bincount(cl.ravel());gr[0]=0;weg=g&(cl!=gr.argmax());g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan
        nor=-E;tan=np.stack([nor[:,1],-nor[:,0]],1)
        ss=np.arange(nu)*ds;w=s.wandfertig(W,wi,WX,WY,WT,g,hh,ss,0.,tan,nor);w['fuss_z']=un.astype('f4');w['achse']=O.astype('f4');w['mitte_u']=len(Q)+len(fm)//2;w['ende']=Q[-1].copy();return w
    def wandfertig(s,W,wi,WX,WY,WT,g,hh,ss,s0,tan,nor):
        res=s.res;ds=dh=float(W.get('netz_m',4.));nv,nu=WX.shape;h0=hh[0];WZ=np.broadcast_to(hh[:,None],WX.shape).astype('f4')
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
        kl[~g]=0;S=np.where(kl==16,60,W.get('feld_m',45)).astype('f4');dq=s.dichte()[np.clip(np.round(np.nan_to_num(WY)/res).astype(int),0,s.ny-1),np.clip(np.round(np.nan_to_num(WX)/res).astype(int),0,s.nx-1)];S[dq>=5]=27;lab=np.zeros(WX.shape,np.int32)      # wo fünf oder mehr echte Routen nebeneinander liegen, kennt man den Fels genauer: kleinere Felder
        # kein Schachbrett: die Felder folgen den senkrechten Risssystemen des Gesteins, dafuer wird der Ort fuer das Zusammenwachsen leicht verzogen
        vz=rausch(sm/38,WZ/26,s.K['nr']+3)-.5;vs=rausch(sm/30,WZ/95,s.K['nr']+5)-.5;tx=tan[None,:,0]+0*WZ;ty=tan[None,:,1]+0*WZ
        n=L.felder(nv,nu,f32(np.nan_to_num(WX)+tx*vs*34),f32(np.nan_to_num(WY)+ty*vs*34),f32(WZ*.85+vz*26),f32(cx/ln),f32(cy/ln),f32(cz/ln),np.ascontiguousarray(kl,np.int32),f32(S),f32(pix),lab,4,1.0,6,10)
        return dict(riss=w_riss,name=W['name'],kurz=W['kurz'],W=W,nu=nu,nv=nv,ds=ds,dh=dh,h0=float(h0),s0=float(-s0),X=WX,Y=WY,Z=WZ,g=g,lab=lab,n=n,steil=steil,flaeche=ln.astype('f4'),kl=kl,form=form,grat=ar,gest=gest,fest=fest,sm=sm.astype('f4'),nor=nor,wi=wi)
    # ---------- Waende selbst finden ----------
    def fuellen(s,mk,w):
        res=s.res;g=w['g'];q=g[:-1,:-1]&g[1:,:-1]&g[:-1,1:]&g[1:,1:];vv,uu=np.nonzero(q);px=lambda dv,du:np.stack([w['X'][vv+dv,uu+du]/res,w['Y'][vv+dv,uu+du]/res],1)
        if len(vv):cv2.fillPoly(mk,list(np.round(np.stack([px(0,0),px(0,1),px(1,1),px(1,0)],1)).astype(np.int32)),1)
        mk[np.clip(np.round(w['Y'][g]/res).astype(int),0,s.ny-1),np.clip(np.round(w['X'][g]/res).astype(int),0,s.nx-1)]=1
    def ohne_waende(s):
        """Gebiete der Konfig (ohne_waende: umriss, grund), in denen keine Waende selbst gesucht werden, dort zeigt das Gelaende den Fels. Fuer dicht stehende schmale Tuerme ohne Routen, an denen Netze von vorn als Platten und Splitter abstehen"""
        if not hasattr(s,'_ohnew'):
            q=np.zeros(s.z.shape,'u1')
            for a in s.K.get('ohne_waende',[]):cv2.fillPoly(q,[np.array([[x/s.res,y/s.res] for x,y in (s.lokal(la,lo) for la,lo in a['umriss'])],np.int32).reshape(-1,1,2)],1)
            s._ohnew=q>0
        return s._ohnew
    def waende_auto(s,mk):
        """findet alle hohen Waende selbst (ab rund 70 Grad und 80 m) und legt je Wandstueck ein Wandnetz von vorn an.
        Ein Stueck ist ein zusammenhaengender Teil der Wand, der ungefaehr in eine Richtung schaut. Es wird gerade von vorn angeschaut, die Saeulen laufen also nie ineinander."""
        res=s.res;A=dict(steil=65,hoch=80,stueck=40);A.update(s.K['waende_auto'] if isinstance(s.K.get('waende_auto'),dict) else {});s.netz_hoch=A.get('netz_hoch',A['hoch']-15)
        gp=[(q['name'],)+tuple(s.lokal(q['lat'],q['lon'])) for q in s.K.get('gipfel',[])];zahl={}
        if s.K.get('wand_osm_gipfel'):gp+=[(q['name'],)+tuple(s.lokal(q['la'],q['lo'])) for q in getattr(s,'orte_osm',[]) if q.get('natural')=='peak' and q.get('name') and q['name'] not in {g_[0] for g_ in gp}]      # Waende heissen nach dem naechsten Berg der Landkarte, nicht nur nach den Zielen
        for w in s.W:      # Namen der Waende von Hand und ihrer Ansichten sind vergeben
            for nm in [w['name']]+[a['name'] for a in w['W'].get('ansichten',[])]:zahl[nm]=1
        for durchgang in range(3):
            # Blickrichtung aus der geglaetteten Flaechennormale. In den spaeteren Durchgaengen weniger geglaettet, damit auch schmale Seitenwaende ihre eigene Richtung bekommen
            gl=(6,2,1)[durchgang];gx=ndi.gaussian_filter(s.n[0],gl);gy=ndi.gaussian_filter(s.n[1],gl);ln=np.hypot(gx,gy)+1e-6;s.gnx=gx/ln;s.gny=gy/ln;win=np.degrees(np.arctan2(s.gny,s.gnx))
            bel=mk>0;st=(s.steil>=A['steil'])&~bel&(s.boden!=7)&~s.ohne_waende();st=ndi.binary_closing(st,np.ones((3,3)))&~bel;lab,n=ndi.label(st,np.ones((3,3)))      # die Hoehe einer Wand zaehlt ueber die Grenze der Einheit hinweg, gebaut wird nur der eigene Teil
            if not n:break
            idx=np.arange(1,n+1);hz=np.r_[0,ndi.maximum(s.zhi,lab,idx)-ndi.minimum(s.zlo,lab,idx)];ii,jj=np.nonzero((hz>=A['hoch'])[lab]&(lab>0)&~s.aus);angr=cv2.dilate(s.aus.astype('u1'),np.ones((5,5),'u1'))>0 if s.aus.any() else s.aus
            if not len(ii):break      # keine hohe Wand in dieser Einheit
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
                        if len(pi)>=A['stueck'] or float((s.zhi[pi+i0,pj+j0]-s.zlo[pi+i0,pj+j0]).sum())*res>=2400 or (len(pi)>=2 and angr[pi+i0,pj+j0].any()):stk.append((pi+i0,pj+j0))      # der Rest einer Wand, die an der Grenze der Einheit weitergeht, darf klein sein      # eine senkrechte Wand hat von oben fast keine Flaeche, deshalb zaehlt auch ihre Flaeche von vorn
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
        # Der Blick beginnt am tiefsten Punkt vor der Wand. In einer engen Schlucht steht man 16 m vor der Wand schon auf der Kante gegenueber,
        # von dort gesehen faellt das Gelaende erst einmal ab und die Saeule gaelte als zu Ende
        k0=np.argmin(Z[:,:int(rand)+9],1);Z=np.where(np.arange(Z.shape[1])[None,:]<k0[:,None],Z[np.arange(nu),k0][:,None],Z)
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
        if ok.sum()<6 or np.nanmax(fb-fa)<s.netz_hoch:return None      # gemessen wird hier ohne den runden Fuss und die runde Kante, deshalb 15 m weniger als bei der Auswahl der Wand. Sonst bleibt eine senkrechte Stufe von 70 bis 80 m ohne Netz und ohne brauchbare Felder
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
        if g.sum()<150 or g.any(0).sum()<6 or g.sum(0).max()*dh<s.netz_hoch:return None
        vs=np.flatnonzero(g.any(1));us=np.flatnonzero(g.any(0));sl=(slice(vs[0],vs[-1]+1),slice(us[0],us[-1]+1));g=g[sl].copy();WX=np.where(g,WX[sl],np.nan).astype('f4');WY=np.where(g,WY[sl],np.nan).astype('f4');WT=np.where(g,WT[sl],np.nan).astype('f4');hh=hh[sl[0]];aa=aa[sl[1]];nu=len(aa)
        mx,my=float(np.nanmean(WX)),float(np.nanmean(WY));nah=min(gp,key=lambda t:np.hypot(t[1]-mx,t[2]-my)) if gp else None
        ri=['Nord','Nordost','Ost','Südost','Süd','Südwest','West','Nordwest'][int(round((np.degrees(np.arctan2(-d[0],d[1]))%360)/45))%8]
        name=(nah[0]+', ' if nah and np.hypot(nah[1]-mx,nah[2]-my)<2500 else '')+ri+'wand';zahl[name]=zahl.get(name,0)+1;name+=' %d'%zahl[name] if zahl[name]>1 else '';name=s.K.get('wandnamen',{}).get(name,name)
        W=dict(name=name,kurz='a%03d'%wi,selbst=True)
        if g.sum()<2500:W['ansichten']=[]      # kleine Waende stehen nicht in der Liste fuer die Wand von vorn
        return s.wandfertig(W,wi,WX,WY,WT,g,hh,aa-aa[0],0.,np.tile(e,(nu,1)),np.tile(d,(nu,1)))
    # ---------- alles zusammen ----------
    def bauen(s):
        s.bauen_form();s.bauen_routen()
    def bauen_routen(s):
        s.routen_felder();s.waende_sperren();s.gipfel_sperren()
    def bauen_form(s):
        K=s.K;res=s.res;s.gelaende();s.W=[w for w in ((s.nadel if W.get('art')=='nadel' else s.wand)(W,i) for i,W in enumerate(K.get('waende',[]))) if w]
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
        mk[s.aus]=0;s.maske&=~s.aus;s.maske_bild[s.aus]=0;s.grat&=~s.aus;s.maske|=s.aus      # ausserhalb der Einheit gibt es keine Felder: fuer das Gelaende zaehlt es wie Wand, gehoert aber keinem Wandnetz
        # Weitab grosse Felder (REGELN Abschnitt 2): Gehgelaende, das mehr als rund 300 m von jeder Wand, jeder Route, jedem Weg, Lagerplatz und Gipfel entfernt ist
        nah=(mk>0)|(s.boden==8);pk=[s.lokal(q['lat'],q['lon']) for q in K.get('gipfel',[])]
        for D in s.recherche_alle():pk+=[s.lokal(o['lat'],o['lon']) for o in D.get('orte',[])]+[s.lokal(p_['lat'],p_['lon']) for r in D.get('routen',[]) for p_ in r.get('wegpunkte',[])]
        for x,y in pk:
            i,j=int(round(y/res)),int(round(x/res))
            if 0<=i<s.ny and 0<=j<s.nx:nah[i,j]=True
        s.weitab=(ndi.distance_transform_edt(~nah)*res>300)&(ndi.uniform_filter(s.steil,9)<30)&~np.isin(s.boden,(4,5,7,8))
        if s.weitab.any():      # dort zaehlt nur, was sich wirklich aendert: Untergrund ueber rund 140 m gemittelt, keine Gratfelder
            anteil=np.stack([ndi.uniform_filter((s.boden==c).astype('f4'),35) for c in (0,1,2,3,6)]);s.boden[s.weitab]=np.array([0,1,2,3,6],'u1')[anteil.argmax(0)][s.weitab];s.grat&=~s.weitab
        kl=(1+s.boden.astype(np.int32))+16*s.grat;kl[(s.boden>=7)]=1+s.boden[s.boden>=7]
        if 'spalten' in s.gf:      # wo sich die Gefahr aendert, beginnt ein neues Feld: Spaltenstufe und Randkluft
            gz=s.eis&(s.boden<7);kl[gz]+=32*s.gf['spalten'][gz].astype(np.int32)+128*s.gf['randkluft'][gz].astype(np.int32)
        kl[s.maske]=0
        S=np.clip(300-(s.steil-10)*10,100,300);S[s.boden==0]=100;S[s.grat]=100;S[s.boden==8]=150;S[s.boden==7]=300;S[s.weitab]=300;S[(s.dichte()>=5)&(s.steil>40)]=45;S[(s.dichte()>=9)&(s.steil>40)]=28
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
        if s.rest_aufloesen() and s.umschlossen_weg():s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
        for _ in range(5):      # am Ende muessen beide Regeln zugleich gelten: nichts zu schmal, zu lang oder zu hoch, und nichts ganz umschlossen (Schritt 4c)
            if s.form_retten():s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
            if not s.umschlossen_weg():break
            s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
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
        leer=feld[vv,uu]==0xFFFFFFFF      # Gelaende einer anderen Einheit: das Feld setzt stueck.py beim Zusammensetzen ein
        return dict(nu=NU,nv=NV,ds=ds,dh=dh,h0=float(hh[0]),s0=float(w['s0']-mu*ds),feld=feld,steil=steil,offen=(vv[leer].astype(np.int32),uu[leer].astype(np.int32),ii[leer].astype(np.int32),jj[leer].astype(np.int32)))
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
        def gelweg(fa,fb):
            import heapq
            if fa==fb:return [fa]
            xa,ya,xb,yb=float(F['x'][fa]),float(F['y'][fa]),float(F['x'][fb]),float(F['y'][fb]);gr=math.hypot(xb-xa,yb-ya)*1.7+500;dist={fa:0.};vor={};q=[(0.,fa)]
            while q:
                d,f=heapq.heappop(q)
                if f==fb:break
                if d>dist[f]:continue
                for g in nb.get(f,()):
                    xg,yg=float(F['x'][g]),float(F['y'][g])
                    if math.hypot(xg-xa,yg-ya)+math.hypot(xg-xb,yg-yb)>gr:continue
                    k=1+(float(F['steil'][g])/40.)**4+(30. if F['wand'][g]>0 else 0.)+(50. if F['art'][g]==3 else 0.);e=d+k*math.sqrt((xg-float(F['x'][f]))**2+(yg-float(F['y'][f]))**2+(float(F['z'][g])-float(F['z'][f]))**2)      # steil ist teuer, Wandnetze und Wasser sehr
                    if e<dist.get(g,1e18):dist[g]=e;vor[g]=f;heapq.heappush(q,(e,g))
            if fb not in vor:return bfs(fa,fb)
            w=[fb]
            while w[-1]!=fa:w.append(vor[w[-1]])
            return w[::-1]
        def punkt(x,y,z,gel):      # Feld, Ort und (Netz, Saeule) unter einem Punkt der Linie
            i=int(np.clip(round(y/res),0,s.ny-1));j=int(np.clip(round(x/res),0,s.nx-1));zg=float(s.z[i,j])
            if s.W and not gel:
                d,k=baum.query([x,y,z*3])
                if d<60 or (s.maske[i,j] and not s.aus[i,j]):return int(WF[k]),(float(WX[k]),float(WY[k]),float(WZ[k])),(int(WI[k]),int(WU[k]))
            return int(s.feld_bei(i,j)),(x,y,zg),None
        alle=[];folgen=[];s.raus=getattr(s,'raus',[]);s.verschoben=[];suchen=bool(s.einheit)
        def eigen(x,y):      # liegt der Punkt im Gelaende dieser Einheit?
            i,j=int(round(y/res)),int(round(x/res));return 0<=i<s.ny and 0<=j<s.nx and not s.aus[i,j]
        def abschnittsenden(ab,zs):
            """Ende jedes Abschnitts als Stelle zwischen den Wegpunkten (2.5 ist die Mitte zwischen dem dritten und vierten). Nach der Hoehe allein geht das nicht, viele Routen fuehren unterwegs auch bergab"""
            t=0.;aus_=[]
            for k,a in enumerate(ab):
                if k==len(ab)-1:aus_.append(len(zs)-1.);break
                b=float(a['bis_z']);w=next((float(i) for i in range(int(t)+1,len(zs)) if abs(zs[i]-b)<=5),None)
                if w is None:w=next((i+(b-zs[i])/(zs[i+1]-zs[i]) for i in range(int(t),len(zs)-1) if (zs[i]-b)*(zs[i+1]-b)<0 and i+(b-zs[i])/(zs[i+1]-zs[i])>=t),None)
                t=t if w is None else w;aus_.append(t)
            return np.array(aus_)
        def stuecke(wp,ende,ab,gel):
            """Kette der Felder und Linie einer Route, so weit sie in dieser Einheit liegt. Laeuft sie durch mehrere Einheiten, gibt es mehrere Stuecke, stueck.py setzt sie zusammen (Schritt 4c)"""
            T=[];S=None
            def neu():return dict(ket=[],tk=[],lin=[],tl=[],net=[])
            for (x0,y0,z0,i0),(x1,y1,z1,i1) in zip(wp,wp[1:]):
                # leichte Abschnitte (Gletscher, Hang, Weg, hoechstens 2) suchen sich den leichtesten Weg ueber die Felder, eine gerade Linie liefe quer ueber jede Stufe
                j0,j1=int(np.searchsorted(ende,i0+1e-6)),int(np.searchsorted(ende,i1-1e-6));q_=ab[min(j0,len(ab)-1):min(j1,len(ab)-1)+1]
                leicht=gel or (suchen and max(max(int(a.get('fels') or 0),int(a.get('eis') or 0)) for a in q_)<=2)
                m=max(2,int(math.sqrt((x1-x0)**2+(y1-y0)**2+(z1-z0)**2)/6));lauf=[]
                for q in range(m+1):
                    x,y,z=x0+(x1-x0)*q/m,y0+(y1-y0)*q/m,z0+(z1-z0)*q/m
                    if not suchen or eigen(x,y):
                        if not lauf or lauf[-1][-1][0]!=q-1:lauf.append([])
                        lauf[-1].append((q,x,y,z))
                for L_ in lauf:
                    if S is None or L_[0][0]>0:S=neu();T.append(S)
                    tt=lambda q:i0+(i1-i0)*q/m
                    if leicht:
                        pa,pb=((x0,y0,z0) if L_[0][0]==0 else L_[0][1:]),((x1,y1,z1) if L_[-1][0]==m else L_[-1][1:]);fa,fb=punkt(*pa,True)[0],punkt(*pb,True)[0]
                        if fa<0 or fb<0:continue
                        st_=gelweg(fa,fb);ta,tb=tt(L_[0][0]),tt(L_[-1][0])
                        for n_,f in enumerate(st_):
                            if S['ket'] and S['ket'][-1]==f:continue
                            if S['ket'] and f not in nb.get(S['ket'][-1],()):
                                for g in bfs(S['ket'][-1],f)[1:-1]:S['ket'].append(g);S['tk'].append(ta)
                            t_=ta+(tb-ta)*n_/max(len(st_)-1,1);S['ket'].append(f);S['tk'].append(t_);S['lin'].append((float(F['x'][f]),float(F['y'][f]),float(F['z'][f])));S['tl'].append(t_);S['net'].append(None)
                    else:
                        for q,x,y,z in L_:
                            f,o,nu_=punkt(x,y,z,False)
                            if f<0:continue
                            if not S['ket']:S['ket'].append(f);S['tk'].append(tt(q))
                            elif S['ket'][-1]!=f:
                                if f not in nb.get(S['ket'][-1],()):
                                    for g in bfs(S['ket'][-1],f)[1:-1]:S['ket'].append(g);S['tk'].append(tt(q))
                                S['ket'].append(f);S['tk'].append(tt(q))
                            if not S['lin'] or S['lin'][-1]!=o:S['lin'].append(o);S['tl'].append(tt(q));S['net'].append(nu_)
                    if L_[-1][0]<m:S=None
                if not lauf:S=None
            T=[S for S in T if S['ket']]
            if len(T)>1:T=[S for S in T if len(S['ket'])>2] or T[:1]      # ein kurzes Streifen der Nachbareinheit zaehlt nicht, die Luecke schliesst stueck.py
            for S in T:      # keine Schleifen: kommt ein Feld noch einmal, faellt der Umweg dazwischen weg
                k2=[];t2=[];wo={}
                for f,t_ in zip(S['ket'],S['tk']):
                    if f in wo:
                        v0=t2[wo[f]];kl_=[n_ for n_,u_ in enumerate(S['tl']) if not v0+1e-9<u_<t_-1e-9]      # auch die gezeichnete Linie macht den Umweg nicht mehr
                        if len(kl_)>=2:S['lin']=[S['lin'][n_] for n_ in kl_];S['tl']=[S['tl'][n_] for n_ in kl_];S['net']=[S['net'][n_] for n_ in kl_]
                        for g in k2[wo[f]+1:]:del wo[g]
                        del k2[wo[f]+1:],t2[wo[f]+1:]
                    else:wo[f]=len(k2);k2.append(f);t2.append(t_)
                S['ket'],S['tk']=k2,t2
            return T
        def abseil_kurz(ket,sek,ab,m):
            """G6: Ein Abschnitt zum Abseilen auf einer Überschreitung führt oft weit über den Grat. Abgeseilt wird nur über das steile Stück darin, dessen Anfang und Ende übereinanderliegen
            (so prüft es widerspruch.py). Die übrigen Felder des Abschnitts geht oder klettert man, sie behalten ihren eigenen Wert"""
            m=np.array(m).copy()
            for j_,a in enumerate(ab):
                if not a.get('abseilen'):continue
                q=[i_ for i_ in range(len(ket)) if int(sek[i_])==j_ and m[i_]];best=None
                for v in q:
                    for b in q:
                        if b<v or any(i_ not in q for i_ in range(v,b+1)):continue
                        fs=ket[v:b+1];e0,e1=(fs[0],fs[-1]) if F['z'][fs[0]]<=F['z'][fs[-1]] else (fs[-1],fs[0]);h=float(F['zmax'][e1]-F['zmin'][e0]);w=math.hypot(float(F['x'][e1]-F['x'][e0]),float(F['y'][e1]-F['y'][e0]))
                        if max(int(F['steil'][f]) for f in fs)>=50 and h>0 and w<=max(20.,h)*.95 and (best is None or h>best[0]):best=(h,v,b)
                for i_ in q:m[i_]=best is not None and best[1]<=i_<=best[2]
                if best is None:      # kein steiles Feld in diesem Abschnitt (eine kurze Abseilstelle ist kleiner als ein Feld): das steilste Feld der Kette gleich daneben
                    wo=[i_ for i_ in range(len(ket)) if int(sek[i_])<=j_];wo=wo[-1] if wo else 0
                    kand=[i_ for i_ in range(max(wo-3,0),min(wo+5,len(ket))) if not m[i_] and int(F['steil'][ket[i_]])>=50 and F['art'][ket[i_]]==2 and float(F['zmax'][ket[i_]]-F['zmin'][ket[i_]])>0]
                    if kand and len(ket)>2:i_=max(kand,key=lambda i_:int(F['steil'][ket[i_]])-3*abs(i_-wo));m[i_]=True;sek[i_]=j_
            return m
        def bergab(S):
            zk=F['z'][np.array(S['ket'])].astype('f8');return float(np.max(np.maximum.accumulate(zk)-zk))
        def folgt(D,r):
            """Leichtester Weg und ueblicher Abstieg, die einer Route folgen, sind keine eigenen Routen (P336): Kennung dieser Route"""
            if not leicht_abstieg(r):return None
            if r.get('folgt') or r.get('gleich_wie'):return r.get('folgt') or r.get('gleich_wie')
            w_=[(p['lat'],p['lon']) for p in r['wegpunkte']]
            import re      # leichtester Weg und Abstieg sind immer Verweise: auf die Route, deren Namen sie nennen und mit der sie mindestens die Hälfte ihrer Punkte teilen
            wt=lambda n:{x for x in re.findall(r'[a-zà-ÿ0-9]{4,}',n.lower()) if x not in ('über','durch','abseilen','üblicher','abstieg','leichtester','route','südwand','ostwand','westwand','nordwand','grat')}
            sub=sorted((-len(wt(o['name'])&wt(r['name'])),-len(set(w_)&{(p['lat'],p['lon']) for p in o['wegpunkte']}),o.get('art')=='ATTEMPT',n_,o['id']) for n_,o in enumerate(D['routen']) if not leicht_abstieg(o) and 2*len(set(w_)&{(p['lat'],p['lon']) for p in o['wegpunkte']})>=len(w_))
            sub=sub[0][-1] if sub and sub[0][0]<0 else None
            return sub or next((o['id'] for o in D['routen'] if o is not r and not leicht_abstieg(o) and sorted((p['lat'],p['lon']) for p in o['wegpunkte'])==sorted(w_)),None)
        def faecher(D):
            """In der Recherche liegen die Zwischenpunkte vieler Routen einer Wand genau auf demselben Strahl vom Gipfel zum Wandfuß, weil nur die Höhe bekannt ist. Damit sie nicht alle dieselbe Linie
            bekommen, stehen Routen auf demselben Strahl nebeneinander (höchstens 18 m Abstand, zusammen höchstens 230 m breit). Punkte, die drei oder mehr Routen teilen, bleiben. Ergebnis: seitlicher Versatz je Route und Punkt"""
            gx,gy=s.lokal(D['lat'],D['lon']);zahl={};str_={}
            R_=[r for r in D.get('routen',[]) if not folgt(D,r)]
            for r in R_:
                for p in {(p['lat'],p['lon'],p['z']) for p in r['wegpunkte']}:zahl[p]=zahl.get(p,0)+1
            for r in R_:
                for p in r['wegpunkte']:
                    k=(p['lat'],p['lon'],p['z']);x,y=s.lokal(p['lat'],p['lon']);d=math.hypot(x-gx,y-gy)
                    if zahl[k]<=2 and 8<d<700 and p.get('genau')!='belegt':str_.setdefault(int(round(math.degrees(math.atan2(x-gx,gy-y))/4)),{}).setdefault(r['id'],[]).append((k,d))
            out={}
            for q_,g_ in str_.items():
                n_=len(g_)
                if n_<2:continue
                ab_=min(18.,230./n_)
                for i_,(rid,P_) in enumerate(sorted(g_.items())):
                    v_=((i_//2+1)*(1 if i_%2 else -1) if i_ else 0)*ab_
                    for k,d in P_:out[(rid,k)]=max(-.7,min(.7,v_*min(1.,d/60.)/d))      # Drehung um den Gipfel im Bogenmaß
            return out
        def drehen(D,r,p,fa_):
            x,y=s.lokal(p['lat'],p['lon']);w_=fa_.get((r['id'],(p['lat'],p['lon'],p['z'])))
            if not w_:return x,y
            gx,gy=s.lokal(D['lat'],D['lon']);c_,s_=math.cos(w_),math.sin(w_);return gx+(x-gx)*c_-(y-gy)*s_,gy+(x-gx)*s_+(y-gy)*c_
        for D in s.recherche_alle():
            fa_=faecher(D) if s.turm.any() else {}
            for r in D.get('routen',[]):
                if D['ziel'] in hand and r.get('verlauf')!='gelaende':continue
                f_=folgt(D,r)
                for _ in range(5):      # der Verweis geht immer auf die Route selbst, nicht auf einen anderen Verweis
                    o_=next((o for o in D['routen'] if o['id']==f_),None);w_=folgt(D,o_) if o_ is not None else None
                    if not w_:break
                    f_=w_
                if f_:folgen.append((D,r,f_));continue
                gel=r.get('verlauf')=='gelaende';wp=[];korr=0;weg_=0;wpn=[];n_wp=len(r['wegpunkte'])
                for i_,p in enumerate(r['wegpunkte']):
                    x,y=drehen(D,r,p,fa_);zw=float(p['z']);i,j=int(round(y/res)),int(round(x/res))
                    if not(0<=i<s.ny and 0<=j<s.nx):wp.append((x,y,zw,float(i_)));wpn.append(p);continue      # liegt in einer anderen Einheit
                    if s.turm.any() and abs(float(s.zbei([x],[y])[0])-zw)>12:      # an den nachgeformten Türmen: auf demselben Strahl vom Gipfel aus an die Stelle mit dieser Höhe. So bleibt jede Route auf ihrer Seite des Turms
                        gx_,gy_=s.lokal(D['lat'],D['lon']);d_=math.hypot(x-gx_,y-gy_)
                        if 3<d_<1300:
                            r_=np.arange(0,min(d_+400,1500),1.5);zr_=s.zbei(gx_+(x-gx_)*r_/d_,gy_+(y-gy_)*r_/d_);k_=np.flatnonzero(np.abs(zr_-zw)<=np.maximum(5,np.abs(np.gradient(zr_))*.8))
                            if len(k_):
                                k_=k_[np.argmin(np.abs(r_[k_]-d_))]
                                if abs(r_[k_]-d_)<=400:
                                    x,y=gx_+(x-gx_)*r_[k_]/d_,gy_+(y-gy_)*r_[k_]/d_;korr+=abs(r_[k_]-d_)>40;wp.append((x,y,zw,float(i_)));wpn.append(p);continue
                    if r.get('ende_punkt'):wp.append((x,y,zw,float(i_)));wpn.append(p);continue      # Lage aus der Wegdatei, am Laserscan gesetzt, bleibt wie sie ist
                    if abs(float(s.z[i,j])-zw)>40:      # der Wegpunkt passt nicht zum Gelaende: das Gelaende gilt. Naechste Stelle mit dieser Hoehe (hoechstens 250 m weit), sonst die Hoehe des Gelaendes
                        rr=int(600/res);sub=s.z[max(i-rr,0):i+rr+1,max(j-rr,0):j+rr+1];ok_=np.argwhere(np.abs(sub-zw)<=8);korr+=1
                        if not len(ok_):weg_+=1;continue      # im Umkreis von 600 m gibt es diese Hoehe nicht: der Wegpunkt faellt weg
                        a_,b_=ok_[np.argmin((ok_[:,0]-min(i,rr))**2+(ok_[:,1]-min(j,rr))**2)];i,j=max(i-rr,0)+int(a_),max(j-rr,0)+int(b_);x,y=j*res,i*res
                    wp.append((x,y,zw,float(i_)));wpn.append(p)
                if not suchen and any(not(0<=int(round(y/res))<s.ny and 0<=int(round(x/res))<s.nx) for x,y,_,_ in wp):continue
                if len(wp)<2 or not any(eigen(x,y) for x,y,_,_ in wp):continue      # gehoert zu einer anderen Einheit
                zs=[float(p['z']) for p in r['wegpunkte']];ende=np.array(r['ende_punkt'],float) if r.get('ende_punkt') and weg_==0 else abschnittsenden(r['abschnitte'],zs);soll_ab=float(np.max(np.maximum.accumulate(zs)-zs))
                T=stuecke(wp,ende,r['abschnitte'],gel)
                if not T:continue
                ab_=max(bergab(S) for S in T);r['_hinweis']=''
                if ab_>soll_ab+250 and not gel:      # fuehrt im Modell weit mehr bergab als in der Recherche: die geraden Linien zwischen den Wegpunkten passen nicht zum Gelaende. Dann sucht sich die ganze Route den leichtesten Weg von Wegpunkt zu Wegpunkt
                    T2=stuecke(wp,ende,r['abschnitte'],True);a2=max(bergab(S) for S in T2)
                    if a2<ab_:T,ab_=T2,a2
                    r['_hinweis']=' Die gerade Linie zwischen den Wegpunkten passt nicht zum Gelände, die Route folgt deshalb dem leichtesten Weg von Wegpunkt zu Wegpunkt.'
                if ab_>soll_ab+250:s.geraten=getattr(s,'geraten',[])+[(r['name'],round(ab_),round(soll_ab))]
                r0=r
                for S in T:
                    r=dict(r0);r['_wp']=[w for w in wp if eigen(w[0],w[1])] or wp[:1];r['_wpn']=[p for w,p in zip(wp,wpn) if eigen(w[0],w[1])] or wpn[:1];r['_korr']=korr;r['_wpweg']=weg_;r['_t']=(float(S['tk'][0]),float(S['tk'][-1]),n_wp-1);r['_teile']=len(T)
                    k2=S['ket'];tk=S['tk'];lin=S['lin'];net=S['net'];tl=S['tl']
                    if gel:      # ein Weg ueber das Gelaende endet am Rand einer Wand, nicht auf ihrem obersten Feld (der Gipfelpunkt liegt oft unter dem Wandnetz)
                        while len(k2)>2 and F['wand'][k2[-1]]>0 and F['steil'][k2[-1]]>60:k2.pop();tk.pop()
                        while len(k2)>2 and F['wand'][k2[0]]>0 and F['steil'][k2[0]]>60:k2.pop(0);tk.pop(0)
                    ket=k2;ab=r['abschnitte'];ob=np.array([a['bis_z'] for a in ab]);sek=np.clip(np.searchsorted(ende,np.array(tk)-1e-6),0,len(ab)-1) if suchen else np.maximum.accumulate(np.clip(np.searchsorted(ob,F['z'][ket],side='left'),0,len(ab)-1))
                    # ein Wanderweg aus OpenStreetMap ist begehbar: liegt er am Rand eines schweren Abschnitts (ab Fels 3), gehoert er zum leichten Abschnitt daneben.
                    # Die Grenzen der Abschnitte sind nach der Hoehe geschaetzt, sonst wuerde aus dem schmalen Weg ein Kletterfeld, das keine Form hat (Schritt 4c)
                    hart=lambda j_:max(int(ab[j_].get('fels') or 0),int(ab[j_].get('eis') or 0))>=3
                    for _ in range(len(ket)):
                        ge=False
                        for q_ in range(len(ket)):
                            if F['art'][ket[q_]]!=0 or not hart(sek[q_]):continue
                            for o_ in (q_-1,q_+1):
                                if 0<=o_<len(ket) and sek[o_]!=sek[q_] and not hart(sek[o_]) and (o_<q_ or all(sek[t_]==sek[q_] for t_ in range(q_,o_))):sek[q_]=sek[o_];ge=True;break
                        if not ge:break
                    # quert ein schwerer Abschnitt mitten drin einen Wanderweg, geht die Kette um den Weg herum ueber Felder daneben (hoechstens 12 Felder),
                    # sonst wuerde der schmale Weg zum Kletterfeld ohne Form (Schritt 4c). Gibt es keinen Umweg, bleibt es wie bisher
                    q_=1
                    while q_<len(ket)-1:
                        if F['art'][ket[q_]]!=0 or not hart(sek[q_]):q_+=1;continue
                        b_=q_
                        while b_+1<len(ket)-1 and F['art'][ket[b_+1]]==0 and hart(sek[b_+1]):b_+=1
                        a0,b0=ket[q_-1],ket[b_+1];sperr=set(ket)-{b0};vor={a0:None};fr=[a0];gef=False
                        for _t in range(12):
                            nf_=[]
                            for u_ in fr:
                                for v_ in nb.get(u_,()):
                                    if v_ in vor or v_ in sperr or F['art'][v_] in (0,3):continue
                                    vor[v_]=u_;nf_.append(v_)
                                    if v_==b0:gef=True;break
                                if gef:break
                            if gef or not nf_:break
                            fr=nf_
                        if gef:
                            pf=[];u_=vor[b0]
                            while u_!=a0:pf.append(u_);u_=vor[u_]
                            pf=pf[::-1];ket=ket[:q_]+pf+ket[b_+1:];tk=tk[:q_]+[tk[q_]]*len(pf)+tk[b_+1:];sek=np.r_[sek[:q_],np.full(len(pf),sek[q_]),sek[b_+1:]].astype(sek.dtype);s.umwege=getattr(s,'umwege',0)+1;q_+=len(pf)
                        else:q_=b_+1
                    if suchen:      # bleibt trotzdem ein Wanderweg in einem schweren Abschnitt, gehoert er zum naechsten leichten Abschnitt der Route: er bleibt ein Weg und wird kein Kletterfeld ohne Form
                        le=[j_ for j_ in range(len(ab)) if not hart(j_) and not ab[j_].get('abseilen')]
                        if not le and len(ket)>3 and F['art'][ket[-1]]==0:      # die ganze Route ist schwer, nur das letzte Feld am Gipfel ist ein Weg: eigener kurzer Abschnitt
                            z_g=round(float(F['z'][ket[-1]]));ab=ab+[dict(ab[-1],name='Letzte Meter am Gipfel',von_z=min(z_g,ab[-1]['bis_z']),bis_z=ab[-1]['bis_z'],baustein='Weg und Geröll',fels=0,eis=0,haken=0,griffe=0,markant=False,gefahr=None,abseilen=False)];r['abschnitte']=ab;le=[len(ab)-1];sek=sek.copy();sek[-1]=le[0]
                        for q_ in range(len(ket)):
                            if le and F['art'][ket[q_]]==0 and hart(sek[q_]):sek[q_]=min(le,key=lambda j_:abs(j_-int(sek[q_])))
                    # G6: flaches Gelaende am Ende oder am Anfang eines schweren Abschnitts (Gipfelplateau des Mount Williamson, Schutt vor dem Einstieg) wird kein Kletterfeld.
                    # Dort geht man: eigener kurzer Abschnitt ohne Schwierigkeit. Mitten in einem schweren Abschnitt bleibt es wie bisher
                    if suchen:
                        flach_=lambda f:F['art'][f] in (0,1) and F['steil'][f]<=32
                        n1=0
                        while n1<len(ket)-3 and flach_(ket[-1-n1]) and hart(sek[-1-n1]):n1+=1
                        if n1 and eigen(wp[-1][0],wp[-1][1]) and max(int(ab[-1].get('fels') or 0),int(ab[-1].get('eis') or 0))>=3:
                            ab=ab+[dict(ab[-1],name='Flaches Gelände am Ende',von_z=round(float(F['z'][ket[-n1]])),bis_z=ab[-1]['bis_z'],baustein='Weg und Geröll',fels=0,eis=0,haken=0,griffe=0,markant=False,gefahr=None,abseilen=False)];r['abschnitte']=ab;sek=sek.copy();sek[-n1:]=len(ab)-1
                        n2=0
                        while n2<len(ket)-3-n1 and flach_(ket[n2]) and hart(sek[n2]):n2+=1
                        if n2 and all(eigen(w_[0],w_[1]) for w_ in wp) and len(T)==1 and hart(0):
                            ab=[dict(ab[0],name='Flaches Gelände vor dem Einstieg',bis_z=round(float(F['z'][ket[n2-1]])),baustein='Weg und Geröll',fels=0,eis=0,haken=0,griffe=0,markant=False,gefahr=None,abseilen=False)]+ab;r['abschnitte']=ab;sek=sek+1;sek[:n2]=0
                    # Abseilen hat nichts mit der Kletterschwierigkeit zu tun (Nachtrag 2): Abseilstelle ist jeder Abschnitt mit abseilen aus der Recherche und auf Wegen ueber das Gelaende jedes Feld ueber 60 Grad ohne belegten Klettergrad
                    r['_abm']=np.array([bool(ab[j_].get('abseilen')) or (gel and F['steil'][f]>60 and max(ab[j_].get('fels') or 0,ab[j_].get('eis') or 0)<4) for f,j_ in zip(ket,sek)])
                    if suchen:r['_abm']=abseil_kurz(ket,sek,ab,r['_abm'])
                    r['_ganz']=not suchen or not(len(T)>1 or not eigen(wp[0][0],wp[0][1]) or not eigen(wp[-1][0],wp[-1][1]))
                    r['_fremd']=() if eigen(wp[-1][0],wp[-1][1]) and not any(not eigen(w[0],w[1]) for w in wp) else (tuple((p['lat'],p['lon']) for w,p in zip(wp,wpn) if not eigen(w[0],w[1])) if eigen(wp[-1][0],wp[-1][1]) else None)      # Wegpunkte in anderen Einheiten: sind auch die gleich, sind es am Ende zwei gleiche Routen
                    if not r['_ganz']:      # nur ein Stueck der Route liegt hier: hier zaehlt die schwerste Stelle dieses Stuecks
                        da=sorted(set(int(j_) for j_ in sek));mf=max(int(ab[j_].get('fels') or 0) for j_ in da);me=max(int(ab[j_].get('eis') or 0) for j_ in da);gf=max(int(a.get('fels') or 0) for a in ab);ge_=max(int(a.get('eis') or 0) for a in ab)
                        if mf<gf:r['wert_fels']=mf
                        if me<ge_:r['wert_eis']=me
                    alle.append([D,r,ket,lin,net,sek,tk,tl])
        # Werte: je Feld der leichteste Abschnitt aller Routen, die darueber laufen
        # Laesst sich die schwerste Stelle einer Route nicht setzen, weil alle Felder dafuer auch auf einer leichteren Route liegen, oder hat sie genau dieselben Felder wie eine andere
        # Route am selben Berg (P336), bekommt die schlechter belegte eine eigene Linie in der Naehe. Gibt es keine, faellt sie aus der Karte und bleibt nur in der Recherche stehen (s.raus)
        def wandpunkt(f):      # Punkt der Linie in der Mitte eines Felds
            o=(float(F['x'][f]),float(F['y'][f]),float(F['z'][f]))
            if F['wand'][f]>0:
                k=baum.query([o[0],o[1],o[2]*3])[1];return (float(WX[k]),float(WY[k]),float(WZ[k])),(int(WI[k]),int(WU[k]))
            return o,None
        def neben(q,meiden,breit,locker=0):
            """eigene Linie in der Naehe fuer die schweren Abschnitte einer Route: vom Feld davor zum Feld danach, hoechstens breit Meter neben der alten Linie,
            Felder anderer Routen nur, wo es nicht anders geht. Muss zu Wand, Laenge und Steilheit der alten passen"""
            import heapq
            D,r,ket,lin,net,sek,tk,tl=q;ab=r['abschnitte'];w_=np.array([max(int(ab[int(j_)].get('fels') or 0),int(ab[int(j_)].get('eis') or 0)) for j_ in sek]);sch=np.flatnonzero(w_>=min(3,max(w_.max(),1)))
            if not len(sch) or len(ket)<5:return None
            a,b=max(int(sch[0])-1,0),min(int(sch[-1])+1,len(ket)-1)
            if b-a<4:a,b=max(a-2,0),min(b+2,len(ket)-1)
            alt_=ket[a:b+1];P_=np.stack([F['x'][alt_],F['y'][alt_],F['z'][alt_]],1).astype('f8');bm=cKDTree(P_);fa,fb=ket[a],ket[b];auf=P_[-1,2]>=P_[0,2];rest=set(ket[:a])|set(ket[b+1:]);dist={fa:0.};vor={};hp=[(0.,fa)];fertig=set()
            while hp:
                d,f=heapq.heappop(hp)
                if f in fertig:continue
                fertig.add(f)
                if f==fb:break
                xyz=(float(F['x'][f]),float(F['y'][f]),float(F['z'][f]))
                for g in nb.get(f,()):
                    if g in fertig or g in rest or (F['art'][g] in (0,3) and g!=fb):continue
                    p_=(float(F['x'][g]),float(F['y'][g]),float(F['z'][g]));ab_=float(bm.query(p_)[0])
                    if ab_>breit and g!=fb:continue
                    k=1+((6.+5.*locker) if g in meiden and g!=fb else 0.)+(2.5*((g*7919+locker*104729+sum(map(ord,r['id']))*31)%1000)/1000. if locker else 0.)+(3. if (p_[2]<xyz[2]-5)==auf and abs(p_[2]-xyz[2])>5 else 0.)+ab_/breit;e_=d+k*math.dist(p_,xyz)
                    if e_<dist.get(g,1e18):dist[g]=e_;vor[g]=f;heapq.heappush(hp,(e_,g))
            if fb not in vor:
                if os.environ.get('MM_DBG'):print('   neben',r['name'][:40],breit,'kein Weg',a,b,len(ket),flush=True)
                return None
            neu=[fb]
            while neu[-1]!=fa:neu.append(vor[neu[-1]])
            neu=neu[::-1];eig=[f for f in neu if f not in meiden]
            lae=lambda k_:sum(math.dist(*[(float(F['x'][f]),float(F['y'][f]),float(F['z'][f])) for f in p_]) for p_ in zip(k_,k_[1:]))
            la,ln=lae(alt_),lae(neu);sa,sn=float(np.mean(F['steil'][alt_])),float(np.mean(F['steil'][neu]))
            if os.environ.get('MM_DBG'):print('   neben',r['name'][:40],breit,'eigen',len(eig),'von',len(neu),'Länge %.0f %.0f steil %.0f %.0f'%(la,ln,sa,sn),flush=True)
            alle_ket=[frozenset(o[2]) for o in alle if o is not q and o[0]['ziel']==D['ziel']]
            if locker:      # an kleinen Wänden mit vielen Routen: ein eigenes Feld oder eine eigene Mischung der Felder reicht (P336)
                if frozenset(ket[:a]+neu+ket[b+1:]) in alle_ket or not .45*la<=ln<=2.8*la or abs(sa-sn)>25:return None
            elif len(eig)<2 or not .6*la<=ln<=1.6*la or abs(sa-sn)>15:return None      # Laenge und Steilheit muessen passen
            n_=len(neu);ti=np.interp(np.arange(n_)/max(n_-1,1),np.linspace(0,1,b-a+1),tk[a:b+1]).tolist();sj=np.interp(np.arange(n_)/max(n_-1,1),np.linspace(0,1,b-a+1),sek[a:b+1]).round().astype(sek.dtype)
            pk=[wandpunkt(f) for f in neu];vorn=[i_ for i_,t_ in enumerate(tl) if t_<tk[a]];hint=[i_ for i_,t_ in enumerate(tl) if t_>tk[b]]
            r=dict(r);r['_hinweis']=r.get('_hinweis','')+' Die Linie ist geschätzt und lag im Modell auf einer anderen Route. Sie verläuft deshalb in ihren schweren Abschnitten daneben (bis %d m).'%round(max(float(bm.query((float(F['x'][f]),float(F['y'][f]),float(F['z'][f])))[0]) for f in neu))
            k_=ket[:a]+neu+ket[b+1:];sk=np.r_[sek[:a],sj,sek[b+1:]].astype(sek.dtype)
            hart=lambda j_:max(int(ab[j_].get('fels') or 0),int(ab[j_].get('eis') or 0))>=3;le=[j_ for j_ in range(len(ab)) if not hart(j_) and not ab[j_].get('abseilen')]
            for i_,f in enumerate(k_):      # ein Wanderweg am Ende (oft am Gipfel) bleibt ein Weg
                if le and F['art'][f]==0 and hart(sk[i_]):sk[i_]=min(le,key=lambda j_:abs(j_-int(sk[i_])))
            gel=r.get('verlauf')=='gelaende'
            r['_abm']=np.array([bool(ab[j_].get('abseilen')) or (gel and F['steil'][f]>60 and max(ab[j_].get('fels') or 0,ab[j_].get('eis') or 0)<4) for f,j_ in zip(k_,sk)])
            if suchen:r['_abm']=abseil_kurz(k_,sk,ab,r['_abm'])
            return [D,r,k_,[lin[i_] for i_ in vorn]+[p_[0] for p_ in pk]+[lin[i_] for i_ in hint],[net[i_] for i_ in vorn]+[p_[1] for p_ in pk]+[net[i_] for i_ in hint],sk,tk[:a]+ti+tk[b+1:],[tl[i_] for i_ in vorn]+ti+[tl[i_] for i_ in hint]]
        guete=lambda q:({'A':0,'B':1,'C':2}.get(q[1].get('stufe'),2),{'A':0,'B':1,'C':2}.get(q[1].get('wichtig'),2))      # besser belegt kommt zuerst
        def ausweichen(q,grund):
            """legt eine Route auf eine eigene Linie in der Naehe oder nimmt sie aus der Karte"""
            nonlocal alle
            i_=next(n_ for n_,o in enumerate(alle) if o is q);meiden=set().union(*[set(o[2]) for o in alle if o is not q]) if len(alle)>1 else set();n_=q[1].get('_versuch',0)
            for breit,lo_ in ((60.,0),(120.,0),(250.,0))+tuple((b_,l_) for l_ in range(1,9) for b_ in (90.,180.,300.)):
                if n_>0 and (breit,lo_) in q[1].get('_probiert',()):continue
                q[1]['_probiert']=q[1].get('_probiert',())+((breit,lo_),);n_+=1;q2=neben(q,meiden,breit,lo_)
                if q2 is not None:q2[1]['_versuch']=n_;alle[i_]=q2;s.verschoben=[v_ for v_ in s.verschoben if v_[0]!=q[1]['id']]+[(q[1]['id'],q[1]['name'],D_ziel(q),grund)];return
            alle=[o for o in alle if o is not q];s.verschoben=[v_ for v_ in s.verschoben if v_[0]!=q[1]['id']];s.raus.append((q[1]['id'],q[1]['name'],D_ziel(q),grund))
        D_ziel=lambda q:q[0]['ziel']
        def gleiche():
            """solange zwei Routen am selben Berg genau dieselben Felder haben, weicht die schlechter belegte aus (P336)"""
            for _ in range(200):
                seh={};paar=None
                for q in alle:
                    if any(o is not q and o[1]['id']==q[1]['id'] and o[1]['_t'][0]>q[1]['_t'][0] for o in alle):continue      # mehrere Stuecke in dieser Einheit: verglichen wird das letzte mit den Feldern aller
                    k_=(q[0]['ziel'],frozenset(f for o in alle if o[1]['id']==q[1]['id'] for f in o[2]))
                    if k_ in seh and ((q[1]['_ganz'] and seh[k_][1]['_ganz']) or (q[1]['_fremd'] is not None and q[1]['_fremd']==seh[k_][1]['_fremd'])):paar=(seh[k_],q);break
                    seh.setdefault(k_,q)
                if paar is None:return
                x=max(paar,key=guete) if guete(paar[0])!=guete(paar[1]) else paar[1];o=paar[0] if x is paar[1] else paar[1];ausweichen(x,'gleiche Felder wie „%s“'%o[1]['name'])
        gleiche()
        sicher={k_:a_.copy() for k_,a_ in F.items()}
        for runde in range(60):
            rang={'A':0,'B':1,'C':2};fw={};alt=F['routen']>0      # Felder echter Routen der Handwand bleiben
            ortf={int(o['feld']) for o in s.orte if o['art']!='gipfel'};s.geh_zu_klettern=0
            for D in s.recherche_alle():      # eingetragene Orte dieser Dateien (Baender, Lager) bleiben, was sie sind
                if D.get('ziel') in hand:continue
                for o in D.get('orte',[]):
                    if o['art']!='gipfel':ortf.add(punkt(*s.lokal(o['lat'],o['lon']),float(o['z']),o['art'] not in ('scharte','lager','markant'))[0])
            for n_,(D,r,ket,lin,net,sek,tk,tl) in enumerate(alle):
                ab=r['abschnitte']
                for q_,(f,j_) in enumerate(zip(ket,sek)):
                    a=ab[int(j_)];af=int(a.get('fels') or 0);ae=int(a.get('eis') or 0)
                    if alt[f] or not (af or ae) or r['_abm'][q_]:continue      # an einer Abseilstelle behaelt das Feld seine eigene Schwierigkeit (Nachtrag 2)
                    if r.get('verlauf')=='gelaende' and max(af,ae)<4 and F['steil'][f]>60:continue      # ein Weg ueber das Gelaende macht keine steile Wand leicht: ohne belegten Grad zaehlt die Schaetzung aus der Steilheit
                    if F['art'][f]!=2:      # Gehfeld in einem Abschnitt ab 3: der Wert des Abschnitts muss im Feld stehen (Nachtrag 17.12.2026)
                        if max(af,ae)<3 or F['art'][f]==3 or f in ortf or F['h_lager'][f]==1:continue
                        F['art'][f]=2;s.geh_zu_klettern+=1
                        if F['boden'][f]==8:F['boden'][f]=0
                    e=(int(ae==0 and (F['gletscher'][f]>0 or F['boden'][f] in (4,5))),max(af,ae),rang.get(r.get('wichtig','C'),2),n_,a);fw[f]=min(fw.get(f,e),e,key=lambda e:e[:4])      # auf Gletscher und Firn zaehlt zuerst ein Abschnitt, der Eis nennt
            def setze(f,a,fels=None,eis=None):
                wf=int(a.get('fels') or 0) if fels is None else int(fels);we=int(a.get('eis') or 0) if eis is None else int(eis);st=int(F['steil'][f]);F['h_fels'][f]=1;F['h_eis'][f]=1
                if a.get('baustein') in BAUSTEIN:F['baustein'][f]=BAUSTEIN.index(a['baustein'])
                if F['baustein'][f]==17 and (F['grat'][f] or F['lager'][f]>=2):F['baustein'][f]=16 if F['steil'][f]>=60 else 12      # auf einem Grat oder einem Platz zum Sitzen ist kein Dach
                b=int(F['baustein'][f]);F['fels'][f]=wf;F['eis'][f]=we;eisb=F['boden'][f] in (4,5)
                if a.get('fest') in FEST:F['fest'][f]=FEST.index(a['fest']);F['h_fest'][f]=1
                if a.get('gefahr')=='lawine':      # bekannte Lawinenstelle (REGELN Abschnitt 4 und 8, Punkt 4): mindestens ein Hang von oben, markant schon bei ruhiger Lage
                    lv=3 if a.get('markant') else 2
                    for q in range(1 if lv==3 else 2,5):F['law_%d'%q][f]=max(int(F['law_%d'%q][f]),1)
                    if F['gefahr_law'][f]<lv:F['gefahr_law'][f]=lv
                if a.get('gefahr')=='stein':      # markante Stelle mit Steinschlag (REGELN Abschnitt 4)
                    lv=3 if a.get('markant') else 2
                    if F['gefahr_stein'][f]<lv:F['gefahr_stein'][f]=lv;F['stein'][f]=max(float(F['stein'][f]),STEIN[lv-1]*1.05)
                if a.get('gefahr')=='serac':      # bekannte Stelle mit Eisschlag (Eispilze, hängende Seracs)
                    lv=3 if a.get('markant') else 2
                    if F['gefahr_serac'][f]<lv:F['gefahr_serac'][f]=lv;F['serac'][f]=max(float(F['serac'][f]),SERAC[lv-1]*1.05)
                if a.get('gefahr')=='spalten' and F['gletscher'][f]:      # bekannte Spalten, wo die Messung keine zeigt (zu kleiner Gletscher), dazu die Randkluft
                    lv=2 if a.get('markant') else 1
                    if F['spalten'][f]<lv:F['spalten'][f]=lv;F['spalten_richtung'][f]=(int(F['richtung'][f])*2+90)%180 if F['richtung'][f]<180 else 90;F['h_spalten'][f]=3
                    if a.get('baustein')=='Randkluft':F['randkluft'][f]=1
                if we>0 and wf==0:      # reines Eis
                    if b not in (1,2,3,4,5,6,7,8,9):b=6 if st>=50 else 4
                    if b==4 and st>=55:b=6      # G6: so steil ist kein Firnhang mehr
                    if b in (1,2,3,4,5,6) and not eisb:F['boden'][f]=4
                    F['baustein'][f]=b;F['griffe'][f]=0;F['haken'][f]=0;F['anteil_eis'][f]=100;return
                if we>0:      # Fels und Eis im selben Feld
                    if not eisb and not F['gletscher'][f] and b not in (7,8,9,19):b=19
                    F['anteil_eis'][f]=50
                else:
                    F['anteil_eis'][f]=0
                    if b in (1,2,3,4,5,6,7,8,9,19):b=10
                    if eisb:F['boden'][f]=0
                if b==0:b=10
                if b==17 and st<75:F['steil'][f]=95;F['steil_schwer'][f]=max(F['steil_schwer'][f],95);F['law_hang'][f]=0      # das Hoehenmodell zeigt keine Daecher
                if b==16 and st<60:b=12
                if b==10 and (wf>5 or st>75):b=16 if st>=60 else 12
                F['baustein'][f]=b;F['griffe'][f]=int(a['griffe']) if a.get('griffe') else 1+int(np.argmin([abs(int(wert_fels(np.array([float(st)]),np.array([q]))[0])-wf)+.01*abs(q-3) for q in range(1,6)]));F['h_griffe'][f]=1 if a.get('griffe') else 3
                hk=int(a.get('haken') or 0) if wf>=6 else 0
                if wf>=6 and hk==0:hk=2
                if b in (13,15) and hk>2:hk=2
                F['haken'][f]=hk;F['h_haken'][f]=1 if a.get('haken') else 3
            # ein flacher Absatz mitten in einer schweren Wand ist nicht so schwer wie die Wand: der Wert des Abschnitts gilt nur, so weit die Steilheit des Felds dazu passt.
            # Die schwerste Stelle setzt der nächste Schritt auf ein steiles Feld
            for f,e in fw.items():
                st_=int(F['steil'][f]);kf=2 if st_<30 else 3 if st_<40 else 5 if st_<50 else 6 if st_<58 else 9;ke=2 if st_<32 else 3 if st_<42 else 4 if st_<50 else 5 if st_<60 else 9;af=int(e[4].get('fels') or 0);ae=int(e[4].get('eis') or 0)
                if af==0 and 0<ae<4 and st_>=62:ae=min(4 if st_<72 else 5,max(int(alle[e[3]][1].get('wert_eis') or 0),ae))      # Eis ab 62 Grad ist kein Firnhang mehr
                bod=3 if 60<=st_<66 else 4 if 66<=st_<75 else 5 if st_>=75 else 0;rw=alle[e[3]][1];wf0=int(rw.get('wert_fels') or 0);we0=int(rw.get('wert_eis') or 0)      # umgekehrt: ein steiles Feld in einem leichten Abschnitt ist mindestens so schwer wie seine Steilheit, höchstens so schwer wie die Route
                if max(af,ae)<bod and max(wf0,we0)>max(af,ae):
                    if (F['boden'][f] in (4,5) and we0>ae) or wf0<=af:ae=min(bod,we0)
                    else:af=min(bod,wf0)
                    setze(f,dict(e[4],griffe=None,baustein=None if e[4].get('baustein') in ('Weg und Geröll','Flacher Gletscher','Firnhang','Randkluft','Gletscherbruch','Leichter Fels') else e[4].get('baustein')),af,ae);continue
                if af>kf or ae>ke:setze(f,dict(e[4],griffe=None,baustein=e[4].get('baustein') if st_>=45 or e[4].get('baustein') in ('Quergang','Felsgrat','Firngrat','Firnhang','Fels mit Schnee und Eis') else 'Leichter Fels' if af else 'Firnhang'),min(af,kf),min(ae,ke))
                else:setze(f,e[4] if ae==int(e[4].get('eis') or 0) else dict(e[4],baustein='Eiswand'),af,ae)
            # schwerste Stelle je Route, in Fels und in Eis
            aufw={};aufe={};E0=F['eis'].copy()
            for n_,(D,r,ket,lin,net,sek,tk,tl) in enumerate(alle):
                for f,m_ in zip(ket,r['_abm']):
                    if not m_:aufw.setdefault(f,[]).append(int(r.get('wert_fels') or 0));aufe.setdefault(f,[]).append(int(r.get('wert_eis') or 0))
            for n_,(D,r,ket,lin,net,sek,tk,tl) in sorted(enumerate(alle),key=lambda x:-max(x[1][1].get('wert_fels') or 0,x[1][1].get('wert_eis') or 0)):
                wf_=int(r.get('wert_fels') or 0);we_=int(r.get('wert_eis') or 0);ab=r['abschnitte'];ob=np.array([a['bis_z'] for a in ab]);ket_=[f for f,m_ in zip(ket,r['_abm']) if not m_]      # Abseilabschnitte zaehlen im Wert der Route nicht mit
                von_={f:int(j_) for f,j_ in zip(ket,sek)};sek_=(lambda f:ab[von_[f]]) if suchen else (lambda f:ab[int(np.clip(np.searchsorted(ob,F['z'][f],side='left'),0,len(ab)-1))])
                for f in ket_:      # eine echte Route ist nirgends schwerer als ihr Grad: was die Schaetzung hoeher sieht, bekommt den Grad der Route
                    if alt[f] or F['art'][f]!=2 or ((wf_==0 or F['fels'][f]<=wf_) and (we_==0 or F['eis'][f]<=we_)):continue      # nennt die Route keinen Wert fuer Fels oder Eis, bleibt dort das Gelaende, wie es ist
                    if r.get('verlauf')=='gelaende' and F['steil'][f]>60 and f not in fw:continue
                    nf=min(int(F['fels'][f]),wf_) if wf_ else int(F['fels'][f]);ne=min(int(F['eis'][f]),we_) if we_ else int(F['eis'][f])
                    if nf==0 and ne==0:
                        if F['steil'][f]>50:continue
                        F['art'][f]=1;F['fels'][f]=0;F['eis'][f]=0;F['griffe'][f]=0;F['haken'][f]=0
                        if F['boden'][f] not in (4,5):F['baustein'][f]=0
                    else:setze(f,dict(sek_(f),baustein=None,griffe=None,gefahr=None,fest=None),nf,ne)
                kl=[f for f in ket_ if F['art'][f]==2]
                for sp_,w_,auf,alt0 in (('fels',wf_,aufw,F0),('eis',we_,aufe,E0)):
                    mx=max([int(F[sp_][f]) for f in ket_]+[0])
                    if mx<w_ and (kl or suchen):
                        kand=[f for f in kl if not alt[f] and min(auf[f])>=w_] or [f for f in kl if not alt[f] and all(v_==0 or v_>=w_ for v_ in auf[f])]
                        if not kand and suchen and w_<=3:      # leichte Stelle, das Gelaende ist im Modell durchgehend Gehgelaende: die steilste Stelle des Abschnitts wird zur Kletterstelle
                            kand=[f for f in ket_ if F['art'][f]==1 and not alt[f] and f not in ortf and F['h_lager'][f]!=1 and int(sek_(f).get(sp_) or 0)==w_ and all(v_==0 or v_>=w_ for v_ in auf[f])]
                            kand=sorted(kand,key=lambda f:-int(F['steil'][f]))[:1]
                            for f in kand:F['art'][f]=2
                        if kand:
                            f=max(kand,key=lambda f:(int(sek_(f).get(sp_) or 0)==w_,int(F['steil'][f])>={8:70,7:64,6:58,5:48}.get(w_,30),-abs(int(alt0[f])-w_),int(F['steil'][f])))      # am liebsten im passenden Abschnitt, sonst abseits der Wandnetze dort, wo das Gelaende dem Wert am naechsten kommt
                            setze(f,dict(sek_(f),baustein=None) if int(sek_(f).get(sp_) or 0)!=w_ else sek_(f),w_ if sp_=='fels' else int(F['fels'][f]),w_ if sp_=='eis' else int(F['eis'][f]))
                r['_wert']=max([int(F['fels'][f]) for f in ket_]+[0]);r['_werteis']=max([int(F['eis'][f]) for f in ket_]+[0])
            for D,r,ket,lin,net,sek,tk,tl in alle:      # erst jetzt stehen die Werte fest: leichtere Routen auf denselben Feldern kommen spaeter dran
                ket_=[f for f,m_ in zip(ket,r['_abm']) if not m_];r['_wert']=max([int(F['fels'][f]) for f in ket_]+[0]);r['_werteis']=max([int(F['eis'][f]) for f in ket_]+[0])
            for D,r,ket,lin,net,sek,tk,tl in alle:      # ein Weg, der im Modell durchgehend Gehgelände ist und in der Recherche I heißt, hat den Wert des Geländes (0), er ist von nichts verdeckt
                ket_=[f for f,m_ in zip(ket,r['_abm']) if not m_]
                if ket_ and not any(F['art'][f]==2 for f in ket_) and int(r.get('wert_fels') or 0)<=1 and int(r.get('wert_eis') or 0)<=1 and (r['_wert'],r['_werteis'])!=(int(r.get('wert_fels') or 0),int(r.get('wert_eis') or 0)):
                    r['offen']=(r.get('offen') or '')+' Im Modell durchgehend Gehgelände, der Wert ist deshalb der des Geländes (%d statt %s).'%(r['_wert'],r.get('wert_fels') or 0);r['wert_fels']=r['_wert'];r['wert_eis']=r['_werteis']
            s.routen_warn=[(r['name'],int(r.get('wert_fels') or 0),r['_wert'],int(r.get('wert_eis') or 0),r['_werteis']) for D,r,ket,lin,net,sek,tk,tl in alle if (int(r.get('wert_fels') or 0) and r['_wert']!=int(r.get('wert_fels') or 0)) or (int(r.get('wert_eis') or 0) and r['_werteis']!=int(r.get('wert_eis') or 0))]
            weg=[q for q in alle if q[1]['_wert']<int(q[1].get('wert_fels') or 0) or q[1]['_werteis']<int(q[1].get('wert_eis') or 0)]
            if not weg or runde==59:break
            weg.sort(key=guete,reverse=True)
            for q in weg:      # die schlechter belegten weichen zuerst aus. Liegen zwei aufeinander, reicht es oft, wenn eine geht
                if any(set(q[2])&set(o[2]) for o in weg if o is not q and guete(o)>guete(q) and any(o is x_ for x_ in weg[:4])) and runde<8:continue
                tr=max(((len(set(q[2])&set(o[2]))/len(set(q[2])),o[1]['name']) for o in alle if o is not q),default=(0,''))
                ausweichen(q,'liegt zu %d %% auf „%s“, die schwerste Stelle (%s im Fels, %s im Eis) hat dort keinen Platz'%(round(100*tr[0]),tr[1],q[1].get('wert_fels') or 0,q[1].get('wert_eis') or 0))
            gleiche()
            for k_ in F:F[k_][:]=sicher[k_]
        # Ausgabe
        for D,r,ket,lin,net,sek,tk,tl in alle:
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
            jn=[]
            for j_,a in enumerate(r['abschnitte']):
                st_=[l for l in lauf if l[0]==j_];jn+=[j_]*max(len(st_),1)
                if not st_:ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=0,felder_bis=-1,**(dict(abseilen=True,hoehe_m=int(a.get('hoehe_m') or 0)) if a.get('abseilen') and not s.einheit else {})))
                for _,m_,v_,b_ in st_:
                    if m_:
                        fu,fo=(ket[v_],ket[b_]) if F['z'][ket[v_]]<=F['z'][ket[b_]] else (ket[b_],ket[v_]);un=[round(float(F['x'][fu]),1),round(float(F['y'][fu]),1),round(float(F['zmin'][fu]),1)];ob_=[round(float(F['x'][fo]),1),round(float(F['y'][fo]),1),round(float(F['zmax'][fo]),1)]
                        ab.append(dict(name=a['name'] if a.get('abseilen') else 'Abseilstelle',von=int(un[2]),bis=int(ob_[2]),baustein='Steile Wand',fels=0,eis=0,haken=0,markant=False,felder_von=v_,felder_bis=b_,abseilen=True,hoehe_m=int(round(ob_[2]-un[2])),unten=un,oben=ob_))
                    else:ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=v_,felder_bis=b_))
            pk=[punkt(x_,y_,z_,r.get('verlauf')=='gelaende')[1] for x_,y_,z_,_ in r['_wp']];nullf=not int(r.get('wert_fels') or 0) and r['_wert']>0;nulle=not int(r.get('wert_eis') or 0) and r['_werteis']>0;extra={k_:r[k_] for k_ in ('vor_1963','jahr_genau','endet_unter_gipfel','mixed','rang_bis_1962','frei_bis_1962','linie_art') if k_ in r}
            s.routen_out.append(dict(id=r['id'],ziel=D['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=r.get('erstbegeher'),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r['_wert'] if ((r.get('verlauf')=='gelaende' and (r.get('wert_fels') or 0)<=2) or nullf) else r.get('wert_fels'),wert_eis=r['_werteis'] if ((r.get('verlauf')=='gelaende' and (r.get('wert_eis') or 0)<=2) or nulle) else r.get('wert_eis',0),stufe=r.get('stufe'),wand=w['kurz'] if w is not None else None,
                laenge_m=int(sum(math.sqrt((b[0]-a[0])**2+(b[1]-a[1])**2+(b[2]-a[2])**2) for a,b in zip(L_,L_[1:]))),hoehenmeter=int(L_[-1][2]-L_[0][2]),felder=[int(f) for f in ket],wegpunkte=[dict(name=p.get('name'),x=round(o[0],1),y=round(o[1],1),z=round(w3[2]),lat=round(s.welt(w3[0],w3[1])[0],6),lon=round(s.welt(w3[0],w3[1])[1],6),genau=p.get('genau')) for p,o,w3 in zip(r['_wpn'],pk,r['_wp']) if not p.get('zwischen')],
                abschnitte=ab,linie=L_,linie_wand=lw,quellen=r.get('quellen',[]),offen=r.get('offen','')+('' if (r['_wert']==(r.get('wert_fels') or 0) or nullf) else ' Im Modell ist die schwerste Stelle %d statt %d.'%(r['_wert'],r.get('wert_fels') or 0))+('' if (r['_werteis']==(r.get('wert_eis') or 0) or nulle) else ' Im Modell ist die schwerste Stelle im Eis %d statt %d.'%(r['_werteis'],r.get('wert_eis') or 0))+(' %d von %d Wegpunkten lagen nicht auf ihrer Höhe und sind an die nächste Stelle mit dieser Höhe verschoben%s.'%(r['_korr'],len(r['wegpunkte']),', %d davon fielen weg, weil es die Höhe im Umkreis von 600 m nicht gibt'%r['_wpweg'] if r['_wpweg'] else '') if r['_korr'] else '')+(' Die Linie führt über Fels bis %d, die Recherche nennt dafür keinen Wert.'%r['_wert'] if nullf else '')+(' Die Linie führt über Firn oder Eis bis %d, die Recherche nennt dafür keinen Wert.'%r['_werteis'] if nulle else '')+r.get('_hinweis',''),**extra))
            if s.einheit:s.routen_out[-1]['_t']=r['_t'];s.routen_out[-1]['_j']=jn
        kopf=lambda D,r:dict(id=r['id'],ziel=D['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=r.get('erstbegeher'),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r.get('wert_fels'),wert_eis=r.get('wert_eis',0),stufe=r.get('stufe'),quellen=r.get('quellen',[]),offen=r.get('offen',''),**{k_:r[k_] for k_ in ('vor_1963','jahr_genau','endet_unter_gipfel','mixed','rang_bis_1962','frei_bis_1962','linie_art') if k_ in r})
        for D,r,f_ in folgen:      # leichtester Weg oder ueblicher Abstieg: nur der Verweis auf die Route, der er folgt (P336)
            if s.einheit and not eigen(*s.lokal(r['wegpunkte'][-1]['lat'],r['wegpunkte'][-1]['lon'])):continue
            e=kopf(D,r);e.update(folgt=f_,wand=None,laenge_m=0,hoehenmeter=0,felder=[],wegpunkte=[],abschnitte=[],linie=[],linie_wand=[]);s.routen_out.append(e)
        # Orte der Recherche ohne Handwand
        gn={g_.get('id') for g_ in s.K.get('gipfel',[])}
        for D in s.recherche_alle():
            if D.get('ziel') in hand:continue
            for o in D.get('orte',[]):
                if o['art']=='gipfel' and (D.get('ziel') in gn or any(q['art']=='gipfel' and q['name']==o['name'] for q in s.orte)):continue
                x,y=s.lokal(o['lat'],o['lon'])
                if not(0<=int(round(y/res))<s.ny and 0<=int(round(x/res))<s.nx) or s.aus[int(round(y/res)),int(round(x/res))]:continue
                if any(q['name']==o['name'] for q in s.orte):continue      # derselbe Ort steht in mehreren Dateien
                f,p_,_=punkt(x,y,float(o['z']),o['art'] not in ('scharte','lager','markant'))
                if isinstance(o.get('lager'),(int,float)):F['lager'][f]=int(o['lager']);F['h_lager'][f]=1      # steht dort ein Name, ist es der Schluessel der Unterkunft, kein Wert fuer das Feld
                e=dict(art=o['art'],name=o['name'],x=round(p_[0],1),y=round(p_[1],1),z=o['z'],feld=f,hoehe_echt=o['z'],hoehe_modell=round(float(F['z'][f])),baujahr=o.get('baujahr'),lager=o.get('lager') if isinstance(o.get('lager'),(int,float)) else None,unterkunft=o.get('lager') if isinstance(o.get('lager'),str) else None,quelle=o.get('quelle'),herkunft='belegt' if o.get('genau')=='belegt' else 'geschätzt')
                if o.get('dienst'):e['dienst']=o['dienst']
                s.orte.append(e)
        print('Routen über Felder',len(alle),'verschoben',s.verschoben,'aus der Karte',s.raus,'Umwege um Wanderwege',getattr(s,'umwege',0),'Gehfelder zu Kletterfeldern',s.geh_zu_klettern,'Orte',len(s.orte),'schwerste Stelle passt nicht',s.routen_warn,flush=True)
    # ---------- kein Gipfel zu leicht ----------
    def gipfel_sperren(s):
        """waende_sperren prüft jede Wand für sich. An einer Nadel führt der leichteste Weg aber über Scharten, Absätze und Stücke verschiedener Routen, der Cerro Torre ging so mit einer 5.
        Deshalb hier dasselbe für jeden Zielgipfel: kein Weg vom Fuß zum Gipfel ist leichter als seine leichteste echte Route. Gesucht wird das kleinste Band von Feldern rund um den Gipfel,
        das alle leichteren Wege trennt. Felder auf echten Routen kommen nur dazu, wenn jede Route darauf mindestens so schwer ist"""
        from scipy.sparse import coo_matrix
        from scipy.sparse.csgraph import maximum_flow,breadth_first_order
        F=s.F;n=s.nf;P=np.asarray(s.P);W=lambda:np.maximum(F['fels'],F['eis']).astype(int);mf=np.full(n,99);me=np.full(n,99);INF=10**6
        for r in s.routen_out:
            ab=np.zeros(len(r['felder']),bool)
            for a_ in r['abschnitte']:
                if a_.get('abseilen') and a_['felder_bis']>=a_['felder_von']:ab[a_['felder_von']:a_['felder_bis']+1]=True
            k=np.array(r['felder'],int)[~ab] if len(r['felder']) else np.zeros(0,int);mf[k]=np.minimum(mf[k],int(r.get('wert_fels') or 0));me[k]=np.minimum(me[k],int(r.get('wert_eis') or 0))
        route=F['routen']>0;fest_=np.zeros(n,bool)
        for o in s.orte:
            if o['art']!='gipfel':fest_[int(o['feld'])]=True
        s.gipfel_werte=[]
        auftrag=[(D,None) for D in s.recherche_alle()]
        while auftrag:
            D,soll_=auftrag.pop(0);gp=next((o for o in s.orte if o['art']=='gipfel' and any(g_['name']==o['name'] and g_.get('id')==D['ziel'] for g_ in s.K['gipfel'])),None)
            if gp is None:continue
            L_=[r for r in D['routen'] if r.get('art')!='ATTEMPT' and not str(r['name']).startswith('Üblicher Abstieg') and not r.get('endet_unter_gipfel') and abs(float(r['wegpunkte'][-1]['z'])-D['hoehe'])<=15 and (r.get('wert_fels') or r.get('wert_eis'))]
            if not L_:continue
            L_+=[r for r in D['routen'] if str(r['name']).startswith(('Leichtester Weg','Leichteste Route'))];soll=min(max(int(r.get('wert_fels') or 0),int(r.get('wert_eis') or 0)) for r in L_) if soll_ is None else soll_;zi=int(gp['feld'])
            if soll_ is None and F['steil'][zi]<45 and F['fels'][zi]>soll>0 and F['fels'][zi]>=F['eis'][zi]:F['fels'][zi]=soll      # das flache Gipfelfeld ist nicht schwerer als die leichteste Route hinauf
            w=W();nah=np.hypot(F['x']-gp['x'],F['y']-gp['y'])<1500;frei=(w<soll)&nah;frei[zi]=True;gx,gy=gp['x'],gp['y']
            st=F['steil'].astype(int);eis_=F['fels']==0;c=np.full(n,INF)
            k_=~route&(F['art']==2)&(st>=70);c[k_]=np.where(eis_[k_],25,10)      # abseits der Routen: glatter Fels ab 70 Grad
            g5=np.array([int(wert_fels(np.array([float(v)]),np.array([5]))[0]) for v in range(91)])[np.clip(st,0,90)];k_=~route&(F['art']==2)&(st<70)&(st>=50)&(g5>=soll);c[k_]=np.where(eis_[k_],30,12)
            hoch=np.maximum(soll-w,0);k_=route&(((F['fels']>0)&(mf>=soll)&(st>=48))|((F['fels']==0)&(F['eis']>0)&(me>=soll)&(st>=48)));c[k_]=14+4*hoch[k_]
            k_=route&(F['fels']==0)&(F['eis']>0)&(me<soll)&(mf>=soll)&(st>=55);c[k_]=26+4*hoch[k_]      # Eis auf einer Felsroute wird kombiniertes Gelände
            c[(F['z']<gp['z']-1100)|fest_]=INF;c[zi]=INF;k_=c<INF;c[k_]+=(4*np.clip(np.hypot(F['x']-gx,F['y']-gy)[k_]/400.,0,2)).astype(int)
            quelle=frei&(np.hypot(F['x']-gx,F['y']-gy)>1200)
            if s.einheit:quelle|=frei&s._randfeld()
            ids=np.flatnonzero(frei);nr_=np.full(n,-1);nr_[ids]=np.arange(len(ids));m=len(ids);e=P[frei[P[:,0]]&frei[P[:,1]]];a_,b_=nr_[e[:,0]],nr_[e[:,1]];S_,T_=2*m,2*m+1;q=nr_[np.flatnonzero(quelle)]
            i_=np.r_[2*np.arange(m),2*a_+1,2*b_+1,np.full(len(q),S_),[2*nr_[zi]+1]];j_=np.r_[2*np.arange(m)+1,2*b_,2*a_,2*q,[T_]];v_=np.r_[c[ids],np.full(2*len(a_)+len(q)+1,INF)].astype(np.int32);v_[nr_[zi]]=INF
            G=coo_matrix((v_,(i_,j_)),shape=(2*m+2,2*m+2)).tocsr();fl=maximum_flow(G,S_,T_)
            if fl.flow_value==0:s.gipfel_werte.append((gp['name'],soll,0,'passt'));continue
            if fl.flow_value>=INF:
                s.gipfel_werte.append((gp['name'],soll,-1,'geht nicht'))
                if soll>3:auftrag.insert(0,(D,soll-1))      # liegt eine leichtere Route so im Weg, dass sich die Berge nicht ganz schützen lassen, dann so weit wie möglich
                if os.environ.get('MM_DBG'):      # der Weg, der sich nicht sperren lässt
                    nb={}
                    for x_,y_ in e.tolist():
                        if c[x_]>=INF and c[y_]>=INF:nb.setdefault(x_,[]).append(y_);nb.setdefault(y_,[]).append(x_)
                    vor={zi:None};fr=[zi];zl=None
                    for x_ in fr:
                        if quelle[x_]:zl=x_;break
                        for y_ in nb.get(x_,()):
                            if y_ not in vor:vor[y_]=x_;fr.append(y_)
                    while zl is not None:print('   ',gp['name'],zl,'z %d st %d fels %d eis %d art %d boden %d route %d mf %d me %d ort %d grat %d'%(F['z'][zl],st[zl],F['fels'][zl],F['eis'][zl],F['art'][zl],F['boden'][zl],F['routen'][zl],mf[zl],me[zl],fest_[zl],F['grat'][zl]),[r['name'][:22] for r in s.routen_out if zl in r['felder']][:4]);zl=vor[zl]
                continue
            R=(G-fl.flow).tocsr();R.data=np.maximum(R.data,0);R.eliminate_zeros();da=np.zeros(2*m+2,bool);da[breadth_first_order(R,S_,return_predecessors=False)]=True;band=ids[da[2*np.arange(m)]&~da[2*np.arange(m)+1]]
            for f in band.tolist():
                b=int(F['baustein'][f]);t_=int(st[f])
                if route[f]:
                    if F['fels'][f]==0 and me[f]>=soll:F['eis'][f]=soll;F['baustein'][f]=b if b in (7,8,9) else 8;continue
                    if F['fels'][f]==0:F['boden'][f]=0;F['baustein'][f]=19 if F['eis'][f]>0 else 16;F['anteil_eis'][f]=50 if F['eis'][f]>0 else 0;F['h_griffe'][f]=3
                    F['fels'][f]=soll;F['griffe'][f]=max(int(F['griffe'][f]),4 if t_<75 else 3)
                else:
                    g_=5 if t_>=70 else next(g for g in (3,4,5) if int(wert_fels(np.array([float(t_)]),np.array([g]))[0])>=soll);F['griffe'][f]=g_;F['fels'][f]=int(wert_fels(np.array([float(t_)]),np.array([g_]))[0]);F['eis'][f]=0;F['anteil_eis'][f]=0;F['boden'][f]=0;F['h_griffe'][f]=3;F['h_fels'][f]=2
                b=int(F['baustein'][f])
                if (b in (10,4,5,6,8,9,3) and F['fels'][f]>0) or (b in (13,15) and not route[f]):F['baustein'][f]=16 if t_>=60 else 12
                F['haken'][f]=0 if F['fels'][f]<6 else 4 if (F['griffe'][f]==5 and t_>=70 and not route[f]) else max(1,min(int(F['haken'][f]) or 2,2 if int(F['baustein'][f]) in (13,15) else 3))
            s.gipfel_werte.append((gp['name'],soll,len(band),'davon auf Routen %d'%int(route[band].sum())))
        print('Gipfel gesperrt (Name, Vergleichswert, Felder)',s.gipfel_werte,flush=True)
    def _randfeld(s):
        """Felder am Rand der Einheit: von dort könnte ein Weg aus der Nachbareinheit kommen"""
        q=np.zeros(s.nf,bool);r=cv2.dilate(s.aus.astype('u1'),np.ones((3,3),'u1'))>0;r&=~s.aus;l=np.where(s.maske,s.masken_feld,s.lab)[r];l=l[(l>=0)&(l<s.nf)];q[l]=True;return q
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
        F=s.F;P=s.P;kfg=s.K.get('leichteste_frei',{});kfn=s.K.get('leichteste_frei_netz',{});kgr=s.K.get('leichteste_frei_grund',{});routen=[np.array(r['felder']) for r in s.routen_out if r.get('art')!='ATTEMPT'];UN=10**6;s.sperren=dict(waende=0,felder=0,tore=0,offen=[])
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
        teile=[(wi,w,np.arange(w['off'],w['off']+w['n']),None) for wi,w in enumerate(s.W)]
        for t_ in s.K.get('wand_teile',[]):      # ein Teil einer großen Wand mit eigenem Vergleichswert (Konfig, mit Grund): Umriss von vorn aus Metern nach rechts und Höhe, fuss_z und oben_z begrenzen Ein- und Ausstieg
            from matplotlib.path import Path
            x0,y0=s.lokal(*t_['mitte']);az=math.radians(t_['blick_grad']);u_=(F['x']-x0)*math.cos(az)+(F['y']-y0)*math.sin(az);drin=Path(t_['umriss']).contains_points(np.stack([u_,F['z']],1))&(F['wand']>0)&(np.hypot(F['x']-x0,F['y']-y0)<t_['umkreis'])
            for wi,w in enumerate(s.W):
                q_=np.flatnonzero(drin&(F['wand']==wi+1))
                if len(q_)>20:teile.append((wi,w,q_,dict(t_,u=u_)))
        for wi,w,m,teil in teile:
            off,nn=w['off'],len(m)
            if not nn:continue
            z0,z1=float(F['zmin'][m].min()),float(F['zmax'][m].max());H=z1-z0
            if H<150:continue
            Wg=np.maximum(F['fels'],F['eis']).astype(int);name=s.wandname(w)
            kn='e%02d%s'%(s.einheit,w['kurz']) if s.einheit else ''
            if teil:soll=int(teil['wert']);name=teil['name']
            elif kn in kfn:soll=int(kfn[kn])      # Wert einer echten Route durch diese Wand (stueck.py wandwerte)
            elif name in kfg and not kgr.get(name,'').endswith('stueck.py wandwerte)'):soll=int(kfg[name])
            else:
                r=[int(Wg[q].max()) for q in routen if len(q) and (F['wand'][q]==wi+1).mean()>.5 and F['zmax'][q[F['wand'][q]==wi+1]].max()>z1-.12*H]      # nur Routen, die oben ankommen
                if r:soll=min(r)
                else:
                    st_=np.average(F['steil'][m],weights=np.maximum(F['flaeche'][m],1));soll=8 if st_>=80 else 7 if st_>=75 else 6 if st_>=70 else 5
            lo_=np.full(s.nf,-1);lo_[m]=np.arange(nn);pp=lo_[PA];pp=pp[(pp>=0).all(1)];nb=[[] for _ in range(nn)]
            for a,b in pp.tolist():nb[a].append(b);nb[b].append(a)
            start=F['zmin'][m]<z0+.15*H;ziel=F['zmax'][m]>z1-.12*H
            if teil:      # Einstieg am Fuß, Ausstieg überall dort, wo am oberen Rand ein Feld daneben liegt
                aus_=np.zeros(nn,bool);a_,b_=lo_[P[:,0]],lo_[P[:,1]];aus_[a_[(a_>=0)&(b_<0)]]=True;aus_[b_[(b_>=0)&(a_<0)]]=True;start=aus_&(F['zmin'][m]<teil['fuss_z']);ziel=aus_&(F['z'][m]>teil['oben_z'])&~start
            Wm=Wg[m].copy()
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
                W2=np.where(kann,99,Wm);s.sperren['offen'].append((name,soll,'geht nicht zu sperren',int(engpass(W2,nb,start,ziel))));continue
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
                j=int(m[i]);F['griffe'][j]=g;F['fels'][j]=stufen[i,g-1];F['haken'][j]=0 if F['fels'][j]<6 else (1,1,2,3,4)[g-1]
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
    def rest_aufloesen(s,runden=14):
        """Letzter Schritt der Form. Felder im Gelaende, die nach allen Runden noch zu schmal, zu lang oder zu hoch sind, werden Punkt fuer Punkt an die Felder daneben gegeben.
        Ein Punkt kommt zu dem Nachbarfeld, an das er am staerksten grenzt und das mit ihm zusammen unter der groessten Hoehe bleibt. Wasser kommt nur zu Wasser, Weg nur zu Weg,
        Grate und die Orte der Recherche bleiben, wie sie sind. Was so nicht unterkommt, bleibt stehen und faellt in der Pruefung auf."""
        res=s.res;xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);area=(res*res/np.maximum(s.n[2],.05)).astype('f4');lab=s.lab;lab[s.maske]=-1;etwas=False
        for runde in range(runden):
            n=s.n0;g=lab>=0;l=lab[g];S,lo,hi=form.summen(l,xx[g],yy[g],s.z[g],area[g],n);lo,hi=form.spanne(l,s.zlo[g],s.zhi[g],n);F=s.F;frei=(F['grat'][:n]==1)|(F['art'][:n]==3)|(F['art'][:n]==0);freih=F['art'][:n]==3
            ort=[o['feld'] for o in s.orte if o['art']!='gipfel' and o['feld']<n];frei[ort]=True;freih[ort]=True;M_=form.masse(S,lo,hi);eng,hoch=form.verstoss(M_,frei,freih);eng|=(M_['N']>0)&~frei&((M_['W']<form.BREIT+.8)|(M_['L']/M_['W']>form.LANG-.35));fest=(F['grat'][:n]==1);fest[ort]=True;nurort=np.zeros(n,bool);nurort[ort]=True
            weg=(eng|hoch)&~fest
            if not weg.any():break
            # breit genug, aber zu lang (ein Streifen Land zwischen See und Weg): der Laenge nach in gleich lange Stuecke teilen, abgeben wuerde den Nachbarn nur selbst zu lang machen
            lang=weg&~hoch&(M_['W']>=form.BREIT+3)&(runde<runden-4);neu_nr=n;geteilt=0      # in den letzten Runden wird nicht mehr geteilt, nur noch abgegeben
            for f in np.flatnonzero(lang):
                ii,jj=np.nonzero(lab==f);k=int(math.ceil(M_['L'][f]/(1.4*M_['W'][f])))      # kurze Stuecke: kommt spaeter der Rest eines Nachbarstuecks dazu, bleibt es unter dem Dreifachen der Breite
                if k<2 or len(ii)<2*k:continue
                tt=(xx[ii,jj]-M_['m'][f,0])*M_['ax'][f,0]+(yy[ii,jj]-M_['m'][f,1])*M_['ax'][f,1]+(s.z[ii,jj]-M_['m'][f,2])*M_['ax'][f,2];b_=np.minimum((k*(tt-tt.min())/max(float(np.ptp(tt)),1e-6)).astype(int),k-1)
                lab[ii[b_>0],jj[b_>0]]=neu_nr+b_[b_>0]-1;neu_nr+=k-1;weg[f]=False;geteilt+=1
            kl=np.where(F['art'][:n]==3,1,np.where(F['art'][:n]==0,2,0));ganz=0
            if runde>=runden-5:      # zum Schluss: ein Rest kommt als Ganzes zu einem Nachbarn, wenn das neue Feld alle Regeln einhaelt. Das dreht sich nicht mehr im Kreis
                for f in np.flatnonzero(weg):
                    m_=lab==f;ii,jj=np.nonzero(m_)
                    if not len(ii):continue
                    sl=(slice(max(ii.min()-1,0),ii.max()+2),slice(max(jj.min()-1,0),jj.max()+2));mm_=m_[sl];rd=cv2.dilate(mm_.astype('u1'),cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3))).astype(bool)&~mm_;u_,c_=np.unique(lab[sl][rd],return_counts=True);best=None
                    for q,cq in zip(u_.tolist(),c_.tolist()):
                        if q<0 or q>=n or weg[q] or nurort[q] or kl[q]==1 or kl[f]==1:continue
                        Mz=form.masse((S[f]+S[q])[None,:],np.minimum(lo[f],lo[q])[None],np.maximum(hi[f],hi[q])[None]);gut=(fest[q] or kl[q]==2 or (Mz['W'][0]>=form.BREIT+.8 and Mz['L'][0]/Mz['W'][0]<=form.LANG-.15)) and Mz['H'][0]<=form.HOCH-1
                        if gut and (best is None or cq>best[1]):best=(q,cq)
                    if best:q=best[0];lab[m_]=q;S[q]=S[q]+S[f];lo[q]=min(lo[q],lo[f]);hi[q]=max(hi[q],hi[f]);weg[f]=False;ganz+=1
            offen=[tuple(p) for p in np.argwhere(g&(lab<n)&weg[np.clip(lab,0,n-1)])];alt={p:int(lab[p]) for p in offen};zahl=0
            for lauf in range(60):
                rest=[]
                for (i,j) in offen:
                    c={};k0=kl[alt[(i,j)]]
                    for di,dj in ((1,0),(-1,0),(0,1),(0,-1)):      # nur ueber eine Kante, ueber Eck haengt ein Punkt nicht am Feld
                        a,b=i+di,j+dj
                        if not(0<=a<s.ny and 0<=b<s.nx):continue
                        q=int(lab[a,b])
                        if q<0 or q>=n or weg[q] or (fest[q] and (runde<3 or nurort[q])) or (kl[q]!=k0 and not (runde>=3 and k0==0 and kl[q]==2)) or max(hi[q],s.zhi[i,j])-min(lo[q],s.zlo[i,j])>form.HOCH-1:continue      # ab der vierten Runde darf ein Rest Land auch zu einem Weg daneben
                        c[q]=c.get(q,0)+(10 if (kl[q]==2 or fest[q]) else 1) if runde<runden-5 else float(S[q,0])*(1e6 if (kl[q]==2 or fest[q]) else 1)      # zum Schluss an das groesste Feld daneben: ein grosses Feld bleibt mit ein paar Punkten mehr in Form, ein kleines nicht      # ab der vierten Runde zuerst zu einem Weg oder Grat daneben, die sind von der Breite ausgenommen
                    if c:
                        q=max(c,key=c.get);lab[i,j]=q;hi[q]=max(hi[q],s.zhi[i,j]);lo[q]=min(lo[q],s.zlo[i,j]);zahl+=1
                    else:rest.append((i,j))
                if len(rest)==len(offen):break
                offen=rest
            if os.environ.get('MM_DBG'):
                for (i,j) in offen[:6]:print('   nicht untergekommen',i,j,'Feld',alt[(i,j)],'Klasse',kl[alt[(i,j)]],'zlo zhi',s.zlo[i,j],s.zhi[i,j],[(int(lab[i+di,j+dj]),bool(s.maske[i+di,j+dj]),bool(s.aus[i+di,j+dj]),(bool(weg[lab[i+di,j+dj]]),bool(fest[lab[i+di,j+dj]]),int(kl[lab[i+di,j+dj]]),float(lo[lab[i+di,j+dj]]),float(hi[lab[i+di,j+dj]])) if 0<=lab[i+di,j+dj]<n else None) for di,dj in ((1,0),(-1,0),(0,1),(0,-1))],flush=True)
            for (i,j) in offen:      # haengt ein Rest nur an einem Wandnetz, gehoert er dazu (wie die Streifen am Rand der Netze)
                if any(0<=i+di<s.ny and 0<=j+dj<s.nx and s.maske[i+di,j+dj] and not s.aus[i+di,j+dj] for di in (-2,-1,0,1,2) for dj in (-2,-1,0,1,2)):s.maske[i,j]=True;s.maske_bild[i,j]=max(s.maske_bild[i,j],160);lab[i,j]=-1;zahl+=1
            print('Form, letzte Reste: Felder',int(weg.sum()),'(zu schmal oder zu lang',int((eng&~fest).sum()),', zu hoch',int((hoch&~fest).sum()),'), der Länge nach geteilt',geteilt,', als Ganzes zum Nachbarn',ganz,', Punkte abgegeben',zahl,'nicht untergekommen',len(offen),flush=True)
            if not zahl and not geteilt and not ganz:break
            etwas=True;s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
        n=s.n0;g=lab>=0;l=lab[g];S,lo,hi=form.summen(l,xx[g],yy[g],s.z[g],area[g],n);lo,hi=form.spanne(l,s.zlo[g],s.zhi[g],n);F=s.F;frei=(F['grat'][:n]==1)|(F['art'][:n]==3)|(F['art'][:n]==0);freih=F['art'][:n]==3
        ort=[o['feld'] for o in s.orte if o['art']!='gipfel' and o['feld']<n];frei[ort]=True;freih[ort]=True;eng,hoch=form.verstoss(form.masse(S,lo,hi),frei,freih)
        nass=0      # ein Rest Land, der fast ganz im Wasser liegt (Sandbank, Damm, Uferstreifen an der Grenze) und flach ist, zaehlt zum Wasser
        for f in np.flatnonzero(eng&~hoch):
            m_=lab==f;ii,jj=np.nonzero(m_)
            if not len(ii) or F['steil'][f]>45 or f in ort:continue
            sl=(slice(max(ii.min()-1,0),ii.max()+2),slice(max(jj.min()-1,0),jj.max()+2));mm_=m_[sl];rd=cv2.dilate(mm_.astype('u1'),cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3))).astype(bool)&~mm_
            if rd.any() and float(((s.boden[sl][rd]==7)|s.aus[sl][rd]).mean())>=.6 and (s.boden[sl][rd]==7).any():
                wq=lab[sl][rd&(s.boden[sl]==7)];wq=wq[wq>=0]
                if len(wq):s.boden[m_]=7;lab[m_]=int(np.bincount(wq).argmax());nass+=1
        if nass:
            print('Form, Reste Land im Wasser zu Wasser gemacht:',nass,flush=True);etwas=True;s.nummern();s.maskenfelder();s.statistik();s.nachbarn()
        lab=s.lab;n=s.n0;g=lab>=0;l=lab[g];S,lo,hi=form.summen(l,xx[g],yy[g],s.z[g],area[g],n);lo,hi=form.spanne(l,s.zlo[g],s.zhi[g],n);F=s.F;frei=(F['grat'][:n]==1)|(F['art'][:n]==3)|(F['art'][:n]==0);freih=F['art'][:n]==3
        ort=[o['feld'] for o in s.orte if o['art']!='gipfel' and o['feld']<n];frei[ort]=True;freih[ort]=True;eng,hoch=form.verstoss(form.masse(S,lo,hi),frei,freih);print('Form am Ende: zu schmal oder zu lang',int(eng.sum()),'zu hoch',int(hoch.sum()),flush=True)
        if os.environ.get('MM_DBG'):
            M_=form.masse(S,lo,hi)
            for f in np.flatnonzero(eng|hoch)[:4]:
                ii,jj=np.nonzero(lab==f);print('   Rest',f,'N',len(ii),'W %.1f L %.1f H %.0f'%(M_['W'][f],M_['L'][f],M_['H'][f]),'art',F['art'][f],'boden',F['boden'][f],'Zeilen',ii.min(),ii.max(),'Spalten',jj.min(),jj.max(),flush=True)
                for r in range(ii.min()-2,ii.max()+3,max(1,(ii.max()-ii.min())//40)):print('   '+''.join('#' if lab[r,q]==f else ('x' if s.aus[r,q] else ('M' if s.maske[r,q] else ('~' if s.boden[r,q]==7 else ('w' if s.boden[r,q]==8 else '.')))) for q in range(max(jj.min()-3,0),min(jj.max()+4,s.nx),max(1,(jj.max()-jj.min())//110))),flush=True)
        return etwas
    def form_retten(s):
        """Schlussschritt der Form (Schritt 4c), nach rest_aufloesen: was nach dem Mass der Pruefung noch zu schmal, zu lang oder zu hoch ist, kommt mit einem Nachbarn zusammen,
        und beide zusammen werden so geteilt, dass jedes Stueck die Regeln haelt (form.retten). Gelaende und selbst gefundene Wandnetze, Wasser, Wege, Grate und Orte bleiben"""
        res=s.res;xx,yy=np.meshgrid(np.arange(s.nx,dtype='f4')*res,np.arange(s.ny,dtype='f4')*res);area=(res*res*np.sqrt(1+(s.n[0]/np.maximum(s.n[2],.05))**2+(s.n[1]/np.maximum(s.n[2],.05))**2)).astype('f4');F=s.F;n=s.n0
        s.lab[s.maske]=-1;ort=[o['feld'] for o in s.orte if o['art']!='gipfel'];o_=np.zeros(s.nf,bool);o_[[f for f in ort if f<s.nf]]=True
        frei=(F['grat']==1)|(F['art']==3)|(F['art']==0)|o_;freih=(F['art']==3)|o_;ge,off=form.retten(s.lab,xx,yy,s.z,s.zlo,s.zhi,area,n,frei[:n],freih[:n])
        # was an der Grenze der Einheit haengt und hier nicht passt, meldet stueck.py weiter: der Zipfel kommt zur Einheit daneben
        am=cv2.dilate(s.aus.astype('u1'),cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3)))>0;s.grenzreste=[(p[0]+s.fen[0],p[1]+s.fen[2]) for p in off if am[p].any()] if s.aus.any() else [];off=len(off)
        for w in s.W:
            if not w['W'].get('selbst'):continue
            a,e=w['off'],w['off']+w['n'];X,Y=np.nan_to_num(w['X']),np.nan_to_num(w['Y']);g_,o2=form.retten(w['lab'],X,Y,w['Z'].astype('f4'),(w['Z']-w['dh']/2).astype('f4'),(w['Z']+w['dh']/2).astype('f4'),form.wandflaeche(w['X'],w['Y'],w['g'],w['ds'],w['dh']),w['n'],frei[a:e],freih[a:e]);ge+=g_;off+=len(o2)
        print('Form gerettet: Felder',ge,'ohne Loesung',off,flush=True);return ge>0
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
        ids=np.where(s.maske,s.masken_feld,s.lab);rand=np.zeros(s.nf,bool);q_=np.unique(np.r_[ids[0],ids[-1],ids[:,0],ids[:,-1]]);rand[q_[q_>=0]]=True
        if s.aus.any():      # am Rand der Einheit geht es im Nachbarn weiter, dort ist nichts umschlossen
            q_=np.unique(ids[cv2.dilate(s.aus.astype('u1'),cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3))).astype(bool)&~s.aus]);rand[q_[q_>=0]]=True      # nur ueber eine Kante, wie die Nachbarn zaehlen: ueber Eck entsteht kein Nachbarpaar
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
    def nordgestein(s):
        """Raster: True noerdlich der Gesteinslinie aus der Konfig (dort das zweite Gestein), None ohne Linie"""
        if not hasattr(s,'_nordg'):
            Ln=s.K['gestein'].get('linie');s._nordg=None
            if Ln:
                q=sorted(s.lokal(la,lo) for la,lo in Ln['punkte']);yl=np.interp(np.arange(s.nx)*s.res,[a for a,_ in q],[b for _,b in q]);s._nordg=(np.arange(s.ny)[:,None]*s.res)<yl[None,:]
        return s._nordg
    def eis_und_gefahr(s,F,off,nn,l,gm,hol,wand=False):
        """Eis, Firn und Gletscher (Konzept, Im Eis), Gestein nach der Linie der Konfig und die Gefahren aus gefahren.py auf die Felder off bis off+nn.
        l Feld je Punkt, gm Maske der Punkte, hol(name) gibt ein Raster in der Form von gm (Gelaende oder Wandnetz)."""
        sl=slice(off,off+nn);c=np.bincount(l,minlength=nn).astype('f8');c[c==0]=1;mit=lambda a:np.bincount(l,np.asarray(a)[gm].astype('f8'),nn)/c;K=s.K;sg=K.get('schneegrenze',9999)
        stm=F['steil'][sl].astype('f4');stl=F['steil_leicht'][sl].astype('f4');zf=F['z'][sl];bo=F['boden'][sl];art=F['art'][sl];fe=F['fels'][sl];ei=F['eis'][sl];gr=F['griffe'][sl];hk=F['haken'][sl];bs=F['baustein'][sl];an=F['anteil_eis'][sl];grat=F['grat'][sl]==1
        ng=hol('nordgestein')
        if ng is not None:
            nord=mit(ng)>.5;F['gestein'][sl]=nord;F['fest'][sl]=np.where(nord,K['gestein']['linie'].get('nord_fest',2),K['gestein'].get('fest',1));F['h_gestein'][sl]=3
        gl=mit(hol('eis'))>.5;F['gletscher'][sl]=gl;ew=np.select([stm<=30,stm<=40,stm<=50,stm<=60,stm<=75,stm<=82],[1,2,3,4,5,6],7).astype('u1')      # Eis nach der Steilheit
        if wand:bo[gl]=np.where(zf[gl]<sg,5,4)      # haengendes Eis in einer Wand
        eisb=((bo==4)|(bo==5))&(art!=3)&(art!=0);geh=eisb&(stl<30)&(stm<=40)&(not wand);kle=eisb&~geh
        art[geh]=1;art[kle]=2;fe[eisb]=0;gr[eisb]=0;hk[eisb]=0;ei[kle]=ew[kle];ei[geh]=0;an[eisb]=100;F['h_eis'][sl]=3
        bs[eisb]=np.select([grat[eisb],kle[eisb]&(stm[eisb]>=50),gl[eisb]&geh[eisb]],[5,6,1],4)
        if hol('pilz') is not None:pz=(mit(hol('pilz'))>.5)&(art==2)&eisb&(stm>=45);bs[pz]=9      # Raueis und Eispilze auf den Gipfeln und oben an der Westseite des Cerro Torre
        # vereister Fels: hoch oben auf der Nordseite und ganz oben ueberall, solange es nicht zu steil ist
        ri=F['richtung'][sl].astype('f4')*2;nordseite=(ri<=70)|(ri>=290);mix=(art==2)&~eisb&(fe>0)&(stm<70)&(((zf>sg+100)&nordseite)|(zf>sg+600))
        mix&=~grat      # ein Felsgrat bleibt Fels, der Wind raeumt ihn frei
        ei[mix]=np.maximum(ew[mix],2);an[mix]=40;bs[mix]=19
        G=s.gf
        if 'spalten' in G:
            q=hol('spalten');sp=np.array([mit(q==i) for i in range(4)]).argmax(0).astype('u1');sp[~gl]=0;r_=hol('spalten_richtung');a=np.radians(r_.astype('f4')*2);ok=(r_<180);c2=mit(np.cos(a)*ok);s2=mit(np.sin(a)*ok)
            F['spalten'][sl]=sp;F['spalten_richtung'][sl]=np.where(sp>0,np.round((np.degrees(np.arctan2(s2,c2))%360)/2)%180,255);rk=(mit(hol('randkluft'))>.3)&gl;F['randkluft'][sl]=rk;F['h_spalten'][sl]=np.where(mit(hol('spalten_quelle')==1)>.5,0,3)
            bs[gl&eisb&((sp==3)|((sp==2)&(stm>25)))]=2;bs[rk&eisb]=3;lg=F['lager'][sl];m_=(sp>=2)|rk;lg[m_]=np.minimum(lg[m_],1)
        if 'law_1' in G:
            for q in range(1,5):F['law_%d'%q][sl]=np.minimum(np.round(mit(hol('law_%d'%q))),65535)
            r_=hol('law_richtung');bits=np.zeros(nn,'u1')
            for b in (0,2,4,6):bits|=((mit((r_>>b)&1)>.3).astype('u1')<<b)
            F['law_richtung'][sl]=bits;lh=np.zeros(nn,np.uint32)
            if not wand:      # Hang, zu dem das Feld gehoert: die haeufigste Nummer, wenn sie mehr als die Haelfte des Felds bedeckt
                v=np.asarray(hol('law_hang'))[gm].astype(np.int64);vm=int(v.max())+1 if len(v) else 1;m_=v>0
                if m_.any():
                    u,cn=np.unique(l[m_].astype(np.int64)*vm+v[m_],return_counts=True);fl=u//vm;zz=u%vm;o=np.lexsort((cn,fl));ix=np.flatnonzero(np.r_[fl[o][1:]!=fl[o][:-1],True]);bf,bz,bc=fl[o][ix],zz[o][ix],cn[o][ix];ok=bc>.5*c[bf];lh[bf[ok]]=bz[ok]
                lh[stm>65]=0;lh[art==3]=0;F['law_hang'][sl]=lh;F['law_wand'][sl]=(mit(hol('law_wand'))>.5)&(lh>0)
            F['gefahr_law'][sl]=lawine_stufe(lh>0,[F['law_%d'%q][sl] for q in range(1,5)],stm)
        if 'serac' in G:
            sv=mit(hol('serac'));F['serac'][sl]=sv;F['gefahr_serac'][sl]=np.select([sv>SERAC[2],sv>SERAC[1],sv>SERAC[0]],[3,2,1],0)
        if 'wechte' in G:
            w_=hol('wechte');a3=[mit(w_>=k_) for k_ in (1,2,3)];st=np.select([a3[2]>=.3,a3[1]>=.3,a3[0]>=.3],[3,2,1],0).astype('u1');st[~grat]=0;r_=hol('wechte_richtung');a=np.radians(r_.astype('f4')*2);ok=r_<180;si=mit(np.sin(a)*ok);co=mit(np.cos(a)*ok);st[(si==0)&(co==0)]=0
            F['wechte'][sl]=st;F['wechte_richtung'][sl]=np.where(st>0,np.round((np.degrees(np.arctan2(si,co))%360)/2)%180,255);F['h_wechte'][sl]=2
            for n_ in ('wechte_mittel','wechte_gross'):F[n_][sl]=np.minimum(np.round(mit(hol(n_))),255)
    def steinlast(s):
        gew=np.where((s.boden==0)&(s.steil>45),np.clip((s.steil-40)/20,.25,1.5),0).astype('f4')
        # P103: wie bruechig der Fels ist, aus dem die Steine kommen, zaehlt in vier Stufen. Gestein nach der Karte in der Konfig, in Wandnetzen auch nach den Flaechen dort
        fest=np.full(s.z.shape,s.K['gestein'].get('fest',1),'u1')
        if s.nordgestein() is not None:fest[s.nordgestein()]=s.K['gestein']['linie'].get('nord_fest',2)
        for w in s.W:
            m=w['g']&(w['gest']>0)
            if m.any():fest[np.clip(np.round(w['Y'][m]/s.res).astype(int),0,s.ny-1),np.clip(np.round(w['X'][m]/s.res).astype(int),0,s.nx-1)]=w['fest'][m]
        gew*=np.array(STEIN_FEST,'f4')[fest]*s.res*STEIN_BREIT/5000.      # R steht danach in Prozent je Stunde (Zellen mal Flaeche je Bahn, geteilt durch einen halben Hektar)
        R=np.zeros(s.z.shape,'f4');L.steinschlag(s.ny,s.nx,f32(s.z),s.res,gew,R,6,7);s.R=R
    def stein_felder(s):
        """Steinschlag je Feld neu eintragen, ohne die Felder zu aendern (stueck.py NN steine)"""
        F=s.F;gm=~s.maske;n0=s.n0
        def ein(l,v,off,nn):
            c=np.maximum(np.bincount(l,minlength=nn),1);rl=np.bincount(l,v.astype('f8'),nn)/c;F['stein'][off:off+nn]=rl;F['gefahr_stein'][off:off+nn]=np.digitize(rl,STEIN)
        ein(s.lab[gm],s.R[gm],0,n0)
        for w in s.W:
            g=w['g'];ry=np.clip(np.round(w['Y'][g]/s.res).astype(int),0,s.ny-1);rx=np.clip(np.round(w['X'][g]/s.res).astype(int),0,s.nx-1);ein(w['lab'][g],s.R[ry,rx],w['off'],w['n'])
    # ---------- Routen ----------
    def routen(s):
        s.routen_out=[];s.orte=[];s.fest_feld={}
        for w in s.W:
            f=os.path.join(H,'..','..','..','recherche','massiv_%02d'%s.K['nr'],w['W'].get('recherche','')+'.json');w['wert']={}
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
        rl=mit(s.R);F['stein'][sl]=rl;F['gefahr_stein'][sl]=np.digitize(rl,STEIN)
        hol0=lambda n_:s.eis if n_=='eis' else s.pilz if n_=='pilz' else s.nordgestein() if n_=='nordgestein' else s.gf[n_];s.eis_und_gefahr(F,0,n0,l,gm,hol0)
        for w in s.W:
            off,nn=w['off'],w['n'];g=w['g'];l,c,mit=teil(w['lab'],g,off,nn,w['X'],w['Y'],w['Z'],w['steil'],w['flaeche'],None,w['Z']-w['dh']/2,w['Z']+w['dh']/2);sl=slice(off,off+nn);F['wand'][sl]=w['wi']+1
            az=(np.degrees(np.arctan2(-w['nor'][:,0],w['nor'][:,1]))%360)[None,:]+0*w['Z'];si=np.bincount(l,np.sin(np.radians(az[g])),nn);co=np.bincount(l,np.cos(np.radians(az[g])),nn);F['richtung'][sl]=np.round((np.degrees(np.arctan2(si,co))%360)/2)%180
            F['grat'][sl]=mit(w['grat'])>.5;F['gestein'][sl]=np.round(mit(w['gest']));F['fest'][sl]=np.round(mit(w['fest']));sm=mit(w['sm']);fo=mit(w['form']);stm=F['steil'][sl].astype('f4');stl=F['steil_leicht'][sl].astype('f4')
            v=mit(w['riss']);gf=np.select([v<.2,v<.52,v<.8],[2,3,4],5);gf=np.where(fo>2,np.maximum(gf-1,1),gf);gf=np.where(stl<52,2,gf);tief=fo>max(2.5,float(np.percentile(fo,85))) if nn else fo>2.5;gf=np.where(tief,np.minimum(gf,3),gf).astype('u1');      # Verschneidung ist nur, was deutlich tiefer liegt als der Rest der Wand: mindestens 2,5 m und das tiefste Siebtel der Felder
            F['art'][sl]=2;F['boden'][sl]=0;F['griffe'][sl]=gf;F['fels'][sl]=wert_fels(stm,gf)
            F['baustein'][sl]=np.select([stm<55,tief,gf<=2,stm<70],[10,15,13,12],16);F['lager'][sl]=np.where((stl<45)&(stm<=55)&(F['flaeche'][sl]>120),2,np.where(stl<52,1,0))
            ry=np.clip(np.round(np.nan_to_num(w['Y'])/res).astype(int),0,s.ny-1);rx=np.clip(np.round(np.nan_to_num(w['X'])/res).astype(int),0,s.nx-1);rw=s.R[ry,rx];rl=mit(rw);F['stein'][sl]=rl;F['gefahr_stein'][sl]=np.digitize(rl,STEIN)
            s.eis_und_gefahr(F,off,nn,l,g,lambda n_:(s.eis if n_=='eis' else s.pilz if n_=='pilz' else s.nordgestein() if n_=='nordgestein' else s.gf[n_])[ry,rx] if not (n_=='nordgestein' and s.nordgestein() is None) else None,True)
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
                    s.orte.append(dict(art=o['art'],name=o['name'],x=round(x,1),y=round(y,1),z=o['z'],feld=fi,hoehe_echt=o['z'],hoehe_modell=round(float(F['z'][fi])),baujahr=o.get('baujahr'),lager=o.get('lager') if isinstance(o.get('lager'),(int,float)) else None,unterkunft=o.get('lager') if isinstance(o.get('lager'),str) else None,quelle=o.get('quelle'),herkunft='belegt' if o.get('genau')=='belegt' else 'geschätzt'))
            for i in band:      # belegtes Band oder Lagerplatz, auf dem man steht und geht
                F['art'][i]=1;F['fels'][i]=0;F['baustein'][i]=0;F['griffe'][i]=0;F['haken'][i]=0;F['steil'][i]=min(F['steil'][i],35);F['steil_leicht'][i]=min(F['steil_leicht'][i],F['steil'][i])
        hk=(F['fels']>=6)&(F['art']==2)&(F['haken']==0);F['haken'][hk]=np.select([F['griffe'][hk]<=2,F['griffe'][hk]==3,F['griffe'][hk]==4],[1,2,3],4)
        F['fels'][(F['art']!=2)]=0;F['eis'][(F['art']!=2)]=0;s.F=F
        for gp in s.K.get('gipfel',[]):
            x,y=s.lokal(gp['lat'],gp['lon']);i,j=int(round(y/res)),int(round(x/res));her='belegt'
            if not(0<=i<s.ny and 0<=j<s.nx) or s.aus[i,j]:continue      # liegt in einer anderen Einheit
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
            s._rech=recherche(s.nr)
            for q in s.K.get('wegpunkte_route',[]):      # eigene Linie für eine einzelne Route (Konfig, mit Grund)
                for D in s._rech:
                    for r in D['routen']:
                        if r['id']==q['route']:
                            for p,v_ in zip(r['wegpunkte'],q['punkte']):
                                if v_ is None:continue
                                la,lo,z_=v_
                                for a_ in r['abschnitte']:      # die Abschnitte beginnen und enden an derselben Stelle
                                    for k_ in ('von_z','bis_z'):
                                        if a_.get(k_)==p['z'] and k_+'_neu' not in a_:a_[k_+'_neu']=z_
                                p['lat'],p['lon'],p['z'],p['genau']=la,lo,z_,'geschätzt'
            for D in s._rech:
                for r in D['routen']:
                    for a_ in r['abschnitte']:
                        for k_ in ('von_z','bis_z'):
                            if k_+'_neu' in a_:a_[k_]=a_.pop(k_+'_neu')
            for q in s.K.get('route_wert',[]):      # Versuche ohne überlieferten Grad stehen in der Recherche überall mit 3. In einer senkrechten Wand gilt der Wert der leichtesten echten Route daneben (Konfig, mit Grund)
                for D in s._rech:
                    for r in D['routen']:
                        if r['id']==q['route']:
                            r['wert_fels']=q['fels']
                            for a in r['abschnitte']:a['fels']=q['fels'];a.update(q.get('setze',{}))
            for D in s._rech:      # Abstieg, der laut Recherche der Aufstiegsroute folgt, ohne sie beim Namen zu nennen (Konfig)
                for r in D['routen']:
                    if r['id'] in s.K.get('folgt_route',{}):r['folgt']=s.K['folgt_route'][r['id']]
            for q in s.K.get('abschnitt_korrektur',[]):      # Abschnitte, die nicht zum Gelände passen (Konfig, mit Grund)
                for D in s._rech:
                    for r in D['routen']:
                        for a in r['abschnitte']:
                            if r['id']==q['route'] and a['name'].startswith(q['abschnitt']):a.update(q['setze'])
            kw={(q['name'],q.get('z')):q for q in s.K.get('wegpunkte_korrektur',[])}      # Wegpunkte, deren geschätzte Lage nicht zum Gelände passt (Konfig, mit Grund). Die Recherche selbst bleibt, wie sie ist
            for D in s._rech:
                for p in [p for r in D['routen'] for p in r['wegpunkte']]+D.get('orte',[]):
                    q=kw.get((p['name'],p['z'])) or kw.get((p['name'],None))
                    if q and 'z_neu' in q:      # die Abschnitte der Route enden an derselben Stelle
                        for r in D['routen']:
                            if any(p is w for w in r['wegpunkte']):
                                for a in r['abschnitte']:
                                    for k_ in ('von_z','bis_z'):
                                        if a[k_]==p['z']:a[k_]=q['z_neu']
                    if q:p['lat'],p['lon']=q['lat'],q['lon'];p['z']=q.get('z_neu',p['z'])
            lw=s.K.get('lager_wert',{})      # wie gut man an den bekannten Lagern der Recherche liegt (0 bis 3)
            for D in s._rech:
                for o in D.get('orte',[]):
                    if o.get('lager') is None and o['name'] in lw:o['lager']=lw[o['name']]
        return s._rech
    def feld_bei(s,i,j):
        if not s.maske[i,j]:return s.lab[i,j]
        return s.masken_feld[i,j]
    def maskenfelder(s):
        # Felder unter der Wandmaske im Gelaenderaster: naechster Wandpunkt im Raum
        res=s.res;s.masken_feld=np.zeros(s.z.shape,np.int32);s.masken_feld[s.aus]=-1
        if not s.W and (s.maske&~s.aus).any():s.maske&=s.aus      # kein Wandnetz, also auch keine Wandmaske
        if s.W:
            alle=np.concatenate([np.stack([w['X'][w['g']],w['Y'][w['g']],w['Z'][w['g']]],1) for w in s.W]);aid=np.concatenate([(w['lab'][w['g']]+w['off']) for w in s.W]);ii,jj=np.nonzero(s.maske&~s.aus)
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
