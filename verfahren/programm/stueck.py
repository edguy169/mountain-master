"""Ein großes Stück (P312) wird in Einheiten gebaut und danach zusammengesetzt: python3 stueck.py KARTE [einheiten|bau K|alle|zusammen]
Eine Einheit ist das Gelände, von dem aus man bergauf zu einem Berg (oder einer Gruppe von Bergen) kommt. Die Grenzen zwischen den Einheiten liegen
also wie die Grenze des Stücks in den Tälern und in der Mitte der Gletscher, dort enden Felder ohnehin. Jede Einheit rechnet mit 2 km Rand,
damit Steinschlag, Wandnetze und Kanten an der Grenze stimmen. Lawinen, Eisschlag, Spalten und Wechten kommen aus gefahren.py für das ganze Stück."""
import sys,os,json,glob,pickle,math,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','werkzeug'))
from laden import konfig,arbeit,konfigdatei,karten,MASSIVE,P,rechteck
from recherche import recherche
import gestein_karte
def feste_grenze(nr,E,E0):
    """Die Grenze zu einem fertigen Nachbarn (P312) steht fest. Was klippen, zipfel oder grenzreste dort abgegeben haben, kommt zurueck zur naechsten Einheit,
    und im Gebiet des Nachbarn bleibt alles 0. E0 ist der Stand vor dem Verlegen"""
    p=arbeit(nr)+'fest.npy'
    if not os.path.exists(p):return E
    g=np.load(p);E[g]=0;weg=(E0>0)&(E==0)&~g
    if weg.any():
        lab,n=ndi.label(weg,np.ones((3,3)));an=np.zeros(n+1,bool);an[np.unique(lab[ndi.binary_dilation(g,np.ones((3,3)))&weg])]=True;an[0]=False;m=an[lab];E[m]=E0[m]
        print('An der festen Grenze zurueckgeholt',int(m.sum()),'Punkte',flush=True)
    e3=np.ones((3,3),bool);frei=(E==0)&~g;sp=frei&ndi.binary_closing((E>0)|g,np.ones((7,7),bool))      # einzelne Punkte, die zwischen beiden uebrig sind
    if sp.any():
        lab,n=ndi.label(sp,e3);a=np.zeros(n+1,bool);b=np.zeros(n+1,bool);a[np.unique(lab[ndi.binary_dilation(g,e3)&sp])]=True;b[np.unique(lab[ndi.binary_dilation(E>0,e3)&sp])]=True;ok=a&b;ok[0]=False
        for q in range(8):
            m=ok[lab]&(E==0)
            if not m.any():break
            E[m]=ndi.maximum_filter(E,3)[m]
        E[g]=0
    dom=np.load(arbeit(nr)+'dom.npy');neu=np.where(E>0,1,np.where((dom>0)|(E0>0),2,0)).astype('u1')
    if (neu!=dom).any():np.save(arbeit(nr)+'dom_neu.npy',neu);os.replace(arbeit(nr)+'dom_neu.npy',arbeit(nr)+'dom.npy')
    return E
