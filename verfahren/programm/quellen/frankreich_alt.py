"""RGE ALTI, wo LiDAR HD noch fehlt. Im Hochgebirge geglättet, an der Aiguille du Midi fehlen 58 m."""
NAME='RGE ALTI, IGN (1 bis 5 m)';LIZENZ='Licence Ouverte Etalab 2.0, frei auch für Verkauf'
from quellen.frankreich import ebene
def hoehen(B,epsg,ziel,form,res,da=None):return ebene('fr_rge','ELEVATION.ELEVATIONGRIDCOVERAGE.HIGHRES',epsg,ziel,form,res,da)
