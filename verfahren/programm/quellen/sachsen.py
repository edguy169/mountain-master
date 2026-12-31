"""Sachsen, Laserscan mit 1 m, Kacheln von 2 km. Die Kennung der Freigabe steht auf https://www.geodaten.sachsen.de/batch-download-4719.html unter DGM1_TIFF_2km (share_id) und wechselt gelegentlich"""
NAME='DGM1, Landesamt für Geobasisinformation Sachsen (1 m)';LIZENZ='dl-de/by-2-0, Nennung GeoSN'
from quellen import kacheln as k
def lesen(e,n):
    b=k.holen('https://geocloud.landesvermessung.sachsen.de/public.php/dav/files/JCcXyifaNdLDnxZ/dgm1_33%d_%d_2_sn_tiff.zip'%(e,n));return k.tif(b,'.tif') if b else None
def hoehen(B,epsg,ziel,form,res,da=None):return k.raster('sachsen','EPSG:25833',2,(0,0),lesen,B,epsg,ziel,form,res)
