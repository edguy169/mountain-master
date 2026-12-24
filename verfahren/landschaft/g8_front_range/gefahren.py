"""Gefahren, die über Feldgrenzen hinweg laufen, einmal für das ganze Stück samt 2 km Streifen: python3 verfahren/gefahren.py NN
Lawinen (P101), Eisschlag (P102), Spalten und Randkluft (P111), Wechten und was unter ihnen liegt (P114).
Gerechnet wird auf 25 m (Lawinen, Eisschlag, Wechtenfall, so sind die Zahlen in referenz/rechnung geeicht) und auf 10 m (Spalten, Wechten).
Ergebnis in ~/mm_arbeit/NN/gefahr.npz, die Felder lesen dort ab (bau.py, statistik)."""
import sys,os,json,math,ctypes,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
from laden import konfig,arbeit
C=25.;SEITE=280;NP=160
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
    L.faelle.argtypes=[ctypes.c_int,ctypes.c_int,P,ctypes.c_float,ctypes.c_int,P,P,ctypes.c_int,ctypes.c_int,P,P,P,P,P,P,P,P,P,ctypes.c_int,ctypes.c_uint32,P,ctypes.c_int];return L
def zeiger(a):return a.ctypes.data_as(ctypes.c_void_p) if a is not None else None
def zonen(schluessel,mind):
    """Zellen mit gleichem Schlüssel sind eine Zone, ab mind Zellen. Rückgabe Startstellen, Zellen, Schlüssel je Zone"""
    k=schluessel.ravel();i=np.flatnonzero(k>=0);o=i[np.argsort(k[i],kind='stable')];ks=k[o];gr=np.r_[0,np.flatnonzero(np.diff(ks))+1,len(ks)];anz=np.diff(gr);ok=anz>=mind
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
def streifen(f,form,namen,leer={},zeilen=1200,rand=150):
    """G6: rechnet ein großes Raster in Streifen mit Rand, damit der Speicher reicht. Kleine Raster in einem Stück. f(i0,i1) gibt dict oder None (nichts zu tun)"""
    if form[0]*form[1]<3e7:
        r=f(0,form[0]);return r if r is not None else {k:np.full(form,leer.get(k,0),'f4') for k in namen}
    out={}
    for a in range(0,form[0],zeilen):
        i0,i1=max(0,a-rand),min(form[0],a+zeilen+rand);r=f(i0,i1);b=min(a+zeilen,form[0])
        if r is None:continue
        for k in namen:
            if k not in out:out[k]=np.full(form,leer.get(k,0),r[k].dtype)
            out[k][a:b]=r[k][a-i0:b-i0]
        del r
    return out if out else {k:np.full(form,leer.get(k,0),'f4') for k in namen}
