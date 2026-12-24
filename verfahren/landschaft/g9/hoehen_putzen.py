"""Himalaya: NASA HMA 8 m säubern und Lücken schließen: python3 hoehen_putzen.py NN
Das gemeinsame daten.dem() verwirft NASA-Höhen, die mehr als 250 m von Copernicus abweichen. An den Achttausendern liegt aber Copernicus falsch (Makalu dort 8.080 statt 8.485 m,
Lhotse Middle 7.936 statt 8.410 m), dadurch fehlten ganze Gipfel. Hier gilt die NASA überall, wo sie misst. Weg kommen nur Ausreißer, die nicht zu ihrer eigenen Umgebung passen.
Lücken: Copernicus, angehoben um den Unterschied am Rand der Lücke (glatt von allen Seiten hineingerechnet), so gibt es am Rand keine Stufe.
Danach werden Gipfel, denen noch Höhe fehlt, auf ihre echte Höhe gezogen (Grundriss und Grate bleiben, siehe gipfel())."""
import sys,os,json,cv2,numpy as np
from scipy import ndimage as ndi
from laden import konfig,arbeit
def nasa(A,B,form,ziel,epsg,kachel):
    import daten as d,rasterio
    from rasterio.warp import Resampling,transform_bounds
    from rasterio.windows import from_bounds,Window
    from rasterio.transform import Affine
    o=np.full(form,np.nan,'f4')
    for k in kachel:
        with rasterio.open(os.path.join(d.O,'HMA_DEM8m_MOS_20170716_tile-%d.tif'%k)) as s:
            m=.02;w=from_bounds(*transform_bounds('EPSG:4326',s.crs,B[1]-m,B[0]-m,B[3]+m,B[2]+m),s.transform).round_offsets().round_lengths().intersection(Window(0,0,s.width,s.height))
            h=d.auf(s.read(1,window=w),s.crs,s.window_transform(w),Affine(*ziel),epsg,form,s.nodata,Resampling.average)
        n=np.isnan(o);o[n]=h[n];del h
    return o
def fuellen(d,loch):
    """Unterschied zu Copernicus in die Lücken hinein: grob nach fein gemittelt (jede Lücke bekommt den Wert ihrer Ränder, nah zählt mehr). Die groben Stufen laufen auf einem Achtel der Auflösung"""
    d[loch]=0;g=(~loch).astype('f4');E=np.zeros(d.shape,'f4');W=np.full(d.shape,1e-12,'f4');k=8;ny,nx=d.shape
    for s in (1.5,4):
        E+=ndi.gaussian_filter(d,s)/s**2;W+=ndi.gaussian_filter(g,s)/s**2
    p=((0,-ny%k),(0,-nx%k));m=lambda a:np.pad(a,p).reshape((ny+p[0][1])//k,k,(nx+p[1][1])//k,k).mean((1,3),dtype='f4');dk,gk=m(d),m(g);del g
    for s in (10,30,90):
        for q,z_ in ((dk,E),(gk,W)):z_+=cv2.resize(ndi.gaussian_filter(q,s/k)/s**2,(q.shape[1]*k,q.shape[0]*k),interpolation=cv2.INTER_LINEAR)[:ny,:nx]
    E/=W;d[loch]=E[loch];return d
def glatt(K,A,G,z,loch):
    """Lücken, in denen auch Copernicus falsch liegt (luecke_glatt: Breite, Länge, Umkreis): die Fläche wird nur vom Rand her gespannt, so glatt wie möglich"""
    from pyproj import Transformer
    from scipy.sparse import coo_matrix
    from scipy.sparse.linalg import spsolve
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);a=G['ziel'];res=K['res']
    for la,lo,r in K.get('luecke_glatt',[]):
        X,Y=T.transform(lo,la);i,j,q=int((a[5]-Y)/res),int((X-a[2])/res),int(r/res);sl=(slice(i-q,i+q+1),slice(j-q,j+q+1));S=z[sl];m=ndi.binary_dilation(loch[sl],iterations=2);isl,_=ndi.label(~m);m|=(np.bincount(isl.ravel())<3000)[isl];m[[0,-1]]=False;m[:,[0,-1]]=False
        nr_=np.full(m.shape,-1);nr_[m]=np.arange(m.sum());ii,jj=np.nonzero(m);n=len(ii);R=[np.arange(n)];C=[np.arange(n)];V=[np.full(n,4.)];b=np.zeros(n)
        for di,dj in ((1,0),(-1,0),(0,1),(0,-1)):
            k=nr_[ii+di,jj+dj];o=k>=0;R.append(np.flatnonzero(o));C.append(k[o]);V.append(np.full(int(o.sum()),-1.));b[~o]+=S[ii[~o]+di,jj[~o]+dj]
        S[m]=spsolve(coo_matrix((np.concatenate(V),(np.concatenate(R),np.concatenate(C))),shape=(n,n)).tocsr(),b);print('Lücke glatt gespannt',n,'Punkte',flush=True)
