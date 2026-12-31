"""Punktwolke des USGS (freie Kacheln im Format EPT auf Amazon) für einen kleinen Umkreis laden.
Das fertige Höhenmodell des USGS zeigt nur den Boden. Schmale Felsen sind dort oft als Gegenstand gelöscht, in der Punktwolke stehen sie noch.
  python3 punktwolke.py PROJEKT EPSG x0 y0 x1 y1 ziel.npz      Kasten in Metern im Netz der Karte
Braucht laspy und lazrs (pip). Rückgabe x, y, z, Klasse, Echo, Zahl der Echos."""
import sys,io,json,numpy as np,requests
from pyproj import Transformer
def laden(projekt,epsg,x0,y0,x1,y1,stufe=99):
    import laspy
    U='https://s3-us-west-2.amazonaws.com/usgs-lidar-public/%s/'%projekt;S=requests.Session();hol=lambda p:S.get(U+p,timeout=120);K=hol('ept.json').json();b=K['bounds'];T=Transformer.from_crs(epsg,3857,always_xy=True);R=Transformer.from_crs(3857,epsg,always_xy=True)
    e=np.array([T.transform(x,y) for x in (x0,x1) for y in (y0,y1)]);lo,hi=e.min(0),e.max(0);aus=[];offen=['0-0-0-0'];H={}
    def drin(k):
        d,x,y,z=map(int,k.split('-'));w=(b[3]-b[0])/2**d;return b[0]+x*w<=hi[0] and b[0]+(x+1)*w>=lo[0] and b[1]+y*w<=hi[1] and b[1]+(y+1)*w>=lo[1]
    seite=['0-0-0-0'];H.update(hol('ept-hierarchy/0-0-0-0.json').json());q=['0-0-0-0'];n=[]
    while q:
        k=q.pop()
        if k not in H or not drin(k):continue
        if H[k]==-1:H.update(hol('ept-hierarchy/%s.json'%k).json())
        n.append(k);d,x,y,z=map(int,k.split('-'))
        if d<stufe:q+=['%d-%d-%d-%d'%(d+1,2*x+i,2*y+j,2*z+l) for i in (0,1) for j in (0,1) for l in (0,1)]
    print(len(n),'Kacheln',flush=True)
    for k in n:
        r=hol('ept-data/%s.laz'%k);r.raise_for_status();P=laspy.read(io.BytesIO(r.content));x=np.asarray(P.x);y=np.asarray(P.y);m=(x>=lo[0])&(x<=hi[0])&(y>=lo[1])&(y<=hi[1])
        if m.any():a,c=R.transform(x[m],y[m]);aus.append(np.stack([a,c,np.asarray(P.z)[m],np.asarray(P.classification)[m],np.asarray(P.return_number)[m],np.asarray(P.number_of_returns)[m]],1))
    A=np.concatenate(aus);return A[(A[:,0]>=x0)&(A[:,0]<=x1)&(A[:,1]>=y0)&(A[:,1]<=y1)]
def kachel(K,name):
    """Baut aus der Punktwolke eine Kachel mit 1 m, nur innerhalb des Umrisses (Konfig punktwolke, umriss in Metern vom Nullpunkt), sonst leer. Je Zelle zählt der höchste Punkt. Rückgabe Pfad"""
    import os,cv2,rasterio
    from scipy import ndimage as ndi
    from rasterio.transform import from_origin
    P=next(p for p in K['punktwolke'] if p['name']==name);ziel=os.path.expanduser('~/mm_daten/usgs_1m/pw_%s_%s.tif'%(K.get('_schluessel',K['nr']),name))
    if os.path.exists(ziel):return ziel
    os.makedirs(os.path.dirname(ziel),exist_ok=True)
    c=np.array(P['umriss'],float)+np.array(P['nullpunkt'],float);x0,y0=np.floor(c.min(0))-3;x1,y1=np.ceil(c.max(0))+3;A=laden(P['projekt'],K['epsg'],x0,y0,x1-.001,y1-.001);A=A[A[:,3]!=7];h,w=int(y1-y0),int(x1-x0);Z=np.full((h,w),-1e9);np.maximum.at(Z,((y1-A[:,1]).astype(int).clip(0,h-1),(A[:,0]-x0).astype(int).clip(0,w-1)),A[:,2]);leer=Z<-1e8;Z=Z[tuple(ndi.distance_transform_edt(leer,return_distances=False,return_indices=True))];m=np.zeros((h,w),'u1');cv2.fillPoly(m,[np.round(np.stack([c[:,0]-x0-.5,y1-c[:,1]-.5],1)).astype(np.int32)],1);Z=np.where(m>0,Z,-999999).astype('f4')
    with rasterio.open(ziel,'w',driver='GTiff',height=h,width=w,count=1,dtype='float32',crs=K['epsg'],transform=from_origin(x0,y1,1,1),nodata=-999999) as d:d.write(Z,1)
    return ziel
if __name__=='__main__':
    A=laden(sys.argv[1],int(sys.argv[2]),*map(float,sys.argv[3:7]));np.savez_compressed(sys.argv[7],A=A);print(A.shape,A.min(0),A.max(0),dict(zip(*np.unique(A[:,3],return_counts=True))))
