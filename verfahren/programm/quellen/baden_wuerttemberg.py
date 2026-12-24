"""Baden-Württemberg, Laserscan mit 1 m, Kacheln von 2 km (vier Textdateien je Paket)"""
NAME='DGM1, Landesamt für Geoinformation und Landentwicklung Baden-Württemberg (1 m)';LIZENZ='dl-de/by-2-0, Nennung LGL, www.lgl-bw.de'
import io,zipfile,numpy as np
from quellen import kacheln as k
def lesen(e,n):
    b=k.holen('https://opengeodata.lgl-bw.de/data/dgm/dgm1_32_%d_%d_2_bw.zip'%(e,n))
    if not b:return None
    z=zipfile.ZipFile(io.BytesIO(b));G=np.full((2000,2000),np.nan,'f4');Y=n*1000+2000
    for q in z.namelist():
        if q.endswith('.xyz'):a,x,y=k.xyz(z.read(q),1);i,j=int(Y-y),int(x-e*1000);G[i:i+1000,j:j+1000]=a
    return G,e*1000,Y
def hoehen(B,epsg,ziel,form,res,da=None):return k.raster('baden_wuerttemberg','EPSG:25832',2,(1,0),lesen,B,epsg,ziel,form,res)