def putzen(nr):
    """Alaska: es gilt das USGS (IfSAR 5 m). Radar irrt an steilen Flanken und Gipfeln (Mount Hayes 50 m zu tief), ArcticDEM irrt woanders (Moose's Tooth, Mount Deborah).
    Wo das USGS mehr als 25 m neben der Mitte aller drei Quellen liegt, zählt diese Mitte, bis 50 m gleitend. ArcticDEM und Copernicus werden vorher auf die Nullhöhe des USGS gehoben"""
    K=konfig(nr);A=arbeit(nr);u=np.load(A+'z_usgs.npy');a=np.load(A+'z_arktis.npy');c=np.load(A+'z_cop.npy');d=np.load(A+'dom.npy')
    for n_,q in (('ArcticDEM',a),('Copernicus',c)):
        v=float(np.nanmedian((u-q)[d>0][::7]));q+=v;print(n_,'angeglichen um %.1f m'%v,flush=True)
    a=np.where(np.isfinite(a),a,c);a=np.where(np.isfinite(a),a,u);c=np.where(np.isfinite(c),c,u);u=np.where(np.isfinite(u),u,c)
    m=np.maximum(np.minimum(u,a),np.minimum(np.maximum(u,a),c));w=np.clip((np.abs(u-m)-25)/25,0,1);w=cv2.GaussianBlur(cv2.dilate(w.astype('f4'),np.ones((3,3),'f4')),(0,0),1.5);
    if K.get('usgs_vorrang'):      # hier irren ArcticDEM und Copernicus gemeinsam (Türme der Ruth Gorge), das USGS trifft den Gipfel
        from pyproj import Transformer
        T=Transformer.from_crs(4326,K['epsg'],always_xy=True);gz=json.load(open(A+'gitter.json'))['ziel'];ii,jj=np.ogrid[:w.shape[0],:w.shape[1]]
        for la,lo,r in K['usgs_vorrang']:X,Y=T.transform(lo,la);D_=np.hypot(ii-(gz[5]-Y)/K['res'],jj-(X-gz[2])/K['res'])*K['res'];w*=np.clip((D_-r)/300,0,1).astype('f4')
    z=u+w*(m-u)
    s=np.abs(z-ndi.median_filter(z,5))>45;s&=ndi.uniform_filter(s.astype('f4'),5)<.2;z=np.where(s,ndi.median_filter(z,5),z);print('ersetzt im Stück %.2f %%, einzelne Spitzen %d'%(float((w[d==1]>.5).mean()*100),int((s&(d==1)).sum())),flush=True);np.save(A+'z_sauber.npy',z.astype('f4'));print('Höhen',float(z.min()),float(z.max()),flush=True)
