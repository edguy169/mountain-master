"""Formregeln fuer Felder (Konzept P105, REGELN Abschnitt 2), gemeinsam fuer bau.py und pruefen.py.
- keine Felder in Feldern: was ganz von einem einzigen Feld umschlossen ist, gehoert dazu (ausser Wasser und Orten aus orte.json)
- keine schmalen Streifen: im Schnitt mindestens 10 m breit, hoechstens dreimal so lang wie breit, hoechstens rund 100 m hoch (ausser Gratfeldern, Wegen, Wasser, Orten)"""
import os,ctypes,numpy as np
from scipy import ndimage as ndi
BREIT=10.;LANG=3.;HOCH=110.
_L=None
def _kern():
    global _L
    if _L is None:
        _L=ctypes.CDLL(os.path.join(os.path.dirname(os.path.abspath(__file__)),'kern.so'));_L.zusammenhang.argtypes=[ctypes.c_int,ctypes.c_int,np.ctypeslib.ndpointer(np.int32,flags='C')];_L.zusammenhang.restype=ctypes.c_int
        _L.spanne.argtypes=[ctypes.c_long,np.ctypeslib.ndpointer(np.int32,flags='C'),np.ctypeslib.ndpointer(np.float32,flags='C'),np.ctypeslib.ndpointer(np.float32,flags='C'),np.ctypeslib.ndpointer(np.float64,flags='C'),np.ctypeslib.ndpointer(np.float64,flags='C')];_L.spanne.restype=None
    return _L
def cc(lab):return _kern().zusammenhang(lab.shape[0],lab.shape[1],lab)
def spanne(l,a,b,n):
    """tiefster Wert von a und hoechster von b je Feld"""
    lo=np.full(n,1e9);hi=np.full(n,-1e9);_kern().spanne(len(l),np.ascontiguousarray(l,np.int32),np.ascontiguousarray(a,np.float32),np.ascontiguousarray(b,np.float32),lo,hi);return lo,hi
def summen(l,x,y,z,a,n):
    x=x.astype('f8');y=y.astype('f8');z=z.astype('f8');f=lambda w:np.bincount(l,w,n)
    S=np.stack([np.bincount(l,minlength=n).astype('f8'),f(x),f(y),f(z),f(x*x),f(y*y),f(z*z),f(x*y),f(x*z),f(y*z),f(a.astype('f8'))],1)
    lo,hi=spanne(l,z,z,n);return S,lo,hi
def masse(S,lo,hi):
    N=np.maximum(S[:,0],1);m=S[:,1:4]/N[:,None];C=np.zeros((len(N),3,3));q=lambda i:S[:,i]/N
    C[:,0,0]=q(4)-m[:,0]**2;C[:,1,1]=q(5)-m[:,1]**2;C[:,2,2]=q(6)-m[:,2]**2;C[:,0,1]=C[:,1,0]=q(7)-m[:,0]*m[:,1];C[:,0,2]=C[:,2,0]=q(8)-m[:,0]*m[:,2];C[:,1,2]=C[:,2,1]=q(9)-m[:,1]*m[:,2]
    w,v=np.linalg.eigh(C);L=np.sqrt(12*np.maximum(w[:,2],0))+4.;A=S[:,10]
    # Breite: Flaeche durch Laenge, aber nie mehr als die Ausdehnung quer. Sonst gilt ein einzelner Punkt oder eine einzelne Reihe im steilen Fels als breit, weil ihre Flaeche gross ist
    return dict(N=S[:,0],m=m,L=L,W=np.minimum(A/L,np.sqrt(12*np.maximum(w[:,1],0))+4.),ax=v[:,:,2],H=np.where(S[:,0]>0,hi-lo,0),A=A)
def wandflaeche(X,Y,g,ds,dh):
    """Flaeche je Punkt eines Wandnetzes, fuer Bau und Pruefung gleich gerechnet"""
    Xn=np.where(g,X,np.nan);Yn=np.where(g,Y,np.nan)
    def abl(A,ax):      # am Rand der Wand einseitig, sonst wird die Flaeche dort zu klein und schmale Felder zu schmal gemessen
        d=np.gradient(A,axis=ax);v=np.moveaxis(A,ax,0);o=np.moveaxis(d,ax,0);vor=np.full(v.shape,np.nan,v.dtype);vor[:-1]=v[1:]-v[:-1];rueck=np.full(v.shape,np.nan,v.dtype);rueck[1:]=v[1:]-v[:-1]
        e=np.isnan(o);o[e]=vor[e];e=np.isnan(o);o[e]=rueck[e];return d
    dux=abl(Xn,1);duy=abl(Yn,1);dvx=abl(Xn,0);dvy=abl(Yn,0)
    ar=np.sqrt((duy*dh)**2+(dux*dh)**2+(dux*dvy-duy*dvx)**2);return np.where(np.isfinite(ar),np.clip(ar,4,400),ds*dh).astype('f4')
