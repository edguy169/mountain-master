"""Großbritannien, Laserscan der drei Länder auf 0,5 oder 1 m: Schottland (Kacheln der Scottish Remote Sensing Portal, einige Gegenden fehlen, dort füllt Copernicus),
Wales (Kacheln 2020 bis 2023), England (Kartendienst der Environment Agency, fragt langsam, weil er sonst abweist)."""
import os,re,math,json,time,numpy as np,rasterio
from rasterio.io import MemoryFile
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds
from concurrent.futures import ThreadPoolExecutor
from quellen.basis import O,W,holen,leer,auf,laender
NAME='Laserscan Schottland, Wales und England (1 m)';LIZENZ='Open Government Licence v3, © Scottish Government, © Welsh Government und Natural Resources Wales, © Environment Agency'
S3='https://srsp-open-data.s3.eu-west-2.amazonaws.com/';D=os.path.join(O,'gb')
def _hol(url,**p):
    for i in range(8):
        try:
            r=laender.S.get(url,params=p,timeout=180)
            if r.ok:return r
        except Exception:pass
        time.sleep(3+5*i)
    raise RuntimeError('keine Antwort von '+url[:120])
def schottland():
    """alle Kacheln: [(name, url)], die neuesten zuerst"""
    f=os.path.join(D,'schottland.json')
    if os.path.exists(f):return json.load(open(f))
    L=[]
    for p in ('national-lidar-programme','orkney-islands-council-23','phase-6','phase-5','phase-4','phase-3','phase-2','phase-1'):
        t=None
        while 1:
            x=_hol(S3,**{'list-type':2,'prefix':'lidar/%s/dtm/'%p,'max-keys':1000,**({'continuation-token':t} if t else {})}).text;L+=[(k.split('/')[-1].split('_')[0],S3+k) for k in re.findall(r'<Key>([^<]*\.tif)</Key>',x)];m=re.search('<NextContinuationToken>([^<]*)',x)
            if not m:break
            t=m[1]
    json.dump(L,open(f+'.neu%d'%os.getpid(),'w'));os.replace(f+'.neu%d'%os.getpid(),f);return L
