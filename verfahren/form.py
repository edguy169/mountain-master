"""Formregeln fuer Felder (Konzept P105, REGELN Abschnitt 2), gemeinsam fuer bau.py und pruefen.py.
- keine Felder in Feldern: was ganz von einem einzigen Feld umschlossen ist, gehoert dazu (ausser Wasser und Orten aus orte.json)
- keine schmalen Streifen: im Schnitt mindestens 10 m breit, hoechstens dreimal so lang wie breit, hoechstens rund 100 m hoch (ausser Gratfeldern, Wegen, Wasser, Orten)"""
import os,ctypes,numpy as np
BREIT=10.;LANG=3.;HOCH=110.
_L=None
def cc(lab):
    global _L
    if _L is None:
        _L=ctypes.CDLL(os.path.join(os.path.dirname(os.path.abspath(__file__)),'kern.so'));_L.zusammenhang.argtypes=[ctypes.c_int,ctypes.c_int,np.ctypeslib.ndpointer(np.int32,flags='C')];_L.zusammenhang.restype=ctypes.c_int
    return _L.zusammenhang(lab.shape[0],lab.shape[1],lab)
def summen(l,x,y,z,a,n):
    x=x.astype('f8');y=y.astype('f8');z=z.astype('f8');f=lambda w:np.bincount(l,w,n)
    S=np.stack([np.bincount(l,minlength=n).astype('f8'),f(x),f(y),f(z),f(x*x),f(y*y),f(z*z),f(x*y),f(x*z),f(y*z),f(a.astype('f8'))],1)
    lo=np.full(n,1e9);hi=np.full(n,-1e9);np.minimum.at(lo,l,z);np.maximum.at(hi,l,z);return S,lo,hi
def masse(S,lo,hi):
    N=np.maximum(S[:,0],1);m=S[:,1:4]/N[:,None];C=np.zeros((len(N),3,3));q=lambda i:S[:,i]/N
    C[:,0,0]=q(4)-m[:,0]**2;C[:,1,1]=q(5)-m[:,1]**2;C[:,2,2]=q(6)-m[:,2]**2;C[:,0,1]=C[:,1,0]=q(7)-m[:,0]*m[:,1];C[:,0,2]=C[:,2,0]=q(8)-m[:,0]*m[:,2];C[:,1,2]=C[:,2,1]=q(9)-m[:,1]*m[:,2]
    w,v=np.linalg.eigh(C);L=np.sqrt(12*np.maximum(w[:,2],0))+4.;A=S[:,10];return dict(N=S[:,0],m=m,L=L,W=A/L,ax=v[:,:,2],H=np.where(S[:,0]>0,hi-lo,0),A=A)
def verstoss(M,frei):
    da=(M['N']>0)&~frei;return da&((M['W']<BREIT)|(M['L']/M['W']>LANG)),da&(M['H']>HOCH)
