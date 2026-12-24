"""Höhen für das Stück 3.1 aus drei Ländern (Frankreich, Schweiz, Italien), je Seite die feinsten freien Daten, ohne Schlüssel:
  1 LiDAR HD (IGN, 0,5 m, Licence Ouverte) in Frankreich und bis 1 km über die Grenze. RGE ALTI ist im Hochgebirge geglättet, dort fehlen an der Aiguille du Midi 58 m, im LiDAR HD 1 m
  2 swissALTI3D (swisstopo, 2 m) in der Schweiz
  3 DTM der Region Aostatal (2 m, CC BY 4.0) in Italien
  4 RGE ALTI und Copernicus nur, wo sonst nichts liegt
Wo zwei Quellen aneinanderstoßen, wird der mittlere Unterschied der Überlappung ausgeglichen (andere Nullhöhe) und über UEBER Meter weich gewechselt."""
import os,sys,glob,math,subprocess,zipfile,json,numpy as np,rasterio,requests,time
from concurrent.futures import ThreadPoolExecutor
from rasterio.io import MemoryFile
from rasterio.warp import reproject,Resampling,transform_bounds
from rasterio.transform import from_origin
from scipy import ndimage as ndi
UEBER=100.
VDA='https://geoprodotti.regione.vda.it/download/DTM0508_002/DTM0508_002_UNICO.zip'
WMS='https://data.geopf.fr/wms-r/wms?SERVICE=WMS&REQUEST=GetMap&VERSION=1.3.0&LAYERS=%s&STYLES=&CRS=EPSG:2154&BBOX=%f,%f,%f,%f&WIDTH=%d&HEIGHT=%d&FORMAT=image/geotiff'
HD='IGNF_LIDAR-HD_%s_ELEVATION.ELEVATIONGRIDCOVERAGE.LAMB93'
def _hol(u):
    for i in range(6):
        try:
            r=requests.get(u,timeout=180)
            if r.ok and 'tif' in r.headers.get('content-type',''):return r.content
        except requests.RequestException:pass
        time.sleep(2+3*i)
    raise RuntimeError('keine Antwort '+u[:200])
def ign(ebene,epsg,ziel,form,res,q=2.5,block=700,nur=None):
    """Dienst der IGN in Blöcken, feiner geholt als das Gitter und gemittelt"""
    z=np.full(form,np.nan,'f4');h,w=form
    def eins(k):
        r,c=k;hh,ww=min(block,h-r),min(block,w-c)
        if nur is not None and not nur[r:r+hh,c:c+ww].any():return
        t=ziel*rasterio.Affine.translation(c,r);l=transform_bounds('EPSG:%d'%epsg,'EPSG:2154',t.c,t.f-hh*res,t.c+ww*res,t.f,densify_pts=21)
        x0,y1=math.floor(l[0]/10)*10-20,math.ceil(l[3]/10)*10+20;n,m=int((l[2]+20-x0)/q)+1,int((y1-l[1]+20)/q)+1
        with MemoryFile(_hol(WMS%(ebene,x0,y1-m*q,x0+n*q,y1,n,m))) as f,f.open() as s:a=s.read(1).astype('f4')
        a[(a<150)|(a>4850)]=np.nan;o=np.full((hh,ww),np.nan,'f4')
        if np.isfinite(a).any():
            loch=ndi.binary_dilation(~np.isfinite(a),iterations=2);a[loch]=np.nan      # am Rand der Daten stehen Mischwerte
            reproject(a,o,src_transform=from_origin(x0,y1,q,q),src_crs='EPSG:2154',dst_transform=t,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.average)
        z[r:r+hh,c:c+ww]=o
    with ThreadPoolExecutor(6) as p:list(p.map(eins,[(r,c) for r in range(0,h,block) for c in range(0,w,block)]))
    return z
def aosta(epsg,ziel,form,res):
    """ein Textraster (2 m, ED50 UTM 32) in einem Archiv mit Deflate64, das Python nicht kann, deshalb über unzip und aosta.c. Gelesen wird nur der Westen bis 7,45 Grad"""
    d=os.path.expanduser('~/mm_daten/vda/');os.makedirs(d,exist_ok=True);f=d+'vda.zip';u=d+'vda.u16';H=os.path.dirname(os.path.abspath(__file__));mc,mr=25600,18000
    if not os.path.exists(f):subprocess.run(['curl','-sSfL','--retry','5','-o',f+'.teil',VDA],check=True);os.rename(f+'.teil',f)
    if not os.path.exists(u):subprocess.run('gcc -O3 "%s/aosta.c" -o "%s/asc" && unzip -p "%s" DTM0508_002_UNICO.ASC | "%s/asc" 44174 28557 %d %d "%s.teil"'%(H,d,f,d,mc,mr,u),shell=True,check=True);os.rename(u+'.teil',u)
    M=np.memmap(u,'<u2','r',shape=(mr,mc));z=np.full(form,np.nan,'f4');t0=from_origin(329116.+.6,5036775.+28557*2-2.1,2,2)      # um 2 m verschoben, so passt es im Fels der Überlappung am besten auf LiDAR HD (Rest im Mittel 1,3 m)
    for r in range(0,form[0],1000):      # in Streifen, sonst reicht der Speicher nicht
        for c in range(0,form[1],2000):
            hh,ww=min(1000,form[0]-r),min(2000,form[1]-c);t=ziel*rasterio.Affine.translation(c,r);b=transform_bounds('EPSG:%d'%epsg,'EPSG:23032',t.c,t.f-hh*res,t.c+ww*res,t.f,densify_pts=21)
            j0,j1=max(0,int((b[0]-t0.c)/2)-20),min(mc,int((b[2]-t0.c)/2)+20);i0,i1=max(0,int((t0.f-b[3])/2)-20),min(mr,int((t0.f-b[1])/2)+20)
            if j1<=j0 or i1<=i0:continue
            a=np.array(M[i0:i1,j0:j1]).astype('f4')/10;a[a<100]=np.nan
            if not np.isfinite(a).any():continue
            o=np.full((hh,ww),np.nan,'f4');reproject(a,o,src_transform=t0*rasterio.Affine.translation(j0,i0),src_crs='EPSG:23032',dst_transform=t,dst_crs='EPSG:%d'%epsg,src_nodata=np.nan,dst_nodata=np.nan,resampling=Resampling.average);z[r:r+hh,c:c+ww]=o
    return z
