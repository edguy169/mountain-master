"""Gefahren, die über Feldgrenzen hinweg laufen, einmal für das ganze Stück samt 2 km Streifen: python3 verfahren/gefahren.py NN
Lawinen (P101), Eisschlag (P102), Spalten und Randkluft (P111), Wechten und was unter ihnen liegt (P114).
Gerechnet wird auf 25 m (Lawinen, Eisschlag, Wechtenfall, so sind die Zahlen in referenz/rechnung geeicht) und auf 10 m (Spalten, Wechten).
Ergebnis in ~/mm_arbeit/NN/gefahr.npz, die Felder lesen dort ab (bau.py, statistik)."""
import sys,os,json,math,ctypes,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','werkzeug'))
from laden import konfig,arbeit
C=25.;SEITE=280;NP=160
# Breite der Bahnen (KARTEN-S 8, 01.01.2027, Begründung in verfahren/berichte/KARTEN_STELLEN.md, Abschnitt 8). Meter, die je Lawinenstufe zu jeder Seite neben den Teilchenwegen noch getroffen werden.
# Die Teilchen selbst streuen schon, am meisten auf offenem Hang. Nachgemessen an 1.000 Hängen (ganze Breite, Mitte): in der Rinne rund 50, 110, 170 und 290 m, auf offenem Hang 225, 335, 435 und 600 m.
# Echt: von Menschen ausgelöst 50 m, tödliche 80 m (Schweizer und Lütschg 2001), Manaslu 2012 300 bis 700 m. Stufe 3 liegt dazwischen, ANNAHME. Auf offenem Hang geht nach P101 der ganze Hang von 280 m ab. Steine fallen einzeln und bleiben schmal.
BREITE=np.array([0,25,50,100],'f4');BREIT_M=100;GEFAHR_STAND=11;SERAC_ANZEIGE=(1/2000.,1/300.,1/60.)
EIS_VMIN=100.;EIS_JE_HA=10000.;EIS_GROESSEN=8;EIS_POTENZ=1.5;EIS_MU,EIS_MD=.30,700.
def eis_groessen(ha,C):
    """Kleine und große Abbrüche (KARTEN-S 9). Die Häufigkeit aus P102 meint alle Abbrüche zusammen, hier bekommt jeder eine Größe. Rückgabe je Zone und Größe: Anteil (mit Korrektur für die Zellbreite), Steigung der Linie vom Abbruch zum Ende, Zellen je Seite, Rauminhalt und Breite.
    Verteilung: Zahl der Abbrüche je Rauminhalt fällt mit Potenz 1,5 (Vaughan Lewis Icefall, Journal of Glaciology). Kleinster 100 m³ (ANNAHME, rund 10 m breit), größter 10.000 m³ je Hektar dahinter, also was in einem Jahr bei 1 m Eis nachkommt (ANNAHME).
    Breite: der größte so breit wie in KARTEN-S 8, sonst mit der dritten Wurzel (ANNAHME). Reichweite: tan = 1,111 minus 0,118 mal log10 Rauminhalt (Huggel und andere 2004 für Eislawinen, aus dem Gedächtnis, nicht nachgeschlagen, ANNAHME)"""
    ha=np.atleast_1d(np.asarray(ha,'f8'));vm=np.maximum(ha,3)*EIS_JE_HA;g=EIS_VMIN*(vm/EIS_VMIN)[:,None]**(np.arange(EIS_GROESSEN+1)/EIS_GROESSEN);e=EIS_POTENZ-1;u=g**-e;ant=(u[:,:-1]-u[:,1:])/(u[:,:1]-u[:,-1:]);V=np.sqrt(g[:,1:]*g[:,:-1])
    W=(2*breite_eis(ha)+25)[:,None]*np.cbrt(V/vm[:,None]);r=np.maximum(np.ceil((W/C-1)/2-1e-6),0).astype('i4');return (ant*W/((2*r+1)*C)).astype('f4'),(1.111-.118*np.log10(V)).astype('f4'),r,V,W
