"""Alaska: das USGS (Radar, 5 m) gilt, ArcticDEM und Copernicus daneben zum Vergleich. Radar irrt an steilen Flanken und Gipfeln, hoehen_putzen.py nimmt dort die Mitte der drei Quellen."""
NAME='IfSAR Alaska, U.S. Geological Survey (5 m), verglichen mit ArcticDEM und Copernicus';LIZENZ='gemeinfrei und CC BY 4.0'
import os,numpy as np
from quellen.basis import d,laender
def hoehen(B,epsg,ziel,form,res,da=None,K={},A=None):
    o={}
    for n,f in (('z_usgs',laender.usa),('z_arktis',laender.arktis)):
        p=A+n+'.npy'
        if not os.path.exists(p):a=f(B,epsg,ziel,form,res);np.save(p,a.astype('f4'));print('  ',n,'fehlt %.2f %%'%(np.isnan(a).mean()*100),flush=True);del a
    c,cl,_=d.dem(*B,epsg,res,hma=False);j0=int(round((ziel.c-cl.c)/res));i0=int(round((cl.f-ziel.f)/res));o=np.full(form,np.nan,'f4');h,w=c.shape;a0,a1=max(0,-i0),min(form[0],h-i0);b0,b1=max(0,-j0),min(form[1],w-j0);o[a0:a1,b0:b1]=c[a0+i0:a1+i0,b0+j0:b1+j0];np.save(A+'z_cop.npy',o);return np.load(A+'z_usgs.npy')
