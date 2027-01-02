"""Nur die Gefahren einer fertigen Karte neu rechnen (KARTEN-S 8, Weg B): Lawinen und Eisschlag mit der Breite aus programm/gefahren.py.
    python3 verfahren/gefahr_neu.py rechne ORDNER [ORDNER ...] [--probe]   schreibt felder.mmf und massiv.json, --probe zeigt nur die Zahlen, --eis rechnet das Eis auf fertigen Karten noch einmal
    python3 verfahren/gefahr_neu.py anteile [ORDNER ...]                   trägt in law_richtung ein, wie viel aus welcher Richtung kommt (nach jedem Neubau einer Karte)
    python3 verfahren/gefahr_neu.py pruefe [ORDNER ...]                    Form, Grenzen und Angaben, Rückgabe 1 bei Fehlern
Braucht keine Rohdaten und keinen Schlüssel: Höhen und Feldnummern stehen in den Kacheln der Karte, Gletscher und Hänge in den Feldern.
Felder, Nummern, Nachbarn, Hänge (law_hang), Routen, Lager und alle anderen Werte bleiben, wie sie sind. Geändert werden nur law_1 bis law_4, law_richtung, serac, gefahr_law und gefahr_serac.
Lawinen: mit denselben Hängen einmal wie bisher und einmal breit, dazu kommt, was die Breite bringt. Karten mit gefahr_stand 8 haben das schon, ihre Lawinen bleiben unberührt.
Eisschlag (KARTEN-S 9): ganz neu aus dem Gelände der Karte, mit einer Größe je Abbruch (gefahren.eis_groessen). Werte dürfen sinken, aber nicht unter die Stufe, die die Recherche nennt (eis_belegt.json).
KARTEN-S 11: Mindestwerte aus der Recherche gelten für die ganze Stelle und nicht für jedes Feld (Eis und Steine, eis_belegt.json und stein_belegt.json), Wechten fallen so weit wie ihr Rauminhalt reicht, steile Felder in leichten Abschnitten sind auf Karten aus dem alten Programm so schwer wie auf allen anderen (fels_neu).
Was fertig ist, bleibt liegen (gefahr_stand 11)."""
import sys,os,json,math,glob,numpy as np
from scipy import sparse
H=os.path.dirname(os.path.abspath(__file__));P_=os.path.join(H,'programm');sys.path.insert(0,P_)
import gefahren as GF,packung
KP=os.environ.get('MM_FERTIG',os.path.join(H,'..','..','mountain-master-maps'))
ALT={None:None,100:np.array([0,25,50,100],'f4')}      # so breit war die Karte bisher, nach lawine_breit_m
GRAD_ALT=lambda K:bool(K) and not (K.get('landschaft') or K.get('felsen'))      # Karten aus dem alten Programm (verfahren/bau.py), das die Regel in fels_neu noch nicht kannte. Klettergärten ohne Konfig haben ihre Grade je Seillänge und bleiben
GEAENDERT=('law_1','law_2','law_3','law_4','law_richtung','serac','gefahr_law','gefahr_serac')
def konfigs():
    o={}
    for p in glob.glob(os.path.join(H,'konfig','massiv_*.json')):
        try:k=json.load(open(p,encoding='utf8'))
        except ValueError:continue
        if k.get('ordner'):o.setdefault(k['ordner'],k)
    return o
