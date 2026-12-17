import numpy as np,rasterio,glob,geopandas as gpd,math,heapq
from rasterio.merge import merge
from rasterio.warp import reproject,Resampling
from rasterio.transform import from_origin
from rasterio.features import rasterize
from pyproj import Transformer
from scipy.ndimage import uniform_filter,label,gaussian_filter
D='/home/claude/dem/';C=25
SHP=glob.glob(D+'rgiall/r15/**/*.shp',recursive=True)[0]
def lade(la0,lo0,la1,lo1,epsg,tiles):
    T=Transformer.from_crs(4326,epsg,always_xy=True);x0,y0=T.transform(lo0,la0);x1,y1=T.transform(lo1,la1)
    x0,y1=round(x0/100)*100,round(y1/100)*100;w,h=int((x1-x0)//C),int((y1-y0)//C);tr=from_origin(x0,y1,C,C)
    a,at=merge([rasterio.open(D+'Copernicus_DSM_COG_10_%s_00_DEM.tif'%t) for t in tiles],bounds=(lo0-.02,la0-.02,lo1+.02,la1+.02))
    z=np.zeros((h,w),'f4');reproject(a[0],z,src_transform=at,src_crs='EPSG:4326',dst_transform=tr,dst_crs=f'EPSG:{epsg}',resampling=Resampling.cubic)
    g=gpd.read_file(SHP,bbox=(lo0,la0,lo1,la1)).to_crs(epsg);eis=rasterize(g.geometry,out_shape=z.shape,transform=tr).astype(bool)
    zz=gaussian_filter(z,.7);gy,gx=np.gradient(zz,C);s=np.degrees(np.arctan(np.hypot(gx,gy)));asp=(np.degrees(np.arctan2(-gx,gy)))%360  # Richtung hinab, 0=Nord
    rc=lambda la,lo:(int((y1-T.transform(lo,la)[1])/C),int((T.transform(lo,la)[0]-x0)/C))
    return z,zz,s,asp,eis,rc
def gipfel(z,r,c,q=24):
    v=z[r-q:r+q+1,c-q:c+q+1];i=np.unravel_index(v.argmax(),v.shape);return r-q+i[0],c-q+i[1]
def weg(z,s,eis,a,b,ext=None,rad=None):
    # billigster Weg in Stunden, Steilheit kostet extra
    h,w=z.shape;k=np.where(s<30,1,np.where(s<40,1.5,np.where(s<50,3,np.where(s<60,9,40))))
    if ext is not None:k=k*ext
    dist=np.full(z.shape,np.inf);vor={};dist[a]=0;Q=[(0,a)]
    while Q:
        d,p=heapq.heappop(Q)
        if p==b:break
        if d>dist[p]:continue
        for dy in(-1,0,1):
            for dx in(-1,0,1):
                if dy==dx==0:continue
                q=(p[0]+dy,p[1]+dx)
                if not(0<=q[0]<h and 0<=q[1]<w):continue
                l=C*math.hypot(dy,dx);dz=z[q]-z[p];t=(l/3500+max(dz,0)/350+max(-dz,0)/900)*(k[p]+k[q])/2
                if d+t<dist[q]:dist[q]=d+t;vor[q]=p;heapq.heappush(Q,(d+t,q))
    o=[b]
    while o[-1]!=a:o.append(vor[o[-1]])
    return o[::-1]
ALPHA=[31,29,26,23]
def zonen(z,s,asp,eis,schnee,seite=280):
    m=(s>=30)&(s<=55)&(z>schnee)
    h,w=z.shape;yy,xx=np.indices(z.shape);n=int(seite/C)
    key=(yy//n)*100000+(xx//n)*10+((asp+45)//90%4).astype(int);key=np.where(m,key,-1)
    u,inv=np.unique(key,return_inverse=True);inv=inv.reshape(z.shape);off=1 if u[0]==-1 else 0
    cnt=np.bincount(inv.ravel());ok=[i for i in range(off,len(u)) if cnt[i]>=24]  # ab 1,5 ha
    o=np.argsort(inv.ravel(),kind='stable');b=np.cumsum(np.r_[0,cnt]);Z=[o[b[i]:b[i+1]] for i in ok]
    return Z
MU=np.array([.42,.36,.31,.26]);MD=np.array([250.,400,650,1000])   # Reibung und Luft/Schnee-Widerstand je Stufe
def fall(z,Z,s,seed=1,np_=160):
    """Schwung und Bremsen (Reibungsmodell nach Perla): je Zone und Stufe die getroffenen Zellen"""
    h,w=z.shape;zf=z.ravel();rng=np.random.default_rng(seed);out=[]
    nb=np.array([-w-1,-w,-w+1,-1,1,w-1,w,w+1]);ln=np.array([1.414,1,1.414,1,1,1.414,1,1.414])*C
    for zo in Z:
        cur=rng.choice(zo,np_);H=[set(zo.tolist()) for _ in range(4)];v2=np.full((np_,4),25.);al=np.ones((np_,4),bool);prev=np.full(np_,-1)
        for it in range(500):
            ai=np.flatnonzero(al.any(1))
            if not len(ai):break
            c=cur[ai];r,k=c//w,c%w;i_=(r>1)&(r<h-2)&(k>1)&(k<w-2);al[ai[~i_]]=False;ai=ai[i_];c=c[i_]
            if not len(c):break
            g=(zf[c][:,None]-zf[c[:,None]+nb])/ln;pv=prev[ai]
            bon=np.where(pv[:,None]>=0,.18*(1-np.minimum(np.abs(np.arange(8)[None]-pv[:,None]),2)/2),0)
            g2=np.maximum(g+bon,0)**3+1e-12;pw=g2/g2.sum(1,keepdims=True);j=(pw.cumsum(1)>rng.random(len(c))[:,None]).argmax(1)
            n=c+nb[j];l=ln[j];dz=zf[c]-zf[n]
            v2[ai]=(v2[ai]+2*9.81*(dz[:,None]-MU*l[:,None]))*np.exp(-2*l[:,None]/MD)
            al[ai]&=v2[ai]>4;cur[ai]=n;prev[ai]=j
            for L in range(4):H[L].update(n[al[ai,L]].tolist())
        out.append([np.fromiter(x,int) for x in H])
    return out
def bau(z,s,asp,eis,schnee):
    Z=zonen(z,s,asp,eis,schnee);F=fall(z,Z,s);N=np.zeros((4,z.size),'f4')
    for f in F:
        for L in range(4):N[L][f[L]]+=1
    return Z,F,N.reshape(4,*z.shape)
