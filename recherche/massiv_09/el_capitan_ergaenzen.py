"""Traegt die weiteren grossen El-Capitan-Routen nach. Die 27 schon vorhandenen Eintraege bleiben unveraendert.
Die Fakten stehen in el_capitan_ergaenzung.py. Wegpunkte werden wie in el_capitan_wegpunkte.py auf das
Hoehenmodell gesetzt (Saeule in m vom Fuss der Nose entlang des Wandfusses, West negativ, dazu die Hoehe).
Braucht /root/mm_arbeit/elcap/z.npy, das 4-m-Gitter von USGS 3DEP ohne Angleichung (Gipfel 2307 m).
Aufruf: python3 recherche/massiv_09/el_capitan_ergaenzen.py"""
import os,json,math,sys
import numpy as np
from rasterio.transform import from_origin
from pyproj import Transformer
HIER=os.path.dirname(os.path.abspath(__file__))
DATEI=HIER+'/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN.json'
# Geometrie aus el_capitan_wegpunkte.py, ohne dessen Routen neu zu schreiben
def _gitter(la0,lo0,la1,lo1,epsg,res):
    T=Transformer.from_crs(4326,epsg,always_xy=True);X,Y=zip(*[T.transform(a,b) for a in(lo0,lo1) for b in(la0,la1)])
    x0,y1=math.floor(min(X)/100)*100,math.ceil(max(Y)/100)*100;w,h=int((max(X)-x0)//res),int((y1-min(Y))//res)
    return from_origin(x0,y1,res,res),(h,w)
_src=open(HIER+'/el_capitan_wegpunkte.py',encoding='utf8').read().split("R=[]\ndef route")[0]
_src=_src.replace('import daten as d\n','').replace('z=z-10.9','z=z')
G_={'d':type('D',(),{'gitter':staticmethod(_gitter)})}
exec(_src,G_)
ort,FU,KA=G_['ort'],G_['FU'],G_['KA']
daten=json.load(open(DATEI,encoding='utf8'))
exec(open(HIER+'/el_capitan_ergaenzung.py',encoding='utf8').read())
daten['routen']=ALT+NEU
if FEHLT: daten['bemerkung_fehlend']=' '.join(x if x.endswith('.') else x+'.' for x in FEHLT)
json.dump(daten,open(DATEI,'w',encoding='utf8'),ensure_ascii=False,indent=1)
print('neu',len(NEU),'nur Name und Grad',len(FEHLT))
