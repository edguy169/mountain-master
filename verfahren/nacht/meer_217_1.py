import numpy as np,json,cv2
from scipy import ndimage as ndi
from pyproj import Transformer
A='/root/mm_arbeit/217_1/';g=json.load(open(A+'gitter.json'))['ziel'];T=Transformer.from_crs(32757,4326,always_xy=True)
z=np.load(A+'z.npy');t=np.load(A+'turm.npz')['fuss'];l,n=ndi.label(t&(z>.5));b=l==(1+np.bincount(l.ravel())[1:].argmax());z=np.where(b,z,0).astype('f4');np.save(A+'z.npy',z)
import os
for f in('z_sauber.npy',):
    if os.path.exists(A+f):np.save(A+f,z)
i=np.argwhere(b);print('Insel',b.sum()*25/1e4,'ha',i.min(0),i.max(0),z.max(),np.unravel_index(z.argmax(),z.shape));m=~b;jm=int(np.unravel_index(z.argmax(),z.shape)[1]);F=[]
for a,e in((0,jm+1),(jm,m.shape[1])):
    q=np.zeros_like(m);q[:,a:e]=m[:,a:e]
    for c in cv2.findContours(q.astype('u1'),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_SIMPLE)[0]:
        if cv2.contourArea(c)>100:
            lo,la=T.transform(g[2]+(c[:,0,0]+.5)*5,g[5]-(c[:,0,1]+.5)*5);F.append([[float(p),float(r)] for p,r in zip(la,lo)])
o=json.load(open(A+'osm.json'));o['wasser_flaechen']=F;json.dump(o,open(A+'osm.json','w'));print(len(F))
