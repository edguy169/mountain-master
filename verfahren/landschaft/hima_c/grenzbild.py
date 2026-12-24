"""Übersicht der Grenze eines Stücks: python3 grenzbild.py NN -> ~/mm_arbeit/NN/lage/grenze.jpg. Eigenes Gelände hell, Nachbar blau, selbständige Berge mit Höhe, Ziele rot, Wegpunkte der Recherche gelb"""
import sys,os,json,numpy as np,cv2
from laden import konfig,arbeit
import bau,grenze
from scipy import ndimage as ndi
from pyproj import Transformer
def bild(nr):
    K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));st=np.load(A+'stueck.npy');fe=np.load(A+'fest_grob.npy') if os.path.exists(A+'fest_grob.npy') else st*0;x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);f=1600/max(z.shape)
    gy,gx=np.gradient(z,rg);nz=1/np.sqrt(1+gx*gx+gy*gy);s=np.clip((gx*.5+gy*.5+.7)*nz,0,1);im=np.repeat((s*230).astype('u1')[...,None],3,2).astype('f4');im[~st]*=.55;im[fe>0]=im[fe>0]*.7+np.array([90,30,0]);im=cv2.resize(im.clip(0,255).astype('u1'),None,fx=f,fy=f,interpolation=cv2.INTER_AREA)
    p=lambda la,lo:(lambda x,y:(int((x-x0)/rg*f),int((y1-y)/rg*f)))(*T.transform(lo,la))
    zs=ndi.gaussian_filter(z,2);k=3;P=grenze.selbstaendig(ndi.maximum_filter(zs,k)[k//2::k,k//2::k],K.get('grenze_prom',600))
    for (r,c),h,pr in P:u=(int(c*3*f),int(r*3*f));lo,la=TI.transform(x0+c*3*rg,y1-r*3*rg);cv2.circle(im,u,3,(255,255,0),-1);cv2.putText(im,'%d %.3f %.3f'%(h,la,lo),(u[0]+4,u[1]),0,.36,(255,255,0),1,cv2.LINE_AA)
    for D in bau.recherche(K):
        for r in D['routen']:
            for w in r['wegpunkte']:cv2.circle(im,p(w['lat'],w['lon']),2,(0,255,255),-1)
    for g in K['gipfel']:u=p(g['lat'],g['lon']);r,c=int(u[1]/f),int(u[0]/f);cv2.circle(im,u,5,(0,0,255),-1);cv2.putText(im,g['name'],(u[0]+6,u[1]+12),0,.5,(0,0,255),1,cv2.LINE_AA);print(g['name'],'im Stück' if st[min(r,st.shape[0]-1),min(c,st.shape[1]-1)] else 'FEHLT IM STÜCK')
    os.makedirs(A+'lage',exist_ok=True);cv2.imwrite(A+'lage/grenze.jpg',im,[cv2.IMWRITE_JPEG_QUALITY,82])
if __name__=='__main__':bild(int(sys.argv[1]))
