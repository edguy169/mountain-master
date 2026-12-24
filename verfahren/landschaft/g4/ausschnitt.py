"""Kleiner Ausschnitt zum Ausprobieren: python3 ausschnitt.py NN KUERZEL LAT_SUED LON_WEST LAT_NORD LON_OST
Schneidet die geladenen Raster des ganzen Stücks zu und legt sie in ~/mm_arbeit/NNKUERZEL/ ab. Danach laufen gefahren.py und stueck.py mit MM_PROBE=KUERZEL darauf."""
import sys,os,json,shutil,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig
from pyproj import Transformer
nr,ku=int(sys.argv[1]),sys.argv[2];b=[float(v) for v in sys.argv[3:7]];A=os.path.expanduser('~/mm_arbeit/%02d/'%nr);B=os.path.expanduser('~/mm_arbeit/%02d%s/'%(nr,ku));shutil.rmtree(B,ignore_errors=True);os.makedirs(B);K=konfig(nr);G=json.load(open(A+'gitter.json'));x0,y1=G['ziel'][2],G['ziel'][5];res=K['res']
T=Transformer.from_crs(4326,K['epsg'],always_xy=True);E=[T.transform(lo,la) for la in (b[0],b[2]) for lo in (b[1],b[3])];j0,j1=int((min(e[0] for e in E)-x0)/res)//10*10,int((max(e[0] for e in E)-x0)/res)//10*10;i0,i1=int((y1-max(e[1] for e in E))/res)//10*10,int((y1-min(e[1] for e in E))/res)//10*10
for f in ('z','eis','dom'):
    a=np.array(np.load(A+f+'.npy',mmap_mode='r')[i0:i1,j0:j1])
    if f=='dom':a[a>1]=1;m=int(400/res);q=np.full(a.shape,2,'u1');q[m:-m,m:-m]=a[m:-m,m:-m];a=q
    np.save(B+f+'.npy',a)
np.save(B+'bild.npy',np.load(A+'bild.npy',mmap_mode='r')[i0//2:i1//2,j0//2:j1//2])
Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);xa,yb=x0+j0*res,y1-i0*res;h,w=i1-i0,j1-j0;G['ziel'][2]=xa;G['ziel'][5]=yb;G['form']=[h,w];E=[Ti.transform(x,y) for x in (xa,xa+w*res) for y in (yb,yb-h*res)];G['B']=[min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E)];json.dump(G,open(B+'gitter.json','w'))
gg=json.load(open(A+'grob.json'));gz=np.load(A+'grob.npy');st=np.zeros(gz.shape,bool);r=gg['ziel'][0];st[int((gg['ziel'][5]-yb+400)/r):int((gg['ziel'][5]-yb+h*res-400)/r),int((xa+400-gg['ziel'][2])/r):int((xa+w*res-400-gg['ziel'][2])/r)]=True;np.save(B+'grob.npy',gz);np.save(B+'stueck.npy',st);json.dump(gg,open(B+'grob.json','w'))
c=[(xa+400,yb-400),(xa+w*res-400,yb-400),(xa+w*res-400,yb-h*res+400),(xa+400,yb-h*res+400)];L=[[round(v,5) for v in Ti.transform(*p)[::-1]]+[1000] for p in c+c[:1]];json.dump(dict(stueck=K['stueck'],km2=0,regel='Probe',linie=L),open(B+'grenze.json','w'))
if os.path.exists(A+'gestein.npz'):t=np.load(A+'gestein.npz');k=int(t['k']);np.savez_compressed(B+'gestein.npz',gestein=t['gestein'][i0//k:i1//k+1,j0//k:j1//k+1],fest=t['fest'][i0//k:i1//k+1,j0//k:j1//k+1],k=t['k'])
for f in ('osm.json','bild.json','gestein_liste.json'):
    if os.path.exists(A+f):shutil.copy(A+f,B+f)
print('Ausschnitt',(h,w),round(h*w*res*res/1e6,1),'km²')
