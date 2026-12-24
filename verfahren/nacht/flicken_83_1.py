"""Setzt das Canadian Digital Elevation Model (CDEM, NRCan) in die Löcher von Copernicus ein. Schreibt roh_copernicus.npy neu, das Original bleibt als roh_copernicus_orig.npy"""
import sys,os,numpy as np,cv2,rasterio
sys.path.insert(0,'/home/claude/k/83.1/mountain-master/verfahren/programm')
from rasterio.warp import reproject,Resampling
from rasterio.transform import Affine
from scipy import ndimage as ndi
from lagen import Lagen
import quellen,shutil
s=Lagen('83.1');o='/home/claude/k/83.1/tmp/roh_copernicus_orig.npy'
if not os.path.exists(o):shutil.copy(s.A+'roh_copernicus.npy',o)
z=np.load(o);c20=np.load('cop20.npy');e20=np.load('cdem20.npy');dx,dy,dh=quellen.verschiebung(c20,e20,'cdem',20.)
FL=[('South Twin',52.2010,-117.4345,1700),('Twins Tower',52.2266,-117.4405,1100),('Mount Alberta',52.2830,-117.4785,1300),('Mount Cromwell',52.2680,-117.3860,1500)]
for n,la,lo,r in FL:
    i,j=(int(v) for v in s.rc(la,lo));q=int(r/5)+40;sl=(slice(i-q,i+q),slice(j-q,j+q));S=z[sl].copy();E=np.full(S.shape,np.nan,'f4');t=Affine(5,0,s.a[2]+(j-q)*5-dx,0,-5,s.a[5]-(i-q)*5-dy)
    with rasterio.open('/vsicurl/https://datacube-prod-data-public.s3.ca-central-1.amazonaws.com/store/elevation/cdem-cdsm/cdem/cdem-canada-dem.tif') as d: reproject(rasterio.band(d,1),E,dst_transform=t,dst_crs='EPSG:32611',src_nodata=-32767,dst_nodata=np.nan,resampling=Resampling.cubic_spline)
    E=ndi.gaussian_filter(E,2)+dh;D=ndi.gaussian_filter(E-S,5);yy,xx=np.mgrid[-q:q,-q:q];m=D>12;m=ndi.binary_opening(m,iterations=5);lab,k=ndi.label(m);lc=lab[q-25:q+25,q-25:q+25];lc=lc[lc>0];m=lab==np.bincount(lc).argmax()
    m=~ndi.binary_opening(np.pad(~m,30,constant_values=True),iterations=1)[30:-30,30:-30];w=ndi.gaussian_filter(np.where(m,np.clip((D-12)/50,0,1),0).astype('f4'),6)*np.clip((r-np.hypot(yy,xx)*5)/(r*.3),0,1);N=S+w*(E-S);m=w>.5
    print(n,'Fläche ha',m.sum()*25/1e4,'höchstens +%d -%d'%((N-S).max(),-(N-S).min()),'neu max',N.max());z[sl]=N
    ims=[]
    for A in (S,E,N):
        gy,gx=np.gradient(A,5.);h=(.55+.55*gx+.55*gy)/np.sqrt(1+gx*gx+gy*gy);im=cv2.cvtColor(np.clip(h*255,0,255).astype('u1'),cv2.COLOR_GRAY2BGR);im=cv2.resize(im,(620,620));zz=cv2.resize(A,(620,620))
        for lv in range(1500,3800,100):cv2.drawContours(im,cv2.findContours((zz>lv).astype('u1'),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0],-1,(0,0,230) if lv%500==0 else (200,140,0),1)
        for p in s.osm()['punkte']:
            if p.get('natural')=='peak':
                a,b=s.rc(p['la'],p['lo']);y,x=(a-i+q)/(2*q)*620,(b-j+q)/(2*q)*620
                if 0<y<620 and 0<x<620:cv2.circle(im,(int(x),int(y)),4,(0,0,255),-1)
        ims.append(im)
    cv2.imwrite('fl_%s.jpg'%n.replace(' ','_'),np.hstack(ims))
np.save(s.A+'roh_copernicus.npy',z)
