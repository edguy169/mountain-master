import rasterio,numpy as np,math
from rasterio.merge import merge
D='/home/claude/dem/Copernicus_DSM_COG_10_%s_00_DEM.tif'
M={'Eiger':(46.5775,8.0053,['N46_00_E007','N46_00_E008'],4000),
   'Matterhorn':(45.9766,7.6585,['N45_00_E007'],3500),
   'K2':(35.8808,76.5133,['N35_00_E076'],6000)}
def load(n):
    la,lo,ts,r=M[n]
    ds=[rasterio.open(D%t) for t in ts]
    dla=r*1.3/111320; dlo=r*1.3/(111320*math.cos(math.radians(la)))
    a,tr=merge(ds,bounds=(lo-dlo,la-dla,lo+dlo,la+dla)); a=a[0].astype(float)
    dx=abs(tr.a)*111320*math.cos(math.radians(la)); dy=abs(tr.e)*111320
    # Gipfel = hoechster Punkt nahe Koordinate
    c=int((lo-tr.c)/tr.a); ro=int((la-tr.f)/tr.e); w=12
    s=a[ro-w:ro+w,c-w:c+w]; i=np.unravel_index(s.argmax(),s.shape); g=(ro-w+i[0],c-w+i[1])
    gy,gx=np.gradient(a,dy,dx); sl=np.degrees(np.arctan(np.hypot(gx,gy)))
    asp=(np.degrees(np.arctan2(-gx,gy)))%360  # Richtung, in die der Hang schaut (gy: nach Sueden positiv)
    return a,dx,dy,g,sl,asp
if __name__=='__main__':
    for n in M:
        a,dx,dy,g,sl,asp=load(n)
        yy,xx=np.indices(a.shape); d=np.hypot((yy-g[0])*dy,(xx-g[1])*dx)
        m=d<1500
        print(n,'Gipfel',round(a[g]),'Raster',a.shape,round(dx,1),round(dy,1),'steilste',round(sl[m].max()),'p95',round(np.percentile(sl[m],95)))
