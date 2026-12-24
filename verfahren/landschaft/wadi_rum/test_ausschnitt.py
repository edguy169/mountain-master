"""Kleiner Ausschnitt zum Ausprobieren: python3 test_ausschnitt.py 128 lat_sued lon_west lat_nord lon_ost
Schneidet die geladenen Raster zu, legt sie als Massiv 900+ ab und baut es als eine einzige Einheit (Wände, Felder, Routen, Zeit, Speicher). Nichts davon wird hochgeladen."""
import sys,os,json,shutil,subprocess,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit
from pyproj import Transformer
nr=int(sys.argv[1]);b=[float(v) for v in sys.argv[2:6]];TN=900+nr%100;K=konfig(nr);A=arbeit(nr);B=arbeit(TN);G=json.load(open(A+'gitter.json'));g=G['ziel'];res=K['res'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
x0,y0=T.transform(b[1],b[0]);x1,y1=T.transform(b[3],b[2]);j0,j1=[int((x-g[2])//(4*res))*4 for x in (x0,x1)];i0,i1=[int((g[5]-y)//(4*res))*4 for y in (y1,y0)]
for f in os.listdir(B):os.remove(B+f)
np.save(B+'z.npy',np.load(A+'z.npy')[i0:i1,j0:j1]);np.save(B+'bild.npy',np.load(A+'bild.npy')[i0//2:i1//2,j0//2:j1//2]);shutil.copy(A+'osm.json',B);h,w=i1-i0,j1-j0;g2=list(g);g2[2]+=j0*res;g2[5]-=i0*res
json.dump(dict(ziel=g2,form=[h,w],B=[b[0],b[1],b[2],b[3]]),open(B+'gitter.json','w'));r=30;E=np.zeros((h,w),'u1');E[r:-r,r:-r]=1;np.save(B+'einheit.npy',E);np.save(B+'dom.npy',np.where(E>0,1,2).astype('u1'));json.dump([dict(nr=1,km2=round(float(E.sum())*res*res/1e6,2),zeilen=[r,h-r],spalten=[r,w-r])],open(B+'einheiten.json','w'))
K.update(nr=TN,name='Test',ordner='test');json.dump(K,open(os.path.join(H,'konfig','massiv_%02d.json'%TN),'w'),ensure_ascii=False)
l=os.path.join(H,'..','..','..','recherche','massiv_%02d'%TN);os.path.islink(l) or os.symlink('massiv_%02d'%nr,l)
try:
    subprocess.run([sys.executable,os.path.join(H,'gefahren.py'),str(TN)],check=True);subprocess.run([sys.executable,os.path.join(H,'stueck.py'),str(TN),'bau','1'],check=True)
finally:os.remove(l);os.remove(os.path.join(H,'konfig','massiv_%02d.json'%TN))
