"""Katalonien, Laserscan des ICGC mit 2 m (Stand 2008 bis 2011) als Höhenkacheln (Farbwert = Höhe in Zehntelmetern). Ohne Anmeldung.
Die Kacheln (Stufe 15, 512 Punkte, rund 1,8 m) bleiben in ~/mm_daten/kacheln/katalonien/. Außerhalb Kataloniens gibt es keine, dort füllt die nächste Quelle.
Die feineren Höhen des ICGC (1 m und 50 cm, 2021 bis 2023) gibt der Kartendienst nur als gefärbtes Bild, nicht als Zahlen"""
NAME='Model d’elevacions del terreny 2 m, ICGC Katalonien';LIZENZ='CC BY 4.0, Nennung Institut Cartogràfic i Geològic de Catalunya'
import os,math,numpy as np,cv2
from rasterio.warp import transform_bounds,reproject,Resampling
from rasterio.transform import from_origin
from quellen.basis import bloecke,leer
from quellen import kacheln
U='https://tilemaps.icgc.cat/tileserver/tileserver.php/terreny_icgc_2m_rgb/%d/%d/%d.png';Z=15;P=512;M=20037508.342789244;T=2*M/2**Z;Q=T/P
def kachel(x,y):
    f=kacheln.O+'katalonien/%d_%d_%d.png'%(Z,x,y)
    if not os.path.exists(f):
        b=kacheln.holen(U%(Z,x,y));t='%s.%d.teil'%(f,os.getpid());open(t,'wb').write(b or b'');os.replace(t,f)
    if os.path.getsize(f)<100:return None
    a=cv2.imread(f,cv2.IMREAD_UNCHANGED)
    if a is None or a.shape[:2]!=(P,P):return None
    h=(-10000+(a[...,2].astype('f8')*65536+a[...,1].astype('f8')*256+a[...,0])*0.1).astype('f4');h[(h<-50)|(h>3500)]=np.nan
    if a.shape[2]==4:h[a[...,3]==0]=np.nan
    return h
def hoehen(B,epsg,ziel,form,res,da=None):
    os.makedirs(kacheln.O+'katalonien',exist_ok=True)
    def f(b,t,fo):
        l=transform_bounds('EPSG:%d'%epsg,'EPSG:3857',*b,densify_pts=21);x0,x1=int((l[0]-20+M)//T),int((l[2]+20+M)//T);y0,y1=int((M-l[3]-20)//T),int((M-l[1]+20)//T);G=np.full(((y1-y0+1)*P,(x1-x0+1)*P),np.nan,'f4')
        for y in range(y0,y1+1):
            for x in range(x0,x1+1):
                h=kachel(x,y)
                if h is not None:G[(y-y0)*P:(y-y0+1)*P,(x-x0)*P:(x-x0+1)*P]=h
        if not np.isfinite(G).any():return leer(fo)
        z=leer(fo);reproject(G,z,src_transform=from_origin(x0*T-M,M-y0*T,Q,Q),src_crs='EPSG:3857',dst_transform=t,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.average if res>=3 else Resampling.bilinear);return z
    return bloecke('katalonien',f,epsg,ziel,form,res,da,n=600,faeden=4)
