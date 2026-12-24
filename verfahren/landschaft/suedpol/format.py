"""Gelände eines Abenteuers packen und lesen (gelaende.mma, siehe FORMAT.md, Abschnitt Abenteuer).
Hängt nur an numpy, damit Prüfung, Ansicht und Spiel dieselbe Stelle benutzen."""
import gzip,json,os,struct,numpy as np
KACHEL=64
def karten():
    """Ordner mit allen fertigen Karten: MM_KARTEN, sonst das Kartenprojekt neben diesem hier, sonst massive/"""
    w=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'));n=os.path.join(os.path.dirname(w),'mountain-master-maps');return os.environ.get('MM_KARTEN') or (n if os.path.isdir(n) else os.path.join(w,'massive'))
def _ebenen(a):
    a=np.ascontiguousarray(a);return a.view('u1').reshape(-1,a.dtype.itemsize).T.tobytes()
def packen(z,boden,spalten,quelle,kacheln,z0,schritt):
    """z in m, Kacheln als Liste [spalte, zeile]. Jede Kachel hat 65 mal 65 Punkte, letzte Reihe und Spalte gehören auch dem Nachbarn"""
    n=KACHEL+1;teile=[];K=[];o=0
    for c,r in kacheln:
        s=np.s_[r*KACHEL:r*KACHEL+n,c*KACHEL:c*KACHEL+n];q=np.round((z[s]-z0)/schritt).astype(np.int64);assert q.shape==(n,n) and q.min()>=0 and q.max()<65536
        d=q.copy();d[:,1:]=np.diff(q,axis=1);d[1:,0]=np.diff(q[:,0])
        b=gzip.compress(_ebenen((d%65536).astype('<u2'))+boden[s].astype('u1').tobytes()+(spalten[s]|quelle[s]<<4).astype('u1').tobytes(),9,mtime=0)
        teile.append(b);K.append([int(c),int(r),o,len(b)]);o+=len(b)
    kopf=json.dumps({'kachel':KACHEL,'z0':z0,'zschritt':schritt,'kacheln':K},separators=(',',':')).encode()
    return b'MMA2'+struct.pack('<I',len(kopf))+kopf+b''.join(teile)
class Gelaende:
    """liest gelaende.mma, einzelne Kacheln erst, wenn sie gebraucht werden"""
    def __init__(s,datei):
        s.d=open(datei,'rb').read();assert s.d[:4]==b'MMA2','falsche Kennung';l=struct.unpack('<I',s.d[4:8])[0];s.k=json.loads(s.d[8:8+l]);s.o=8+l;s.ix={(c,r):(v,n) for c,r,v,n in s.k['kacheln']};s.m={}
    def kachel(s,c,r):
        """z, boden, spalten (0 bis 3), quelle (0 kein Eis, 1 gemessen, 2 geschätzt)"""
        if (c,r) not in s.m:
            v,l=s.ix[c,r];b=gzip.decompress(s.d[s.o+v:s.o+v+l]);n=s.k['kachel']+1;N=n*n;assert len(b)==4*N,'falsche Länge'
            a=np.frombuffer(b,'u1',2*N).reshape(2,N).T.copy().view('<u2').reshape(n,n).astype(np.int64);a[:,0]=np.cumsum(a[:,0]);q=np.cumsum(a,1)%65536
            g=np.frombuffer(b,'u1',N,3*N).reshape(n,n);s.m[c,r]=(s.k['z0']+q*s.k['zschritt'],np.frombuffer(b,'u1',N,2*N).reshape(n,n),g&15,g>>4)
        return s.m[c,r]
    def punkt(s,x,y,res):
        """Höhe an einer Stelle in Metern, zwischen vier Punkten gemittelt, dazu Boden, Spalten und Quelle am nächsten Punkt"""
        K=s.k['kachel'];i,j=x/res,y/res;c,r=int(i//K),int(j//K);z,b,g,q=s.kachel(c,r);i-=c*K;j-=r*K;a,e=int(i),int(j);u,v=i-a,j-e;a1,e1=min(a+1,K),min(e+1,K)
        h=(z[e,a]*(1-u)+z[e,a1]*u)*(1-v)+(z[e1,a]*(1-u)+z[e1,a1]*u)*v;n=(int(round(j)),int(round(i)));return float(h),int(b[n]),int(g[n]),int(q[n])
    def bild(s,nx,ny):
        """alles in einem Raster, NaN und 255 wo keine Kachel liegt"""
        K=s.k['kachel'];z=np.full((ny,nx),np.nan,'f4');B,G,Q=[np.full((ny,nx),255,'u1') for _ in range(3)]
        for c,r in s.ix:
            for a,t in zip((z,B,G,Q),s.kachel(c,r)):a[r*K:r*K+K+1,c*K:c*K+K+1]=t
        return z,B,G,Q
