"""Höhen für G2 (Stücke 3.4 und 3.5) auf 5 m aus drei Landesquellen, einmal für beide Stücke zusammen, damit sie an der gemeinsamen Grenze Punkt für Punkt gleich sind.
Schweiz swissALTI3D (2 m), Aostatal DTM 2005/2008 (Laserscan, 2 m), Piemont DTM ICE 2009-2011 (Laserscan, 5 m), Rest Copernicus 30 m.
python3 hoehen.py   schreibt ~/mm_daten/g2_z.npy (Höhen), g2_quelle.npy (0 Schweiz, 1 Aosta, 2 Piemont, 3 Copernicus), g2_z.json (Lage)

Angleichung an der Grenze: Jede italienische Quelle wird erst waagerecht verschoben, bis sie im gemeinsamen Streifen am besten auf die Schweiz passt (Nuth und Kääb). Die Schweiz bleibt
unverändert. Was danach an der Grenze noch an Höhe fehlt (Eis schmilzt zwischen den Aufnahmen), läuft auf der italienischen Seite über rund 250 m weich aus, dort entsteht keine Stufe."""
import sys,os,json,math,numpy as np,cv2,rasterio
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
O=os.path.expanduser('~/mm_daten/');EPSG=32632;RES=5
KASTEN=(45.80,7.24,46.38,8.17)      # Süd, West, Nord, Ost, beide Stücke mit 2 km Streifen und Rand
def lage():
    from pyproj import Transformer
    from rasterio.transform import from_origin
    T=Transformer.from_crs(4326,EPSG,always_xy=True);E=[T.transform(lo,la) for la in (KASTEN[0],KASTEN[2]) for lo in (KASTEN[1],KASTEN[3])];xa=math.floor(min(e[0] for e in E)/100)*100;xb=math.ceil(max(e[0] for e in E)/100)*100;ya=math.floor(min(e[1] for e in E)/100)*100;yb=math.ceil(max(e[1] for e in E)/100)*100
    return from_origin(xa,yb,RES,RES),(int((yb-ya)/RES),int((xb-xa)/RES))
def schweiz(ziel,form):
    import laender
    f=O+'g2_ch.npy'
    if not os.path.exists(f):
        z=laender.schweiz(KASTEN,EPSG,ziel,form,RES);np.save(f,z)
    return np.load(f)
def aosta(ziel,form):
    """Die ganze Region in einer Datei (2,6 GB gepackt, der Server gibt sie nur am Stück her), Textraster in ED50 UTM 32. asc.c macht daraus Zahlen, dann Mittel auf 5 m im eigenen Netz.
    Den Rest der Verschiebung zwischen den Netzen findet der Vergleich mit der Schweiz"""
    import subprocess
    from rasterio.warp import reproject,Resampling,transform_bounds
    from rasterio.transform import from_origin
    f=O+'g2_vda.npy';zp=O+'vda_dtm2.zip';u='https://geoprodotti.regione.vda.it/download/DTM0508_002/DTM0508_002_UNICO.zip'
    if not os.path.exists(f):
        if not os.path.exists(zp):subprocess.run(['curl','-sSfL','-o',zp+'.teil',u],check=True);os.rename(zp+'.teil',zp)
        if not os.path.exists(O+'vda.f4'):subprocess.run('gcc -O3 -o %sasc %s && unzip -p %s DTM0508_002_UNICO.ASC | %sasc > %svda.f4.teil 2> %svda.hdr && mv %svda.f4.teil %svda.f4'%(O,os.path.join(H,'asc.c'),zp,O,O,O,O,O),shell=True,check=True)
        k=dict(l.split() for l in open(O+'vda.hdr') if l.strip());nc,nr=int(k['ncols']),int(k['nrows']);cs=float(k['cellsize']);x0=float(k['xllcorner'].replace(',','.'));y1=float(k['yllcorner'].replace(',','.'))+nr*cs
        M=np.memmap(O+'vda.f4','<f4','r',shape=(nr,nc));z=np.full(form,np.nan,'f4');n=1500
        for r in range(0,form[0],n):      # in Streifen, sonst reicht der Speicher nicht
            h=min(n,form[0]-r);b=transform_bounds('EPSG:%d'%EPSG,'EPSG:23032',ziel.c,ziel.f-(r+h)*RES,ziel.c+form[1]*RES,ziel.f-r*RES,densify_pts=21);r0=max(0,int((y1-b[3])/cs)-20);r1=min(nr,int((y1-b[1])/cs)+20);c0=max(0,int((b[0]-x0)/cs)-20);c1=min(nc,int((b[2]-x0)/cs)+20)
            if r1<=r0 or c1<=c0:continue
            a=np.array(M[r0:r1,c0:c1]);a[a<-500]=np.nan
            if np.isnan(a).all():continue
            t=np.full((h,form[1]),np.nan,'f4');reproject(a,t,src_transform=from_origin(x0+c0*cs,y1-r0*cs,cs,cs),src_crs='EPSG:23032',dst_transform=from_origin(ziel.c,ziel.f-r*RES,RES,RES),dst_crs='EPSG:%d'%EPSG,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.average);z[r:r+h]=t
        np.save(f,z)
    return np.load(f)
