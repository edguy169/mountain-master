"""Genaue Hoehendaten der Laender. Ein Aufruf reicht:
   z,ziel,quelle,namen = beste_hoehen(la0,lo0,la1,lo1,epsg,res)
z ist lueckenlos (Rest aus NASA 8 m oder Copernicus 30 m), quelle je Punkt die Nummer in namen.
Alles ohne Schluessel ausser NASA. Getestet am 17.12.2026, siehe Tabelle in REGELN.md Abschnitt 6."""
import os,math,json,re,subprocess,numpy as np,rasterio,requests
from concurrent.futures import ThreadPoolExecutor
from rasterio.windows import from_bounds,Window
from rasterio.warp import transform_bounds,Resampling
from rasterio.io import MemoryFile
from scipy.ndimage import gaussian_filter
import daten as d
os.environ.update(GDAL_HTTP_MAX_RETRY='4',GDAL_HTTP_RETRY_DELAY='1',CPL_VSIL_CURL_ALLOWED_EXTENSIONS='.tif,.tiff')
S=requests.Session();S.headers['User-Agent']='MountainMasterResearch/1.0'
def _hol(u,n=4,**k):
    import time
    for i in range(n):
        try:
            r=S.get(u,timeout=120,**k)
            if r.status_code in(404,400):return None
            if r.ok:return r
        except requests.RequestException:pass
        time.sleep(2*(i+1))
    return None
