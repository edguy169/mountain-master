"""Spanien und Kanaren, Kartendienst des IGN (WCS). Früher galt hier das Netz mit 25 m"""
NAME='MDT05, IGN Spanien (5 m)';LIZENZ='CC BY 4.0, Nennung Instituto Geográfico Nacional'
from quellen.basis import dienst
def hoehen(B,epsg,ziel,form,res,da=None):
    c,n=('EPSG:4083','Elevacion4083_5') if B[1]<-12 else ('EPSG:25830','Elevacion25830_5')
    return dienst('spanien5',lambda b,w,h:'https://servicios.idee.es/wcs-inspire/mdt?service=WCS&version=2.0.1&request=GetCoverage&coverageId=%s&format=image/tiff&subset=x(%.1f,%.1f)&subset=y(%.1f,%.1f)'%(n,b[0],b[2],b[1],b[3]),c,5.,(-10,4000),epsg,ziel,form,res,da,netz=(2.5,2.5))