def piemont(ziel,form):
    import laender
    f=O+'g2_piem.npy'
    if not os.path.exists(f):
        u=lambda b,w,h:'https://geomap.reteunitaria.piemonte.it/ws/taims/rp-01/taimsdtmwcs/wcs_ice_2009_2011_dtm?service=WCS&version=1.0.0&request=GetCoverage&coverage=DTM&CRS=EPSG:32632&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=GEOTIFF_16'%(*b,w,h)
        # nur Kacheln, die in Piemont liegen: östlich vom Aostatal und nördlich von 45,8 Grad
        np.save(f,laender._dienst(u,form,ziel,RES,1000,lambda a:(a<-50)|(a>4900)|(a==0)|(a==-99)))
    return np.load(f)
def verschiebung(ref,z,was):
    """Nuth und Kääb: dh / tan(Hang) hängt als Kosinus von der Himmelsrichtung ab. Ergebnis in Metern, um die z nach Osten und Norden zu schieben ist, und die Höhe"""
    ok=np.isfinite(ref)&np.isfinite(z);ii,jj=np.nonzero(ok);print(was,'gemeinsame Punkte',len(ii),flush=True)
    if len(ii)<5000:return 0.,0.,0.
    i0,i1,j0,j1=ii.min(),ii.max()+1,jj.min(),jj.max()+1;R=ref[i0:i1,j0:j1];Z=z[i0:i1,j0:j1];gy,gx=np.gradient(R,RES);t=np.hypot(gx,gy);dx=dy=dh=0.;yy,xx=np.indices(R.shape,dtype='f4')
    for lauf in range(6):
        V=cv2.remap(Z.astype('f4'),xx-np.float32(dx/RES),yy+np.float32(dy/RES),cv2.INTER_LINEAR,borderMode=cv2.BORDER_CONSTANT,borderValue=float('nan'));d=V-R;s=np.isfinite(d)&np.isfinite(t)&(t>.36)&(t<1.4)&(np.abs(d)<60);m=np.median(d[s]);s&=np.abs(d-m)<3*1.48*np.median(np.abs(d[s]-m))+1
        # d = -(dh/dx*ex + dh/dy*ey) + c, kleinste Quadrate
        A=np.stack([gx[s],-gy[s],np.ones(int(s.sum()))],1);c,*_=np.linalg.lstsq(A,d[s],rcond=None);dx+=c[0];dy+=c[1];dh=-c[2]
    print(was,'verschoben um Ost %.2f Nord %.2f m, Höhe %.2f m, übrig (Median der Beträge) %.2f m'%(dx,dy,dh,np.median(np.abs(d[s]-c[2]))),flush=True);return dx,dy,dh
def schieben(z,dx,dy,dh):
    aus=np.empty_like(z)
    for r in range(0,z.shape[0],2000):
        h=min(2000,z.shape[0]-r);yy,xx=np.indices((h,z.shape[1]),dtype='f4');a=max(0,r-20);b=min(z.shape[0],r+h+20);aus[r:r+h]=cv2.remap(z[a:b],xx-np.float32(dx/RES),yy+np.float32(r-a+dy/RES),cv2.INTER_LINEAR,borderMode=cv2.BORDER_CONSTANT,borderValue=float('nan'))+dh
    return aus
