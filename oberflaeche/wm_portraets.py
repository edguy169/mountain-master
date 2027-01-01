# Hintergrund der vorhandenen Porträts nach Zustand umfärben (Merkliste 56)
from PIL import Image,ImageFilter,ImageDraw
import numpy as np
from collections import deque
import os
Z=os.path.dirname(os.path.abspath(__file__))+'/bild/'
F=dict(moos=(132,140,104),ocker=(196,150,84),rost=(176,102,76),grau=(126,128,126))
def um(q,z,f):
    im=Image.open(Z+q).convert('RGB');a=np.asarray(im).astype(float);h,w=a.shape[:2];g=np.median(a[4:40,4:40].reshape(-1,3),0);d=np.abs(a-g).sum(2)
    ok=d<75;m=np.zeros((h,w),bool);qu=deque();
    for x in range(w):
        if ok[0,x]:m[0,x]=1;qu.append((0,x))
    for y in range(h):
        for x in(0,w-1):
            if ok[y,x] and not m[y,x]:m[y,x]=1;qu.append((y,x))
    while qu:
        y,x=qu.popleft()
        for i,j in((y+1,x),(y-1,x),(y,x+1),(y,x-1)):
            if 0<=i<h and 0<=j<w and ok[i,j] and not m[i,j]:m[i,j]=1;qu.append((i,j))
    # Flecken zwischen Haaren: gleiche Farbe ohne Verbindung
    if max(g)-min(g)>45:m|=d<60
    al=np.asarray(Image.fromarray((m*255).astype('uint8')).filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(.7))).astype(float)[...,None]/255
    neu=np.clip(a/g*np.array(F[f]),0,255);Image.fromarray((a*(1-al)+neu*al).astype('uint8')).save(Z+z,quality=92)
for q,z,f in(('eu_01','z_toni','moos'),('eu_02','z_hans','moos'),('eu_03','z_werner','moos'),('anna','z_anna','moos'),('sepp','z_sepp','moos'),('lisl','z_lisl','ocker')):um(q+'.webp',z+'.webp',f)
