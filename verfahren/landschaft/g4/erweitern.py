"""Ein schon geteiltes Stück um Gelände erweitern, ohne fertige Einheiten neu zu bauen: python3 erweitern.py NN
Nach einer Änderung der Grenze in der Konfig (grenze.dazu_fein) wird das neue Gelände in eigene Einheiten gelegt. Die alten Einheiten behalten jede Zelle. Danach gefahren.py und 'stueck.py NN alle'."""
import sys,os,json,numpy as np,cv2
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
from laden import konfig,arbeit
import grenze,stueck,alpen_ost
def erweitern(nr,mind_km2=2.):
    from pyproj import Transformer
    from rasterio.transform import Affine
    K=konfig(nr);A=arbeit(nr);alt_g=np.load(A+'stueck.npy');neu_g=grenze.stueck(nr);G=json.load(open(A+'grob.json'));g=json.load(open(A+'gitter.json'));res=g['ziel'][0];ny,nx=g['form'];E=np.load(A+'einheit.npy');dom=np.load(A+'dom.npy');inf=json.load(open(A+'einheiten.json'));n0=len(inf);rg=G['ziel'][0]
    d=neu_g&~alt_g;lab,n=ndi.label(d);gr=np.bincount(lab.ravel())*rg*rg/1e6;gut=[i for i in range(1,n+1) if gr[i]>=mind_km2];print('neue Teile km²',[round(float(gr[i]),1) for i in gut],flush=True);kr=np.ones((25,25),'u1')
    yi=(G['ziel'][5]-(g['ziel'][5]-(np.arange(ny)+.5)*res))/rg-.5;xj=((g['ziel'][2]+(np.arange(nx)+.5)*res)-G['ziel'][2])/rg-.5
    for k,i in enumerate(gut):
        rr,cc=np.nonzero(lab==i);i0,i1=np.searchsorted(yi,[rr.min()-6,rr.max()+6]);j0,j1=np.searchsorted(xj,[cc.min()-6,cc.max()+6]);sl=(slice(int(i0),int(i1)),slice(int(j0),int(j1)))
        v=ndi.map_coordinates(ndi.gaussian_filter((lab==i).astype('f4'),1.2),np.meshgrid(yi[sl[0]],xj[sl[1]],indexing='ij'),order=1,mode='constant')>.5
        e=E[sl];m=v&(e==0);nah=(cv2.dilate(m.astype('u1'),kr)>0)&(cv2.dilate((e>0).astype('u1'),kr)>0)&(e==0);m|=nah;l2,_=ndi.label(m);m=l2==np.bincount(l2[m]).argmax();e[m]=n0+k+1
    fest=E<=n0;E0=E.copy();dom[E>0]=1;np.save(A+'dom.npy',dom)
    def halten(E2):      # die alten Einheiten bleiben Zelle für Zelle gleich
        w=(E2!=E0)&(((E0>0)&(E0<=n0))|((E2>0)&(E2<=n0)));E2[w]=E0[w];return E2
    E=halten(stueck.klippen(nr,E));E0=E.copy();E=halten(stueck.zipfel(nr,E))
    for q in range(n0+1,int(E.max())+1):      # je Einheit ein Stück, der Rest fällt weg
        l2,n2=ndi.label(E==q)
        if n2>1:E[(l2>0)&(l2!=np.bincount(l2[l2>0]).argmax())]=0
    drin=E>0;klein=drin[::6,::6];st=ndi.distance_transform_edt(~klein)*res*6<=2000;st=np.kron(st,np.ones((6,6),bool))[:ny,:nx]
    if st.shape!=(ny,nx):st=np.pad(st,((0,ny-st.shape[0]),(0,nx-st.shape[1])))
    alt_dom=dom.copy();dom=np.zeros((ny,nx),'u1');dom[st|(alt_dom>0)]=2;dom[drin]=1;np.save(A+'dom.npy',dom);np.save(A+'einheit.npy',E)
    for q in range(n0+1,int(E.max())+1):
        ii=np.flatnonzero((E==q).any(1));jj=np.flatnonzero((E==q).any(0));inf.append(dict(nr=q,km2=round(float((E==q).sum())*res*res/1e6,1),zeilen=[int(ii[0]),int(ii[-1])+1],spalten=[int(jj[0]),int(jj[-1])+1]))
    json.dump(inf,open(A+'einheiten.json','w'));print('Einheiten dazu',inf[n0:],'zusammen km²',round(float(drin.sum())*res*res/1e6),flush=True);del E,E0,drin,st
    # Höhen im neuen Streifen aus den genauen Quellen, alles andere bleibt
    z0=np.load(A+'z.npy');fehlt=(dom>0)&(alt_dom==0);zf=Affine(*g['ziel']);z=alpen_ost.hoehen(K,A,g['B'],zf,(ny,nx),res,dom);z0[fehlt]=np.where(np.isfinite(z[fehlt]),z[fehlt],z0[fehlt]);np.save(A+'z.npy',z0);print('Höhen ergänzt',int(fehlt.sum()),flush=True)
if __name__=='__main__':erweitern(int(sys.argv[1]))