STELLE_EIS_M=75.;STELLE_STEIN_M=25.      # so breit ist die Bahn an einer belegten Stelle (KARTEN-S 11): beim Eis der größte Abbruch bei 3 ha Gletscher dahinter (breite_eis), der nach P102 alle 2 Monate bricht, genau wie der Mindestwert 1,75 % je Tag. Bei Steinen die Breite, für die P103 gilt (STEIN_BREIT in bau.py)
def stelle_anteil(laenge,breite):
    """Mindestwert aus der Recherche (KARTEN-S 11): Er gilt für einen Abbruch oder eine Steinbahn an der ganzen Stelle, nicht für jedes Feld. Auf einer Stelle von laenge Metern trifft es davon jeden Punkt nur so oft, wie die Bahn breit ist"""
    return np.minimum(1.,breite/np.maximum(np.asarray(laenge,'f8'),1.))
WECHTE_M3=(40.,300.)      # Rauminhalt eines Abbruchs, mittel und groß: 10 und 25 m breit (abbruch_breite_m in daten/gefahren.json), dazu ein Querschnitt von 2 mal 2 und 3 mal 4 m, ANNAHME
def wechte_reichweite(gross):
    """Steigung der Linie vom Abbruch zum Ende wie beim Eis (eis_groessen): mittlere bleiben ab 43 Grad liegen, große ab 39 Grad"""
    return float(1.111-.118*np.log10(WECHTE_M3[1 if gross else 0]))
def wechtenfall(L,z,C,x,y,zp,nach,gross,kurz=True):
    """Wie viele Stücke Grat von rund 100 m mit einer Wechte ihren Abbruch auf eine Zelle werfen. x, y Meter im Raster, zp Höhe am Grat, nach Kompass, wohin sie überhängt. kurz=False ohne die Reichweite (Stand vor KARTEN-S 11)"""
    h,w=z.shape;cnt=np.zeros((1,h,w),np.uint16);na=np.radians(nach);i25,j25=np.zeros(len(x),int),np.zeros(len(x),int);fertig=np.zeros(len(x),bool)
    for m_ in (30,45,60,75,90,105,120):      # weiter zur Leeseite, bis die Zelle wirklich 12 m unter der Wechte liegt
        ia=np.clip(((y+m_*(-np.cos(na)))/C).astype(int),0,h-1);ja=np.clip(((x+m_*np.sin(na))/C).astype(int),0,w-1);nimm=~fertig&(z[ia,ja]<zp-12);i25[nimm]=ia[nimm];j25[nimm]=ja[nimm];fertig|=nimm
    if not fertig.any():return cnt[0]
    key=np.full(z.size,-1,np.int64);key[i25[fertig]*w+j25[fertig]]=(y[fertig]/100).astype(np.int64)*100000+(x[fertig]/100).astype(np.int64);zs,zc,_=zonen(key.reshape(h,w),1);ta=np.array([wechte_reichweite(gross)],'f4') if kurz else None
    L.faelle(h,w,zeiger(z),C,len(zs)-1,zeiger(zs),zeiger(zc),40,1,zeiger(np.array([.30],'f4')),zeiger(np.array([700.],'f4')),zeiger(cnt),None,None,None,None,None,None,0,16 if gross else 15,zeiger(ta),1,None,None);return cnt[0]
def breite_eis(ha):
    """Meter zu jeder Seite beim größten Abbruch, nach der Gletscherfläche dahinter: 3 ha ganze Breite rund 75 m, 10 ha 100 m, 100 ha 185 m, ab 190 ha 225 m. ANNAHME: wächst wie eine Länge mit dem Rauminhalt, also mit der dritten Wurzel, und nie breiter als die größte Lawine"""
    return np.clip(25*np.cbrt(np.asarray(ha,'f8')/3),25,100).astype('f4')
