NAME='DTM 5x5, Regione Lombardia (5 m)';LIZENZ='laut Portal je Datensatz IODL 2.0 (Verkauf erlaubt) oder CC BY-NC-SA (Verkauf verboten), für diesen Datensatz noch zu bestätigen'
from quellen.basis import dienst,laender
def hoehen(B,epsg,ziel,form,res,da=None):return dienst('lombardei',laender._esri('https://www.cartografia.servizirl.it/arcgis2/rest/services/BaseMap/DTM5_RL_img/ImageServer')(32632),'EPSG:32632',5,(10,4900),epsg,ziel,form,res,da,faeden=4,netz=(1.8694,1.2481))
