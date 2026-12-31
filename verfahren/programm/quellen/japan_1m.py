"""Japan, Laserscan mit 1 m, wo es ihn gibt (Kachelbilder dem1a der GSI, Stufe 17), sonst leer: danach die Quelle japan nennen. Bringt nur etwas unter 4 m Raster: japan (5 m) kommt aus demselben Laserscan und passt auf 0,1 m"""
NAME='DEM1A, Geospatial Information Authority of Japan (1 m)';LIZENZ='frei mit Nennung GSI'
import math,numpy as np,cv2
from quellen import kacheln as k
from rasterio.warp import transform_bounds,reproject,Resampling
from rasterio.transform import from_origin
def hoehen(B,epsg,ziel,form,res,da=None):
    """Nur Kacheln, die das Stück (da) berühren, zwölf zugleich. Ab 4 m Raster werden je 4 mal 4 Punkte gemittelt, sonst reicht bei großen Stücken der Speicher nicht"""
    from concurrent.futures import ThreadPoolExecutor
    from pyproj import Transformer
    q=transform_bounds('EPSG:%d'%epsg,'EPSG:3857',ziel.c-5,ziel.f-form[0]*res-5,ziel.c+form[1]*res+5,ziel.f+5,densify_pts=21);H=math.pi*6378137;g=2*H/2**17;i0,i1,j0,j1=int((q[0]+H)//g),int((q[2]+H)//g),int((H-q[3])//g),int((H-q[1])//g)
    t=4 if res>=4 else 1;n=256//t;G=np.full(((j1-j0+1)*n,(i1-i0+1)*n),np.nan,'f4')
    if da is None:W=[(i,j) for i in range(i0,i1+1) for j in range(j0,j1+1)]
    else:
        s=max(1,int(60/res));yy,xx=np.nonzero(da[::s,::s]);T=Transformer.from_crs(epsg,3857,always_xy=True);X,Y=T.transform(ziel.c+(xx*s+.5)*res,ziel.f-(yy*s+.5)*res);W=set()
        for a in (-40,40):
            for b in (-40,40):W|=set(zip(((np.asarray(X)+a+H)//g).astype(int).tolist(),((H-np.asarray(Y)+b)//g).astype(int).tolist()))
        W=[(i,j) for i,j in W if i0<=i<=i1 and j0<=j<=j1]
    def eins(ij):
        i,j=ij;b=k.holen('https://cyberjapandata.gsi.go.jp/xyz/dem1a_png/17/%d/%d.png'%(i,j))
        if b is None:return
        p=cv2.imdecode(np.frombuffer(b,'u1'),1).astype('i4');v=p[...,2]*65536+p[...,1]*256+p[...,0];a=np.where(v<2**23,v*.01,(v-2**24)*.01).astype('f4');a[v==2**23]=np.nan
        if t>1:
            a=a.reshape(n,t,n,t).transpose(0,2,1,3).reshape(n,n,-1);m=np.isfinite(a);z=m.sum(2);a=np.where(z>=t*t//2,np.where(m,a,0).sum(2)/np.maximum(z,1),np.nan)
        G[(j-j0)*n:(j-j0+1)*n,(i-i0)*n:(i-i0+1)*n]=a
    with ThreadPoolExecutor(12) as P:list(P.map(eins,W))
    z=np.full(form,np.nan,'f4')
    if np.isfinite(G).any():reproject(G,z,src_transform=from_origin(i0*g-H,H-j0*g,g/n,g/n),src_crs='EPSG:3857',dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.bilinear if res<=1.5 or t>1 else Resampling.average)
    return z
