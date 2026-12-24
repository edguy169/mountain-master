"""Höhen aus mehreren Landesquellen für ein Stück, das über eine Grenze geht (G5). Reihenfolge in der Konfig unter hoehen_quellen, die erste gilt zuerst.
Wo die nächste Quelle anfängt, wird sie an der Grenze an die vorige angeglichen, der Unterschied läuft über rund 150 m aus. So entsteht dort keine Stufe.
Quellen: schweiz (swissALTI3D 2 m), lombardei (DTM 5x5 der Regione Lombardia), suedtirol (DTM 2,5 m), trentino (LiDAR der Provinz Trient, 1 und 2 m), tinitaly (10 m).
Schreibt z.npy (über laden.py) und quelle.npy (je Punkt die Nummer der Quelle)."""
import os,re,math,json,numpy as np,rasterio
from scipy import ndimage as ndi
from rasterio.warp import transform_bounds,Resampling
DOM=None
def lombardei(B,epsg,ziel,form,res):
    import laender as l,daten as d
    q=5.;b=transform_bounds('EPSG:%d'%epsg,'EPSG:32632',ziel.c,ziel.f-form[0]*res,ziel.c+form[1]*res,ziel.f,densify_pts=21);x0,y1=math.floor(b[0]/100)*100+1.8694,math.ceil(b[3]/100)*100+1.2481;f=(int((y1-b[1])//q)+2,int((b[2]-x0)//q)+2);t=rasterio.transform.from_origin(x0,y1,q,q)      # genau auf den Punkten des Originals, sonst wird zweimal gemittelt
    a=l._dienst(l._esri('https://www.cartografia.servizirl.it/arcgis2/rest/services/BaseMap/DTM5_RL_img/ImageServer')(32632),f,t,q,1500,lambda a:(a<10)|(a>4900))
    return d.auf(a,'EPSG:32632',t,ziel,epsg,form,np.nan,Resampling.bilinear)
def suedtirol(B,epsg,ziel,form,res):
    """Kachel für Kachel mit 20 m Überlappung gleich auf das Gitter der Karte, sechs zugleich (der Dienst braucht 10 s je Kachel)"""
    import laender as l
    from concurrent.futures import ThreadPoolExecutor
    z=l._leer(form);n=600
    def eins(p):
        r,c=p;i0,i1,j0,j1=max(r-4,0),min(r+n+4,form[0]),max(c-4,0),min(c+n+4,form[1])
        if DOM is not None and not DOM[max(r-20,0):r+n+20,max(c-20,0):c+n+20].any():return
        b=transform_bounds('EPSG:%d'%epsg,'EPSG:25832',ziel.c+j0*res,ziel.f-i1*res,ziel.c+j1*res,ziel.f-i0*res,densify_pts=5)
        x=l._hol('https://geoservices9.civis.bz.it/geoserver/ows?service=WCS&version=2.0.1&request=GetCoverage&coverageId=p_bz-Elevation__DigitalTerrainModel-2.5m&subset=E(%.2f,%.2f)&subset=N(%.2f,%.2f)&format=image/tiff'%(b[0],b[2],b[1],b[3]))
        if x is None or 'tif' not in x.headers.get('content-type',''):return
        y=np.full((i1-i0,j1-j0),np.nan,'f4');l._rein(y,x.content,ziel*rasterio.Affine.translation(j0,i0),epsg,res);y[y<10]=np.nan;t=z[i0:i1,j0:j1];m=np.isnan(t)&np.isfinite(y);t[m]=y[m]
    with ThreadPoolExecutor(6) as p:list(p.map(eins,[(r,c) for r in range(0,form[0],n) for c in range(0,form[1],n)]))
    return z
def trentino(B,epsg,ziel,form,res):
    """LiDAR der Provinz Trient: 1 m in den Tälern und wo es sonst da ist, 2 m im Hochgebirge, zusammen lückenlos"""
    z=None
    for q in (1,2):z=_trentino(q,z,B,epsg,ziel,form,res)
    return z
def _trentino(q,z,B,epsg,ziel,form,res):
    """Kacheln im UTM-Netz 32. Lage steht nur in den Dateien, ein Koordinatensystem fehlt dort: einmal alle Köpfe lesen und aufheben, dann Kachel für Kachel auf 5 m mitteln"""
    import laender as l,daten as d
    from concurrent.futures import ThreadPoolExecutor
    from rasterio.io import MemoryFile
    U='https://siatservices.provincia.tn.it/idt/raster/lidar_2009_pat_dtm_%dmX%dm/'%(q,q);p=os.path.join(d.O,'trentino_%dm.json'%q)
    if not os.path.exists(p):
        n=sorted(set(re.findall(r'href="(dtm\d+_wor\.tif)"',l._hol(U).text)))
        def kopf(x):
            for _ in range(4):
                try:
                    with rasterio.open('/vsicurl/'+U+x) as s:return [x,list(s.bounds),s.res[0],s.nodata]
                except rasterio.errors.RasterioIOError:pass
            return None
        with ThreadPoolExecutor(12) as e:o=[k for k in e.map(kopf,n) if k]
        json.dump(o,open(p,'w'));print('Trentino Kacheln',len(n),'gelesen',len(o),o[:1],flush=True)
    c=transform_bounds('EPSG:%d'%epsg,'EPSG:25832',ziel.c,ziel.f-form[0]*res,ziel.c+form[1]*res,ziel.f,densify_pts=21)
    L=[x for x,b,_,_ in json.load(open(p)) if b[0]<c[2] and b[2]>c[0] and b[1]<c[3] and b[3]>c[1]];print('Trentino',q,'m:',len(L),'Kacheln',flush=True);z=l._leer(form) if z is None else z
    def eins(x):
        r=l._hol(U+x)
        if r is None:print('fehlt',x,flush=True);return
        with MemoryFile(r.content) as m,m.open() as s:
            a=s.read(1).astype('f4');a[(a==s.nodata)|(a<10)|(a>4900)]=np.nan;t=s.transform
        x0,x1=t.c,t.c+a.shape[1]*t.a;y1,y0=t.f,t.f-a.shape[0]*t.a;c0,c1=max(0,int((x0-ziel.c)/res)-2),min(form[1],int((x1-ziel.c)/res)+3);r0,r1=max(0,int((ziel.f-y1)/res)-2),min(form[0],int((ziel.f-y0)/res)+3)
        if c1<=c0 or r1<=r0:return      # Kacheln überlappen 20 m, der äußerste Rand zählt nicht (angeschnittene Punkte gäben eine feine Stufe)
        b=d.auf(a,'EPSG:25832',t,ziel*rasterio.Affine.translation(c0,r0),epsg,(r1-r0,c1-c0),np.nan,Resampling.average);xm=ziel.c+(np.arange(c0,c1)+.5)*res;ym=ziel.f-(np.arange(r0,r1)+.5)*res;b[:,(xm<x0+res)|(xm>x1-res)]=np.nan;b[(ym<y0+res)|(ym>y1-res)]=np.nan;f=z[r0:r1,c0:c1];k=np.isnan(f)&np.isfinite(b);f[k]=b[k]
    with ThreadPoolExecutor(4) as e:list(e.map(eins,L))
    return z
def tinitaly(B,epsg,ziel,form,res):
    import laender as l;return l.italien(B,epsg,ziel,form,res)
def zusammen(z,a,res,weit=150.):
    """a an z angleichen, wo z aufhört: Unterschied an der Grenze, längs der Grenze geglättet, nach innen auslaufend"""
    leer=np.isnan(z);a=np.asarray(a);da=np.isfinite(a);beide=~leer&da
    if not beide.any():z[leer]=a[leer];return z,{}
    st=dict(gemeinsam=int(beide.sum()),mittel=round(float(np.median((z-a)[beide])),2),p5=round(float(np.percentile((z-a)[beide],5)),1),p95=round(float(np.percentile((z-a)[beide],95)),1));neu=leer&da
    if neu.any():
        k=4;h,w=z.shape;d=np.where(beide,z-a,0)[:h//k*k,:w//k*k].reshape(h//k,k,w//k,k).sum((1,3));n=beide[:h//k*k,:w//k*k].reshape(h//k,k,w//k,k).sum((1,3)).astype('f4')
        s=40/res/k;D=ndi.gaussian_filter(d,s);N=ndi.gaussian_filter(n,s);u=np.where(N>1e-3,D/np.maximum(N,1e-3),0).astype('f4')
        dist,ix=ndi.distance_transform_edt(n<=0,return_indices=True);u=ndi.gaussian_filter(u[ix[0],ix[1]],1)*np.exp(-dist*k*res/weit)
        # direkt an der Kante zählt der genaue Unterschied des nächsten gemeinsamen Punkts, nach 30 m der geglättete. Streifen für Streifen, sonst reicht der Speicher nicht
        rd=int(80/res);alt=z.copy()
        for r0 in range(0,h,1000):
            a0,a1=max(r0-rd,0),min(r0+1000+rd,h);sl=slice(a0,a1);n_=neu[sl].copy();n_[:r0-a0]=False;n_[min(r0+1000,h)-a0:]=False;i,j=np.nonzero(n_)
            if not len(i):continue
            v=ndi.map_coordinates(u,[(i+a0+.5)/k-.5,(j+.5)/k-.5],order=1,mode='nearest');b_=beide[sl]
            if b_.any():
                dn,jx=ndi.distance_transform_edt(~b_,return_indices=True);g=np.exp(-dn[i,j]*res/12.);nah=g>1e-3;ii,jj=jx[0][i,j],jx[1][i,j];un=np.where(nah,alt[sl][ii,jj]-a[sl][ii,jj],0);v=np.where(nah,v*(1-g)+un*g,v)
            z[a0+i,j]=a[sl][i,j]+v
    return z,st
def loecher(z,tief=15.):
    """Fehler in den Rohdaten: einzelne Punkte, die mehr als 15 m tiefer liegen als alles 25 bis 32 m ringsum (in der Lombardei fünf Stellen, die tiefste 250 m). Sie werden aus der Umgebung gefüllt"""
    import cv2
    yy,xx=np.indices((13,13))-6;r=np.hypot(yy,xx);k=((r>=5)&(r<=6.5)).astype('u1');m=z<cv2.erode(z,k)-tief;lab,n=ndi.label(m,np.ones((3,3)));zahl=0
    for s in ndi.find_objects(lab):
        i0,i1,j0,j1=max(s[0].start-9,0),min(s[0].stop+9,z.shape[0]),max(s[1].start-9,0),min(s[1].stop+9,z.shape[1]);t=z[i0:i1,j0:j1].copy();u=ndi.binary_dilation(m[i0:i1,j0:j1],iterations=4);t[u]=t[~u].mean()
        for _ in range(600):t[u]=((np.roll(t,1,0)+np.roll(t,-1,0)+np.roll(t,1,1)+np.roll(t,-1,1))/4)[u]
        z[i0:i1,j0:j1]=t;zahl+=1
    print('Löcher in den Rohdaten gefüllt',zahl,flush=True);return z
def laden(nr,K,B,ziel,form,res):
    from laden import arbeit
    global DOM
    A=arbeit(nr);z=None;q=np.zeros(form,'u1');DOM=np.load(A+'dom.npy',mmap_mode='r') if os.path.exists(A+'dom.npy') else None
    for n,name in enumerate(K['hoehen_quellen'],1):
        f=A+'z_%s.npy'%name
        if not os.path.exists(f):
            if name=='schweiz':import laender;a=laender.schweiz(B,K['epsg'],ziel,form,res)
            else:a=globals()[name](B,K['epsg'],ziel,form,res)
            np.save(f,a.astype('f4'))
        a=np.load(f,mmap_mode='r');print(name,'deckt %.1f %%'%(np.isfinite(a).mean()*100),'höchster',float(np.nanmax(a)) if np.isfinite(a).any() else None,flush=True)
        if z is None:z=np.full(form,np.nan,'f4')
        neu=np.isnan(z)&np.isfinite(a);z,st=zusammen(z,a,res);q[neu]=n;print('   an die vorige Quelle angeglichen',st,flush=True)
    np.save(A+'quelle.npy',q);return loecher(z)
