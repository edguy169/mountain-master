"""Copernicus 30 m, weltweit. Kubisch auf das feine Gitter und leicht geglättet (15 m), sonst sieht man in steilen Flanken die Treppen der 30-m-Zellen.
Steile Wände formen danach wandform.py (Schalter wandform) und einzelne Türme tuerme.py (Schalter tuerme) nach. Löcher an sehr steilen Gipfeln füllt ALOS World 3D (Schalter loecher)."""
NAME='Copernicus DEM GLO-30 (30 m)';LIZENZ='frei auch für Verkauf, Nennung ESA und Copernicus'
import os,json,numpy as np,rasterio
from rasterio.warp import Resampling
from rasterio.merge import merge
from scipy import ndimage as ndi
from quellen.basis import d
def roh(B,epsg,ziel,form,art=Resampling.cubic_spline,genau=False):
    """genau: Ausschnitt genau auf den Zellen des Originals. Ohne das rückt merge das Bild um bis zu eine halbe Zelle (15 m), je Ausschnitt anders"""
    m=.02;fs=[rasterio.open(f) for f in d.copernicus(B[0]-m,B[1]-m,B[2]+m,B[3]+m)];b=(B[1]-m,B[0]-m,B[3]+m,B[2]+m)
    if genau and fs:t=fs[0].transform;x=lambda v:t.c+round((v-t.c)/t.a)*t.a;y=lambda v:t.f+round((v-t.f)/t.e)*t.e;b=(x(b[0]),y(b[1]),x(b[2]),y(b[3]))
    a,at=merge(fs,bounds=b);return d.auf(a[0],'EPSG:4326',at,ziel,epsg,form,None,art)
def hoehen(B,epsg,ziel,form,res,da=None,K={}):
    if K.get('hoehen')=='copernicus_wand' or K.get('wandform') is not None:return roh(B,epsg,ziel,form,Resampling.cubic).astype('f4')      # wandform.py glättet selbst
    z=roh(B,epsg,ziel,form,genau=bool(K.get('felsen')))
    for q in K.get('loecher',[]):z=loch(z,q,ziel,K)
    return ndi.gaussian_filter(z,7.5/res).astype('f4')
def loch(z,q,ziel,K):
    """Copernicus hat an sehr steilen Gipfeln Löcher, die nur glatt aufgefüllt sind. Dort gelten die Höhen von ALOS World 3D (30 m, frei auch für Verkauf, mit Nennung der JAXA).
    Am Rand des Lochs wird der Unterschied weich hineingezogen, damit keine Stufe entsteht."""
    import urllib.request,rasterio
    from rasterio.warp import reproject,Resampling
    from pyproj import Transformer
    from scipy import ndimage as ndi
    D=os.path.expanduser('~/mm_daten/alos/');os.makedirs(D,exist_ok=True);api='https://planetarycomputer.microsoft.com/api/';m=.02
    S=json.load(urllib.request.urlopen(api+'stac/v1/search?collections=alos-dem&bbox=%f,%f,%f,%f'%(q['lon0']-m,q['lat0']-m,q['lon1']+m,q['lat1']+m),timeout=60));al=np.full(z.shape,np.nan,'f4')
    for f in S['features']:
        p=D+f['id']+'.tif'
        if not os.path.exists(p):urllib.request.urlretrieve(json.load(urllib.request.urlopen(api+'sas/v1/sign?href='+f['assets']['data']['href'],timeout=60))['href'],p)
        r=rasterio.open(p);a=r.read(1).astype('f4');a[a<-100]=np.nan;t=np.full(z.shape,np.nan,'f4');reproject(a,t,src_transform=r.transform,src_crs=4326,dst_transform=ziel,dst_crs=K['epsg'],resampling=Resampling.bilinear,src_nodata=np.nan,dst_nodata=np.nan);al=np.where(np.isfinite(t),t,al)
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);E=[~ziel*T.transform(lo,la) for la in (q['lat0'],q['lat1']) for lo in (q['lon0'],q['lon1'])];i0,i1=int(min(e[1] for e in E)),int(max(e[1] for e in E));j0,j1=int(min(e[0] for e in E)),int(max(e[0] for e in E))
    g=60;s=(slice(max(0,i0-g),i1+g),slice(max(0,j0-g),j1+g));c,a=z[s],al[s];a=np.where(np.isfinite(a),a,c);M=np.zeros(c.shape,bool);M[g:-g,g:-g]=True
    dist,ix=ndi.distance_transform_edt(M,return_indices=True);dd=ndi.gaussian_filter(c-a,4)[ix[0],ix[1]]*np.exp(-dist*K['res']/110.);aus=np.where(M,a+dd,c)
    print('Loch gefüllt',c.shape,'geändert bis',round(float(np.abs(aus-c).max())),'m',flush=True);z=z.copy();z[s]=aus;return z

