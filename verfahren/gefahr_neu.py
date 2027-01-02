"""Nur die Gefahren einer fertigen Karte neu rechnen (KARTEN-S 8, Weg B): Lawinen und Eisschlag mit der Breite aus programm/gefahren.py.
    python3 verfahren/gefahr_neu.py rechne ORDNER [ORDNER ...] [--probe]   schreibt felder.mmf und massiv.json, --probe zeigt nur die Zahlen, --eis rechnet das Eis auf fertigen Karten noch einmal
    python3 verfahren/gefahr_neu.py anteile [ORDNER ...]                   trägt in law_richtung ein, wie viel aus welcher Richtung kommt (nach jedem Neubau einer Karte)
    python3 verfahren/gefahr_neu.py pruefe [ORDNER ...]                    Form, Grenzen und Angaben, Rückgabe 1 bei Fehlern
Braucht keine Rohdaten und keinen Schlüssel: Höhen und Feldnummern stehen in den Kacheln der Karte, Gletscher und Hänge in den Feldern.
Felder, Nummern, Nachbarn, Hänge (law_hang), Routen, Lager und alle anderen Werte bleiben, wie sie sind. Geändert werden nur law_1 bis law_4, law_richtung, serac, gefahr_law und gefahr_serac.
Lawinen: mit denselben Hängen einmal wie bisher und einmal breit, dazu kommt, was die Breite bringt. Karten mit gefahr_stand 8 haben das schon, ihre Lawinen bleiben unberührt.
Eisschlag (KARTEN-S 9): ganz neu aus dem Gelände der Karte, mit einer Größe je Abbruch (gefahren.eis_groessen). Werte dürfen sinken, aber nicht unter die Stufe, die die Recherche nennt (eis_belegt.json).
Was fertig ist, bleibt liegen (gefahr_stand 9)."""
import sys,os,json,math,glob,numpy as np
from scipy import sparse
H=os.path.dirname(os.path.abspath(__file__));P_=os.path.join(H,'programm');sys.path.insert(0,P_)
import gefahren as GF,packung
KP=os.environ.get('MM_FERTIG',os.path.join(H,'..','..','mountain-master-maps'))
ALT={None:None,100:np.array([0,25,50,100],'f4')}      # so breit war die Karte bisher, nach lawine_breit_m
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
_BEL=None
def belegt(name,n):
    """Stufe 1 bis 3 je Feld, wo die Recherche Eisschlag nennt (eis_belegt.json, aus der Karte vor KARTEN-S 8 und den Recherchen). Dort gilt wie in bau.py mindestens der Wert der Stufe"""
    global _BEL
    if _BEL is None:_BEL=json.load(open(os.path.join(H,'eis_belegt.json'),encoding='utf8'))
    lv=np.zeros(n,'u1')
    for s,f in _BEL.get(name,{}).items():lv[f]=int(s)
    return lv
