"""Wasserflächen einer Karte als Raster (wasser.npy im Arbeitsordner), aus zwei Quellen:
- OpenStreetMap. Geschlossene Umrisse gelten direkt. Ein großer See besteht dort aus vielen offenen Uferstücken. Früher wurde jedes Stück für sich gefüllt, das gab Dreiecke aus Wasser auf dem Land und Land im See.
  Jetzt werden die Stücke zu Ringen verbunden, was offen bleibt, ist nur ein Hinweis auf ein Ufer.
- Höhen. Seen, Fjorde und das Meer sind darin völlig eben. Eine ebene Fläche ab 2 ha gilt als Wasser, wenn ein Ufer aus OpenStreetMap daran liegt, wenn sie auf Meereshöhe liegt oder ab 10 ha auch sonst (außer in Wüsten). Eis zählt nie dazu.
Schalter wasser_eben: false schaltet den zweiten Teil ab."""
import os,json,numpy as np
from scipy import ndimage as ndi
def ringe(L):
    """offene Uferstücke an ihren Enden zu geschlossenen Ringen verbinden"""
    S=[[tuple(p) for p in l] for l in L];o=[];S.sort(key=len,reverse=True)
    while S:
        a=S.pop(0)
        while a[0]!=a[-1]:
            k=next((i for i,b in enumerate(S) if a[-1] in (b[0],b[-1])),None)
            if k is None:break
            b=S.pop(k);a=a+(b[1:] if b[0]==a[-1] else b[::-1][1:])
        if a[0]==a[-1] and len(a)>3:o.append(a)
    return o
def rechnen(K,A):
    import cv2
    from pyproj import Transformer
    G=json.load(open(A+'gitter.json'));res=float(K['res']);x0,y1=G['ziel'][2],G['ziel'][5];z=np.load(A+'z.npy',mmap_mode='r');T=Transformer.from_crs(4326,K['epsg'],always_xy=True);o=json.load(open(A+'osm.json'))
    pl=lambda l:np.array([[(X-x0)/res-.5,(y1-Y)/res-.5] for X,Y in (T.transform(lo,la) for la,lo in l)]).round().clip(-30000,30000).astype(np.int32).reshape(-1,1,2);W=np.zeros(z.shape,'u1');L=o.get('wasser_flaechen',[]);zu=[l for l in L if len(l)>3 and l[0]==l[-1]];auf=[l for l in L if l[0]!=l[-1]];R=ringe(auf)
    for l in zu+R:cv2.fillPoly(W,[pl(l)],1)
    n0=float(W.sum())*res*res/1e6;n1=0.
    if K.get('wasser_eben',True) and not K.get('felsen'):
        ufer=np.zeros(z.shape,'u1')
        for l in L:cv2.polylines(ufer,[pl(l)],l[0]==l[-1],1,max(1,int(60/res)))
        ufer|=W;zz=np.asarray(z,'f4');gy,gx=np.gradient(zz,res);e=np.hypot(gx,gy)<.004;del gx,gy
        if os.path.exists(A+'eis.npy'):e&=~np.load(A+'eis.npy',mmap_mode='r').astype(bool)
        lab,n=ndi.label(e)
        if n:
            c=np.bincount(lab.ravel(),minlength=n+1)*res*res;c[0]=0;kand=np.flatnonzero(c>=2e4);sl=ndi.find_objects(lab);wueste=bool(K.get('wueste'));k=int(40/res)
            for q in kand.tolist():
                b=sl[q-1];m=lab[b]==q;v=zz[b][m];h=float(np.median(v))
                if float(np.percentile(v,98)-np.percentile(v,2))>1.:continue
                if not (ufer[b][m].any() or h<=2 or (c[q]>=1e5 and not wueste)):continue
                b2=tuple(slice(max(0,s.start-k),s.stop+k) for s in b);m2=lab[b2]==q;u=(ndi.distance_transform_edt(~m2)<=k)&(zz[b2]<h+1.5)      # am Rand ist die Fläche durch das Glätten der Höhen schon leicht geneigt
                W[b2]|=u.astype('u1')
        import quellen
        if 'arktis' in quellen.liste(K):      # im ArcticDEM ist das Meer unruhig (Wellen, Eisschollen), völlig eben ist dort nichts: große zusammenhängende Flächen unter 3 m sind Meer
            m=ndi.binary_opening(zz<3,np.ones((3,3)))
            if os.path.exists(A+'eis.npy'):m&=~np.load(A+'eis.npy',mmap_mode='r').astype(bool)
            lab,n=ndi.label(m)
            if n:c=np.bincount(lab.ravel())*res*res;c[0]=0;W[(c>=1e6)[lab]]=1
        n1=float(W.sum())*res*res/1e6-n0
    if K.get('meer_unter') is not None:      # Laserdaten zeigen das Meer oft unruhig (Wellen, Ebbe): zusammenhängende Flächen bis zu dieser Höhe ab 2 ha sind Wasser
        lab,n=ndi.label(ndi.median_filter(np.asarray(z,'f4'),5)<=float(K['meer_unter']));c=np.bincount(lab.ravel(),minlength=n+1)*res*res;c[0]=0;W[(c>=2e4)[lab]]=1
    if K.get('eis_antarktis') and os.path.exists(A+'meer.npy'):W|=np.load(A+'meer.npy').astype('u1')
    f=A+'wasser.%d.npy'%os.getpid();np.save(f,W);os.replace(f,A+'wasser.npy');print('Wasser km²: Umrisse %.2f (dabei %d Ringe aus %d Uferstücken), dazu ebene Flächen %.2f'%(n0,len(R),len(auf),n1),flush=True);return W
def raster(K,A):
    if not os.path.exists(A+'wasser.npy') or os.path.getmtime(A+'wasser.npy')<os.path.getmtime(A+'z.npy'):rechnen(K,A)
    return np.load(A+'wasser.npy',mmap_mode='r')
