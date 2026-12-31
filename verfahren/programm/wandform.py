"""Wände aus groben Höhen nachformen (Wadi Rum). Kostenlos gibt es für Jordanien nur 30 m (Copernicus). Eine senkrechte Wand von 400 m wird darin ein Hang von rund 60 Grad.
Fuß und Oberkante stimmen, nur der steile Teil ist waagerecht verschmiert. Deshalb wird je Stelle die Höhe zwischen Fuß und Kante der Umgebung neu verteilt:
unten Schutt, in der Mitte die Wand, oben die runden Kuppen (so ist der Sandstein dort gebaut). Fuß, Kante und Gipfel behalten ihre Höhe, ein gleichmäßiger Hang bleibt, wie er ist.
Dazu flache Pfeiler und Nischen entlang der Wand (der Sandstein ist senkrecht geklüftet), ihre Lage ist geschätzt.
Zahlen stehen in der Konfig unter wandform."""
import numpy as np,cv2
from scipy import ndimage as ndi
def _st(x,a,b):
    t=np.clip((x-a)/(b-a),0,1);return t*t*(3-2*t)
def _rausch(form,weit,saat):
    """weiches Rauschen zwischen -1 und 1, Wellenlänge rund weit Punkte, immer gleich"""
    g=np.random.default_rng(saat).random((int(form[0]/weit)+4,int(form[1]/weit)+4)).astype('f4')*2-1
    y,x=np.meshgrid(np.arange(form[0],dtype='f4')/weit+1,np.arange(form[1],dtype='f4')/weit+1,indexing='ij');return cv2.remap(g,x,y,cv2.INTER_CUBIC)
def nachformen(z,res,P,schon=None):
    """schon: Raster 0 bis 1. Wo 1 steht, bleibt der Hang wie gemessen, weil dort ein leichter Weg belegt ist (Konfig wandform.schonen)"""
    P=dict(dict(weg_m=75.,ab=36.,voll=46.,min_hoehe=50.,halt=(74.,83.),glatt_m=30.,pfeiler_m=7.,pfeiler_breit=38.,saat=128),**(P or {}))
    z=z.astype('f4');z0=ndi.gaussian_filter(z,6/res);gy,gx=np.gradient(z0,res);s=np.degrees(np.arctan(np.hypot(gx,gy)))      # die Treppen der 30-m-Zellen glätten
    m=ndi.binary_closing(s>=P['ab']+4,iterations=2);lab,n=ndi.label(m,np.ones((3,3)));idx=np.arange(1,n+1);hz=np.r_[0,ndi.maximum(z0,lab,idx)-ndi.minimum(z0,lab,idx)];kern=(hz>=P['min_hoehe'])[lab]&(lab>0)      # nur wo wirklich eine Wand steht
    w=ndi.gaussian_filter(cv2.dilate(kern.astype('f4'),np.ones((5,5),'u1')),10/res)*_st(ndi.gaussian_filter(s,2),P['ab']-8,P['voll'])*(1 if schon is None else 1-schon)
    # Krümmung in Fallrichtung: unter der Wandmitte hohl (dort wird abgetragen), darüber gewölbt (dort wird aufgefüllt). Jede Höhenlinie wandert so zur Wandmitte, nie über einen Nachbarn hinaus
    g=ndi.gaussian_filter(z0,P['glatt_m']/res);qy,qx=np.gradient(g);qyy,qyx=np.gradient(qy);qxy,qxx=np.gradient(qx);k=(qxx*qx*qx+2*qxy*qx*qy+qyy*qy*qy)/(qx*qx+qy*qy+1e-6);v=np.clip(k/(np.percentile(np.abs(k[kern]),35)+1e-6),-1,1).astype('f4') if kern.any() else 0*z0
    z1=z0.copy();kr=cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3));vo=np.ones((3,3),'u1')
    for i in range(int(round(P['weg_m']/res/.6))):
        e=cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3)) if i%3 else vo;gy1,gx1=np.gradient(z1,res);st=np.degrees(np.arctan(np.hypot(gx1,gy1)));c=.6*w*(1-_st(st,*P['halt']))
        z1=np.where(v>0,z1+c*v*(cv2.erode(z1,e)-z1),z1-c*v*(cv2.dilate(z1,e)-z1)).astype('f4')
    z1=np.where(w>.5,z1,ndi.gaussian_filter(z1,.6)).astype('f4')
    # Pfeiler und Nischen: die Wand springt um einige Meter vor und zurück (quer zur Wand verschoben)
    B=P['pfeiler_breit']/res;n=.65*_rausch(z.shape,B,P['saat'])+.35*_rausch(z.shape,B/2.3,P['saat']+1);sx,sy=ndi.gaussian_filter(gx,8),ndi.gaussian_filter(gy,8);ln=np.hypot(sx,sy)+1e-6
    d=n*P['pfeiler_m']/res*w;ii,jj=np.meshgrid(np.arange(z.shape[0],dtype='f4'),np.arange(z.shape[1],dtype='f4'),indexing='ij')
    z2=cv2.remap(z1,(jj+d*sx/ln).astype('f4'),(ii+d*sy/ln).astype('f4'),cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE)
    return z2.astype('f4'),kern
