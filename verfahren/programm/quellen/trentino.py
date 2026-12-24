"""LiDAR der Provinz Trient 2009: 1 m in den Tälern und wo es sonst da ist, 2 m im Hochgebirge, zusammen lückenlos."""
NAME="LiDAR der Provinz Trient (1 und 2 m)";LIZENZ="CC BY 4.0, Nennung Provincia Autonoma di Trento"
import os,re,json,numpy as np,rasterio
from rasterio.warp import transform_bounds,Resampling
from quellen.basis import d
def hoehen(B,epsg,ziel,form,res,da=None):
    """LiDAR der Provinz Trient: 1 m in den Tälern und wo es sonst da ist, 2 m im Hochgebirge, zusammen lückenlos"""
    z=None
    for q in (1,2):z=_trentino(q,z,B,epsg,ziel,form,res)
    return z
def _trentino(q,z,B,epsg,ziel,form,res):
    """Kacheln im UTM-Netz 32. Lage steht nur in den Dateien, ein Koordinatensystem fehlt dort: einmal alle Köpfe lesen und aufheben, dann Kachel für Kachel auf 5 m mitteln"""
    import laender as l,daten as d
    from concurrent.futures import ThreadPoolExecutor
    from rasterio.io import MemoryFile
    U='https://siatservices.provincia.tn.it/idt/raster/lidar_2009_pat_dtm_%dmX%dm/'%(q,q);p=os.path.join(d.O,'trentino_%dm.json'%q)
    if not os.path.exists(p):
        n=sorted(set(re.findall(r'href="(dtm\d+_wor\.tif)"',l._hol(U).text)))
        def kopf(x):
            for _ in range(4):
                try:
                    with rasterio.open('/vsicurl/'+U+x) as s:return [x,list(s.bounds),s.res[0],s.nodata]
                except rasterio.errors.RasterioIOError:pass
            return None
        with ThreadPoolExecutor(12) as e:o=[k for k in e.map(kopf,n) if k]
        json.dump(o,open(p,'w'));print('Trentino Kacheln',len(n),'gelesen',len(o),o[:1],flush=True)
    c=transform_bounds('EPSG:%d'%epsg,'EPSG:25832',ziel.c,ziel.f-form[0]*res,ziel.c+form[1]*res,ziel.f,densify_pts=21)
    L=[x for x,b,_,_ in json.load(open(p)) if b[0]<c[2] and b[2]>c[0] and b[1]<c[3] and b[3]>c[1]];print('Trentino',q,'m:',len(L),'Kacheln',flush=True);z=l._leer(form) if z is None else z
    def eins(x):
        r=l._hol(U+x)
        if r is None:print('fehlt',x,flush=True);return
        with MemoryFile(r.content) as m,m.open() as s:
            a=s.read(1).astype('f4');a[(a==s.nodata)|(a<10)|(a>4900)]=np.nan;t=s.transform
        x0,x1=t.c,t.c+a.shape[1]*t.a;y1,y0=t.f,t.f-a.shape[0]*t.a;c0,c1=max(0,int((x0-ziel.c)/res)-2),min(form[1],int((x1-ziel.c)/res)+3);r0,r1=max(0,int((ziel.f-y1)/res)-2),min(form[0],int((ziel.f-y0)/res)+3)
        if c1<=c0 or r1<=r0:return      # Kacheln überlappen 20 m, der äußerste Rand zählt nicht (angeschnittene Punkte gäben eine feine Stufe)
        b=d.auf(a,'EPSG:25832',t,ziel*rasterio.Affine.translation(c0,r0),epsg,(r1-r0,c1-c0),np.nan,Resampling.average);xm=ziel.c+(np.arange(c0,c1)+.5)*res;ym=ziel.f-(np.arange(r0,r1)+.5)*res;b[:,(xm<x0+res)|(xm>x1-res)]=np.nan;b[(ym<y0+res)|(ym>y1-res)]=np.nan;f=z[r0:r1,c0:c1];k=np.isnan(f)&np.isfinite(b);f[k]=b[k]
    with ThreadPoolExecutor(4) as e:list(e.map(eins,L))
    return z