def einheiten(nr):
    """Teilt das Stück: jeder Berg ab einheit_prom Metern Schartenhöhe bekommt sein Gelände. Danach kommt zusammen, was zusammengehört, solange eine Einheit nicht größer als einheit_gross_km2 wird:
      einheiten_gruppen, einheit_zusammen   Berge nach Namen aus der Konfig
      einheit_gruppe_km, einheit_nah_km     Berge, die näher beieinander stehen, mit dem Gelände ihrer Wege bis einheit_nah_km um den Gipfel
      sonst                                 je Berg das Gelände, in dem seine Wege und Orte liegen (abschalten mit einheit_haupt: false)
    Kleine Einheiten (unter einheit_klein_km2) kommen zum Nachbarn mit der längsten gemeinsamen Grenze. Routen über mehrere Einheiten verbindet zusammen()."""
    import grenze
    from skimage.segmentation import watershed
    from pyproj import Transformer
    from recherche import recherche
    K=konfig(nr);A=arbeit(nr);prom=float(K.get('einheit_prom',K.get('einheit_scharte_m',250)));klein=float(K.get('einheit_klein_km2',30));gross=float(K.get('einheit_gross_km2',K.get('einheit_gross',K.get('einheit_km2',110))))
    if K.get('waende') and rechteck(K):prom=klein=gross=1e9;K['einheit_haupt']=False;K['einheit_teilen_km2']=1e9      # Wände von Hand (Yosemite) stünden sonst samt ihren Routen in jeder Einheit noch einmal. Eine kleine Karte bleibt ein Stück
    G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));st=np.load(A+'stueck.npy');x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];zs=ndi.gaussian_filter(z,2);k=3
    zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];M=np.zeros(z.shape,np.int32);n=0
    for (r,c),hz,p in grenze.selbstaendig(zk,prom):
        R,C=r*k+k//2,c*k+k//2;a=zs[max(R-6,0):R+7,max(C-6,0):C+7];i,j=np.unravel_index(a.argmax(),a.shape);R,C=max(R-6,0)+i,max(C-6,0)+j
        if st[R,C]:n+=1;M[R,C]=n
    if n==0:M[np.unravel_index(np.where(st,zs,-1).argmax(),z.shape)]=n=1      # kleiner Ausschnitt ohne selbständigen Berg: eine Einheit
    W=watershed(-zs,M,mask=st);n=int(W.max());fl=lambda:np.bincount(W.ravel(),minlength=n+1)*rg*rg/1e6;T=Transformer.from_crs(4326,K['epsg'],always_xy=True);erste=None
    def zelle(la,lo):
        x,y=T.transform(lo,la);r,c=int((y1-y)/rg),int((x-x0)/rg);return int(W[r,c]) if 0<=r<z.shape[0] and 0<=c<z.shape[1] else 0
    gz={g['name']:(g['lat'],g['lon']) for g in K['gipfel']};gruppen=K.get('einheiten_gruppen') or K.get('einheit_zusammen')
    if gruppen:
        for q,gr in enumerate(gruppen):
            m={zelle(*gz[x]) for x in gr if x in gz}-{0}
            for w in m:W[W==w]=min(m)
            if m and erste is None:erste=min(m)
    elif K.get('einheit_haupt',True):
        R=[D for D in recherche(K) if D['routen']];km=lambda a,b:((a[0]-b[0])**2+((a[1]-b[1])*math.cos(math.radians(a[0])))**2)**.5*111.2;nah=K.get('einheit_nah_km');teile=[]
        for D in R:
            h={}
            for la,lo in [(o['lat'],o['lon']) for o in D.get('orte',[])]+[(p['lat'],p['lon']) for r in D['routen'] for p in r.get('wegpunkte',[])]:
                if nah and km((la,lo),(D['lat'],D['lon']))>nah:continue
                w=zelle(la,lo)
                if w:h[w]=h.get(w,0)+1
            if h:teile.append(((D['lat'],D['lon']),h))
        if K.get('einheit_gruppe_km'):      # Berge, die nah beieinander stehen, gehören zusammen
            gr=[]
            for o,h in teile:
                mit=[g for g in gr if any(km(o,p)<=K['einheit_gruppe_km'] for p in g[0])];neu=([o],dict(h))
                for g in mit:
                    neu[0].extend(g[0]);gr.remove(g)
                    for w,c in g[1].items():neu[1][w]=neu[1].get(w,0)+c
                gr.append(neu)
            teile=gr
        vergeben=set()
        for o,h in sorted(teile,key=lambda q:-sum(q[1].values())):
            F=fl();e=None
            for w in sorted(h,key=lambda w:-h[w]):
                if w in vergeben or not (W==w).any():continue
                if e is None:e=w;vergeben.add(w);continue
                if F[e]+F[w]<=gross and (ndi.binary_dilation(W==e)&(W==w)).any():F[e]+=F[w];W[W==w]=e
            if e is not None and erste is None:erste=e
    def grenzen():
        P=[]
        for a,b in ((W[:,:-1],W[:,1:]),(W[:-1],W[1:])):m=(a!=b)&(a>0)&(b>0);P.append(np.stack([np.minimum(a[m],b[m]),np.maximum(a[m],b[m])],1))
        P=np.concatenate(P).astype(np.int64);u,c=np.unique(P[:,0]*100000+P[:,1],return_counts=True);return u//100000,u%100000,c
    for _ in range(400):      # kleine Einheiten an den Nachbarn mit der längsten gemeinsamen Grenze, solange es nicht zu groß wird
        F=fl();a,b,c=grenzen();fertig=True
        for i in [i for i in np.argsort(F) if 0<F[i]<klein and i>0]:
            m=(a==i)|(b==i)
            if not m.any():continue
            nb=np.where(a[m]==i,b[m],a[m]);o=np.argsort(-c[m]);ziel=next((int(nb[q]) for q in o if F[nb[q]]+F[i]<=gross),None)
            if ziel is None:continue
            W[W==i]=ziel;erste=ziel if erste==i else erste;fertig=False;break
        if fertig:break
    zuviel=float(K.get('einheit_teilen_km2') or 6*float(K['res'])**2);aus_=set()      # mehr als rund 6 Millionen Punkte je Einheit brauchen allein über 3 GB
    for _ in range(20):      # ein einzelner großer Berg (Vulkan) mit weitem Vorland: die Mitte bleibt ganz, das Vorland wird in Sektoren geteilt, die Grenzen laufen in den Rinnen zwischen den Rücken
        F=fl();i=next((int(i) for i in np.argsort(-F) if i>0 and F[i]>zuviel and i not in aus_),None)
        if i is None:break
        aus_.add(i);m=W==i;p=np.unravel_index(np.where(m,zs,-1e9).argmax(),m.shape);rr,cc=np.nonzero(m);d=np.hypot(rr-p[0],cc-p[1])*rg;R0=float(np.sqrt(min(.5*zuviel,.3*F[i])*1e6/np.pi));k_=int(np.ceil((F[i]*1e6-np.pi*R0*R0)/(.6*zuviel*1e6)))
        w=np.degrees(np.arctan2(cc-p[1],-(rr-p[0])))%360;ru=(ndi.gaussian_filter(z,3)-ndi.gaussian_filter(z,25))[m];q=(d>R0*1.35)&(d<R0*1.8);S=np.zeros(z.shape,np.int32);S[rr[d<R0],cc[d<R0]]=1;zahl=np.bincount((w//5).astype(int),minlength=72);sek=np.minimum(np.cumsum(zahl)*k_//max(zahl.sum(),1),k_-1)      # Sektoren mit ungefähr gleich viel Fläche
        for s_ in range(k_):
            g_=np.flatnonzero(q&(sek[(w//5).astype(int)]==s_))
            if len(g_):b_=g_[ru[g_]>0] if (ru[g_]>0).any() else g_;S[rr[b_],cc[b_]]=s_+2      # die Rücken dieses Sektors
        N_=watershed(-zs,S,mask=m);n1=int(W.max());neu=[int(v) for v in np.unique(N_[m]) if v>1]
        for v in neu:n1+=1;W[N_==v]=n1
        print('Einheit mit %.0f km² geteilt in'%F[i],[round(float(x)) for x in fl()[[i]+list(range(n1-len(neu)+1,n1+1))]],flush=True)
        n=int(W.max())
    F=fl();ids=sorted((i for i in np.unique(W) if i>0),key=lambda i:(i!=erste,-F[i]));um=np.zeros(W.max()+1,np.int32)
    for q,i in enumerate(ids):um[i]=q+1
    W=um[W];ne=int(W.max());assert ne<250,'zu viele Einheiten, einheit_prom größer wählen'
    # auf das feine Gitter: jede Einheit weich vergrößert, die größte gewinnt, das gibt glatte Grenzen statt Treppen
    g=json.load(open(A+'gitter.json'));xa,yb,res=g['ziel'][2],g['ziel'][5],g['ziel'][0];h,w=g['form'];dom=np.load(A+'dom.npy');E=np.zeros((h,w),'u1');best=np.zeros((h,w),'f4')
    for e in range(1,ne+1):
        rr,cc=np.nonzero(W==e)
        if not len(rr):continue
        r0,r1,c0,c1=rr.min()-2,rr.max()+3,cc.min()-2,cc.max()+3
        i0=max(0,int((yb-(y1-r0*rg))/res));i1=min(h,int((yb-(y1-r1*rg))/res)+1);j0=max(0,int((x0+c0*rg-xa)/res));j1=min(w,int((x0+c1*rg-xa)/res)+1)
        if i1<=i0 or j1<=j0:continue
        yi=(y1-(yb-(np.arange(i0,i1)+.5)*res))/rg-.5;xj=(xa+(np.arange(j0,j1)+.5)*res-x0)/rg-.5
        v=ndi.map_coordinates(ndi.gaussian_filter((W==e).astype('f4'),1.2),np.meshgrid(yi,xj,indexing='ij'),order=1,mode='constant');t=best[i0:i1,j0:j1];m=v>t;t[m]=v[m];E[i0:i1,j0:j1][m]=e
    E[dom!=1]=0;leer=(dom==1)&(E==0)
    if leer.any():      # Rand, an dem grobe und feine Grenze nicht genau aufeinanderliegen: zur nächsten Einheit
        q=4;kl=E[::q,::q];ix=ndi.distance_transform_edt(kl==0,return_distances=False,return_indices=True);i,j=np.nonzero(leer);E[i,j]=kl[ix[0][i//q,j//q],ix[1][i//q,j//q]]
    E0=E.copy();E=feste_grenze(nr,zipfel(nr,klippen(nr,E)),E0);E=feste_grenze(nr,inseln(E),E0) if os.path.exists(A+'fest.npy') else E
    da=np.unique(E);da=da[da>0];neu_=np.zeros(256,'u1');neu_[da]=np.arange(1,len(da)+1);E=neu_[E];ne=len(da);np.save(A+'einheit.npy',E);fa=np.bincount(E.ravel(),minlength=ne+1)*res*res/1e6;info=[]
    for e in range(1,ne+1):
        rr=np.flatnonzero((E==e).any(1));cc=np.flatnonzero((E==e).any(0));info.append(dict(nr=e,km2=round(float(fa[e]),1),zeilen=[int(rr[0]),int(rr[-1])+1],spalten=[int(cc[0]),int(cc[-1])+1]))
    json.dump(info,open(A+'einheiten.json','w'));print('Fenster km²',[round((min(h,x['zeilen'][1]+500)-max(0,x['zeilen'][0]-500))*(min(w,x['spalten'][1]+500)-max(0,x['spalten'][0]-500))*res*res/1e6) for x in info]);print('Einheiten',ne,'km²',[x['km2'] for x in info],'ohne Einheit',int(((dom==1)&(E==0)).sum()),flush=True);return info
def inseln(E):
    """jede Einheit ist ein einziges Stück (über Kanten verbunden): was abseits liegt, kommt zur Einheit daneben. Wiederholt, bis nichts mehr abseits liegt"""
    ny,nx=E.shape
    for lauf in range(6):
        klein=np.zeros((ny,nx),bool)
        for e in range(1,int(E.max())+1):      # fensterweise, sonst reicht bei grossen Stuecken der Speicher nicht
            ii=np.flatnonzero((E==e).any(1));jj=np.flatnonzero((E==e).any(0))
            if not len(ii):continue
            sl=(slice(ii[0],ii[-1]+1),slice(jj[0],jj[-1]+1));lab,n=ndi.label(E[sl]==e)
            if n>1:gr_=np.bincount(lab.ravel());gr_[0]=0;klein[sl]|=(lab>0)&(lab!=int(gr_.argmax()))
        zahl=int(klein.sum())
        if not zahl:break
        lab,n=ndi.label(klein,np.ones((3,3)));neu=0;ziel=[]
        for q,sl in enumerate(ndi.find_objects(lab),1):
            sl=tuple(slice(max(a_.start-40,0),a_.stop+40) for a_ in sl);k=klein[sl];m=lab[sl]==q;frei=~k&(E[sl]>0)
            if not frei.any():ziel.append((sl,m,None));continue
            ix=ndi.distance_transform_edt(~frei,return_distances=False,return_indices=True);ziel.append((sl,m,E[sl][ix[0][m],ix[1][m]]))
        aus_=0
        for sl,m,v in ziel:
            t=E[sl]
            if v is None or (v==t[m]).all():t[m]=0;aus_+=int(m.sum())      # dazwischen liegt nur Gelaende ausserhalb
            else:t[m]=v
        print('Inseln von Einheiten zur Einheit daneben gelegt:',zahl-aus_,'Punkte, hinter fremdem Gelände, nicht mehr im Stück:',aus_,flush=True);del lab,klein
    return E
def zipfel(nr,E,breit_m=None,nah_m=30.):
    """Die Grenze einer Einheit läuft oft ein paar Meter neben einem Fluss oder See her. Dazwischen bleibt ein Streifen Land, der für ein Feld zu schmal ist.
    Land, das schmaler als 25 m (Konfig zipfel_m) zwischen Wasser und einer Grenze liegt (höchstens 30 m von ihr), kommt deshalb zur Einheit auf der anderen Seite."""
    import cv2
    from pyproj import Transformer
    A=arbeit(nr);K=konfig(nr);res=float(K['res']);gi=json.load(open(A+'gitter.json'));aff=gi['ziel'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);ny,nx=E.shape;o=json.load(open(A+'osm.json'));dom=np.load(A+'dom.npy')
    pl=lambda l:np.array([[(X-aff[2])/aff[0]-.5,(Y-aff[5])/aff[4]-.5] for X,Y in (T.transform(lo,la) for la,lo in l)],np.int32).reshape(-1,1,2);import wasser;W=np.array(wasser.raster(K,A),'u1')
    for f in o.get('wasser_linien',[]) if K.get('wasser_linien',True) else []:
        if f.get('art') in('river',):cv2.polylines(W,[pl(f['linie'])],False,1,3)
    W=W>0;E=E.copy();breit_m=breit_m or float(K.get('zipfel_m',25.));k=int(breit_m/res);kern=np.ones((k,k),'u1');zahl=0
    for e in range(1,int(E.max())+1):
        ii=np.flatnonzero((E==e).any(1));jj=np.flatnonzero((E==e).any(0));sl=(slice(max(ii[0]-8,0),ii[-1]+9),slice(max(jj[0]-8,0),jj[-1]+9));ich=E[sl]==e;land=ich&~W[sl]
        duenn=land&~(cv2.morphologyEx(land.astype('u1'),cv2.MORPH_OPEN,kern)>0);fremd=(~ich)&(dom[sl]>0);nah=cv2.dilate(fremd.astype('u1'),np.ones((2*int(nah_m/res)+1,)*2,'u1'))>0
        am_wasser=cv2.dilate(W[sl].astype('u1'),np.ones((2*k+1,2*k+1),'u1'))>0;weg=duenn&nah&am_wasser
        if not weg.any():continue
        lab,n=ndi.label(weg);an=np.zeros(n+1,bool);rd=cv2.dilate(fremd.astype('u1'),np.ones((3,3),'u1'))>0;an[np.unique(lab[rd&weg])]=True;an[0]=False;weg=an[lab]      # nur Streifen, die wirklich an der Grenze haengen
        if not weg.any():continue
        ix=ndi.distance_transform_edt(~fremd,return_distances=False,return_indices=True);Es=E[sl];Es[weg]=Es[ix[0][weg],ix[1][weg]];zahl+=int(weg.sum())
    print('Schmale Streifen Land zwischen Wasser und einer Grenze zur anderen Seite gelegt:',zahl,'Punkte',flush=True);E=inseln(E)
    neu=np.zeros(E.shape,'u1');neu[dom>0]=2;neu[E>0]=1
    if (neu!=dom).any():np.save(A+'dom_neu.npy',neu);os.replace(A+'dom_neu.npy',A+'dom.npy');print('Rand des Stücks dabei verlegt um',int((neu!=dom).sum()),'Punkte',flush=True)
    return E
def klippen(nr,E,steil=60.,rand_m=30.,band_m=45.):
    """Die Grenze zwischen zwei Einheiten und die Grenze des Stücks folgen dem Talboden. Auf flachem Talboden liegt sie oft genau am Fuß einer Klippe
    oder schneidet eine Schlucht längs durch. Aus so einer Wand wird kein Wandnetz, übrig bleiben einzelne senkrechte Punkte ohne Form.
    Deshalb: jede steile Stelle (ab 60 Grad, mit 30 m Rand für Fuß und Kante), die näher als 45 m an einer Grenze liegt, kommt mit allem, was dort
    zusammenhängt, ganz auf die Seite, auf der ihr größerer Teil liegt. Die Grenze läuft danach am Rand des Steilen entlang. Zwei Durchgänge.
    Einheit 0 ist das Gelände außerhalb des Stücks, auch dessen Grenze wird so verlegt (dom.npy)."""
    A=arbeit(nr);K=konfig(nr);res=float(K['res']);z=np.load(A+'z.npy',mmap_mode='r');ny,nx=E.shape;st=np.zeros((ny,nx),bool);g=math.tan(math.radians(steil));dom=np.load(A+'dom.npy');E=E.copy()
    for r0 in range(0,ny,2000):
        a=max(r0-1,0);b=min(r0+2001,ny);gy,gx=np.gradient(np.asarray(z[a:b],'f4'),res);st[r0:min(r0+2000,ny)]=(np.hypot(gx,gy)>=g)[r0-a:r0-a+min(2000,ny-r0)]
    import cv2      # cv2 braucht nur ein Byte je Punkt
    kr_=cv2.getStructuringElement(cv2.MORPH_CROSS,(3,3));dehn=lambda a,n:cv2.dilate(a.astype('u1'),kr_,iterations=n)>0
    st=dehn(st,int(rand_m/res))&(dom>0);del gx,gy
    for lauf in range(2):
        gr=np.zeros((ny,nx),bool);d=E[:,:-1]!=E[:,1:];gr[:,:-1]|=d;gr[:,1:]|=d;d=E[:-1]!=E[1:];gr[:-1]|=d;gr[1:]|=d;gr&=dom>0
        band=dehn(gr,int(band_m/res))&st;del gr,d;lab,n=ndi.label(band,np.ones((3,3)));gewechselt=0;zahl=0
        if not n:break
        for c,sl in enumerate(ndi.find_objects(lab),1):
            m=lab[sl]==c;e=E[sl][m];h=np.bincount(e)
            if (h>0).sum()<2:continue
            ziel=int(h.argmax());gewechselt+=int((e!=ziel).sum());E[sl][m]=ziel;zahl+=1
        print('Klippen an Grenzen, Durchgang',lauf+1,':',zahl,'steile Stellen ganz auf eine Seite gelegt,',gewechselt,'Punkte gewechselt (%.2f km²)'%(gewechselt*res*res/1e6),flush=True)
        if not gewechselt:break
    # keine Inseln: jede Einheit ist ein Stueck, was abseits liegt, kommt zur Einheit daneben
    E=inseln(E);E[dom==0]=0
    neu=np.zeros(E.shape,'u1');neu[dom>0]=2;neu[E>0]=1;print('Rand des Stücks dabei verlegt um',int((neu!=dom).sum()),'Punkte',flush=True)
    if (neu!=dom).any():np.save(A+'dom_neu.npy',neu);os.replace(A+'dom_neu.npy',A+'dom.npy')
    return E
def lateinisch(p,K):
    """Gipfelname in lateinischer Schrift: der Name selbst, sonst der deutsche oder englische aus OpenStreetMap, sonst die Umschrift der Konfig. Ohne zählt der Gipfel als namenlos"""
    ok=lambda s:s and all(ord(c)<0x370 or 0x1E00<=ord(c)<0x2100 for c in s)
    for k in ('name:en','name'):      # Namen von Hand (Konfig namen), zum Beispiel deutsche für Berge in Arabien
        if p.get(k) in K.get('namen',{}):return K['namen'][p[k]]
    if p.get('name') in K.get('namen_umschrift',{}):return K['namen_umschrift'][p['name']]      # auch andere Schreibweisen, damit Trekkingberge in daten/genehmigungen.json gefunden werden
    n=next((p[k] for k in ('name','name:de','name:en','int_name') if ok(p.get(k))),None)
    return n
def platz(nr,e,was='bau'):
    """Speicher in MB, den der Bau einer Einheit braucht: nach der Zahl der Punkte ihres Fensters (gemessen, siehe BP.md)"""
    K=konfig(nr);rd=2*float(K.get('kachel_rand_km',2))*1000/float(K['res']);q=json.load(open(arbeit(nr)+'einheiten.json'))[e-1];E=np.load(arbeit(nr)+'einheit.npy',mmap_mode='r').shape;return int(500+185*min(q['zeilen'][1]-q['zeilen'][0]+rd,E[0])*min(q['spalten'][1]-q['spalten'][0]+rd,E[1])/1e6)
def nebeneinander(nr,was,L):
    """Baut mehrere Einheiten zugleich, so viele, wie Kerne und Speicher erlauben (sperre.py, auch über mehrere Karten hinweg)"""
    import sperre
    A=arbeit(nr);K=konfig(nr)
    def fertig(a,t):open(A+'zeiten.jsonl','a').write(json.dumps(dict(schritt=was,name=a['name'],sekunden=round(t),mb=a['spitze'],geplant=a['mb']))+'\n')
    return not sperre.viele([dict(name='%s %s %d'%(K['_schluessel'],was,e),befehl=[sys.executable,os.path.abspath(__file__),str(nr),was,str(e)],mb=platz(nr,e),log=A+'%s_%02d.log'%(was,e),fertig=fertig) for e in L])
AUTO=' (aus den echten Routen, stueck.py wandwerte)'
def wandwerte(nr):
    """Seit Schritt 4c beginnen viele Routen an der Hütte, dann liegt weniger als die Hälfte ihrer Felder in der Wand, und die Prüfung zählt sie dort nicht als Route. Führt eine echte Route
    von unten bis oben durch eine Wand und ist leichter als der nach der Steilheit geschätzte Vergleichswert, ist sie nach REGELN Abschnitt 8 Punkt 10 der Vergleichswert.
    Er kommt mit Grund in die Konfig (leichteste_frei, dafür ist sie da). Rückgabe: Einheiten, deren Sperren danach neu gerechnet werden müssen"""
    import re
    A=arbeit(nr);kf=konfigdatei(nr);K=json.load(open(kf,encoding='utf8'));fr=K.setdefault('leichteste_frei',{});gr=K.setdefault('leichteste_frei_grund',{});netz=K.get('leichteste_frei_netz',{});alt=json.dumps(netz,sort_keys=True)
    neu={};namen={};offen=[]
    for e in range(1,len(json.load(open(A+'einheiten.json')))+1):
        E=pickle.load(open(A+'einheit_%02d.pkl'%e,'rb'));F=E['F'];Wg=np.maximum(F['fels'],F['eis']);namen_e={}
        def neuname(n):      # zaehlt wie zusammen()
            if n in namen_e:return namen_e[n]
            b=re.sub(r' \d+$','',n);namen[b]=namen.get(b,0)+1;namen_e[n]=b if namen[b]==1 else '%s %d'%(b,namen[b]);return namen_e[n]
        off={o[0]:(o[3] if len(o)>3 else None) for o in (E.get('gesperrt') or {}).get('offen',[])}
        for wi,w in enumerate(E['W']):
            neuname(w['name']);gl=[neuname(a['name']) for a in w.get('liste',[])];gl=gl[0] if gl else 'e%02d%s'%(e,w['kurz']);k_='e%02d%s'%(e,w['kurz'])
            if w['name'] not in off and w['kurz'] not in off and not (w.get('liste') and w['liste'][0]['name'] in off) and k_ not in netz:continue
            m=np.arange(w['off'],w['off']+w['n']);z0,z1=float(F['zmin'][m].min()),float(F['zmax'][m].max());h=z1-z0;best=None
            for r in E['routen']:
                k=np.array(r['felder'],int)
                if not len(k) or r.get('art')=='ATTEMPT':continue
                q=k[F['wand'][k]==wi+1]
                if len(q) and F['zmin'][q].min()<z0+.15*h and F['zmax'][q].max()>z1-.12*h:
                    v=int(Wg[q].max())
                    if best is None or v<best[0]:best=(v,r['name'],r['ziel'])
            fuehrt=off.get(w['name'],off.get(w['kurz'],off.get(w['liste'][0]['name'] if w.get('liste') else None)));rest=[r['name'] for r in E['routen'] if r['felder'] and (F['wand'][np.array(r['felder'],int)]==wi+1).any()]
            if fuehrt is None and k_ in netz and (best is None or netz[k_]<best[0]):fuehrt=netz[k_]      # beim letzten Mal so gesetzt, bleibt
            if fuehrt is not None and rest and (best is None or fuehrt<best[0]):neu[k_]=(gl,fuehrt,'Die Routen „%s“ führen durch Teile dieser Wand. Der leichteste Weg liegt ganz auf ihren Feldern und auf flachen Absätzen, die so bleiben müssen, seine schwerste Stelle ist %d.'%('“, „'.join(rest[:4]),fuehrt)+AUTO)
            elif best:neu[k_]=(gl,best[0],'Die Route „%s“ führt von unten bis oben durch diese Wand, ihre schwerste Stelle darin ist %d. Sie beginnt weit vor der Wand und hat dort weniger als die Hälfte ihrer Felder, deshalb zählt die Prüfung sie nicht von selbst als Route in der Wand.'%(best[1],best[0])+AUTO)
            elif fuehrt is not None:neu[k_]=(gl,fuehrt,'Durch diese Wand läuft ein Band oder eine Rampe (aus den Laserhöhen gemessen, unter 70 Grad). Der leichteste Weg darüber ist %d, schwerer lässt sich der Fels dort nicht machen, ohne das Gelände zu ändern.'%fuehrt+AUTO)
            else:offen.append((k_,gl,round(h)))
    for n in [n for n,g in gr.items() if g.endswith(AUTO)]:fr.pop(n,None);gr.pop(n)
    for k_,(gl,v,g) in neu.items():fr[gl]=v;gr[gl]=g
    K['leichteste_frei_netz']={k_:v for k_,(gl,v,g) in neu.items()};json.dump(K,open(kf,'w',encoding='utf8'),ensure_ascii=False,indent=1)
    d={k_ for k_ in set(netz)|set(K['leichteste_frei_netz']) if netz.get(k_)!=K['leichteste_frei_netz'].get(k_)};print('Wände mit dem Wert einer echten Route',len(neu),{gl:v for gl,v,g in neu.values()},'ohne durchgehende Route',offen,flush=True)
    return sorted({int(k_[1:3]) for k_ in d})
def grenzreste(nr):
    """Ein duenner Zipfel, mit dem eine Einheit in die naechste ragt, ist fuer ein Feld manchmal zu schmal, und in der eigenen Einheit gibt es dafuer keine Loesung (form.retten).
    Er kommt zur Einheit, die ihn am laengsten beruehrt. Beide Einheiten werden danach neu gebaut (Schritt 4c). Rueckgabe: ob etwas neu zu bauen ist"""
    A=arbeit(nr);E0=np.load(A+'einheit.npy');E=E0.copy();ny,nx=E.shape;inf=json.load(open(A+'einheiten.json'));res=float(konfig(nr)['res']);zahl=0
    for q in inf:
        e=q['nr'];P=pickle.load(open(A+'einheit_%02d.pkl'%e,'rb')).get('grenzreste',[])
        for i,j in P:
            h={}
            for di,dj in ((1,0),(-1,0),(0,1),(0,-1)):
                a=np.clip(i+di,0,ny-1);b=np.clip(j+dj,0,nx-1)
                for x in E0[a,b].tolist():
                    if x!=e:h[x]=h.get(x,0)+1
            if any(x>0 for x in h) or (h and not os.path.exists(A+'fest.npy')):E[i,j]=max((x for x in h if x>0),key=h.get,default=0);zahl+=1      # an der festen Grenze zu einem fertigen Nachbarn kann nichts abgegeben werden
    if not zahl:return False
    E=feste_grenze(nr,inseln(E),E0);d=E!=E0
    if not d.any():return False
    neu=sorted((set(np.unique(E0[d]).tolist())|set(np.unique(E[d]).tolist()))-{0});dom=np.load(A+'dom.npy');dn=np.zeros(E.shape,'u1');dn[dom>0]=2;dn[E>0]=1
    if (dn!=dom).any():np.save(A+'dom_neu.npy',dn);os.replace(A+'dom_neu.npy',A+'dom.npy')
    np.save(A+'einheit_neu.npy',E);os.replace(A+'einheit_neu.npy',A+'einheit.npy')
    for q in inf:
        ii,jj=np.nonzero(E==q['nr']);q['zeilen']=[int(ii.min()),int(ii.max())+1];q['spalten']=[int(jj.min()),int(jj.max())+1];q['km2']=round(len(ii)*res*res/1e6,1)
    json.dump(inf,open(A+'einheiten.json','w'))
    for e in neu:os.remove(A+'einheit_%02d.pkl'%e)
    print('Zipfel an Grenzen zur Einheit daneben gelegt:',zahl,'mit',int(d.sum()),'Punkten, neu zu bauen:',neu,flush=True);return True
def felsfarbe(M):
    """Grundfarbe fuer steilen Fels wie in ausgabe.py"""
    import cv2
    if M.bild is None or not (M.maske&~M.aus).any():return None
    mk=(M.maske&~M.aus).astype('u1');um=(cv2.dilate(mk,np.ones((75,75),'u1'))>0)&~(cv2.dilate(mk,np.ones((9,9),'u1'))>0)&(M.boden==0)&(M.steil>15)&(M.steil<45)&~M.aus
    if um.sum()<=500:return None
    c=np.clip(M.bild[um],0,1);hl=c.mean(1);c=c[hl>=np.percentile(hl,50)];return c.mean(0).tolist(),int(um.sum())
def bau_einheit(nr,e,nur_routen=False):
    """baut eine Einheit und legt das Ergebnis in ~/mm_arbeit/NN/einheit_EE.pkl ab. nur_routen: Felder und Netze bleiben, wie sie sind (roh_EE.pkl vom letzten Bau), nur Routen und Sperren neu"""
    import bau as B,time,resource
    from scipy.spatial import cKDTree
    t0=time.time();roh=arbeit(nr)+'roh_%02d.pkl'%e
    if nur_routen:M,vorher=pickle.load(open(roh,'rb'));t0-=vorher;M.K=konfig(nr);M.__dict__.pop('_rech',None)      # Wegpunkte immer frisch aus Konfig und Recherche
    else:
        M=B.Massiv(nr,einheit=e);M.bauen_form();M.felsfarbe=felsfarbe(M);M.felsfarbe_da=True
        for k in ('bild','n','zlo','zhi','eis','gf','weitab','richt','grat','boden','_rech','_gkarte','turm_eis','pilz','_dichte'):M.__dict__.pop(k,None)      # nur fuer die Form gebraucht
        pickle.dump((M,time.time()-t0),open(roh,'wb'),protocol=4)
    M.bauen_routen();res=M.res;i0,i1,j0,j1=M.fen;dx,dy=j0*res,i0*res
    ids=np.where(M.maske,M.masken_feld,M.lab).astype(np.int32);ids[M.aus]=-1;W=[]
    if M.W:
        alle=np.concatenate([np.stack([w['X'][w['g']],w['Y'][w['g']],w['Z'][w['g']]],1) for w in M.W]);aid=np.concatenate([(w['lab'][w['g']]+w['off']) for w in M.W]).astype(np.uint32);ast=np.concatenate([np.clip(w['steil'][w['g']],0,90) for w in M.W]).astype('u1');baum=cKDTree(alle)
    for w in M.W:
        q={k:w[k] for k in ('name','kurz','nu','nv','ds','dh','h0','s0','off','n','g','lab','wi')};q['X']=(np.nan_to_num(w['X'])+dx).astype('f4');q['Y']=(np.nan_to_num(w['Y'])+dy).astype('f4');q['steil']=np.clip(w['steil'],0,90).astype('u1');q['zmin']=float(w['Z'][w['g']].min());q['zmax']=float(w['Z'][w['g']].max())
        q['mitte']=[round(float(w['X'][w['g']].mean())+dx,1),round(float(w['Y'][w['g']].mean())+dy,1),round(float(w['Z'][w['g']].mean()),1)];q['selbst']=bool(w['W'].get('selbst'));q['liste']=[];g=w['g']
        for a in w['W'].get('ansichten',[{'name':w['name'],'blick_grad':0,'s':[-1e9,1e9]}]):      # Eintrag in der Liste der Waende wie in ausgabe.py, kleine Netze stehen nicht darin
            m=g&(w['sm']>=a['s'][0])&(w['sm']<=a['s'][1])
            if m.any():q['liste'].append(dict(name=a['name'],wand=w['kurz'],mitte=[round(float(w['X'][m].mean())+dx,1),round(float(w['Y'][m].mean())+dy,1),round(float(w['Z'][m].mean()),1)],blick_grad=a['blick_grad'],breite=round(float(a['s'][1]-a['s'][0]) if abs(a['s'][0])<1e8 else w['nu']*w['ds']),hoehe=round(float(w['Z'][m].max()-w['Z'][m].min())),s=a['s']))
        if w.get('zu'):      # Netz rund um einen Turm: die erste Säule steht am Ende noch einmal, sonst bleibt an der Naht ein Spalt
            q['nu']=w['nu']+1
            for k in ('g','lab','X','Y','steil'):q[k]=np.concatenate([q[k],q[k][:,:1]],1)
        q['bild']=M.ansicht_bild(w,baum,aid,ast,ids.astype(np.uint32)) if (q['selbst'] and q['liste']) else None;W.append(q)
    ff=M.felsfarbe;K_=M.K;nadeln=any(w['W'].get('art')=='nadel' for w in M.W);zu_=B.NADEL().unterbau(M) if nadeln else None
    E=dict(einheit=e,z_unter=zu_,ansicht_frei=M.ansicht_frei if nadeln else [],fen=M.fen,n0=int(M.n0),nf=int(M.nf),F=M.F,P=M.P,Pl=M.Pl,Pdz=M.Pdz,ids=ids,maske_bild=M.maske_bild,z_neu=B.KG().unterbau(M) if K_.get('felsen') else None,z_netz=getattr(M,'z_netz',None),W=W,routen=M.routen_out,raus=M.raus,verschoben=M.verschoben,orte=M.orte,dx=dx,dy=dy,felsfarbe=ff,reste=getattr(M,'reste',0),grenzreste=getattr(M,'grenzreste',[]),
        sekunden=round(time.time()-t0),speicher_mb=round(resource.getrusage(resource.RUSAGE_SELF).ru_maxrss/1024),warn=getattr(M,'routen_warn',[]),verdeckt=getattr(M,'verdeckt',[]),geraten=getattr(M,'geraten',[]),gesperrt=getattr(M,'sperren',None))
    pickle.dump(E,open(arbeit(nr)+'einheit_%02d.pkl'%e,'wb'),protocol=4);print('Einheit',e,'fertig: Felder',E['nf'],'davon Gelände',E['n0'],'Wandnetze',len(W),'Routen',len(E['routen']),'Sekunden',E['sekunden'],'Speicher MB',E['speicher_mb'],flush=True)
def routen_verbinden(routen,P,F,raus,verschoben):
    """Eine Route, die durch mehrere Einheiten laeuft, kommt je Einheit als Stueck an (Schritt 4c). Hier werden die Stuecke in ihrer Reihenfolge verbunden, die Luecke an der Grenze
    schliesst der kuerzeste Weg ueber Nachbarfelder. Danach gilt P336: keine zwei Routen am selben Berg mit genau denselben Feldern (sonst Fehler in widerspruch.py)"""
    import heapq
    ord_=np.argsort(np.r_[P[:,0],P[:,1]],kind='stable');a=np.r_[P[:,0],P[:,1]][ord_];b=np.r_[P[:,1],P[:,0]][ord_];st=np.searchsorted(a,np.arange(len(F['z'])+1))
    xyz=np.stack([F['x'],F['y'],F['z']],1).astype('f8')
    def weg(fa,fb):
        if fa==fb:return [fa]
        dist={fa:0.};vor={};q=[(0.,fa)];z_=xyz[fb]
        while q:
            d,f=heapq.heappop(q)
            if f==fb:break
            if d>dist[f]+float(np.linalg.norm(xyz[f]-z_))+1e-6:continue
            for g in b[st[f]:st[f+1]].tolist():
                k=1+(float(F['steil'][g])/40.)**4+(30. if F['wand'][g]>0 else 0.)+(50. if F['art'][g]==3 else 0.);e=dist[f]+k*float(np.linalg.norm(xyz[g]-xyz[f]))
                if e<dist.get(g,1e18):dist[g]=e;vor[g]=f;heapq.heappush(q,(e+float(np.linalg.norm(xyz[g]-z_)),g))
        if fb not in vor:return None
        w=[fb]
        while w[-1]!=fa:w.append(vor[w[-1]])
        return w[::-1]
    gruppe={};folge=[];weg_id={q[0] for q in raus}
    for r in routen:
        if r['id'] in weg_id and not r.get('folgt'):continue
        if r['id'] not in gruppe:folge.append(r['id']);gruppe[r['id']]=[]
        gruppe[r['id']].append(r)
    out=[];zahl=0;luecken=[]
    for i in folge:
        T=gruppe[i]
        if len(T)==1:out.append(T[0]);continue
        T.sort(key=lambda r:r['_t'][0]);zahl+=1;h=max(T,key=lambda r:max(r.get('wert_fels') or 0,r.get('wert_eis') or 0)*1000+len(r['felder']));e=dict(h);k=[];ab=[];li=[];wp=[];ok=True
        for r in T:
            f=list(r['felder']);off=len(k)
            if k:
                w=weg(k[-1],f[0])
                if w is None:ok=False;break
                z_=w[1:-1] if k[-1]!=f[0] else [];luecken.append(len(z_))
                if k[-1]==f[0]:off-=1;k.pop()
                if z_:      # die Felder dazwischen gehoeren zum leichteren der beiden Abschnitte an der Grenze
                    for q_ in z_:li.append([round(float(v),1) for v in xyz[q_]])
                    F['routen'][z_]+=1;k+=z_
                    if ab:ab[-1]['felder_bis']+=len(z_)
                    if ab and max(int(ab[-1].get('fels') or 0),int(ab[-1].get('eis') or 0))>=3 and not ab[-1].get('abseilen'):      # wie in bau.py (Nachtrag 17.12.2026): ein Gehfeld in einem schweren Abschnitt bekommt den Wert, den seine Steilheit hergibt
                        for q_ in z_:
                            if F['art'][q_]!=1:continue
                            st_=int(F['steil'][q_]);kf=2 if st_<30 else 3 if st_<40 else 5;eis_=int(F['boden'][q_]) in (4,5) or F['gletscher'][q_]>0;af=min(int(ab[-1].get('fels') or 0),kf);ae=min(int(ab[-1].get('eis') or 0),kf)
                            if eis_ and ae>0:F['art'][q_]=2;F['eis'][q_]=ae;F['h_eis'][q_]=1;F['baustein'][q_]=4;F['anteil_eis'][q_]=100
                            elif af>0 and not eis_:F['art'][q_]=2;F['fels'][q_]=af;F['h_fels'][q_]=1;F['griffe'][q_]=4 if st_>=30 else 3;F['h_griffe'][q_]=3;F['baustein'][q_]=10;F['boden'][q_]=0
                off=len(k)
            k+=f;li+=r['linie'];wp+=r['wegpunkte'];mit=[dict(a,_j=j) for a,j in zip(r['abschnitte'],r['_j']) if a['felder_bis']>=a['felder_von']];mit.sort(key=lambda a:a['felder_von'])
            for a in mit:
                a['felder_von']+=off;a['felder_bis']+=off
                if ab and ab[-1]['_j']==a['_j'] and a['felder_von']<=ab[-1]['felder_bis']+1 and not a.get('abseilen') and not ab[-1].get('abseilen'):ab[-1]['felder_bis']=a['felder_bis']
                else:ab.append(a)
        if not ok:out+=T[:1] if len(T)==1 else [h];luecken.append(-1);continue
        wo={};k2=[]      # keine Schleifen
        da={a['_j'] for a in ab};ab+=[dict(a,_j=j,felder_von=0,felder_bis=-1) for a,j in zip(h['abschnitte'],h['_j']) if j not in da and a['felder_bis']<a['felder_von']];ab.sort(key=lambda a:(a['felder_von'] if a['felder_bis']>=0 else 10**9,a['_j']))
        for a in ab:a.pop('_j')
        if li[-1]!=T[-1]['linie'][-1]:li.append(T[-1]['linie'][-1])
        abseil=set()
        for a in ab:
            if a.get('abseilen'):abseil|=set(range(a['felder_von'],a['felder_bis']+1))
        zk=np.array([f for n_,f in enumerate(k) if n_ not in abseil]);e.update(felder=k,abschnitte=ab,linie=li,wegpunkte=wp,laenge_m=int(sum(math.dist(p,q) for p,q in zip(li,li[1:]))),hoehenmeter=int(li[-1][2]-li[0][2]),wert_fels=int(F['fels'][zk].max()),wert_eis=int(F['eis'][zk].max()));out.append(e)
    for r in out:
        for k_ in ('_t','_j','_e'):r.pop(k_,None)
    print('Routen aus mehreren Einheiten verbunden',zahl,'Felder in den Luecken',luecken,flush=True)
    da={r['id'] for r in out};fehl=[r for r in out if r.get('folgt') and r['folgt'] not in da]
    for r in fehl:print('   Verweis ohne Ziel',r['name'],r['folgt'],flush=True)
    seh={}
    for r in out:
        if r['felder']:seh.setdefault((r['ziel'],frozenset(r['felder'])),[]).append(r['name'])
    print('Gleiche Routen am selben Berg',[v for v in seh.values() if len(v)>1],flush=True);return out,sorted(set(raus)),sorted(set(verschoben))
def schmale(nr,E):
    """Selten bleibt im Gelände ein einzelnes Feld zu schmal oder zu lang, und pruefen.py sagt dann nein. Es kommt zu dem Nachbarfeld gleicher Art, mit dem es zusammen in die Formregeln passt.
    Felder mit Route, Ort, Grat, Weg oder Wasser bleiben, wie sie sind"""
    import form
    K=konfig(nr);res=float(K['res'])
    if K.get('felsen'):return E
    F=E['F'];n=E['nf'];n0=E['n0'];i0,i1,j0,j1=E['fen'];ids=E['ids'];z=np.asarray(np.load(arbeit(nr)+'z.npy',mmap_mode='r')[i0:i1,j0:j1],'f8');gy,gx=np.gradient(z,res);ar=res*res*np.sqrt(1+gx*gx+gy*gy);g=(ids>=0)&(ids<n0);yy,xx=np.nonzero(g);zg=z[g];ag=ar[g];del z,gy,gx,ar
    zu=lambda l,m:form.masse(*form.summen(l[m],xx[m]*res,yy[m]*res,zg[m],ag[m],n));l=ids[g].astype(np.int64);M=zu(l,np.ones(len(l),bool));fest=np.zeros(n,bool);fest[np.array([f for r in E['routen'] for f in r['felder']]+[o['feld'] for o in E['orte']],int)]=True;frei=(F['grat']==1)|(F['art']==3)|(F['art']==0)|fest;frei[n0:]=True
    um=np.arange(n);P=E['P']
    for f in np.flatnonzero(form.verstoss(M,frei)[0]).tolist():
        if um[f]!=f or (um==f).sum()>1:continue
        kand=[]
        for q in np.unique(np.r_[P[P[:,0]==f,1],P[P[:,1]==f,0]]).tolist():
            if q==f or q>=n0 or frei[q] or um[q]!=q or F['art'][q]!=F['art'][f] or max(F['zmax'][q],F['zmax'][f])-min(F['zmin'][q],F['zmin'][f])>form.HOCH-2:continue
            m=(l==f)|(l==q);N_=zu(np.where(m,q,l),m)
            if not form.verstoss(N_,np.zeros(n,bool))[0][q]:kand.append((float(N_['L'][q]/N_['W'][q]),q))
        if kand:q=min(kand)[1];um[f]=q;F['zmin'][q]=min(F['zmin'][q],F['zmin'][f]);F['zmax'][q]=max(F['zmax'][q],F['zmax'][f]);F['flaeche'][q]+=F['flaeche'][f]
    if (um==np.arange(n)).all():return E
    E=umlegen(E,um,'Zu schmale Felder zum Nachbarfeld gelegt:');P=np.sort(E['P'],1).astype(np.int64);s,ix,wo=np.unique(P[:,0]*E['nf']+P[:,1],return_index=True,return_inverse=True)      # zwei gemeinsame Kanten sind jetzt eine
    if len(s)<len(P):E['Pl']=np.minimum(np.bincount(wo.ravel(),E['Pl'],len(s)),np.iinfo(E['Pl'].dtype).max if E['Pl'].dtype.kind in 'iu' else np.inf).astype(E['Pl'].dtype);E['P']=E['P'][ix];E['Pdz']=E['Pdz'][ix]
    return E
def winzlinge(nr,E):
    """An der festen Grenze zu einem fertigen Nachbarn bleiben manchmal ein bis drei Punkte, die nur ueber Eck am eigenen Gelaende haengen. Sie dem Nachbarn zu geben geht nicht (er ist fertig),
    ein eigenes Feld waere zu klein. Sie gehoeren zu dem Feld, das sie ueber Eck beruehren."""
    E=schmale(nr,E);p=arbeit(nr)+'fest.npy'
    if not os.path.exists(p):return E
    ids=E['ids'];um=np.arange(E['nf']);lab,n=ndi.label(ids>=0);gr=np.bincount(lab.ravel());kl=np.flatnonzero((gr>0)&(gr<=3));kl=kl[kl>0]      # Stuecke, die ueber keine Kante am uebrigen Gelaende haengen
    ort=ndi.find_objects(lab) if len(kl) else []
    for c in kl:
        s_=ort[c-1];sl=(slice(max(s_[0].start-1,0),s_[0].stop+1),slice(max(s_[1].start-1,0),s_[1].stop+1));a=ids[sl];ich=lab[sl]==c;k=a[(a>=0)&~ich];k=k[k<E['n0']]
        if len(k):um[np.unique(a[ich])]=np.bincount(k).argmax()
    return umlegen(E,um,'Winzige Felder an der festen Grenze zum Feld über Eck gelegt:')
def umlegen(E,um,was):
    """Felder zu anderen legen (um: neues Feld je Feld), alle Verweise wandern mit"""
    ids=E['ids'];weg=um!=np.arange(E['nf'])
    if not weg.any():return E
    neu=np.cumsum(~weg)-1;m=neu[um];E=dict(E);E['ids']=np.where(ids>=0,m[np.maximum(ids,0)],-1).astype(np.int32);E['F']={k:a[~weg] for k,a in E['F'].items()};P=m[E['P']];ok=P[:,0]!=P[:,1];E['P']=P[ok];E['Pl']=E['Pl'][ok];E['Pdz']=E['Pdz'][ok];d=int(weg.sum());E['n0']-=d;W=[]
    for w in E['W']:
        w=dict(w,off=w['off']-d)
        if w.get('bild') is not None:b=dict(w['bild']);fb=b['feld'].astype(np.int64);g=fb<E['nf'];fb[g]=m[fb[g]];b['feld']=fb.astype(b['feld'].dtype);w['bild']=b
        W.append(w)
    E['W']=W;E['routen']=[dict(r,felder=[int(m[x]) for x in r['felder']]) for r in E['routen']];E['orte']=[dict(o,feld=int(m[o['feld']])) for o in E['orte']];E['nf']-=d;print(was,d,flush=True);return E
def sandboden(F,G,P,z,res,bild,S,B):
    """Wüste: welche Felder Sand sind. Nur der Boden wird eingetragen, Felder, Werte und Nachbarn bleiben. Loser Sand ist im Satellitenbild deutlich röter (Rot durch Blau ab S.rot)
    als fester Wüstenboden aus Kies, der bleibt Geröll. Schutt am Wandfuß (unter einer Wand und ab S.schutt_ab Grad) bleibt auch Geröll. Ein Feld ist Sand, wenn mehr als die Hälfte Sand ist.
    Eine Dünenflanke, die als Fels eingetragen war, wird nur Sand, wenn man dort geht und sie an ein Sandfeld grenzt. Steiler als 34 Grad hält kein Sand"""
    import cv2
    ny,nx=z.shape;gy,gx=np.gradient(z,res);steil=np.degrees(np.arctan(np.hypot(gx,gy))).astype('f4');del gx,gy;st=ndi.gaussian_filter(steil,15/res);b=cv2.resize(np.asarray(bild[...,[0,2]],'f4'),(nx,ny),interpolation=cv2.INTER_LINEAR)
    rot=ndi.gaussian_filter(b[...,0],2)/np.maximum(ndi.gaussian_filter(b[...,1],2),1e-3);k=cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*int(110/res)+1,)*2);oben=cv2.dilate(np.where(steil>58,z,-1e4).astype('f4'),k)
    schutt=(oben>z+45)&(st>=S['schutt_ab']);m=(rot>S['rot'])&(st<S['steil_bis'])&~schutt;g=G>=0;n=len(F['z']);teil=np.bincount(G[g],m[g],n)/np.maximum(np.bincount(G[g],minlength=n),1);teil[F['wand']>0]=0
    ge,sd=B.BODEN.index('Geröll'),B.BODEN.index('Sand');geh=(F['art']==1)&(F['steil']<=34);sand=geh&(F['boden']==ge)&(teil>.5);kern=int(sand.sum());kand=geh&(F['boden']==0)&(teil>.5)
    for _ in range(20):
        an=np.zeros(n,bool);an[P[sand[P[:,1]],0]]=True;an[P[sand[P[:,0]],1]]=True;neu=kand&an&~sand
        if not neu.any():break
        sand|=neu
    F['boden'][sand]=sd;print('Sand: Felder',int(sand.sum()),'davon vorher Fels',int(sand.sum())-kern,'km²',round(float(F['flaeche'][sand].sum()/1e6),1),'| Geröll bleibt',int((F['boden']==ge).sum()),'km²',round(float(F['flaeche'][F['boden']==ge].sum()/1e6),1),flush=True)
def leer_auf_platte(datei,form):
    """großes Gitter der Feldnummern als Datei statt im Speicher (Karten mit 1 m über viele Kilometer)"""
    G=np.lib.format.open_memmap(datei,'w+',np.int32,form)
    for r in range(0,form[0],1024):G[r:r+1024]=-1
    return G
def index_eintragen(M,e):
    """Eintrag in index.json. Gesucht wird nach dem Ordner, nie nach der Nummer (mehrere Karten haben dieselbe alte Nummer). Fremde Einträge bleiben Zeichen für Zeichen gleich, zwei Karten zugleich stören sich nicht"""
    import fcntl
    os.makedirs(M,exist_ok=True);p=os.path.join(M,'index.json')
    with open(os.path.join('/tmp','mm_index.sperre'),'w') as s:
        fcntl.flock(s,fcntl.LOCK_EX);I=json.load(open(p,encoding='utf8')) if os.path.exists(p) else [];alt=[x for x in I if x['ordner']!=e['ordner']];I=sorted(alt+[e],key=lambda x:(x['nr'],x['ordner']));assert len(I)==len(alt)+1
        json.dump(I,open(p+'.neu','w'),ensure_ascii=False,indent=1);os.replace(p+'.neu',p)
def hoehenhinweise(K):
    q=K.get('hinweise_hoehen') or K.get('hoehen_hinweise') or K.get('hoehen_hinweis') or [h for h in K.get('hinweise',[]) if not h.startswith(('Bild:','Wege'))];q=[q] if isinstance(q,str) else list(q)
    if q:return q
    f=arbeit(K['_schluessel'])+'hoehen_bericht.json';return ['Höhen: %s, %s'%(r['name'],r['lizenz']) for r in json.load(open(f,encoding='utf8')) if r.get('anteil_prozent',1)>0] if os.path.exists(f) else []
def zusammen(nr,nur=None):
    """setzt die Einheiten zum Stück zusammen und schreibt es nach FORMAT.md: Geländefelder aller Einheiten zuerst, dann die Wandfelder;
    Nachbarn über die Grenzen der Einheiten; Nebengipfel (P215); Randlinie und Randfelder (P312); Kacheln nur dort, wo das Stück oder sein Streifen liegt."""
    import bau as B,nebengipfel as NG,packung as PK,cv2,gzip,struct,shutil,re,time
    from pyproj import Transformer
    t0=time.time();K=konfig(nr);A=arbeit(nr);res=float(K['res']);gi=json.load(open(A+'gitter.json'));aff=gi['ziel'];O=os.path.join(MASSIVE,K['ordner'])+'/'
    dom=np.load(A+'dom.npy');EI=np.load(A+'einheit.npy');inf=json.load(open(A+'einheiten.json'));ny,nx=dom.shape;NE=[e for e in range(1,len(inf)+1) if (nur is None or e in nur)]
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True)
    lok=lambda la,lo:(lambda X,Y:(((X-aff[2])/aff[0]-.5)*res,((Y-aff[5])/aff[4]-.5)*res))(*T.transform(lo,la));welt=lambda x,y:TI.transform((x/res+.5)*aff[0]+aff[2],(y/res+.5)*aff[4]+aff[5])[::-1]
    for d in ('gelaende','waende'):
        shutil.rmtree(O+d,ignore_errors=True);os.makedirs(O+d)
    # Satellitenbild ohne Schatten, vor allem anderen, damit der Speicher reicht
    img=None;kb=int(K.get('bild_res',res)/res)
    if os.path.exists(A+'bild.npy'):
        b=np.load(A+'bild.npy').astype('f4',copy=False);zb=np.array(np.load(A+'z.npy',mmap_mode='r')[::kb,::kb][:b.shape[0],:b.shape[1]]);gy,gx=np.gradient(zb,res*kb);del zb;nz=1/np.sqrt(1+gx*gx+gy*gy);sch=np.clip(-gx*nz*.25-gy*nz*.45+nz*.86,0,1);del gx,gy,nz;b/=(.45+.55*ndi.gaussian_filter(sch,2/kb))[...,None];del sch;p995=float(np.percentile(b[::7,::7],99.5))
        img=np.empty(b.shape,'u1')
        if K.get('felsen') and K.get('fels_im_bild'):      # flache Felsköpfe zeigen das Satellitenbild (10 m), dort bekommt es die Farbe des Felsens. Fels ist, was mehr als 4 m über seine Umgebung aufragt
            zk=np.asarray(np.load(A+'z.npy',mmap_mode='r')[:b.shape[0]*kb,:b.shape[1]*kb]).reshape(b.shape[0],kb,b.shape[1],kb).max((1,3));ho=np.clip((zk-ndi.uniform_filter(ndi.minimum_filter(zk,7),5)-4)/4,0,1)[...,None]*float(K['fels_im_bild']);h_=float(K.get('bild_hell',.97));b=(b*h_/p995*(1-ho)+(np.array(K['felsfarbe'],'f4')*.8)**1.25*ho).astype('f4')*p995/h_
        for r0 in range(0,b.shape[0],1024):img[r0:r0+1024]=(np.clip(b[r0:r0+1024]/p995*float(K.get('bild_hell',.97)),0,1)**.8*255).astype('u1')[...,::-1]
        del b
    # 1. Zahlen je Einheit
    zahl={}
    for e in NE:
        zj=A+'einheit_%02d.json'%e
        if not os.path.exists(zj) or os.path.getmtime(zj)<os.path.getmtime(A+'einheit_%02d.pkl'%e):
            E=winzlinge(nr,pickle.load(open(A+'einheit_%02d.pkl'%e,'rb')));json.dump(dict(n0=E['n0'],nf=E['nf'],nw=len(E['W']),sekunden=E['sekunden'],speicher_mb=E['speicher_mb']),open(zj,'w'));del E
        zahl[e]=json.load(open(zj))
    frei_a=[];unter=[];N0=sum(z['n0'] for z in zahl.values());NF=sum(z['nf'] for z in zahl.values());G=np.full((ny,nx),-1,np.int32) if ny*nx<2e8 else leer_auf_platte(A+'felder_gitter.npy',(ny,nx));MB=np.zeros((ny,nx),'u1');raus=[];verschoben=[];F=None;PP=[];PL=[];PZ=[];routen=[];orte=[];wk_alle=[];wl=[];ak_alle=[];dateien=[];adateien=[];avon=[];bilder=[];to=0;wo=N0;wz=0;mb=0;ff=[];namen={};unterbau=[];warn=[];sek=0;spmax=0
    def neuname(n):      # Namen von Waenden sind im ganzen Stueck eindeutig
        if n in namen_e:return namen_e[n]
        b=re.sub(r' \d+$','',n);namen[b]=namen.get(b,0)+1;namen_e[n]=b if namen[b]==1 else '%s %d'%(b,namen[b]);return namen_e[n]
    for e in NE:
        E=winzlinge(nr,pickle.load(open(A+'einheit_%02d.pkl'%e,'rb')));n0,nf=E['n0'],E['nf'];i0,i1,j0,j1=E['fen'];dx,dy=E['dx'],E['dy'];m=np.empty(nf,np.int64);m[:n0]=to+np.arange(n0);m[n0:]=wo+np.arange(nf-n0);namen_e={};sek+=E['sekunden'];spmax=max(spmax,E['speicher_mb'])
        sel=E['ids']>=0;G[i0:i1,j0:j1][sel]=m[E['ids'][sel]];np.maximum(MB[i0:i1,j0:j1],E['maske_bild'],out=MB[i0:i1,j0:j1])
        if F is None:F={k:np.zeros(NF,a.dtype) for k,a in E['F'].items()}
        for k,a in E['F'].items():F[k][m]=a
        F['x'][m]+=dx;F['y'][m]+=dy;w_=E['F']['wand']>0;F['wand'][m[w_]]+=wz
        PP.append(m[E['P']]);PL.append(E['Pl']);PZ.append(E['Pdz'])
        if E['felsfarbe']:ff.append(E['felsfarbe'])
        warn+=E['warn']
        # Wandnetze und Bilder von vorn dieser Einheit in je eine Datei
        wk=[];wb=[];wv=0;ak=[];ab=[];av=0;di=len(dateien);kz=lambda k:'e%02d%s'%(e,k)
        for w in E['W']:
            g=w['g'];off=wo+(w['off']-n0);wk.append(dict(name=neuname(w['name']),kurz=kz(w['kurz']),nu=w['nu'],nv=w['nv'],ds=w['ds'],dh=w['dh'],h0=w['h0'],s0=w['s0'],felder_von=int(off),felder=int(w['n']),von=wv,selbst=w['selbst'],datei=di,einheit=e,ort=w['mitte']))
            fe=np.where(g,w['lab'].astype(np.int64)+off,0xFFFFFFFF);wb.append((w['X'].astype('<f4'),w['Y'].astype('<f4'),g.astype('u1'),fe.astype('<u4'),w['steil'].astype('u1')));wv+=14*g.size
            for a in w.get('liste',[]):
                a=dict(a);a['name']=neuname(a['name']);a['wand']=kz(w['kurz']);wl.append(a)
                if w['bild'] is not None:
                    Bd=w['bild'];fb=Bd['feld'].astype(np.int64);ok=fb<nf;fb[ok]=m[fb[ok]];fb[~ok]=0xFFFFFFFF;a['bild']=len(ak_alle)+len(ak);of=Bd.get('offen')
                    ak.append(dict(name=a['name'],wand=a['wand'],nu=Bd['nu'],nv=Bd['nv'],ds=Bd['ds'],dh=Bd['dh'],h0=Bd['h0'],s0=Bd['s0'],von=av,datei=len(adateien)));ab.append([fb,Bd['steil'],None if of is None else (of[0],of[1],of[2]+i0,of[3]+j0)]);av+=5*fb.size
        if wk:
            d=PK.mmw_packen(wk,wb);fn='waende/netze_%02d.mmw'%e;open(O+fn,'wb').write(d);mb+=len(d);dateien.append(fn);wk_alle+=wk      # MMW3, gepackt (Schritt 4c)
        if ak:bilder.append((e,ak,ab));adateien.append('waende/ansichten_%02d.mmw'%e);avon.append(len(ak_alle));ak_alle+=ak
        frei_a+=E.get('ansicht_frei',[])
        if E.get('z_unter') is not None:unter.append(E['z_unter'])
        if E.get('z_neu') is not None:unterbau.append((E['fen'],E['z_neu'],E.get('z_netz')))      # Klettergarten: Gelände unter den Netzen
        raus+=[tuple(q) for q in E.get('raus',[])];verschoben+=[tuple(q) for q in E.get('verschoben',[])]
        for r in E['routen']:
            r=dict(r);r['_e']=e;r['felder']=[int(m[f]) for f in r['felder']];r['wegpunkte']=[dict(p,x=round(p['x']+dx,1),y=round(p['y']+dy,1)) for p in r['wegpunkte']];r['linie']=[[round(p[0]+dx,1),round(p[1]+dy,1),p[2]] for p in r['linie']]
            if r.get('wand'):r['wand']=kz(r['wand'])
            routen.append(r)
        for o in E['orte']:
            o=dict(o);o['x']=round(float(o['x'])+dx,1);o['y']=round(float(o['y'])+dy,1);o['feld']=int(m[o['feld']]);orte.append(o)
        to+=n0;wo+=nf-n0;wz+=len(E['W']);print('Einheit',e,'eingesetzt',flush=True);del E
    for e,ak,ab in bilder:      # Bilder von vorn: Gelaende jenseits der Grenze einer Einheit bekommt jetzt sein Feld
        bl=[]
        for fb,stl,of in ab:
            if of is not None and len(of[0]):
                gf=G[np.clip(of[2],0,ny-1),np.clip(of[3],0,nx-1)];ok=gf>=0;fb[of[0][ok],of[1][ok]]=gf[ok]
                dr=dom[np.clip(of[2],0,ny-1),np.clip(of[3],0,nx-1)]!=1;fb[of[0][dr&~ok],of[1][dr&~ok]]=0xFFFFFFFE      # Gelaende jenseits der Grenze des Stuecks: zu sehen, aber ohne Feld
            bl.append(fb.astype('<u4').tobytes()+stl.tobytes())
        kj=json.dumps(ak,ensure_ascii=False).encode();d=gzip.compress(b'MMA1'+struct.pack('<I',len(kj))+kj+b''.join(bl),6);open(O+'waende/ansichten_%02d.mmw'%e,'wb').write(d);mb+=len(d)
    # 2. Nachbarn ueber die Grenzen der Einheiten
    qp=[]
    for a_,b_,ea,eb in ((G[:,:-1],G[:,1:],EI[:,:-1],EI[:,1:]),(G[:-1],G[1:],EI[:-1],EI[1:])):
        for r0 in range(0,a_.shape[0],1024):
            a=a_[r0:r0+1024];b=b_[r0:r0+1024];s_=(a>=0)&(b>=0)&(ea[r0:r0+1024]!=eb[r0:r0+1024])&(a!=b)
            if s_.any():qp.append(np.unique(np.stack([np.minimum(a[s_],b[s_]),np.maximum(a[s_],b[s_])],1).astype(np.int64),axis=0))
    Q=np.unique(np.concatenate(qp),axis=0) if qp else np.zeros((0,2),np.int64)
    if len(Q):      # unter einem Wandnetz steht im Raster das naechste Wandfeld: Nachbarn sind zwei Felder nur, wenn zwischen ihnen keine 15 m Hoehe fehlen
        luecke=np.maximum(F['zmin'][Q[:,0]],F['zmin'][Q[:,1]])-np.minimum(F['zmax'][Q[:,0]],F['zmax'][Q[:,1]]);print('Paare ueber Grenzen der Einheiten mit Luecke ueber 15 m, weggelassen',int((luecke>15).sum()),flush=True);Q=Q[luecke<=15]
    dq=[F[k][Q[:,1]].astype('f8')-F[k][Q[:,0]] for k in 'xyz']
    P=np.concatenate(PP+[Q]);Pl=np.concatenate(PL+[np.clip(np.sqrt(dq[0]**2+dq[1]**2+dq[2]**2),1,65535).astype('u2')]);Pdz=np.concatenate(PZ+[np.clip(np.round(dq[2]),-32768,32767).astype('i2')]);print('Paare ueber Grenzen der Einheiten',len(Q),flush=True)
    routen,raus,verschoben=routen_verbinden(routen,P,F,raus,verschoben)
    RW={r['id']:[(p['name'],p['z']) for p in r['wegpunkte']] for D_ in recherche(K) for r in D_['routen']}      # G9: Routen aus mehreren Einheiten hatten ihre Wegpunkte mehrfach und durcheinander, jetzt in der Reihenfolge der Recherche
    for r in routen:
        w_={}
        for p in r['wegpunkte']:w_.setdefault(p['name'],{}).setdefault((round(p['x']),round(p['y'])),p)
        if len(w_)<len(r['wegpunkte']) and r['id'] in RW:      # mehrere Punkte können gleich heißen („Zwischenpunkt“), dann entscheidet die Höhe, und jeder wird nur einmal genommen
            neu_=[]
            for n_,z_ in RW[r['id']]:
                if not w_.get(n_):continue
                k_=min(w_[n_],key=lambda q:abs((w_[n_][q].get('z') or 0)-z_));neu_.append(w_[n_][k_])
                if len(w_[n_])>1:del w_[n_][k_]
            r['wegpunkte']=neu_
    json.dump(dict(raus=raus,verschoben=verschoben),open(A+'routen_bericht.json','w'),ensure_ascii=False,indent=1)
    # 3. Rand des Stuecks (P312): Felder an der Grenze, das Nachbarstueck und (sobald es gebaut ist) das Nachbarfeld
    st=str(K['stueck']);KA=karten();SK={s['nr']:s for g_ in KA['gebiete'] for s in g_['stuecke']};nb=[n_['stueck'] for n_ in SK[st].get('nachbarn',[])]
    rf=[];drin=dom==1
    for sl_a,sl_b in (((slice(None),slice(None,-1)),(slice(None),slice(1,None))),((slice(None),slice(1,None)),(slice(None),slice(None,-1))),((slice(None,-1),slice(None)),(slice(1,None),slice(None))),((slice(1,None),slice(None)),(slice(None,-1),slice(None)))):
        s_=drin[sl_a]&~drin[sl_b]&(G[sl_a]>=0);ii,jj=np.nonzero(s_);oi=ii+(sl_b[0].start or 0)-(sl_a[0].start or 0);oj=jj+(sl_b[1].start or 0)-(sl_a[1].start or 0);rf.append(np.stack([G[sl_a][s_],oi+(sl_a[0].start or 0),oj+(sl_a[1].start or 0)],1))
    for ii,jj,di,dj in ((np.zeros(nx,int),np.arange(nx),-1,0),(np.full(nx,ny-1),np.arange(nx),1,0),(np.arange(ny),np.zeros(ny,int),0,-1),(np.arange(ny),np.full(ny,nx-1),0,1)):      # ein volles Rechteck reicht bis an die Kante des Rasters
        s_=drin[ii,jj]&(G[ii,jj]>=0);rf.append(np.stack([G[ii,jj][s_],ii[s_]+di,jj[s_]+dj],1))
    aff1=list(aff);aff1[2]-=res;aff1[5]+=res;rf=np.concatenate(rf);import nachbar;NB=[nachbar.lesen(sn,aff1,(ny+2,nx+2),K['epsg'],('gebiet','feld')) for sn in nb]      # fertige Nachbarn: das Feld genau auf der anderen Seite der Grenze
    nf_=np.full(len(rf),0xFFFFFFFF,np.uint32);wn=np.zeros(len(rf),np.int64)
    for k,N in enumerate(NB):
        if N is None:continue
        f_=N['feld'][rf[:,1]+1,rf[:,2]+1];s_=(f_!=0xFFFFFFFF)&N['gebiet'][rf[:,1]+1,rf[:,2]+1];nf_[s_]=f_[s_];wn[s_]=k+1
    paare=[(int(rf[i,0]),int(wn[i]),int(nf_[i])) for i in np.flatnonzero(wn)]
    o_=np.lexsort((wn==0,rf[:,0]));rf=rf[o_];nf_=nf_[o_];wn=wn[o_];_,ix=np.unique(rf[:,0],return_index=True);rf=rf[ix];nf_=nf_[ix];wn=wn[ix];la,lo=welt(rf[:,2]*res,rf[:,1]*res);wer=wn.copy()
    hz_={}      # von mehreren Feldern gegenueber zaehlt das mit der laengsten gemeinsamen Grenze
    for f,k,q in paare:hz_.setdefault(f,{}).setdefault((k,q),0);hz_[f][(k,q)]+=1
    for i_,f in enumerate(rf[:,0].tolist()):
        if f in hz_:wer[i_],nf_[i_]=max(hz_[f],key=hz_[f].get)
    best=np.full(len(rf),np.inf)
    for k,sn in enumerate(nb):      # Nachbarn, die es noch nicht gibt: Kasten in daten/karten.json, bei mehreren der mit der naechsten Mitte
        if NB[k] is not None:continue
        g_=SK[sn]['grenzen'];inn=(la>=g_[0])&(la<=g_[2])&(lo>=g_[1])&(lo<=g_[3])&(wn==0);d=(la-(g_[0]+g_[2])/2)**2+((lo-(g_[1]+g_[3])/2)*.69)**2
        s_=inn&(d<best);wer[s_]=k+1;best[s_]=d[s_]
    gebaut=[N is not None for N in NB];del NB
    rec=np.zeros(len(rf),dtype=[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]);rec['feld']=rf[:,0];rec['stueck']=wer;rec['nachbarfeld']=nf_;open(O+'rand.bin','wb').write(rec.tobytes());mb+=rec.nbytes
    gr=json.load(open(A+'grenze.json'))
    c_=max(cv2.findContours(drin.astype('u1'),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE)[0],key=len);c_=cv2.approxPolyDP(c_,12/res,True)[:,0].astype(int);zg_=np.load(A+'z.npy',mmap_mode='r');pl_=[]
    for p,q in zip(c_,np.roll(c_,-1,0)):      # die wirkliche Grenze (auf 12 m genau), mindestens alle 200 m ein Punkt
        n_=max(1,int(np.ceil(np.hypot(*(q-p))*res/200)));pl_+=[p+(q-p)*t/n_ for t in range(n_)]
    pl_.append(pl_[0]);gr['linie']=[[round(float(v),5) for v in welt(x*res,y*res)]+[int(zg_[int(round(y)),int(round(x))])] for x,y in pl_];del zg_
    json.dump(dict(stueck=st,regel=gr.get('regel'),flaeche_km2=round(float(drin.sum())*res*res/1e6,1),flaeche_liste_km2=SK[st].get('km2'),streifen_km=K.get('streifen_m',2000)/1000,linie=gr['linie'],nachbarn=[dict(stueck=sn,name=SK[sn]['name'],gebaut=gebaut[k],felder=int((wer==k+1).sum())) for k,sn in enumerate(nb)],felder_ohne_nachbarstueck=int((wer==0).sum()),felder=len(rf),satz=12,hinweis='Solange ein Nachbarstück nicht gebaut ist, steht als Nachbarfeld 4294967295.'),open(O+'rand.json','w'),ensure_ascii=False)
    print('Randfelder',len(rf),'je Nachbarstueck',np.bincount(wer,minlength=len(nb)+1).tolist(),flush=True)
    np.save(A+'felder_raster.npy',G)      # für ein Nachbarstück, das später hier anschließt
    # 4. Nebengipfel (P215)
    z=np.load(A+'z.npy',mmap_mode='c' if K.get('felsen') else None);
    if K.get('wueste') is True or K.get('sand'):sandboden(F,G,P,z,res,np.load(A+'bild.npy'),dict(dict(rot=2.45,schutt_ab=8.,steil_bis=32.),**(K.get('sand') or {})),B)
    NG.NAME_M=float(K.get('namen_umkreis_m',NG.NAME_M));osm=json.load(open(A+'osm.json'));nam=[(*lok(p['la'],p['lo']),lateinisch(p,K),p.get('ele')) for p in osm['punkte'] if p.get('natural')=='peak' and (p.get('name') or p.get('name:en')) and lateinisch(p,K)]+[(*lok(q['lat'],q['lon']),q['name'],q.get('z')) for q in K.get('namen_dazu',[])];nd_=[(*lok(q['lat'],q['lon']),q['name'],q.get('z')) for q in K.get('gipfel_dazu',[]) if K.get('gipfel_dazu_namen',True) and q.get('name')];nam=nd_+[q for q in nam if not any(q[2]==u[2] and math.hypot(q[0]-u[0],q[1]-u[1])<500 for u in nd_)];hp=[(*lok(q['lat'],q['lon']),q.get('id',q['name']),q['name']) for q in K['gipfel']];hp=[q for q in hp if 0<=q[0]<nx*res and 0<=q[1]<ny*res]
    for o in orte:      # die Hauptgipfel auf den höchsten Punkt im Gelände (20 m um die wahre Stelle aus der Konfig)
        q=next((q for q in hp if q[3]==o['name']),None) if o['art']=='gipfel' else None
        if q is None:continue
        i,j=int(round(q[1]/res)),int(round(q[0]/res));g_=next((g for g in K['gipfel'] if g['name']==o['name']),{})
        for n_ in (4,max(4,int(g_.get('suche_m',0)/res)+1)):      # liegt der höchste Punkt weiter weg (Konfig suche_m), gilt der
            i0,j0=max(i-n_,0),max(j-n_,0);w=np.where(G[i0:i+n_+1,j0:j+n_+1]>=0,z[i0:i+n_+1,j0:j+n_+1],-1e9);a_,b_=np.unravel_index(int(w.argmax()),w.shape)
            if w.max()>o['z']-15:break
        f=int(G[i0+a_,j0+b_])
        if f>=0:o.update(x=float((j0+b_)*res),y=float((i0+a_)*res),feld=f,hoehe_modell=round(float(max(w.max(),F['zmax'][f]))))
    NGL=NG.finden(z,res,drin&(G>=0),nam,hp);ng_out=[]
    for r in NGL:
        f=int(G[r['i'],r['j']]);la_,lo_=welt(r['x'],r['y']);orte.append(dict(art='gipfel',name=r['name'],x=round(r['x'],1),y=round(r['y'],1),z=round(r['z']),feld=f,hoehe_echt=round(r['z']),hoehe_modell=round(float(z[r['i'],r['j']])),baujahr=None,lager=None,quelle='Höhengitter, Name OpenStreetMap' if r['benannt'] else 'Höhengitter',herkunft='belegt',nebengipfel_von=r['von'],schartenhoehe=r['schartenhoehe'],hoehe_karte=r['hoehe_karte']))
        ng_out.append(dict(name=r['name'],hoehe=round(r['z']),lat=round(float(la_),6),lon=round(float(lo_),6),nebengipfel_von=r['von'],schartenhoehe=r['schartenhoehe'],benannt=r['benannt'],feld=f))
    json.dump(ng_out,open(A+'nebengipfel.json','w'),ensure_ascii=False);print('Nebengipfel',len(NGL),'davon mit Namen',sum(r['benannt'] for r in NGL),flush=True)
    # 5. Gelaende: Kacheln nur dort, wo das Stueck oder sein Streifen liegt
    KA_=512;del G,EI,PP,PL,PZ,z;ids=np.load(A+'felder_raster.npy',mmap_mode='r').view(np.uint32);z=np.load(A+'z.npy',mmap_mode='c');nst=PK.stufen_zahl(nx,ny);kb=int(K.get('bild_res',res)/res);bis=max(nst-1-int(math.log2(kb)),0) if K.get('felsen') else max(nst-2,0)
    felsfarbe=None
    if ff:
        c=np.average(np.array([f[0] for f in ff]),axis=0,weights=[f[1] for f in ff]);felsfarbe=[round(float(v),3) for v in np.clip(np.clip(c,0,1)**.92*1.08,0,1)]
    if K.get('felsfarbe'):felsfarbe=K['felsfarbe']      # aus der Konfig geht vor: das Bild (10 m) mischt an kleinen Felsen Wald darunter, und im Schatten liegende Wände wären fast schwarz
    # Gelaende in Stufen (Schritt 4c): fein an Routen, Wegen, Orten, Waenden und im Steilen, sonst grober, Feldnummern je Punkt wie bisher. Kacheln nur ueber dem Stueck und seinem Streifen
    linien=[r['linie'] for r in routen if r.get('linie')];punkte=[(o['x'],o['y']) for o in orte if o.get('art') in ('huette','lager','gipfel','scharte','markant','ort')]
    immer=None
    if os.path.exists(A+'fest.npy'):fe=np.load(A+'fest.npy');k3=np.ones((7,7),'u1');immer=(cv2.dilate(fe.astype('u1'),k3)>0)&(cv2.erode(fe.astype('u1'),k3)==0);del fe      # die Grenze zu einem fertigen Nachbarn steht immer in voller Auflösung, beide Karten haben dort dieselben Eckpunkte
    for (i0_,i1_,j0_,j1_),zn,_ in unterbau:t_=z[i0_:i1_,j0_:j1_];m_=np.abs(zn-t_)>.01;t_[m_]=(np.where(zn>t_+.01,zn,np.minimum(t_,zn)) if K.get('gelaende_heben',True) else np.minimum(t_,zn))[m_]      # gelaende_heben: false, wenn dadurch an niedrigen Felsen Felder zu schmal werden
    for (i0_,i1_,j0_,j1_),zn,zm in unterbau:      # Fenster naher Felsen überlappen sich: was ein Netz am Gelände geändert hat, darf der Nachbar nicht überschreiben
        if zm is not None:t_=z[i0_:i1_,j0_:j1_];t_[zm]=(zn if K.get('gelaende_heben',True) else np.minimum(t_,zn))[zm]
    if unterbau:MA=np.minimum(MB,100)      # die Ansicht soll dort nichts mehr verschieben
    else:MA=MB
    for i_,j_,v_ in unter:z[i_,j_]=v_      # Gelände unter Nadeln (nadel.py)
    if frei_a:
        MA=MA.copy()
        for a_,b_,c_,d_ in frei_a:MA[max(a_,0):b_,max(c_,0):d_]=0      # um eine Nadel zeigt die Ansicht das Gelände ganz gewöhnlich: unter dem Netz liegt es schon tiefer, nach hinten geschoben ließe es daneben helle Schlitze offen
    stufen,vorh,z0,zs,mb_,stz,anteil=B.KG().gelaende_stueckweise(O,z,ids,dom,res,bild=img,bild_bis=bis,bild_kb=kb) if K.get('felsen') else PK.gelaende(O,z,ids,res,F=F,maske=MB,dom=dom,punkte=punkte,linien=linien,da=dom>0,bild=img,bild_bis=bis,bild_kb=kb,immer=immer);mb+=mb_;hat_bild=img is not None;del img
    cv2.imwrite(O+'gelaende/maske.png',MB);cv2.imwrite(O+'gelaende/maske_ansicht.png',(lambda k:MA[:ny//k*k,:nx//k*k].reshape(ny//k,k,nx//k,k).max((1,3)))(int(K.get('maske_ansicht_teiler',2))));cv2.imwrite(O+'gelaende/gebiet.png',drin.astype('u1')*np.uint8(255));zz_=[z[r:r+1024][dom[r:r+1024]>0] for r in range(0,ny,1024)];zmin,zmax=float(min(q.min() for q in zz_ if len(q))),float(max(q.max() for q in zz_ if len(q)));del z,ids,zz_
    # 6. Felder, Nachbarn, Routen, Orte, Kopf
    import stelle;print('Steine enden auf flachem Gletscher:',stelle.steine_beim_bau(F,P,routen,B.recherche(K)),'Felder',flush=True)      # KARTEN-E
    stelle.linien_melden(F,routen,B.recherche(K))
    sp=[];von=0
    for f_ in ('felder.bin','nachbarn.bin','felder.mmf','nachbarn.mmn'):
        if os.path.exists(O+f_):os.remove(O+f_)
    bl=[]
    for k,a in F.items():
        ty={'float32':'f4','uint8':'u1','uint16':'u2','uint32':'u4','int16':'i2'}[str(a.dtype)];sp.append(dict(name=k,typ=ty,von=von));b=a.astype('<'+ty).tobytes();bl.append(b);von+=len(b)
    d=PK.felder_packen(b''.join(bl),sp,int(NF));del bl;open(O+'felder.mmf','wb').write(d);mb+=len(d)      # gepackt (Schritt 4c), entpackt genau wie das alte felder.bin
    gest=gestein_karte.namen(K,A)
    json.dump(dict(n=int(NF),datei='felder.mmf',spalten=sp,verzeichnis=dict(art=B.ART,baustein=B.BAUSTEIN,boden=B.BODEN,gestein=gest,fest=B.FEST,herkunft=B.HERK),huetten={}),open(O+'felder.json','w'),ensure_ascii=False)
    P=np.stack([P.min(1),P.max(1)],1);P,ix=np.unique(P,axis=0,return_index=True);rec=np.zeros(len(P),dtype=[('a','<u4'),('b','<u4'),('l','<u2'),('dz','<i2')]);rec['a']=P[:,0];rec['b']=P[:,1];rec['l']=Pl[ix];dz_=F['z'][P[:,1]].astype('f8')-F['z'][P[:,0]];rec['dz']=np.clip(np.round(dz_),-32768,32767)
    d=PK.nachbarn_packen(rec);open(O+'nachbarn.mmn','wb').write(d);json.dump(dict(n=len(P),satz=12,datei='nachbarn.mmn'),open(O+'nachbarn.json','w'));mb+=len(d)
    json.dump(routen,open(O+'routen.json','w'),ensure_ascii=False);json.dump(orte,open(O+'orte.json','w'),ensure_ascii=False,indent=0);bi=json.load(open(A+'bild.json')) if os.path.exists(A+'bild.json') else {}
    kopf=dict(format=1,nr=K['nr'],name=K['name'],ordner=K['ordner'],art=K.get('art','Massiv'),version=K.get('version',1),epsg=K['epsg'],ursprung=[aff[2]+.5*aff[0],aff[5]+.5*aff[4]],groesse=[(nx-1)*res,(ny-1)*res],zmin=zmin,zmax=zmax,
        halbkugel=K.get('halbkugel','N'),hauptwind_grad=K.get('hauptwind_grad'),baumgrenze=K.get('baumgrenze'),schneegrenze=K.get('schneegrenze'),lawine_breit_m=100,gefahr_stand=11,raster=dict(res=res,nx=nx,ny=ny),
        pyramide=dict(kachel=KA_,format='MMK2',z0=z0,zschritt=zs,stufen=stufen,vorhanden=vorh,gelaende_stufen=dict(anteil=anteil,je_stufe=stz)),bild=dict(res=float(K.get('bild_res',10)),bis_stufe=bis,quelle='Sentinel-2 L2A',datum=str(bi.get('datum',bi.get('zeit','')))[:80]) if hat_bild else None,
        maske='gelaende/maske.png',maske_ansicht='gelaende/maske_ansicht.png',felsfarbe=felsfarbe,stueck=dict(nr=st,gebiet='gelaende/gebiet.png',rand='rand.json',rand_felder='rand.bin',flaeche_km2=round(float(drin.sum())*res*res/1e6,1),einheiten=len(NE),nebengipfel=len(NGL)),
        wandnetze=[w['kurz'] for w in wk_alle],wandnetze_dateien=dateien,ansichten_dateien=adateien,ansichten_von=avon,wandnetze_liste=[dict(kurz=w['kurz'],datei=w['datei'],ort=w['ort'],felder_von=w['felder_von'],felder=w['felder']) for w in wk_alle],waende=wl,felder=int(NF),felder_gelaende=int(N0),routen=len(routen),
        bau=dict(sekunden=int(sek+time.time()-t0),speicher_mb=int(spmax),einheiten=[dict(nr=e,**zahl[e]) for e in NE]),
        quellen=[dict(was='Höhen',name=K.get('hoehen_name','')),*([dict(was='Gletscher',name=K.get('gletscher_name','Randolph Glacier Inventory 6.2 (CC BY 4.0)'))] if K.get('rgi') and not any(q_['was']=='Gletscher' for q_ in K.get('quellen_dazu',[])) else []),dict(was='Bild',name='Sentinel-2 L2A (Copernicus)'),dict(was='Wege, Wasser, Namen',name='OpenStreetMap')]+([dict(was='Gestein',name='Macrostrat (CC BY 4.0), bekannte Berge von Hand')] if os.path.exists(A+'gestein_liste.json') else [])+K.get('quellen_dazu',[]),
        hinweise=hoehenhinweise(K)+['Bild: enthält veränderte Copernicus-Sentinel-Daten','Wege, Wasser, Namen: © OpenStreetMap-Mitwirkende'])
    json.dump(kopf,open(O+'massiv.json','w'),ensure_ascii=False,indent=1)
    eintrag=dict(nr=K['nr'],ordner=K['ordner'],name=K['name'],art=K.get('art','Massiv'),welle=K.get('welle',1),felder=int(NF),routen=len(routen),mb=round(mb/1e6,1),version=K.get('version',1))
    if not K['ordner'].startswith('probe_'):index_eintragen(MASSIVE,eintrag)
    print('geschrieben',O,'MB',round(mb/1e6,1),'Felder',NF,'davon Gelände',N0,'Paare',len(P),'Wandnetze',len(wk_alle),'Routen',len(routen),'Orte',len(orte),'Warnungen',warn,'Sekunden',round(time.time()-t0),flush=True)
if __name__=='__main__':
    nr=sys.argv[1];was=sys.argv[2] if len(sys.argv)>2 else 'alle'
    if was=='einheiten':einheiten(nr)
    if was=='zipfel':
        A=arbeit(nr);E0=np.load(A+'einheit.npy');E=zipfel(nr,E0);d=E!=E0;print('neu zu bauen:',sorted(set(np.unique(E0[d]).tolist())|set(np.unique(E[d]).tolist())));np.save(A+'einheit_neu.npy',E);os.replace(A+'einheit_neu.npy',A+'einheit.npy');inf=json.load(open(A+'einheiten.json'));res=float(konfig(nr)['res'])
        for q in inf:
            ii,jj=np.nonzero(E==q['nr']);q['zeilen']=[int(ii.min()),int(ii.max())+1];q['spalten']=[int(jj.min()),int(jj.max())+1];q['km2']=round(len(ii)*res*res/1e6,1)
        json.dump(inf,open(A+'einheiten.json','w'))
    if was=='klippen':      # an einem schon geteilten Stueck nachtragen: sagt, welche Einheiten neu gebaut werden muessen
        A=arbeit(nr);E0=np.load(A+'einheit.npy');E=klippen(nr,E0);d=E!=E0;neu=sorted(set(np.unique(E0[d]).tolist())|set(np.unique(E[d]).tolist()));np.save(A+'einheit_neu.npy',E);os.replace(A+'einheit_neu.npy',A+'einheit.npy');inf=json.load(open(A+'einheiten.json'));res=float(konfig(nr)['res'])
        for q in inf:
            ii,jj=np.nonzero(E==q['nr']);q['zeilen']=[int(ii.min()),int(ii.max())+1];q['spalten']=[int(jj.min()),int(jj.max())+1];q['km2']=round(len(ii)*res*res/1e6,1)
        json.dump(inf,open(A+'einheiten.json','w'));print('neu zu bauen:',neu)
    if was=='bau':bau_einheit(nr,int(sys.argv[3]))
    if was=='routen':      # nur Routen und Sperren neu, Felder bleiben: eine Einheit oder alle
        import subprocess
        if len(sys.argv)>3:bau_einheit(nr,int(sys.argv[3]),True)
        else:
            for e in range(1,len(json.load(open(arbeit(nr)+'einheiten.json')))+1):
                q=subprocess.run([sys.executable,os.path.abspath(__file__),str(nr),'routen',str(e)],stdout=open(arbeit(nr)+'routen_%02d.log'%e,'w'),stderr=subprocess.STDOUT);print('Einheit',e,'Routen' if q.returncode==0 else 'FEHLER',flush=True)
    if was=='wandwerte':print('neu zu rechnen (routen):',wandwerte(nr))
    if was=='steine':      # nur der Steinschlag neu (Felder und Netze bleiben), danach 'routen' laufen lassen
        import bau as B
        for e in range(1,len(json.load(open(arbeit(nr)+'einheiten.json')))+1):
            rf=arbeit(nr)+'roh_%02d.pkl'%e;M,sek_=pickle.load(open(rf,'rb'));N=B.Massiv(nr,einheit=e);N.gelaende();N.W=M.W;N.steinlast();M.R=N.R;M.stein_felder();M.R=None;pickle.dump((M,sek_),open(rf,'wb'),protocol=4);print('Einheit',e,'Steinschlag neu, Anteil Stufe 0 bis 3',np.round(np.bincount(M.F['gefahr_stein'],minlength=4)/M.nf,3).tolist(),flush=True);del M,N
    if was=='massivliste':      # Nebengipfel als Ziele in daten/massivliste.json (P215), frühere Einträge dieses Stücks werden ersetzt (wie nachtrag.py)
        import re,unicodedata
        p=os.path.join(P,'daten','massivliste.json');M=json.load(open(p,encoding='utf8'));m=next(x for x in M if x["nr"]==konfig(nr).get("massivliste_nr",konfig(nr)["nr"]));st=konfig(nr)['stueck'];m['ziele']=[z for z in m['ziele'] if not (z.get('nebengipfel_von') and z.get('stueck')==st)]
        for g in json.load(open(arbeit(nr)+'nebengipfel.json')):
            slug=re.sub(r'[^A-Z0-9]+','_',unicodedata.normalize('NFKD',g['name']).encode('ascii','ignore').decode().upper()).strip('_');m['ziele'].append(dict(id='NEBEN_%s_%s_%d'%(st.replace('.','_'),slug,g['hoehe']),name=g['name'],hoehe=float(g['hoehe']),wichtig='C',routen=0,lat=g['lat'],lon=g['lon'],koord='gut',neu=True,nebengipfel_von=g['nebengipfel_von'],schartenhoehe=g['schartenhoehe'],benannt=g['benannt'],stueck=st))
        open(p,'w',encoding='utf8').write(json.dumps(M,ensure_ascii=False,indent=0)+'\n');print('Ziele jetzt',len(m['ziele']))
    if was=='zusammen':zusammen(nr,[int(x) for x in sys.argv[3].split(',')] if len(sys.argv)>3 else None)
    if was=='alle':      # jede Einheit in einem eigenen Lauf, damit der Speicher reicht; fertige werden übersprungen (außer mit 'neu')
        neu='neu' in sys.argv;A=arbeit(nr);alle_=lambda:range(1,len(json.load(open(A+'einheiten.json')))+1)
        for runde in range(6):      # Zipfel an den Grenzen wechseln die Einheit, dann werden nur die betroffenen noch einmal gebaut
            L=[e for e in alle_() if neu or not os.path.exists(A+'einheit_%02d.pkl'%e)];neu=False
            if L and not nebeneinander(nr,'bau',L):sys.exit(1)
            if konfig(nr).get('felsen') or not grenzreste(nr):break
        for runde in range(0 if konfig(nr).get('felsen') else 4):      # Wände, durch die eine echte Route führt, richten sich nach ihr
            L=wandwerte(nr)
            if not L:break
            if not nebeneinander(nr,'routen',L):sys.exit(1)
