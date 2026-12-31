"""Slowenien, Laserscan des ganzen Landes 2011 bis 2015 mit 1 m (ARSO). Eine Textdatei je Quadratkilometer, gemerkt wird sie auf 2 m gemittelt. In welchem Block (b_NN) eine Kachel liegt, steht nirgends und wird ausprobiert."""
NAME='Lidar DMR1, Agencija RS za okolje (1 m)';LIZENZ='frei mit Nennung, Ministrstvo za okolje in prostor, Agencija RS za okolje (ARSO)'
import os,json,time,threading,numpy as np,requests
from concurrent.futures import ThreadPoolExecutor
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds
from quellen.basis import bloecke,auf,leer,O
U='https://gis.arso.gov.si/lidar/dmr1/b_%s/D96TM/TM1_%d_%d.txt';D=os.path.join(O,'slowenien');CRS='EPSG:3794'
BLOECKE=[str(i) for i in range(11,38)];S=requests.Session();WO={};SP=threading.Lock()
def _frag(f,u,**k):
    for i in range(8):
        try:
            r=f(u,timeout=60,**k)
            if r.status_code in (200,404):return r
        except requests.RequestException:pass
        time.sleep(1+2*i)
    raise RuntimeError('keine Antwort von '+u)
def kachel(e,n):
    """Kachel als 500 mal 500 Punkte mit 2 m, erste Zeile Norden. None, wenn es sie nicht gibt (Ausland)"""
    p=os.path.join(D,'%d_%d.npy'%(e,n))
    if os.path.exists(p):
        a=np.load(p);return a if a.size else None
    with SP:nah=[WO[k] for k in sorted(WO,key=lambda k:abs(k[0]-e)+abs(k[1]-n))[:12]]
    a=np.zeros(0,'f4')
    for b in dict.fromkeys(nah+BLOECKE):
        if _frag(S.head,U%(b,e,n)).status_code!=200:continue
        q=np.array(_frag(S.get,U%(b,e,n)).text.replace(';',' ').split(),'f8').reshape(-1,3)
        g=np.full((1000,1000),np.nan);i,j=999-np.round(q[:,1]-n*1000).astype(int),np.round(q[:,0]-e*1000).astype(int);m=(i>=0)&(i<1000)&(j>=0)&(j<1000)&(q[:,2]>-50)&(q[:,2]<2900);g[i[m],j[m]]=q[m,2]
        import warnings
        with warnings.catch_warnings():warnings.simplefilter('ignore');a=np.nanmean(g.reshape(500,2,500,2),axis=(1,3)).astype('f4')
        with SP:WO[(e,n)]=b
        break
    os.makedirs(D,exist_ok=True);t='%s.%d.teil.npy'%(p,os.getpid());np.save(t,a);os.replace(t,p);return a if a.size else None
def hoehen(B,epsg,ziel,form,res,da=None):
    def f(b,t,fo):
        l=transform_bounds('EPSG:%d'%epsg,CRS,*b,densify_pts=21);e0,n0,e1,n1=int(l[0]//1000),int(l[1]//1000),int(l[2]//1000),int(l[3]//1000);M=leer(((n1-n0+1)*500,(e1-e0+1)*500))
        for e in range(e0,e1+1):
            for n in range(n0,n1+1):
                a=kachel(e,n)
                if a is not None:M[(n1-n)*500:(n1-n+1)*500,(e-e0)*500:(e-e0+1)*500]=a
        if not np.isfinite(M).any():return leer(fo)
        return auf(M,CRS,from_origin(e0*1000-.5,(n1+1)*1000-.5,2,2),t,epsg,fo)
    return bloecke('slowenien',f,epsg,ziel,form,res,da,n=400,faeden=3)
