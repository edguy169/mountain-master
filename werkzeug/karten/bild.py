P_=__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'..','..','daten','')
import pickle,json,numpy as np,matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt,matplotlib.patheffects as pe
from matplotlib.colors import LightSource
K=json.load(open(P_+'karten.json'));Z,R=pickle.load(open('teile.pkl','rb'));ID={z['id']:z for z in Z};N={q:s for a in K['gebiete'] for s in a['stuecke'] for q in s['ziele']}
CO=['#C8553D','#E0A43A','#5B8C5A','#3F7CAC','#8E6C8A','#B8B042','#4FA3A5','#D98880']
def mal(ax,n,titel,namen):
    v,T,(W,A,y,x)=pickle.load(open(f'bild_{n}.pkl','rb'));ls=LightSource(315,40);h=ls.hillshade(A,vert_exag=1.2,dx=250,dy=250);ex=(x[0],x[-1],y[-1],y[0])
    rgb=np.repeat((.45+.55*h)[...,None],3,2);F=np.zeros((*W.shape,3));u=[k for k in np.unique(W) if k]
    col={}
    for i,k in enumerate(u):col[k]=np.array(matplotlib.colors.to_rgb(CO[i%8]));F[W==k]=col[k]
    m=(W>0)[...,None];img=np.where(m,rgb*(.35+.65*F)*1.15,rgb*.55+.4);ax.imshow(np.clip(img,0,1),extent=ex,aspect=1/np.cos(np.radians(y.mean())),interpolation='bilinear')
    ax.contour(x,y,W>0,[.5],colors='#1F2A30',linewidths=1.4)
    g=np.zeros(W.shape);g[:-1]+=(W[:-1]!=W[1:])&(W[:-1]>0)&(W[1:]>0);g[:,:-1]+=(W[:,:-1]!=W[:,1:])&(W[:,:-1]>0)&(W[:,1:]>0);ax.contour(x,y,g>0,[.5],colors='white',linewidths=.8)
    for t in T:
        s=N[Z[t['ziele'][0]]['id']];q=W==t['key']+1;yy,xx=np.nonzero(q);ax.text(x[int(np.median(xx))]+{'3.2':-.12,'3.5':.07}.get(s['nr'],0),y[int(np.median(yy))]+.02,s['nr'],ha='center',va='bottom',fontsize=19,weight='bold',color='white',path_effects=[pe.withStroke(linewidth=4,foreground='#1F2A30')])
    for i in v:
        z=Z[i];ax.plot(z['p'][1],z['p'][0],'^',ms=4,color='white',mec='#1F2A30',mew=.7)
        if z['name'] in namen:ax.annotate(namen[z['name']],(z['p'][1],z['p'][0]),xytext=(4,-11),textcoords='offset points',fontsize=10,color='white',path_effects=[pe.withStroke(linewidth=2.6,foreground='#1F2A30')])
    ax.set_title(titel,fontsize=16,loc='left',weight='bold');ax.set_xticks([]);ax.set_yticks([])
    [sp.set_visible(False) for sp in ax.spines.values()]
f,a=plt.subplots(2,1,figsize=(14,17.5),gridspec_kw=dict(height_ratios=[1,.8]))
mal(a[0],2,'Gebiet 3, Westalpen vom Mont Blanc bis Uri (8 Stücke)',{k:k for k in('Mont Blanc','Matterhorn','Eiger','Grand Combin','Weisshorn','Wildhorn','Titlis','Finsteraarhorn','Dom','Weissmies','Bietschhorn')}|{'Dufourspitze (Monte Rosa)':'Monte Rosa'})
mal(a[1],1,'Gebiet 2, Baltoro, Saltoro und Siachen (7 Stücke)',{k:k for k in('K2','Broad Peak','Gasherbrum I','Masherbrum','Great Trango Tower','K7','K12','Saltoro Kangri','Rimo I','Chogolisa I','Teram Kangri I')})
plt.tight_layout();plt.savefig('Kartenliste_Beispiele_v1.jpg',dpi=95,pil_kwargs=dict(quality=88))