def rechne(d,K=None,probe=False,schreiben=True,nochmal=False):
    K=K or {};kopf=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8'));fj=json.load(open(os.path.join(d,'felder.json'),encoding='utf8'));roh=bytearray(packung.felder_roh(d));n=fj['n'];stand=kopf.get('gefahr_stand')
    fest=bytes(roh);F={c['name']:np.frombuffer(fest,'<'+c['typ'],n,c['von']) for c in fj['spalten']}
    if stand==GF.GEFAHR_STAND and nochmal:stand=8      # nur das Eis, die Lawinen stehen schon
    if stand==GF.GEFAHR_STAND:print(kopf['ordner'],'ist schon gerechnet');return None
    if not ((F['law_hang']>0).any() or F['gletscher'].any() or K.get('eisbrueche')):print(kopf['ordner'],'ohne Lawinen und Eis');return None
    BA=ALT[kopf.get('lawine_breit_m')];lawinen_neu=stand!=8      # KARTEN-S 9 ändert nur den Eisschlag, die Lawinen von KARTEN-S 8 bleiben
    z,M,C=zellen(d,kopf);h,w=z.shape;gy,gx=np.gradient(z,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));L=GF.kern();summe=np.asarray(M.sum(1)).ravel();ng=summe>0
    # Felder ohne Punkte in den Kacheln sind Wandfelder: für sie gilt die Zelle, in der ihre Mitte liegt
    zi=np.clip((F['y']/C).astype(int),0,h-1)*w+np.clip((F['x']/C).astype(int),0,w-1)
    def mit(a):a=np.asarray(a,'f8').ravel();r=np.zeros(n);r[ng]=(M@a)[ng]/summe[ng];r[~ng]=a[zi[~ng]];return r
    neu={};zs,zc,zbit=haenge(F,M,s) if lawinen_neu else (np.zeros(1),None,None)
    if len(zs)>1:
        NA,RA=lawinen(L,z,C,zs,zc,zbit,BA);NN,RN=lawinen(L,z,C,zs,zc,zbit,GF.BREITE)
        for q in range(4):neu['law_%d'%(q+1)]=np.clip(F['law_%d'%(q+1)]+np.maximum(np.round(mit(NN[q])-mit(NA[q])),0),0,65535).astype('<u2')
        neu['law_richtung']=richtung(L,z,C,zs,zc,zbit,RN,F['law_richtung'],neu['law_4'],mit);fk=float(K.get('lawine_faktor',1));st=F['steil'].astype('f4');f=lambda G:bau_stufe(F['law_hang']>0,[np.asarray(G['law_%d'%q],'f8')*fk for q in range(1,5)],st,fk)
        neu['gefahr_law']=np.maximum(F['gefahr_law'],f(neu))      # belegte Stellen aus der Recherche stehen höher, als die Rechnung sagt, und bleiben
    eis=(np.asarray(M.T@F['gletscher'].astype('f4')).ravel()/np.maximum(np.asarray(M.sum(0)).ravel(),1)>.5).reshape(h,w)
    S,info=GF.eisschlag(L,dict(K,epsg=kopf['epsg']),dict(ziel=[0,0,kopf['ursprung'][0],0,0,kopf['ursprung'][1]]),z,s,eis,C) if (eis.any() or K.get('eisbrueche')) else (np.zeros((h,w),'f4'),{})
    G3=np.array(GF.SERAC_ANZEIGE);lv=belegt(kopf['ordner'],n);sv=np.maximum(mit(S),np.r_[0,G3*1.05][lv]).astype('<f4');sv[sv<1e-7]=0;neu['serac']=sv;neu['gefahr_serac']=np.select([sv>G3[2],sv>G3[1],sv>G3[0]],[3,2,1],0).astype('u1')
    for k,a in neu.items():
        c=next(c for c in fj['spalten'] if c['name']==k);b=a.astype('<'+c['typ']).tobytes();roh[c['von']:c['von']+len(b)]=b
    fertig=bytes(roh);N_={c['name']:np.frombuffer(fertig,'<'+c['typ'],n,c['von']) for c in fj['spalten']};an=lambda G:round(float(F['flaeche'][G['serac']>G3[0]].sum())/1e6,1)
    print('%s: %s, Eis öfter als einmal in 2.000 Tagen km² %s>%s, belegt %d Felder'%(kopf['ordner'],info.get('text','kein Eis'),an(F),an(N_),(lv>0).sum()),flush=True)
    if schreiben and not probe:
        t=os.path.join(d,'felder.mmf');open(t+'.neu','wb').write(packung.felder_packen(bytes(roh),fj['spalten'],n));os.replace(t+'.neu',t);stempel(d)
    return dict(vor=F,nach=N_,z=z,C=C,M=M,zi=zi,S=S,info=info)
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
        fehler=leer=0;K_=karten(sys.argv[2:])
        for d in K_:
            kopf=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8'));F=packung.felder(d);f=[]
            if not ((F['law_hang']>0).any() or F['gletscher'].any()):leer+=1;continue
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
