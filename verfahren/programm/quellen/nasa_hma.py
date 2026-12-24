"""Himalaya und Karakorum 8 m der NASA. Nur ein Anschluss: Zum Laden braucht man ein eigenes Konto bei der NASA, der Schlüssel liegt nie im Projekt, sondern nur in ~/.nasa.hdr.
Ohne Schlüssel rechnet das Programm mit Copernicus weiter und sagt das. Säubern: hoehen_putzen.py (nasa)."""
NAME='HMA DEM 8 m, NASA NSIDC';LIZENZ='frei, Laden nur mit Konto'
import os,numpy as np
from quellen.basis import d
def da_ist():return os.path.exists(d.KEY)
def hoehen(B,epsg,ziel,form,res,da=None,K={},A=None):
    if not da_ist():print('Kein Schlüssel für die NASA auf diesem Rechner, es gilt Copernicus',flush=True)
    def fenster(z,zl,o):
        j0=int(round((ziel.c-zl.c)/res));i0=int(round((zl.f-ziel.f)/res));h,w=z.shape;a0,a1=max(0,-i0),min(form[0],h-i0);b0,b1=max(0,-j0),min(form[1],w-j0);o[a0:a1,b0:b1]=z[a0+i0:a1+i0,b0+j0:b1+j0];return o
    z,zl,q=d.dem(*B,epsg,res);o=fenster(z,zl,np.full(form,np.nan,'f4'))
    if A:
        np.save(A+'q_nasa.npy',fenster(q,zl,np.zeros(form,'u1')));np.save(A+'z_nasa.npy',o);c,cl,_=d.dem(*B,epsg,res,hma=False);np.save(A+'z_cop.npy',fenster(c,cl,np.full(form,np.nan,'f4')))
    return o
