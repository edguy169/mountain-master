"""Japan, Laserscan mit 1 m, wo es ihn gibt (Kachelbilder dem1a der GSI, Stufe 17), sonst leer: danach die Quelle japan nennen"""
NAME='DEM1A, Geospatial Information Authority of Japan (1 m)';LIZENZ='frei mit Nennung GSI'
import math,numpy as np,cv2
from quellen import kacheln as k
from rasterio.warp import transform_bounds,reproject,Resampling
from rasterio.transform import from_origin
def hoehen(B,epsg,ziel,form,res,da=None):
    q=transform_bounds('EPSG:%d'%epsg,'EPSG:3857',ziel.c-5,ziel.f-form[0]*res-5,ziel.c+form[1]*res+5,ziel.f+5,densify_pts=21);H=math.pi*6378137;g=2*H/2**17;i0,i1,j0,j1=int((q[0]+H)//g),int((q[2]+H)//g),int((H-q[3])//g),int((H-q[1])//g);G=np.full(((j1-j0+1)*256,(i1-i0+1)*256),np.nan,'f4')
    for i in range(i0,i1+1):
        for j in range(j0,j1+1):
            b=k.holen('https://cyberjapandata.gsi.go.jp/xyz/dem1a_png/17/%d/%d.png'%(i,j))
            if b is None:continue
            p=cv2.imdecode(np.frombuffer(b,'u1'),1).astype('i4');v=p[...,2]*65536+p[...,1]*256+p[...,0];a=np.where(v<2**23,v*.01,(v-2**24)*.01).astype('f4');a[v==2**23]=np.nan;G[(j-j0)*256:(j-j0+1)*256,(i-i0)*256:(i-i0+1)*256]=a
    z=np.full(form,np.nan,'f4');reproject(G,z,src_transform=from_origin(i0*g-H,H-j0*g,g/256,g/256),src_crs='EPSG:3857',dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.bilinear if res<=1.5 else Resampling.average);return z
