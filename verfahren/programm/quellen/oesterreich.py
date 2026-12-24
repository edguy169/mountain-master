"""BEV, Laserscan mit 1 m, gelesen auf 2 m (mit 1 m, wenn das Gitter 1 m hat, für Klettergärten). Eine Datei je 50 km, gelesen wird nur der nötige Ausschnitt."""
NAME="ALS-DTM, Bundesamt für Eich- und Vermessungswesen (1 m)";LIZENZ="CC BY 4.0, Nennung BEV"
import os,time,numpy as np,rasterio
from rasterio.windows import from_bounds,Window
from rasterio.errors import WindowError
from quellen.basis import bloecke,auf,transform_bounds
BEV='/vsicurl/https://data.bev.gv.at/download/ALS/DTM/20250915/ALS_DTM_CRS3035RES50000mN%dE%d.tif'
def bev(b,ziel,epsg,form,voll=False):
    """ein Block aus dem österreichischen Laserscan, NaN wo er nicht hinreicht"""
    q=transform_bounds('EPSG:%d'%epsg,'EPSG:3035',*b,densify_pts=21);q=(q[0]-20,q[1]-20,q[2]+20,q[3]+20);z=np.full(form,np.nan,'f4')
    for n in range(int(q[1]//50000),int(q[3]//50000)+1):
        for e in range(int(q[0]//50000),int(q[2]//50000)+1):
            for v in range(4):
                try:
                    with rasterio.open(BEV%(n*50000,e*50000),**({} if voll else dict(overview_level=0))) as s:
                        w=from_bounds(max(q[0],s.bounds[0]),max(q[1],s.bounds[1]),min(q[2],s.bounds[2]),min(q[3],s.bounds[3]),s.transform).round_offsets().round_lengths().intersection(Window(0,0,s.width,s.height));a=s.read(1,window=w).astype('f4');a[(a<-400)|(a>5000)]=np.nan
                        if np.isfinite(a).any():
                            y=auf(a,s.crs,s.window_transform(w),ziel,epsg,form);m=np.isnan(z);z[m]=y[m]
                    break
                except WindowError:break
                except rasterio.errors.RasterioIOError as x:
                    if '404' in str(x) or 'not recognized' in str(x) or 'does not exist' in str(x):break
                    if v==3:raise
                    time.sleep(3*(v+1))
    return z
def hoehen(B,epsg,ziel,form,res,da=None):
    os.environ.update(GDAL_HTTP_MAX_RETRY='5',GDAL_HTTP_RETRY_DELAY='2',GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR')
    voll=res<1.5;return bloecke('bev1' if voll else 'bev',lambda b,t,fo:bev(b,t,epsg,fo,voll),epsg,ziel,form,res,da,faeden=8)
