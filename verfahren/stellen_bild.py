"""Vorher und nachher nebeneinander (KARTEN-S). Alle Angaben in Metern der Karte (x, y aus orte.json).
    python3 verfahren/stellen_bild.py oben SPALTE ALT NEU AUS.png X Y RADIUS        von oben, Farbe nach serac, law_1 bis law_4 oder band, dazu Routen und berühmte Stellen
    python3 verfahren/stellen_bild.py wand ALT NEU AUS.png "NAME DER WAND" ZMITTE RADIUS "NAME DER STELLE"   Wand von vorn, Bänder rot, eigene Bandfelder gelb
ALT und NEU sind Ordner von Karten."""
import sys,os,io,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt
import routen_nachtragen as RN
def karte(d):return RN.Karte(None,os.path.abspath(d)+'/',{'K':{}})
def farbe(F,sp):
    if sp=='serac':return F['serac']*30,'Eisschlag, Treffer je Monat'
    if sp=='band':return F['band'].astype(float) if 'band' in F else F['art']*0.,'Band (0 nein, 1 schmal, 2 ganzes Feld)'
    return F[sp].astype(float),'Lawinenhänge, die das Feld treffen (Stufe %s)'%sp[-1]
def oben(sp,a,b,aus,x,y,r):
    fig,ax=plt.subplots(1,2,figsize=(15,7.6));S=[karte(a),karte(b)];mx=None;bl=[]
    for s in S:
        Z,f,fr,i0,j0=s.gelaende(x-r,y-r,x+r,y+r);v,t=farbe(s.F,sp);w=np.where(f>=0,v[np.maximum(f,0)],np.nan);bl.append((Z,w,i0,j0));mx=max(mx or 0,float(np.nanmax(w)))
    for q,s,(Z,w,i0,j0),n in zip(ax,S,bl,('vorher','nachher')):
        e=[j0*s.res,(j0+Z.shape[1])*s.res,(i0+Z.shape[0])*s.res,i0*s.res];gy,gx=np.gradient(Z,s.res);sh=np.clip((.6-gx*.35+gy*-.35)/np.sqrt(1+gx*gx+gy*gy),0,1)
        q.imshow(sh,cmap='gray',extent=e,vmin=0,vmax=1);im=q.imshow(np.where(w>0,w,np.nan),cmap='turbo',alpha=.55,extent=e,vmin=0,vmax=mx);yy=np.linspace(e[3],e[2],Z.shape[0]);xx=np.linspace(e[0],e[1],Z.shape[1]);c=q.contour(xx,yy,Z,levels=np.arange(np.floor(Z.min()/50)*50,Z.max(),50),colors='k',linewidths=.4,alpha=.5);q.clabel(c,c.levels[::2],fontsize=7,fmt='%d')
        for R in s.routen:
            L=np.array(R['linie']) if R['linie'] else np.zeros((0,3))
            if len(L):q.plot(L[:,0],L[:,1],'-',color='white',lw=1.8);q.plot(L[:,0],L[:,1],'-',color='black',lw=.7)
        for o in s.orte:
            if o.get('stelle') and abs(o['x']-x)<r and abs(o['y']-y)<r:q.plot(o['x'],o['y'],'o',color='red',mec='white');q.annotate(o['name'],(o['x'],o['y']),xytext=(6,6),textcoords='offset points',fontsize=9,color='white',bbox=dict(fc='black',alpha=.6,lw=0,pad=1.5))
        q.set_xlim(x-r,x+r);q.set_ylim(y+r,y-r);q.set_title(n);q.set_xticks([]);q.set_yticks([])
    fig.colorbar(im,ax=ax,label=t,shrink=.8);fig.savefig(aus,dpi=75,bbox_inches='tight')
def wand(a,b,aus,name,z,r,stelle):
    fig,ax=plt.subplots(1,2,figsize=(15,7.6));B=karte(b);o=next(q for q in B.orte if q['name']==stelle);S=[karte(a),B]
    for q,s,n in zip(ax,S,('vorher','nachher')):
        best=None
        for wi in {int(v)-1 for v in s.F['wand'][np.hypot(s.F['x']-o['x'],s.F['y']-o['y'])<60] if v}:
            k=s.netz(wi);d=np.where(k['g'],np.hypot(k['X']-o['x'],k['Y']-o['y'])+abs(k['Z']-z),1e9);i=np.unravel_index(d.argmin(),d.shape)
            if best is None or d[i]<best[0]:best=(d[i],k,i)
        _,k,(v,u)=best;f=k['feld'];rng=np.random.default_rng(3).uniform(.55,.8,s.n);img=np.where((f>=0)[...,None],rng[np.maximum(f,0)][...,None]*np.array([1,.97,.9]),1.)
        bd=s.F['band'] if 'band' in s.F else np.zeros(s.n,'u1');img[(f>=0)&(bd[np.maximum(f,0)]==1)]*=[1,.72,.62];img[(f>=0)&(bd[np.maximum(f,0)]==2)]=[1,.85,.1]
        q.imshow(img,origin='lower',extent=[0,k['nu']*k['ds'],k['h0'],k['h0']+k['nv']*k['dh']])
        X,Y=k['X'],k['Y']
        for R in s.routen:
            if not R['linie']:continue
            L=np.array(R['linie']);p=[]
            for x_,y_,z_ in L:
                w=int(round((z_-k['h0'])/k['dh']))
                if 0<=w<k['nv'] and k['g'][w].any():
                    c=np.where(k['g'][w],np.hypot(X[w]-x_,Y[w]-y_),1e9);j=int(c.argmin())
                    if c[j]<25:p.append((j*k['ds'],z_))
            if len(p)>1:p=np.array(p);q.plot(p[:,0],p[:,1],color='#1f5fbf',lw=2 if 'Regular' in R['name'] else 1)
        for t in s.orte:
            if t.get('stelle') and s.F['wand'][t['feld']]==s.F['wand'][f[v,u]]:
                vv,uu=np.nonzero(f==t['feld'])
                if len(vv):q.annotate(t['name'],(uu.mean()*k['ds'],k['h0']+vv.mean()*k['dh']),xytext=(25,0),textcoords='offset points',fontsize=9,arrowprops=dict(arrowstyle='-'),bbox=dict(fc='white',alpha=.8,lw=0,pad=1.5))
        q.set_xlim(u*k['ds']-r,u*k['ds']+r);q.set_ylim(z-r,z+r);q.set_title(n);q.set_ylabel('Höhe in m')
    fig.savefig(aus,dpi=75,bbox_inches='tight')
if __name__=='__main__':
    a=sys.argv
    if a[1]=='oben':oben(a[2],a[3],a[4],a[5],*map(float,a[6:9]))
    else:wand(a[2],a[3],a[4],a[5],float(a[6]),float(a[7]),a[8])
