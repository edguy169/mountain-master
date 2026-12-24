"""Drei Kontrollbilder einer Abenteuerkarte: Übersicht, ein Ausschnitt räumlich, Höhenprofil mit Gefahren.
   python3 bilder.py KURZ [u] [r] [p]      nur Übersicht, Raum oder Profil, sonst alle drei. Liest nur abenteuer_KURZ im Kartenprojekt (also genau das, was das Spiel bekommt), schreibt nach beispielbilder/muster_KURZ/"""
import sys,os,json,math,numpy as np,cv2
import matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt,matplotlib.patheffects as pe
from matplotlib.lines import Line2D;from matplotlib.patches import Patch
H=os.path.dirname(os.path.abspath(__file__));sys.path[:0]=[H];import format as F
W=os.path.abspath(os.path.join(H,'..','..','..'));kurz=sys.argv[1];O=f'{F.karten()}/abenteuer_{kurz}/';K=json.load(open(O+'karte.json'));R=json.load(open(O+'route.json'));KON=json.load(open(f'{H}/konfig/{kurz}.json'));ZI=f'{W}/beispielbilder/muster_{kurz}/';os.makedirs(ZI,exist_ok=True)
res=K['raster']['res'];z,b,s,q=F.Gelaende(O+'gelaende.mma').bild(K['raster']['nx'],K['raster']['ny']);P={k:np.array(v) for k,v in R['punkte'].items() if k!='n'};plt.rcParams.update({'font.family':['Inter','DejaVu Sans'],'font.size':10})
FA=['#1f5fbf','#0f8f8a','#6b4fc0','#2b7f3a','#b0457e','#8a5a14','#30435c','#e07b1a','#5b8c1f','#c0392b'];BF=dict(zip(K['verzeichnis']['boden'],[(236,242,248),(176,214,236),(122,98,80),(168,152,134),(226,200,150),(94,128,84),(150,164,110),(178,194,128),(208,196,130),(170,120,110),(130,150,130),(120,160,200),(206,222,240),(226,236,244)]))
def rgb(z,b,stark):
    """Relief mit Licht von links oben, Farbe nach Untergrund"""
    gy,gx=np.gradient(np.nan_to_num(z,nan=np.nanmean(z)),res);l=1/np.sqrt(1+(stark*gx)**2+(stark*gy)**2);h=(stark*gx*.5+stark*gy*.5+.7)*l/.7;f=np.array([BF[n] for n in K['verzeichnis']['boden']]+[(255,255,255)]*(256-len(BF)),'f4')[b]/255
    return np.where(np.isnan(z)[...,None],1,np.clip(f*np.clip(.35+.62*h,.25,1.1)[...,None],0,1))
def spaltenfarbe(ax,aus):
    t=np.where((s<4)&(s>0),s,0);c=np.zeros(s.shape+(4,));
    for i,f in((1,(.95,.65,.1,.55)),(2,(.9,.3,.05,.8)),(3,(.65,0,.05,.95))):c[t==i]=f
    ax.imshow(c,extent=aus,interpolation='nearest',zorder=2)
