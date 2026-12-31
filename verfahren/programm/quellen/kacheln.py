"""Gemeinsames für Laserscans, die als feste Kacheln zum Herunterladen liegen (Sachsen, Baden-Württemberg, Rheinland-Pfalz). Die Kacheln bleiben in ~/mm_daten/kacheln/NAME/"""
import os,io,time,zipfile,numpy as np,requests,rasterio
from rasterio.warp import transform_bounds,reproject,Resampling
from rasterio.transform import from_origin
from rasterio.io import MemoryFile
O=os.path.expanduser('~/mm_daten/kacheln/')
def holen(u,versuche=6):
    """Inhalt der Adresse, None wenn es die Kachel nicht gibt (404)"""
    for v in range(versuche):
        try:
            r=requests.get(u,timeout=300)
            if r.ok:return r.content
            if r.status_code==404:return None
        except requests.RequestException:pass
        time.sleep(4*(v+1))
    raise RuntimeError('keine Antwort von '+u)
def xyz(b,km):
    """Textkachel mit Zeilen Ost Nord Höhe, 1 m, als Raster (Norden oben) mit linker oberer Ecke"""
    a=np.array(b.split(),'f8').reshape(-1,3);x0,y1=np.floor(a[:,0].min()),np.floor(a[:,1].max())+1;n=km*1000;z=np.full((n,n),np.nan,'f4');i,j=(y1-np.floor(a[:,1])-1).astype(int),(np.floor(a[:,0])-x0).astype(int);g=(i>=0)&(i<n)&(j>=0)&(j<n);z[i[g],j[g]]=a[g,2];return z,x0,y1
def raster(name,crs,km,versatz,lesen,B,epsg,ziel,form,res):
    """lesen(e,n) gibt für die Kachel mit linker unterer Ecke (km) (Raster, links, oben) oder None. versatz: Kacheln beginnen bei versatz + Vielfachen von km"""
    x0,y1=ziel.c,ziel.f;q=transform_bounds('EPSG:%d'%epsg,crs,x0,y1-form[0]*res,x0+form[1]*res,y1,densify_pts=21);z=np.full(form,np.nan,'f4');ve,vn=versatz;os.makedirs(O+name,exist_ok=True);art=Resampling.bilinear if res<=1.5 else Resampling.average;E=lambda v,o:int((v/1000-o)//km*km+o);S=[]
    for e in range(E(q[0]-3,ve),E(q[2]+3,ve)+1,km):
        for n in range(E(q[1]-3,vn),E(q[3]+3,vn)+1,km):
            f=O+name+'/%d_%d.npz'%(e,n)
            if not os.path.exists(f):
                r=lesen(e,n);t='%s.%d.teil.npz'%(f,os.getpid())
                if r is None:np.savez(t,z=np.zeros((0,0),'f4'),x=0,y=0)
                else:np.savez_compressed(t,z=r[0].astype('f4'),x=r[1],y=r[2])
                os.replace(t,f)
            d=np.load(f)
            if d['z'].size:S.append((d['z'],float(d['x']),float(d['y'])))
    if not S:return z
    X0,Y1=min(s[1] for s in S),max(s[2] for s in S);X1,Y0=max(s[1]+s[0].shape[1] for s in S),min(s[2]-s[0].shape[0] for s in S);G=np.full((int(round(Y1-Y0)),int(round(X1-X0))),np.nan,'f4')      # erst zusammensetzen, sonst Nähte an den Kachelrändern
    for a,x,y in S:i,j=int(round(Y1-y)),int(round(x-X0));t=G[i:i+a.shape[0],j:j+a.shape[1]];m=np.isfinite(a);t[m]=a[m]
    reproject(G,z,src_transform=from_origin(X0,Y1,1,1),src_crs=crs,dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=art);return z
def tif(b,innen=None):
    if innen:
        z=zipfile.ZipFile(io.BytesIO(b));b=z.read(next(n for n in z.namelist() if n.lower().endswith(innen)))
    with MemoryFile(b) as m,m.open() as s:a=s.read(1).astype('f4');a[(a<-100)|(a>4000)]=np.nan;assert abs(s.transform.a-1)<1e-6;return a,s.transform.c,s.transform.f
