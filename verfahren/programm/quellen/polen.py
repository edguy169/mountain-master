"""Polen, Laserscan des Landes (NMT 1 m, GUGiK). Der polnische Dienst selbst (mapy.geoportal.gov.pl) ist nicht von überall erreichbar, deshalb kommen die Höhen über die
freien Höhenkacheln von Mapterhorn (tiles.mapterhorn.com, Terrarium-Kacheln mit 512 Punkten), gelesen in Stufe 14 (rund 3 m). Mapterhorn füllt außerhalb der Länderdaten mit Copernicus,
darum zählt diese Quelle nur innerhalb des Kastens in GEBIETE und nach den Quellen der Nachbarländer."""
NAME='NMT 1 m, GUGiK (Laserscan), über Mapterhorn';LIZENZ='frei mit Nennung, Główny Urząd Geodezji i Kartografii (GUGiK), Kacheln © Mapterhorn'
import os,time,math,numpy as np,requests,cv2
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds
from quellen.basis import bloecke,auf,leer,O
U='https://tiles.mapterhorn.com/%d/%d/%d.webp';D=os.path.join(O,'polen');Z=14;N=512;W=20037508.342789244;S=requests.Session()
def kachel(x,y):
    p=os.path.join(D,'%d_%d_%d.webp'%(Z,x,y))
    if not os.path.exists(p):
        for i in range(8):
            try:
                r=S.get(U%(Z,x,y),timeout=60)
                if r.status_code==404:return None
                if r.ok and len(r.content)>100:
                    os.makedirs(D,exist_ok=True);t='%s.%d.teil'%(p,os.getpid());open(t,'wb').write(r.content);os.replace(t,p);break
            except requests.RequestException:pass
            time.sleep(1+2*i)
        else:raise RuntimeError('keine Antwort von '+U%(Z,x,y))
    b=cv2.imdecode(np.fromfile(p,'u1'),cv2.IMREAD_UNCHANGED)
    if b is None or b.shape[0]!=N:return None
    b=b.astype('f4');return b[:,:,2]*256+b[:,:,1]+b[:,:,0]/256-32768      # cv2 liefert Blau, Grün, Rot
def hoehen(B,epsg,ziel,form,res,da=None):
    k=2*W/2**Z
    def f(b,t,fo):
        l=transform_bounds('EPSG:%d'%epsg,'EPSG:3857',*b,densify_pts=21);x0,x1=int((l[0]+W)//k),int((l[2]+W)//k);y0,y1=int((W-l[3])//k),int((W-l[1])//k);M=leer(((y1-y0+1)*N,(x1-x0+1)*N))
        for x in range(x0,x1+1):
            for y in range(y0,y1+1):
                a=kachel(x,y)
                if a is not None:M[(y-y0)*N:(y-y0+1)*N,(x-x0)*N:(x-x0+1)*N]=a
        M[M<-400]=np.nan
        if not np.isfinite(M).any():return leer(fo)
        return auf(M,'EPSG:3857',from_origin(x0*k-W,W-y0*k,k/N,k/N),t,epsg,fo)
    return bloecke('polen',f,epsg,ziel,form,res,da,n=400,faeden=4)
