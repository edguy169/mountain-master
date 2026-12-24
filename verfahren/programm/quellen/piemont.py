NAME='DTM ICE 2009 bis 2011, Regione Piemonte (5 m)';LIZENZ='CC BY, Nennung Regione Piemonte, am Datensatz noch zu bestätigen'
from quellen.basis import dienst
U='https://geomap.reteunitaria.piemonte.it/ws/taims/rp-01/taimsdtmwcs/wcs_ice_2009_2011_dtm?service=WCS&version=1.0.0&request=GetCoverage&coverage=DTM&CRS=EPSG:32632&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=GEOTIFF_16'
def hoehen(B,epsg,ziel,form,res,da=None):return dienst('piemont',lambda b,w,h:U%(*b,w,h),'EPSG:32632',5,(-50,4900),epsg,ziel,form,res,da,faeden=4)
