"""Slowakei, Laserscan des ganzen Landes (DMR 5.0), gelesen in der Stufe mit 2 m. Es gibt ihn frei nur als ein Archiv mit 183 GB. slowakei.c steigt mitten im gepackten Strom ein, gelesen werden nur die nötigen Kachelreihen
(rund 100 MB je 100 km²). Wo man im Strom ist, verrät die Liste der Kachelgrößen vom Anfang der Datei: die Abstände der Kachelanfänge sind eindeutig."""
NAME='DMR 5.0, ÚGKK SR (Laserscan, 2 m)';LIZENZ='CC BY 4.0, Nennung ÚGKK SR'
import os,time,zlib,ctypes,subprocess,threading,numpy as np,requests
from concurrent.futures import ThreadPoolExecutor
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds
from quellen.basis import bloecke,auf,leer,O
U='https://opendata.skgeodesy.sk/static/LLS/DMR5/DMR5_0_sjtsk03_bpv.zip';D=os.path.join(O,'slowakei');P0=151428765687;SP_,ZE=1679,802;X0,Y0=-594413.,-1132310.;CRS='EPSG:8353';LEER=-9999.
S=requests.Session();SCHLOSS=threading.Lock();ANKER=[];_t=None;_l=None
def hol(a,n):
    for i in range(10):
        try:
            r=S.get(U,headers={'Range':'bytes=%d-%d'%(P0+a,P0+a+n-1)},timeout=120)
            if r.status_code==206 and len(r.content)==n:return r.content
        except requests.RequestException:pass
        time.sleep(2*i+1)
    raise RuntimeError('keine Antwort von '+U)
def tabelle():
    """Anfang und Länge jeder Kachel im entpackten Strom"""
    global _t,_l
    with SCHLOSS:
        if _t is None:
            p=os.path.join(D,'tabelle.npz');os.makedirs(D,exist_ok=True)
            if not os.path.exists(p):
                d=zlib.decompressobj(-15);x=b'';q=0
                while len(x)<16159100:x+=d.decompress(hol(q,2000000));q+=2000000
                np.savez(p[:-4]+'.teil.npz',off=np.frombuffer(x,'<u8',1346558,5386564).astype('i8'),cnt=np.frombuffer(x,'<u4',1346558,332));os.replace(p[:-4]+'.teil.npz',p)
            c=os.path.splitext(os.path.abspath(__file__))[0]+'.c';o=os.path.join(D,'slowakei.so');subprocess.run(['gcc','-O3','-march=native','-w','-shared','-fPIC','-o',o,c],check=True)
            _l=ctypes.CDLL(o);_l.suche.restype=_l.auspacken.restype=ctypes.c_int64;T=np.load(p);_t=(T['off'],T['cnt'])
    return _t
def ab(c,n):
    """n gepackte Bytes ab c entpacken: Feld (256 heißt unbekannt) und seine Lage im entpackten Strom (None, wenn sie nicht eindeutig ist)"""
    off,_=tabelle();b=hol(c,n);o=np.empty(int(n*1.8)+4000000,'u2');q=o.ctypes.data_as(ctypes.c_void_p);z=ctypes.c_char_p(b);L=ctypes.c_int64;p=_l.suche(z,L(n),L(0),L(8*600000),q,L(o.size))
    if p<0:return None,None,0
    a=o[:abs(_l.auspacken(z,L(n),L(p),q,L(o.size)))];g0=round(c*1.0068);P=np.nonzero((a[:200000]==0x78)&(a[1:200001]==0x9c))[0] if len(a)>200001 else [];i0,i1=np.searchsorted(off,[g0-400000000,g0+600000000]);I=np.arange(max(i0,0),min(i1,len(off)-14))
    for s in P:
        J=I
        for k in range(1,11):
            q=s+off[J+k]-off[J];m=q<len(a);J=J[m];q=q[m];J=J[a[q]==0x78]
            if not len(J):break
        if len(J)==1:return a,int(off[J[0]]-s),p/8
    return a,None,0
def lesen(u0,u1):
    """entpackter Strom von u0 bis u1"""
    c=None
    for v in range(14):
        with SCHLOSS:A=sorted(ANKER,key=lambda q:abs(q[0]-u0))[:1]
        c=int(A[0][1]+(u0-A[0][0])/1.004) if A else int(u0/1.02);c=max(0,c-300000-v*50000);n=700000 if (not A or abs(A[0][0]-u0)>30e6) else int(u1-u0)+1000000;a,g,p=ab(c,n)
        if g is None:continue
        with SCHLOSS:ANKER.append((g,c+p))
        if g<=u0 and g+len(a)>=u1:
            x=a[u0-g:u1-g]
            if not (x==256).any():return x.astype('u1').tobytes()
    raise RuntimeError('Slowakei: Stelle %d nicht gefunden'%u0)
def reihe(r,c0,c1):
    """Kacheln c0 bis c1 der Reihe r als Bild, 128 Zeilen"""
    p=os.path.join(D,'%d_%d_%d.npy'%(r,c0,c1))
    if os.path.exists(p):return np.load(p)
    off,cnt=tabelle();i0,i1=r*SP_+c0,r*SP_+c1;x=lesen(int(off[i0]),int(off[i1]+cnt[i1]));z=leer((128,128*(c1-c0+1)))
    for i in range(i0,i1+1):
        q=int(off[i]-off[i0]);z[:,128*(i-i0):128*(i-i0+1)]=np.frombuffer(zlib.decompress(x[q:q+int(cnt[i])]),'<f4').reshape(128,128)
    z[(z<50)|(z>2700)]=np.nan;t='%s.%d.%d.teil.npy'%(p,os.getpid(),threading.get_ident());np.save(t,z);os.replace(t,p);return z
def hoehen(B,epsg,ziel,form,res,da=None):
    l=transform_bounds('EPSG:%d'%epsg,CRS,ziel.c,ziel.f-form[0]*res,ziel.c+form[1]*res,ziel.f,densify_pts=21);c0,c1=int((l[0]-X0)//256)-1,int((l[2]-X0)//256)+1;c0,c1=max(0,c0),min(SP_-1,c1)
    if c1<c0 or l[3]<Y0-ZE*256 or l[1]>Y0:return leer(form)
    def f(b,t,fo):
        q=transform_bounds('EPSG:%d'%epsg,CRS,*b,densify_pts=21);r0,r1=max(0,int((Y0-q[3])//256)),min(ZE-1,int((Y0-q[1])//256));j0,j1=max(0,int((q[0]-X0)//2)-20),int((q[2]-X0)//2)+20
        if r1<r0:return leer(fo)
        M=np.vstack([reihe(r,c0,c1)[:,max(0,j0-c0*128):max(0,j1-c0*128)] for r in range(r0,r1+1)]);return auf(M,CRS,from_origin(X0+max(c0*128,j0)*2,Y0-r0*256,2,2),t,epsg,fo) if np.isfinite(M).any() else leer(fo)
    reihen=range(max(0,int((Y0-l[3])//256)),min(ZE-1,int((Y0-l[1])//256))+1);reihe(reihen[len(reihen)//2],c0,c1)
    with ThreadPoolExecutor(4) as e:list(e.map(lambda r:reihe(r,c0,c1),reihen))
    return bloecke('slowakei',f,epsg,ziel,form,res,da,n=700,faeden=2)