def formen(lab,X,Y,Z,area,steil,freipix,rv=None,punkte=(),runden=44,teilen=True):
    """bringt die Felder eines Rasters in Form. lab -1 = kein Feld. Rueckgabe Zahl der Felder."""
    for r in range(runden):
        n=cc(lab);g=lab>=0;l=lab[g];S,lo,hi=summen(l,X[g],Y[g],Z[g],area[g],n);M=masse(S,lo,hi);N=np.maximum(M['N'],1)
        fp=freipix[g].astype(np.int64);frei=np.zeros(n,bool);cls=np.zeros(n,np.int64)
        for c_ in np.unique(fp):
            if c_>0:
                m_=np.bincount(l,fp==c_,n)/N>.5;frei|=m_;cls[m_]=c_      # je Art einzeln (1 Grat, 2 Wasser, 3 Weg), wie in der Pruefung
        for v,u in punkte:
            if lab[v,u]>=0:frei[lab[v,u]]=True
        st=np.bincount(l,steil[g],n)/N;rmax=np.zeros(n,np.int64)
        if rv is not None:
            k=rv[g]>0;np.maximum.at(rmax,l[k],rv[g][k].astype(np.int64))
        hoch=~frei&(M['H']>HOCH-12);lang=~frei&~hoch&(M['W']>=BREIT+1)&(M['L']/M['W']>LANG-.25);eng=~frei&~hoch&~lang&((M['W']<BREIT+.5)|(M['L']/M['W']>LANG-.25))
        if not teilen:hoch[:]=False;lang[:]=False;eng=~frei&(M['W']<BREIT+.5)
        if not(hoch.any() or lang.any() or eng.any()) or r==runden-1:
            e_,h_=verstoss(M,frei);print('   Form nach',r,'Runden: Felder',n,'zu schmal',int(e_.sum()),'zu hoch',int(h_.sum()),flush=True);return n
        if (hoch.any() or lang.any()) and (r%2==0 or not eng.any()):        # quer teilen (abwechselnd mit dem Zusammenlegen): zu hohe nach der Hoehe, zu lange entlang ihrer Laengsachse
            k=np.ones(n,np.int64);k[hoch]=np.ceil(M['H'][hoch]/(HOCH-25));k[lang]=np.ceil(M['L'][lang]/((LANG-.6)*M['W'][lang]));b=np.zeros(len(l),np.int64)
            zz=Z[g];h_=hoch[l];b[h_]=np.minimum(((zz[h_]-lo[l[h_]])/(M['H'][l[h_]]/k[l[h_]]+1e-6)).astype(np.int64),k[l[h_]]-1)
            g_=lang[l];lg=l[g_];t=(X[g][g_]-M['m'][lg,0])*M['ax'][lg,0]+(Y[g][g_]-M['m'][lg,1])*M['ax'][lg,1]+(zz[g_]-M['m'][lg,2])*M['ax'][lg,2];Lr=M['L'][lg]-4.
            b[g_]=np.clip(((t+Lr/2)/(Lr/k[lg]+1e-6)).astype(np.int64),0,k[lg]-1);off=np.cumsum(k)-k;lab[g]=(off[l]+b).astype(np.int32);continue
        # zu schmale an den Nachbarn mit der passendsten Schwierigkeit, bei Gleichstand an den mit der laengsten gemeinsamen Grenze
        P=[]
        for a,b in ((lab[:,:-1],lab[:,1:]),(lab[:-1],lab[1:])):
            m=(a!=b)&(a>=0)&(b>=0);P+=[np.stack([a[m],b[m]],1),np.stack([b[m],a[m]],1)]
        P=np.concatenate(P).astype(np.int64);P=P[eng[P[:,0]]]
        if not len(P):continue
        u,c=np.unique(P[:,0]*n+P[:,1],return_counts=True);a=u//n;b=u%n;ok=~((rmax[a]>0)&(rmax[b]>0)&(rmax[a]!=rmax[b]));a,b,c=a[ok],b[ok],c[ok]
        if not len(a):continue
        Mz=masse(S[a]+S[b],np.minimum(lo[a],lo[b]),np.maximum(hi[a],hi[b]));schlecht=(Mz['L']/Mz['W']>LANG-.2)|(Mz['H']>HOCH-5)|(Mz['W']<BREIT)   # so zusammenlegen, dass das neue Feld die Regeln haelt
        # ein Feld, das an ein Gratfeld, einen Weg oder einen Ort kommt, gehoert danach dazu und ist damit in Ordnung. Land kommt nie ins Wasser
        key=np.where(cls[b]==2,1e9,np.where(frei[b],1e6,np.where(schlecht,1e7+np.minimum(Mz['L']/Mz['W'],90)*1e5,0)))+np.round(np.abs(st[a]-st[b])/6)*1e3-np.minimum(c,900);o=np.lexsort((key,a));a,b=a[o],b[o];erst=np.r_[True,a[1:]!=a[:-1]];ziel=np.arange(n);ziel[a[erst]]=b[erst]
        gegen=(ziel[ziel]==np.arange(n))&(ziel!=np.arange(n))&(np.arange(n)<ziel);ziel[gegen]=np.flatnonzero(gegen)
        for _ in range(12):ziel=ziel[ziel]
        um=(ziel[l]!=l)&(cls[ziel[l]]>0)&(cls[ziel[l]]!=2)
        if um.any():
            fpn=freipix[g];fpn[um]=cls[ziel[l]][um].astype(freipix.dtype);freipix[g]=fpn
        lab[g]=ziel[l].astype(np.int32)
    return cc(lab)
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