def verstoss(M,frei,freih=None):
    """frei: von Breite und Laenge ausgenommen (Grat, Weg, Wasser, Orte). freih: auch von der Hoehe ausgenommen (nur Wasser und Orte)"""
    da=M['N']>0;fh=frei if freih is None else freih;return da&~frei&((M['W']<BREIT)|(M['L']/M['W']>LANG)),da&~fh&(M['H']>HOCH)
def formen(lab,X,Y,Z,area,steil,freipix,rv=None,punkte=(),runden=44,teilen=True,pfad=None,mit=(),zr=None):
    """bringt die Felder eines Rasters in Form. lab -1 = kein Feld. Rueckgabe Zahl der Felder."""
    eltern=np.full(lab.shape,-1,np.int64);zaehler=0      # aus welchem Feld ein Stueck beim Teilen kam. Geschwister werden nicht wieder zusammengelegt, sonst dreht sich Teilen und Zusammenlegen im Kreis
    for r in range(runden):
        n=cc(lab);g=lab>=0;l=lab[g];S,lo,hi=summen(l,X[g],Y[g],Z[g],area[g],n)
        if zr is not None:      # Hoehe von der tiefsten bis zur hoechsten Kante des Felds
            lo,hi=spanne(l,zr[0][g],zr[1][g],n)
        M=masse(S,lo,hi);N=np.maximum(M['N'],1)
        fp=freipix[g].astype(np.int64);frei=np.zeros(n,bool);cls=np.zeros(n,np.int64)
        for c_ in np.unique(fp):
            if c_>0:
                m_=np.bincount(l,fp==c_,n)/N>.5;frei|=m_;cls[m_]=c_      # je Art einzeln (1 Grat, 2 Wasser, 3 Weg), wie in der Pruefung
        freih=cls==2      # Gratfelder und Wege sind nur von Breite und Laenge ausgenommen, nicht von der Hoehe
        for v,u in punkte:
            if lab[v,u]>=0:frei[lab[v,u]]=True;freih[lab[v,u]]=True
        st=np.bincount(l,steil[g],n)/N;rmax=np.zeros(n,np.int64)
        if rv is not None:
            k=rv[g]>0;np.maximum.at(rmax,l[k],rv[g][k].astype(np.int64))
        hasp=np.ones(n,bool)
        if pfad is not None:      # ein Routenwert zaehlt nur, wo die Route wirklich durchlaeuft. Abgetrennte Reste ohne Linie sind gewoehnliche Felder
            hasp[:]=False;hasp[np.unique(l[pfad[g]>0])]=True;rmax[~hasp]=0
        hoch=~freih&(M['H']>HOCH-12);lang=~frei&~hoch&(M['W']>=BREIT+1)&(M['L']/M['W']>LANG-.25);eng=~frei&~hoch&~lang&((M['W']<BREIT+.5)|(M['L']/M['W']>LANG-.25))
        if not teilen:hoch[:]=False;lang[:]=False;eng=~frei&((M['W']<BREIT+.15)|(M['L']/M['W']>LANG-.03))      # beim reinen Zusammenlegen fast genau die Grenze der Pruefung, sonst wird ein fertiges Feld wieder angefasst
        if not(hoch.any() or lang.any() or eng.any()) or r==runden-1:
            e_,h_=verstoss(M,frei,freih);print('   Form nach',r,'Runden: Felder',n,'zu schmal',int(e_.sum()),'zu hoch',int(h_.sum()),flush=True) if n>2000 else None;return n
        if (hoch.any() or lang.any()) and (r%2==0 or not eng.any()):        # quer teilen (abwechselnd mit dem Zusammenlegen): zu hohe nach der Hoehe, zu lange entlang ihrer Laengsachse
            k=np.ones(n,np.int64);k[hoch]=np.maximum(np.ceil(M['H'][hoch]/(HOCH-25)),np.ceil(M['H'][hoch]/((LANG-.6)*np.maximum(M['W'][hoch],BREIT))));k[lang]=np.ceil(M['L'][lang]/((LANG-.6)*M['W'][lang]));b=np.zeros(len(l),np.int64)
            zz=Z[g];h_=hoch[l];lh=l[h_];ah=np.hypot(M['ax'][lh,0],M['ax'][lh,1])>.3;seite=(np.where(ah,(X[g][h_]-M['m'][lh,0])*M['ax'][lh,0]+(Y[g][h_]-M['m'][lh,1])*M['ax'][lh,1],X[g][h_]-M['m'][lh,0])>0)&(M['W'][lh]>=2.2*BREIT)&(M['W'][lh]>=M['H'][lh]/k[lh]/1.2)      # laengs nur halbieren, wenn die Haelften nicht zu schmal werden
            b[h_]=np.minimum(((zz[h_]-lo[lh])/(M['H'][lh]/k[lh]+1e-6)).astype(np.int64),k[lh]-1)*2+seite;k[hoch]*=2
            g_=lang[l];lg=l[g_];t=(X[g][g_]-M['m'][lg,0])*M['ax'][lg,0]+(Y[g][g_]-M['m'][lg,1])*M['ax'][lg,1]+(zz[g_]-M['m'][lg,2])*M['ax'][lg,2];Lr=M['L'][lg]-4.
            b[g_]=np.clip(((t+Lr/2)/(Lr/k[lg]+1e-6)).astype(np.int64),0,k[lg]-1);off=np.cumsum(k)-k;lab[g]=(off[l]+b).astype(np.int32)
            e_=eltern[g];t_=(hoch|lang)[l];e_[t_]=zaehler+l[t_];eltern[g]=e_;zaehler+=n;continue
        # zu schmale an den Nachbarn mit der passendsten Schwierigkeit, bei Gleichstand an den mit der laengsten gemeinsamen Grenze
        P=[]
        for a,b in ((lab[:,:-1],lab[:,1:]),(lab[:-1],lab[1:])):
            m=(a!=b)&(a>=0)&(b>=0);P+=[np.stack([a[m],b[m]],1),np.stack([b[m],a[m]],1)]
        P=np.concatenate(P).astype(np.int64);P=P[eng[P[:,0]]]
        if not len(P):continue
        u,c=np.unique(P[:,0]*n+P[:,1],return_counts=True);a=u//n;b=u%n;el=np.full(n,-1,np.int64);el[l]=eltern[g];ok=~((rmax[a]>0)&(rmax[b]>0)&(rmax[a]!=rmax[b]))&~((el[a]>=0)&(el[a]==el[b]));a,b,c=a[ok],b[ok],c[ok]
        fest=eng&hasp&(rmax>0);fest[a]=False
        if fest.any() and rv is not None:      # schmales Routenfeld zwischen anders schweren Routen: es waechst um einen Punkt in die Nachbarn, die Linien der anderen bleiben unberuehrt
            from scipy import ndimage as ndi
            for f in np.flatnonzero(fest):
                m=lab==f;ring=ndi.binary_dilation(m)&~m&(lab>=0)
                if pfad is not None:ring&=pfad==0
                if not ring.any():continue
                ref=tuple(np.argwhere(m)[0]);lab[ring]=f
                for A in mit:A[ring]=A[ref]
            continue
        if not len(a):continue
        Mz=masse(S[a]+S[b],np.minimum(lo[a],lo[b]),np.maximum(hi[a],hi[b]));schlecht=(Mz['L']/Mz['W']>LANG-.2)|(Mz['H']>HOCH-5)|(Mz['W']<BREIT)   # so zusammenlegen, dass das neue Feld die Regeln haelt
        # ein Feld, das an ein Gratfeld, einen Weg oder einen Ort kommt, gehoert danach dazu und ist damit in Ordnung. Land kommt nie ins Wasser
        zusteil=((cls[b]==1)&(st[a]>55))|((cls[b]==3)&(st[a]>45))      # steile Streifen werden kein Grat und kein Weg
        key=np.where(cls[b]==2,1e9,np.where(zusteil,5e8,np.where(frei[b],np.where(Mz['H']>HOCH-5,2e7,1e6),np.where(schlecht,1e7+np.minimum(Mz['L']/Mz['W'],90)*1e5,0))))+np.round(np.abs(st[a]-st[b])/6)*1e3-np.minimum(c,900);o=np.lexsort((key,a));a,b=a[o],b[o];erst=np.r_[True,a[1:]!=a[:-1]];ziel=np.arange(n);ziel[a[erst]]=b[erst]
        # passt auch der beste Nachbar nicht, warten zu lange Felder auf das Teilen. Zu schmale kommen trotzdem zum besten Nachbarn, das neue Feld wird danach passend geteilt
        qa=a[erst];warte=(key[o][erst]>=1e7)&(M['W'][qa]>=BREIT+1);ziel[qa[warte]]=qa[warte]
        if (ziel==np.arange(n)).all():
            if teilen and (hoch.any() or lang.any()) and r%2==1:continue
            e_,h_=verstoss(M,frei,freih);print('   Form nach',r,'Runden: Felder',n,'zu schmal',int(e_.sum()),'zu hoch',int(h_.sum()),flush=True) if n>2000 else None;return n
        gegen=(ziel[ziel]==np.arange(n))&(ziel!=np.arange(n))&(np.arange(n)<ziel);ziel[gegen]=np.flatnonzero(gegen)
        for _ in range(12):ziel=ziel[ziel]
        um=(ziel[l]!=l)&(cls[ziel[l]]>0)&(cls[ziel[l]]!=2)&~(((cls[ziel[l]]==1)&(st[l]>55))|((cls[ziel[l]]==3)&(st[l]>45)))&(steil[g]<np.where(cls[ziel[l]]==1,58,50))      # nur Punkte, die selbst flach genug sind
        if um.any():
            fpn=freipix[g];fpn[um]=cls[ziel[l]][um].astype(freipix.dtype);freipix[g]=fpn
        if rv is not None and pfad is not None:
            los=(ziel[l]!=l)&~hasp[l]
            if los.any():
                r_=rv[g];r_[los]=0;rv[g]=r_
        lab[g]=ziel[l].astype(np.int32)
    return cc(lab)
