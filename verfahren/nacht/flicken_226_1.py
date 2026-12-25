import sys;sys.path.insert(0,'/home/claude/k/226.1/mountain-master/verfahren/programm')
import lagen,numpy as np,rasterio,os,shutil
from scipy import ndimage as ndi
from rasterio.warp import reproject,Resampling
from rasterio.transform import Affine
L=lagen.Lagen('226.1');f=L.A+'roh_copernicus.npy';o='/home/claude/k/226.1/roh_orig.npy';shutil.copy(f,o);z=np.load(o)
i0,j0=map(int,L.rc(51.425,-125.35));i1,j1=map(int,L.rc(51.340,-125.145));i0,j0=max(i0,0),max(j0,0);S=z[i0:i1,j0:j1].copy();E=np.full(S.shape,np.nan,'f4');t=Affine(5,0,L.a[2]+j0*5,0,-5,L.a[5]-i0*5)
with rasterio.open('/vsicurl/https://datacube-prod-data-public.s3.ca-central-1.amazonaws.com/store/elevation/cdem-cdsm/cdem/cdem-canada-dem.tif') as d:reproject(rasterio.band(d,1),E,dst_transform=t,dst_crs='EPSG:32610',src_nodata=-32767,dst_nodata=np.nan,resampling=Resampling.cubic_spline)
print('leer',np.isnan(E).sum());E=np.where(np.isnan(E),S,E);E=ndi.gaussian_filter(E,2.2);gy,gx=np.gradient(ndi.gaussian_filter(E,8),5.);m=ndi.binary_dilation(ndi.binary_opening(np.hypot(gx,gy)>.45,iterations=4),iterations=20);m=ndi.binary_fill_holes(m)
yy,xx=np.mgrid[:S.shape[0],:S.shape[1]];r=np.minimum.reduce([yy,xx,S.shape[0]-1-yy,S.shape[1]-1-xx])*5
w=np.clip(ndi.gaussian_filter(m.astype('f4'),16)*1.0,0,1)*np.clip(r/400,0,1);N=S+w*(E-S);z[i0:i1,j0:j1]=N;print('Anteil',(w>.5).sum()*25/1e6,'km2',np.percentile(N-S,[1,50,99]));np.save(f,z)