def zellen(d,kopf):
    """z je Zelle von rund 25 m und wie viele Punkte jedes Felds in jeder Zelle liegen (Felder mal Zellen)"""
    K=packung.Kacheln(d,kopf);st=kopf['pyramide']['stufen'];S=len(st)-1;res=kopf['raster']['res'];nx,ny=kopf['raster']['nx'],kopf['raster']['ny'];k=max(1,int(round(25/res)));n=packung.KACHEL;w,h=nx//k,ny//k
    zs,zn=np.zeros(h*w),np.zeros(h*w);teile=[];da=lambda s,X,Y:os.path.exists(os.path.join(d,'gelaende','%d_%d_%d.mmk'%(s,X,Y)))
    for Y in range(math.ceil(ny/n)):
        for X in range(math.ceil(nx/n)):
            s=S;x,y=X,Y
            while s>0 and not da(s,x,y):s-=1;x//=2;y//=2
            if not da(s,x,y):continue
            f=2**(S-s);z,ids=K(s,x,y);a,b=Y*n-y*n*f,X*n-x*n*f;j=(b+np.arange(n))/f;i=(a+np.arange(n))/f
            if f==1:z,ids=z[:n,:n],ids[:n,:n]
            else:
                i0,j0=i.astype(int),j.astype(int);u,v=(i-i0)[:,None],(j-j0)[None];i1,j1=np.minimum(i0+1,n),np.minimum(j0+1,n);ids=ids[np.ix_(np.round(i).astype(int),np.round(j).astype(int))]
                z=(z[np.ix_(i0,j0)]*(1-v)+z[np.ix_(i0,j1)]*v)*(1-u)+(z[np.ix_(i1,j0)]*(1-v)+z[np.ix_(i1,j1)]*v)*u
            I,J=(Y*n+np.arange(n))//k,(X*n+np.arange(n))//k;iok,jok=(I<h)&(Y*n+np.arange(n)<ny),(J<w)&(X*n+np.arange(n)<nx)
            if not iok.any() or not jok.any():continue
            c=(I[iok][:,None]*w+J[jok][None]).ravel();z=z[np.ix_(iok,jok)].ravel();g=ids[np.ix_(iok,jok)].ravel().astype(np.int64)
            zs+=np.bincount(c,z,h*w);zn+=np.bincount(c,None,h*w);m=g<kopf['felder'];q,an=np.unique(g[m]*(h*w)+c[m],return_counts=True);teile.append((q,an.astype('f4')))
    q=np.concatenate([t[0] for t in teile]);M=sparse.csr_matrix((np.concatenate([t[1] for t in teile]),(q//(h*w),q%(h*w))),shape=(kopf['felder'],h*w));z=np.where(zn>0,zs/np.maximum(zn,1),np.nan)
    if np.isnan(z).any():z[np.isnan(z)]=np.nanmin(z)
    return z.reshape(h,w).astype('f4'),M,float(k*res)
def haenge(F,M,s):
    """Dieselben Hänge wie auf der Karte: Zellen, die überwiegend in einem Feld des Hangs liegen und steil genug sind"""
    lh=F['law_hang'].astype(np.int64);nr,inv=np.unique(lh,return_inverse=True);C=M.tocsc();A=sparse.csr_matrix((np.ones(len(lh),'f4'),(inv,np.arange(len(lh)))),shape=(len(nr),len(lh)));B=(A@C).tocsc();hang=np.zeros(C.shape[1],np.int64)
    sp=np.repeat(np.arange(B.shape[1]),np.diff(B.indptr));o=np.lexsort((B.data,sp));letzte=np.r_[sp[o][1:]!=sp[o][:-1],True] if len(o) else np.zeros(0,bool);hang[sp[o][letzte]]=B.indices[o][letzte]
    if not (lh>0).any():return np.zeros(1,np.int64),np.zeros(0,np.int32),np.zeros(0,'u1')
    nul=int(np.flatnonzero(nr==0)[0]) if (nr==0).any() else -1;key=np.where(hang==nul,-1,hang) if nul>=0 else hang;st=(s.ravel()>=29)&(s.ravel()<=56);voll=key.copy();key=np.where(st,key,-1)
    fehlt=np.setdiff1d(np.unique(voll[voll>=0]),np.unique(key[key>=0]));m=np.isin(voll,fehlt);key[m]=voll[m];zs,zc,ks=GF.zonen(key,1)
    r=np.radians(F['richtung'].astype('f8')*2);ok=(F['richtung']!=255)*F['flaeche'];si=np.bincount(inv,np.sin(r)*ok,len(nr));co=np.bincount(inv,np.cos(r)*ok,len(nr));v=np.floor((np.degrees(np.arctan2(si,co))+360+45)/90).astype(int)%4
    return zs,zc,(1<<(v[ks]*2)).astype('u1')
def lawinen(L,z,C,zs,zc,zbit,BR):
    h,w=z.shape;N=np.zeros((4,h,w),np.uint16);RI=np.zeros((h,w),'u1');p=GF.zeiger
    L.faelle(h,w,p(z),C,len(zs)-1,p(zs),p(zc),GF.NP,4,p(GF.MU),p(GF.MD),p(N),p(zbit),p(RI),None,None,None,None,2,7,p(GF.TA),max(1,int(round(GF.KMIN*C/25))),p(BR),None);return N,RI
def richtung(L,z,C,zs,zc,zbit,RN,bits,law4,mit):
    """Woher die Lawinen kommen. Bisher zählten nur Bahnen bis zur großen Stufe. Wohin nur die sehr große reicht, gilt deren Richtung, sonst hielte das Spiel die Stelle für sicher (Richtung 0 heißt dort keine Lawine)"""
    o=bits.copy()
    o=((o|(o>>1))&0x55).astype('u1')      # hier zählt nur, ob etwas kommt
    for b in (0,2,4,6):o|=(mit((RN>>b)&1)>.3).astype('u1')<<b
    for R_ in (None,RN):
        leer=(o==0)&(law4>0)
        if not leer.any():break
        if R_ is None:R_=GF.richtung_sehr_gross(L,z,C,zs,zc,zbit)
        a=np.array([mit((R_>>b)&1) for b in (0,2,4,6)]);m=a.max(0);o|=np.where(leer,sum(((a[i]>=np.maximum(.5*m,1e-9)).astype('u1')<<b) for i,b in enumerate((0,2,4,6))),0).astype('u1')
    return o
def stempel(d):
    """Nur die zwei Angaben in massiv.json setzen, der übrige Text bleibt Zeichen für Zeichen"""
    import re
    p=os.path.join(d,'massiv.json');a=open(p,encoding='utf8').read()
    for k in ('lawine_breit_m','gefahr_stand'):a=re.sub(r',\s*"%s":\s*[^,}\s]+(?=\s*\})'%k,'',re.sub(r'"%s":\s*[^,}\s]+,\s*'%k,'',a))
    m=re.search(r'"raster":(\s*)',a);zw=re.search(r'\s*$',a[:m.start()]).group(0);a=a[:m.start()]+'"lawine_breit_m":%s%d,%s"gefahr_stand":%s%d,%s'%(m.group(1),GF.BREIT_M,zw,m.group(1),GF.GEFAHR_STAND,zw)+a[m.start():]
    json.loads(a);open(p,'w',encoding='utf8').write(a)
_BEL={}
def belegt(name,n,was='eis'):
    """Mindestwert je Feld, wo die Recherche Eisschlag oder Steinschlag nennt (eis_belegt.json, stein_belegt.json). Je Stelle steht dort Stufe, Länge in Metern und die Felder.
    Der Wert der Stufe gilt für einen Abbruch oder eine Bahn an der ganzen Stelle (KARTEN-S 11), ein einzelner Punkt bekommt davon so viel, wie die Bahn breit ist"""
    if was not in _BEL:_BEL[was]=json.load(open(os.path.join(H,was+'_belegt.json'),encoding='utf8'))
    w=np.array(GF.SERAC_ANZEIGE if was=='eis' else STEIN_STUFE)*1.05;b=GF.STELLE_EIS_M if was=='eis' else GF.STELLE_STEIN_M;o=np.zeros(n)
    for s,la,f in _BEL[was].get(name,[]):o[f]=w[s-1]*GF.stelle_anteil(la,b)
    return o
STEIN_STUFE=(.01,.04,.12);STEIN_FEST=(.005,.025,.12,.5)      # wie in programm/bau.py
def fenster(d,kopf,K,x0,x1,y0,y1):
    """Höhen und Feldnummern in voller Auflösung für ein Rechteck (Meter), None wo keine Karte ist"""
    res=kopf['raster']['res'];q=packung.KACHEL;S=len(kopf['pyramide']['stufen'])-1;i0,i1,j0,j1=int(y0/res),int(y1/res),int(x0/res),int(x1/res);z=np.full((i1-i0,j1-j0),np.nan,'f4');fe=np.full(z.shape,-1,np.int64)
    for Y in range(i0//q,(i1-1)//q+1):
        for X in range(j0//q,(j1-1)//q+1):
            s,x,y=S,X,Y
            while s>=0 and not os.path.exists(os.path.join(d,'gelaende','%d_%d_%d.mmk'%(s,x,y))):s-=1;x//=2;y//=2
            if s<0:continue
            a,b=K(s,x,y);f=2**(S-s);i=(Y*q-y*q*f+np.arange(q))/f;j=(X*q-x*q*f+np.arange(q))/f;i_,j_=i.astype(int),j.astype(int);u,v=(i-i_)[:,None],(j-j_)[None];i2,j2=np.minimum(i_+1,a.shape[0]-1),np.minimum(j_+1,a.shape[1]-1)
            zz=(a[np.ix_(i_,j_)]*(1-v)+a[np.ix_(i_,j2)]*v)*(1-u)+(a[np.ix_(i2,j_)]*(1-v)+a[np.ix_(i2,j2)]*v)*u;bb=b[np.ix_(np.round(i).astype(int),np.round(j).astype(int))];A0,A1,B0,B1=max(Y*q,i0),min(Y*q+q,i1),max(X*q,j0),min(X*q+q,j1)
            z[A0-i0:A1-i0,B0-j0:B1-j0]=zz[A0-Y*q:A1-Y*q,B0-X*q:B1-X*q];fe[A0-i0:A1-i0,B0-j0:B1-j0]=bb[A0-Y*q:A1-Y*q,B0-X*q:B1-X*q]
    return z,fe,res
def stein_neu(d,kopf,F,L):
    """Steinschlag an belegten Stellen (KARTEN-S 11): was das Gelände ergibt, wie steinlast in programm/bau.py gerechnet, mindestens der Wert der Stelle. Alle anderen Felder bleiben, wie sie sind"""
    import ctypes
    from scipy import ndimage as ndi
    n=len(F['x']);mind=belegt(kopf['ordner'],n,'stein');f=np.flatnonzero(mind>0);neu=F['stein'].copy();st=F['gefahr_stein'].copy()
    if not len(f):return {}
    P=ctypes.c_void_p;L.steinschlag.argtypes=[ctypes.c_int,ctypes.c_int,P,ctypes.c_float,P,P,ctypes.c_int,ctypes.c_uint32];K=packung.Kacheln(d,kopf);r=kopf['raster'];X1,Y1=r['nx']*r['res'],r['ny']*r['res'];G=500.;RAND=1200.
    g=np.zeros((int(Y1/G)+1,int(X1/G)+1),bool);g[(F['y'][f]/G).astype(int),(F['x'][f]/G).astype(int)]=1;lab,_=ndi.label(g,np.ones((3,3)));lf=lab[(F['y'][f]/G).astype(int),(F['x'][f]/G).astype(int)];R_=np.zeros(n)
    for c in np.unique(lf):
        q=f[lf==c];x0,x1=max(0,F['x'][q].min()-RAND),min(X1,F['x'][q].max()+RAND);y0,y1=max(0,F['y'][q].min()-RAND),min(Y1,F['y'][q].max()+RAND);z,fe,res=fenster(d,kopf,K,x0,x1,y0,y1)
        if np.isnan(z).all():continue
        z=np.ascontiguousarray(np.where(np.isnan(z),np.nanmin(z),z).astype('f4'));ok=(fe>=0)&(fe<n);fi=np.where(ok,fe,0);gy,gx=np.gradient(z,res);s=np.degrees(np.arctan(np.hypot(gx,gy)))
        gew=(np.where(ok&(F['boden'][fi]==0)&(s>45),np.clip((s-40)/20,.25,1.5),0)*np.array(STEIN_FEST)[np.minimum(F['fest'][fi],3)]*res*25/5000.).astype('f4');R=np.zeros(z.shape,'f4');L.steinschlag(z.shape[0],z.shape[1],GF.zeiger(z),res,GF.zeiger(gew),GF.zeiger(R),6,7)
        an=np.bincount(fi[ok],minlength=n);su=np.bincount(fi[ok],R[ok].astype('f8'),n);i=np.clip(((F['y'][q]-int(y0/res)*res)/res).astype(int),2,z.shape[0]-3);j=np.clip(((F['x'][q]-int(x0/res)*res)/res).astype(int),2,z.shape[1]-3)
        R_[q]=np.where(an[q]>0,su[q]/np.maximum(an[q],1),[R[a-2:a+3,b-2:b+3].mean() for a,b in zip(i,j)])      # Wandfelder liegen nicht im Raster, für sie gilt die Umgebung ihrer Mitte
    v=np.minimum(np.maximum(R_[f],mind[f]),F['stein'][f]);neu[f]=v;st[f]=np.digitize(v,STEIN_STUFE);return dict(stein=neu.astype('<f4'),gefahr_stein=st.astype('u1'))
def wechten10(d,kopf,F,K):
    """Wo Wechten hängen, auf rund 10 m wie beim Bau der Karte (gefahren.py, werkzeug/wind.py mit dem gemessenen Wind): Stufe, Richtung, Höhe und Gitterweite. An den Gratfeldern selbst ändert das nichts"""
    sys.path.insert(0,os.path.join(H,'..','werkzeug'));import wind
    from pyproj import Transformer
    kk=packung.Kacheln(d,kopf);r=kopf['raster'];res=r['res'];k=max(1,int(round(10/res)));Z=float(k*res);h,w=r['ny']//k,r['nx']//k;z=np.full((h,w),np.nan,'f4');e=np.zeros((h,w),bool);B=packung.KACHEL*4;B-=B%k;n=len(F['x'])
    for y in range(0,h*k,B):
        for x in range(0,w*k,B):
            a,b,_=fenster(d,kopf,kk,x*res+res/2,(min(x+B,w*k)+.5)*res,y*res+res/2,(min(y+B,h*k)+.5)*res);hh,ww=a.shape[0]//k,a.shape[1]//k;b=b[k//2::k,k//2::k]
            z[y//k:y//k+hh,x//k:x//k+ww]=a.reshape(hh,k,ww,k).mean((1,3));e[y//k:y//k+hh,x//k:x//k+ww]=(b>=0)&(b<n)&(F['gletscher'][np.clip(b,0,n-1)]>0)
    z[np.isnan(z)]=np.nanmin(z);sg=K.get('schneegrenze',kopf.get('schneegrenze') or 2900);ho=z[::5,::5];hw=float(np.percentile(ho[ho>sg],50)) if (ho>sg).any() else float(np.percentile(ho,95))
    lo,la=Transformer.from_crs(kopf['epsg'],4326,always_xy=True).transform(kopf['ursprung'][0]+kopf['groesse'][0]/2,kopf['ursprung'][1]-kopf['groesse'][1]/2);st=np.zeros(z.shape,'u1');na=np.zeros(z.shape,'f4');ST,RD=1000,50
    for r0 in range(0,h,ST):
        r1=min(r0+ST,h);a0,a1=max(r0-RD,0),min(r1+RD,h);zt=z[a0:a1];gy,gx=np.gradient(zt,Z);s=np.degrees(np.arctan(np.hypot(gx,gy)));q=wind.wechten(zt,e[a0:a1]|((zt>sg)&(s<55)),Z,la,lo,hoehe=hw);st[r0:r1]=q['stufe'][r0-a0:r1-a0];na[r0:r1]=q['nach'][r0-a0:r1-a0]
    return st,na,z,Z
def fels_neu(d,F,nur_pruefen=False):
    """Ein steiles Feld in einem leichten Abschnitt ist mindestens so schwer wie seine Steilheit (ab 60 Grad 3, ab 66 Grad 4, ab 75 Grad 5), höchstens so schwer wie die leichteste Route, die darüber führt.
    Dieselbe Regel wie in programm/bau.py (bod). Karten aus dem alten Programm kannten sie nicht, dort bekam jedes Feld nur den Wert des Abschnitts, am Hörnligrat also fast überall 2 (KARTEN-S 11)"""
    sys.path.insert(0,P_)
    import wanderwege as WW
    R=json.load(open(os.path.join(d,'routen.json'),encoding='utf8'));R=R if isinstance(R,list) else R['routen'];wf,we,weg={},{},{}
    for r in R:
        for b in (r.get('abschnitte') or []) if r.get('felder') else []:
            if WW.ist_weg(b):
                for f in r['felder'][max(0,b['felder_von']):b['felder_bis']+1]:weg[f]=min(weg.get(f,99),max(2,WW.wert(b)))      # auf einem eingetragenen Weg geht man (FIX-13 Teil E)
        for f in r.get('felder') or []:
            a,b=int(r.get('wert_fels') or 0),int(r.get('wert_eis') or 0);wf[f]=min(wf.get(f,99),a);we[f]=min(we.get(f,99),b)
    N={k:F[k].copy() for k in ('fels','eis','griffe','haken','baustein','anteil_eis','boden')};g_=0
    GR=lambda st:np.select([st<=35,st<=45,st<=60,st<68,st<=75,st<83,st<=89.5],[1,2,3,4,5,6,7],8)
    for f in wf:
        if F['art'][f]!=2:continue
        st=int(F['steil'][f]);bod=min(weg.get(f,9),3 if 60<=st<66 else 4 if 66<=st<75 else 5 if st>=75 else 0);af,ae=int(F['fels'][f]),int(F['eis'][f]);w0,e0=wf[f],we[f]
        if max(af,ae)>=bod or max(w0,e0)<=max(af,ae):continue
        firn=F['boden'][f] in (4,5)
        if (firn and e0>ae) or w0<=af:na,ne=af,min(bod,e0)
        else:na,ne=min(bod,w0),ae
        if max(na,ne)<=max(af,ae):continue
        if nur_pruefen:
            g_+=max(af,ae)<min(bod,e0 if firn and e0 else w0);continue      # was im ersten Durchgang im Eis schwerer wurde, bleibt dort
        g_+=1;b=int(N['baustein'][f]);N['fels'][f]=na;N['eis'][f]=ne
        if na==0:
            if b not in range(1,10):b=6 if st>=50 else 4
            if b==4 and st>=55:b=6
            if b<=6 and not firn:N['boden'][f]=4
            N['griffe'][f]=0;N['haken'][f]=0;N['anteil_eis'][f]=100
        else:
            if ne>0:
                if not firn and not F['gletscher'][f] and b not in (7,8,9,19):b=19
                N['anteil_eis'][f]=50
            else:
                N['anteil_eis'][f]=0
                if b in (0,1,2,3,4,5,6,7,8,9,19):b=10
                if firn:N['boden'][f]=0
            if b==10 and (na>=4 or st>75):b=16
            N['griffe'][f]=1+min(range(5),key=lambda q:abs(int(np.clip(GR(st)+(-2,-1,0,1,2)[q],1,8))-na)+.01*abs(q+1-3))
        N['baustein'][f]=b
    return N if g_ and not nur_pruefen else {},g_
def rechne(d,K=None,probe=False,schreiben=True,nochmal=False):
    K=K or {};kopf=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8'));fj=json.load(open(os.path.join(d,'felder.json'),encoding='utf8'));roh=bytearray(packung.felder_roh(d));n=fj['n'];stand=kopf.get('gefahr_stand')
    fest=bytes(roh);F={c['name']:np.frombuffer(fest,'<'+c['typ'],n,c['von']) for c in fj['spalten']}
    if stand==GF.GEFAHR_STAND and nochmal:stand=8      # nur das Eis, die Lawinen stehen schon
    if stand==GF.GEFAHR_STAND:print(kopf['ordner'],'ist schon gerechnet');return None
    kalt=bool((F['law_hang']>0).any() or F['gletscher'].any() or K.get('eisbrueche'));eis_neu=kalt and stand!=9 or kopf['ordner'] in _eisnamen() or nochmal;we_=F['wechte_mittel'].any() or F['wechte_gross'].any()
    BA=ALT[kopf.get('lawine_breit_m')];lawinen_neu=kalt and stand not in (8,9)      # KARTEN-S 9 und 11 ändern nichts an den Lawinen
    L=GF.kern();neu=stein_neu(d,kopf,F,L);fn,gr_=fels_neu(d,F) if GRAD_ALT(K) else ({},0);neu.update(fn);info={};S=None
    if not (eis_neu or we_ or lawinen_neu):return fertig(d,kopf,fj,roh,F,neu,info,gr_,schreiben and not probe,kalt)
    z,M,C=zellen(d,kopf);h,w=z.shape;gy,gx=np.gradient(z,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));summe=np.asarray(M.sum(1)).ravel();ng=summe>0
    # Felder ohne Punkte in den Kacheln sind Wandfelder: für sie gilt die Zelle, in der ihre Mitte liegt
    zi=np.clip((F['y']/C).astype(int),0,h-1)*w+np.clip((F['x']/C).astype(int),0,w-1)
    def mit(a):a=np.asarray(a,'f8').ravel();r=np.zeros(n);r[ng]=(M@a)[ng]/summe[ng];r[~ng]=a[zi[~ng]];return r
    zs,zc,zbit=haenge(F,M,s) if lawinen_neu else (np.zeros(1),None,None)
    if len(zs)>1:
        NA,RA=lawinen(L,z,C,zs,zc,zbit,BA);NN,RN=lawinen(L,z,C,zs,zc,zbit,GF.BREITE)
        for q in range(4):neu['law_%d'%(q+1)]=np.clip(F['law_%d'%(q+1)]+np.maximum(np.round(mit(NN[q])-mit(NA[q])),0),0,65535).astype('<u2')
        neu['law_richtung']=richtung(L,z,C,zs,zc,zbit,RN,F['law_richtung'],neu['law_4'],mit);fk=float(K.get('lawine_faktor',1));st=F['steil'].astype('f4');f=lambda G:bau_stufe(F['law_hang']>0,[np.asarray(G['law_%d'%q],'f8')*fk for q in range(1,5)],st,fk)
        neu['gefahr_law']=np.maximum(F['gefahr_law'],f(neu))      # belegte Stellen aus der Recherche stehen höher, als die Rechnung sagt, und bleiben
    if eis_neu:
        eis=(np.asarray(M.T@F['gletscher'].astype('f4')).ravel()/np.maximum(np.asarray(M.sum(0)).ravel(),1)>.5).reshape(h,w)
        S,info=GF.eisschlag(L,dict(K,epsg=kopf['epsg']),dict(ziel=[0,0,kopf['ursprung'][0],0,0,kopf['ursprung'][1]]),z,s,eis,C) if (eis.any() or K.get('eisbrueche')) else (np.zeros((h,w),'f4'),{})
        G3=np.array(GF.SERAC_ANZEIGE);sv=np.maximum(mit(S),belegt(kopf['ordner'],n)).astype('<f4');sv[sv<1e-7]=0;neu['serac']=sv;neu['gefahr_serac']=np.select([sv>G3[2],sv>G3[1],sv>G3[0]],[3,2,1],0).astype('u1')
    if we_:
        st_,nach,z10,Z=wechten10(d,kopf,F,K)
        for s_,name in ((2,'wechte_mittel'),(3,'wechte_gross')):
            i_,j_=np.nonzero(st_==s_);N_=mit(GF.wechtenfall(L,z,C,(j_+.5)*Z,(i_+.5)*Z,z10[i_,j_],nach[i_,j_],s_==3)) if len(i_) else np.zeros(n);neu[name]=np.minimum(np.round(N_),255).astype('u1');info[name]=(int((F[name]>0).sum()),int((neu[name]>0).sum()))
    o=fertig(d,kopf,fj,roh,F,neu,info,gr_,schreiben and not probe,kalt);return dict(o,z=z,C=C,M=M,zi=zi,S=S)
def _eisnamen():belegt('',1);return _BEL['eis']
def fertig(d,kopf,fj,roh,F,neu,info,gr_,schreiben,kalt):
    n=fj['n'];G3=GF.SERAC_ANZEIGE
    for k,a in neu.items():
        c=next(c for c in fj['spalten'] if c['name']==k);b=np.asarray(a).astype('<'+c['typ']).tobytes();assert len(b)==n*np.dtype(c['typ']).itemsize;roh[c['von']:c['von']+len(b)]=b
    neu_=bytes(roh);N_={c['name']:np.frombuffer(neu_,'<'+c['typ'],n,c['von']) for c in fj['spalten']};an=lambda G:round(float(F['flaeche'][G['serac']>G3[0]].sum())/1e6,1);we=' '.join('%s %d>%d'%(k[7:],*info[k][:2]) for k in ('wechte_mittel','wechte_gross') if k in info)
    print('%s: %s, Eis km² %s>%s, Wechten %s, Steine %d Felder, schwerer %d'%(kopf['ordner'],info.get('text','Eis bleibt'),an(F),an(N_),we or 'keine',(N_['stein']!=F['stein']).sum(),gr_),flush=True)
    if schreiben:
        if neu:t=os.path.join(d,'felder.mmf');open(t+'.neu','wb').write(packung.felder_packen(neu_,fj['spalten'],n));os.replace(t+'.neu',t)
        if kalt:stempel(d)
    return dict(vor=F,nach=N_,info=info)
def nur_richtung(d):
    """Trägt auf einer schon gerechneten Karte nur die fehlenden Richtungen nach"""
    kopf=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8'));fj=json.load(open(os.path.join(d,'felder.json'),encoding='utf8'));roh=bytearray(packung.felder_roh(d));n=fj['n'];fest=bytes(roh);F={c['name']:np.frombuffer(fest,'<'+c['typ'],n,c['von']) for c in fj['spalten']}
    leer=(F['law_richtung']==0)&(F['law_4']>0)
    if kopf.get('gefahr_stand')!=GF.GEFAHR_STAND or not leer.any():return
    z,M,C=zellen(d,kopf);h,w=z.shape;gy,gx=np.gradient(z,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));L=GF.kern();summe=np.asarray(M.sum(1)).ravel();ng=summe>0;zi=np.clip((F['y']/C).astype(int),0,h-1)*w+np.clip((F['x']/C).astype(int),0,w-1)
    def mit(a):a=np.asarray(a,'f8').ravel();r=np.zeros(n);r[ng]=(M@a)[ng]/summe[ng];r[~ng]=a[zi[~ng]];return r
    zs,zc,zbit=haenge(F,M,s)
    if len(zs)<2:return
    o=richtung(L,z,C,zs,zc,zbit,np.zeros((h,w),'u1'),F['law_richtung'],F['law_4'],mit);c=next(c for c in fj['spalten'] if c['name']=='law_richtung');roh[c['von']:c['von']+n]=o.tobytes()
    t=os.path.join(d,'felder.mmf');open(t+'.neu','wb').write(packung.felder_packen(bytes(roh),fj['spalten'],n));os.replace(t+'.neu',t);print('%s: ohne Richtung %d, jetzt %d'%(kopf['ordner'],leer.sum(),((o==0)&(F['law_4']>0)).sum()),flush=True)
def anteile(d):
    """Schreibt in law_richtung, wie viel aus Nord, Ost, Süd und West kommt (WETTER Punkt 3): je zwei Bit, 0 nichts, 1 wenig, 2 mehr, 3 am meisten, im Verhältnis 1 zu 3 zu 9. Sonst bleibt alles, wie es ist. Wo schon Anteile stehen, geschieht nichts.
    Gezählt werden mit denselben Hängen und Bahnen die Treffer jeder Richtung, gemittelt über die vier Stufen."""
    kopf=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8'));fj=json.load(open(os.path.join(d,'felder.json'),encoding='utf8'));roh=bytearray(packung.felder_roh(d));n=fj['n'];fest=bytes(roh);F={c['name']:np.frombuffer(fest,'<'+c['typ'],n,c['von']) for c in fj['spalten']};bits=F['law_richtung']
    if not (bits>0).any() or (bits&0xAA).any():return None
    z,M,C=zellen(d,kopf);h,w=z.shape;gy,gx=np.gradient(z,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));L=GF.kern();summe=np.asarray(M.sum(1)).ravel();ng=summe>0;zi=np.clip((F['y']/C).astype(int),0,h-1)*w+np.clip((F['x']/C).astype(int),0,w-1)
    def mit(a):a=np.asarray(a,'f8').ravel();r=np.zeros(n);r[ng]=(M@a)[ng]/summe[ng];r[~ng]=a[zi[~ng]];return r
    zs,zc,zbit=haenge(F,M,s);T=np.zeros((4,4,n))      # Richtung, Stufe, Feld
    for i,b in enumerate((1,4,16,64)):
        q=np.flatnonzero(zbit==b)
        if not len(q):continue
        la=np.diff(zs)[q];zs_=np.r_[0,np.cumsum(la)].astype(zs.dtype);zc_=np.concatenate([zc[zs[k]:zs[k+1]] for k in q]).astype(zc.dtype);N,_=lawinen(L,z,C,zs_,zc_,zbit[q],GF.BREITE)
        for l in range(4):T[i,l]=mit(N[l])
    ganz=T.sum(0);A=np.where(ganz>0,T/np.maximum(ganz,1e-12),0).sum(1);A=A/np.maximum(A.sum(0),1e-12);m=A.max(0);da=(bits>0)&(m>0);v=A/np.maximum(m,1e-12);g=np.select([v>=3**-.5,v>=3**-1.5,(v>=.03)|(((bits[None]>>np.array([0,2,4,6])[:,None])&1)>0)],[3,2,1],0).astype('u1')
    neu=np.where(da,sum(g[i]<<(2*i) for i in range(4)),bits).astype('u1');c=next(c for c in fj['spalten'] if c['name']=='law_richtung');roh[c['von']:c['von']+n]=neu.tobytes();t=os.path.join(d,'felder.mmf');open(t+'.neu','wb').write(packung.felder_packen(bytes(roh),fj['spalten'],n));os.replace(t+'.neu',t)
    G_=np.array([0,1,3,9.]);X=np.array([G_[(neu>>(2*i))&3] for i in range(4)]);X=X/np.maximum(X.sum(0),1);U=np.array([(bits>>(2*i))&1 for i in range(4)],float);U=U/np.maximum(U.sum(0),1);f=lambda B:' '.join('%2.0f'%(100*x) for x in B[:,da].mean(1)) if da.any() else ''
    print('%s: gezählt N O S W %s, jetzt %s, vorher %s, Abstand im Mittel %.2f statt %.2f'%(kopf['ordner'],f(A),f(X),f(U),np.abs(X-A)[:,da].sum(0).mean()/2 if da.any() else 0,np.abs(U-A)[:,da].sum(0).mean()/2 if da.any() else 0),flush=True);return dict(A=A,neu=neu,vor=bits)
def bau_stufe(im_hang,law,steil,eigen):
    """Stufe der Anzeige, dieselbe Rechnung wie lawine_stufe in programm/bau.py"""
    A,V,U,G=np.array([.433,.406,.129,.032]),np.array([1e-5,1e-4,1e-3,1e-2]),np.array([1/20000,1/5000,1/1000,1/200]),(.15,.4,1.);hf=np.select([steil<30,steil<35,steil<40,steil<50],[0,.25,1,2],.5);v=A*V
    e=150*(sum(v[q]*law[q] for q in range(4))+eigen*(np.where(im_hang,hf-1,0)*v.sum()+np.where(im_hang,hf,0)*(A*U).sum()));return np.select([e>=G[2],e>=G[1],e>=G[0]],[3,2,1],0).astype('u1')
def karten(a):return [x if os.path.isdir(x) else os.path.join(KP,x) for x in a if not x.startswith('--')] or sorted(os.path.dirname(x) for x in glob.glob(os.path.join(KP,'massiv_*','massiv.json')))
if __name__=='__main__':
    was=sys.argv[1] if len(sys.argv)>1 else ''
    if was=='rechne':
        KO=konfigs()
        for d in karten(sys.argv[2:]):rechne(d,KO.get(os.path.basename(d.rstrip('/'))),'--probe' in sys.argv,nochmal='--eis' in sys.argv)
    elif was=='anteile':
        for d in karten(sys.argv[2:]):anteile(d)
    elif was=='richtung':
        for d in karten(sys.argv[2:]):nur_richtung(d)
    elif was=='pruefe':
        fehler=leer=0;K_=karten(sys.argv[2:]);KO_=konfigs()
        for d in K_:
            kopf=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8'));F=packung.felder(d);f=[];n=len(F['x'])
            # KARTEN-S 11: der Mindestwert steht drin, aber auf einer langen Stelle nicht mehr voll auf jedem Feld, und steile Felder auf alten Karten haben ihren Grad
            for was,sp in (('eis','serac'),('stein','stein')):
                b=belegt(kopf['ordner'],n,was)
                if (F[sp]<b*.999).any():f.append('Mindestwert fehlt (%s)'%was)
            if (b>0).sum()>20 and (F['stein'][b>0]>=STEIN_STUFE[1]*1.0499).mean()>.9:f.append('Steine: voller Wert auf jedem Feld')
            if GRAD_ALT(KO_.get(kopf['ordner'],{})) and fels_neu(d,F,True)[1]:f.append('steile Felder zu leicht')
            if not ((F['law_hang']>0).any() or F['gletscher'].any()):
                leer+=1;fehler+=len(f)
                if f:print(os.path.basename(d.rstrip('/')),', '.join(f))
                continue
            if kopf.get('lawine_breit_m')!=GF.BREIT_M or kopf.get('gefahr_stand')!=GF.GEFAHR_STAND:f.append('alte Breite')
            if len(F['x'])!=kopf['felder']:f.append('Zahl der Felder')
            if not np.isfinite(F['serac']).all() or F['serac'].min()<0:f.append('Eisschlag ungültig')
            if (F['law_hang']>0).any() and not (F['law_4'][F['law_hang']>0]>0).mean()>.95:f.append('Hänge ohne Lawine')
            if ((F['law_4']>0)&(F['law_richtung']==0)).sum()>.02*max(1,(F['law_4']>0).sum()):f.append('Lawine ohne Richtung')
            if (F['law_richtung']>0).any() and not (F['law_richtung']&0xAA).any():f.append('Richtung ohne Anteile')
            fehler+=len(f)
            if f:print(os.path.basename(d.rstrip('/')),', '.join(f))
        print('%d Karten, davon %d ohne Lawinen und Eis, %d Fehler'%(len(K_),leer,fehler));sys.exit(1 if fehler else 0)
    else:print(__doc__)