MU=np.array([.42,.36,.31,.26],'f4');MD=np.array([250.,400,650,1000],'f4')      # Reibung und Widerstand je Lawinenstufe (referenz/rechnung/gelaende.py)
# Eichung Schritt 4c (A18): eine Lawine bleibt liegen, wenn die Linie von ihrem Anfang flacher fällt als ALPHA (referenz/rechnung/gelaende.py),
# eine Zelle zählt als getroffen erst ab KMIN der NP Teilchen eines Hangs (die äußersten Zufallswege sind keine Lawine), Wald löst nicht aus
ALPHA=np.array([31,29,26,23],'f4');TA=np.tan(np.radians(ALPHA)).astype('f4');KMIN=8
def wald(A,form5,k,form):
    """Wald aus dem Satellitenbild wie in bau.py (grün und dunkel), Anteil je Lawinenzelle (k mal k Gitterpunkte) über die Hälfte"""
    if not os.path.exists(A+'bild.npy'):return np.zeros(form,bool)
    b=np.load(A+'bild.npy',mmap_mode='r');f=form5[0]/b.shape[0];o=np.zeros(form[0]*form[1]);c=np.zeros(form[0]*form[1])
    t=np.asarray(b[::7,::7]).astype('f4');r,g,bl=t[...,0],t[...,1],t[...,2];hell=(r+g+bl)/3;veg=(2*g-r-bl)/(r+g+bl+1e-6)>.03;grenze=np.percentile(hell[veg],60) if veg.any() else 0
    jj=(np.arange(b.shape[1])*f).astype(np.int64)//k;okj=jj<form[1]
    for r0 in range(0,b.shape[0],1024):
        t=np.asarray(b[r0:r0+1024]).astype('f4');r,g,bl=t[...,0],t[...,1],t[...,2];hell=(r+g+bl)/3;wd=((2*g-r-bl)/(r+g+bl+1e-6)>.03)&(hell<grenze)
        ii=(np.arange(r0,r0+len(t))*f).astype(np.int64)//k;ok=(ii<form[0])[:,None]&okj[None];ix=(ii[:,None]*form[1]+jj[None])[ok]
        o+=np.bincount(ix,wd[ok].astype('f8'),o.size);c+=np.bincount(ix,None,c.size)
    return (o/np.maximum(c,1)>.5).reshape(form)
SERAC_MIN=3.      # Hektar Gletscher, die über eine Kante ab 48 Grad schieben
def serac_je_tag(ha):return (1/60.)*(np.maximum(ha,1e-6)/3.)**.873      # 3 ha alle 2 Monate, 10 ha alle 3 Wochen, 100 ha alle 2 Tage (P102)
def kern():
    L=ctypes.CDLL(os.path.join(H,'kern.so'));P=ctypes.c_void_p
    L.faelle.argtypes=[ctypes.c_int,ctypes.c_int,P,ctypes.c_float,ctypes.c_int,P,P,ctypes.c_int,ctypes.c_int,P,P,P,P,P,P,P,P,P,ctypes.c_int,ctypes.c_uint32,P,ctypes.c_int,P,P];F_=ctypes.c_float;L.eisfall.argtypes=[ctypes.c_int,ctypes.c_int,P,F_,ctypes.c_int,P,P,ctypes.c_int,F_,F_,P,ctypes.c_int,P,P,P,ctypes.c_int,P,P,ctypes.c_uint32];return L
def zeiger(a):return a.ctypes.data_as(ctypes.c_void_p) if a is not None else None
def zonen(schluessel,mind):
    """Zellen mit gleichem Schlüssel sind eine Zone, ab mind Zellen. Rückgabe Startstellen, Zellen, Schlüssel je Zone"""
    k=schluessel.ravel();i=np.flatnonzero(k>=0);o=i[np.argsort(k[i],kind='stable')];ks=k[o]
    if not len(o):return np.zeros(1,np.int64),np.zeros(0,np.int32),ks
    gr=np.r_[0,np.flatnonzero(np.diff(ks))+1,len(ks)];anz=np.diff(gr);ok=anz>=mind
    zs=np.r_[0,np.cumsum(anz[ok])].astype(np.int64);zc=np.concatenate([o[a:b] for a,b,q in zip(gr[:-1],gr[1:],ok) if q]).astype(np.int32) if ok.any() else np.zeros(0,np.int32);return zs,zc,ks[gr[:-1]][ok]
