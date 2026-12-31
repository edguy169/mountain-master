"""Rheinland-Pfalz, Laserscan mit 1 m, Kacheln von 1 km. Das Jahr im Dateinamen kommt aus dem Verzeichnis des Landes"""
NAME='DGM1, Landesamt für Vermessung und Geobasisinformation Rheinland-Pfalz (1 m)';LIZENZ='dl-de/by-2-0, Nennung GeoBasis-DE / LVermGeoRP'
import re
from quellen import kacheln as k
U='https://geobasis-rlp.de/data/dgm1/current/tif/';L={}
def lesen(e,n):
    if not L:L.update({(int(a),int(b)):f for f,a,b in re.findall(r'href="(dgm1_32_(\d+)_(\d+)_1_rp_\d+\.tif)"',k.holen(U).decode())})
    return k.tif(k.holen(U+L[e,n])) if (e,n) in L else None
def hoehen(B,epsg,ziel,form,res,da=None):return k.raster('rheinland_pfalz','EPSG:25832',1,(0,0),lesen,B,epsg,ziel,form,res)
