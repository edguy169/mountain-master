"""Schmale Nadeln (Petit Grepon) als ein einziges Netz rundherum, aus einem Laserscan mit 1 m. In der Konfig unter waende: art nadel, schneide = Gipfelschneide [Breite, Länge] von der freien Seite bis dorthin,
wo die Nadel am Berg hängt, fein = Halbmesser des Ausschnitts in m, dazu netz_m, feld_m, faecher_grad. Braucht laserscan in der Konfig (quellen/usa_1m.py). Aus landschaft/g8_front_range/ übernommen."""
import math,numpy as np
from scipy import ndimage as ndi
def fein(s,W):
    """Hoehen aus dem Laserscan mit 1 m fuer eine schmale Nadel (Konfig der Wand: fein = Halbmesser in m um die Mitte der Fusslinie). Im Gitter von 4 m ist die Spitze des Petit Grepon nur zwei Punkte breit.
    Rueckgabe wie zbei, ausserhalb des Ausschnitts gilt das Gitter"""
    P=np.array([s.lokal(la,lo) for la,lo in W['fuss']]);R=int(W['fein']);cx,cy=np.round((P.min(0)+P.max(0))/2);xw=(cx/s.res+.5)*s.aff[0]+s.aff[2];yw=(cy/s.res+.5)*s.aff[4]+s.aff[5]
    from quellen import usa_1m
    A=usa_1m.fenster(s.K,round(xw)-R,round(yw)-R,round(xw)+R,round(yw)+R)
    x0=cx-R+(round(xw)-xw)+.5;y0=cy-R+(yw-round(yw))+.5
    def f(x,y):
        x=np.asarray(x,'f8');y=np.asarray(y,'f8');i=y-y0;j=x-x0;z=ndi.map_coordinates(A,[i,j],order=1,mode='constant',cval=np.nan);d=np.minimum(np.minimum(i,j),2*R-1-np.maximum(i,j));g=s.zbei(x,y);t=np.clip(d/12,0,1);return np.where(np.isfinite(z)&(d>0),np.nan_to_num(z)*t+g*(1-t),g)
    return f
