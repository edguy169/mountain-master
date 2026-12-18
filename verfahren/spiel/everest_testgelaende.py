# kleines Testgelände Everest Südseite, 60-m-Raster aus Copernicus GLO-30
import rasterio,numpy as np,math
from rasterio.merge import merge
from rasterio.enums import Resampling
D='/home/claude/dem/Copernicus_DSM_COG_10_%s_00_DEM.tif'
la0,la1,lo0,lo1=27.955,28.015,86.840,86.955
a,tr=merge([rasterio.open(D%t) for t in('N27_00_E086','N28_00_E086')],bounds=(lo0,la0,lo1,la1),res=(60/(111320*math.cos(math.radians(28))),60/111320),resampling=Resampling.bilinear);z=a[0].astype('f4')
gy,gx=np.gradient(z,60.);s=np.degrees(np.arctan(np.hypot(gx,gy)))
h,w=z.shape
# Gefahr: wie steil schaut man zu Hängen über 45 Grad hinauf (bis 700 m weit)
g=np.ones_like(z);R=11
for oy in range(-R,R+1):
    for ox in range(-R,R+1):
        d=60*math.hypot(oy,ox)
        if 0<d<=700:
            zz=np.roll(z,(oy,ox),(0,1));ss=np.roll(s,(oy,ox),(0,1));w_=np.degrees(np.arctan((zz-z)/d))
            for gr,v in((30,2),(36,3),(42,4),(50,5)):g=np.where((ss>45)&(w_>=gr),np.maximum(g,v),g)
rc=lambda la,lo:(int((la-tr.f)/tr.e),int((lo-tr.c)/tr.a))
P={'basis':(28.0043,86.8570),'eisbruch':(27.9955,86.8690),'lager1':(27.9870,86.8790),'lager2':(27.9800,86.9020),'lhotse':(27.9705,86.9200),'suedsattel':(27.9737,86.9297),'gipfel':(27.9881,86.9250)}
P={k:rc(*v) for k,v in P.items()};y,x=P['gipfel'];q=z[y-6:y+7,x-6:x+7];i=np.unravel_index(q.argmax(),q.shape);P['gipfel']=(y-6+i[0],x-6+i[1])
ey,ex=P['eisbruch'];yy,xx=np.indices(z.shape);e=(np.hypot(yy-ey,xx-ex)<14)&(z>5480)&(z<6000)&(s<40);g=np.where(e,np.maximum(g,5),g)
print(z.shape,{k:(v,round(float(z[v]))) for k,v in P.items()},'Eisbruch',e.sum(),np.bincount(g.astype(int).ravel()))
np.savez_compressed('everest_sued_60m.npz',z=z.round().astype('i2'),s=s.round().astype('u1'),g=g.astype('u1'),orte=np.array([list(v) for v in P.values()]),namen=np.array(list(P)))