def nachschub(z,s,eis,smin,ab):
    """Wie viele Gletscherzellen von oben über eine steile Kante schieben (referenz/rechnung/wand.py)"""
    h,w=z.shape;p=np.pad(z,1,constant_values=1e9);best=np.zeros(z.shape,'f4');D_=np.zeros(z.shape,np.int64)
    for oy in(-1,0,1):
        for ox in(-1,0,1):
            if oy or ox:
                v=(z-p[1+oy:1+oy+h,1+ox:1+ox+w])/math.hypot(oy,ox);u=v>best;best[u]=v[u];D_[u]=oy*w+ox
    D_=D_.ravel();Zr=z.ravel();S=s.ravel();E=eis.ravel();acc=np.zeros(z.size);inn=np.zeros(z.size);idx=np.flatnonzero(E);idx=idx[np.argsort(-Zr[idx])]
    for i in idx.tolist():
        if S[i]>=smin:inn[i]=acc[i];continue
        if D_[i]:acc[i+D_[i]]+=acc[i]+(1 if Zr[i]>ab else 0)
    return inn.reshape(z.shape)
def bekannte(K,G,z,C):
    """Bekannte Eisabbrüche, die die Rechnung nicht selbst findet (KARTEN-S). In der Konfig:
      "eisbrueche":[{"name":"Eisbalkon über dem Flaschenhals","linie":[[Breite,Länge],...],"breite_m":50,"ha":10,"grund":"...","geschaetzt":true}]
    linie ist die Kante, an der das Eis abbricht, ha die Gletscherfläche dahinter (daraus die Häufigkeit nach P102). Statt ha geht je_tag. Von dort fällt das Eis wie bei jedem anderen Serac"""
    if not K.get('eisbrueche'):return []
    import cv2
    from pyproj import Transformer
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);x0,y1=G['ziel'][2],G['ziel'][5];o=[]
    for e in K['eisbrueche']:
        P=np.array([[(X-x0)/C-.5,(y1-Y)/C-.5] for X,Y in (T.transform(lo,la) for la,lo in e['linie'])]);m=np.zeros(z.shape,'u1')
        cv2.polylines(m,[np.round(P).astype(np.int32).reshape(-1,1,2)],False,1,max(1,int(round(e.get('breite_m',50)/C))));m=m>0
        if not m.any():print('Bekannter Eisabbruch',e['name'],'liegt außerhalb',flush=True);continue
        o.append(dict(name=e['name'],maske=m,ha=float(e.get('ha',3)),je_tag=float(e['je_tag']) if e.get('je_tag') else float(serac_je_tag(np.float64(e.get('ha',3))))))
    return o
def richtung_sehr_gross(L,z,C,zs,zc,zbit):
    """Himmelsrichtungen der Hänge, deren sehr große Lawine eine Zelle trifft"""
    h,w=z.shape;N=np.zeros((1,h,w),np.uint16);RI=np.zeros((h,w),'u1');f=lambda a:zeiger(np.ascontiguousarray(a[3:4]))
    L.faelle(h,w,zeiger(z),C,len(zs)-1,zeiger(zs),zeiger(zc),NP,1,f(MU),f(MD),zeiger(N),zeiger(zbit),zeiger(RI),None,None,None,None,2,7,f(TA),max(1,int(round(KMIN*C/25))),f(BREITE),None);return RI
