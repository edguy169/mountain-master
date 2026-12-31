"""Höhen säubern und Gipfel, Kämme und einfache Türme auf ihre echte Höhe bringen. Aufgerufen von formen.py.
putzen_nasa: Himalaya, die NASA gilt, wo sie misst, Lücken schließt Copernicus. An den Achttausendern liegt Copernicus falsch (Makalu dort 8.080 statt 8.485 m).
putzen_alaska: USGS, ArcticDEM und Copernicus, wo eine Quelle allein steht, zählt die Mitte der drei.
nachformen: grat_nachformen, tuerme ohne profil, spitzen_kappe und das Heben der Gipfel auf ihre Höhe. Grundriss und Grate bleiben."""
import sys,os,json,cv2,numpy as np
from scipy import ndimage as ndi
def eine(f,B,form,ziel,epsg):
    """eine NASA-Datei auf dem Gitter, nan wo sie nichts misst"""
    import daten as d,rasterio
    from rasterio.warp import Resampling,transform_bounds
    from rasterio.windows import from_bounds,Window
    from rasterio.transform import Affine
    with rasterio.open(f) as s:
        m=.02;w=from_bounds(*transform_bounds('EPSG:4326',s.crs,B[1]-m,B[0]-m,B[3]+m,B[2]+m),s.transform).round_offsets().round_lengths()
        try:w=w.intersection(Window(0,0,s.width,s.height))
        except rasterio.errors.WindowError:return np.full(form,np.nan,'f4')
        return d.auf(s.read(1,window=w).astype('f4'),s.crs,s.window_transform(w),Affine(*ziel),epsg,form,s.nodata,Resampling.average)
def nasa(A,B,form,ziel,epsg,kachel):
    import daten as d
    o=np.full(form,np.nan,'f4')
    for k in kachel:
        h=eine(os.path.join(d.O,'HMA_DEM8m_MOS_20170716_tile-%d.tif'%k),B,form,ziel,epsg);n=np.isnan(o);o[n]=h[n];del h
    return o
