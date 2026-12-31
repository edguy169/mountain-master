"""England, Laserscan mit 1 m (Zusammenstellung der Environment Agency), Kartendienst WCS. Der Dienst bremst bei vielen Abfragen (429), deshalb nur eine zur Zeit"""
NAME='LIDAR Composite DTM 1m, Environment Agency';LIZENZ='Open Government Licence v3.0, Nennung Environment Agency'
from quellen.basis import dienst
def hoehen(B,epsg,ziel,form,res,da=None):
    return dienst('england',lambda b,w,h:'https://environment.data.gov.uk/spatialdata/lidar-composite-digital-terrain-model-dtm-1m/wcs?service=WCS&version=2.0.1&request=GetCoverage&coverageId=13787b9a-26a4-4775-8523-806d13af58fc__Lidar_Composite_Elevation_DTM_1m&format=image/tiff&subset=E(%.0f,%.0f)&subset=N(%.0f,%.0f)'%(b[0],b[2],b[1],b[3]),'EPSG:27700',1.,(-50,1100),epsg,ziel,form,res,da,n=1000,faeden=1)