def _rein(z,f,ziel,epsg,res,nod=None):
    """liest eine Datei (Pfad, /vsicurl/ oder Bytes) und setzt sie dort ein, wo z noch leer ist"""
    h,w=z.shape;x0,y1=ziel.c,ziel.f;kasten=(x0,y1-h*res,x0+w*res,y1)
    def lies(s):
        b=transform_bounds('EPSG:%d'%epsg,s.crs,*kasten,densify_pts=21);b=(max(b[0],s.bounds[0]),max(b[1],s.bounds[1]),min(b[2],s.bounds[2]),min(b[3],s.bounds[3]))
        if b[0]>=b[2] or b[1]>=b[3]:return
        fe=from_bounds(*b,s.transform);k=max(1,int(res/abs(s.res[0])/1.01)) if not s.crs.is_geographic else 1
        fe=fe.round_offsets().round_lengths();a=s.read(1,window=fe,out_shape=(max(1,int(fe.height//k)),max(1,int(fe.width//k))),resampling=Resampling.average if k>1 else Resampling.nearest).astype('f4')
        t=s.window_transform(fe)*rasterio.Affine.scale(fe.width/a.shape[1],fe.height/a.shape[0]);n=s.nodata if nod is None else nod;a[~np.isfinite(a)|(a<-500)|(a>9000)]=np.nan
        if n is not None:a[a==n]=np.nan
        q=transform_bounds(s.crs,'EPSG:%d'%epsg,*b,densify_pts=21);r0,r1=max(0,int((y1-q[3])/res)-2),min(h,int((y1-q[1])/res)+3);c0,c1=max(0,int((q[0]-x0)/res)-2),min(w,int((q[2]-x0)/res)+3)
        if r1<=r0 or c1<=c0:return
        return (r0,r1,c0,c1),d.auf(a,s.crs,t,ziel*rasterio.Affine.translation(c0,r0),epsg,(r1-r0,c1-c0),np.nan,Resampling.bilinear)
    if isinstance(f,bytes):
        with MemoryFile(f) as m,m.open() as s:o=lies(s)
    else:
        with rasterio.open(f) as s:o=lies(s)
    if o is None:return
    (r0,r1,c0,c1),b=o;t=z[r0:r1,c0:c1];m=np.isnan(t)&np.isfinite(b);t[m]=b[m]
def _viele(z,L,ziel,epsg,res,n=12):
    def eins(u):
        y=np.full(z.shape,np.nan,'f4') if len(L)<9 else None
        for i in range(3):
            try:
                if y is not None:_rein(y,u,ziel,epsg,res);return y
                _rein(z,u,ziel,epsg,res);return None
            except rasterio.errors.RasterioIOError:pass
    with ThreadPoolExecutor(n) as p:
        for y in p.map(eins,L):
            if y is not None:m=np.isnan(z);z[m]=y[m]
    return z
def _leer(form):return np.full(form,np.nan,'f4')
def schweiz(B,epsg,ziel,form,res):
    L={};u='https://data.geo.admin.ch/api/stac/v1/collections/ch.swisstopo.swissalti3d/items?limit=100&bbox=%f,%f,%f,%f'%(B[1],B[0],B[3],B[2])
    while u:
        r=_hol(u)
        if r is None:break
        j=r.json()
        for x in j['features']:
            k='_'.join(x['id'].split('_')[2:]);a=[v['href'] for v in x['assets'].values() if '_2_2056' in v['href'] and v['href'].endswith('.tif')]
            if a and x['id']>L.get(k,('',))[0]:L[k]=(x['id'],a[0])
        u=next((l['href'] for l in j['links'] if l['rel']=='next'),None)
    return _viele(_leer(form),['/vsicurl/'+v[1] for v in L.values()],ziel,epsg,res)
def _kacheln(form,ziel,res,n):
    h,w=form
    for r in range(0,h,n):
        for c in range(0,w,n):hh,ww=min(n,h-r),min(n,w-c);yield r,c,hh,ww,(ziel.c+c*res,ziel.f-(r+hh)*res,ziel.c+(c+ww)*res,ziel.f-r*res)
def _dienst(url,form,ziel,res,n=2000,bad=lambda a:(a<-400)|(a>9000)):
    z=_leer(form)
    def eins(k,teilen=True):
        import time
        r,c,hh,ww,b=k;x=None
        for i in range(4):      # manche Dienste melden Überlastung mit einer gewöhnlichen Antwort ohne Bild. Früher blieb die Kachel dann still leer
            x=_hol(url(b,ww,hh))
            if x is None or 'tif' in x.headers.get('content-type',''):break
            time.sleep(3*(i+1))
        if x is None or 'tif' not in x.headers.get('content-type',''):
            if teilen and min(hh,ww)>400:
                h2,w2=hh//2,ww//2;xm,ym=b[0]+w2*res,b[3]-h2*res
                for q in ((r,c,h2,w2,(b[0],ym,xm,b[3])),(r,c+w2,h2,ww-w2,(xm,ym,b[2],b[3])),(r+h2,c,hh-h2,w2,(b[0],b[1],xm,ym)),(r+h2,c+w2,hh-h2,ww-w2,(xm,b[1],b[2],ym))):eins(q,False)
                return
            if x is not None and b'"error"' in x.content[:300]:raise RuntimeError('Der Höhendienst antwortet mit einem Fehler, denselben Befehl später noch einmal: '+x.content[:200].decode(errors='replace'))
            print('ACHTUNG, Höhenkachel bei Zeile',r,'Spalte',c,'(%d mal %d Punkte) kam nicht an, dort gilt die nächste Quelle. Außerhalb des Landes ist das richtig'%(hh,ww),flush=True);return
        with MemoryFile(x.content) as m,m.open() as s:a=s.read(1).astype('f4')
        a[bad(a)]=np.nan;z[r:r+hh,c:c+ww]=a[:hh,:ww]
    with ThreadPoolExecutor(4) as p:list(p.map(eins,_kacheln(form,ziel,res,n)))
    return z
def frankreich(B,epsg,ziel,form,res):
    """1 bis 5 m. Der Dienst kann nur Lambert-93, deshalb erst dort holen und dann umrechnen"""
    l=transform_bounds('EPSG:4326','EPSG:2154',B[1],B[0],B[3],B[2]);x0,y1=math.floor(l[0]/100)*100,math.ceil(l[3]/100)*100;q=max(1,res);f=(int((y1-l[1])//q)+1,int((l[2]-x0)//q)+1);t=rasterio.transform.from_origin(x0,y1,q,q)
    a=_dienst(lambda b,w,h:'https://data.geopf.fr/wms-r/wms?SERVICE=WMS&REQUEST=GetMap&VERSION=1.3.0&LAYERS=ELEVATION.ELEVATIONGRIDCOVERAGE.HIGHRES&STYLES=normal&CRS=EPSG:2154&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=image/geotiff'%(*b,w,h),f,t,q,2000,lambda a:(a<-50)|(a>4900)|(a==0))
    return d.auf(a,'EPSG:2154',t,ziel,epsg,form,np.nan,Resampling.bilinear)
_esri=lambda host:lambda epsg:lambda b,w,h:host+'/exportImage?bbox=%f,%f,%f,%f&bboxSR=%d&imageSR=%d&size=%d,%d&format=tiff&pixelType=F32&interpolation=RSP_BilinearInterpolation&f=image'%(*b,epsg,epsg,w,h)
def usa(B,epsg,ziel,form,res):return _dienst(_esri('https://elevation.nationalmap.gov/arcgis/rest/services/3DEPElevation/ImageServer')(epsg),form,ziel,res,2000,lambda a:(a<-90)|(a>6300)|(a==0))
def norwegen(B,epsg,ziel,form,res):return _dienst(_esri('https://hoydedata.no/arcgis/rest/services/DTM/ImageServer')(epsg),form,ziel,res,2000,lambda a:(a<-10)|(a>2500)|(a==0))
def italien(B,epsg,ziel,form,res):
    """TINITALY, ganz Italien mit 10 m"""
    q=10;l=transform_bounds('EPSG:4326','EPSG:32632',B[1],B[0],B[3],B[2]);x0,y1=math.floor(l[0]/100)*100,math.ceil(l[3]/100)*100;f=(int((y1-l[1])//q)+1,int((l[2]-x0)//q)+1);t=rasterio.transform.from_origin(x0,y1,q,q)
    a=_dienst(lambda b,w,h:'http://tinitaly.pi.ingv.it/TINItaly_1_1/wcs?service=WCS&version=1.0.0&request=GetCoverage&coverage=TINItaly_1_1:tinitaly_dem&CRS=EPSG:32632&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=GeoTIFF'%(*b,w,h),f,t,q,1500,lambda a:(a<-50)|(a>4900)|(a==0))
    return d.auf(a,'EPSG:32632',t,ziel,epsg,form,np.nan,Resampling.bilinear)
def bayern(B,epsg,ziel,form,res):
    """1 m, Kacheln je Kilometer im UTM-Netz 32"""
    l=transform_bounds('EPSG:4326','EPSG:25832',B[1],B[0],B[3],B[2]);L=['https://download1.bayernwolke.de/a/dgm/dgm1/%d_%d.tif'%(x,y) for x in range(int(l[0]//1000),int(l[2]//1000)+1) for y in range(int(l[1]//1000),int(l[3]//1000)+1)]
    with ThreadPoolExecutor(16) as p:ok=list(p.map(lambda u:S.head(u,timeout=60).status_code==200,L))
    return _viele(_leer(form),['/vsicurl/'+u for u,o in zip(L,ok) if o],ziel,epsg,res)
def spanien(B,epsg,ziel,form,res):
    """25 m, besser als Copernicus im Wald, sonst aehnlich"""
    r=_hol('https://servicios.idee.es/wcs-inspire/mdt?service=WCS&version=2.0.1&request=GetCoverage&CoverageId=Elevacion4258_25&subset=Lat(%f,%f)&subset=Long(%f,%f)&format=image/tiff'%(B[0],B[2],B[1],B[3]));z=_leer(form)
    if r is not None and 'tif' in r.headers.get('content-type',''):_rein(z,r.content,ziel,epsg,res,0)
    return z
def japan(B,epsg,ziel,form,res):
    """5 m (Stufe 15), wo vorhanden, sonst 10 m (Stufe 14), Geospatial Information Authority"""
    import io;from PIL import Image
    z=_leer(form)
    for art,st in(('dem5a_png',15),('dem5b_png',15),('dem_png',14)):
        n=2**st;X=lambda lo:(lo+180)/360*n;Y=lambda la:(1-math.asinh(math.tan(math.radians(la)))/math.pi)/2*n;x0,x1,y0,y1=int(X(B[1])),int(X(B[3])),int(Y(B[2])),int(Y(B[0]));A=np.full(((y1-y0+1)*256,(x1-x0+1)*256),np.nan,'f4')
        def eins(k):
            x,y=k;r=_hol('https://cyberjapandata.gsi.go.jp/xyz/%s/%d/%d/%d.png'%(art,st,x,y))
            if r is None:return
            p=np.array(Image.open(io.BytesIO(r.content)).convert('RGB')).astype('i8');v=p[...,0]*65536+p[...,1]*256+p[...,2];a=np.where(v<2**23,v,v-2**24)*.01;a[v==2**23]=np.nan;A[(y-y0)*256:(y-y0+1)*256,(x-x0)*256:(x-x0+1)*256]=a
        with ThreadPoolExecutor(8) as p:list(p.map(eins,[(x,y) for x in range(x0,x1+1) for y in range(y0,y1+1)]))
        u=2*math.pi*6378137/n/256;t=rasterio.transform.from_origin(x0*256*u-math.pi*6378137,math.pi*6378137-y0*256*u,u,u);b=d.auf(A,'EPSG:3857',t,ziel,epsg,form,np.nan,Resampling.bilinear);m=np.isnan(z);z[m]=b[m]
        if not np.isnan(z).any():break
    return z
def kanada(B,epsg,ziel,form,res):
    r=_hol('https://datacube.services.geo.ca/stac/api/search?collections=hrdem-mosaic-2m&limit=20&bbox=%f,%f,%f,%f'%(B[1],B[0],B[3],B[2]))
    return _viele(_leer(form),['/vsicurl/'+x['assets']['dtm']['href'] for x in (r.json()['features'] if r else []) if 'dtm' in x['assets']],ziel,epsg,res)
def neuseeland(B,epsg,ziel,form,res):
    W='https://nz-elevation.s3.ap-southeast-2.amazonaws.com/new-zealand/new-zealand/dem_1m/2193/collection.json';f=d.O+'/nz_dem1m.json';j=_hol(W).json()
    l=transform_bounds('EPSG:4326','EPSG:2193',B[1],B[0],B[3],B[2]);L=[]
    for x in j['links']:
        if x['rel']!='item':continue
        n=re.search(r'([A-Z]{2}\d\d)',x['href'])
        if not n:continue
        n=n[1]
        # Blattschnitt Topo50, 24 mal 36 km, Reihe A=AS..CJ
        rei=(ord(n[0])-65)*26+ord(n[1])-65;rei-=(rei>(0*26+8))+(rei>(0*26+14))+(rei>(1*26+8))+(rei>(1*26+14))+(rei>(2*26+8));i0=18-2;y1=6234000-(rei-i0)*36000;xx=1084000+(int(n[2:])-4)*24000
        if xx<l[2] and xx+24000>l[0] and y1>l[1] and y1-36000<l[3]:L.append('/vsicurl/'+requests.compat.urljoin(W,x['href']).replace('.json','.tiff'))
    return _viele(_leer(form),L,ziel,epsg,res)
def _pgc(B,epsg,ziel,form,res,proj,wurzel,v,halb):
    l=transform_bounds('EPSG:4326','EPSG:%d'%proj,B[1],B[0],B[3],B[2],densify_pts=21);L=[]
    for r in range(int((l[1]+halb)//50000),int((l[3]+halb)//50000)+1):
        for c in range(int((l[0]+halb)//50000),int((l[2]+halb)//50000)+1):n='%02d_%02d'%(r//2+1,c//2+1);L.append('%s/%s/%s_%d_%d_2m_%s_dem.tif'%(wurzel,n,n,r%2+1,c%2+1,v))
    L=['/vsicurl/'+u for u in L if S.head(u,timeout=60).status_code==200];return _viele(_leer(form),L,ziel,epsg,res)
def arktis(B,epsg,ziel,form,res):return _pgc(B,epsg,ziel,form,res,3413,'https://pgc-opendata-dems.s3.us-west-2.amazonaws.com/arcticdem/mosaics/v4.1/2m','v4.1',4000000)
def antarktis(B,epsg,ziel,form,res):return _pgc(B,epsg,ziel,form,res,3031,'https://pgc-opendata-dems.s3.us-west-2.amazonaws.com/rema/mosaics/v2.0/2m','v2.0',3000000)
# Name, Funktion, grober Kasten (la0,lo0,la1,lo1), andere Nullhoehe
Q=[('swissALTI3D 2 m',schweiz,(45.8,5.9,47.9,10.5),0),('IGN Frankreich',frankreich,(41.3,-5,51.2,9.6),0),('Bayern DGM1',bayern,(47.2,8.9,50.6,13.9),0),('Japan GSI 5 bis 10 m',japan,(24,122,46,146),0),('Norwegen',norwegen,(57.9,4.4,71.3,31.2),0),
 ('USGS 3DEP',usa,(24,-125,49.4,-66),0),('USGS 3DEP Alaska',usa,(51,-180,71.5,-129.9),0),('Kanada HRDEM',kanada,(41.6,-141,83.2,-52),0),('Neuseeland LINZ 1 m',neuseeland,(-47.4,166.3,-34.3,178.7),0),('TINITALY 10 m',italien,(36.6,6.6,47.1,18.6),0),('Spanien IGN 25 m',spanien,(35.9,-9.4,43.8,3.4),0),
 ('ArcticDEM 2 m',arktis,(58.5,-180,90,180),1),('REMA 2 m',antarktis,(-90,-180,-60,180),1)]
def beste_hoehen(la0,lo0,la1,lo1,epsg,res,ohne=()):
    B=(la0,lo0,la1,lo1);z0,ziel,hma=d.dem(*B,epsg,res);z=np.full(z0.shape,np.nan,'f4');qu=np.zeros(z.shape,'u1');namen=['Copernicus 30 m','NASA HMA 8 m'];qu[hma]=1
    for n,f,k,ell in Q:
        if n in ohne or la1<k[0] or la0>k[2] or lo1<k[1] or lo0>k[3] or not np.isnan(z).any():continue
        try:a=f(B,epsg,ziel,z.shape,res)
        except Exception as e:print(n,'geht gerade nicht',repr(e)[:150]);continue
        ok=np.isfinite(a)
        if ok.mean()<.002:continue
        v=float(np.nanmedian((z0-a)[ok]));a=a+(v if ell or abs(v)>8 else 0);ok&=np.abs(a-z0)<450;neu=ok&np.isnan(z);z[neu]=a[neu];namen.append(n);qu[neu]=len(namen)-1
        print('%s deckt %.0f %%, mittlerer Unterschied zu Copernicus %.1f m%s'%(n,ok.mean()*100,v,', angeglichen' if ell or abs(v)>8 else ''))
    leer=np.isnan(z)
    if leer.any() and not leer.all():      # Uebergang ohne Stufe
        from scipy.ndimage import distance_transform_edt
        dist,ix=distance_transform_edt(leer,return_indices=True);u=(z-z0)[ix[0],ix[1]];u=gaussian_filter(np.nan_to_num(u),40/res);z=np.where(leer,z0+u*np.exp(-dist*res/150),z)
    elif leer.all():z=z0
    return z.astype('f4'),ziel,qu,namen