def verbinden(z,b,res,name,bericht,ueber=UEBER):
    """b schließt an z an: dort, wo z fehlt, gilt b (um den mittleren Unterschied angeglichen), am Rand von z wird über `ueber` Meter gemischt. In Streifen gerechnet, damit der Speicher reicht"""
    import cv2
    da=np.isfinite(z);d=cv2.distanceTransform(da.astype('u1'),cv2.DIST_L2,5)*res;v=0.;D=[]      # Abstand zum Rand von z
    for r in range(1,z.shape[0]-1,3):
        k=np.flatnonzero((d[r]>0)&(d[r]<=400)&np.isfinite(b[r]));k=k[(k>0)&(k<z.shape[1]-1)]
        if len(k):
            s=np.hypot(b[r,k+1]-b[r,k-1],b[r+1,k]-b[r-1,k])/(2*res);D.append(np.stack([z[r,k]-b[r,k],s],1))
    if D:
        D=np.concatenate(D);fl=D[:,1]<.5;fl=fl if fl.sum()>1000 else np.isfinite(D[:,0]);v=float(np.median(D[fl,0]));q=np.abs(D[:,0]-v);bericht.append('%s: an der Grenze um %.2f m angeglichen, Unterschied danach in der Mitte %.1f m, 90 Prozent unter %.1f m'%(name,v,np.median(q),np.percentile(q,90)))
    for r in range(0,z.shape[0],500):
        s=slice(r,r+500);bb=b[s]+v;zz=z[s];g=np.clip(d[s]/ueber,0,1);g=g*g*(3-2*g);bi=np.isfinite(bb);m=bi&da[s]&(g<1);zz[m]=(g*zz+(1-g)*bb)[m];m=bi&~da[s];zz[m]=bb[m];z[s]=zz
    return z
def laden(nr,B,epsg,ziel,form,res):
    import daten as d,laender
    A=os.path.expanduser('~/mm_arbeit/%02d/'%nr);R=[]
    def roh(n,f):
        p=A+'roh_'+n+'.npy'
        if not os.path.exists(p):t=time.time();a=f();np.save(p,a);print('Höhen',n,round(float(np.isfinite(a).mean())*100,1),'% des Kastens,',round(time.time()-t),'s',flush=True)
        return np.load(p,mmap_mode='r')
    z=np.array(roh('hd',lambda:ign(HD%'MNT',epsg,ziel,form,res)))
    # Das Geländemodell schneidet freistehende Nadeln teils ab (Dent du Géant 40 m). Im steilen Gelände (ab 50 Grad) über der Baumgrenze gilt dort die Oberfläche (MNS), sonst nicht (Wald, Häuser)
    o=roh('hdo',lambda:ign(HD%'MNS',epsg,ziel,form,res,nur=(z>2500)));n_=0
    for r in range(0,form[0],500):
        s=slice(r,r+500);zz=z[s];oo=o[s];gy,gx=np.gradient(oo,res);m=(zz>2500)&(oo-zz>4)&(oo-zz<150)&(np.nan_to_num(np.hypot(gx,gy))>1.2);zz[m]=oo[m];z[s]=zz;n_+=int(m.sum())
    R.append('Nadeln aus der Oberfläche statt aus dem Geländemodell: %d Punkte'%n_);qu=np.where(np.isfinite(z),1,0).astype('u1')
    for n,nm,f in (('ch','swissALTI3D',lambda:laender.schweiz(B,epsg,ziel,form,res)),('vda','DTM Aostatal',lambda:aosta(epsg,ziel,form,res)),('rge','RGE ALTI',lambda:ign('ELEVATION.ELEVATIONGRIDCOVERAGE.HIGHRES',epsg,ziel,form,res))):
        if n=='rge' and not (np.isnan(z)&(np.load(A+'dom.npy')>0)).any():continue      # wird hier nicht gebraucht, die drei feinen Quellen decken alles
        b=roh(n,f);neu=~np.isfinite(z)&np.isfinite(b);qu[neu]={'ch':2,'vda':3,'rge':4}[n];z=verbinden(z,b,res,nm,R)
    if (np.isnan(z)&(np.load(A+'dom.npy')>0)).any():
        g=d.dem(*B,epsg,res,hma=False)[0];g=g[:form[0],:form[1]];g=np.pad(g,((0,form[0]-g.shape[0]),(0,form[1]-g.shape[1])),mode='edge') if g.shape!=tuple(form) else g;qu[~np.isfinite(z)]=5;z=verbinden(z,g,res,'Copernicus',R)
    dom=np.load(A+'dom.npy');an=[round(float((qu[dom==1]==k).mean())*100,1) for k in range(1,6)];R.append('Anteil im Stück in Prozent: LiDAR HD %s, swissALTI3D %s, Aostatal %s, RGE ALTI %s, Copernicus %s'%tuple(an));np.save(A+'quelle.npy',qu);json.dump(R,open(A+'hoehen_bericht.json','w'),ensure_ascii=False,indent=1);print('\n'.join(R),flush=True);return z
