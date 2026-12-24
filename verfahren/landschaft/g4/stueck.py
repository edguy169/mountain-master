"""Ein großes Stück (P312) wird in Einheiten gebaut und danach zusammengesetzt: python3 verfahren/stueck.py NN [einheiten|bau K|alle|zusammen]
Eine Einheit ist das Gelände, von dem aus man bergauf zu einem Berg (oder einer Gruppe von Bergen) kommt. Die Grenzen zwischen den Einheiten liegen
also wie die Grenze des Stücks in den Tälern und in der Mitte der Gletscher, dort enden Felder ohnehin. Jede Einheit rechnet mit 2 km Rand,
damit Steinschlag, Wandnetze und Kanten an der Grenze stimmen. Lawinen, Eisschlag, Spalten und Wechten kommen aus gefahren.py für das ganze Stück."""
import sys,os,json,glob,pickle,math,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
from laden import konfig,arbeit,recherche_dateien,nachbar
def einheiten(nr,prom=250,klein=30.,gross=110.):
    import grenze
    from skimage.segmentation import watershed
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));st=np.load(A+'stueck.npy');x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];zs=ndi.gaussian_filter(z,2);k=3
    zk=ndi.maximum_filter(zs,k)[k//2::k,k//2::k];P=grenze.selbstaendig(zk,prom);M=np.zeros(z.shape,np.int32);n=0
    for (r,c),hz,p in P:
        R,C=r*k+k//2,c*k+k//2;a=zs[max(R-6,0):R+7,max(C-6,0):C+7];i,j=np.unravel_index(a.argmax(),a.shape);R,C=max(R-6,0)+i,max(C-6,0)+j
        if st[R,C]:n+=1;M[R,C]=n
    W=watershed(-zs,M,mask=st);fl=lambda:np.bincount(W.ravel(),minlength=n+1)*rg*rg/1e6
    # Einheit mit den recherchierten Bergen: alles, wo ein Wegpunkt oder Ort der Recherche liegt, ist eine Einheit
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);pk=[]
    je=[]
    for f in recherche_dateien(K):
        D=json.load(open(f,encoding='utf8'));korr={(q['name'],q.get('z')):q for q in K.get('wegpunkte_korrektur',[])}
        for p in D.get('orte',[])+[p for r_ in D.get('routen',[]) for p in r_.get('wegpunkte',[])]:
            q=korr.get((p['name'],p['z']))
            if q:p['lat'],p['lon']=q['lat'],q['lon']
        je.append([(o['lat'],o['lon']) for o in D.get('orte',[])]+[(p['lat'],p['lon']) for r in D.get('routen',[]) for p in r.get('wegpunkte',[])]);pk+=[(o['lat'],o['lon']) for o in D.get('orte',[])]+[(p['lat'],p['lon']) for r in D.get('routen',[]) for p in r.get('wegpunkte',[])]
    fest=set()
    for la,lo in pk:
        x,y=T.transform(lo,la);r,c=int((y1-y)/rg),int((x-x0)/rg)
        if 0<=r<z.shape[0] and 0<=c<z.shape[1] and W[r,c]>0:fest.add(int(W[r,c]))
    # Eine Einheit je recherchiertem Berg statt einer für alle: hier liegen die Berge bis 80 km auseinander. Was ein Berg braucht und aneinandergrenzt, kommt zusammen, bis höchstens 170 km².
    # Routen über mehrere Einheiten setzt routen_verbinden zusammen
    if fest and K.get('einheit_je_berg'):
        for P_ in je:
            w_=[]
            for la,lo in P_:
                x,y=T.transform(lo,la);r,c=int((y1-y)/rg),int((x-x0)/rg)
                if 0<=r<z.shape[0] and 0<=c<z.shape[1] and W[r,c]>0:w_.append(int(W[r,c]))
            if not w_:continue
            e=max(set(w_),key=w_.count)
            for q in sorted(set(w_)-{e},key=lambda v:-w_.count(v)):
                F=fl();m=W==e;n_=W==q
                if F[e]+F[q]<=170 and n_.any() and (ndi.binary_dilation(m)&n_).any():W[n_]=e
        fest=set()
    if fest:
        e=min(fest)
        for q in fest:W[W==q]=e
    def grenzen():
        P_=[]
        for a,b in ((W[:,:-1],W[:,1:]),(W[:-1],W[1:])):
            m=(a!=b)&(a>0)&(b>0);P_.append(np.stack([np.minimum(a[m],b[m]),np.maximum(a[m],b[m])],1))
        P_=np.concatenate(P_).astype(np.int64);u,c=np.unique(P_[:,0]*100000+P_[:,1],return_counts=True);return u//100000,u%100000,c
    for _ in range(400):      # kleine Einheiten an den Nachbarn mit der längsten gemeinsamen Grenze, solange es nicht zu groß wird
        F=fl();a,b,c=grenzen();kl=[i for i in np.argsort(F) if 0<F[i]<klein and i>0]
        fertig=True
        for i in kl:
            m=(a==i)|(b==i)
            if not m.any():continue
            nb=np.where(a[m]==i,b[m],a[m]);cc=c[m];o=np.argsort(-cc);ziel=next((int(nb[q]) for q in o if F[nb[q]]+F[i]<=gross),None)
            if ziel is None:continue
            W[W==i]=ziel;fertig=False;break
        if fertig:break
    ids=[i for i in np.unique(W) if i>0];um=np.zeros(W.max()+1,np.int32);haupt=min(fest) if fest else None;rest=[i for i in ids if i!=haupt];rest.sort(key=lambda i:-fl()[i])
    for q,i in enumerate(([haupt] if haupt else [])+rest):um[i]=q+1
    W=um[W];ne=int(W.max())
    # auf das feine Gitter: jede Einheit weich vergrößert, die größte gewinnt, das gibt glatte Grenzen statt Treppen
    g=json.load(open(A+'gitter.json'));xa,yb,res=g['ziel'][2],g['ziel'][5],g['ziel'][0];h,w=g['form'];dom=np.load(A+'dom.npy');E=np.zeros((h,w),'u1');best=np.zeros((h,w),'f4')
    for e in range(1,ne+1):
        rr,cc=np.nonzero(W==e);r0,r1,c0,c1=rr.min()-2,rr.max()+3,cc.min()-2,cc.max()+3
        i0=max(0,int((yb-(y1-r0*rg))/res));i1=min(h,int((yb-(y1-r1*rg))/res)+1);j0=max(0,int((x0+c0*rg-xa)/res));j1=min(w,int((x0+c1*rg-xa)/res)+1)
        if i1<=i0 or j1<=j0:continue
        yi=(y1-(yb-(np.arange(i0,i1)+.5)*res))/rg-.5;xj=(xa+(np.arange(j0,j1)+.5)*res-x0)/rg-.5
        v=ndi.map_coordinates(ndi.gaussian_filter((W==e).astype('f4'),1.2),np.meshgrid(yi,xj,indexing='ij'),order=1,mode='constant');t=best[i0:i1,j0:j1];m=v>t;t[m]=v[m];E[i0:i1,j0:j1][m]=e
    E[dom!=1]=0;leer=(dom==1)&(E==0)
    if leer.any():      # Rand, an dem grobe und feine Grenze nicht genau aufeinanderliegen: zur nächsten Einheit
        q=4;kl=E[::q,::q];ix=ndi.distance_transform_edt(kl==0,return_distances=False,return_indices=True);i,j=np.nonzero(leer);E[i,j]=kl[ix[0][i//q,j//q],ix[1][i//q,j//q]]
    del best,dom;E=am_nachbarn(nr,K,A,E,lambda E:zipfel(nr,klippen(nr,E)));dom=np.load(A+'dom.npy',mmap_mode='r');np.save(A+'einheit.npy',E);fa=np.bincount(E.ravel(),minlength=ne+1)*res*res/1e6;info=[]
    for e in range(1,ne+1):
        rr=np.flatnonzero((E==e).any(1));cc=np.flatnonzero((E==e).any(0));info.append(dict(nr=e,km2=round(float(fa[e]),1),zeilen=[int(rr[0]),int(rr[-1])+1],spalten=[int(cc[0]),int(cc[-1])+1]))
    json.dump(info,open(A+'einheiten.json','w'));print('Einheiten',ne,'km²',[x['km2'] for x in info],'ohne Einheit',int(((dom==1)&(E==0)).sum()),flush=True);return info
def am_nachbarn(nr,K,A,E,f):
    """Neben einem schon gebauten Nachbarstück darf sich die Grenze nicht mehr verschieben: dort bleibt sie, wie sie war"""
    N=nachbar(K,A,'dom.npy')
    if N is None:return f(E)
    import cv2
    N=N==1;nah=cv2.dilate(N.astype('u1'),np.ones((61,61),'u1'))>0;E0=E.copy();E=f(E);z=nah&((E0==0)!=(E==0));E[z]=E0[z];E[N]=0;print('Grenze zum gebauten Nachbarstück festgehalten:',int(z.sum()),'Punkte',flush=True)
    E=inseln(E);dn=np.zeros(E.shape,'u1');dom=np.load(A+'dom.npy');dn[dom>0]=2;dn[E>0]=1;np.save(A+'dom_neu.npy',dn);os.replace(A+'dom_neu.npy',A+'dom.npy');return E
def inseln(E):
    """jede Einheit ist ein einziges Stück (über Kanten verbunden): was abseits liegt, kommt zur Einheit daneben. Wiederholt, bis nichts mehr abseits liegt"""
    ny,nx=E.shape
    for lauf in range(6):
        klein=np.zeros((ny,nx),bool)
        for e in range(1,int(E.max())+1):
            m_=E==e;ii=np.flatnonzero(m_.any(1));jj=np.flatnonzero(m_.any(0))
            if not len(ii):continue
            sl=(slice(ii[0],ii[-1]+1),slice(jj[0],jj[-1]+1));lab,n=ndi.label(m_[sl]);del m_
            if n>1:gr_=np.bincount(lab.ravel());gr_[0]=0;klein[sl]|=(lab>0)&(lab!=int(gr_.argmax()))
        if not klein.any():break
        alt=E[klein].copy();E1=E.copy();lab,n=ndi.label(klein,np.ones((3,3)))      # nur im Umkreis jeder Insel gerechnet, ein großes Stück passt sonst nicht in den Speicher
        for c,(si,sj) in enumerate(ndi.find_objects(lab),1):
            for rd in (30,200,1500):
                q=(slice(max(si.start-rd,0),si.stop+rd),slice(max(sj.start-rd,0),sj.stop+rd));da=(E[q]>0)&~klein[q]
                if da.any():break
            else:continue
            ix=ndi.distance_transform_edt(~da,return_distances=False,return_indices=True);m_=lab[q]==c;E1[q][m_]=E[q][ix[0][m_],ix[1][m_]]
        E[:]=E1;del E1,lab;print('Inseln von Einheiten zur Einheit daneben gelegt:',int(klein.sum()),'Punkte',flush=True)
        if (E[klein]==alt).all():      # liegt nur noch Gelaende ausserhalb des Stuecks dazwischen, gehoert die Insel nicht mehr zum Stueck
            E[klein]=0;print('Inseln hinter Gelände außerhalb des Stücks aus dem Stück genommen:',int(klein.sum()),'Punkte',flush=True)
    return E
def zipfel(nr,E,breit_m=25.,nah_m=30.):
    """Die Grenze einer Einheit läuft oft ein paar Meter neben einem Fluss oder See her. Dazwischen bleibt ein Streifen Land, der für ein Feld zu schmal ist.
    Land, das schmaler als 25 m zwischen Wasser und einer Grenze liegt (höchstens 30 m von ihr), kommt deshalb zur Einheit auf der anderen Seite."""
    import cv2
    from pyproj import Transformer
    A=arbeit(nr);K=konfig(nr);res=float(K['res']);gi=json.load(open(A+'gitter.json'));aff=gi['ziel'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);ny,nx=E.shape;o=json.load(open(A+'osm.json'));dom=np.load(A+'dom.npy')
    pl=lambda l:np.array([[(X-aff[2])/aff[0]-.5,(Y-aff[5])/aff[4]-.5] for X,Y in (T.transform(lo,la) for la,lo in l)],np.int32).reshape(-1,1,2);W=np.zeros((ny,nx),'u1')
    for f in o.get('wasser_flaechen',[]):cv2.fillPoly(W,[pl(f)],1)
    for f in o.get('wasser_linien',[]):
        if f.get('art') in('river',):cv2.polylines(W,[pl(f['linie'])],False,1,3)
    W=W>0;E=E.copy();k=int(breit_m/res);kern=np.ones((k,k),'u1');zahl=0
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
def nebeneinander(nr,was,L,speicher=6400):
    """Baut mehrere Einheiten gleichzeitig, eine je Kern und nur so viele, wie in den Speicher passen (rund 215 MB je Million Punkte ihres Fensters)"""
    import subprocess,time
    A=arbeit(nr);rd=2*float(konfig(nr).get('kachel_rand_km',2))*1000/float(konfig(nr)['res']);km={q['nr']:(q['zeilen'][1]-q['zeilen'][0]+rd)*(q['spalten'][1]-q['spalten'][0]+rd)/1e6 for q in json.load(open(A+'einheiten.json'))};mb=lambda e:100+215*km[e];L=sorted(L,key=lambda e:-km[e]);laeuft={};gut=True
    while L or laeuft:
        for e,p in list(laeuft.items()):
            if p.poll() is not None:print('Einheit',e,was if p.returncode==0 else 'FEHLER %d'%p.returncode,flush=True);gut&=p.returncode==0;del laeuft[e]
        while L and len(laeuft)<(os.cpu_count() or 1):
            e=next((e for e in L if not laeuft or sum(mb(x) for x in laeuft)+mb(e)<=speicher),None)
            if e is None:break
            L.remove(e);laeuft[e]=subprocess.Popen([sys.executable,os.path.abspath(__file__),str(nr),was,str(e)],stdout=open(A+'%s_%02d.log'%(was,e),'w'),stderr=subprocess.STDOUT,env=dict(os.environ,OMP_NUM_THREADS='1'))
        time.sleep(1)
    return gut
AUTO=' (aus den echten Routen, stueck.py wandwerte)'
def wandwerte(nr):
    """Seit Schritt 4c beginnen viele Routen an der Hütte, dann liegt weniger als die Hälfte ihrer Felder in der Wand, und die Prüfung zählt sie dort nicht als Route. Führt eine echte Route
    von unten bis oben durch eine Wand und ist leichter als der nach der Steilheit geschätzte Vergleichswert, ist sie nach REGELN Abschnitt 8 Punkt 10 der Vergleichswert.
    Er kommt mit Grund in die Konfig (leichteste_frei, dafür ist sie da). Rückgabe: Einheiten, deren Sperren danach neu gerechnet werden müssen"""
    import re
    A=arbeit(nr);kf=os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(nr));K=json.load(open(kf,encoding='utf8'));fr=K.setdefault('leichteste_frei',{});gr=K.setdefault('leichteste_frei_grund',{});netz=K.get('leichteste_frei_netz',{});alt=json.dumps(netz,sort_keys=True)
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
            if h:E[i,j]=max((x for x in h if x>0),key=h.get,default=0);zahl+=1
    if not zahl:return False
    E=inseln(E);d=E!=E0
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
    if nur_routen:M,vorher=pickle.load(open(roh,'rb'));t0-=vorher;M.K=konfig(nr)
    else:
        M=B.Massiv(nr,einheit=e);M.bauen_form();M.felsfarbe=felsfarbe(M);M.felsfarbe_da=True
        for k in ('bild','n','zlo','zhi','eis','gf','weitab','richt','grat','boden','_rech','turm_eis','pilz','_gk'):M.__dict__.pop(k,None)      # nur fuer die Form gebraucht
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
        q['bild']=M.ansicht_bild(w,baum,aid,ast,ids.astype(np.uint32)) if (q['selbst'] and q['liste']) else None;W.append(q)
    ff=M.felsfarbe
    E=dict(einheit=e,fen=M.fen,n0=int(M.n0),nf=int(M.nf),F=M.F,P=M.P,Pl=M.Pl,Pdz=M.Pdz,ids=ids,maske_bild=M.maske_bild,W=W,routen=M.routen_out,raus=M.raus,verschoben=M.verschoben,orte=M.orte,dx=dx,dy=dy,felsfarbe=ff,reste=getattr(M,'reste',0),grenzreste=getattr(M,'grenzreste',[]),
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
def zusammen(nr,nur=None):
    """setzt die Einheiten zum Stück zusammen und schreibt es nach FORMAT.md: Geländefelder aller Einheiten zuerst, dann die Wandfelder;
    Nachbarn über die Grenzen der Einheiten; Nebengipfel (P215); Randlinie und Randfelder (P312); Kacheln nur dort, wo das Stück oder sein Streifen liegt."""
    import ausgabe as AU,bau as B,nebengipfel as NG,packung as PK,cv2,gzip,struct,shutil,re,time
    from pyproj import Transformer
    t0=time.time();K=konfig(nr);A=arbeit(nr);res=float(K['res']);gi=json.load(open(A+'gitter.json'));aff=gi['ziel'];O=os.path.join(H,'..','..','..','massive',K['ordner'])+'/'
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
        for r0 in range(0,b.shape[0],1024):img[r0:r0+1024]=(np.clip(b[r0:r0+1024]/p995*.97,0,1)**.8*255).astype('u1')[...,::-1]
        del b
    # 1. Zahlen je Einheit
    zahl={}
    for e in NE:
        zj=A+'einheit_%02d.json'%e
        if not os.path.exists(zj) or os.path.getmtime(zj)<os.path.getmtime(A+'einheit_%02d.pkl'%e):
            E=pickle.load(open(A+'einheit_%02d.pkl'%e,'rb'));json.dump(dict(n0=E['n0'],nf=E['nf'],nw=len(E['W']),sekunden=E['sekunden'],speicher_mb=E['speicher_mb']),open(zj,'w'));del E
        zahl[e]=json.load(open(zj))
    N0=sum(z['n0'] for z in zahl.values());NF=sum(z['nf'] for z in zahl.values());G=np.full((ny,nx),-1,np.int32);MB=np.zeros((ny,nx),'u1');raus=[];verschoben=[];F=None;PP=[];PL=[];PZ=[];routen=[];orte=[];wk_alle=[];wl=[];ak_alle=[];dateien=[];adateien=[];avon=[];bilder=[];to=0;wo=N0;wz=0;mb=0;ff=[];namen={};warn=[];sek=0;spmax=0
    def neuname(n):      # Namen von Waenden sind im ganzen Stueck eindeutig
        if n in namen_e:return namen_e[n]
        b=re.sub(r' \d+$','',n);namen[b]=namen.get(b,0)+1;namen_e[n]=b if namen[b]==1 else '%s %d'%(b,namen[b]);return namen_e[n]
    for e in NE:
        E=pickle.load(open(A+'einheit_%02d.pkl'%e,'rb'));n0,nf=E['n0'],E['nf'];i0,i1,j0,j1=E['fen'];dx,dy=E['dx'],E['dy'];m=np.empty(nf,np.int64);m[:n0]=to+np.arange(n0);m[n0:]=wo+np.arange(nf-n0);namen_e={};sek+=E['sekunden'];spmax=max(spmax,E['speicher_mb'])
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
    routen,raus,verschoben=routen_verbinden(routen,P,F,raus,verschoben);json.dump(dict(raus=raus,verschoben=verschoben),open(A+'routen_bericht.json','w'),ensure_ascii=False,indent=1)
    # 3. Rand des Stuecks (P312): Felder an der Grenze, das Nachbarstueck und (sobald es gebaut ist) das Nachbarfeld
    st=str(K['stueck']);KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));SK={s['nr']:s for g_ in KA['gebiete'] for s in g_['stuecke']};nb=[n_['stueck'] for n_ in SK[st].get('nachbarn',[])]
    rf=[];drin=dom==1
    for sl_a,sl_b in (((slice(None),slice(None,-1)),(slice(None),slice(1,None))),((slice(None),slice(1,None)),(slice(None),slice(None,-1))),((slice(None,-1),slice(None)),(slice(1,None),slice(None))),((slice(1,None),slice(None)),(slice(None,-1),slice(None)))):
        s_=drin[sl_a]&~drin[sl_b]&(G[sl_a]>=0);ii,jj=np.nonzero(s_);oi=ii+(sl_b[0].start or 0)-(sl_a[0].start or 0);oj=jj+(sl_b[1].start or 0)-(sl_a[1].start or 0);rf.append(np.stack([G[sl_a][s_],oi+(sl_a[0].start or 0),oj+(sl_a[1].start or 0)],1))
    rf=np.concatenate(rf);NG_=nachbar(K,A,'felder_raster.npy') if K.get('grenze',{}).get('nachbar_gebaut') else None
    if NG_ is not None:      # Randfelder am gebauten Nachbarn zuerst, sie merken sich das Feld auf der anderen Seite
        ND=nachbar(K,A,'dom.npy');nf_=np.where(ND[np.clip(rf[:,1],0,ny-1),np.clip(rf[:,2],0,nx-1)]==1,NG_[np.clip(rf[:,1],0,ny-1),np.clip(rf[:,2],0,nx-1)].astype(np.int64),-1);o_=np.argsort(nf_<0,kind='stable');rf=rf[o_];nf_=nf_[o_];del NG_,ND
    else:nf_=np.full(len(rf),-1,np.int64)
    _,ix=np.unique(rf[:,0],return_index=True);rf=rf[ix];nf_=nf_[ix];la,lo=welt(rf[:,2]*res,rf[:,1]*res);wer=np.zeros(len(rf),np.int64)
    for k,sn in enumerate(nb):      # welches Nachbarstueck liegt draussen: sein Kasten in daten/karten.json, bei mehreren das mit der naechsten Mitte
        g_=SK[sn]['grenzen'];inn=(la>=g_[0])&(la<=g_[2])&(lo>=g_[1])&(lo<=g_[3]);d=(la-(g_[0]+g_[2])/2)**2+((lo-(g_[1]+g_[3])/2)*.69)**2
        if k==0:best=np.full(len(rf),np.inf)
        s_=inn&(d<best);wer[s_]=k+1;best[s_]=d[s_]
    rec=np.zeros(len(rf),dtype=[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]);rec['feld']=rf[:,0];rec['stueck']=wer;rec['nachbarfeld']=0xFFFFFFFF;gb_={}
    if (nf_>=0).any():
        k_=nb.index(str(konfig(K['grenze']['nachbar_gebaut'])['stueck']))+1;gb_[k_]=True;wer[wer==k_]=0;wer[nf_>=0]=k_;rec['stueck']=wer;rec['nachbarfeld'][nf_>=0]=nf_[nf_>=0]
    open(O+'rand.bin','wb').write(rec.tobytes());mb+=rec.nbytes
    gr=json.load(open(A+'grenze.json'));json.dump(dict(stueck=st,regel=gr.get('regel'),flaeche_km2=round(float(drin.sum())*res*res/1e6,1),flaeche_liste_km2=SK[st].get('km2'),streifen_km=2,linie=gr['linie'],nachbarn=[dict(stueck=sn,name=SK[sn]['name'],gebaut=bool(gb_.get(k+1)),felder=int((wer==k+1).sum())) for k,sn in enumerate(nb)],felder_ohne_nachbarstueck=int((wer==0).sum()),felder=len(rf),satz=12,hinweis='Solange ein Nachbarstück nicht gebaut ist, steht als Nachbarfeld 4294967295.'),open(O+'rand.json','w'),ensure_ascii=False)
    print('Randfelder',len(rf),'je Nachbarstueck',np.bincount(wer,minlength=len(nb)+1).tolist(),flush=True)
    np.save(A+'felder_raster.npy',G)      # für ein Nachbarstück, das später hier anschließt
    # 4. Nebengipfel (P215)
    z=np.load(A+'z.npy');osm=json.load(open(A+'osm.json'));nam=[(*lok(p['la'],p['lo']),p['name'],p.get('ele')) for p in osm['punkte'] if p.get('natural')=='peak' and p.get('name')];hp=[(*lok(q['lat'],q['lon']),q['id'],q['name']) for q in K['gipfel']];hp=[q for q in hp if 0<=q[0]<nx*res and 0<=q[1]<ny*res]
    for o in orte:      # die Hauptgipfel auf den höchsten Punkt im Gelände (20 m um die wahre Stelle aus der Konfig)
        q=next((q for q in hp if q[3]==o['name']),None) if o['art']=='gipfel' else None
        if q is None:continue
        i,j=int(round(q[1]/res)),int(round(q[0]/res));w=np.where(G[i-4:i+5,j-4:j+5]>=0,z[i-4:i+5,j-4:j+5],-1e9);a_,b_=np.unravel_index(int(w.argmax()),w.shape);f=int(G[i-4+a_,j-4+b_])
        if f>=0:o.update(x=float((j-4+b_)*res),y=float((i-4+a_)*res),feld=f,hoehe_modell=round(float(max(w.max(),F['zmax'][f]))))
    NGL=NG.finden(z,res,drin&(G>=0),nam,hp);ng_out=[]
    for r in NGL:
        f=int(G[r['i'],r['j']]);la_,lo_=welt(r['x'],r['y']);orte.append(dict(art='gipfel',name=r['name'],x=round(r['x'],1),y=round(r['y'],1),z=round(r['z']),feld=f,hoehe_echt=round(r['z']),hoehe_modell=round(float(F['zmax'][f])),baujahr=None,lager=None,quelle='Höhengitter, Name OpenStreetMap' if r['benannt'] else 'Höhengitter',herkunft='belegt',nebengipfel_von=r['von'],schartenhoehe=r['schartenhoehe'],hoehe_karte=r['hoehe_karte']))
        ng_out.append(dict(name=r['name'],hoehe=round(r['z']),lat=round(float(la_),6),lon=round(float(lo_),6),nebengipfel_von=r['von'],schartenhoehe=r['schartenhoehe'],benannt=r['benannt'],feld=f))
    json.dump(ng_out,open(A+'nebengipfel.json','w'),ensure_ascii=False);print('Nebengipfel',len(NGL),'davon mit Namen',sum(r['benannt'] for r in NGL),flush=True)
    # 5. Gelaende: Kacheln nur dort, wo das Stueck oder sein Streifen liegt
    KA_=AU.KACHEL;del G,EI,PP,PL,PZ,z;ids=np.load(A+'felder_raster.npy',mmap_mode='r').view(np.uint32);z=np.load(A+'z.npy',mmap_mode='r');nst=PK.stufen_zahl(nx,ny);bis=max(nst-2,0)
    felsfarbe=None
    if ff:
        c=np.average(np.array([f[0] for f in ff]),axis=0,weights=[f[1] for f in ff]);felsfarbe=[round(float(v),3) for v in np.clip(np.clip(c,0,1)**.92*1.08,0,1)]
    # Gelaende in Stufen (Schritt 4c): fein an Routen, Wegen, Orten, Waenden und im Steilen, sonst grober, Feldnummern je Punkt wie bisher. Kacheln nur ueber dem Stueck und seinem Streifen
    linien=[r['linie'] for r in routen if r.get('linie')];punkte=[(o['x'],o['y']) for o in orte if o.get('art') in ('huette','lager','gipfel','scharte','markant','ort')]
    stufen,vorh,z0,zs,mb_,stz,anteil=PK.gelaende(O,z,ids,res,F=F,maske=MB,dom=dom,punkte=punkte,linien=linien,da=dom>0,bild=img,bild_bis=bis,bild_kb=kb);mb+=mb_;hat_bild=img is not None;del img
    cv2.imwrite(O+'gelaende/maske.png',MB);cv2.imwrite(O+'gelaende/maske_ansicht.png',MB[:ny//2*2,:nx//2*2].reshape(ny//2,2,nx//2,2).max((1,3)));cv2.imwrite(O+'gelaende/gebiet.png',(drin*255).astype('u1'));zmin,zmax=float(z[dom>0].min()),float(z[dom>0].max());del z,ids
    # 6. Felder, Nachbarn, Routen, Orte, Kopf
    sp=[];von=0
    for f_ in ('felder.bin','nachbarn.bin','felder.mmf','nachbarn.mmn'):
        if os.path.exists(O+f_):os.remove(O+f_)
    bl=[]
    for k,a in F.items():
        ty={'float32':'f4','uint8':'u1','uint16':'u2','uint32':'u4','int16':'i2'}[str(a.dtype)];sp.append(dict(name=k,typ=ty,von=von));b=a.astype('<'+ty).tobytes();bl.append(b);von+=len(b)
    d=PK.felder_packen(b''.join(bl),sp,int(NF));del bl;open(O+'felder.mmf','wb').write(d);mb+=len(d)      # gepackt (Schritt 4c), entpackt genau wie das alte felder.bin
    gest=json.load(open(A+'gestein_liste.json')) if os.path.exists(A+'gestein_liste.json') else [K['gestein']['standard']]+([K['gestein']['linie']['nord']] if K['gestein'].get('linie') else [])+[f['gestein'] for f in K['gestein'].get('flaechen',[])]
    json.dump(dict(n=int(NF),datei='felder.mmf',spalten=sp,verzeichnis=dict(art=B.ART,baustein=B.BAUSTEIN,boden=B.BODEN,gestein=gest,fest=B.FEST,herkunft=B.HERK),huetten={}),open(O+'felder.json','w'),ensure_ascii=False)
    P=np.stack([P.min(1),P.max(1)],1);P,ix=np.unique(P,axis=0,return_index=True);rec=np.zeros(len(P),dtype=[('a','<u4'),('b','<u4'),('l','<u2'),('dz','<i2')]);rec['a']=P[:,0];rec['b']=P[:,1];rec['l']=Pl[ix];dz_=F['z'][P[:,1]].astype('f8')-F['z'][P[:,0]];rec['dz']=np.clip(np.round(dz_),-32768,32767)
    d=PK.nachbarn_packen(rec);open(O+'nachbarn.mmn','wb').write(d);json.dump(dict(n=len(P),satz=12,datei='nachbarn.mmn'),open(O+'nachbarn.json','w'));mb+=len(d)
    json.dump(routen,open(O+'routen.json','w'),ensure_ascii=False);json.dump(orte,open(O+'orte.json','w'),ensure_ascii=False,indent=0);bi=json.load(open(A+'bild.json')) if os.path.exists(A+'bild.json') else {}
    kopf=dict(format=1,nr=K['nr'],name=K['name'],ordner=K['ordner'],art=K.get('art','Massiv'),version=1,epsg=K['epsg'],ursprung=[aff[2]+.5*aff[0],aff[5]+.5*aff[4]],groesse=[(nx-1)*res,(ny-1)*res],zmin=zmin,zmax=zmax,
        halbkugel=K.get('halbkugel','N'),hauptwind_grad=K.get('hauptwind_grad'),baumgrenze=K.get('baumgrenze'),schneegrenze=K.get('schneegrenze'),raster=dict(res=res,nx=nx,ny=ny),
        pyramide=dict(kachel=KA_,format='MMK2',z0=z0,zschritt=zs,stufen=stufen,vorhanden=vorh,gelaende_stufen=dict(anteil=anteil,je_stufe=stz)),bild=dict(res=float(K.get('bild_res',10)),bis_stufe=bis,quelle='Sentinel-2 L2A',datum=str(bi.get('datum',bi.get('zeit','')))[:80]) if hat_bild else None,
        maske='gelaende/maske.png',maske_ansicht='gelaende/maske_ansicht.png',felsfarbe=felsfarbe,stueck=dict(nr=st,gebiet='gelaende/gebiet.png',rand='rand.json',rand_felder='rand.bin',flaeche_km2=round(float(drin.sum())*res*res/1e6,1),einheiten=len(NE),nebengipfel=len(NGL)),
        wandnetze=[w['kurz'] for w in wk_alle],wandnetze_dateien=dateien,ansichten_dateien=adateien,ansichten_von=avon,wandnetze_liste=[dict(kurz=w['kurz'],datei=w['datei'],ort=w['ort'],felder_von=w['felder_von'],felder=w['felder']) for w in wk_alle],waende=wl,felder=int(NF),felder_gelaende=int(N0),routen=len(routen),
        bau=dict(sekunden=int(sek+time.time()-t0),speicher_mb=int(spmax),einheiten=[dict(nr=e,**zahl[e]) for e in NE]),
        quellen=[dict(was='Höhen',name=K.get('hoehen_name','')),dict(was='Gletscher',name=K.get('gletscher_name','Randolph Glacier Inventory 7')),dict(was='Bild',name='Sentinel-2 L2A (Copernicus)'),dict(was='Wege, Wasser, Namen',name='OpenStreetMap')]+([dict(was='Gestein',name='Macrostrat (CC BY 4.0), bekannte Berge von Hand')] if os.path.exists(A+'gestein_liste.json') else []),
        hinweise=[K.get('hoehen_hinweis','Höhen: © swisstopo (swissALTI3D)'),'Bild: enthält veränderte Copernicus-Sentinel-Daten','Wege, Wasser, Namen: © OpenStreetMap-Mitwirkende'])
    json.dump(kopf,open(O+'massiv.json','w'),ensure_ascii=False,indent=1)
    ixf=os.path.join(H,'..','..','..','massive','index.json');I=json.load(open(ixf)) if os.path.exists(ixf) else [];I=[e for e in I if e['nr']!=K['nr']]
    I.append(dict(nr=K['nr'],ordner=K['ordner'],name=K['name'],art=K.get('art','Massiv'),welle=K.get('welle',1),felder=int(NF),routen=len(routen),mb=round(mb/1e6,1),version=1));I.sort(key=lambda e:e['nr']);json.dump(I,open(ixf,'w'),ensure_ascii=False,indent=1)
    print('geschrieben',O,'MB',round(mb/1e6,1),'Felder',NF,'davon Gelände',N0,'Paare',len(P),'Wandnetze',len(wk_alle),'Routen',len(routen),'Orte',len(orte),'Warnungen',warn,'Sekunden',round(time.time()-t0),flush=True)
def nachbar_eintragen(nr,nr2):
    """Stück nr2 ist jetzt gebaut und schließt an nr an: in rand.json und rand.bin von nr stehen danach die Felder auf der anderen Seite. An den Feldern selbst ändert sich nichts"""
    K,K2=konfig(nr),konfig(nr2);A,A2=arbeit(nr),arbeit(nr2);O=os.path.join(H,'..','..','..','massive',K['ordner'])+'/';rec=np.frombuffer(open(O+'rand.bin','rb').read(),[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]).copy();RJ=json.load(open(O+'rand.json'));k=next(i for i,q in enumerate(RJ['nachbarn']) if q['stueck']==K2['stueck'])+1
    g=json.load(open(A+'gitter.json'));h=json.load(open(A2+'gitter.json'));r=g['ziel'][0];dj=int(round((h['ziel'][2]-g['ziel'][2])/r));di=int(round((g['ziel'][5]-h['ziel'][5])/r));G=np.load(A+'felder_raster.npy',mmap_mode='r');G2=np.load(A2+'felder_raster.npy',mmap_mode='r');ny,nx=G.shape;n2,m2=G2.shape;i0,i1,j0,j1=max(di-1,0),min(di+n2+1,ny),max(dj-1,0),min(dj+m2+1,nx);a=np.array(G[i0:i1,j0:j1]);b=np.full(a.shape,-1,np.int32);p0,p1,q0,q1=max(i0,di),min(i1,di+n2),max(j0,dj),min(j1,dj+m2);b[p0-i0:p1-i0,q0-j0:q1-j0]=G2[p0-di:p1-di,q0-dj:q1-dj];M={}
    assert not ((a>=0)&(b>=0)).any(),'beide Stücke haben dieselben Zellen'
    for x,y in ((a[:,:-1],b[:,1:]),(a[:,1:],b[:,:-1]),(a[:-1],b[1:]),(a[1:],b[:-1])):
        m=(x>=0)&(y>=0)
        for f,v in zip(x[m].tolist(),y[m].tolist()):M.setdefault(f,v)
    rec['stueck'][rec['stueck']==k]=0;pos={int(f):i for i,f in enumerate(rec['feld'])};fehlt=[f for f in M if f not in pos]
    for f,v in M.items():
        if f in pos:rec['stueck'][pos[f]]=k;rec['nachbarfeld'][pos[f]]=v
    open(O+'rand.bin','wb').write(rec.tobytes());RJ['nachbarn'][k-1].update(gebaut=True,felder=int((rec['stueck']==k).sum()));RJ['felder_ohne_nachbarstueck']=int((rec['stueck']==0).sum());json.dump(RJ,open(O+'rand.json','w'),ensure_ascii=False);print('Randfelder von',K['stueck'],'an',K2['stueck'],int((rec['stueck']==k).sum()),'ohne Eintrag am Rand',len(fehlt),flush=True)
if __name__=='__main__':
    nr=int(sys.argv[1]);was=sys.argv[2] if len(sys.argv)>2 else 'alle'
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
    if was=='nachbar':nachbar_eintragen(nr,int(sys.argv[3]))
    if was=='wandwerte':print('neu zu rechnen (routen):',wandwerte(nr))
    if was=='steine':      # nur der Steinschlag neu (Felder und Netze bleiben), danach 'routen' laufen lassen
        import bau as B
        for e in range(1,len(json.load(open(arbeit(nr)+'einheiten.json')))+1):
            rf=arbeit(nr)+'roh_%02d.pkl'%e;M,sek_=pickle.load(open(rf,'rb'));N=B.Massiv(nr,einheit=e);N.gelaende();N.W=M.W;N.steinlast();M.R=N.R;M.stein_felder();M.R=None;pickle.dump((M,sek_),open(rf,'wb'),protocol=4);print('Einheit',e,'Steinschlag neu, Anteil Stufe 0 bis 3',np.round(np.bincount(M.F['gefahr_stein'],minlength=4)/M.nf,3).tolist(),flush=True);del M,N
    if was=='zusammen':zusammen(nr,[int(x) for x in sys.argv[3].split(',')] if len(sys.argv)>3 else None)
    if was=='alle':      # jede Einheit in einem eigenen Lauf, damit der Speicher reicht; fertige werden uebersprungen (ausser mit 'neu')
        import subprocess
        neu='neu' in sys.argv
        for runde in range(6):      # Zipfel an den Grenzen wechseln die Einheit, dann werden nur die betroffenen noch einmal gebaut
            if not nebeneinander(nr,'bau',[q['nr'] for q in json.load(open(arbeit(nr)+'einheiten.json')) if neu or not os.path.exists(arbeit(nr)+'einheit_%02d.pkl'%q['nr'])]):sys.exit(1)
            neu=False
            if not grenzreste(nr):break
        for runde in range(4):      # Wände, durch die eine echte Route führt, richten sich nach ihr
            ne=wandwerte(nr)
            if not ne:break
            if not nebeneinander(nr,'routen',ne):sys.exit(1)
