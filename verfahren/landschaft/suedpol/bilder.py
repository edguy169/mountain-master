"""Drei Kontrollbilder einer Abenteuerkarte: Übersicht, ein Ausschnitt räumlich, Höhenprofil mit Gefahren.
   python3 bilder.py KURZ      liest nur abenteuer_KURZ im Kartenprojekt (also genau das, was das Spiel bekommt), schreibt nach beispielbilder/muster_KURZ/"""
import sys,os,json,math,numpy as np,cv2
import matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt,matplotlib.patheffects as pe
from matplotlib.lines import Line2D;from matplotlib.patches import Patch
H=os.path.dirname(os.path.abspath(__file__));sys.path[:0]=[H];import format as F
W=os.path.abspath(os.path.join(H,'..','..','..'));kurz=sys.argv[1];O=f'{F.karten()}/abenteuer_{kurz}/';K=json.load(open(O+'karte.json'));R=json.load(open(O+'route.json'));KON=json.load(open(f'{H}/konfig/{kurz}.json'));ZI=f'{W}/beispielbilder/muster_{kurz}/';os.makedirs(ZI,exist_ok=True)
res=K['raster']['res'];z,b,s,q=F.Gelaende(O+'gelaende.mma').bild(K['raster']['nx'],K['raster']['ny']);P={k:np.array(v) for k,v in R['punkte'].items() if k!='n'};plt.rcParams.update({'font.family':['Inter','DejaVu Sans'],'font.size':10})
FA=['#1f5fbf','#0f8f8a','#6b4fc0','#2b7f3a','#b0457e','#8a5a14','#30435c'];BF=dict(zip(K['verzeichnis']['boden'],[(236,242,248),(176,214,236),(122,98,80),(168,152,134),(226,200,150),(94,128,84),(150,164,110),(178,194,128),(208,196,130),(170,120,110),(130,150,130),(120,160,200),(206,222,240),(226,236,244)]))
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
    fig,ax=plt.subplots(*((1,n) if hoch else (n,1)),figsize=((4.7*n,4.7*t/quer+1.4) if hoch else (5.2*t/quer,4.7*n+1.4)),squeeze=False);ax=ax.ravel()
    for k,a in enumerate(ax):
        a.imshow(bild,extent=aus,interpolation='bilinear');spaltenfarbe(a,aus);u,v=k*t,(k+1)*t
        for i,e in enumerate(R['abschnitte']):w=np.s_[e['punkt_von']:e['punkt_bis']+1];a.plot(P['x'][w]/1000,P['y'][w]/1000,color=FA[i%7],lw=2.4,path_effects=[pe.Stroke(linewidth=4.6,foreground='white'),pe.Normal()],zorder=5,solid_capstyle='butt')
        belegt=[]
        def frei(x,y,b_,h_,immer=False):
            k_=(x,y,x+b_,y+h_);ok=not any(k_[0]<c[2] and c[0]<k_[2] and k_[1]<c[3] and c[1]<k_[3] for c in belegt)
            if ok or immer:belegt.append(k_)
            return ok or immer
        def im(x,y,r=0):c=y if hoch else x;return u+r<=c<=v-r
        for w in R['wegpunkte']:
            x,y=w['x']/1000,w['y']/1000
            if im(x,y,-1):a.plot(x,y,'o' if w['art']!='depot' else 's',ms=7,mfc='white',mec='#111',mew=1.6,zorder=8);t_=f"{w['name'].split(' (')[0].replace(' bei ',chr(10)+'bei ')}\nkm {w['km']:.0f}, {w['z']:.0f} m";m_=quer/256;oben=y>v-15 or w['art']=='start';h_=9*m_*(t_.count(chr(10))+1);a.annotate(t_,(x,y),(11,4 if oben else -2),textcoords='offset points',fontsize=8,fontweight='bold',va='bottom' if oben else 'top',path_effects=halo,zorder=9);frei(x-4*m_,y-h_ if oben else y-4*m_,90*m_,h_+4*m_,True)
        for w in R['stationen']:
            x,y=w['x']/1000,w['y']/1000
            if im(x,y) and not w['an_der_route']:a.plot(x,y,'^',ms=8,mfc='#d9342b',mec='white',zorder=8);a.annotate(f"{w['name']}\n{w['baujahr']}"+(f" bis {w['abriss']}" if w['abriss'] else ''),(x,y),(-8,-4),textcoords='offset points',ha='right',fontsize=7.6,color='#8f1d17',path_effects=halo,zorder=9);frei(x-65*quer/256,y-9*quer/256,69*quer/256,18*quer/256,True)
        for o in R['orte']:
            x,y=o['x']/1000,o['y']/1000
            m_=quer/256;n_=len(o['name'])*2.9*m_
            if im(x,y,4) and frei(x-n_/2,y-3.5*m_,n_,7*m_):a.text(x,y,o['name'],fontsize=7.6,style='italic',color='#4a3a2c',ha='center',va='center',path_effects=halo,zorder=6)
        a.set_ylim((v,u) if hoch else (ny*km,0));a.set_xlim((0,nx*km) if hoch else (u,v));a.set_xticks([]);a.set_yticks([]);[p.set_color('#aab') for p in a.spines.values()]
        x0,y0=(8,v-7) if hoch else (u+8,ny*km-7);a.plot([x0,x0+50],[y0,y0],color='#111',lw=3,zorder=9);a.text(x0+25,y0-3,'50 km',ha='center',va='bottom',fontsize=8,path_effects=halo,zorder=9)
    g=[Line2D([],[],color=FA[i%7],lw=3,label=f"{i+1} {e['name']}") for i,e in enumerate(R['abschnitte'])]+[Patch(color=c,label=l) for c,l in(((.95,.65,.1,.7),'wenige Spalten'),((.9,.3,.05,.8),'viele Spalten'),((.65,0,.05,.95),'sehr viele Spalten'))]
    fig.legend(handles=g,loc='lower center',ncol=3,fontsize=8.5,frameon=False);fig.suptitle(f"{K['name']}, {K['laenge_km']} km",fontsize=16,fontweight='bold',y=.992);fig.text(.5,.955,'Norden ist oben, '+('die Karte ist in Stücke geteilt und geht im nächsten Bild weiter, ' if n>1 else '')+f'ein Punkt je {res:.0f} m',ha='center',fontsize=9.5,color='#445')
    fig.subplots_adjust(left=.01,right=.99,top=.945,bottom=.085,wspace=.02,hspace=.04);fig.savefig(ZI+'Uebersicht_v1.jpg',dpi=125,pil_kwargs=dict(quality=88));plt.close(fig)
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
                a=next(i for i,e_ in enumerate(R['abschnitte']) if k<e_['punkt_bis']);f=(255,255,255) if weiss else tuple(int(FA[a%7][j:j+2],16) for j in(5,3,1));cv2.line(A,(int(qx[k]),int(qy[k])),(int(qx[k+1]),int(qy[k+1])),f,br,cv2.LINE_AA)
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
        w=np.s_[e['punkt_von']:e['punkt_bis']+1];a.fill_between(P['km'][w],lo,P['z'][w],color=FA[i%7],alpha=.22,lw=0);a.plot(P['km'][w],P['z'][w],color=FA[i%7],lw=2);m=(e['von_km']+e['bis_km'])/2;[x.axvline(e['bis_km'],color='#99a',lw=.8,ls=':') for x in(a,c)]
        import textwrap;a.text(m,hi+sp*.17,'\n'.join(textwrap.wrap(f"{i+1} {e['name']}",max(13,int((e['bis_km']-e['von_km'])/L*118))))+f"\n({e['boden']})",ha='center',va='center',fontsize=8.4,color=FA[i%7],fontweight='bold')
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
uebersicht();raum();profil()
