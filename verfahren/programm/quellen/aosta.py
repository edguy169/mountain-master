"""Die ganze Region in einer Datei (2,6 GB gepackt, nur am Stück zu haben), Textraster in ED50 UTM 32 mit Deflate64, das Python nicht kann: unzip und aosta.c machen daraus einmal Zahlen (2,5 GB)."""
NAME='DTM 2005/2008, Region Aostatal (2 m)';LIZENZ='CC BY 4.0, Nennung Regione Autonoma Valle d’Aosta'
import os,subprocess,numpy as np
from quellen.basis import O,leer,auf,bloecke,from_origin,transform_bounds
ZIP='https://geoprodotti.regione.vda.it/download/DTM0508_002/DTM0508_002_UNICO.zip';NC,NR=44174,28557
T0=from_origin(329116.+.6,5036775.+NR*2-2.1,2,2)      # um 2 m verschoben, so passt es im Fels der Überlappung am besten auf LiDAR HD und swissALTI3D (Rest im Mittel 1,3 m)
def feld():
    import fcntl
    D=os.path.join(O,'vda');os.makedirs(D,exist_ok=True);f=D+'/vda.zip';u=D+'/vda_ganz.u16';H=os.path.dirname(os.path.abspath(__file__))
    with open(D+'/sperre','w') as s:      # drei Karten zugleich laden die große Datei nur einmal
        fcntl.flock(s,fcntl.LOCK_EX)
        if not os.path.exists(u):
            if not os.path.exists(f):subprocess.run(['curl','-sSfL','--retry','5','-o',f+'.teil',ZIP],check=True);os.rename(f+'.teil',f)
            subprocess.run('gcc -O3 "%s/aosta.c" -o "%s/asc" && unzip -p "%s" DTM0508_002_UNICO.ASC | "%s/asc" %d %d %d %d "%s.teil"'%(H,D,f,D,NC,NR,NC,NR,u),shell=True,check=True);os.rename(u+'.teil',u)
    return np.memmap(u,'<u2','r',shape=(NR,NC))
def hoehen(B,epsg,ziel,form,res,da=None):
    M=[]
    def f(b,t,fo):
        q=transform_bounds('EPSG:%d'%epsg,'EPSG:23032',*b,densify_pts=21);j0,j1=max(0,int((q[0]-T0.c)/2)-20),min(NC,int((q[2]-T0.c)/2)+20);i0,i1=max(0,int((T0.f-q[3])/2)-20),min(NR,int((T0.f-q[1])/2)+20)
        if j1<=j0 or i1<=i0:return leer(fo)
        if not M:M.append(feld())
        a=np.array(M[0][i0:i1,j0:j1]).astype('f4')/10;a[a<100]=np.nan
        return auf(a,'EPSG:23032',T0*T0.translation(j0,i0),t,epsg,fo) if np.isfinite(a).any() else leer(fo)
    return bloecke('aosta',f,epsg,ziel,form,res,da,faeden=2)
