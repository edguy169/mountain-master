"""Ein Zipfel, der nur einen Punkt breit zwischen den Feldern eines fertigen Nachbarn steckt, gibt kein gültiges Feld. Er geht an den Nachbarn: python3 zipfel_abgeben.py NN NACHBAR FELDER...   (FELDER als Einheit:Feld aus formtest.py)
Beim Nachbarn kommen die Punkte zu dem Feld daneben, das mit ihnen die Regeln hält. Danach bei beiden: betroffene Einheiten von NN neu bauen, 'zusammen' beim Nachbarn und bei NN."""
import sys,os,json,pickle,numpy as np,cv2,form
from scipy import ndimage as ndi
from laden import arbeit
nr,nb=int(sys.argv[1]),int(sys.argv[2]);A,B=arbeit(nr),arbeit(nb);la=lambda p:json.load(open(p+'gitter.json'))['ziel'];ga,gb=la(A),la(B);di=int(round((gb[5]-ga[5])/10));dj=int(round((ga[2]-gb[2])/10))
E=np.load(A+'einheit.npy');dom=np.load(A+'dom.npy');fest=np.load(A+'fest.npy');EB=np.load(B+'einheit.npy');dB=np.load(B+'dom.npy');z=np.load(B+'z.npy',mmap_mode='r');P=[];neu=set()
duenn=(E>0)&~(cv2.morphologyEx((E>0).astype('u1'),cv2.MORPH_OPEN,np.ones((3,3),'u1'))>0);lab,_=ndi.label(duenn,np.ones((3,3)))
for x in sys.argv[3:]:
    e,f=map(int,x.split(':'));U=pickle.load(open(A+'einheit_%02d.pkl'%e,'rb'));p=np.argwhere(U['ids']==f)+[U['fen'][0],U['fen'][2]];t=ndi.binary_dilation(np.pad(np.zeros((1,1),bool),1));an=[bool(fest[max(i-1,0):i+2,max(j-1,0):j+2].any()) for i,j in p];neu.add(e)
    if not any(an):E[p[:,0],p[:,1]]=0;dom[p[:,0],p[:,1]]=2;print(x,'am Außenrand weggelassen',len(p));continue
    for c in np.unique(lab[p[:,0],p[:,1]]):
        if c:P+=[tuple(q) for q in np.argwhere(lab==c)]
P=sorted(set(P));print('an den Nachbarn',len(P),'Punkte')
UB={e:pickle.load(open(B+'einheit_%02d.pkl'%e,'rb')) for e in {int(v) for i,j in P for v in EB[i+di-1:i+di+2,j+dj-1:j+dj+2].ravel() if v}}
rest=list(P)
for runde in range(len(P)+1):
    offen=[]
    for i,j in rest:
        a,b=i+di,j+dj;best=None
        for u,v in ((0,1),(0,-1),(1,0),(-1,0)):
            e=int(EB[a+u,b+v])
            if not e:continue
            U=UB[e];q=int(U['ids'][a+u-U['fen'][0],b+v-U['fen'][2]])
            if q<0 or q>=U['n0'] or U['F']['art'][q] in (0,3):continue
            F=U['F'];h=z[a-1:a+2,b-1:b+2];lo,hi=min(float(F['zmin'][q]),float((z[a,b]+h.min())/2)),max(float(F['zmax'][q]),float((z[a,b]+h.max())/2));k=(max(hi-lo-108,0),hi-lo-float(F['zmax'][q]-F['zmin'][q]))
            if best is None or k<best[0]:best=(k,e,q,lo,hi)
        if best is None or best[0][0]>0:offen.append((i,j));continue
        _,e,q,lo,hi=best;U=UB[e];i0,i1,j0,j1=U['fen']
        if not(i0<=a<i1 and j0<=b<j1):offen.append((i,j));continue
        U['ids'][a-i0,b-j0]=q;U['maske_bild'][a-i0,b-j0]=0;U['F']['zmin'][q]=lo;U['F']['zmax'][q]=hi;U['F']['flaeche'][q]+=100*np.sqrt(1+((z[a+1,b]-z[a-1,b])/20)**2+((z[a,b+1]-z[a,b-1])/20)**2);EB[a,b]=e;dB[a,b]=1;E[i,j]=0;fest[i,j]=True;dom[i,j]=0
    if not offen or len(offen)==len(rest):rest=offen;break
    rest=offen
print('ohne Platz beim Nachbarn',rest)
if rest:sys.exit(1)
for e,U in UB.items():pickle.dump(U,open(B+'einheit_%02d.pkl'%e,'wb'),protocol=4)
for n,a in ((A+'einheit.npy',E),(A+'dom.npy',dom),(A+'fest.npy',fest),(B+'einheit.npy',EB),(B+'dom.npy',dB)):np.save(n+'.neu.npy',a);os.replace(n+'.neu.npy',n)
for e in neu:os.remove(A+'einheit_%02d.pkl'%e)
print('neu zu bauen',sorted(neu),'beim Nachbarn geändert',sorted(UB))
