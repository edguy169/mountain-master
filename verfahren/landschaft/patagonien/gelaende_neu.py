"""Gelände eines gebauten Massivs neu in Stufen packen, ohne neu zu bauen (Schritt 4c): python3 verfahren/gelaende_neu.py NN
Liest Feldnummern aus den gespeicherten Kacheln und die echten Höhen aus ~/mm_arbeit/NN/z.npy, schreibt die Kacheln (.mmk) neu.
Bilder, Felder, Nachbarn, Wandnetze und Routen bleiben, wie sie sind."""
import sys,os,json,glob,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
sys.path.append(os.path.join(H,'..','..'));from pruefen import Daten
from laden import arbeit
import packung as PK
if __name__=='__main__':
    nr=int(sys.argv[1]);D=Daten(nr);K=D.kopf;res=K['raster']['res'];py=K['pyramide'];fein=len(py['stufen'])-1;nx,ny=K['raster']['nx'],K['raster']['ny']
    z=np.load(arbeit(nr)+'z.npy');assert z.shape==(ny,nx)
    ids=np.full((ny,nx),PK.LEER,np.uint32)
    for X,Y in py['vorhanden'][str(fein)]:
        _,f=D.kachel(fein,X,Y);a=ids[Y*512:Y*512+513,X*512:X*512+513];a[:]=f[:a.shape[0],:a.shape[1]]
    D._kl=None;mb=cv2.imread(os.path.join(D.O,K['maske']),cv2.IMREAD_GRAYSCALE);dom=None;da=None
    if K.get('stueck',{}).get('gebiet'):
        dom=(cv2.imread(os.path.join(D.O,K['stueck']['gebiet']),cv2.IMREAD_GRAYSCALE)>0).astype('u1');da=np.load(arbeit(nr)+'dom.npy')>0;dom[(dom==0)&da]=2
    for f in glob.glob(os.path.join(D.O,'gelaende','*.mmk')):os.remove(f)
    punkte=[(o['x'],o['y']) for o in D.orte if o.get('art') in ('huette','lager','gipfel','scharte','markant','ort')];linien=[r['linie'] for r in D.routen if r.get('linie')]
    st,vo,z0,zs,mb_,zahl,anteil=PK.gelaende(D.O,z,ids,res,F=D.F,maske=mb,dom=dom,punkte=punkte,linien=linien,da=da)
    assert vo==py['vorhanden'],'andere Kacheln als vorher'
    py.update(format='MMK2',z0=z0,zschritt=zs,gelaende_stufen=dict(anteil=anteil,je_stufe=zahl));json.dump(K,open(os.path.join(D.O,'massiv.json'),'w'),ensure_ascii=False,indent=1)
    print('Gelände neu gepackt',round(mb_/1e6,2),'MB',anteil)