def nadel(s,W,wi):
    """Schmale Nadel als ein einziges Netz rundherum (Konfig: art nadel, schneide = Gipfelschneide von der freien Seite bis dorthin, wo die Nadel mit dem Berg zusammenhaengt).
    Von der Schneide laufen Strahlen nach beiden Seiten und um das freie Ende herum. Je Strahl und Hoehe liegt der Punkt dort, wo der Fels (Laserscan, 1 m) zuletzt so hoch ist, bis zum tiefsten Punkt der Rinne davor.
    So gibt es weder Loecher noch abstehende Stuecke, wie sie einzelne Netze von vorn an so schmalem Fels haben"""
    P=np.array([s.lokal(la,lo) for la,lo in W['schneide']]);i_,j_=np.round(P[1][::-1]/s.res).astype(int)
    if not(0<=i_<s.ny and 0<=j_<s.nx) or s.aus[i_,j_]:return None      # steht in einer anderen Einheit
    ds=dh=float(W.get('netz_m',2.));zb=fein(s,dict(W,fuss=W['schneide']));seg=np.hypot(*np.diff(P,axis=0).T);cum=np.r_[0,np.cumsum(seg)];q=np.arange(0,cum[-1]+1e-6,ds);Q=np.stack([np.interp(q,cum,P[:,k]) for k in (0,1)],1)
    ax=ndi.uniform_filter1d(np.gradient(Q,axis=0),9,axis=0,mode='nearest');ax/=np.hypot(ax[:,0],ax[:,1])[:,None];li=np.stack([ax[:,1],-ax[:,0]],1);w0=np.arctan2(-li[0,1],-li[0,0]);n_=int(180/W.get('faecher_grad',4.))      # li: vom freien Ende aus gesehen links, y zeigt nach Sueden
    fw=[w0+np.pi*k/n_ for k in range(1,n_)];fm=[(math.cos(v),math.sin(v)) for v in fw]
    if fm[len(fm)//2][0]*ax[0,0]+fm[len(fm)//2][1]*ax[0,1]>0:fm=[(math.cos(v),math.sin(v)) for v in (w0-np.pi*k/n_ for k in range(1,n_))]
    O=np.r_[Q[::-1],np.repeat(Q[:1],len(fm),0),Q];E=np.r_[-li[::-1],np.array(fm),li];tt=np.arange(0,W.get('weit',90),.5);nu=len(O);X=O[:,0,None]+E[:,0,None]*tt;Y=O[:,1,None]+E[:,1,None]*tt;Z=zb(X,Y);ob=np.zeros(nu);un=np.zeros(nu);TT=[]
    for u in range(nu):
        z=Z[u];mn=np.minimum.accumulate(z);st=np.flatnonzero(z>mn+W.get('rinne_m',4.));e=int(st[0]) if len(st) else len(z);flach=np.flatnonzero((np.arange(len(z))>=16)&(z-np.r_[z[16:],np.full(16,z[-1])]<8*math.tan(math.radians(W.get('fuss_grad',45))))&(z<z.max()-W.get('fuss_tief',60)));e=min(e,int(flach[0])+1) if len(flach) else e;e=max(e,3)
        e=int(np.argmin(z[:e]))+1;h=np.maximum.accumulate(z[:e][::-1])[::-1];TT.append(h);ob[u]=h[0];un[u]=h[-1]
    un=ndi.grey_closing(un,15,mode='nearest');un=np.maximum(un,ndi.gaussian_filter1d(un,2.5,mode='nearest'))      # unterer Rand ohne Zipfel
    for _ in range(nu):      # der Fuß springt von Säule zu Säule höchstens so weit, sonst steht dort ein abgeschnittener Absatz
        m_=np.maximum(np.r_[un[1:],un[-1]],np.r_[un[0],un[:-1]])-W.get('fuss_sprung',1.5)*ds
        if not (m_>un).any():break
        un=np.maximum(un,m_)
    tief=W.get('schuerze_m',3.);h0=np.floor((un.min()-tief)/dh)*dh;nv=int(np.ceil((ob.max()-h0)/dh))+2;hh=h0+np.arange(nv)*dh;WX=np.full((nv,nu),np.nan,'f4');WY=WX.copy();WT=WX.copy()
    # Oben laufen beide Seiten auf der Schneide in denselben Punkten zusammen (auch eine Stufe hoeher, wenn die Saeule daneben hoeher ist), so ist die Spitze zu. Unten reicht das Netz als Schuerze gerade in den Boden
    kap=np.ceil(ob/dh-1e-6)*dh;kap=np.maximum(kap,ndi.grey_closing(kap,7,mode='nearest')-2*dh);kap=ndi.maximum_filter1d(kap,3,mode='nearest')      # enge Kerben hoechstens zwei Punkte tief, sonst zaehlen sie als Schlitze
    for u in range(nu):
        h=TT[u];sel=(hh>=un[u]-tief)&(hh<=np.maximum(kap[u],un[u]+dh)+.01);k=np.interp(-np.clip(hh[sel],un[u],h[0]),-(h-1e-4*np.arange(len(h))),tt[:len(h)]);k[hh[sel]>=h[0]-1e-3]=0.;WX[sel,u]=O[u,0]+E[u,0]*k;WY[sel,u]=O[u,1]+E[u,1]*k;WT[sel,u]=-k
    g=np.isfinite(WX);res=s.res
    for _ in range(14):
        ii=np.clip(np.floor(np.nan_to_num(WY)/res).astype(int),0,s.ny-2);jj=np.clip(np.floor(np.nan_to_num(WX)/res).astype(int),0,s.nx-2);q4=np.stack([s.z[ii,jj],s.z[ii+1,jj],s.z[ii,jj+1],s.z[ii+1,jj+1]])
        weg=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0)&((hh[:,None]<q4.min(0)-dh-2.9)|(hh[:,None]>q4.max(0)+dh+2.9));g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan
        if not weg.any():break
    fu=g.argmax(0).astype(float)
    for _ in range(nu):      # nach dem Randfilter noch einmal: der untere Rand springt nicht, sonst bleiben Schlitze
        m_=np.maximum(np.r_[fu[1:],fu[-1]],np.r_[fu[0],fu[:-1]])-W.get('fuss_sprung',1.5)*ds/dh
        if not (m_>fu).any():break
        fu=np.maximum(fu,m_)
    weg=g&(np.arange(nv)[:,None]<np.round(fu)[None,:]);g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan;un=np.maximum(un,h0+np.round(fu)*dh+tief-dh)
    cl,nc=ndi.label(g)
    if nc>1:gr=np.bincount(cl.ravel());gr[0]=0;weg=g&(cl!=gr.argmax());g&=~weg;WX[weg]=np.nan;WY[weg]=np.nan;WT[weg]=np.nan
    nor=-E;tan=np.stack([nor[:,1],-nor[:,0]],1)
    ss=np.arange(nu)*ds;w=s.wandfertig(W,wi,WX,WY,WT,g,hh,ss,0.,tan,nor);w['fuss_z']=un.astype('f4');w['achse']=O.astype('f4');w['mitte_u']=len(Q)+len(fm)//2;w['ende']=Q[-1].copy();return w
