"""Höhen für die Dolomiten aus drei freien Quellen ohne Anmeldung (geprüft am 24.12.2026):
1. Südtirol, Laserhöhen 2,5 m (Autonome Provinz Bozen, CC0). Reicht über die Grenze bis südlich der Drei Zinnen. Oberfläche (DSM) im steilen Fels, denn das
   Geländemodell (DTM) schleift dort Kanten ab, sonst das Geländemodell ohne Bäume.
2. Venetien, Laserhöhen 5 m (Regione del Veneto, IODL 2.0), Kacheln von 2 km, Liste rv:c0101071_lidar5m.
3. HR-DTM-5m für ganz Italien (CNR IRPI, CC BY 4.0) nur dort, wo beide nichts haben.
hoehen(B,epsg,ziel,form,res) gibt das lückenlose Raster und je Punkt die Nummer der Quelle (1, 2, 3, 0 keine)."""
import os,json,glob,time,zipfile,subprocess,urllib.parse,numpy as np,rasterio
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds,reproject,Resampling
from rasterio.windows import from_bounds,Window
from rasterio.io import MemoryFile
from scipy import ndimage as ndi
import requests
import daten as d
BZ='https://geoservices9.civis.bz.it/geoserver/ows?service=WCS&version=2.0.1&request=GetCoverage&format=image/tiff&coverageId=p_bz-Elevation__Digital%sModel-2.5m&subset=E(%d,%d)&subset=N(%d,%d)'
IDT='https://idt3.regione.veneto.it/idt-api/download/layerDownload/getlistaDatiStatici'
LISTE='https://idt2-geoserver.regione.veneto.it/geoserver/wfs?service=WFS&VERSION=1.0.0&REQUEST=GetFeature&typeName=rv:c0101071_lidar5m&outputFormat=SHAPE-ZIP'
HR='/vsicurl/https://zenodo.org/api/records/24009736/files/HRDM5m_20261030_cog.tif/content'
def suedtirol(x0,y0,x1,y1):
    """2,5 m, auf 5 m gemittelt, im Netz EPSG 32632 (für die Höhe gleich 25832). Ränder auf 5 m. Rückgabe Raster, linke obere Ecke"""
    S=[];n=8000
    from concurrent.futures import ThreadPoolExecutor
    f0=os.path.join(d.O,'bz_da_%d_%d_%d_%d.npz'%(x0,y0,x1,y1))      # erst grob fragen, wo es Daten gibt, leere Kacheln nicht holen
    if not os.path.exists(f0):
        r=requests.get(BZ%('Terrain',x0,x1,y0,y1)+'&scalefactor=0.02',timeout=300)
        with MemoryFile(r.content) as m,m.open() as s:a=s.read(1);t=s.transform;i,j=np.nonzero((a>150)&(a<4000));np.savez(f0,x=t.c+(j+.5)*t.a,y=t.f+(i+.5)*t.e)
    da=np.load(f0);gibt=lambda x,y:bool(((da['x']>x-300)&(da['x']<x+n+300)&(da['y']>y-300)&(da['y']<y+n+300)).any())
    for art in ('Terrain','Elevation'):
        Z=np.full(((y1-y0)//5,(x1-x0)//5),np.nan,'f4')
        def eine(k):
                x,y=k;f=os.path.join(d.O,'bz_%s_%d_%d_%d_%d.npy'%(art,x,y,min(x+n,x1),min(y+n,y1)))
                if not os.path.exists(f):
                    for v in range(5):
                        try:
                            r=requests.get(BZ%(art,x,min(x+n,x1),y,min(y+n,y1)),timeout=300)
                            if 'tif' not in r.headers.get('content-type',''):a=None;break
                            with MemoryFile(r.content) as m,m.open() as s:a=s.read(1).astype('f4')
                            break
                        except requests.RequestException:time.sleep(3)
                    if a is None:a=np.full(((min(y+n,y1)-y)*2//5,(min(x+n,x1)-x)*2//5),np.nan,'f4')
                    a[(a<150)|(a>4000)]=np.nan;h,w=a.shape[0]//2*2,a.shape[1]//2*2;a=a[:h,:w].reshape(h//2,2,w//2,2).mean((1,3));np.save(f,a)
        L=[(x,y) for y in range(y0,y1,n) for x in range(x0,x1,n) if gibt(x,y)]
        with ThreadPoolExecutor(4) as p:list(p.map(eine,L))
        for x,y in L:
                a=np.load(os.path.join(d.O,'bz_%s_%d_%d_%d_%d.npy'%(art,x,y,min(x+n,x1),min(y+n,y1))));r0=(y1-min(y+n,y1))//5;c0=(x-x0)//5;Z[r0:r0+a.shape[0],c0:c0+a.shape[1]]=a[:Z.shape[0]-r0,:Z.shape[1]-c0]
        S.append(Z)
    T,O=S;ok=np.isfinite(T)&np.isfinite(O);o=np.where(ok,O,0);gy,gx=np.gradient(ndi.uniform_filter(o,3),5.);steil=np.degrees(np.arctan(np.hypot(gx,gy)))
    fels=ndi.binary_dilation(steil>50,iterations=2)&(o>1700)      # im hohen steilen Fels stehen keine Bäume, dort gilt die Oberfläche
    g=ndi.uniform_filter(fels.astype('f4'),3);Z=np.where(ok,T*(1-g)+O*g,np.nan).astype('f4')
    rand=ndi.binary_dilation(~ok,iterations=3);Z[rand]=np.nan;return Z      # am Rand der Messung stehen Reste
def venetien(B):
    """alle 5-m-Kacheln im Kasten holen und zu einem Bild (EPSG 6876) zusammensetzen"""
    import geopandas as gpd
    from shapely.geometry import box
    f=os.path.join(d.O,'veneto5_%.3f_%.3f_%.3f_%.3f.tif'%tuple(B))
    if os.path.exists(f):return f
    q=d.holen(LISTE,'veneto_lidar5m.zip',['--retry-all-errors','--retry','12','-k']) if not os.path.exists(os.path.join(d.O,'veneto_lidar5m.zip')) else os.path.join(d.O,'veneto_lidar5m.zip')
    k=gpd.read_file('zip://'+q).to_crs(4326);k=k[k.intersects(box(B[1],B[0],B[3],B[2]))];O=os.path.join(d.O,'veneto5/');os.makedirs(O,exist_ok=True)
    for lauf in range(12):      # der Dienst gibt manchmal andere Kacheln zurück als verlangt, deshalb so lange fragen, bis alle da sind
        da={os.path.basename(x)[:10] for x in glob.glob(O+'*.zip')};L=[(i,n) for i,n in zip(k.id_pol,k.nome) if n not in da];n=(25,10,5,1)[min(lauf,3)]
        if not L:break
        for i in range(0,len(L),n):
            c=json.dumps(dict(listaDati=[dict(codice=x[0],type='MODELLI_DIGITALI_DTM_LIDAR5') for x in L[i:i+n]]));p=O+'teil.bin';subprocess.run(['curl','-sSG','-m','90',IDT,'--data-urlencode','listSelectedDati='+c,'-o',p])
            try:
                with zipfile.ZipFile(p) as z:
                    for x in z.namelist():open(O+os.path.basename(x),'wb').write(z.read(x))
            except Exception:time.sleep(2)
    T=[]
    for n in k.nome:
        if not os.path.exists(O+n+'.asc.zip'):print('Kachel fehlt',n);continue
        with zipfile.ZipFile(O+n+'.asc.zip') as z:t=z.read(z.namelist()[0]).decode('latin1').split('\n',6)
        h={l.split()[0].lower():float(l.split()[1]) for l in t[:6]};a=np.array(t[6].split(),'f4').reshape(int(h['nrows']),int(h['ncols']));a[(a<50)|(a>3400)]=np.nan;T.append((h['xllcenter']-2.5,h['yllcenter']-2.5+5*a.shape[0],a))
    x0=min(t[0] for t in T);y1=max(t[1] for t in T);w=int((max(t[0]+5*t[2].shape[1] for t in T)-x0)/5);h=int((y1-min(t[1]-5*t[2].shape[0] for t in T))/5);M=np.full((h,w),np.nan,'f4')
    for x,y,a in T:r,c=round((y1-y)/5),round((x-x0)/5);q=M[r:r+a.shape[0],c:c+a.shape[1]];m=np.isfinite(a);q[m]=a[m]
    leer=np.isnan(M);v=M[tuple(ndi.distance_transform_edt(leer,return_distances=False,return_indices=True))]      # Messfehler: einzelne Punkte und schmale Streifen an Kachelrändern, die über 100 m zu tief liegen
    M[(np.abs(v-ndi.median_filter(v,5))>250)|(ndi.grey_closing(v,(9,9))-v>140)]=np.nan
    with rasterio.open(f,'w',driver='GTiff',width=w,height=h,count=1,dtype='float32',crs='EPSG:6876',transform=from_origin(x0,y1,5,5),nodata=np.nan,compress='deflate',predictor=3,tiled=True) as o:o.write(M,1)
    return f
def italien5(B):
    f=os.path.join(d.O,'hrdtm5_%.3f_%.3f_%.3f_%.3f.tif'%tuple(B))
    if os.path.exists(f):return f
    os.environ.update(GDAL_HTTP_MAX_RETRY='6',GDAL_HTTP_RETRY_DELAY='2');os.environ.pop('CPL_VSIL_CURL_ALLOWED_EXTENSIONS',None)      # laender.py erlaubt sonst nur Adressen, die auf .tif enden
    with rasterio.open(HR) as s:
        w=from_bounds(*transform_bounds(4326,s.crs,B[1],B[0],B[3],B[2],densify_pts=21),s.transform).round_offsets().round_lengths()
        with rasterio.open(f+'.teil',"w",driver='GTiff',width=w.width,height=w.height,count=1,dtype='float32',crs=s.crs,transform=s.window_transform(w),tiled=True,compress='deflate',predictor=3,nodata=np.nan) as o:
            for r in range(0,int(w.height),1024):n=min(1024,int(w.height)-r);o.write(s.read(1,window=Window(w.col_off,w.row_off+r,w.width,n)),1,window=Window(0,r,w.width,n))
    os.rename(f+'.teil',f);return f
def hoehen(B,epsg,ziel,form,res):
    h,w=form;xa,yb=ziel.c,ziel.f;x0=int(xa//5*5)-20;y1=int(-(-yb//5)*5)+20;x1=int(-(-(xa+w*res)//5)*5)+20;y0=int((yb-h*res)//5*5)-20
    B=(B[0]-.01,B[1]-.015,B[2]+.01,B[3]+.015)
    def auf(a,crs,t):z=np.full(form,np.nan,'f4');reproject(a,z,src_transform=t,src_crs=crs,dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.bilinear);return z
    def datei(f):
        with rasterio.open(f) as s:return auf(rasterio.band(s,1),s.crs,s.transform)
    bz=auf(suedtirol(x0,y0,x1,y1),'EPSG:32632',from_origin(x0,y1,5,5));ve=datei(venetien(B));q=np.zeros(form,'u1')
    g=np.isfinite(bz)&np.isfinite(ve)
    if g.any():u=(bz-ve)[g];print('Südtirol gegen Venetien: gemeinsam km²',round(float(g.sum())*res*res/1e6,1),'Unterschied Mitte',round(float(np.median(u)),2),'m, 90 % unter',round(float(np.percentile(np.abs(u-np.median(u)),90)),2),'m',flush=True)
    z=bz.copy();q[np.isfinite(z)]=1
    def dazu(z,neu,nr,breit=60.):      # Naht: der Unterschied an der Grenze läuft über rund 60 m weich aus
        leer=np.isnan(z)
        if not leer.any():return z
        m=leer&np.isfinite(neu)
        if leer.all():z[m]=neu[m];q[m]=nr;return z
        beide=~leer&np.isfinite(neu)
        if beide.any():
            dist,ix=ndi.distance_transform_edt(~beide,return_indices=True);u=np.where(beide,np.clip(z-neu,-15,15),0).astype('f4');u=ndi.gaussian_filter(u,3)/np.maximum(ndi.gaussian_filter(beide.astype('f4'),3),1e-3)
            i,j=np.nonzero(m&(dist*res<breit*4));z[m]=neu[m];z[i,j]+=u[ix[0][i,j],ix[1][i,j]]*np.exp(-dist[i,j]*res/breit)
        else:z[m]=neu[m]
        q[m]=nr;return z
    z=dazu(z,ve,2);del ve,bz
    if np.isnan(z).any():z=dazu(z,datei(italien5(B)),3)
    print('Anteil der Quellen in Prozent (keine, Südtirol, Venetien, Italien 5 m)',np.round(np.bincount(q.ravel(),minlength=4)/q.size*100,1).tolist(),flush=True);return z,q