halo=[pe.withStroke(linewidth=3,foreground='white')]
def uebersicht():
    nx,ny=K['raster']['nx'],K['raster']['ny'];km=res/1000;hoch=ny>=nx;lang,quer=max(nx,ny)*km,min(nx,ny)*km;n=max(1,min(4,int(round(lang/quer/1.75))));aus=(0,nx*km,ny*km,0);bild=rgb(z,b,9 if np.nanmax(z)-np.nanmin(z)<4000 else 4);t=lang/n
    br_=max(4.7,10/n) if hoch else max(4.7,min(9,12*quer/t));br_=min(br_,(14.5/(t/quer)) if hoch else 99);hf_=(br_*t/quer if hoch else br_*n)+1.7;bb_=br_*n if hoch else br_*t/quer
    fig,ax=plt.subplots(*((1,n) if hoch else (n,1)),figsize=((br_*n,br_*t/quer+1.7) if hoch else (br_*t/quer,br_*n+1.7)),squeeze=False);ax=ax.ravel()
    for k,a in enumerate(ax):
        a.imshow(bild,extent=aus,interpolation='bilinear');spaltenfarbe(a,aus);u,v=k*t,(k+1)*t
        for i,e in enumerate(R['abschnitte']):w=np.s_[e['punkt_von']:e['punkt_bis']+1];a.plot(P['x'][w]/1000,P['y'][w]/1000,color=FA[i%10],lw=2.4,path_effects=[pe.Stroke(linewidth=4.6,foreground='white'),pe.Normal()],zorder=5,solid_capstyle='butt')
        belegt=[]
        def frei(x,y,b_,h_,immer=False):
            k_=(x,y,x+b_,y+h_);ok=not any(k_[0]<c[2] and c[0]<k_[2] and k_[1]<c[3] and c[1]<k_[3] for c in belegt)
            if ok or immer:belegt.append(k_)
            return ok or immer
        def im(x,y,r=0):c=y if hoch else x;return u+r<=c<=v-r
        for w in R['wegpunkte']:
            x,y=w['x']/1000,w['y']/1000
            if im(x,y,-1):
                a.plot(x,y,'o' if w['art']!='depot' else 's',ms=7,mfc='white',mec='#111',mew=1.6,zorder=8);t_=f"{w['name'].split(' (')[0].split(', ')[0].replace(' bei ',chr(10)+'bei ')}\nkm {w['km']:.0f}, {w['z']:.0f} m";m_=quer/256*4.7/br_;h_=9*m_*(t_.count(chr(10))+1);w_=max(len(z_) for z_ in t_.split(chr(10)))*3.6*m_+8*m_;best=None
                for li in(0,1):
                    for ob,ab_ in((0,0),(1,0),(0,30),(1,30),(0,62),(1,62),(0,94),(1,94)):      # notfalls weiter weg, dann mit Strich zum Punkt
                        kx=x-w_ if li else x-3*m_;ky=y-h_-ab_*m_ if ob else y-4*m_+ab_*m_;aus_=max(0,kx+w_-(nx*km if hoch else v))+max(0,(0 if hoch else u)-kx)+max(0,ky+h_-(v if hoch else ny*km))*2+max(0,(u if hoch else 0)-ky)*2
                        ub=sum(max(0,min(kx+w_,c[2])-max(kx,c[0]))*max(0,min(ky+h_,c[3])-max(ky,c[1])) for c in belegt)+sum(80*m_*m_ for e in R['wegpunkte'] if kx-6*m_<e['x']/1000<kx+w_+4*m_ and ky-4*m_<e['y']/1000<ky+h_+4*m_ and e is not w)+4*m_*m_*np.count_nonzero((P['x'][::3]/1000>kx)&(P['x'][::3]/1000<kx+w_)&(P['y'][::3]/1000>ky)&(P['y'][::3]/1000<ky+h_));k_=(ub/m_/m_+aus_/m_*60+li*2+ob+ab_*2,li,ob,ab_,kx,ky)
                        if best is None or k_<best:best=k_
                _,li,ob,ab_,kx,ky=best;a.annotate(t_,(x,y),(-11 if li else 11,4+ab_ if ob else -2-ab_),arrowprops=dict(arrowstyle='-',color='#333',lw=.8,shrinkB=4,relpos=(1 if li else 0,0 if ob else 1)) if ab_ else None,textcoords='offset points',fontsize=8,fontweight='bold',ha='right' if li else 'left',va='bottom' if ob else 'top',path_effects=halo,zorder=9);frei(kx,ky,w_,h_,True)
        for w in R['stationen']:
            x,y=w['x']/1000,w['y']/1000
            if im(x,y) and not w['an_der_route']:a.plot(x,y,'^',ms=8,mfc='#d9342b',mec='white',zorder=8);a.annotate(f"{w['name']}\n{w['baujahr']}"+(f" bis {w['abriss']}" if w['abriss'] else ''),(x,y),(-8,-4),textcoords='offset points',ha='right',fontsize=7.6,color='#8f1d17',path_effects=halo,zorder=9);q_=quer/256*4.7/br_;frei(x-65*q_,y-9*q_,69*q_,18*q_,True)
        for o in R['orte']:
            x,y=o['x']/1000,o['y']/1000
            m_=quer/256*4.7/br_;n_=len(o['name'])*2.9*m_
            if im(x,y,.016*quer) and frei(x-n_/2,y-3.5*m_,n_,7*m_):a.text(x,y,o['name'],fontsize=7.6,style='italic',color='#4a3a2c',ha='center',va='center',path_effects=halo,zorder=6)
        a.set_ylim((v,u) if hoch else (ny*km,0));a.set_xlim((0,nx*km) if hoch else (u,v));a.set_xticks([]);a.set_yticks([]);[p.set_color('#aab') for p in a.spines.values()]
        x0,y0=(.03*quer,v-.03*quer) if hoch else (u+.03*quer,ny*km-.03*quer);l_=next(v for v in(1000,500,200,100,50,20,10,5) if v<=min(quer,t)*.3);a.plot([x0,x0+l_],[y0,y0],color='#111',lw=3,zorder=9);a.text(x0+l_/2,y0-.012*min(quer,t),f'{l_} km',ha='center',va='bottom',fontsize=8,path_effects=halo,zorder=9)
    g=[Line2D([],[],color=FA[i%10],lw=3,label=f"{i+1} {e['name']}") for i,e in enumerate(R['abschnitte'])]+[Patch(color=c,label=l) for v,c,l in((1,(.95,.65,.1,.7),'wenige Spalten'),(2,(.9,.3,.05,.8),'viele Spalten'),(3,(.65,0,.05,.95),'sehr viele Spalten')) if (s==v).any()]
    fig.legend(handles=g,loc='lower center',ncol=3 if bb_>9 else 2,fontsize=8.5,frameon=False);fig.suptitle(f"{K['name']}, {K['laenge_km']:.0f} km",fontsize=min(16,bb_*1.55),fontweight='bold',y=1-.12/hf_);fig.text(.5,1-.55/hf_,'Norden ist oben, '+('die Karte ist in Stücke geteilt, ' if n>1 else '')+f'ein Punkt je {res:.0f} m',ha='center',fontsize=9.5,color='#445')
    fig.subplots_adjust(left=.01,right=.99,top=1-.68/hf_,bottom=(1.02 if bb_>9 else 1.3)/hf_,wspace=.02,hspace=.04);fig.savefig(ZI+f"Uebersicht_v{K.get('version',1)}.jpg",dpi=125,pil_kwargs=dict(quality=88));plt.close(fig)
