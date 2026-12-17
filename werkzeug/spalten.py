"""Wo Spalten sind, aus gemessener Fliessgeschwindigkeit (NASA ITS_LIVE, 120 m, frei, ohne Schluessel).
Eis reisst, wo es auseinandergezogen wird, ab rund 1 % Dehnung im Jahr (Meier 1958, Holdsworth 1969).
Geprueft am 17.12.2026 gegen Satellitenbilder von Everest und Mont Blanc. Khumbu-Eisbruch und Seracs du Geant kommen von allein heraus.
spalten(...) liefert je Punkt
  stufe  0 keine, 1 wenige, 2 viele, 3 sehr viele
  winkel Richtung, in der die Risse laufen (Grad, 0 = Osten, gegen den Uhrzeigersinn), quer zur Dehnung
  kluft  True, wo unter einer steilen Eis- oder Felsflanke die Randkluft liegt
  quelle 1 gemessen, 2 geschaetzt (kleine Gletscher ohne Messung)"""
import numpy as np,rasterio,math
from rasterio.windows import from_bounds
from rasterio.warp import transform_bounds,Resampling
from scipy.ndimage import gaussian_filter,map_coordinates,binary_dilation,label
import daten as d
# Gletscherregion (RGI) -> Datei. 13, 14 und 15 (Hochasien) liegen zusammen in 14
DATEI={13:14,14:14,15:14}
GRENZE=(.01,.03,.08)
def tempo(region,la0,lo0,la1,lo1):
    o=[]
    for k in('vx','vy'):
        u='/vsicurl/https://its-live-data.s3.amazonaws.com/velocity_mosaic/v2/static/cog/ITS_LIVE_velocity_120m_RGI%02dA_0000_v02_%s.tif'%(DATEI.get(region,region),k)
        with rasterio.open(u) as s:
            w=from_bounds(*transform_bounds('EPSG:4326',s.crs,lo0-.03,la0-.03,lo1+.03,la1+.03),s.transform).round_offsets().round_lengths()
            a=s.read(1,window=w).astype('f4');a[a==s.nodata]=np.nan;o.append(a);crs,t=s.crs,s.window_transform(w)
    return o[0],o[1],crs,t
def spalten(z,eis,ziel,epsg,region,kasten,res=10,jahre=5):
    """z Hoehen, eis Maske, ziel Raster-Transform, kasten (la0,lo0,la1,lo1)"""
    vx,vy,crs,t=tempo(region,*kasten);ok=np.isfinite(vx)&np.isfinite(vy)
    f=lambda a:gaussian_filter(np.where(ok,a,0),1)/np.maximum(gaussian_filter(ok.astype('f4'),1),1e-3)
    X,Y=f(vx),f(vy);px=abs(t.a);xy,xx=np.gradient(X,px);yy,yx=np.gradient(Y,px);xy,yy=-xy,-yy
    s=.5*(xy+yx);e=(xx+yy)/2+np.hypot((xx-yy)/2,s);th=.5*np.arctan2(2*s,xx-yy)        # Dehnung und ihre Richtung
    hol=lambda a,n=Resampling.bilinear:d.auf(a.astype('f4'),crs,t,ziel,epsg,z.shape,np.nan,n)
    e[~ok]=np.nan;E,V=hol(e),hol(np.where(ok,np.hypot(X,Y),np.nan));C2,S2=hol(np.cos(2*th)),hol(np.sin(2*th));VX,VY=hol(X),hol(Y)
    gem=eis&np.isfinite(E);E0=np.where(gem,np.nan_to_num(E),0)
    # Risse wandern mit dem Eis talwaerts und schliessen sich nach und nach
    r,c=np.indices(z.shape).astype('f4');B=E0.copy();vx_,vy_=np.nan_to_num(VX)/res,np.nan_to_num(VY)/res
    for j in range(1,2*jahre+1):
        tt=j/2;B=np.maximum(B,map_coordinates(E0,[r+vy_*tt,c-vx_*tt],order=1,mode='nearest')*math.exp(-tt/jahre))
    stufe=np.where(gem,np.digitize(B,GRENZE),0);quelle=np.where(gem,1,0)
    # kleine Gletscher ohne Messung, Schaetzung aus der Form
    zs=gaussian_filter(z,60/res);gy,gx=np.gradient(zs,res);st=np.degrees(np.arctan(np.hypot(gx,gy)));kr=-(np.gradient(gx,res)[1]+np.gradient(gy,res)[0])*1000
    o=eis&~np.isfinite(E);stufe[o]=np.where(st[o]>24,2,np.where((st[o]>12)&(kr[o]>.6),2,np.where(st[o]>12,1,0)));quelle[o]=2
    winkel=(np.degrees(.5*np.arctan2(np.nan_to_num(S2),np.nan_to_num(C2)))+90)%180;winkel[o]=(np.degrees(np.arctan2(gx,gy))[o])%180
    # Randkluft, Fuss einer steilen Flanke am Gletscher
    g2y,g2x=np.gradient(gaussian_filter(z,15/res),res);s2=np.degrees(np.arctan(np.hypot(g2x,g2y)));n=max(1,int(30/res))
    flach=eis&(s2<32);lab,k=label(flach);gr=np.bincount(lab.ravel());flach&=gr[lab]*res*res>40000       # ab 4 ha, kleine Absaetze haben keine
    kluft=flach&binary_dilation(s2>42,iterations=n)&(map_coordinates(z,[r+np.sign(g2y)*n,c+np.sign(g2x)*n],order=1,mode='nearest')>z+8)
    stufe=np.where(eis&(s2>50),0,stufe)                                   # zu steil fuer Spalten, das ist Eiswand
    return dict(stufe=stufe.astype('u1'),winkel=winkel.astype('f4'),kluft=kluft,quelle=quelle.astype('u1'),dehnung=B.astype('f4'),tempo=V)
