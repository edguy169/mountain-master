"""Tschechien, Laserscan DMR 5G (unregelmäßiges Dreiecksnetz, hier mit 1 m abgefragt)"""
NAME='DMR 5G, ČÚZK (Laserscan, 1 m)';LIZENZ='CC BY 4.0, Nennung ČÚZK'
from quellen.basis import dienst
def hoehen(B,epsg,ziel,form,res,da=None):
    return dienst('tschechien',lambda b,w,h:'https://ags.cuzk.cz/arcgis2/rest/services/dmr5g/ImageServer/exportImage?bbox=%.1f,%.1f,%.1f,%.1f&bboxSR=5514&imageSR=5514&size=%d,%d&format=tiff&pixelType=F32&interpolation=RSP_BilinearInterpolation&f=image'%(*b,w,h),'EPSG:5514',max(1.,res/2),(100,1700),epsg,ziel,form,res,da,n=1000,faeden=3)
