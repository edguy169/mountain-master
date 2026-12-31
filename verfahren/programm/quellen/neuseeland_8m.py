"""Neuseeland, 8 m aus den 20-m-Höhenlinien der Topo50 (LINZ/Geographx), frei auf S3. Deckt das ganze Land, auch wo es keinen Laserscan gibt. Am Sabre Peak gegen den Laserscan gemessen: mittlerer Fehler 4,7 m, Copernicus 15,4 m und 17 m seitlich verschoben"""
NAME='Höhenmodell aus Höhenlinien, LINZ und Geographx (8 m)';LIZENZ='CC BY 4.0'
import re
from rasterio.warp import transform_bounds
def hoehen(B,epsg,ziel,form,res,da=None):
    from quellen.basis import laender as l_
    W='https://nz-elevation.s3.ap-southeast-2.amazonaws.com/new-zealand/new-zealand-contour/dem_8m/2193/collection.json';j=l_._hol(W).json();l=transform_bounds('EPSG:4326','EPSG:2193',B[1],B[0],B[3],B[2]);L=[]
    for x in j['links']:
        n=re.search(r'([A-Z]{2}\d\d)\.json',x['href'])
        if x['rel']!='item' or not n:continue
        n=n[1];rei=(ord(n[0])-65)*26+ord(n[1])-65;rei-=(rei>8)+(rei>14)+(rei>34)+(rei>40)+(rei>60);y1=6234000-(rei-16)*36000;xx=1084000+(int(n[2:])-4)*24000
        if xx<l[2] and xx+24000>l[0] and y1>l[1] and y1-36000<l[3]:L.append('/vsicurl/'+W.replace('collection.json',n+'.tiff'))
    if not L:return l_._leer(form)
    # Erst alle Blätter zusammensetzen, dann umrechnen, sonst entstehen Gräben an den Blattgrenzen. Unter -100 ist Meer
    import numpy as np,rasterio
    from rasterio.merge import merge
    from rasterio.warp import reproject,Resampling
    D=[]
    for u in L:
        try:D.append(rasterio.open(u))
        except rasterio.errors.RasterioIOError as e:
            if '404' not in str(e) and 'does not exist' not in str(e):raise
    if not D:return l_._leer(form)
    m,t=merge(D,bounds=(l[0]-200,l[1]-200,l[2]+200,l[3]+200),nodata=-9999);m=m[0].astype('f4');see=m<-100;m[see]=0
    z=l_._leer(form);reproject(m,z,src_transform=t,src_crs='EPSG:2193',dst_transform=ziel,dst_crs='EPSG:%d'%epsg,dst_nodata=np.nan,resampling=Resampling.cubic)
    n=np.zeros(form,'u1');reproject(see.astype('u1'),n,src_transform=t,src_crs='EPSG:2193',dst_transform=ziel,dst_crs='EPSG:%d'%epsg,resampling=Resampling.nearest);z[n>0]=0;return np.where(z<0,0,z).astype('f4')