def anfuegen(z,q,neu,nr,was,weich=250.,weit=1500.):
    """setzt neu dort ein, wo z leer ist. Der Unterschied am Rand läuft in neu über rund weich Meter aus"""
    beide=np.isfinite(z)&np.isfinite(neu);leer=~np.isfinite(z)&np.isfinite(neu);da=np.isfinite(z)
    if not leer.any():return
    k=4;h,w=z.shape;hh,ww=h//k*k,w//k*k      # Unterschied auf 20 m rechnen, das reicht
    nahe=ndi.distance_transform_edt(~leer[::k,::k])*k*RES;s=beide[::k,::k]&(nahe<150);d=np.where(s,(z[::k,::k]-neu[::k,::k]),0);d[np.abs(d)>80]=0
    ent,ix=ndi.distance_transform_edt(~s,return_indices=True);ent=ent*k*RES;D=d[ix[0],ix[1]];D[ent>weit]=0
    D=cv2.GaussianBlur(D.astype('f4'),(0,0),4)*np.exp(-ent/weich);gr=cv2.resize(D.astype('f4'),(w,h),interpolation=cv2.INTER_LINEAR);del D,ent,ix
    for r in range(0,h,1000):      # die ersten 60 m an der Naht in voller Auflösung: dort gilt der Unterschied des nächsten gemeinsamen Punkts, so passt es genau
        for c in range(0,w,1000):
            i0,i1,j0,j1=max(0,r-20),min(h,r+1020),max(0,c-20),min(w,c+1020);bl=beide[i0:i1,j0:j1];le=leer[i0:i1,j0:j1]
            if not bl.any() or not le.any():continue
            dn=ndi.binary_dilation(le,iterations=2)&bl
            if not dn.any():continue
            en,iy=ndi.distance_transform_edt(~dn,return_indices=True);u=np.where(dn,z[i0:i1,j0:j1]-neu[i0:i1,j0:j1],0);u=np.where(np.abs(u)>80,0,u)[iy[0],iy[1]];g_=np.clip(en*RES/60,0,1);x=u*(1-g_)+gr[i0:i1,j0:j1]*g_;m=(en*RES<60)&le;m[:r-i0]=False;m[:,:c-j0]=False;m[r-i0+1000:]=False;m[:,c-j0+1000:]=False;gr[i0:i1,j0:j1][m]=x[m]
    st=np.abs(d[s]);print(was,'Punkte neu',int(leer.sum()),'Unterschied am Rand Median %.1f, 95 %% %.1f, größter %.1f m'%(np.median(st),np.percentile(st,95),st.max()) if s.any() else 'ohne gemeinsamen Rand',flush=True)
    z[leer]=(neu+gr)[leer];q[leer]=nr
def stufe(z,q):
    """Prüfung: Sprung über die Quellengrenze gegen den Sprung daneben (zweite Ableitung)"""
    aus={}
    for ax in (0,1):
        a=np.diff(z[::1],2,axis=ax);qa=np.diff(q.astype('i1'),1,axis=ax)!=0;m=(qa[:-1]|qa[1:]) if ax==0 else (qa[:,:-1]|qa[:,1:]);sh=np.roll(m,40,ax);aus[ax]=(np.percentile(np.abs(a[m]),[50,95,99.5]).round(2).tolist(),np.percentile(np.abs(a[sh]),[50,95,99.5]).round(2).tolist(),float(np.abs(a[m]).max()))
    print('Krümmung an der Quellengrenze (50, 95, 99,5 %%) %s, 200 m daneben %s, größte %.1f | %s, %s, %.1f'%(*aus[0],*aus[1]),flush=True)
def rechnen():
    import daten as d
    ziel,form=lage();print('Lage',ziel.c,ziel.f,form,flush=True);z=schweiz(ziel,form);print('Schweiz km²',round(float(np.isfinite(z).sum())*25e-6),flush=True);q=np.where(np.isfinite(z),0,9).astype('u1');P=piemont(ziel,form);print('Piemont km²',round(float(np.isfinite(P).sum())*25e-6),flush=True);V=aosta(ziel,form);print('Aosta km²',round(float(np.isfinite(V).sum())*25e-6),flush=True)
    v=verschiebung(z,V,'Aosta');V=schieben(V,*v);p=verschiebung(z,P,'Piemont');P=schieben(P,*p)
    anfuegen(z,q,V,1,'Aosta');del V;anfuegen(z,q,P,2,'Piemont');del P;print('Lücken danach km²',round(float(np.isnan(z).sum())*25e-6,2),flush=True)
    if np.isnan(z).any():
        c=d.dem(*KASTEN,EPSG,30,hma=False);g=np.nan_to_num(c[0]).astype('f4');t=c[1];del c;C=np.empty(form,'f4');xx=(((ziel.c+(np.arange(form[1])+.5)*RES)-t.c)/30-.5).astype('f4')
        for r in range(0,form[0],1000):
            h=min(1000,form[0]-r);yy=((t.f-(ziel.f-(np.arange(r,r+h)+.5)*RES))/30-.5).astype('f4');mx,my=np.meshgrid(xx,yy);C[r:r+h]=cv2.remap(g,mx,my,cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE)
        anfuegen(z,q,C,3,'Copernicus');del C
    stufe(z,q);np.save(O+'g2_z.npy',z.astype('f4'));np.save(O+'g2_quelle.npy',q);json.dump(dict(ziel=list(ziel)[:6],form=list(form),aosta=[round(float(x),2) for x in v],piemont=[round(float(x),2) for x in p]),open(O+'g2_z.json','w'));print('fertig',np.bincount(q.ravel()).tolist(),flush=True)
if __name__=='__main__':rechnen()
