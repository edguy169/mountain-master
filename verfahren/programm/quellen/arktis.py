NAME='ArcticDEM v4.1, PGC (2 m)';LIZENZ='CC BY 4.0'
from quellen.basis import laender,nullhoehe
def hoehen(B,epsg,ziel,form,res,da=None):return nullhoehe(laender.arktis(B,epsg,ziel,form,res),B,epsg,ziel,form,NAME)
