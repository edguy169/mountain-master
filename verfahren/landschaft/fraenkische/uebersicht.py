"""Übersichtsbild der Karte: python3 verfahren/landschaft/fraenkische/uebersicht.py BILD.jpg"""
import sys,os,json,numpy as np,cv2,matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from pruefen import Daten
from laden import arbeit
from routenbild import FARBE
D=Daten(48);K=D.kopf;F=D.F;A=arbeit(48);b=np.load(A+'bild.npy');b=np.clip(b/np.percentile(b,99.5),0,1)**.8;G=K['groesse'];fig=plt.figure(figsize=(20,16));a=fig.add_axes([.03,.53,.94,.45]);a.imshow(b,extent=[0,G[0],G[1],0]);g=cv2.imread(D.O+'gelaende/gebiet.png',0)>127;ii,jj=np.nonzero(g[::4,::4]);a.plot(jj*8,ii*8,'.',color='#ffd040',ms=1.2)
gi=[o for o in D.orte if o['art']=='gipfel']
for i,o in enumerate(gi):a.plot(o['x'],o['y'],'r^',ms=9);a.annotate(o['name'],(o['x'],o['y']),xytext=((8 if o['x']<30000 else -8),10 if i%2 else -18),ha='left' if o['x']<30000 else 'right',textcoords='offset points',color='white',fontsize=13,weight='bold')
a.set_title('Fränkische Schweiz, Karte 39.1. Gelb sind die fünf Umgebungen und die Wege dazwischen (Länge in m)',fontsize=14)
W={}
for w in K['waende']:W.setdefault(w['name'].split(',')[0],[]).append(w['mitte'])
for i,(n,m) in enumerate(W.items()):
    c=np.mean(m,0);r=290 if n.startswith('Röt') else 165;z,f,res,(i0,j0)=D.fenster(len(K['pyramide']['stufen'])-1,c[0]-r,c[1]-r,c[0]+r,c[1]+r);gy,gx=np.gradient(z,res);nz=1/np.sqrt(1+gx*gx+gy*gy);s=np.clip((gx*.5+gy*.5+.75)*nz,.1,1);ok=f<D.n;v=np.where(ok,F['fels'][np.where(ok,f,0)],0);c_=FARBE(v/10.)[...,:3];art=F['art'][np.where(ok,f,0)];c_[ok&(art==0)]=(.95,.85,.45);c_=c_*s[...,None];c_[~ok]=(s[~ok]*.55+.4)[:,None]
    k=(f[1:,:-1]!=f[:-1,:-1])|(f[:-1,1:]!=f[:-1,:-1]);c_[:-1,:-1][k&ok[:-1,:-1]]*=.55;q=fig.add_axes([.02+.196*i,.03,.185,.45]);q.imshow(np.clip(c_,0,1),extent=[-r,r,-r,r]);q.set_title(n+'\n%d Routen'%sum(1 for R in D.routen if R['ziel'].split('|')[-1]==n or n.upper().replace(' ','_') in R['ziel']),fontsize=13)
fig.savefig(sys.argv[1],dpi=80)