def rechnen(nr):
    import daten as d,spalten as sp,wind
    from rasterio.transform import from_origin
    K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'gitter.json'));res=K['res'];z5=np.load(A+'z.npy',mmap_mode='r');e5=np.load(A+'eis.npy',mmap_mode='r') if os.path.exists(A+'eis.npy') else None;L=kern();O={}
    def grob(a,k,f=np.mean):
        h,w=a.shape[0]//k*k,a.shape[1]//k*k;return f(np.asarray(a[:h,:w]).reshape(h//k,k,w//k,k),axis=(1,3))
    # ---------- 25 m ----------
    k=int(round(25./res));C=float(k*res);z=grob(z5,k).astype('f4');eis=(grob(e5,k)>.5) if e5 is not None else np.zeros(z.shape,bool);h,w=z.shape;gy,gx=np.gradient(z,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));asp=np.degrees(np.arctan2(-gx,gy))%360
    schnee=(z>K.get('baumgrenze',2000)-300)|eis;yy,xx=np.indices(z.shape);n=int(SEITE/C);m=(s>=30)&(s<=55)&schnee&~wald(A,z5.shape,k,z.shape)
    zs,zc,ks=zonen(np.where(m,((yy//n)*100000+(xx//n))*10+((asp+45)//90%4).astype(np.int64),-1),24)      # ab 1,5 ha
    nz=len(zs)-1;zid=np.zeros(z.size,np.uint32);zid[zc]=np.repeat(np.arange(1,nz+1),np.diff(zs)).astype(np.uint32);zri=(ks%10).astype(int);zbit=(1<<(zri*2)).astype('u1')      # Nord, Ost, Süd, West als Bit 0, 2, 4, 6
    N=np.zeros((4,h,w),np.uint16);RI=np.zeros((h,w),'u1');wand=((s>=60)&~eis).astype('u1');zwand=np.zeros(nz,'u1')
    L.faelle(h,w,zeiger(z),C,nz,zeiger(zs),zeiger(zc),NP,4,zeiger(MU),zeiger(MD),zeiger(N),zeiger(zbit),zeiger(RI),None,None,zeiger(wand),zeiger(zwand),2,7,zeiger(TA),KMIN)
    lw=np.zeros(z.size,'u1');lw[zc]=np.repeat(zwand,np.diff(zs));O.update(k25=np.array(k),law_hang=zid.reshape(h,w),law=N,law_richtung=RI,law_wand=lw.reshape(h,w));print('Lawinenhänge',nz,'über eine Felswand',int(zwand.sum()),'getroffene km² bei Stufe 1 bis 4',[round(float((N[i]>0).sum())*C*C/1e6) for i in range(4)],flush=True)
    # Eisschlag
    S=np.zeros((h,w),'f4');ns=0
    if eis.any():
        inn=nachschub(z,s,eis,48,K.get('schneegrenze',2900)-200);m=(s>=48)&eis;zs2,zc2,_=zonen(np.where(m,(yy//8)*100000+xx//8,-1),1);fl=np.add.reduceat(inn.ravel()[zc2],zs2[:-1]) if len(zc2) else np.zeros(0);ha=fl*C*C/1e4;ok=ha>=SERAC_MIN
        if ok.any():
            teile=[zc2[a:b] for a,b,q in zip(zs2[:-1],zs2[1:],ok) if q];zs3=np.r_[0,np.cumsum([len(t) for t in teile])].astype(np.int64);zc3=np.concatenate(teile).astype(np.int32);gew=serac_je_tag(ha[ok]).astype('f4');ns=len(teile)
            L.faelle(h,w,zeiger(z),C,ns,zeiger(zs3),zeiger(zc3),NP,1,zeiger(np.array([.30],'f4')),zeiger(np.array([700.],'f4')),None,None,None,zeiger(gew),zeiger(S),None,None,0,11,None,1)
            kante=np.zeros(z.size,'f4');kante[zc3]=np.repeat(gew,np.diff(zs3));O['serac_kante']=kante.reshape(h,w);print('Seracs',ns,'größter Nachschub ha',round(float(ha.max())),'getroffen km²',round(float((S>0).sum())*C*C/1e6,1),flush=True)
    O['serac']=S
    # ---------- 10 m: Spalten und Wechten (bei einem Gitter von 4 m sind es 8 m, G6) ----------
    k=int(round(10/res));Z10=float(k*res);z10=grob(z5,k).astype('f4');e10=(grob(e5,k)>.5) if e5 is not None else np.zeros(z10.shape,bool);x0,y1=G['ziel'][2],G['ziel'][5];z10l=from_origin(x0,y1,Z10,Z10);B=G.get('B') or K['grenzen'];O['k10']=np.array(k)
    if e10.any():
        def tempo(*a_,alt=sp.tempo):      # G6: die Sierra liegt ausserhalb der Fliessmessung der NASA. Dann gilt für alle Gletscher die Schätzung für kleine Gletscher ohne Messung
            from rasterio.transform import from_origin as fo
            vx,vy,crs,t=alt(*a_)
            if min(vx.shape)>=4:return vx,vy,crs,t
            print('Keine Fließmessung für diese Gegend, Spalten geschätzt',flush=True);n_=np.full((h*k//int(120/Z10)//k+8,w*k//int(120/Z10)//k+8),np.nan,'f4');return n_,n_.copy(),'EPSG:%d'%K['epsg'],fo(x0-240,y1+240,120.,120.)
        sp.tempo=tempo
        try:
            r=streifen(lambda i0,i1:sp.spalten(z10[i0:i1],e10[i0:i1],from_origin(x0,y1-i0*Z10,Z10,Z10),K['epsg'],K['rgi'],B,res=Z10) if e10[i0:i1].any() else None,z10.shape,('stufe','winkel','kluft','quelle'));O.update(spalten=r['stufe'],spalten_richtung=np.where(r['stufe']>0,np.round((90-r['winkel'])%180),255).astype('u1'),randkluft=r['kluft'].astype('u1'),spalten_quelle=r['quelle'])
            print('Spalten km² je Stufe',[round(float((r['stufe']==i).sum())*Z10*Z10/1e6,1) for i in (1,2,3)],'Randkluft km',round(float(r['kluft'].sum())*Z10/1e3),'gemessen',round(float((r['quelle']==1).sum())/max(1,int(e10.sum()))*100),'%',flush=True);del r
        except Exception as e:print('Spalten gehen nicht',repr(e)[:300],flush=True)
    gy,gx=np.gradient(z10,Z10);s10=np.degrees(np.arctan(np.hypot(gx,gy)));sch=e10|((z10>K.get('schneegrenze',2900))&(s10<55));la,lo=(B[0]+B[2])/2,(B[1]+B[3])/2
    try:
        hw=float(np.percentile(z10[z10>K.get('schneegrenze',2900)],50)) if (z10>K.get('schneegrenze',2900)).any() else float(np.percentile(z10[::3,::3],95))
        r=streifen(lambda i0,i1:wind.wechten(z10[i0:i1],sch[i0:i1],Z10,la,lo,hoehe=hw) if sch[i0:i1].any() else None,z10.shape,('stufe','nach'),dict(nach=510.));r['woher'],r['staerke'],r['bestaendig']=wind.hauptwind(la,lo,hw)
        O.update(wechte=r['stufe'],wechte_richtung=np.where(r['stufe']>0,np.round(r['nach']%360/2)%180,255).astype('u1'));O['wind']=np.array([r['woher'],r['staerke'],r['bestaendig']],'f4');print('Wechten km Grat je Stufe',[round(float((r['stufe']==i).sum())*Z10*Z10/60/1e4,1) for i in (1,2,3)],'Hauptwind aus',round(float(r['woher'])),'Grad',flush=True)
        # was unter mittleren und großen Wechten liegt: Abbruch fällt auf die Seite, zu der sie überhängt
        for st,name in ((2,'wechte_mittel'),(3,'wechte_gross')):
            cnt=np.zeros((1,h,w),np.uint16);i10,j10=np.nonzero(r['stufe']==st)
            if len(i10):
                na=np.radians(r['nach'][i10,j10]);i25=np.clip((((i10+.5)*Z10+30*(-np.cos(na)))/C).astype(int),0,h-1);j25=np.clip((((j10+.5)*Z10+30*np.sin(na))/C).astype(int),0,w-1)      # 30 m zur Leeseite: Norden ist Zeile 0, also -cos nach oben
                gi,gj=(i10*Z10/100).astype(np.int64),(j10*Z10/100).astype(np.int64);key=np.full(z.size,-1,np.int64);key[i25*w+j25]=gi*100000+gj;zs4,zc4,_=zonen(key.reshape(h,w),1)      # je rund 100 m Grat eine Quelle
                L.faelle(h,w,zeiger(z),C,len(zs4)-1,zeiger(zs4),zeiger(zc4),40,1,zeiger(np.array([.30],'f4')),zeiger(np.array([700.],'f4')),zeiger(cnt),None,None,None,None,None,None,0,13+st,None,1)
            O[name]=np.minimum(cnt[0],255).astype('u1')
        del r
    except Exception as e:print('Wechten gehen nicht',repr(e)[:300],flush=True)
    np.savez_compressed(A+'gefahr.npz',**O);print('gespeichert',sorted(O),flush=True)
if __name__=='__main__':rechnen(sys.argv[1])
