import time; T0=time.time()
import numpy as np,rasterio,glob,geopandas as gpd,math,json,base64,cv2,sys
from rasterio.merge import merge
from rasterio.warp import reproject,Resampling
from rasterio.transform import from_origin
from rasterio.features import rasterize
from pyproj import Transformer
from scipy.spatial import cKDTree
from scipy.ndimage import uniform_filter,label,find_objects,distance_transform_edt,gaussian_filter
C=25
def bau(name,la0,lo0,la1,lo1,epsg,shp,tiles,P,baum,fein=170,grob=480,tw=3060):
    t=time.time(); tr_=Transformer.from_crs(4326,epsg,always_xy=True); x0,y0=tr_.transform(lo0,la0); x1,y1=tr_.transform(lo1,la1); x0,y1=round(x0/100)*100,round(y1/100)*100
    w,h=int((x1-x0)//C),int((y1-y0)//C); tr=from_origin(x0,y1,C,C); a,at=merge([rasterio.open(f) for f in tiles],bounds=(lo0-.03,la0-.03,lo1+.03,la1+.03)); z=np.zeros((h,w),'f4')
    reproject(a[0],z,src_transform=at,src_crs='EPSG:4326',dst_transform=tr,dst_crs=f'EPSG:{epsg}',resampling=Resampling.cubic)
    g=gpd.read_file(shp,bbox=(lo0,la0,lo1,la1)).to_crs(epsg); eis=rasterize(g.geometry,out_shape=z.shape,transform=tr).astype(bool) if len(g) else np.zeros(z.shape,bool)
    gy,gx=np.gradient(z,C); s=np.degrees(np.arctan(np.hypot(gx,gy))); print('Daten',round(time.time()-t,1),z.shape,z.min(),z.max(),'km2',w*h*C*C/1e6); t=time.time()
    # Felder
    yy,xx=np.indices(z.shape); N=np.stack([-gx,-gy,np.ones_like(z)],-1); N/=np.linalg.norm(N,axis=-1,keepdims=True); st=uniform_filter((s>38).astype('f4'),3)>.5; L=np.zeros(z.shape,int); off=0; rng=np.random.default_rng(1)
    for m,sz in((st,fein),(~st,grob)):
        Q=np.c_[xx[m]*C,yy[m]*C,z[m],N[m]*sz*.8].astype('f4'); ar=C*C/np.cos(np.radians(np.minimum(s[m],80))); k=max(1,int(ar.sum()/sz**2)); Z=Q[rng.choice(len(Q),k,replace=False)]
        for _ in range(5):
            i=cKDTree(Z).query(Q,workers=-1)[1]; n=np.bincount(i,ar,len(Z)); Z=np.stack([np.bincount(i,ar*Q[:,j],len(Z))/np.maximum(n,1e-9) for j in range(6)],1)[n>0]
        i=cKDTree(Z).query(Q,workers=-1)[1]; L[m]=i+off; off+=len(Z)
    F=np.zeros(z.shape,int); c=0
    for lab,sl in enumerate(find_objects(L+1)):
        if sl is None: continue
        q,nq=label(L[sl]==lab)
        for j in range(1,nq+1):
            mm=q==j
            if mm.sum()>=5: c+=1; F[sl][mm]=c
    if (F==0).any(): F=F[tuple(distance_transform_edt(F==0,return_distances=False,return_indices=True))]
    F=np.unique(F,return_inverse=True)[1].reshape(z.shape); k=F.max()+1; print('Felder',k,round(time.time()-t,1)); t=time.time()
    f=F.ravel(); cnt=np.bincount(f,minlength=k); m=lambda q:np.bincount(f,q.ravel(),k)/cnt
    cz,cx,cy,cs,gl,tp=m(z),m(xx*C+C/2.),m(yy*C+C/2.),m(s),m(eis.astype(float)),m(z-uniform_filter(z,13)); o=np.lexsort((s.ravel(),f)); b=np.r_[0,np.cumsum(cnt)[:-1]]; le=s.ravel()[o][b+(cnt*.3).astype(int)]
    A=[];B=[]
    for p,q in((F[:,:-1],F[:,1:]),(F[:-1],F[1:])): u=p!=q; lo=np.minimum(p[u],q[u]); hi=np.maximum(p[u],q[u]); A.append(lo);B.append(hi)
    e=np.unique(np.stack([np.concatenate(A),np.concatenate(B)],1),axis=0)
    # Gefahren (Fallwege)
    zs=uniform_filter(z,3); p=np.pad(zs,1,mode='edge'); best=np.full(z.shape,-1e9); D=np.zeros(z.shape,int)
    for oy in(-1,0,1):
        for ox in(-1,0,1):
            if oy or ox: v=(zs-p[1+oy:1+oy+h,1+ox:1+ox+w])/math.hypot(oy,ox); u=v>best; best[u]=v[u]; D[u]=oy*w+ox
    D[[0,-1]]=0;D[:,[0,-1]]=0;D[best<=0]=0;D=D.ravel();Z=z.ravel(); idx=np.arange(h*w).reshape(h,w); G=[]
    for mask,win,gr in(((~eis)&(s>50)&(z>baum),33,[.5,1.5,4]),(eis&(s>40),27,[.5,1.5,4]),((s>32)&(s<55)&(eis|(z>baum+700)),25,[2,6,15])):
        q=idx[mask]; st_,cur=q.copy(),q.copy(); H=np.zeros(h*w)
        for i in range(240):
            cur=cur+D[cur]; c2=np.clip(cur+rng.integers(-1,2,len(cur))*(i%3==0),0,h*w-1); cur=np.where(Z[c2]<=Z[cur]+3,c2,cur); dd=np.hypot(cur//w-st_//w,cur%w-st_%w)*C
            a_=(D[cur]!=0)&((dd<90)|(np.degrees(np.arctan2(Z[st_]-Z[cur],np.maximum(dd,1)))>win)); st_,cur=st_[a_],cur[a_]
            if not len(cur):break
            np.add.at(H,cur,1)
        G.append(np.digitize(m(H),gr))
    G.append(np.where(gl>.5,np.digitize(np.clip((cs-6)/20,0,1),[.15,.45,.8]),0)); G=np.stack(G,1)
    typen=['Gletscher','Eisflanke','Steileis','Firngrat','Felsgrat','Gehgelände','Schrofen','Felsflanke','Felswand']; ei=gl>.5
    ty=np.where((tp>25)&(cs>25),np.where(ei,3,4),np.where(ei,np.digitize(cs,[30,50]),5+np.digitize(cs,[30,45,60])))
    fl=np.bincount(f,(s<27).ravel(),k); ge=G[:,:3].max(1); pl=np.where((fl/cnt>.45)&(fl>=8)&(ge<=1),3,np.where((fl>=3)&(ge<=2),2,np.where(fl>=1,1,0))); print('Nachbarn, Gefahren',round(time.time()-t,1),len(e)); t=time.time()
    out=[]
    for n,la,lo,hh,gp in P:
        X,Y=tr_.transform(lo,la); c_,r_=int((X-x0)/C),int((y1-Y)/C); q=32 if gp else 0
        if gp: v=z[r_-q:r_+q+1,c_-q:c_+q+1]; v=np.where(np.hypot(*(np.indices(v.shape)-q))*C<=800,v,-1); i=np.unravel_index(v.argmax(),v.shape); d=math.hypot(i[0]-q,i[1]-q)*C; r_,c_=r_-q+i[0],c_-q+i[1]
        else: d=0
        out.append(dict(n=n,x=int(c_*C+12),y=int(r_*C+12),h=hh or round(float(z[r_,c_])),f=int(F[r_,c_]),g=gp)); print('  ',n,hh,'Daten',round(float(z[r_,c_])),'verschoben',round(d),'Platz',pl[F[r_,c_]])
    # Bild
    th=round(tw*h/w); Zb=cv2.resize(z,(tw,th),interpolation=cv2.INTER_CUBIC); Eb=cv2.resize(gaussian_filter(eis.astype('f4'),.8),(tw,th))>.5; gy,gx=np.gradient(Zb,C*w/tw); sl=np.arctan(np.hypot(gx,gy)); As=np.arctan2(gy,-gx)
    hl=.65*np.clip(np.sin(.7)*np.cos(sl)+np.cos(.7)*np.sin(sl)*np.cos(math.radians(150)-As),0,1)+.35*np.cos(sl)+.12; sd=np.degrees(sl)[...,None]; fe=np.array([112,120,130.]); tex=np.where(Eb[...,None],np.where(sd>58,np.array([168,158,150]),np.array([250,243,232])),np.where((Zb[...,None]<baum)&(sd<40),np.array([88,126,104]),np.where(sd>48,fe,fe*1.12)))
    tex=np.clip(tex*hl[...,None]*1.08,0,255).astype('u1'); cv2.imwrite(f'/tmp/{name}.jpg',cv2.resize(tex,(1000,round(1000*h/w))))
    b64=lambda b:base64.b64encode(b).decode(); nx=600; ny=round(nx*h/w); zm=-cv2.resize(-cv2.dilate(z,np.ones((3,3))),(nx,ny),interpolation=cv2.INTER_NEAREST); t2=cv2.resize(tp[F].astype('f4'),(nx,ny)); zm=np.where(t2>30,zm,cv2.resize(z,(nx,ny),interpolation=cv2.INTER_AREA))
    iw,ih=w//2,h//2; Fi=F[::2,::2][:ih,:iw]; idp=np.stack([Fi>>16,(Fi>>8)&255,Fi&255],-1).astype('u1')
    u2=lambda v:b64(np.round(v).astype('<u2').tobytes()); u1=lambda v:b64(np.round(v).astype('u1').tobytes())
    d=dict(W=w*C,H=h*C,nx=nx,ny=ny,iw=iw,ih=ih,typen=typen,P=out,x=u2(cx),y=u2(cy),z=u2(cz),st=u1(cs),le=u1(le),tp=u1(np.clip(tp,-100,150)+100),typ=u1(ty),pl=u1(pl),gz=u1(G[:,0]+G[:,1]*4+G[:,2]*16+G[:,3]*64),e=b64(e.astype('<u4').tobytes()),hoehe=u2(zm),tex='data:image/jpeg;base64,'+b64(cv2.imencode('.jpg',tex,[cv2.IMWRITE_JPEG_QUALITY,72])[1].tobytes()),id='data:image/png;base64,'+b64(cv2.imencode('.png',idp)[1].tobytes()))
    js=f'GEBIET({json.dumps(name)},'+json.dumps(d,ensure_ascii=False,separators=(',',':'))+');'; open(f'seite3/{name}.js','w').write(js); print('Ausgabe',round(time.time()-t,1),'MB',round(len(js)/1e6,2)); roh=k*14+len(e)*6; print('Spieldaten ohne Bild MB',round(roh/1e6,2)); return k
if __name__=='__main__':
    K='dem/Copernicus_DSM_COG_10_%s_00_DEM.tif'; shp=glob.glob('dem/rgiall/r15/**/*.shp',recursive=True)[0]
    P=[('Everest',27.98806,86.92528,8849,1),('Lhotse',27.96167,86.93306,8516,1),('Nuptse',27.96639,86.88972,7861,1),('Pumori',28.01472,86.82806,7161,1),('Ama Dablam',27.86139,86.86111,6812,1),('Cho Oyu',28.09417,86.66083,8188,1),('Gyachung Kang',28.09806,86.74222,7952,1),('Makalu',27.88917,87.08861,8485,1),('Cholatse',27.91833,86.76667,6440,1),('Thamserku',27.79,86.7872,6608,1),('Kangtega',27.795,86.81806,6782,1),('Island Peak',27.9225,86.93611,6165,1),
     ('Everest Basislager',28.0043,86.8573,0,0),('Namche Bazar',27.8056,86.7139,0,0),('Dingboche',27.8925,86.8314,0,0),('Gorak Shep',27.9808,86.8286,0,0),('Gokyo',27.9539,86.6947,0,0),('Südsattel',27.9733,86.9297,0,0)]
    bau('everest',27.77,86.62,28.13,87.12,32645,shp,[K%x for x in('N27_00_E086','N28_00_E086','N27_00_E087','N28_00_E087')],P,4000)
    print('gesamt s',round(time.time()-T0))