def eisschlag(L,K,G,z,s,eis,C):
    """Treffer je Tag durch Eisschlag je Zelle (P102). Jeder Abbruch hat eine Größe, danach richten sich Breite und Reichweite (eis_groessen). Rückgabe Karte und Angaben (Kanten, bekannte Abbrüche, serac_gross: nur die Abbrüche ab einem Zehntel des größten)"""
    h,w=z.shape;yy,xx=np.indices(z.shape);S=np.zeros((h,w),'f4');kn=np.zeros((h,w),'f4');o={};text=[];SG=np.zeros((h,w),'f4')
    def lauf(zs,zc,ge,ha,NPn,saat):
        a,ta,r,V,W=eis_groessen(ha,C);a,ta,r=(np.ascontiguousarray(x) for x in (a,ta,r));gr=EIS_GROESSEN-max(1,int(round(EIS_GROESSEN/np.log10(max(3,float(np.median(ha)))*EIS_JE_HA/EIS_VMIN))))
        L.eisfall(h,w,zeiger(z),C,len(zs)-1,zeiger(zs),zeiger(zc),NPn,EIS_MU,EIS_MD,zeiger(ge),EIS_GROESSEN,zeiger(a),zeiger(ta),zeiger(r),gr,zeiger(S),zeiger(SG),saat)
    if eis.any():
        inn=nachschub(z,s,eis,48,K.get('schneegrenze',2900)-200);m=(s>=48)&eis;zs2,zc2,_=zonen(np.where(m,ndi.label(m,np.ones((3,3)))[0] if K.get('serac_kante') else (yy//int(200/C))*100000+xx//int(200/C),-1),1);ha=(np.add.reduceat(inn.ravel()[zc2],zs2[:-1]) if len(zc2) else np.zeros(0))*C*C/1e4;ok=ha>=SERAC_MIN
        if ok.any():
            teile=[zc2[a:b] for a,b,q in zip(zs2[:-1],zs2[1:],ok) if q];zs3=np.r_[0,np.cumsum([len(t) for t in teile])].astype(np.int64);zc3=np.concatenate(teile).astype(np.int32);gew=serac_je_tag(ha[ok]).astype('f4')
            lauf(zs3,zc3,gew,ha[ok],NP,11);kn.ravel()[zc3]=np.repeat(gew,np.diff(zs3));o['serac_kante']=kn;text.append('Seracs %d, größter Nachschub %d ha'%(len(teile),ha.max()))
    be=bekannte(K,G,z,C)
    if be:      # bekannte Eisabbrüche. Was das Programm an derselben Kante schon selbst gefunden hat, zählt nicht doppelt
        q=np.zeros((h,w),'u1');neu=[]
        for b_ in be:
            q[b_['maske']]=1;da=float((kn[b_['maske']]>0).mean())
            if da>.3 and float(kn[b_['maske']].max())>=.7*b_['je_tag']:text.append('%s schon gefunden (%d %%)'%(b_['name'],da*100))
            else:neu.append(b_)
        o['serac_bekannt']=q
        if neu:
            zs5=np.r_[0,np.cumsum([int(b_['maske'].sum()) for b_ in neu])].astype(np.int64);zc5=np.concatenate([np.flatnonzero(b_['maske'].ravel()) for b_ in neu]).astype(np.int32);lauf(zs5,zc5,np.array([b_['je_tag'] for b_ in neu],'f4'),np.array([b_['ha'] for b_ in neu]),NP*4,17)
            for b_ in neu:kn[b_['maske']]=np.maximum(kn[b_['maske']],b_['je_tag'])
            o['serac_kante']=kn;text.append('eingetragen: '+', '.join(b_['name'] for b_ in neu))
    return S,dict(karten=o,gross=SG,text='; '.join(text) or 'keine Seracs')
def rechnen(nr):
    import daten as d,spalten as sp,wind
    from rasterio.transform import from_origin
    K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'gitter.json'));res=K['res'];z5=np.load(A+'z.npy',mmap_mode='r');e5=np.load(A+'eis.npy',mmap_mode='r') if os.path.exists(A+'eis.npy') else None;L=kern();O={}
    def grob(a,k,f=np.mean):
        h,w=a.shape[0]//k*k,a.shape[1]//k*k;return f(np.asarray(a[:h,:w]).reshape(h//k,k,w//k,k),axis=(1,3))
    # ---------- 25 m ----------
    k=int(round(25./res));C=float(k*res);z=grob(z5,k).astype('f4');eis=(grob(e5,k)>.5) if e5 is not None else np.zeros(z.shape,bool);h,w=z.shape;gy,gx=np.gradient(z,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));asp=np.degrees(np.arctan2(-gx,gy))%360
    schnee=(z>K.get('schnee_ab',K.get('baumgrenze',2000)-300))|eis;yy,xx=np.indices(z.shape);n=int(SEITE/C);m=(s>=30)&(s<=55)&schnee&~(wald(A,z5.shape,k,z.shape)&(z<K.get('baumgrenze',9999)+100))
    zs,zc,ks=zonen(np.where(m,((yy//n)*100000+(xx//n))*10+((asp+45)//90%4).astype(np.int64),-1),max(8,int(15000/C**2)))      # ab 1,5 ha, auch wenn die Zellen 20 statt 25 m groß sind
    nz=len(zs)-1;zid=np.zeros(z.size,np.uint32);zid[zc]=np.repeat(np.arange(1,nz+1),np.diff(zs)).astype(np.uint32);zri=(ks%10).astype(int);zbit=(1<<(zri*2)).astype('u1')      # Nord, Ost, Süd, West als Bit 0, 2, 4, 6
    N=np.zeros((4,h,w),np.uint16);RI=np.zeros((h,w),'u1');wand=((s>=60)&~eis).astype('u1');zwand=np.zeros(nz,'u1')
    L.faelle(h,w,zeiger(z),C,nz,zeiger(zs),zeiger(zc),NP,4,zeiger(MU),zeiger(MD),zeiger(N),zeiger(zbit),zeiger(RI),None,None,zeiger(wand),zeiger(zwand),2,7,zeiger(TA),max(1,int(round(KMIN*C/25))),zeiger(BREITE),None)      # schmalere Zellen treffen weniger Teilchen
    R4=richtung_sehr_gross(L,z,C,zs,zc,zbit);m=(RI==0)&(N[3]>0);RI[m]=R4[m]      # wohin nur die sehr große Lawine reicht, gilt deren Richtung (KARTEN-S 8)
    lw=np.zeros(z.size,'u1');lw[zc]=np.repeat(zwand,np.diff(zs));O.update(k25=np.array(k),law_hang=zid.reshape(h,w),law=N,law_richtung=RI,law_wand=lw.reshape(h,w));print('Lawinenhänge',nz,'über eine Felswand',int(zwand.sum()),'getroffene km² bei Stufe 1 bis 4',[round(float((N[i]>0).sum())*C*C/1e6) for i in range(4)],flush=True)
    S,ei_=eisschlag(L,K,G,z,s,eis,C);O.update(ei_['karten']);print(ei_['text'],flush=True)
    O['serac']=S
    # ---------- 10 m: Spalten und Wechten ---------- (8 m bei einem Gitter von 4 m) in Streifen mit Rand, das ganze Raster auf einmal braucht mehr als 3 GB
    k=max(1,int(round(10/res)));Z=float(k*res);z10=grob(z5,k).astype('f4') if k>1 else np.load(A+'z.npy').astype('f4');e10=((grob(e5,k)>.5) if k>1 else np.array(e5,bool)) if e5 is not None else np.zeros(z10.shape,bool);x0,y1=G['ziel'][2],G['ziel'][5];B=G.get('B') or K['grenzen'];O['k10']=np.array(k);H10,W10=z10.shape;sg=K.get('schneegrenze',2900);RD=250;ST=int(K.get('gefahr_streifen',1000))
    hoch=z10[::5,::5];hoch=hoch[hoch>sg];hw=float(np.percentile(hoch,50)) if len(hoch) else float(np.percentile(z10[::5,::5],95));la,lo=(B[0]+B[2])/2,(B[1]+B[3])/2;out={n_:np.full(z10.shape,v_,'u1') for n_,v_ in (('spalten',0),('spalten_richtung',255),('randkluft',0),('spalten_quelle',0),('wechte',0),('wechte_richtung',255))};nach=np.zeros(z10.shape,'f4');wi=None;fehler=0
    def tempo(*a_,alt=sp.tempo):      # liegt eine Gegend außerhalb der Fließmessung der NASA, gilt für alle Gletscher die Schätzung für kleine Gletscher ohne Messung
        try:
            vx,vy,crs,t=alt(*a_)
            if min(vx.shape)>=4:return vx,vy,crs,t
        except Exception as e:      # für manche Gletschergegenden gibt es gar keine Datei (Tropen, 16), alles andere ist ein echter Fehler
            if '404' not in str(e):raise
        print('Keine Fließmessung für diese Gegend, Spalten geschätzt',flush=True);n_=np.full((int(H10*Z/120)+8,int(W10*Z/120)+8),np.nan,'f4');return n_,n_.copy(),'EPSG:%d'%K['epsg'],from_origin(x0-240,y1+240,120.,120.)
    if K.get('rgi') and e10.any():sp.tempo=tempo
    for r0 in range(0,H10,ST):
        r1=min(r0+ST,H10);a0,a1=max(r0-RD,0),min(r1+RD,H10);zt=z10[a0:a1];et=e10[a0:a1];inn=slice(r0-a0,r1-a0);yn=y1-a0*Z;Bt=(B[0]+(B[2]-B[0])*(1-a1/H10)-.01,B[1],B[0]+(B[2]-B[0])*(1-a0/H10)+.01,B[3])
        if et.any() and not K.get('spalten_geschaetzt'):
            r=sp.spalten(zt,et,from_origin(x0,yn,Z,Z),K['epsg'],K['rgi'],Bt,res=Z);out['spalten'][r0:r1]=r['stufe'][inn];out['spalten_richtung'][r0:r1]=np.where(r['stufe']>0,np.round((90-r['winkel'])%180),255)[inn];out['randkluft'][r0:r1]=r['kluft'][inn];out['spalten_quelle'][r0:r1]=r['quelle'][inn];del r
        gy,gx=np.gradient(zt,Z);s10=np.degrees(np.arctan(np.hypot(gx,gy)));sch=et|((zt>sg)&(s10<55));del gx,gy,s10
        r=wind.wechten(zt,sch,Z,la,lo,hoehe=hw);out['wechte'][r0:r1]=r['stufe'][inn];out['wechte_richtung'][r0:r1]=np.where(r['stufe']>0,np.round(r['nach']%360/2)%180,255)[inn];nach[r0:r1]=r['nach'][inn];wi=(r['woher'],r['staerke'],r['bestaendig']);del r,sch
    if K.get('spalten_geschaetzt') and e10.any():      # wo keine Fließgeschwindigkeit gemessen ist (Tropen): Schätzung nach Form und Satellitenbild (vulkan.py)
        import vulkan;r=vulkan.spalten(z10,e10,np.load(A+'bild.npy'),Z,K['spalten_geschaetzt']);out.update(spalten=r['stufe'],spalten_richtung=np.where(r['stufe']>0,r['richtung'],255).astype('u1'),randkluft=r['kluft'].astype('u1'),spalten_quelle=np.full(z10.shape,2,'u1'))
    if K.get('spalten_bild') and os.path.exists(A+'bild.npy'):      # G9: auf breiten, flachen und schnellen Gletschern dehnt sich das Eis stark, ohne dass überall Spalten offen sind. Wo es flach ist und das Satellitenbild glatt, eine Stufe weniger
        import cv2
        b=np.load(A+'bild.npy').mean(2)[:H10,:W10];b=np.pad(b,((0,H10-b.shape[0]),(0,W10-b.shape[1])),mode='edge').astype('f4');hp=b-cv2.GaussianBlur(b,(0,0),2.5);un=np.sqrt(cv2.GaussianBlur(hp*hp,(0,0),6))/np.maximum(cv2.GaussianBlur(b,(0,0),6),.05);zs=cv2.GaussianBlur(z10,(0,0),12);gy,gx=np.gradient(zs,Z);fl=(np.hypot(gx,gy)<math.tan(math.radians(K.get('spalten_flach',8))))&e10
        grenze=float(np.percentile(un[fl][::7],K.get('spalten_glatt',60))) if fl.any() else 0.;m=fl&(un<grenze)&(out['spalten']>1);out['spalten'][m]-=1;print('Spalten am Bild zurückgenommen km²',round(float(m.sum())*Z*Z/1e6,1),flush=True);del b,hp,un,zs,gx,gy
    O.update(out);O['wind']=np.array(wi,'f4');print('Spalten km² je Stufe',[round(float((out['spalten']==i).sum())*Z*Z/1e6,1) for i in (1,2,3)],'Randkluft km',round(float(out['randkluft'].sum())*Z/1e3),'gemessen',round(float((out['spalten_quelle']==1).sum())/max(1,int(e10.sum()))*100),'%',flush=True)
    print('Wechten km Grat je Stufe',[round(float((out['wechte']==i).sum())*Z*Z/60/1e4,1) for i in (1,2,3)],'Hauptwind aus',round(float(wi[0])),'Grad',flush=True)
    # was unter mittleren und großen Wechten liegt: Abbruch fällt auf die Seite, zu der sie überhängt
    for st,name in ((2,'wechte_mittel'),(3,'wechte_gross')):
        i10,j10=np.nonzero(out['wechte']==st);O[name]=np.minimum(wechtenfall(L,z,C,(j10+.5)*Z,(i10+.5)*Z,z10[i10,j10],nach[i10,j10],st==3),255).astype('u1') if len(i10) else np.zeros((h,w),'u1')
    np.savez_compressed(A+'gefahr.npz',**O);print('gespeichert',sorted(O),flush=True)
if __name__=='__main__':rechnen(sys.argv[1])
