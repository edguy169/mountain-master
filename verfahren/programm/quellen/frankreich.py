"""LiDAR HD der IGN. Das Geländemodell schneidet freistehende Nadeln teils ab (Dent du Géant 40 m). Im steilen Gelände (ab 50 Grad) über der Baumgrenze gilt deshalb die Oberfläche."""
NAME='LiDAR HD, IGN (0,5 m)';LIZENZ='Licence Ouverte Etalab 2.0, frei auch für Verkauf'
import numpy as np
from quellen.basis import dienst
WMS='https://data.geopf.fr/wms-r/wms?SERVICE=WMS&REQUEST=GetMap&VERSION=1.3.0&LAYERS=%s&STYLES=&CRS=EPSG:2154&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=image/geotiff'
def ebene(name,schicht,epsg,ziel,form,res,da):return dienst(name,lambda b,w,h:WMS%(schicht,*b,w,h),'EPSG:2154',2.5,(-50,4850),epsg,ziel,form,res,da)
def hoehen(B,epsg,ziel,form,res,da=None,ab=2500):
    s='IGNF_LIDAR-HD_%s_ELEVATION.ELEVATIONGRIDCOVERAGE.LAMB93';z=ebene('fr_mnt',s%'MNT',epsg,ziel,form,res,da);hoch=np.nan_to_num(z)>ab;n=0
    if not hoch.any():return z
    o=ebene('fr_mns',s%'MNS',epsg,ziel,form,res,hoch)
    for r in range(0,form[0],500):
        q=slice(r,r+500);zz=z[q];oo=o[q]
        if len(oo)<2:continue
        gy,gx=np.gradient(oo,res);m=(zz>ab)&(oo-zz>4)&(oo-zz<150)&(np.nan_to_num(np.hypot(gx,gy))>1.2);zz[m]=oo[m];n+=int(m.sum())
    print('   Nadeln aus der Oberfläche statt aus dem Geländemodell, Punkte',n,flush=True);return z
