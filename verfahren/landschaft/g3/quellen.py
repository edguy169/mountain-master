"""Hoehen fuer die Karten dieses Auftrags. hoehen(K,B,ziel,form,res) nimmt die Quellen der Konfig (hoehen: Name oder Liste, die beste zuerst).
Jede weitere fuellt nur, was noch fehlt, und wird an der Nahtstelle weich angeglichen, damit keine Stufe entsteht (REGELN Abschnitt 6, Auftrag Punkt 4)."""
import os,sys,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
import laender
from scipy import ndimage as ndi
import rasterio,math
from rasterio.warp import Resampling,transform_bounds
import daten as d
def _raster(url,quell_epsg,B,epsg,ziel,form,res,q,n,bad):
    """ein Kartendienst in seinem eigenen Netz mit q Metern geholt, dann auf unser Gitter gerechnet (beim Verkleinern gemittelt)"""
    l=transform_bounds('EPSG:4326','EPSG:%d'%quell_epsg,B[1],B[0],B[3],B[2],densify_pts=21);x0,y1=math.floor(l[0]/100)*100-100,math.ceil(l[3]/100)*100+100;f=(int((y1-l[1]+100)//q)+1,int((l[2]+100-x0)//q)+1);t=rasterio.transform.from_origin(x0,y1,q,q)
    a=laender._dienst(url,f,t,q,n,bad);return d.auf(a,'EPSG:%d'%quell_epsg,t,ziel,epsg,form,np.nan,Resampling.average if q<res else Resampling.bilinear)
def ign_lidar(B,epsg,ziel,form,res):
    """IGN LiDAR HD, Gelaendemodell aus Laserdaten (Etalab 2.0). Zeigt auch schmale Grate und Gipfel richtig"""
    return _raster(lambda b,w,h:'https://data.geopf.fr/wms-r/wms?SERVICE=WMS&REQUEST=GetMap&VERSION=1.3.0&LAYERS=IGNF_LIDAR-HD_MNT_ELEVATION.ELEVATIONGRIDCOVERAGE.LAMB93&STYLES=normal&CRS=EPSG:2154&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=image/geotiff'%(*b,w,h),2154,B,epsg,ziel,form,res,2.5,2000,lambda a:(a<-50)|(a>4900)|(a==0))
def piemont(B,epsg,ziel,form,res):
    """Regione Piemonte, Befliegung ICE 2009 bis 2011, 5 m"""
    return _raster(lambda b,w,h:'https://geomap.reteunitaria.piemonte.it/ws/taims/rp-01/taimsdtmwcs/wcs_ice_2009_2011_dtm?service=WCS&version=1.0.0&request=GetCoverage&coverage=DTM&CRS=EPSG:32632&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=image/tiff'%(*b,w,h),32632,B,epsg,ziel,form,res,5,1000,lambda a:(a<-50)|(a>4900)|(a==0))
def aosta(B,epsg,ziel,form,res):
    """Regione Autonoma Valle d'Aosta, DTM 2005/2008 aus Laserdaten, 2 m, orthometrisch, UTM 32 ED50 (EPSG 23032), CC BY 4.0. Eine grosse Datei, wird einmal geladen"""
    import glob,zipfile
    o=os.path.join(d.O,'vda_dtm0508');
    if not os.path.isdir(o):
        f=d.holen('https://geoprodotti.regione.vda.it/download/DTM0508_002/DTM0508_002_UNICO.zip','vda_dtm0508.zip')
        with zipfile.ZipFile(f) as z:
            assert all(not (n.startswith('/') or '..' in n) for n in z.namelist());z.extractall(o)
    L=[x for x in glob.glob(o+'/**/*',recursive=True) if x.lower().endswith(('.tif','.asc','.img','.flt'))];z=np.full(form,np.nan,'f4');x0,y1=ziel[2],ziel[5]
    for p in L:
        with rasterio.open(p) as s:
            b=transform_bounds('EPSG:4326','EPSG:23032',B[1],B[0],B[3],B[2],densify_pts=21);w=rasterio.windows.from_bounds(*b,s.transform).round_offsets().round_lengths()
            try:w=w.intersection(rasterio.windows.Window(0,0,s.width,s.height))
            except rasterio.errors.WindowError:continue
            a=s.read(1,window=w).astype('f4');a[(a<100)|(a>4900)]=np.nan;b_=d.auf(a,'EPSG:23032',s.window_transform(w),ziel,epsg,form,np.nan,Resampling.average);m=np.isnan(z)&np.isfinite(b_);z[m]=b_[m]
    return z
QUELLE={'ign_lidar':ign_lidar,'piemont':piemont,'aosta':aosta,'schweiz':laender.schweiz,'frankreich':laender.frankreich,'italien':laender.italien}
def verbinden(z,a,res,name,weit=300.):
    """a fuellt die Luecken von z. Der Unterschied an der Naht wird vom naechsten Punkt mit beiden Daten uebernommen und laeuft ueber weit Meter aus"""
    beide=np.isfinite(z)&np.isfinite(a);neu=np.isnan(z)&np.isfinite(a)
    if not neu.any():return z
    if not beide.any():z[neu]=a[neu];return z
    d=z[beide]-a[beide];print(name,'füllt',round(float(neu.mean())*100,1),'%, Unterschied zur ersten Quelle Mittelwert und Streuung',round(float(np.median(d)),2),round(float(np.percentile(np.abs(d-np.median(d)),68)),2),flush=True)
    u=np.where(beide,z-a,0).astype('f4');g=beide.astype('f4');s=20/res;u=ndi.gaussian_filter(u,s)/np.maximum(ndi.gaussian_filter(g,s),1e-3)      # ueber 20 m gemittelt, einzelne Felsspitzen zaehlen nicht
    dist,ix=ndi.distance_transform_edt(~beide,return_indices=True);w=u[ix[0],ix[1]];w=ndi.gaussian_filter(w,s);z[neu]=(a+w*np.exp(-(dist*res/weit)**2).astype('f4'))[neu];return z
def hoehen(K,B,ziel,form,res):
    L=K['hoehen'] if isinstance(K['hoehen'],list) else [K['hoehen']];z=None
    for n in L:
        a=QUELLE[n](B,K['epsg'],ziel,form,res);print(n,'deckt',round(float(np.isfinite(a).mean())*100,1),'%',flush=True);z=a if z is None else verbinden(z,a,res,n)
        if not np.isnan(z).any():break
    return z