def unterbau(M):
    """Gelaende unter einer Nadel (nur Ausgabe, Felder und Werte bleiben): das Gitter von 4 m ist dafuer zu grob, seine schraegen Dreiecke schauten als Splitter neben dem Netz heraus. Unter dem Netz liegt es
    deshalb auf der Hoehe des Wandfusses, vor dem Fuss nie hoeher als der Fuss. Nur entlang der Schneide bleibt innen ein schmaler Ruecken knapp unter dem Netz (die Pruefung verlangt Gelaende an jedem Rand),
    und am hinteren Ende, wo die Nadel am Berg haengt, bleibt der Fels, wie er ist. Rueckgabe: Zeilen, Spalten, Hoehen im ganzen Raster"""
    import cv2
    from scipy.spatial import cKDTree
    z=M.z;neu=z.copy();res=M.res
    M.ansicht_frei=[]
    for w in M.W:
        if w['W'].get('art')!='nadel':continue
        g=w['g'];nu=g.shape[1];u=np.arange(nu);un=g.argmax(0);fx,fy=w['X'][un,u],w['Y'][un,u];fz=w['fuss_z'];q=np.zeros(z.shape,'u1');M.fuellen(q,w);q=q>0
        i0,i1=int(np.nanmin(w['Y'])/res)-4,int(np.nanmax(w['Y'])/res)+5;j0,j1=int(np.nanmin(w['X'])/res)-4,int(np.nanmax(w['X'])/res)+5;ii,jj=np.mgrid[i0:i1,j0:j1];xy=np.stack([jj.ravel()*res,ii.ravel()*res],1);d,k=cKDTree(np.stack([fx,fy],1)).query(xy);d=d.reshape(ii.shape);k=k.reshape(ii.shape)
        ka=cKDTree(w['achse']).query(xy)[1].reshape(ii.shape);am_ende=np.minimum(ka,nu-1-ka)*w['ds']<float(w['W'].get('ende_m',6.));M.ansicht_frei.append((i0+M.fen[0]-6,i1+M.fen[0]+6,j0+M.fen[2]-6,j1+M.fen[2]+6));inn=q[i0:i1,j0:j1]&~am_ende;vor=~q[i0:i1,j0:j1]&(d<1.3*res)&~am_ende;t=neu[i0:i1,j0:j1];t[inn]=np.minimum(t[inn],fz[k][inn]-.5);t[vor]=np.minimum(t[vor],fz[k][vor]+.4)
        for lauf in range(4):      # Rand des Netzes: wo das Gelaende in seiner Zelle zu tief laege, kommt die Ecke, die am weitesten im Fels liegt, bis knapp unter den Rand
            r=g&~ndi.binary_erosion(g,np.ones((3,3)),border_value=0);v,u_=np.nonzero(r);h=w['h0']+v*w['dh'];i=np.floor(w['Y'][v,u_]/res).astype(int);j=np.floor(w['X'][v,u_]/res).astype(int);A=np.stack([i,i+1,i,i+1]);B_=np.stack([j,j,j+1,j+1]);fehl=h-neu[A,B_].max(0)-w['dh']-2.7
            for n_ in np.flatnonzero(fehl>0):
                if h[n_]-neu[A[:,n_],B_[:,n_]].max()-w['dh']-2.7<=0:continue
                e=np.argmin(cKDTree(w['achse']).query(np.stack([B_[:,n_]*res,A[:,n_]*res],1))[0]);neu[A[e,n_],B_[e,n_]]=h[n_]-w['dh']-2.6
    # Maske 255: die Ansicht schiebt das Gelaende 16 m in den Berg und 9 m nach unten. An einer Schneide kaeme es auf der anderen Seite wieder heraus, dort gilt 160 (gehoert zum Netz, wird nicht verschoben)
    MB=M.maske_bild;ii,jj=np.nonzero(MB>200);gy,gx=np.gradient(ndi.gaussian_filter(z,1),res);l_=np.hypot(gx,gy)+1e-6;duenn=np.zeros(len(ii),bool)
    for w_ in (8.,12.,16.,20.):duenn|=M.zbei(jj*res+gx[ii,jj]/l_[ii,jj]*w_,ii*res+gy[ii,jj]/l_[ii,jj]*w_)<z[ii,jj]-4
    q=np.zeros(z.shape,'u1');q[ii[duenn],jj[duenn]]=1;q=cv2.dilate(q,np.ones((3,3),'u1'))>0
    for w in M.W:
        if w['W'].get('art')=='nadel':t=np.zeros(z.shape,'u1');M.fuellen(t,w);q|=cv2.dilate(t,np.ones((5,5),'u1'))>0
    q&=MB>200;MB[q]=160;print('Duenne Schneiden, Gelaende nicht verschoben:',int(q.sum()),'von',len(ii),'Punkten',flush=True)
    d=np.abs(neu-z)>.05;i,j=np.nonzero(d);i0,_,j0,_=M.fen;print('Gelaende unter Netzen abgesenkt:',len(i),'Punkte',flush=True);return i+i0,j+j0,neu[d].astype('f4')
