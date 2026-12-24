"""Höhen für Österreich und Südtirol: BEV ALS-DTM (1 m, gelesen auf 2 m) und DGM der Provinz Bozen (2,5 m), beide auf das Gitter gemittelt.
Österreich gilt, so weit es reicht, der Rest kommt aus Südtirol. An der Grenze wird der Unterschied der beiden Quellen gemessen und läuft in Südtirol weich aus, damit keine Stufe bleibt.
Gelesen wird in Blöcken von 5 km, fertige Blöcke liegen in ~/mm_daten/ost_*/ und werden nicht noch einmal geladen."""
import os,sys,json,math,time,numpy as np,rasterio,requests
from concurrent.futures import ThreadPoolExecutor
from rasterio.io import MemoryFile
from rasterio.warp import transform_bounds,reproject,Resampling
from rasterio.windows import from_bounds,Window
from rasterio.errors import WindowError
from rasterio.transform import from_origin
from scipy import ndimage as ndi
O=os.environ.get('MM_DATEN',os.path.expanduser('~/mm_daten'))
os.environ.update(GDAL_HTTP_MAX_RETRY='5',GDAL_HTTP_RETRY_DELAY='2',CPL_VSIL_CURL_ALLOWED_EXTENSIONS='.tif',GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR')
BEV='/vsicurl/https://data.bev.gv.at/download/ALS/DTM/20250915/ALS_DTM_CRS3035RES50000mN%dE%d.tif'
WCS='https://geoservices9.civis.bz.it/geoserver/ows?service=WCS&version=2.0.1&request=GetCoverage&coverageId=%s&subset=E(%.2f,%.2f)&subset=N(%.2f,%.2f)&format=image/tiff'
N=1000      # Kantenlänge eines Blocks in Gitterpunkten
def _auf(a,crs,t,ziel,epsg,form):
    z=np.full(form,np.nan,'f4');reproject(a,z,src_transform=t,src_crs=crs,dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.average);return z
def bev(b,ziel,epsg,form):
    """ein Block aus dem österreichischen Laserscan, NaN wo er nicht hinreicht"""
    q=transform_bounds('EPSG:%d'%epsg,'EPSG:3035',*b,densify_pts=21);q=(q[0]-20,q[1]-20,q[2]+20,q[3]+20);z=np.full(form,np.nan,'f4')
    for n in range(int(q[1]//50000),int(q[3]//50000)+1):
        for e in range(int(q[0]//50000),int(q[2]//50000)+1):
            for v in range(4):
                try:
                    with rasterio.open(BEV%(n*50000,e*50000),overview_level=0) as s:
                        w=from_bounds(max(q[0],s.bounds[0]),max(q[1],s.bounds[1]),min(q[2],s.bounds[2]),min(q[3],s.bounds[3]),s.transform).round_offsets().round_lengths().intersection(Window(0,0,s.width,s.height));a=s.read(1,window=w).astype('f4');a[(a<-400)|(a>5000)]=np.nan
                        if np.isfinite(a).any():
                            y=_auf(a,s.crs,s.window_transform(w),ziel,epsg,form);m=np.isnan(z);z[m]=y[m]
                    break
                except WindowError:break
                except rasterio.errors.RasterioIOError as x:
                    if '404' in str(x) or 'not recognized' in str(x) or 'does not exist' in str(x):break
                    if v==3:raise
                    time.sleep(3*(v+1))
    return z
def suedtirol(b,ziel,epsg,form,was='p_bz-Elevation__DigitalTerrainModel-2.5m'):
    q=transform_bounds('EPSG:%d'%epsg,'EPSG:25832',*b,densify_pts=21);q=(max(q[0]-15,604998.75),max(q[1]-15,5119998.75),min(q[2]+15,768201),min(q[3]+15,5220801))
    if q[0]+20>=q[2] or q[1]+20>=q[3]:return np.full(form,np.nan,'f4')
    for v in range(5):
        try:
            r=requests.get(WCS%(was,q[0],q[2],q[1],q[3]),timeout=300)
            if r.ok and 'tif' in r.headers.get('content-type',''):
                with MemoryFile(r.content) as m,m.open() as s:
                    a=s.read(1).astype('f4');a[(a<=0)|(a>5000)]=np.nan
                    return _auf(a,s.crs,s.transform,ziel,epsg,form) if np.isfinite(a).any() else np.full(form,np.nan,'f4')
        except requests.RequestException:pass
        time.sleep(4*(v+1))
    raise RuntimeError('Südtirol antwortet nicht %s'%(q,))
def bloecke(ziel,form,res,da):
    for i in range(0,form[0],N):
        for j in range(0,form[1],N):
            h,w=min(N,form[0]-i),min(N,form[1]-j)
            if da[i:i+h,j:j+w].any():x,y=ziel.c+j*res,ziel.f-i*res;yield i,j,h,w,(x,y-h*res,x+w*res,y)
def holen(quelle,K,ziel,form,res,da,n):
    z=np.full(form,np.nan,'f4');f=dict(bev=bev,suedtirol=suedtirol)[quelle];D=os.path.join(O,'ost_'+quelle);os.makedirs(D,exist_ok=True);L=list(bloecke(ziel,form,res,da));zahl=[0]
    def eins(k):
        i,j,h,w,b=k;p=os.path.join(D,'%d_%d_%d_%d_%d_%g.npy'%(K['epsg'],b[0],b[3],w,h,res))
        if os.path.exists(p):a=np.load(p)
        else:a=f(b,from_origin(b[0],b[3],res,res),K['epsg'],(h,w));np.save(p+'.teil.npy',a);os.rename(p+'.teil.npy',p)
        z[i:i+h,j:j+w]=a;zahl[0]+=1
        if zahl[0]%20==0:print(quelle,zahl[0],'von',len(L),flush=True)
    with ThreadPoolExecutor(n) as p:list(p.map(eins,L))
    return z
def hoehen(K,A,B,ziel,form,res,dom):
    """Beide Quellen holen und zusammenfügen. NaN bleibt nur, wo keine hinreicht (außerhalb des Stücks), das füllt laden.py aus den groben Höhen"""
    da=ndi.binary_dilation(dom[::8,::8]>0,iterations=3);da=np.kron(da,np.ones((8,8),bool))[:form[0],:form[1]]
    if da.shape!=tuple(form):da=np.pad(da,((0,form[0]-da.shape[0]),(0,form[1]-da.shape[1])),mode='edge')
    z=holen('bev',K,ziel,form,res,da,8);leer=np.isnan(z)&da;s=holen('suedtirol',K,ziel,form,res,leer,5);del leer,da
    beide=np.isfinite(z)&np.isfinite(s);d=z[beide]-s[beide];oe=int((np.isfinite(z)&(dom==1)).sum());Q=dict(oesterreich=round(float((np.isfinite(z)&(dom==1)).sum()/(dom==1).sum()),4),suedtirol=round(float((np.isnan(z)&np.isfinite(s)&(dom==1)).sum()/(dom==1).sum()),4),keine=round(float((np.isnan(z)&np.isnan(s)&(dom==1)).sum()/(dom==1).sum()),5),ueberlappung=int(beide.sum()))
    if len(d):Q.update(unterschied_median=round(float(np.median(d)),2),unterschied_5_95=[round(float(v),1) for v in np.percentile(d,[5,95])])
    print('Quellen',Q,flush=True);nd=len(d);del d
    # Übergang: im Streifen, den beide zeigen, geht die eine Quelle weich in die andere über (200 m breit, wo der Streifen reicht). Am Rand einer Quelle zählt nur die andere.
    # Die Quellen sind verschieden alt, am Gletscher liegen sie bis über 20 m auseinander, das wird so zu einer sanften Neigung und keiner Stufe
    nur=np.isnan(z)&np.isfinite(s);k=4;h,w=form[0]//k*k,form[1]//k*k;oz=np.isfinite(z)[::k,::k];os_=np.isfinite(s)[::k,::k];kein=~oz&~os_
    dz=np.minimum(ndi.distance_transform_edt(oz|kein)*res*k-res*k,200).astype('f4');ds=np.minimum(ndi.distance_transform_edt(os_|kein)*res*k-res*k,200).astype('f4');dz[~oz]=0;ds[~os_]=0;dz=np.maximum(dz,0);ds=np.maximum(ds,0)
    gew=dz/np.maximum(dz+ds*(1-dz/200),1e-3);gew[(ds<=0)&oz]=1;gew[(dz<=0)&os_]=0;gew=ndi.gaussian_filter(gew,1.5)
    for r0 in range(0,form[0],500):      # zeilenweise, das spart Speicher
        i,j=np.nonzero(beide[r0:r0+500]);i+=r0;g=ndi.map_coordinates(gew,[(i+.5)/k-.5,(j+.5)/k-.5],order=1,mode='nearest');z[i,j]=g*z[i,j]+(1-g)*s[i,j]
        i,j=np.nonzero(nur[r0:r0+500]);i+=r0;z[i,j]=s[i,j]
    Q['stufe']=stufe(z,nur,res)
    json.dump(Q,open(A+'hoehen_quellen.json','w'));np.save(A+'suedtirol_maske.npy',nur);print('Quellen',Q,flush=True);return z
def stufe(z,nur,res):
    """Wie groß ist der Sprung an der Naht, verglichen mit dem Gelände daneben? Zweite Ableitung quer zur Naht an der Naht und 40 m daneben (Mittel und 99 Prozent in Metern)"""
    n=(nur[:,1:]!=nur[:,:-1]);n[:,:12]=False;n[:,-12:]=False;i,j=np.nonzero(n);a=lambda q:z[i,j+q+1]-z[i,j+q];kr=lambda q:np.abs(a(q)-.5*(a(q-1)+a(q+1)));o=[]
    for q in (0,8,-8):
        v=kr(q);v=v[np.isfinite(v)];o.append([round(float(np.mean(v)),2),round(float(np.percentile(v,99)),1)] if len(v) else None)
    return dict(naht=o[0],daneben=o[1:],punkte=len(i))
