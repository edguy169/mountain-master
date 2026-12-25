import sys,json,os,shutil,numpy as np,cv2,rasterio
sys.path.insert(0,'/home/claude/k/218.1/mountain-master/verfahren/programm')
from lagen import Lagen;import quellen
from scipy import ndimage as ndi
from rasterio.warp import reproject,Resampling
from rasterio.transform import Affine
s=Lagen('218.1');o='/home/claude/k/218.1/tmp/roh_orig.npy';F=s.A+'roh_arktis.npy'
if not os.path.exists(o):shutil.copy(F,o)
z=np.load(o);E=np.full(z.shape,np.nan,'f4')
with rasterio.open('/vsicurl/https://datacube-prod-data-public.s3.ca-central-1.amazonaws.com/store/elevation/cdem-cdsm/cdem/cdem-canada-dem.tif') as d:reproject(rasterio.band(d,1),E,dst_transform=Affine(*s.a),dst_crs='EPSG:32609',src_nodata=-32767,dst_nodata=np.nan,resampling=Resampling.cubic_spline)
k=4;v=quellen.verschiebung(z[::k,::k],E[::k,::k],'cdem',20.);E=quellen.schieben(E,*v,5.);E=ndi.gaussian_filter(E,2)
i,j=s.rc(62.1143,-127.6970);yy,xx=np.ogrid[:z.shape[0],:z.shape[1]];r=np.hypot(yy-i,xx-j)*5;w=np.clip((1000-r)/350,0,1);w=(w*w*(3-2*w)).astype('f4')
D=ndi.gaussian_filter(np.nan_to_num(E-z),4);m=ndi.binary_opening(np.abs(D)>45,iterations=6);lab,k=ndi.label(m);g=np.bincount(lab.ravel());m=(g>1600)[lab]&m
m=ndi.binary_dilation(ndi.binary_closing(m,iterations=12),iterations=16);w=np.maximum(w,np.clip(ndi.gaussian_filter(m.astype('f4'),10)*1.3-.15,0,1))
n=np.where((w>0)&np.isfinite(E),z*(1-w)+np.nan_to_num(E)*w,z).astype('f4');d_=s.dom>0;print('Flicken im Stück %.1f Prozent, höchstens'%(100*(w[d_]>.5).mean()),float((n-z)[d_].max()),float((n-z)[d_].min()));np.save(F,n)
i,j=(int(v) for v in s.rc(62.0937845,-127.6684351));print('Harrison Smith',n[i-30:i+31,j-30:j+31].max());sys.exit()
# Mittellinie der Südostwand
ii,jj=int(i),int(j);S=n[ii-160:ii+160,jj-160:jj+160];c=[q[:,0] for q in cv2.findContours((ndi.gaussian_filter(S,4)>2240).astype('u1'),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0]];c=max(c,key=len);print(len(c))
P=[(*s.ll(ii-160+y,jj-160+x),x-160,y-160) for x,y in c];P=[p for p in P if -20<p[2]<45 and p[3 if 0 else 2]<75 and p[2]>-25 and p[3]>-25 and p[3]<75]
print([(round(p[0],5),round(p[1],5),p[2]*5,p[3]*5) for p in P[::6]])
print('Profil vom Gipfel nach SO',[int(n[ii+int(d*.7/5),jj+int(d*.7/5)]) for d in range(-150,500,25)])
print('höchster 100 m',n[ii-20:ii+21,jj-20:jj+21].max(),np.unravel_index(n[ii-20:ii+21,jj-20:jj+21].argmax(),(41,41)))
