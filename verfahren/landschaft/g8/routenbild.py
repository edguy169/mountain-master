"""Bilder zum Ansehen: python3 verfahren/landschaft/g8/routenbild.py ZIEL NN  je Fels die Wand von vorn mit allen Routen und Blätter mit jeder Route einzeln"""
import sys,os,numpy as np,matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt
from matplotlib.colors import ListedColormap
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
sys.path.insert(1,os.path.join(H,"..",".."));from pruefen import Daten
FARBE=ListedColormap(['#b8c4bd','#3faa3f','#7ccf5a','#c3dd50','#f0dd3c','#f5a83a','#ee7030','#d9372f','#9c1f3c','#3d0a28','#14000a'])
def flaeche(a,D,W,titel=None,zahl=True,um=None):
    F=D.F;f=np.where(W['g'],W['feld'],0);w=np.where(W['g'],F['fels'][f],np.nan);e=[W['s0'],W['s0']+W['nu']*W['ds'],W['h0'],W['h0']+W['nv']*W['dh']];a.imshow(w,origin='lower',extent=e,cmap=FARBE,vmin=-.5,vmax=10.5,interpolation='nearest')
    L=np.where(W['g'],W['feld'].astype(float),-1);x=np.linspace(e[0],e[1],W['nu'],False)+W['ds']/2;y=W['h0']+np.arange(W['nv'])*W['dh']+W['dh']/2
    for d,ax in ((L[:,1:]!=L[:,:-1],1),(L[1:]!=L[:-1],0)):
        v,u=np.nonzero(d)
        if ax:a.plot(np.stack([x[u]+W['ds']/2]*2),np.stack([y[v]-W['dh']/2,y[v]+W['dh']/2]),'k-',lw=.6)
        else:a.plot(np.stack([x[u]-W['ds']/2,x[u]+W['ds']/2]),np.stack([y[v]+W['dh']/2]*2),'k-',lw=.6)
    if zahl:
        for i in np.unique(W['feld'][W['g']]):
            v,u=np.nonzero(W['g']&(W['feld']==i));q=(x[u].mean(),y[v].mean())
            if um is None or um[0]<q[0]<um[1]:a.text(*q,str(F['fels'][i]),ha='center',va='center',fontsize=8,color='white' if F['fels'][i]>6 else 'black')
    a.set_aspect('equal');a.set_ylabel('Höhe in m');a.set_title(titel or W['name'],fontsize=10)
if __name__=='__main__':
    Z=sys.argv[1];os.makedirs(Z,exist_ok=True);D=Daten(int(sys.argv[2]));R=[r for r in D.routen if r['felder']];P=[]
    for k in D.kopf['wandnetze']:
        W=D.wand(k);rr=[r for r in R if r.get('wand')==k];b=W['nu']*W['ds'];t=b>4.5*W['nv']*W['dh'];teile=[(W['s0'],W['s0']+b)] if not t else [(W['s0']+b*i/3,W['s0']+b*(i+1)/3) for i in range(3)];fig,ax=plt.subplots(len(teile),1,figsize=(16,(4.2 if b<120 else 5.2)*len(teile)+1.5),squeeze=False)
        for a,(s0,s1) in zip(ax[:,0],teile):
            flaeche(a,D,W,um=(s0,s1));a.set_xlim(s0-1,s1+1);a.set_ylim(W['h0']-1,W['h0']+W['nv']*W['dh']+8);h=0
            for r in sorted(rr,key=lambda r:r['linie_wand'][-1][0]):
                l=np.array(r['linie_wand'])
                if not s0<=l[-1,0]<=s1:continue
                a.plot(l[:,0],l[:,1],'w-',lw=3.4);a.plot(l[:,0],l[:,1],'b-' if not any(x.get('abseilen') for x in r['abschnitte']) else 'm:',lw=1.6);a.text(l[-1,0],W['h0']+W['nv']*W['dh']+.6+(h%4)*1.8*max(1,b/len(teile)/70),r['name'],ha='center',fontsize=8,color='navy');h+=1
        fig.tight_layout();fig.savefig(Z+'/wand_%s.jpg'%k[3:],dpi=80);plt.close(fig)
    n=len(R);sp=6
    for bl in range(0,n,24):
        q=R[bl:bl+24];fig,ax=plt.subplots(4,6,figsize=(24,18));ax=ax.ravel()
        for a in ax[len(q):]:a.axis('off')
        for a,r in zip(ax,q):
            if r.get('wand'):
                W=D.wand(r['wand']);l=np.array(r['linie_wand']);m=l[:,0].mean();flaeche(a,D,W,um=(m-20,m+20));a.set_xlim(m-21,m+21);a.plot(l[:,0],l[:,1],'w-',lw=4);a.plot(l[:,0],l[:,1],'b-',lw=2);a.plot(*l[0],'bo',ms=6)
            else:
                l=np.array(r['linie']);x0,x1,y0,y1=l[:,0].min()-60,l[:,0].max()+60,l[:,1].min()-60,l[:,1].max()+60;z,f,res,_=D.fenster(len(D.kopf['pyramide']['stufen'])-1,x0,y0,x1,y1);gy,gx=np.gradient(z,res);a.imshow(1/np.sqrt(1+gx*gx+gy*gy),cmap='gray',extent=[x0,x1,y1,y0]);a.plot(l[:,0],l[:,1],'r-',lw=3);a.plot(*l[0,:2],'ro')
            a.set_title('%s\nGrad %s, Fels %d, %d m, Stufe %s'%(r['name'],r['grad_uiaa'] or 'ohne',r['wert_fels'],r['hoehenmeter'],r['stufe']),fontsize=9)
        fig.tight_layout();fig.savefig(Z+'/routen_%d.jpg'%(bl//24+1),dpi=62);plt.close(fig)
