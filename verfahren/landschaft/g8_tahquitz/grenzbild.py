"""Bild der Grenze eines Stücks auf den groben Höhen: python3 grenzbild.py SCHLUESSEL AUS.png"""
import sys,json,numpy as np,cv2
from laden import arbeit,konfig
from pyproj import Transformer
nr=sys.argv[1];A=arbeit(nr);K=konfig(nr);G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));st=np.load(A+'stueck.npy');gy,gx=np.gradient(z,30);nz=1/np.sqrt(1+gx*gx+gy*gy);s=np.clip((gx*.5+gy*.6+.62)*nz,0,1);b=np.repeat((60+180*s)[...,None],3,2);h=(z-z.min())/(np.ptp(z));b[...,2]*=.7+.3*h;b[...,0]*=1-.3*h;b[~st]*=.55;b=b.astype('u1').copy()
c,_=cv2.findContours(st.astype('u1'),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE);cv2.drawContours(b,c,-1,(0,0,255),3);T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
for g in K['gipfel']:
    x,y=T.transform(g['lon'],g['lat']);p=(int((x-G['ziel'][2])/30),int((G['ziel'][5]-y)/30));cv2.circle(b,p,8,(0,255,255),-1);cv2.putText(b,g['name'],p,0,1.,(255,255,255),2)
f=1100/max(b.shape[:2]);cv2.imwrite(sys.argv[2],cv2.resize(b,None,fx=f,fy=f,interpolation=cv2.INTER_AREA))
