"""Umrisse der Klettergartenfelsen und Lage der Routen selbst rechnen (aufgerufen über kletter.py KARTE rechnen [FELS] [X,Y]).
Aus dem Laserscan: steile Fläche (über 50 Grad) nahe an den Wegpunkten der Recherche (oder bei X,Y). Ihr Rand auf der tiefen Seite ist die Fußlinie, der auf der hohen Seite die Oberkante, frei stehende Türme gehen ganz herum (rund).
Routen kommen auf den nächsten Punkt der Fußlinie, in ihrer Reihenfolge und mit genug Abstand. Alles gilt als geschätzt. Umrisse und Routen, die schon in der Konfig stehen, bleiben, außer der Fels ist ausdrücklich genannt."""
import json,os,math,numpy as np,cv2
from scipy import ndimage as ndi
from laden import konfigdatei,P
from pyproj import Transformer
def dicht(p,zu,n):
    p=np.asarray(p,float);p=np.concatenate([p,p[:1]]) if zu else p;d=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];s=np.linspace(0,d[-1],n,endpoint=not zu);return np.stack([np.interp(s,d,p[:,k]) for k in (0,1)],1)
def lang(p,zu=False):p=np.asarray(p,float);p=np.concatenate([p,p[:1]]) if zu else p;return float(np.hypot(*np.diff(p,axis=0).T).sum())
def paare(F,T,zu,ds):
    """je Fußpunkt der passende Punkt oben: kürzeste Zuordnung, die sich nicht überkreuzt"""
    n=max(8,int(lang(F,zu)));f=dicht(F,zu,n);t=dicht(T,zu,n)
    if zu:t=np.roll(t,-int(np.argmin(np.hypot(*(t-f[0]).T))),0);t=np.concatenate([t,t[:1]]);f=np.concatenate([f,f[:1]])
    n,m=len(f),len(t);C=((f[:,None]-t[None])**2).sum(2);D=np.full((n,m),1e18);D[0,0]=C[0,0]
    for i in range(n):
        for j in range(m):
            if i or j:D[i,j]=C[i,j]+min(D[i-1,j]+3 if i else 1e18,D[i,j-1]+3 if j else 1e18,D[i-1,j-1] if i and j else 1e18)
    i,j=n-1,m-1;z=[[] for _ in range(n)]
    while 1:
        z[i].append(j)
        if i==0 and j==0:break
        _,i,j=min((D[i-1,j-1] if i and j else 1e18,i-1,j-1),(D[i-1,j]+3 if i else 1e18,i-1,j),(D[i,j-1]+3 if j else 1e18,i,j-1))
    o=np.array([t[q].mean(0) for q in z]);o=ndi.gaussian_filter1d(o,1.5,axis=0,mode='nearest');k=max(1,int(ds));ix=list(range(0,n-(k//2 if zu else 0),k))
    if not zu and ix[-1]!=n-1:ix=ix[:-1]+[n-1] if n-1-ix[-1]<k/2 and len(ix)>1 else ix+[n-1]
    return f[ix],o[ix]
def flaechen(Z,min_h=7):
    """steile Flächen mit Rang: (Maske mit gefüllten Löchern, Höhe)"""
    G=ndi.gaussian_filter(Z,.7);gy,gx=np.gradient(G);s=np.degrees(np.arctan(np.hypot(gx,gy)));m=ndi.binary_closing(s>50,iterations=2);m=ndi.binary_opening(m,iterations=1);lab,n=ndi.label(m,np.ones((3,3)));o=[]
    for i,q in enumerate(ndi.find_objects(lab),1):
        g=lab[q]==i;h=float(np.ptp(np.percentile(Z[q][g],(2,98))))
        if h>=min_h and g.sum()>=25:o.append((i,h,g.sum()))
    return lab,o
def umriss(Z,M,x0,y1,laenge=140.,mitte=None):
    """Fußlinie und Oberkante (Meter im Netz der Karte), Fels links der Laufrichtung"""
    V=cv2.resize(ndi.binary_fill_holes(M).astype('u1')*255,None,fx=2,fy=2,interpolation=cv2.INTER_LINEAR);V=(cv2.GaussianBlur(np.pad(V,4),(0,0),2.5)>127).astype('u1');K=max(cv2.findContours(V,cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE)[0],key=cv2.contourArea)[:,0].astype(float);K=(K-4)/2-.25      # Pixel im Raster
    n=max(24,int(lang(K,1)));K=dicht(K,1,n);K=ndi.gaussian_filter1d(K,2,axis=0,mode='wrap')
    if (K[:,0]*np.roll(K[:,1],-1)-K[:,1]*np.roll(K[:,0],-1)).sum()>0:K=K[::-1]      # im Bild zeigt y nach unten: so herum liegt der Fels links
    t=np.roll(K,-1,0)-np.roll(K,1,0);t/=np.maximum(np.hypot(*t.T)[:,None],1e-6);aus=np.stack([-t[:,1],t[:,0]],1);z=lambda p:ndi.map_coordinates(Z,[p[:,1],p[:,0]],order=1,mode='nearest')
    if z(K+aus*2).mean()+0*0!=z(K+aus*2).mean():return None
    if (ndi.map_coordinates(M.astype('f4'),[(K+aus*3)[:,1],(K+aus*3)[:,0]],order=1)).mean()>(ndi.map_coordinates(M.astype('f4'),[(K-aus*3)[:,1],(K-aus*3)[:,0]],order=1)).mean():aus=-aus
    a=ndi.gaussian_filter1d(z(K+aus*2),3,mode='wrap');i=ndi.gaussian_filter1d(z(K-aus*5),3,mode='wrap');tief=ndi.median_filter((a<i).astype(int),9,mode='wrap')>0      # tief: außen niedriger als innen
    um=lambda p:np.stack([p[:,0]+x0+.5,y1-p[:,1]-.5],1)
    if tief.mean()>.88:
        c=K.mean(0) if cv2.pointPolygonTest(K.astype('f4').reshape(-1,1,2),tuple(map(float,K.mean(0))),False)>0 else None;b=2*np.count_nonzero(M)/max(lang(K,1),1)
        D=ndi.distance_transform_edt(ndi.binary_fill_holes(M));steil=np.degrees(np.arctan(np.hypot(*np.gradient(ndi.gaussian_filter(Z,.7)))));innen=ndi.binary_opening(ndi.binary_fill_holes(M)&(steil<50),iterations=1);l,k=ndi.label(innen)
        if k:
            g=l==1+np.argmax(ndi.sum(innen,l,range(1,k+1)))
            weit=lambda q:max(np.ptp(np.nonzero(q)[0]),np.ptp(np.nonzero(q)[1]))
            if g.sum()>=20 and Z[g].mean()>np.percentile(Z[M],70) and weit(g)>.6*weit(D>0):
                C=max(cv2.findContours(g.astype('u1'),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE)[0],key=len)[:,0].astype(float);C=ndi.gaussian_filter1d(dicht(C,1,max(12,int(lang(C,1)))),1.5,axis=0,mode='wrap');C=C if (C[:,0]*np.roll(C[:,1],-1)-C[:,1]*np.roll(C[:,0],-1)).sum()<=0 else C[::-1];return um(K),um(C),True
        kern=(D>=1)&(D>=.5*ndi.maximum_filter(D,size=2*int(max(3,D.max()))+1));l,k=ndi.label(kern,np.ones((3,3)));g=l==1+np.argmax(ndi.sum(kern,l,range(1,k+1)))      # oben: der Rücken des Felsens, auch wenn er lang und schmal ist
        C=max(cv2.findContours(g.astype('u1'),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE)[0],key=len)[:,0].astype(float)
        if len(C)<5:C=C.mean(0)+np.array([(math.cos(w),-math.sin(w)) for w in np.linspace(0,2*math.pi,16,endpoint=False)])
        C=dicht(C,1,max(12,int(lang(C,1))));C=C if (C[:,0]*np.roll(C[:,1],-1)-C[:,1]*np.roll(C[:,0],-1)).sum()<=0 else C[::-1];return um(K),um(C),True
    if tief.sum()<6:return None
    st=[q for q in range(n) if tief[q] and not tief[q-1]];L=[]
    for q in st:
        e=q
        while tief[e%n] and e-q<n:e+=1
        L.append((q,e))
    # kurze Unterbrechungen der Fußlinie überspringen
    L.sort();j=0
    while len(L)>1 and j<len(L)-1:
        if L[j+1][0]-L[j][1]<8:L[j]=(L[j][0],L[j+1][1]);L.pop(j+1)
        else:j+=1
    q,e=max(L,key=lambda v:v[1]-v[0]);F=K[[v%n for v in range(q,e)]];T=K[[v%n for v in range(e,q+n)]][::-1]
    if len(T)<6:return None
    F,T=um(F),um(T)
    if lang(F)>laenge:      # sehr lange Wand: nur das Stück um die Routen
        c=np.argmin(np.hypot(*(F-np.array(mitte)).T)) if mitte is not None else len(F)//2;w=int(laenge/2);c=min(max(c,w),max(len(F)-w,w));F=F[max(0,c-w):c+w];d=lambda p:int(np.argmin(np.hypot(*(T-p).T)));a_,b_=sorted((d(F[0]),d(F[-1])));T=T[a_:max(b_,a_+6)+1]
    return F,T,False
def rechnen(K,nur=None,bei=None,umkreis=None):
    import klettergarten as KG
    f=konfigdatei(K['_schluessel']);J=json.load(open(f,encoding='utf8'));T_=Transformer.from_crs(4326,J['epsg'],always_xy=True);TI=Transformer.from_crs(J['epsg'],4326,always_xy=True)
    for e in J['felsen']:
        if nur and e['kurz']!=nur:continue
        if e.get('teile') or (e.get('fuss') and not nur):continue
        D=json.load(open(os.path.join(P,'recherche','massiv_%02d'%J['nr'],e['recherche']+'.json'),encoding='utf8'));nu=np.array(e['nullpunkt'],float);R=int(umkreis or 160);WP={r['id']:np.array([T_.transform(w['lon'],w['lat']) for w in r['wegpunkte'] if w.get('lon') is not None]) for r in D['routen'] if r.get('wegpunkte')};mein=[i for i,l in J['linien'].items() if isinstance(l,dict) and l.get('wand')==e['kurz'] and i in {r['id'] for r in D['routen']}]
        c=nu+np.array(bei,float) if bei is not None else np.median(np.concatenate([WP[i][:1] for i in mein if len(WP.get(i,[]))] or [nu[None]]),0);x0,y0=[int(v)-R for v in c];Z=KG.fein(x0,y0,x0+2*R,y0+2*R);Z=np.nan_to_num(Z,nan=float(np.nanmin(Z)));y1=y0+2*R;lab,o=flaechen(Z,float(e.get('mind_hoehe',8))-1)
        if not o:print(e['kurz'],'KEINE steile Fläche im Umkreis von',R,'m: X,Y angeben oder nachbau');continue
        d=[];pt=np.concatenate([w[:1] for i,w in WP.items() if i in mein and len(w)] or [c[None]]) if bei is None else c[None]
        for i,h,a in o:
            u=ndi.distance_transform_edt(lab!=i);d.append(np.median([u[int(np.clip(y1-p[1],0,2*R-1)),int(np.clip(p[0]-x0,0,2*R-1))] for p in pt])/(math.sqrt(min(h,60))*(1 if bei is None else .3)+1))
        w=None
        for q in np.argsort(d):
            i,h,a=o[q];w=umriss(Z,lab==i,x0,y1,float(e.get('laenge_m',140)),c)
            if w:break
        if not w:print(e['kurz'],'kein brauchbarer Umriss');continue
        F,T,zu=w;ds=max(2,min(5,int(lang(F,zu)/25)));a,b=paare(F,T,zu,ds);e['fuss']=[[round(float(v),1) for v in p-nu] for p in a];e['oben']=[[round(float(v),1) for v in p-nu] for p in b];e.pop('rund',None)
        if zu:e['rund']=True
        g=1 if h<45 else 1.4 if h<90 else 2;e.update(netz_m=.5 if h<30 else 1,feld_min_m=6.3 if h<30 else 10.2,breite_m=round(min(11*g,max(7.5,lang(a,zu)/max(4,1.3*len(mein)))),1),hoehe_m=round(min(11*g,max(7,h/2.5)),1),absatz_m=round(max(4,h*.12)),tiefe=round(max(16,float(np.hypot(*(a-b).T).max())+10)),mind_hoehe=min(8,round(h*.45)),umkreis_m=round(max(60,45+.2*h)));e['umriss']='gerechnet'
        s=np.r_[0,np.cumsum(np.hypot(*np.diff(a,axis=0).T))];ge=s[-1]+(np.hypot(*(a[0]-a[-1])) if zu else 0);r_=[]
        for i_ in mein:
            if J['linien'][i_].get('bei') and J['linien'][i_].get('von_hand'):continue
            p=WP[i_][0] if len(WP.get(i_,[])) else c;r_.append([s[int(np.argmin(np.hypot(*(a-p).T)))],i_])
        r_.sort(key=lambda v:(v[0],mein.index(v[1])));n=len(r_);ab=min(e['breite_m']*1.05,(ge-(0 if zu else 8))/max(n,1));lo=0 if zu else 4;x=np.array([v[0] for v in r_],float)
        if n:      # Abstand halten, Reihenfolge bleibt, so nah wie möglich an der Lage der Recherche
            v=x-np.arange(n)*ab
            for _ in range(n):v=np.maximum.accumulate(v)*.5+np.minimum.accumulate(v[::-1])[::-1]*.5
            x=np.clip(np.sort(v),lo,max(lo,ge-lo-(n-1)*ab))+np.arange(n)*ab
            for q,(_,i_) in zip(x,r_):q=min(q,s[-1]);J['linien'][i_]['bei']=[[round(float(np.interp(q,s,a[:,k])-nu[k]),1) for k in (0,1)]]
        if n:e['streifen']=[dict(name=i_,bei=J['linien'][i_]['bei'][0]) for _,i_ in r_]      # je Route ein eigener Streifen Felder
        gm=lab==i;zz=np.where(ndi.binary_dilation(gm,iterations=4),Z,-1e9);ii,jj=np.unravel_index(np.argmax(zz),Z.shape);gp=next((q for q in J['gipfel'] if q['id']==e.get('ziel',D.get('ziel'))),None)
        if gp and next(q for q in J['felsen'] if q['recherche']==e['recherche'])['kurz']==e['kurz']:lo_,la_=TI.transform(x0+jj+.5,y1-ii-.5);gp.update(lat=round(la_,6),lon=round(lo_,6),z=round(float(Z[ii,jj])))
        mi=a.mean(0)-nu;print('%s: %s, Höhe %d m, Fuß %d m lang, Mitte %d m Ost %d m Nord vom Nullpunkt, Höhen %d bis %d, %d Routen (Abstand %.0f m)'%(e['kurz'],'Turm' if zu else 'Wand nach %d Grad'%round(math.degrees(math.atan2(*(a.mean(0)-b.mean(0))))%360),h,ge,*mi,Z[gm].min(),Z[gm].max(),n,ab),'| ACHTUNG eng, laenge_m größer oder zweiter Fels' if n and ab<7 else '')
    J.setdefault('offen_punkte',[]);t='Die Umrisse der Felsen sind aus den Höhen gerechnet. Die Routen liegen in der Reihenfolge der Recherche in der Wand, ihre genaue Linie ist geschätzt.'
    if t not in J['offen_punkte']:J['offen_punkte'].append(t)
    json.dump(J,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1)

def nachbau(K,nur=None,grad=None,form=None):
    """Felsen ohne brauchbaren Laserscan aus den Wegpunkten der Recherche nachbauen (Schalter nachbau): die Einstiege geben die Fußlinie, die Höhen der Punkte die Wandhöhe. Einstiege, die über 90 m auseinander liegen, werden eigene Felsen.
    grad: Richtung, in die die Wand schaut (sonst nach dem Hang). form: turm (frei stehend) oder wand (hinten eine Rampe zum Gehen, dort liegen Fußweg und Abstieg)"""
    import klettergarten as KG
    f=konfigdatei(K['_schluessel']);J=json.load(open(f,encoding='utf8'));T_=Transformer.from_crs(4326,J['epsg'],always_xy=True);TI=Transformer.from_crs(J['epsg'],4326,always_xy=True);neu=[];J.setdefault('nachbau',[])
    for e in J['felsen']:
        if (nur and e['kurz']!=nur) or (e.get('fuss') and not nur):neu.append(e);continue
        D=json.load(open(os.path.join(P,'recherche','massiv_%02d'%J['nr'],e['recherche']+'.json'),encoding='utf8'));R={r['id']:r for r in D['routen']};mein=[i for i,l in J['linien'].items() if isinstance(l,dict) and l.get('wand')==e['kurz'] and i in R];S=[]
        for i in mein:
            w=[q for q in R[i]['wegpunkte'] if q.get('lon') is not None];S.append((i,np.array(T_.transform(w[0]['lon'],w[0]['lat'])),np.array(T_.transform(w[-1]['lon'],w[-1]['lat'])),(w[-1].get('z') or 0)-(w[0].get('z') or 0),(R[i]['wert_fels'] or 0)<=1)) if w else None
        klettern=[q for q in S if not q[4]];gehen=[q for q in S if q[4]];gr=[]
        for q in klettern:
            nah=[g for g in gr if min(np.hypot(*(q[1]-p[1])) for p in g)<90];gr=[g for g in gr if not any(g is n for n in nah)]+[[q]+[p for g in nah for p in g]]
        gr.sort(key=len,reverse=True)
        for k,g in enumerate(gr):
            p=np.array([q[1] for q in g]);h=float(np.median([q[3] for q in g if q[3]>2] or [R[g[0][0]].get('laenge_m') or 20]));h=max(8,h*1.03);c=p.mean(0);turm=form=='turm'
            if grad is not None:az=float(grad)
            else:x0,y0=[int(v)-120 for v in c];Z=ndi.gaussian_filter(np.nan_to_num(KG.grund(x0,y0,x0+240,y0+240)),25);gy,gx=np.gradient(Z);az=math.degrees(math.atan2(-gx[120,120],gy[120,120]))%360
            vor=np.array([math.sin(math.radians(az)),math.cos(math.radians(az))]);quer=np.array([vor[1],-vor[0]]);u=(p-c)@quer;b=max(np.ptp(u)+16,len(g)*11.+8);um_=(u.min()+u.max())/2;tief=max(10,h*.35) if turm else h/math.tan(math.radians(28))+8;rng=np.random.default_rng(k+int(h))
            if turm:r_=max(b/3.1/2,6);P_=[c+quer*um_+r_*(1+.12*rng.normal())*np.array([math.cos(w),math.sin(w)]) for w in np.linspace(0,2*math.pi,14,endpoint=False)]
            else:s=np.linspace(-b/2,b/2,max(5,int(b/9)));P_=[c+quer*(um_+v)+vor*float(rng.normal()*min(2.5,h/10)) for v in s]+[c+quer*(um_+b/2*.9)-vor*tief,c+quer*(um_-b/2*.9)-vor*tief]
            Q=dict(umriss=[[round(v,7) for v in TI.transform(*q)[::-1]] for q in P_],hoehe_m=round(h,1),steil_grad=82,rau_m=round(min(2.2,.5+h/45),2),oben_m=round(min(3,h/12),1),boden_m=20,name=e['name'])
            if not turm:Q['vorn_grad']=round(az)
            J['nachbau']=[q for q in J['nachbau'] if q.get('kurz')!=(e['kurz'] if not k else e['kurz']+'_%d'%(k+1))]+[dict(Q,kurz=e['kurz'] if not k else e['kurz']+'_%d'%(k+1))];x=dict(e,kurz=J['nachbau'][-1]['kurz'],nullpunkt=[round(float(v)) for v in c],mind_hoehe=max(4,min(8,round(h*.5))),laenge_m=400)
            if k:x['name']=e['name']+', Teil %d'%(k+1)
            neu.append(x);[J['linien'][q[0]].update(wand=x['kurz'],bei=[]) for q in g]
            if k==0 and not turm:
                for q in gehen:
                    ab=q[2] is not None and (R[q[0]].get('art')=='ABSTIEG' or q[0].endswith('ABSTIEG'));B=[-vor*(tief+14),-vor*tief*.6,-vor*6.];J['linien'][q[0]]=dict(hang=1,bei=[[round(float(v),1) for v in w+quer*(um_+(1 if ab else -1)*max(4,b/2*.9-20))] for w in (B[::-1] if ab else B)],fels=x['kurz'])
            print('%s: %s, %d Routen, Höhe %.0f m, Breite %.0f m, schaut nach %.0f Grad'%(x['kurz'],'Turm' if turm else 'Wand',len(g),h,b,az))
    J['felsen']=neu;t='Die Felsen sind nachgebaut, weil es keine feinen Höhen gibt. Einstiege und Wandhöhe stammen aus der Recherche, Form und Rückseite sind geschätzt.'
    if t not in J.setdefault('offen_punkte',[]):J['offen_punkte'].append(t)
    json.dump(J,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1);KG.KON.clear();import laden;return laden.konfig(K['_schluessel'])