def retten(lab,X,Y,Z,zlo,zhi,area,n,frei,freih):
    """Loest einzelne Felder, die nach dem Mass der Pruefung noch gegen die Form verstossen: das Feld kommt mit einem oder zwei Nachbarn zusammen, das Ganze wird in 1 bis 7 Stuecke
    geteilt (laengs, quer oder nach der Hoehe). Angenommen wird nur, was nachgemessen in jedem Stueck passt und zusammenhaengt. lab wird geaendert. Rueckgabe Zahl der geloesten Felder und die Punkte der offenen"""
    def mess(p):
        i,j=p;S,_,_=summen(np.zeros(len(i),np.int64),X[i,j],Y[i,j],Z[i,j],area[i,j],1);return masse(S,np.array([float(zlo[i,j].min())]),np.array([float(zhi[i,j].max())]))
    def gut(p):
        if len(p[0])<2:return False
        M=mess(p);kn=len(p[0])<=8;return M['W'][0]>=BREIT+(.8 if kn else .1) and M['L'][0]/M['W'][0]<=LANG-(.3 if kn else .05) and M['H'][0]<=HOCH-.3
    def ganz(p):
        i,j=p;b=np.zeros((int(np.ptp(i))+1,int(np.ptp(j))+1),bool);b[i-i.min(),j-j.min()]=True;return ndi.label(b)[1]==1
    def teilungen(p):
        if len(p[0])<4:return      # zu klein zum Teilen
        i,j=p;M=mess(p);Q=np.stack([X[i,j]-M['m'][0,0],Y[i,j]-M['m'][0,1],Z[i,j]-M['m'][0,2]],1);_,v=np.linalg.eigh(np.cov(Q.T)+1e-9*np.eye(3));A=[Q@v[:,2],Q@v[:,1],Q[:,2],Q[:,0],Q[:,1]]
        for k in range(2,8):
            for t in A:
                for art in (0,1):
                    if art==0:b=np.minimum((k*(t-t.min())/max(float(np.ptp(t)),1e-6)).astype(int),k-1)
                    else:b=np.empty(len(t),int);b[np.argsort(t,kind='stable')]=np.arange(len(t))*k//len(t)
                    yield [(i[b==q],j[b==q]) for q in range(k)]
        z_=np.random.default_rng(1)      # gerade Schnitte passen nicht: nach Naehe um k Mittelpunkte teilen, fester Startwert, damit jeder Bau dasselbe ergibt
        for k in range(2,min(8,len(i)//2)):
            for _ in range(12):
                c=Q[z_.choice(len(Q),k,replace=False)]
                for _ in range(12):
                    b=((Q[:,None]-c[None])**2).sum(2).argmin(1);c=np.stack([Q[b==q].mean(0) if (b==q).any() else c[q] for q in range(k)])
                yield [(i[b==q],j[b==q]) for q in range(k)]
    g=lab>=0;l=lab[g];S,_,_=summen(l,X[g],Y[g],Z[g],area[g],n);lo,hi=spanne(l,zlo[g],zhi[g],n);M0=masse(S,lo,hi);eng,hoch=verstoss(M0,frei,freih);eng|=(M0['N']>0)&(M0['N']<=8)&~frei&((M0['W']<BREIT+.8)|(M0['L']/np.maximum(M0['W'],1e-6)>LANG-.3));off=[];geloest=0;neu=n;      # Felder aus wenigen Punkten misst die Prüfung aus den gespeicherten Höhen bis 10 Prozent anders
    kaesten=ndi.find_objects(lab+1,max_label=n) if (eng|hoch).any() else []
    kasten={}
    def punkte(f):
        o=kasten.get(f) or (kaesten[f] if f<n else None)
        i,j=np.nonzero(lab[o]==f);return i+o[0].start,j+o[1].start
    def setz(p,f):lab[p]=f;kasten[f]=(slice(int(p[0].min()),int(p[0].max())+1),slice(int(p[1].min()),int(p[1].max())+1))
    def nachbarn(p,ohne):
        i,j=p;c={}
        for di,dj in ((1,0),(-1,0),(0,1),(0,-1)):
            a,b=i+di,j+dj;ok=(a>=0)&(b>=0)&(a<lab.shape[0])&(b<lab.shape[1])
            for q,cq in zip(*np.unique(lab[a[ok],b[ok]],return_counts=True)):
                if q>=0 and q not in ohne and not (q<n and (frei[q] or freih[q])):c[int(q)]=c.get(int(q),0)+int(cq)
        return sorted(c,key=c.get,reverse=True)
    for f in np.flatnonzero(eng|hoch).tolist():
        p=punkte(f)
        if not len(p[0]) or gut(p):continue      # inzwischen schon in einem anderen aufgegangen
        fertig=None
        def versuch(u):
            if gut(u) and ganz(u):return [u]
            for t in teilungen(u):
                if all(len(q[0]) and gut(q) for q in t) and all(ganz(q) for q in t):return t
        fertig=versuch(p);weg=[]
        if not fertig:
            n1=nachbarn(p,{f})[:6]
            for q in n1:
                u=tuple(np.concatenate(x) for x in zip(p,punkte(q)));fertig=versuch(u)
                if fertig:weg=[q];break
            if not fertig:
                for q in n1[:4]:
                    u=tuple(np.concatenate(x) for x in zip(p,punkte(q)))
                    for q2 in nachbarn(u,{f,q})[:14]:
                        u2=tuple(np.concatenate(x) for x in zip(u,punkte(q2)));fertig=versuch(u2)
                        if fertig:weg=[q,q2];break
                    if fertig:break
        if not fertig:      # letzte Versuche: mit drei Nachbarn, und das Feld auf seine Nachbarn verteilt (jeder Punkt an das Stück, das danach noch passt)
            for q in nachbarn(p,{f})[:4]:
                u=tuple(np.concatenate(x) for x in zip(p,punkte(q)));n2=nachbarn(u,{f,q})[:7]
                for a_ in range(len(n2)):
                    for b_ in range(a_+1,len(n2)):
                        u3=tuple(np.concatenate(x) for x in zip(u,punkte(n2[a_]),punkte(n2[b_])))
                        if not ganz(u3):continue
                        fertig=versuch(u3)
                        if fertig:weg=[q,n2[a_],n2[b_]];break
                    if fertig:break
                if fertig:break
        if not fertig:      # letzter Weg: das Feld bekommt Punkt für Punkt etwas von seinen Nachbarn, solange die selbst noch passen (oder schon vorher Ausnahmen waren)
            u=p;nimm=[]
            for _ in range(12):
                best=None;da=set(zip(*[x.tolist() for x in u]));ka={(i+a_,j+b_) for i,j in da for a_,b_ in ((1,0),(-1,0),(0,1),(0,-1))}-da
                for i,j in sorted(ka):
                    if not(0<=i<lab.shape[0] and 0<=j<lab.shape[1]) or lab[i,j]<0:continue
                    q=int(lab[i,j]);v=punkte(q);w_=[(x,y) for x,y in zip(*[x.tolist() for x in v]) if (x,y)!=(i,j) and (x,y) not in da]
                    if len(w_)<2:continue
                    r=(np.array([x for x,_ in w_]),np.array([y for _,y in w_]));t=(np.append(u[0],i),np.append(u[1],j))
                    if not ganz(r) or not (gut(r) or (q<n and frei[q])):continue
                    M=mess(t);note=float(M['L'][0]/M['W'][0])
                    if best is None or note<best[0]:best=(note,t,(i,j))
                if best is None:break
                u=best[1]
                if gut(u):fertig=u;break
            if fertig:
                andere=set(np.unique(lab[u]).tolist())-{f};setz(u,f)
                for q in andere:kasten.pop(q,None) if q<n else None
                geloest+=1;continue
        if not fertig:
            if len(p[0])>8 or verstoss(mess(p),np.zeros(1,bool))[0][0] or verstoss(mess(p),np.zeros(1,bool))[1][0]:off.append(p)      # nur knapp an der Grenze zählt nicht als offen
            continue
        nr=[f]+weg
        for k,t in enumerate(fertig):
            if k<len(nr):setz(t,nr[k])
            else:setz(t,neu);neu+=1
        geloest+=1
    return geloest,off
def umschlossen(P,n,rand,frei):
    """Felder und Gruppen, die ganz in einem einzigen Feld stecken. Liefert je Feld das Feld drumherum oder -1."""
    grad=np.bincount(np.r_[P[:,0],P[:,1]],minlength=n);start=np.r_[0,np.cumsum(grad)];nb=np.zeros(start[-1],np.int64);pos=start[:-1].copy()
    for a,b in ((P[:,0],P[:,1]),(P[:,1],P[:,0])):
        o=np.argsort(a,kind='stable');aa=a[o];bb=b[o];k=np.arange(len(aa))-np.searchsorted(aa,aa,side='left');nb[pos[aa]+k]=bb;pos+=np.bincount(aa,minlength=n)
    disc=np.full(n,-1);low=np.zeros(n,np.int64);gr=np.ones(n,np.int64);eltern=np.full(n,-1);ziel=np.full(n,-1);reihe=[];zeit=0
    wurzeln=np.flatnonzero(rand);w0=int(wurzeln[np.argmax(grad[wurzeln])]) if len(wurzeln) else 0;it=start[:-1].copy();paare=[]
    for w in [w0]+[i for i in range(n) if grad[i]>0]:
        if disc[w]>=0:continue
        disc[w]=low[w]=zeit;zeit+=1;reihe.append(w);st=[w]
        while st:
            v=st[-1]
            if it[v]<start[v+1]:
                u=nb[it[v]];it[v]+=1
                if disc[u]<0:eltern[u]=v;disc[u]=low[u]=zeit;zeit+=1;reihe.append(u);st.append(u)
                elif u!=eltern[v]:low[v]=min(low[v],disc[u])
            else:
                st.pop();p=eltern[v]
                if p>=0:
                    low[p]=min(low[p],low[v]);gr[p]+=gr[v]
                    if low[v]>=disc[p]:paare.append((p,v))
    reihe=np.array(reihe);cs=np.r_[0,np.cumsum(rand[reihe])]
    for p,v in paare:      # Teilbaum von v haengt nur ueber p am Rest
        a=disc[v];e=a+gr[v]
        if cs[e]-cs[a]==0:
            mit=reihe[a:e];mit=mit[~frei[mit]];ziel[mit[ziel[mit]<0]]=p
    for _ in range(30):       # verschachtelte Faelle: bis zum aeussersten Feld durchreichen
        k=ziel>=0;nx=np.where(k,ziel[np.maximum(ziel,0)],-1);u=k&(nx>=0)
        if not u.any():break
        ziel[u]=nx[u]
    return ziel
