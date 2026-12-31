"""Provinz Bozen. Im steilen Fels schleift das Geländemodell Kanten ab, dort gilt auf Wunsch (Quelle suedtirol_fels, für die Dolomiten) über 1.700 m die Oberfläche."""
NAME='Digitales Geländemodell der Autonomen Provinz Bozen (2,5 m)';LIZENZ='CC0'
import numpy as np
from scipy import ndimage as ndi
from quellen.basis import bloecke,tif,auf,leer,transform_bounds,MemoryFile
WCS='https://geoservices9.civis.bz.it/geoserver/ows?service=WCS&version=2.0.1&request=GetCoverage&coverageId=p_bz-Elevation__Digital%sModel-2.5m&subset=E(%.2f,%.2f)&subset=N(%.2f,%.2f)&format=image/tiff'
KA=(604998.75,5119998.75,768201.,5220801.)
def schicht(art,epsg,ziel,form,res,da):
    def f(b,t,fo):
        q=transform_bounds('EPSG:%d'%epsg,'EPSG:25832',*b,densify_pts=21);q=(max(q[0]-15,KA[0]),max(q[1]-15,KA[1]),min(q[2]+15,KA[2]),min(q[3]+15,KA[3]))
        if q[0]+20>=q[2] or q[1]+20>=q[3]:return leer(fo)
        x=tif(WCS%(art,q[0],q[2],q[1],q[3]),300)
        if x is None:return leer(fo)
        with MemoryFile(x) as m,m.open() as s:a=s.read(1).astype('f4');crs,tr=s.crs,s.transform
        a[(a<=50)|(a>4000)]=np.nan;return auf(a,crs,tr,t,epsg,fo) if np.isfinite(a).any() else leer(fo)
    return bloecke('bz_'+art,f,epsg,ziel,form,res,da,n=800,faeden=5)
def hoehen(B,epsg,ziel,form,res,da=None):
    z=schicht('Terrain',epsg,ziel,form,res,da);z[ndi.binary_dilation(np.isnan(z),iterations=2)]=np.nan;return z      # am Rand der Messung stehen Reste
def hoehen_fels(B,epsg,ziel,form,res,da=None):
    T=schicht('Terrain',epsg,ziel,form,res,da);O=schicht('Elevation',epsg,ziel,form,res,np.nan_to_num(T)>1600);ok=np.isfinite(T)&np.isfinite(O);o=np.where(ok,O,0);n=max(3,int(round(15/res))|1)
    gy,gx=np.gradient(ndi.uniform_filter(o,3),res);fels=ndi.binary_dilation(np.hypot(gx,gy)>1.19,iterations=max(1,int(round(10/res))))&(o>1700)&ok&~ndi.binary_dilation(~ok,iterations=2);del gx,gy      # so hoch stehen im steilen Fels keine Bäume
    g=ndi.uniform_filter(fels.astype('f4'),3);g[~ok]=0;z=(T*(1-g)+o*g).astype('f4');z[ndi.binary_dilation(np.isnan(T),iterations=3)]=np.nan;return z
