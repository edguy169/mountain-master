import numpy as np,math
from felder import lad,felder
from scipy.ndimage import uniform_filter,maximum_filter,generic_filter
from scipy.sparse import coo_matrix,csr_matrix
from scipy.sparse.csgraph import dijkstra
from pyproj import Transformer
class Massiv:
    def __init__(s,n,F=None):
        d=lad(n); s.n=n; s.z,s.s,s.g=d['z'],d['s'],d['g']; s.x0,s.y1=d['o']; s.T=Transformer.from_crs(4326,int(d['c']),always_xy=True)
        s.F=np.load('/home/claude/dem/F_%s.npy'%n) if F is None else F; F=s.F; k=s.k=F.max()+1; h,w=F.shape
        f=F.ravel(); z=s.z; sl=np.minimum(s.s,85); ar=100/np.cos(np.radians(sl)); s.ar=np.bincount(f,ar.ravel(),k)
        m=lambda q:np.bincount(f,(q*ar).ravel(),k)/s.ar
        yy,xx=np.indices(F.shape); s.cz,s.cx,s.cy,s.st,s.gl=m(z),m(xx*10.),m(yy*10.),m(s.s),m(s.g.astype(float))
        o=np.lexsort((s.s.ravel(),f)); c=np.bincount(f,minlength=k); b=np.r_[0,np.cumsum(c)[:-1]]; ss=s.s.ravel()[o]
        s.leicht=ss[b+(c*.3).astype(int)]; s.steil=ss[b+(c*.9).astype(int)]
        zf=uniform_filter(z,31); s.tpi=m(z-zf)
        zs=uniform_filter(z,5); gy,gx=np.gradient(zs,10); s.gx,s.gy=gx,gy; s.asp=np.degrees(np.arctan2(m(-gx),m(gy)))%360
        s.zmin=np.full(k,9e9); np.minimum.at(s.zmin,f,z.ravel()); s.zmax=np.zeros(k); np.maximum.at(s.zmax,f,z.ravel())
        # Nachbarn
        E={}
        A=[];B=[]
        for p,q in((F[:,:-1],F[:,1:]),(F[:-1],F[1:])): t=p!=q; A+=[p[t],q[t]];B+=[q[t],p[t]]
        M=coo_matrix((np.ones(sum(map(len,A))),(np.concatenate(A),np.concatenate(B))),shape=(k,k)).tocsr(); M.sum_duplicates(); s.M=M
        s.typ=np.array([s.gel(i) for i in range(k)]); s.gefahr()
    def gel(s,i):
        g=s.gl[i]>.5; st=s.st[i]
        if s.tpi[i]>25 and st>25: return 'Firngrat' if g else 'Felsgrat'
        if g: return 'Gletscher' if st<30 else 'Eisflanke' if st<50 else 'Steileis'
        return 'Gehgelände' if st<30 else 'Schrofen' if st<45 else 'Felsflanke' if st<60 else 'Felswand'
    def gefahr(s):
        h,w=s.z.shape; zs=uniform_filter(s.z,3); s.G={}
        p=np.pad(zs,1,mode='edge'); best=np.full(zs.shape,-1e9); D=np.zeros(zs.shape,int)
        for oy in(-1,0,1):
            for ox in(-1,0,1):
                if oy or ox:
                    v=(zs-p[1+oy:1+oy+h,1+ox:1+ox+w])/math.hypot(oy,ox); t=v>best; best[t]=v[t]; D[t]=(oy*w+ox)
        D[[0,-1]]=0;D[:,[0,-1]]=0; D[best<=0]=0; D=D.ravel(); Z=s.z.ravel(); rng=np.random.default_rng(2)
        idx=np.arange(h*w).reshape(h,w); xy=lambda i:np.stack([i//w,i%w])
        for n,m,win in(('Steinschlag',(~s.g)&(s.s>55),33),('Eisschlag',s.g&(s.s>42),27),('Lawine',(s.s>32)&(s.s<55)&(s.g|(s.z>2600)),25)):
            q=idx[m]; st=q.copy(); H=np.zeros(h*w); a=np.ones(len(q),bool); cur=q.copy()
            for t in range(500):
                cur=cur+D[cur]; lat=rng.integers(-1,2,len(cur))*(t%3==0); c2=np.clip(cur+lat,0,h*w-1); ok=Z[c2]<=Z[cur]+3; cur=np.where(ok,c2,cur)
                dd=np.hypot(*(xy(cur)-xy(st)))*10; dz=Z[st]-Z[cur]
                a=(D[cur]!=0)&((dd<60)|(np.degrees(np.arctan2(dz,np.maximum(dd,1)))>win)); st,cur=st[a],cur[a]
                if not len(cur):break
                np.add.at(H,cur,1)
            s.G[n]=np.bincount(s.F.ravel(),H,s.k)/np.bincount(s.F.ravel(),minlength=s.k)
        # Spalten: Gletscher mit Woelbung oder Gefaelle
        kr=-(uniform_filter(s.z,9)*2-uniform_filter(s.z,21)*2); s.G['Spalten']=np.where(s.gl>.5,np.clip((s.st-6)/20,0,1),0)
        s.GR={}
        for n,v in s.G.items():
            if n=='Spalten': s.GR[n]=np.digitize(v,[.15,.45,.8])
            else: r=v[v>0.2]; s.GR[n]=np.digitize(v,[2,8,25] if n=='Lawine' else [.6,2.5,8]) if len(r) else np.zeros(s.k,int)
    def feld(s,la,lo):
        x,y=s.T.transform(lo,la); c,r=int((x-s.x0)/10),int((s.y1-y)/10); return s.F[r,c]
    def xy(s,la,lo): x,y=s.T.transform(lo,la); return x-s.x0,s.y1-y
    def graph(s,w=None,k=8):
        M=s.M.tocoo(); a,b=M.row,M.col; d=np.sqrt((s.cx[a]-s.cx[b])**2+(s.cy[a]-s.cy[b])**2+(s.cz[a]-s.cz[b])**2)
        c=np.exp(s.leicht/k) if w is None else w; return csr_matrix((d*(c[a]+c[b])/2,(a,b)),shape=(s.k,s.k))
    def weg(s,P,G=None):
        G=s.graph() if G is None else G; r=[P[0]]
        for a,b in zip(P,P[1:]):
            _,p=dijkstra(G,indices=b,return_predecessors=True); i=a
            while i!=b: i=p[i]; r.append(i)
        return r
    def abst(s,r,la,lo):
        x,y=s.xy(la,lo); X,Y=s.cx[r],s.cy[r]; m=9e9
        for i in range(len(r)-1):
            v=np.array([X[i+1]-X[i],Y[i+1]-Y[i]]); u=np.array([x-X[i],y-Y[i]]); t=np.clip(u@v/max(v@v,1),0,1); m=min(m,np.hypot(*(u-t*v)))
        return m
