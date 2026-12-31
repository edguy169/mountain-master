"""Regione del Veneto, Laserhöhen in Kacheln von 2 km (Liste rv:c0101071_lidar5m). Einzelne Messfehler werden hier schon entfernt."""
NAME="Laserhöhen der Regione del Veneto (5 m)";LIZENZ="IODL 2.0, frei auch für Verkauf mit Nennung"
import os,json,glob,time,zipfile,subprocess,numpy as np,rasterio
from scipy import ndimage as ndi
from rasterio.transform import from_origin
from rasterio.warp import transform_bounds
from rasterio.windows import from_bounds,Window
from quellen.basis import d,datei
IDT='https://idt3.regione.veneto.it/idt-api/download/layerDownload/getlistaDatiStatici'
LISTE='https://idt2-geoserver.regione.veneto.it/geoserver/wfs?service=WFS&VERSION=1.0.0&REQUEST=GetFeature&typeName=rv:c0101071_lidar5m&outputFormat=SHAPE-ZIP'
def bild(B):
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
def hoehen(B,epsg,ziel,form,res,da=None):return datei(bild((B[0]-.01,B[1]-.015,B[2]+.01,B[3]+.015)),epsg,ziel,form)
