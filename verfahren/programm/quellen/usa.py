"""3D Elevation Program, der Dienst gibt je Stelle die feinsten Daten (1 m, 3 m, 10 m, in Alaska 5 m aus Radar)."""
NAME='3D Elevation Program, U.S. Geological Survey';LIZENZ='gemeinfrei'
from quellen.basis import laender
def hoehen(B,epsg,ziel,form,res,da=None):return laender.usa(B,epsg,ziel,form,res)
