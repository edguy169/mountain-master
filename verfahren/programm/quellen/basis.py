"""Gemeinsames für alle Höhenquellen: holen, in Blöcken auf das Gitter der Karte rechnen, Kacheln merken, Fehler im Rohstoff füllen.
Jede Quelle ist eine Datei in diesem Ordner mit NAME, LIZENZ und hoehen(B,epsg,ziel,form,res,da). B ist der Kasten (Süd, West, Nord, Ost), ziel und form das Gitter, da das Gebiet, das gebraucht wird (oder None).
Rückgabe: Höhen in Metern auf dem Gitter, NaN wo die Quelle nichts hat."""
import os,sys,time,math,hashlib,numpy as np,rasterio,requests
from concurrent.futures import ThreadPoolExecutor
from rasterio.io import MemoryFile
from rasterio.warp import reproject,Resampling,transform_bounds
from rasterio.transform import from_origin
W=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..','werkzeug')
if W not in sys.path:sys.path.insert(0,W)
import daten as d,laender
O=d.O
_holen=d.holen
def holen(u,f,kopf=()):return _holen(u,f,('--connect-timeout','30','--speed-limit','500','--speed-time','60','--retry','6','--retry-all-errors',*kopf))      # bricht ab und fragt neu, wenn ein Dienst hängen bleibt
if d.holen.__module__!=__name__:d.holen=holen
def leer(form):return np.full(form,np.nan,'f4')
def tif(u,pause=180,versuche=6):
    """Antwort eines Kartendiensts als Bytes. None, wenn der Dienst dort nichts hat, Fehler, wenn er nicht antwortet. Ein stiller Ausfall gäbe später ein Loch in der Karte"""
    for i in range(versuche):
        try:
            r=laender.S.get(u,timeout=pause)
            if r.ok and 'tif' in r.headers.get('content-type',''):return r.content
            if r.status_code in (400,404) or r.ok:return None
        except requests.RequestException:pass
        time.sleep(2+3*i)
    raise RuntimeError('keine Antwort von '+u[:160])
def auf(a,crs,t,ziel,epsg,form,art=Resampling.average):
    z=leer(form);reproject(a,z,src_transform=t,src_crs=crs,dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=art);return z
def bloecke(name,f,epsg,ziel,form,res,da=None,n=1000,faeden=6):
    """f(kasten,ziel,form) je Block von n Punkten, viele zugleich. Fertige Blöcke liegen in ~/mm_daten/bloecke/NAME/ und werden nicht noch einmal geladen"""
    z=leer(form);D=os.path.join(O,'bloecke',name);os.makedirs(D,exist_ok=True)
    def eins(k):
        i,j=k;h,w=min(n,form[0]-i),min(n,form[1]-j)
        if da is not None and not da[max(i-20,0):i+h+20,max(j-20,0):j+w+20].any():return
        x,y=ziel.c+j*res,ziel.f-i*res;p=os.path.join(D,'%d_%.1f_%.1f_%d_%d_%g.npy'%(epsg,x,y,w,h,res))
        if os.path.exists(p):a=np.load(p)
        else:
            a=f((x,y-h*res,x+w*res,y),from_origin(x,y,res,res),(h,w));q='%s.%d.teil.npy'%(p,os.getpid());np.save(q,a);os.replace(q,p)
        z[i:i+h,j:j+w]=a
    with ThreadPoolExecutor(faeden) as p:list(p.map(eins,[(i,j) for i in range(0,form[0],n) for j in range(0,form[1],n)]))
    return z
def dienst(name,url,crs,q,gueltig,epsg,ziel,form,res,da=None,n=700,faeden=6,rand=2,netz=(0.,0.)):
    """Kartendienst, der ein Bild in seinem eigenen Netz (crs, q Meter) gibt: feiner geholt als das Gitter und gemittelt. netz: Lage der Punkte des Originals, sonst würde zweimal gemittelt"""
    from scipy import ndimage as ndi
    def f(b,t,fo):
        l=transform_bounds('EPSG:%d'%epsg,crs,*b,densify_pts=21);x0,y1=math.floor(l[0]/10/q)*10*q-10*q+netz[0],math.ceil(l[3]/10/q)*10*q+10*q+netz[1];w,h=int((l[2]+10*q-x0)/q)+1,int((y1-l[1]+10*q)/q)+1
        x=tif(url((x0,y1-h*q,x0+w*q,y1),w,h))
        if x is None:return leer(fo)
        with MemoryFile(x) as m,m.open() as s:a=s.read(1).astype('f4')
        a[(a<gueltig[0])|(a>gueltig[1])|(a==0)]=np.nan
        if not np.isfinite(a).any():return leer(fo)
        if rand and np.isnan(a).any():a[ndi.binary_dilation(~np.isfinite(a),iterations=rand)]=np.nan      # am Rand der Daten stehen Mischwerte
        return auf(a,crs,from_origin(x0,y1,q,q),t,epsg,fo,Resampling.average if q<=res else Resampling.bilinear)
    return bloecke(name,f,epsg,ziel,form,res,da,n,faeden)
def datei(f,epsg,ziel,form,art=Resampling.bilinear):
    with rasterio.open(f) as s:
        z=leer(form);reproject(rasterio.band(s,1),z,src_transform=s.transform,src_crs=s.crs,dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=s.nodata,dst_nodata=np.nan,resampling=art);return z
def nullhoehe(z,B,epsg,ziel,form,name):
    """ArcticDEM und REMA messen über dem Ellipsoid, das sind je nach Gegend 60 m zu tief bis 60 m zu hoch über dem Meer. Der Unterschied zu Copernicus (über dem Meer) wird über der ganzen Karte abgezogen (mittlerer Wert der flachen Stellen)"""
    from quellen import copernicus
    if not np.isfinite(z).any():return z
    c=copernicus.roh(B,epsg,ziel,form);k=max(1,int(len(z)/1500));u=(z-c)[::k,::k];gy,gx=np.gradient(c[::k,::k],abs(ziel.e)*k);m=np.isfinite(u)&(np.hypot(gx,gy)<.36)
    if m.sum()<500:m=np.isfinite(u)
    if not m.any():print('!',name,'Nullhöhe nicht bestimmt',flush=True);return z
    v=float(np.median(u[m]));print(name,'Nullhöhe um %.1f m berichtigt (Streuung %.1f m)'%(v,float(np.median(np.abs(u[m]-v)))),flush=True);return (z-v).astype('f4')