def fuellen(d,loch):
    """Unterschied zu Copernicus in die Lücken hinein: grob nach fein gemittelt (jede Lücke bekommt den Wert ihrer Ränder, nah zählt mehr). Die groben Stufen laufen auf einem Achtel der Auflösung"""
    d[loch]=0;g=(~loch).astype('f4');E=np.zeros(d.shape,'f4');W=np.full(d.shape,1e-12,'f4');k=8;ny,nx=d.shape
    for s in (1.5,4):
        E+=ndi.gaussian_filter(d,s)/s**2;W+=ndi.gaussian_filter(g,s)/s**2
    p=((0,-ny%k),(0,-nx%k));m=lambda a:np.pad(a,p).reshape((ny+p[0][1])//k,k,(nx+p[1][1])//k,k).mean((1,3),dtype='f4');dk,gk=m(d),m(g);del g
    for s in (10,30,90):
        for q,z_ in ((dk,E),(gk,W)):z_+=cv2.resize(ndi.gaussian_filter(q,s/k)/s**2,(q.shape[1]*k,q.shape[0]*k),interpolation=cv2.INTER_LINEAR)[:ny,:nx]
    E/=W;E*=np.exp(-(ndi.distance_transform_edt(loch).astype('f4')/150)**2);d[loch]=E[loch];return d      # weit weg von jeder Messung (über 1,5 km) klingt die Angleichung aus, sonst bricht sie bei 3,6 km als gerade Stufe ab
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
def ersatz(K,A,G,c):
    """ersatz in der Konfig (Breite, Länge, Umkreis in m, Glättung in m): Stellen, an denen Copernicus selbst nur eine Lücke überspannt (Seti-Schlucht). Dort gilt ASTER GDEM 3 (NASA), am Rand weich übergeblendet"""
    if not K.get('ersatz'):return c
    import daten as d,rasterio
    if not os.path.exists(d.KEY):print('Ersatz durch ASTER braucht den Schlüssel der NASA, es bleibt Copernicus',flush=True);return c
    from rasterio.merge import merge
    from rasterio.transform import Affine
    from rasterio.warp import Resampling
    from pyproj import Transformer
    B=G['B'];form=c.shape;b='https://data.lpdaac.earthdatacloud.nasa.gov/lp-prod-protected/ASTGTM.003/';fs=[]
    for la in range(int(B[0]),int(B[2])+1):
        for lo in range(int(B[1]),int(B[3])+1):n='ASTGTMV003_N%02dE%03d_dem.tif'%(la,lo);fs.append(rasterio.open(d.holen(b+n,n,['-H','@'+d.KEY,'-c',d.O+'/ck_b','-b',d.O+'/ck_b'])))
    m,t=merge(fs,bounds=(B[1]-.02,B[0]-.02,B[3]+.02,B[2]+.02));s_=d.auf(m[0].astype('f4'),'EPSG:4326',t,Affine(*G['ziel']),K['epsg'],form,None,Resampling.cubic);T=Transformer.from_crs(4326,K['epsg'],always_xy=True);a=G['ziel'];res=K['res'];c=c.copy()
    for la,lo,r,gl in K['ersatz']:
        X,Y=T.transform(lo,la);i,j,q=int((a[5]-Y)/res),int((X-a[2])/res),int(r/res);sl=(slice(max(i-q,0),i+q+1),slice(max(j-q,0),j+q+1));ii,jj=np.mgrid[sl];w=np.clip((q-np.hypot(ii-i,jj-j))/max(q*.2,1),0,1).astype('f4');n=ndi.gaussian_filter(s_[sl],gl/res) if gl else s_[sl];c[sl]=c[sl]*(1-w)+n*w;print('Ersatz durch ASTER',la,lo,'Unterschied zu Copernicus höchstens %.0f m'%float(np.abs((n-np.load(A+'z_cop.npy',mmap_mode='r')[sl])*w).max()),flush=True)
    return c
def putzen_nasa(K,A,G,z):
    """Die NASA gilt überall, wo sie misst. Weg kommen nur Ausreißer, die nicht zu ihrer eigenen Umgebung passen. Lücken: Copernicus, angehoben um den Unterschied am Rand der Lücke"""
    import daten as d
    c=np.load(A+'z_cop.npy');form=tuple(G['form']);res=K['res'];ka=[k for k in K.get('hma_kacheln',[]) if os.path.exists(os.path.join(d.O,'HMA_DEM8m_MOS_20170716_tile-%d.tif'%k))]
    if not ka:print('Keine Kacheln der NASA da (hma_kacheln in der Konfig und Schlüssel), es bleibt Copernicus',flush=True);return z
    c=ersatz(K,A,G,c);h=nasa(A,G['B'],form,G['ziel'],K['epsg'],ka)
    ok=np.isfinite(h);t_=(slice(None,None,4),)*2;flach=ok[t_]&(np.hypot(*np.gradient(c[t_],res*4))<.36);v=float(np.median((c-h)[t_][flach]));h+=v;print('NASA angehoben um %.1f m (gemessen im flachen Gelände)'%v,'deckt %.1f %%'%(ok.mean()*100),flush=True)
    f=np.where(ok,h,c)
    grob=(np.abs(f-ndi.median_filter(f,9))>K.get('ausreisser_m',70))&ok      # einzelne falsche Stellen im Stereobild
    grob=(ndi.binary_dilation(grob,iterations=2)|(np.abs(f-ndi.median_filter(f,5))>K.get('ausreisser_klein_m',30)))&ok;h[grob]=np.nan;loch=~np.isfinite(h);loch=cv2.morphologyEx(loch.astype('u1'),cv2.MORPH_CLOSE,np.ones((9,9),'u1'))>0;loch|=cv2.morphologyEx((~loch).astype('u1'),cv2.MORPH_OPEN,np.ones((5,5),'u1'))==0;isl,_=ndi.label(~loch);loch|=(np.bincount(isl.ravel())<400)[isl];del isl;h[loch]=np.nan      # kleine Inseln zwischen Lücken sind nicht verlässlich
    dom=np.load(A+'dom.npy') if os.path.exists(A+'dom.npy') else np.ones(form,'u1')
    print('Ausreißer %d Punkte, Lücken im Stück %.2f %%'%(int((grob&(dom==1)).sum()),(loch&(dom==1)).sum()/(dom==1).sum()*100),flush=True)
    del f,grob;d=fuellen(h-c,loch);z=c+d;del c,d,h;glatt(K,A,G,z,loch);np.save(A+'loch.npy',loch);return z
def putzen_alaska(K,A,G,z):
    """Alaska: es gilt das USGS (IfSAR 5 m). Radar irrt an steilen Flanken und Gipfeln (Mount Hayes 50 m zu tief), ArcticDEM irrt woanders (Moose's Tooth, Mount Deborah).
    Wo das USGS mehr als 25 m neben der Mitte aller drei Quellen liegt, zählt diese Mitte, bis 50 m gleitend. ArcticDEM und Copernicus werden vorher auf die Nullhöhe des USGS gehoben"""
    u=np.load(A+'z_usgs.npy');a=np.load(A+'z_arktis.npy');c=np.load(A+'z_cop.npy');d=np.load(A+'dom.npy') if os.path.exists(A+'dom.npy') else np.ones(u.shape,'u1')
    for n_,q in (('ArcticDEM',a),('Copernicus',c)):
        v=float(np.nanmedian((u-q)[d>0][::7]));q+=v;print(n_,'angeglichen um %.1f m'%v,flush=True)
    a=np.where(np.isfinite(a),a,c);a=np.where(np.isfinite(a),a,u);c=np.where(np.isfinite(c),c,u);u=np.where(np.isfinite(u),u,c)
    m=np.maximum(np.minimum(u,a),np.minimum(np.maximum(u,a),c));w=np.clip((np.abs(u-m)-25)/25,0,1);w=cv2.GaussianBlur(cv2.dilate(w.astype('f4'),np.ones((3,3),'f4')),(0,0),1.5);
    if K.get('usgs_vorrang'):      # hier irren ArcticDEM und Copernicus gemeinsam (Türme der Ruth Gorge), das USGS trifft den Gipfel
        from pyproj import Transformer
        T=Transformer.from_crs(4326,K['epsg'],always_xy=True);gz=G['ziel'];ii,jj=np.ogrid[:w.shape[0],:w.shape[1]]
        for la,lo,r in K['usgs_vorrang']:X,Y=T.transform(lo,la);D_=np.hypot(ii-(gz[5]-Y)/K['res'],jj-(X-gz[2])/K['res'])*K['res'];w*=np.clip((D_-r)/300,0,1).astype('f4')
    z=u+w*(m-u)
    s=np.abs(z-ndi.median_filter(z,5))>45;s&=ndi.uniform_filter(s.astype('f4'),5)<.2;z=np.where(s,ndi.median_filter(z,5),z);print('ersetzt im Stück %.2f %%, einzelne Spitzen %d'%(float((w[d==1]>.5).mean()*100),int((s&(d==1)).sum())),flush=True);return z.astype('f4')
def nachformen(K,G,z,heben=True):
    """Kämme aus der Konfig (grat_nachformen: Punkte mit Breite, Länge, Höhe und Neigung der Flanken) und Gipfel auf ihre echte Höhe. Es wird nur angehoben, nie abgetragen"""
    from pyproj import Transformer
    res=float(K['res']);a=G['ziel'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);ny,nx=z.shape
    def rc(la,lo):
        X,Y=T.transform(lo,la);return (a[5]-Y)/res-.5,(X-a[2])/res-.5
    for g in K.get('grat_nachformen',[]):
        P=[(*rc(p[0],p[1]),p[2]) for p in g['punkte']];t=np.tan(np.radians(g.get('flanke',60)));r0=int(min(p[0] for p in P))-40;r1=int(max(p[0] for p in P))+41;c0=int(min(p[1] for p in P))-40;c1=int(max(p[1] for p in P))+41
        if r0<0 or c0<0 or r1>ny or c1>nx:continue      # außerhalb (Probe)
        ii,jj=np.mgrid[r0:r1,c0:c1].astype('f8');neu=np.full(ii.shape,-1e9)
        ru=g.get('rau',0);n_=ndi.gaussian_filter(np.random.default_rng(int(P[0][2])).normal(size=ii.shape),(2.5,2.5))+2*ndi.gaussian_filter(np.random.default_rng(int(P[-1][2])).normal(size=ii.shape),(6,6));n_=1+ru*np.clip(n_/n_.std(),-2,2)      # rau: Rippen und Rinnen statt glatter Dachflächen, fester Startwert
        for (i0,j0,z0),(i1,j1,z1) in zip(P,P[1:]):
            l=(i1-i0)**2+(j1-j0)**2+1e-9;u=np.clip(((ii-i0)*(i1-i0)+(jj-j0)*(j1-j0))/l,0,1);d=np.hypot(ii-i0-u*(i1-i0),jj-j0-u*(j1-j0))*res;neu=np.maximum(neu,z0+(z1-z0)*u-(d*t+np.maximum(0,d-60)*1.2)*n_)      # ab 60 m neben dem Kamm gilt wieder das gemessene Gelände
        S=z[r0:r1,c0:c1];m=neu>S;print('Kamm',g['name'],'angehoben',int(m.sum()),'Punkte, höchstens %.0f m'%float((neu-S)[m].max() if m.any() else 0),flush=True);S[m]=neu[m]
    for g in [q for q in K.get('tuerme',[]) if 'profil' not in q]:      # freistehende Felstürme, die in groben Höhen fehlen: Name, Breite, Länge, Höhe, Neigung der Wände, Länge und Richtung des Gipfelgrats. Der Umriss ist geschätzt und leicht unregelmäßig (Pfeiler), Fuß und Umgebung bleiben gemessen
        i0,j0=rc(g['lat'],g['lon']);r=int(g.get('umkreis_m',450)/res);a0,b0=int(round(i0))-r,int(round(j0))-r
        if min(a0,b0)<0 or a0+2*r>=ny or b0+2*r>=nx:continue
        ii,jj=np.mgrid[a0:a0+2*r+1,b0:b0+2*r+1].astype('f8');w=np.radians(g.get('grat_grad',45));ex,ey=np.sin(w),-np.cos(w);u=np.clip((jj-j0)*ex+(ii-i0)*ey,-g.get('grat_m',60)/2/res,g.get('grat_m',60)/2/res);dx,dy=jj-j0-u*ex,ii-i0-u*ey;d=np.maximum(np.hypot(dx,dy)*res-8,0);t=np.arctan2(dy,dx);ph=(g['lat']*1e4)%6.28
        neu=g['z']-np.abs(u)*res*.12-d*np.tan(np.radians(g.get('flanke',78)))/(1+.16*np.sin(3*t+ph)+.10*np.sin(7*t+2*ph));S=z[a0:a0+2*r+1,b0:b0+2*r+1];m=neu>S;print('Turm',g['name'],'angehoben',int(m.sum()),'Punkte, höchstens %.0f m'%float((neu-S)[m].max() if m.any() else 0),flush=True);S[m]=neu[m]
    for la,lo,r_,h_ in K.get('spitzen_kappe',[]):      # Nadeln, an denen das Radar über den Gipfel hinausschießt: die obersten 120 m werden auf die bekannte Höhe zusammengedrückt. Zum Rand des Kreises läuft das weich aus, bei breiten Gipfeln den Radius groß wählen (600 bis 1000 m), sonst bleibt eine Stufe
        i,j=(int(round(q)) for q in rc(la,lo));r=int(r_/res)
        if min(i,j)<r or i+r>=ny or j+r>=nx:continue
        S=z[i-r:i+r+1,j-r:j+r+1];o=float(S.max())
        if o>h_:b=h_-120;p_,q_=np.unravel_index(S.argmax(),S.shape);yy,xx=np.mgrid[:S.shape[0],:S.shape[1]];w_=np.clip((r-np.hypot(yy-r,xx-r))/max(1.,.6*r),0,1);w_=w_*w_*(3-2*w_);neu=np.where(S>b,b+(S-b)*120/(o-b),S);S[:]=np.minimum(S+w_*(neu-S),np.maximum(h_,neu));S[:]=np.maximum(S,h_-np.hypot(yy-p_,xx-q_)*res*1.6);print('Spitze gekappt von %.0f auf %.0f m'%(o,h_),flush=True)      # dazu mindestens so breit wie ein Kegel mit 58 Grad, sonst geht die Spitze im Wandnetz verloren
    for g in (K['gipfel']+K.get('gipfel_dazu',[]) if heben else []):
        i,j=rc(g['lat'],g['lon']);i,j=int(round(i)),int(round(j));r=min(int(g.get('suche_m',300)/res),i,j,ny-1-i,nx-1-j)
        if r<3 or not g.get('z'):continue
        S=z[i-r:i+r+1,j-r:j+r+1]
        yy,xx=np.mgrid[-r:r+1,-r:r+1];w=S-np.where(np.hypot(yy,xx)>r,1e9,0);p,q=np.unravel_index(w.argmax(),w.shape);fehlt=g['z']-float(S[p,q])
        if fehlt>1:
            pi,pj=i-r+p,j-r+q;rw=int(max(40.,2.5*fehlt)/res)+2;ii,jj=np.mgrid[max(pi-rw,0):min(pi+rw+1,ny),max(pj-rw,0):min(pj+rw+1,nx)];d=np.hypot(ii-pi,jj-pj)*res;z[ii[0,0]:ii[-1,0]+1,jj[0,0]:jj[0,-1]+1]+=fehlt*np.maximum(0,1-d/max(40.,2.5*fehlt)).astype('f4')      # nur die Spitze, nach außen sanft auslaufend, auch über das Suchfenster hinaus
        if fehlt>100:print('ACHTUNG, %s ist um %d m angehoben. So viel fehlt selten, meist liegt die Koordinate am falschen Gipfel (lagen.py KARTE gipfel)'%(g['name'],fehlt),flush=True)
        print('Gipfel %-16s fehlte %4.0f m, höchster Punkt %3.0f m neben der Koordinate'%(g['name'],fehlt,np.hypot(p-r,q-r)*res),flush=True)
    return z