def raum():
    """Blick schräg von oben auf den Ausschnitt aus der Konfig (bild_raum: lat/lon der Mitte als km der Route, Größe, Blickrichtung, Überhöhung)"""
    B={**dict(km=K['laenge_km']/2,groesse_km=120,blick=0,ueberhoehung=8,quer_km=0,laengs_km=0),**KON.get('bild_raum',{})};i=int(np.argmin(abs(P['km']-B['km'])));cx,cy=P['x'][i]+B['quer_km']*1000,P['y'][i]+B['laengs_km']*1000;g=B['groesse_km']*1000;N=620;w=math.radians(B['blick']);u=np.linspace(-.5,.5,N)*g
    U,V=np.meshgrid(u,u);X=cx+U*math.cos(w)-V*math.sin(w);Y=cy+U*math.sin(w)+V*math.cos(w);mx,my=(X/res).astype('f4'),(Y/res).astype('f4');bild=rgb(z,b,B['ueberhoehung']*1.1).astype('f4');Z=cv2.remap(np.nan_to_num(z,nan=0).astype('f4'),mx,my,cv2.INTER_CUBIC,borderValue=0);C=cv2.remap(bild,mx,my,cv2.INTER_LINEAR,borderValue=(1,1,1));Sp=cv2.remap(np.where(s<4,s,0).astype('u1'),mx,my,cv2.INTER_NEAREST);gut=cv2.remap((~np.isnan(z)).astype('u1'),mx,my,cv2.INTER_NEAREST)>0
    for k,f in((1,(.95,.65,.1)),(2,(.9,.3,.05)),(3,(.65,0,.05))):C[Sp==k]=C[Sp==k]*.35+np.array(f)*.65
    BR,HO=1800,1050;e=math.radians(27);D=1.25*g;zm=float(np.median(Z[gut]))
    def pro(U,V,Z):
        h=(Z-zm)*B['ueberhoehung'];tief=D-V*math.cos(e)-h*math.sin(e)*1.0;ho=h*math.cos(e)-V*math.sin(e);f=BR*1.12;return BR/2+U/tief*f,HO*.53-ho/tief*f,tief
    px,py,_=pro(U,V,Z);A=np.zeros((HO,BR,3),'u1');A[:]=np.linspace((206,222,238),(244,247,250),HO)[:,None][...,::-1];pt=np.stack([px,py],-1)*16;pt=pt.astype('i4');Ci=(C[...,::-1]*255).clip(0,255)
    lx,ly=P['x']-cx,P['y']-cy;ru,rv=lx*math.cos(w)+ly*math.sin(w),-lx*math.sin(w)+ly*math.cos(w);inn=(abs(ru)<g/2*.995)&(abs(rv)<g/2*.995);reihe=((rv/g+.5)*(N-1)).astype(int)
    for r in range(N-1):
        for c in range(N-1):
            if gut[r,c] and gut[r+1,c+1]:cv2.fillConvexPoly(A,np.array([pt[r,c],pt[r,c+1],pt[r+1,c+1],pt[r+1,c]]),Ci[r,c].tolist(),cv2.LINE_8,4)
    # was hinter einem Rücken liegt, wird nicht gezeichnet
    rand=np.minimum.accumulate(py[::-1],0)[::-1];sicht=np.ones(len(ru),bool)
    qx,qy,_=pro(ru,rv,P['z']+15);spa=((ru/g+.5)*(N-1)).astype(int).clip(0,N-1)
    for k in np.nonzero(inn)[0]:sicht[k]=qy[k]<=rand[min(N-1,reihe[k]+2),spa[k]]+6
    for br,weiss in((9,True),(5,False)):
        for k in range(len(ru)-1):
            if inn[k] and inn[k+1] and sicht[k]:
                a=next(i for i,e_ in enumerate(R['abschnitte']) if k<e_['punkt_bis']);f=(255,255,255) if weiss else tuple(int(FA[a%10][j:j+2],16) for j in(5,3,1));cv2.line(A,(int(qx[k]),int(qy[k])),(int(qx[k+1]),int(qy[k+1])),f,br,cv2.LINE_AA)
    fig=plt.figure(figsize=(18,10.5),dpi=100);ax=fig.add_axes([0,0,1,1]);ax.imshow(A[...,::-1]);ax.axis('off');ax.set_xlim(0,BR);ax.set_ylim(HO,0);belegt=[]
    for o,art in [(o,'w') for o in R['wegpunkte']]+[(o,'s') for o in R['stationen'] if not o['an_der_route']]+[(o,'o') for o in R['orte'] if o['name'] not in [q['name'] for q in R['wegpunkte']+R['stationen']]]:
        lx,ly=o['x']-cx,o['y']-cy;u_,v_=lx*math.cos(w)+ly*math.sin(w),-lx*math.sin(w)+ly*math.cos(w)
        if abs(u_)>g*.49 or abs(v_)>g*.49:continue
        x,y,_=pro(u_,v_,o['z']);yy=y-34
        while any(abs(x-a)<215 and abs(yy-c)<30 for a,c in belegt):yy-=32
        if not 60<yy<HO:continue
        belegt.append((x,yy));ax.plot([x,x],[y,yy+10],color='#333',lw=1);ax.plot(x,y,{'w':'o','s':'^','o':'.'}[art],ms=8,mfc='white' if art!='s' else '#d9342b',mec='#111');ax.text(x,yy,o['name'],ha='center',va='center',fontsize=12 if art!='o' else 11,fontweight='bold' if art!='o' else 'normal',style='italic' if art=='o' else 'normal',path_effects=halo)
    ax.text(24,38,B.get('titel',K['name']),fontsize=22,fontweight='bold',path_effects=halo);ax.text(24,70,f"Ausschnitt {B['groesse_km']} km, Höhen {B['ueberhoehung']} mal überhöht, Orange und Rot sind Spalten",fontsize=13,color='#334',path_effects=halo);fig.savefig(ZI+'Ausschnitt_3D_v1.jpg',pil_kwargs=dict(quality=88));plt.close(fig)
