"""Ganz Italien aus den Laserdaten aller Regionen zusammengesetzt, für Stellen ohne eigene Quelle der Region."""
NAME="HR-DTM-5m, CNR IRPI (5 m)";LIZENZ="CC BY 4.0"
import os,json,glob,time,zipfile,subprocess,numpy as np,rasterio
from scipy import ndimage as ndi
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds
from rasterio.windows import from_bounds,Window
from quellen.basis import d,datei
HR='/vsicurl/https://zenodo.org/api/records/24009736/files/HRDM5m_20261030_cog.tif/content'
def bild(B):
    f=os.path.join(d.O,'hrdtm5_%.3f_%.3f_%.3f_%.3f.tif'%tuple(B))
    if os.path.exists(f):return f
    os.environ.update(GDAL_HTTP_MAX_RETRY='6',GDAL_HTTP_RETRY_DELAY='2');os.environ.pop('CPL_VSIL_CURL_ALLOWED_EXTENSIONS',None)      # laender.py erlaubt sonst nur Adressen, die auf .tif enden
    with rasterio.open(HR) as s:
        w=from_bounds(*transform_bounds(4326,s.crs,B[1],B[0],B[3],B[2],densify_pts=21),s.transform).round_offsets().round_lengths()
        with rasterio.open(f+'.teil',"w",driver='GTiff',width=w.width,height=w.height,count=1,dtype='float32',crs=s.crs,transform=s.window_transform(w),tiled=True,compress='deflate',predictor=3,nodata=np.nan) as o:
            for r in range(0,int(w.height),1024):n=min(1024,int(w.height)-r);o.write(s.read(1,window=Window(w.col_off,w.row_off+r,w.width,n)),1,window=Window(0,r,w.width,n))
    os.rename(f+'.teil',f);return f
def hoehen(B,epsg,ziel,form,res,da=None):return datei(bild((B[0]-.01,B[1]-.015,B[2]+.01,B[3]+.015)),epsg,ziel,form)
