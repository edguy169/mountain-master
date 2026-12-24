"""Welche Einheiten haben Geländefelder, die pruefen.py zu schmal oder zu lang findet? python3 formtest.py NN   (misst wie die Prüfung, ohne die Karte zusammenzusetzen, rund eine Minute)"""
import sys,os,json,pickle,numpy as np,form
from laden import konfig,arbeit
nr=int(sys.argv[1]);A=arbeit(nr);z=np.load(A+'z.npy',mmap_mode='r');res=float(konfig(nr)['res']);schlecht={}
for e in range(1,len(json.load(open(A+'einheiten.json')))+1):
    E=pickle.load(open(A+'einheit_%02d.pkl'%e,'rb'));i0,i1,j0,j1=E['fen'];n=E['n0'];Z=np.asarray(z[i0:i1+1,j0:j1+1],'f8');gy,gx=np.gradient(Z,res)
    for i in range((-i0)%512,Z.shape[0]-1,512):gy[i]=(Z[i+1]-Z[i])/res
    for j in range((-j0)%512,Z.shape[1]-1,512):gx[:,j]=(Z[:,j+1]-Z[:,j])/res
    h,w=E['ids'].shape;ar=(res*res*np.sqrt(1+gx*gx+gy*gy))[:h,:w];g=(E['ids']>=0)&(E['ids']<n)&(E['maske_bild']<=127);ii,jj=np.nonzero(g);S,lo,hi=form.summen(E['ids'][g].astype(np.int64),jj*res,ii*res,Z[:h,:w][g],ar[g],n);M=form.masse(S,lo,hi);F={k:v[:n] for k,v in E['F'].items()};M['H']=F['zmax'].astype('f8')-F['zmin'];fr=(F['grat']==1)|(F['art']==3)|(F['art']==0);fr[[o['feld'] for o in E['orte'] if o['art']!='gipfel' and o['feld']<n]]=True
    q=np.flatnonzero(form.verstoss(M,fr,F['art']==3)[0])
    if len(q):schlecht[e]=[(int(f),int(M['N'][f]),round(float(M['W'][f]),1),round(float(M['L'][f]/M['W'][f]),2)) for f in q]
print('Einheiten neu zu bauen',sorted(schlecht),schlecht)