def profil():
    G=[g for g in K['verzeichnis']['gefahren'] if any(g==t['art'] for a in R['abschnitte'] for t in a['gefahren']) or any(g==t['art'] for t in R['stellen'])];fig,(a,c)=plt.subplots(2,1,figsize=(16,9),sharex=True,gridspec_kw=dict(height_ratios=[1.25,1],hspace=.05));L=K['laenge_km'];lo=max(0,P['z'].min()-120);hi=P['z'].max();sp=hi-lo
    for i,e in enumerate(R['abschnitte']):
        w=np.s_[e['punkt_von']:e['punkt_bis']+1];a.fill_between(P['km'][w],lo,P['z'][w],color=FA[i%10],alpha=.22,lw=0);a.plot(P['km'][w],P['z'][w],color=FA[i%10],lw=2);m=(e['von_km']+e['bis_km'])/2;[x.axvline(e['bis_km'],color='#99a',lw=.8,ls=':') for x in(a,c)]
        import textwrap;a.text(m,hi+sp*.17,'\n'.join(textwrap.wrap(f"{i+1} {e['name']}",max(13,int((e['bis_km']-e['von_km'])/L*118))))+f"\n({e['boden']})",ha='center',va='center',fontsize=8.4,color=FA[i%10],fontweight='bold')
    for w in R['wegpunkte']:a.plot(w['km'],w['z'],'o' if w['art']!='depot' else 's',mfc='white',mec='#111',ms=6,zorder=5);a.annotate(f"{w['z']:.0f} m",(w['km'],w['z']),(0,8),textcoords='offset points',ha='center' if 0<w['km']<L else 'left' if w['km']==0 else 'right',fontsize=8.5,path_effects=halo)
    a.set_ylim(lo,hi+sp*.32);a.set_ylabel('Höhe über dem Meer in m');co=['#f6d58a','#ee9440','#c23a22']
    for k,g in enumerate(G):
        for e in R['abschnitte']:
            for t in e['gefahren']:
                if t['art']==g:c.barh(k,e['bis_km']-e['von_km'],left=e['von_km'],height=.62,color=co[t['stufe']-1],alpha=.55 if g=='spalten' else 1,ec='white',lw=1)
        for t in R['stellen']:
            if t['art']==g:c.barh(k,t['bis_km']-t['von_km'],left=t['von_km'],height=.62,color=co[t['stufe']-1],ec='#222',lw=1.2)
        if g=='spalten':
            for v in(1,2,3):x=P['km'][P['spalten']==v];c.vlines(x,k-.31,k+.31,color=co[v-1] if v>1 else '#b9791b',lw=1.4)
    c.set_yticks(range(len(G)),[K['verzeichnis']['gefahren'][g] for g in G]);c.invert_yaxis();c.set_xlim(0,L);c.set_xlabel('Kilometer ab Start');[x.spines[['top','right']].set_visible(False) for x in(a,c)]
    c.legend(handles=[Patch(color=co[0],label='leicht'),Patch(color=co[1],label='mittel'),Patch(color=co[2],label='schwer'),Patch(fc='white',ec='#222',label='einzelne belegte Stelle'),Line2D([],[],color=co[1],lw=2,label='Spaltenfeld genau an der Linie')],loc='upper center',bbox_to_anchor=(.5,-.13),ncol=5,frameon=False,fontsize=9);fig.suptitle(f"{K['name']}, Höhe und Gefahren je Abschnitt",fontsize=16,fontweight='bold',y=.965);fig.savefig(ZI+'Hoehenprofil_v1.jpg',dpi=110,bbox_inches='tight',pil_kwargs=dict(quality=88));plt.close(fig)
T_=sys.argv[2:] or ['u','r','p']
for a,f in(('u',uebersicht),('r',raum),('p',profil)):
    if a in T_:f()