def kasten(n):
    """Britische Kachel (NN17, NS16NE, NG2004) als Kasten in EPSG:27700"""
    b='ABCDEFGHJKLMNOPQRSTUVWXYZ';a,c=b.index(n[0]),b.index(n[1]);e=((a-2)%5)*5+c%5;s=19-(a//5)*5-c//5;q=n[2:];z=re.match(r'\d*',q)[0];k=len(z)//2;g=10**(5-k);x=e*100000+int(z[:k] or 0)*g;y=s*100000+int(z[k:] or 0)*g;r=q[len(z):]
    if r:g//=2;x+=g*('E' in r);y+=g*('N' in r)
    return x,y,x+g,y+g
def kacheln(b):
    """b in EPSG:27700. Schottland nach dem Namen, Wales aus dem Verzeichnis"""
    L=[]
    if b[3]>520000:L+=[(k,u) for n,u in schottland() for k in [kasten(n)] if k[0]<b[2] and k[2]>b[0] and k[1]<b[3] and k[3]>b[1]]
    if b[0]<360000 and b[1]<400000 and b[3]>160000:
        j=_hol('https://datamap.gov.wales/geoserver/ows',service='WFS',version='2.0.0',request='GetFeature',typeNames='geonode:welsh_government_lidar_tile_catalogue_2020_2023',outputFormat='application/json',bbox='%d,%d,%d,%d,urn:ogc:def:crs:EPSG::27700'%b).json()
        for q in j['features']:
            P=q['properties'];n=P['british_gr']
            if P.get('dtm_link'):L.append((kasten(n),'https://'+P['dtm_link'].replace('https://','')))
    return L
def einsetzen(z,a,t0,ziel,epsg,res,q):
    """Kachel a (EPSG:27700, Ecke und Weite in t0) in das Gitter z rechnen, nur wo noch nichts steht"""
    h,w=a.shape;b=transform_bounds('EPSG:27700','EPSG:%d'%epsg,t0.c,t0.f-h*q,t0.c+w*q,t0.f,densify_pts=11);j0=max(0,int((b[0]-ziel.c)/res)-1);j1=min(z.shape[1],int((b[2]-ziel.c)/res)+2);i0=max(0,int((ziel.f-b[3])/res)-1);i1=min(z.shape[0],int((ziel.f-b[1])/res)+2)
    if i1<=i0 or j1<=j0:return
    x=auf(a,'EPSG:27700',t0,from_origin(ziel.c+j0*res,ziel.f-i0*res,res,res),epsg,(i1-i0,j1-j0));s=z[i0:i1,j0:j1];m=np.isnan(s)&np.isfinite(x);s[m]=x[m]
def england(b,z,ziel,epsg,res):
    """Kartendienst, ein Block nach dem anderen. Weist er ab (zu viele Anfragen), wird bis zu einer halben Stunde gewartet"""
    n=2500;U='https://environment.data.gov.uk/spatialdata/lidar-composite-digital-terrain-model-dtm-1m-2022/wcs';C='13787b9a-26a4-4775-8523-806d13af58fc__Lidar_Composite_Elevation_DTM_1m';E=os.path.join(D,'england');os.makedirs(E,exist_ok=True)
    for x in range(int(b[0]//n*n),int(b[2])+1,n):
        for y in range(int(b[1]//n*n),int(b[3])+1,n):
            f=os.path.join(E,'%d_%d.npy'%(x,y))
            if not os.path.exists(f):
                for i in range(20):
                    r=laender.S.get(U+'?service=WCS&version=2.0.1&request=GetCoverage&coverageId=%s&format=image/tiff&subset=E(%d,%d)&subset=N(%d,%d)&scalefactor=0.5'%(C,x,x+n,y,y+n),timeout=300)
                    if r.status_code!=429:break
                    time.sleep(90)
                if r.status_code==429:raise RuntimeError('Der Höhendienst für England weist ab, später noch einmal')
                a=np.full((n//2,n//2),np.nan,'f4')
                if r.ok and 'tif' in r.headers.get('content-type',''):
                    with MemoryFile(r.content) as m,m.open() as s:a=s.read(1).astype('f4')
                    a[(a<-20)|(a>1400)|(a==0)]=np.nan
                elif r.status_code not in (400,404):raise RuntimeError('England: Antwort %d'%r.status_code)
                np.save(f,a);time.sleep(4)
            a=np.load(f)
            if np.isfinite(a).any():einsetzen(z,a,from_origin(x,y+n,n/a.shape[1],n/a.shape[0]),ziel,epsg,res,n/a.shape[1])
def hoehen(B,epsg,ziel,form,res,da=None):
    os.makedirs(D,exist_ok=True);z=leer(form);b=tuple(int(v) for v in transform_bounds('EPSG:%d'%epsg,'EPSG:27700',ziel.c,ziel.f-form[0]*res,ziel.c+form[1]*res,ziel.f,densify_pts=21));L=kacheln(b)
    def lade(q):
        f=os.path.join(D,q[1].split('/')[-1])
        if not os.path.exists(f):holen(q[1],f)
        return f
    with ThreadPoolExecutor(4) as p:F=list(p.map(lade,L))
    for (k,u),f in zip(L,F):
        with rasterio.open(f) as s:
            q=s.res[0];t=max(1,int(res/2/q));a=s.read(1,out_shape=(s.height//t,s.width//t),resampling=rasterio.enums.Resampling.average if t>1 else rasterio.enums.Resampling.nearest,masked=True).astype('f4').filled(np.nan);a[(a<-20)|(a>1400)]=np.nan;einsetzen(z,a,from_origin(s.bounds.left,s.bounds.top,s.width/a.shape[1]*q,s.height/a.shape[0]*q),ziel,epsg,res,s.width/a.shape[1]*q)
    if b[1]<655000 and b[0]>290000 and np.isnan(z).mean()>.02:england(b,z,ziel,epsg,res)
    return z