def nachformen(nr):
    """Kämme aus der Konfig (grat_nachformen: Punkte mit Breite, Länge, Höhe und Neigung der Flanken) und Gipfel auf ihre echte Höhe. Es wird nur angehoben, nie abgetragen"""
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'gitter.json'));z=np.load(A+'z_sauber.npy');res=float(K['res']);a=G['ziel'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);ny,nx=z.shape
    def rc(la,lo):
        X,Y=T.transform(lo,la);return (a[5]-Y)/res-.5,(X-a[2])/res-.5
    for g in K.get('grat_nachformen',[]):
        P=[(*rc(p[0],p[1]),p[2]) for p in g['punkte']];t=np.tan(np.radians(g.get('flanke',60)));r0=int(min(p[0] for p in P))-40;r1=int(max(p[0] for p in P))+41;c0=int(min(p[1] for p in P))-40;c1=int(max(p[1] for p in P))+41
        ii,jj=np.mgrid[r0:r1,c0:c1].astype('f8');neu=np.full(ii.shape,-1e9)
        for (i0,j0,z0),(i1,j1,z1) in zip(P,P[1:]):
            l=(i1-i0)**2+(j1-j0)**2+1e-9;u=np.clip(((ii-i0)*(i1-i0)+(jj-j0)*(j1-j0))/l,0,1);d=np.hypot(ii-i0-u*(i1-i0),jj-j0-u*(j1-j0))*res;neu=np.maximum(neu,z0+(z1-z0)*u-d*t-np.maximum(0,d-60)*1.2)      # ab 60 m neben dem Kamm gilt wieder das gemessene Gelände
        S=z[r0:r1,c0:c1];m=neu>S;print('Kamm',g['name'],'angehoben',int(m.sum()),'Punkte, höchstens %.0f m'%float((neu-S)[m].max() if m.any() else 0),flush=True);S[m]=neu[m]
    for la,lo,r_,h_ in K.get('spitzen_kappe',[]):      # Nadeln, an denen das Radar über den Gipfel hinausschießt: die obersten 120 m werden auf die bekannte Höhe zusammengedrückt
        i,j=(int(round(q)) for q in rc(la,lo));r=int(r_/res);S=z[i-r:i+r+1,j-r:j+r+1];o=float(S.max())
        if o>h_:b=h_-120;m=S>b;S[m]=b+(S[m]-b)*120/(o-b);p_,q_=np.unravel_index(S.argmax(),S.shape);yy,xx=np.mgrid[:S.shape[0],:S.shape[1]];S[:]=np.maximum(S,h_-np.hypot(yy-p_,xx-q_)*res*1.6);print('Spitze gekappt von %.0f auf %.0f m'%(o,h_),flush=True)      # dazu mindestens so breit wie ein Kegel mit 58 Grad, sonst geht die Spitze im Wandnetz verloren
    for g in K['gipfel']:
        i,j=rc(g['lat'],g['lon']);i,j=int(round(i)),int(round(j));r=int(g.get('suche_m',300)/res);S=z[i-r:i+r+1,j-r:j+r+1]
        yy,xx=np.mgrid[-r:r+1,-r:r+1];w=S-np.where(np.hypot(yy,xx)>r,1e9,0);p,q=np.unravel_index(w.argmax(),w.shape);fehlt=g['z']-float(S[p,q])
        if fehlt>1:
            d=np.hypot(yy-(p-r),xx-(q-r))*res;S+=fehlt*np.maximum(0,1-d/max(40.,2.5*fehlt)).astype('f4')      # nur die Spitze, nach außen sanft auslaufend
        print('Gipfel %-16s fehlte %4.0f m, höchster Punkt %3.0f m neben der Koordinate'%(g['name'],fehlt,np.hypot(p-r,q-r)*res),flush=True)
    np.save(A+'z.npy',z.astype('f4'))
if __name__=='__main__':
    if 'nurform' not in sys.argv:putzen(sys.argv[1])
    nachformen(sys.argv[1])
