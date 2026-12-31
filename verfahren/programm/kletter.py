"""Werkzeug für Klettergärten (Felsen aus dem Laserscan). KARTE wie überall (Stück, Schlüssel oder Ordner), FELS ist der Kurzname aus der Konfig (felsen, kurz).
  python3 kletter.py KARTE neu [scan_quellen=["sachsen","copernicus"]]     legt die Konfig an: je Recherchedatei ein Fels mit Nullpunkt, dazu alle Routen unter linien. fuss, oben und bei fehlen noch
  python3 kletter.py KARTE rechnen [FELS] [X,Y] [UMKREIS]     rechnet Umriss, Oberkante, Gipfel und Lage der Routen selbst (klettern_rechnen.py). X,Y in Metern vom Nullpunkt, wenn es der falsche Fels war
  python3 kletter.py KARTE nachbau [FELS|-] [GRAD|-] [turm|wand]     ohne Laserscan: baut die Felsen aus den Wegpunkten der Recherche nach und rechnet dann wie „rechnen“. GRAD: wohin die Wand schaut
  python3 kletter.py KARTE osm FELS [UMKREIS]                 Felsen, Gipfel, Kletterpunkte und Wege der Landkarte, Koordinaten in Metern vom Nullpunkt
  python3 kletter.py KARTE karte FELS aus.jpg [UMKREIS] [BILDPUNKTE_JE_METER] [X,Y]    Laserscan von oben mit Meternetz vom Nullpunkt, Höhenlinien, Landkarte, Wegpunkten der Recherche (gelb), Fußlinie (rot) und Oberkante (blau)
  python3 kletter.py KARTE netz FELS aus.jpg                  baut nur das Wandnetz und malt es von oben und von vorn mit Feldern. Säulen dürfen sich nicht kreuzen
  python3 kletter.py KARTE wege NAME=LON,LAT|LON,LAT ...      sucht die Verbindungswege zwischen den Felsen (BRouter) und trägt sie ein. „wege auto“ verbindet alle Felsen selbst
  python3 kletter.py KARTE stoert                             nach dem Bauen: welche Felder sind zu schmal, welche Randpunkte der Netze liegen neben dem Gelände
  python3 kletter.py KARTE routen ORDNER                      nach dem Bauen: jede Wand von vorn mit Routen, dazu jede Route einzeln
  python3 kletter.py KARTE bilder ORDNER [FELS]               Übersicht und Hauptwand (von vorn, von der Seite mit Feldern), mehr braucht der Abschluss nicht
  python3 kletter.py KARTE foto aus.jpg "ORT|zielX,zielY|vonX,vonY|vonHoehe|zielHoehe[|1]" ...     3D-Bilder als Blatt. ORT ist ein Gipfel der Karte, Meter nach Osten und Norden vom Ort, Höhen gegen den Ort, 1 zeigt die Schwierigkeit"""
import sys,os,re,json,glob,math,types,subprocess,time,numpy as np,cv2
import laden
from laden import konfig,konfigdatei,arbeit,V,P
from pyproj import Transformer
H=os.path.dirname(os.path.abspath(__file__))
FEIN=[('sachsen',(50.15,11.85,51.7,15.1)),('baden_wuerttemberg',(47.5,7.5,49.8,10.5)),('rheinland_pfalz',(48.95,6.1,50.95,8.55)),('tschechien',(48.5,12.05,51.1,18.9)),('england',(49.85,-6.5,55.85,1.8)),('oesterreich',(46.35,9.5,49.05,17.2)),('frankreich',(41.3,-5.2,51.1,9.6)),('japan_1m',(24.,122.,45.7,146.)),('japan',(24.,122.,45.7,146.))]
def scan(b):
    """Höhen mit 1 m für diesen Kasten, danach Copernicus. USA: laserscan (Adressen der Kacheln) statt scan_quellen, Bayern: beides weglassen"""
    la,lo=(b[0]+b[2])/2,(b[1]+b[3])/2;o=[n for n,(s,w,n_,e) in FEIN if s<=la<=n_ and w<=lo<=e];return (o[:2] if o[:1]==['japan_1m'] else o[:1])+['copernicus']
def anlegen(st,zu={}):
    import neu
    s=laden.stueck_daten(st);b=s['grenzen'];la,lo=(b[0]+b[2])/2,(b[1]+b[3])/2;nr=int(s['massivliste'][0]);key=str(st).replace('.','_');f=os.path.join(V,'konfig','massiv_%s.json'%key)
    if os.path.exists(f):raise SystemExit('Konfig gibt es schon: '+f)
    ep=(32600 if la>=0 else 32700)+int((lo+180)//6)+1;T=Transformer.from_crs(4326,ep,always_xy=True)
    K=dict(nr=nr,name=s['name'],ordner='massiv_%02d_%s'%(nr,neu.slug(s['name'])),stueck=str(st),art='Klettergarten',welle=int(s.get('welle',3)),landschaft='klettergarten',epsg=ep,halbkugel='N' if la>=0 else 'S',scan_quellen=scan(b),hoehen_name='',hinweise_hoehen=[],hauptwind_grad=270,baumgrenze=neu.schaetze(la,((0,3700),(15,3900),(30,3800),(38,3000),(46,2100),(60,900),(68,400),(75,0))),gestein=dict(standard='Sandstein',fest=0),felsfarbe=[.68,.62,.54])
    if la<-20:K['bild_monate']=[11,12,1,2]
    try:
        import wind;K['hauptwind_grad']=int(round(wind.hauptwind(la,lo,300)[0]))
    except Exception:pass
    K['gipfel']=[];K['wege_zwischen']=[];K['felsen']=[];K['linien']={};weit=[]
    for g in sorted(glob.glob(os.path.join(P,'recherche','massiv_%02d'%nr,'*.json'))):
        D=json.load(open(g,encoding='utf8'))
        if not isinstance(D,dict) or 'routen' not in D:continue
        if D.get('lat') is None:print('ohne Lage:',D.get('name'));D['lat'],D['lon']=la,lo
        if math.hypot((D['lat']-la)*111.3,(D['lon']-lo)*111.3*math.cos(math.radians(la)))>max(8,1.2*111.3*math.hypot(b[2]-b[0],(b[3]-b[1])*math.cos(math.radians(la)))):weit.append(D['name']);continue
        zi=re.sub(r'\W|_','',D['ziel']).lower();echt=next((q for q in laden.ziele({'stueck':st}) if re.sub(r'\W|_','',q).lower()==zi),D['ziel']);D['_ziel']=echt      # manche Recherche schreibt die Kennung mit Unterstrichen statt Strichen
        x,y=T.transform(D['lon'],D['lat']);k=neu.slug(D['name'])[:24]
        K['felsen'].append(dict(kurz=k,name=D['name'],nullpunkt=[round(x),round(y)],umkreis_m=90,recherche=os.path.basename(g)[:-5],netz_m=.5,feld_min_m=6.3,breite_m=11,hoehe_m=11,tiefe=20,absatz_m=4,glatt=5,mind_hoehe=8,flanke=2,fuss=[],oben=[]));K['felsen'][-1].update(dict(ziel=echt) if echt!=D['ziel'] else {});K['gipfel'].append(dict(id=echt,name=D['name'],lat=D['lat'],lon=D['lon'],z=round(D.get('hoehe') or 0)));hier={}
        for r in D['routen']:
            sig=(r['name'],json.dumps((r.get('wegpunkte') or [None])[-1],sort_keys=True))
            if ('LEICHTESTER' in r['id'] or r['name'] in [q for q,_ in hier]) and any(q==r['name'] for q,_ in hier):K['linien'][r['id']]='folgt:'+next(v for (q,_),v in hier.items() if q==r['name'])
            elif not r.get('wegpunkte') and not r['abschnitte']:K['linien'][r['id']]='ohne'
            else:hier[sig]=r['id'];K['linien'][r['id']]=dict(wand=k,bei=[])
            if len(r.get('wegpunkte') or [])-1!=len(r['abschnitte']) or r['wert_fels']!=max([a['fels'] for a in r['abschnitte']] or [0]):print('ansehen:',r['id'],'Wegpunkte',len(r.get('wegpunkte') or []),'Abschnitte',len(r['abschnitte']),'Wert',r['wert_fels'],[a['fels'] for a in r['abschnitte']])
    for i in K['linien']:      # Abstieg über den leichtesten Weg, sonst laufen beide durch dieselben Felder
        if i.endswith('ABSTIEG'):
            l=next((q for q in K['linien'] if q.startswith(i[:-7]) and 'LEICHTESTER' in q),None)
            if l:K['linien'][i]=K['linien'][l] if isinstance(K['linien'][l],str) and K['linien'][l].startswith('folgt:') else 'folgt:'+l
    import importlib;K.update(zu);q=[importlib.import_module('quellen.'+n) for n in K['scan_quellen']];K['hoehen_name']=q[0].NAME;K['hinweise_hoehen']=['%s, %s'%(m.NAME,m.LIZENZ) for m in q]      # was die Karte am Ende nicht braucht, von Hand streichen
    json.dump(K,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1);print('Angelegt',f,'| Netz',ep,'| Felsen',[(q['kurz'],q['nullpunkt']) for q in K['felsen']],'| Routen',len(K['linien']),'| nicht dabei, zu weit weg:',weit);return key
def fels(K,n):
    for i,f in enumerate(K['felsen']):
        if n in (f['kurz'],str(i+1)):return i+1,f
    raise SystemExit('Fels %s gibt es nicht: %s'%(n,[f['kurz'] for f in K['felsen']]))
def landkarte(K,x0,y0,x1,y1):
    import requests,xml.etree.ElementTree as ET
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);E=[TI.transform(x,y) for x in (x0,x1) for y in (y0,y1)]
    for v in range(4):
        r=requests.get('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%(min(e[0] for e in E),min(e[1] for e in E),max(e[0] for e in E),max(e[1] for e in E))),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=120)
        if r.ok:break
        time.sleep(5*(v+1))
    r.raise_for_status();X=ET.fromstring(r.content);tg=lambda q:{t.get('k'):t.get('v') for t in q.findall('tag')};N={q.get('id'):T.transform(float(q.get('lon')),float(q.get('lat'))) for q in X.findall('node')}
    return [('punkt',[N[q.get('id')]],tg(q)) for q in X.findall('node') if q.findall('tag')]+[('linie',[N[a.get('ref')] for a in q.findall('nd') if a.get('ref') in N],tg(q)) for q in X.findall('way')]
FELSIG=('bare_rock','cliff','rock','stone','arete','ridge','peak')
def osm(K,n,r=200):
    e,f=fels(K,n);nx,ny=f['nullpunkt']
    for art,p,t in landkarte(K,nx-r,ny-r,nx+r,ny+r):
        if t.get('natural') in FELSIG or 'climbing' in str(t) or 'highway' in t:
            q=np.array(p)-[nx,ny];print(art,t.get('name',''),{k:v for k,v in t.items() if k in('natural','ele','climbing','sport','highway','height') or 'grade' in k},[[int(round(v)) for v in z] for z in (q if len(q)<=30 else q[::len(q)//20])])
def karte(K,n,aus,R=None,k=None,mitte=None):
    import klettergarten as KG
    e,f=fels(K,n);nx,ny=f['nullpunkt'];R=float(R or 100);k=float(k or 700/R);cx,cy=[float(v) for v in mitte.split(',')] if mitte else (0,0);x0,y0,x1,y1=[int(round(v)) for v in (nx+cx-R,ny+cy-R,nx+cx+R,ny+cy+R)];Z=KG.fein(x0,y0,x1,y1);print('Höhen',np.nanmin(Z),np.nanmax(Z),'leer',int(np.isnan(Z).sum()));Z=np.nan_to_num(Z,nan=float(np.nanmin(Z)))
    gy,gx=np.gradient(Z);s=np.degrees(np.arctan(np.hypot(gx,gy)));sh=np.clip((gx*.5+gy*.5+1.4)/np.sqrt(1+gx**2+gy**2)*90+50,0,255).astype('u1');I=cv2.cvtColor(sh,cv2.COLOR_GRAY2BGR);I[s>45]=(I[s>45]*[.7,.9,1]).astype('u1');I[s>63]=(I[s>63]*[.6,.6,1]).astype('u1');I=cv2.resize(I,None,fx=k,fy=k,interpolation=cv2.INTER_NEAREST);ZZ=cv2.resize(Z,None,fx=k,fy=k);Q=lambda x,y:(int((x-x0)*k),int((y1-y)*k));sp=Z.max()-Z.min();st=2 if sp<30 else 5 if sp<90 else 10
    for h in range(int(Z.min()//st*st),int(Z.max())+1,st):
        for c in cv2.findContours((ZZ>h).astype('u1'),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0]:
            if len(c)<40:continue
            cv2.polylines(I,[c],False,(220,140,0) if h%(5*st) else (0,150,0),1)
            if h%(5*st)==0 and len(c)>150:cv2.putText(I,str(h),tuple(int(v) for v in c[len(c)//2][0]),0,.4,(0,100,0),1)
    try:
        for art,p,t in landkarte(K,x0,y0,x1,y1):
            if t.get('natural') in FELSIG or 'highway' in t or 'climbing' in str(t):
                q=np.array([Q(*v) for v in p]);c=(255,0,255) if t.get('natural') in FELSIG else (255,255,255) if 'highway' in t else (255,255,0)
                if art=='punkt':cv2.circle(I,tuple(int(v) for v in q[0]),4,c,-1)
                else:cv2.polylines(I,[q],False,c,1)
                if t.get('name') and 'highway' not in t:cv2.putText(I,t['name'],tuple(int(v) for v in q.mean(0)),0,.45,c,1)
    except Exception as x:print('Landkarte nicht da:',str(x)[:100])
    m=5 if R<=40 else 10 if R<=80 else 20 if R<=160 else 50
    for g in range(-3000,3001,m):
        p=Q(nx+g,ny+g)
        if 0<=p[0]<I.shape[1]:cv2.line(I,(p[0],0),(p[0],I.shape[0]),(130,130,220),1);cv2.putText(I,str(g),(p[0]-8,12),0,.42,(0,0,255),1)
        if 0<=p[1]<I.shape[0]:cv2.line(I,(0,p[1]),(I.shape[1],p[1]),(130,130,220),1);cv2.putText(I,str(g),(2,p[1]+4),0,.42,(0,0,255),1)
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
    for r in json.load(open(os.path.join(P,'recherche','massiv_%02d'%K['nr'],f['recherche']+'.json'),encoding='utf8'))['routen']:
        L=K['linien'].get(r['id']);q=[Q(nx+a,ny+b) for a,b in L['bei']] if isinstance(L,dict) and L.get('bei') else [Q(*T.transform(w['lon'],w['lat'])) for w in r.get('wegpunkte') or []];c=(0,255,0) if isinstance(L,dict) and L.get('bei') else (0,220,255)
        if q and not isinstance(L,str):cv2.polylines(I,[np.array(q)],False,c,1);[cv2.circle(I,p,3,c,-1) for p in q];cv2.putText(I,r['name'][:20],(q[0][0]+4,q[0][1]),0,.38,c,1)
    for t in f.get('teile') or [f]:
        N=t.get('nullpunkt',[nx,ny])
        for w,c in (('fuss',(0,0,255)),('oben',(255,80,0))):
            if t.get(w):cv2.polylines(I,[np.array([Q(N[0]+a,N[1]+b) for a,b in t[w]])],False,c,2)
    cv2.imwrite(aus,I,[1,88])
def netz(K,n,aus):
    import klettergarten as KG,matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt
    e,f=fels(K,n);TT=[t for t in (f.get('teile') or [f]) if not t.get('ohne_netz')];alle=np.concatenate([KG.felslinie(K,q) for q in TT]);R=max(120,max(t.get('tiefe',20) for t in TT)+40);x0,y0=np.floor(alle.min(0)-R);x1,y1=np.ceil(alle.max(0)+R);z=np.nan_to_num(KG.fein(x0,y0,x1,y1));s=types.SimpleNamespace(K=K,res=1.,aff=[1,0,x0,0,-1,y1],z=z,nx=z.shape[1],ny=z.shape[0],A='/tmp/',einheit=e);B=[]
    for i,T in enumerate(TT):
        w=KG.wand(s,T,i);g=w['g'];fig,ax=plt.subplots(2,1,figsize=(16,18),height_ratios=(3,2));a=ax[0];gy,gx=np.gradient(z);a.imshow(1/np.sqrt(1+gx**2+gy**2),cmap='gray',extent=[0,s.nx,s.ny,0]);nx,ny=f['nullpunkt']
        for u in range(0,w['nu'],max(1,int(3/w['ds']))):a.plot(w['X'][:,u]+.5,w['Y'][:,u]+.5,'r-',lw=.7)
        ob=g.shape[0]-1-np.argmax(g[::-1],0);un=np.argmax(g,0);iu=np.arange(w['nu']);a.plot(w['X'][ob,iu]+.5,w['Y'][ob,iu]+.5,'c-',lw=1.5);a.plot(w['X'][un,iu]+.5,w['Y'][un,iu]+.5,'y-',lw=1.5);L=KG.felslinie(K,T);b=max(np.ptp(L,axis=0))+60;m=5 if b<110 else 10 if b<200 else 20
        xx=np.arange(np.ceil((x0-nx)/m)*m,x1-nx,m);a.set_xticks(xx+nx-x0);a.set_xticklabels([int(v) for v in xx],fontsize=7);yy=np.arange(np.ceil((y0-ny)/m)*m,y1-ny,m);a.set_yticks(y1-ny-yy);a.set_yticklabels([int(v) for v in yy],fontsize=7);c=L.mean(0);a.set_xlim(L[:,0].min()-x0-25,L[:,0].max()-x0+25);a.set_ylim(y1-L[:,1].min()+25,y1-L[:,1].max()-25);a.grid(alpha=.25);a.set_title('%s: rot Säulen, gelb Wandfuß, blau Oberkante'%w['name'])
        b=ax[1];b.imshow(np.where(g,w['steil'],np.nan),origin='lower',extent=[w['s0'],w['s0']+w['nu']*w['ds'],w['h0'],w['h0']+w['nv']*w['dh']],cmap='viridis',vmin=30,vmax=90);lab=w['lab'].astype(int)
        for d,q in (((lab[:,1:]!=lab[:,:-1])&g[:,1:]&g[:,:-1],1),((lab[1:]!=lab[:-1])&g[1:]&g[:-1],0)):v,u=np.nonzero(d);b.plot(w['s0']+(u+q)*w['ds'],w['h0']+(v+1-q)*w['dh'],'k,')
        b.set_aspect('equal');b.set_title('von vorn: Steilheit, schwarz die Feldgrenzen');fig.tight_layout();fig.savefig('/tmp/_netz_%d.jpg'%os.getpid(),dpi=60);plt.close(fig);B.append(cv2.imread('/tmp/_netz_%d.jpg'%os.getpid()))
    h=max(b.shape[0] for b in B);cv2.imwrite(aus,np.hstack([cv2.copyMakeBorder(b,0,h-b.shape[0],0,0,cv2.BORDER_CONSTANT) for b in B]))
def putzen(K,o):
    """Wege, die doppelt laufen (hin und zurück, oder zwei auf demselben Pfad), nur einmal: sonst entstehen Hunderte zu kleine Felder"""
    from scipy.spatial import cKDTree
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);O={};alle=np.zeros((0,2))
    for n in o:
        c=np.array(o[n]);p=np.stack(T.transform(c[:,0],c[:,1]),1);d=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];k=np.r_[True,np.diff(d)>0];s=np.arange(0,d[-1],1.);q=np.stack([np.interp(s,d[k],p[k,0]),np.interp(s,d[k],p[k,1])],1);frei=np.ones(len(q),bool)
        if len(q)<16:continue
        if len(alle):frei&=cKDTree(alle).query(q)[0]>7
        t=cKDTree(q)
        for i in range(len(q)):
            if frei[i] and any(j<i-25 and frei[j] for j in t.query_ball_point(q[i],5.)):frei[i]=False
        l=np.flatnonzero(np.diff(np.r_[0,frei.astype(int),0]));z=0
        for a,b in zip(l[::2],l[1::2]):
            if b-a<15:continue
            v=q[max(0,a-9):min(len(q),b+9)];v=np.concatenate([v[::4],v[-1:]]);lo,la=TI.transform(v[:,0],v[:,1]);z+=1;O[n if z==1 else n+'_%d'%z]=[[round(x,6),round(y,6)] for x,y in zip(lo,la)]
        alle=np.concatenate([alle,q])
    return O
def paare_auto(K):
    """jeder Fels mit dem nächsten verbunden, bis alle zusammenhängen. Felsen, deren Umkreise sich schon berühren, brauchen keinen Weg"""
    TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);F=[(q['kurz'],(np.array(q['fuss']).mean(0) if q.get('fuss') else np.zeros(2))+q['nullpunkt'],q.get('umkreis_m',90)) for q in K['felsen']];drin=[F[0]];rest=F[1:];o=[]
    while rest:
        d,a,b=min(((float(np.hypot(*(a[1]-b[1]))),a,b) for a in drin for b in rest),key=lambda v:v[0]);rest=[q for q in rest if q is not b];drin.append(b)
        if d>(a[2]+b[2])*.8:o.append('weg_%s_%s=%.6f,%.6f|%.6f,%.6f'%(a[0],b[0],*TI.transform(*a[1]),*TI.transform(*b[1])))
    return o
def wege(K,L):
    import requests
    if L==['auto']:L=paare_auto(K)
    f=os.path.join(V,'konfig','wege_%s.json'%K['_schluessel']);o=json.load(open(f)) if os.path.exists(f) else {}
    for a in L:
        n,q=a.split('=');ok=False
        for v in range(5):
            for prof in ('hiking-mountain','trekking'):
                r=requests.get('https://brouter.de/brouter',params=dict(lonlats=q,profile=prof,alternativeidx=0,format='geojson'),timeout=90)
                if r.ok:g=r.json()['features'][0];c=[[round(x,6) for x in p[:2]] for p in g['geometry']['coordinates']];print(n,prof,'%.1f km'%(float(g['properties']['track-length'])/1000),c[0],c[-1]);o[n]=c;ok=True;break
            if ok:break
            time.sleep(15)
        if not ok:print(n,'nicht gefunden:',r.text[:120])
    o=putzen(K,o);json.dump(o,open(f,'w'));g=konfigdatei(K['_schluessel']);J=json.load(open(g,encoding='utf8'));J['wege_zwischen']=list(o);json.dump(J,open(g,'w',encoding='utf8'),ensure_ascii=False,indent=1);print('Eingetragen unter wege_zwischen:',list(o))
def stoert(k):
    import pruefen_karte
    PR,K_=pruefen_karte.starten(k);D=PR.Daten(K_['nr']);F=D.F;os.environ['MM_DUMP']='/tmp/_dump_%d.npz'%os.getpid();subprocess.run([sys.executable,os.path.join(H,'pruefen_karte.py'),k,'pruefen'],stdout=subprocess.DEVNULL);d=np.load(os.environ['MM_DUMP']);O=[(o['name'],o['x'],o['y']) for o in D.orte]
    for i in np.flatnonzero(d['eng']):o=min(O,key=lambda o:np.hypot(o[1]-F['x'][i],o[2]-F['y'][i]));print('zu schmal: Feld',i,'Breite %.1f Länge %.1f'%(d['W'][i],d['L'][i]),'Wandnetz' if F['wand'][i] else 'Gelände','bei',o[0],'Ost %d Nord %d'%(F['x'][i]-o[1],o[2]-F['y'][i]),[r['name'] for r in D.routen if i in r['felder']])
    res=D.kopf['raster']['res'];st=D.kopf['pyramide']['stufen'][-1]['stufe']
    for w in D.kopf['wandnetze']:
        W=D.wand(w);g=W['g'];rd=g.copy();rd[1:-1,1:-1]&=~(g[:-2,1:-1]&g[2:,1:-1]&g[1:-1,:-2]&g[1:-1,2:]);n=0
        for v,u in zip(*np.nonzero(rd)):
            x,y=W['X'][v,u],W['Y'][v,u];h=W['h0']+v*W['dh'];i,j=int(y/res),int(x/res);z=D.kachel(st,j//512,i//512)[0][i%512:i%512+2,j%512:j%512+2]
            if not z.min()-W['dh']-3<=h<=z.max()+W['dh']+3:n+=1;n<4 and print('neben dem Gelände:',w,'Säule',u,'Höhe',h,'Gelände',z.min(),z.max())
        print(w,'Randpunkte daneben',n)
def routen(k,Z):
    import pruefen_karte,matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt
    from matplotlib.colors import ListedColormap
    FA=ListedColormap(['#b8c4bd','#3faa3f','#7ccf5a','#c3dd50','#f0dd3c','#f5a83a','#ee7030','#d9372f','#9c1f3c','#3d0a28','#14000a']);PR,K_=pruefen_karte.starten(k);D=PR.Daten(K_['nr']);F=D.F;os.makedirs(Z,exist_ok=True);R=[r for r in D.routen if r['felder']]
    def flaeche(a,W,um=None,titel=None):
        f=np.where(W['g'],W['feld'],0);e=[W['s0'],W['s0']+W['nu']*W['ds'],W['h0'],W['h0']+W['nv']*W['dh']];a.imshow(np.where(W['g'],F['fels'][f],np.nan),origin='lower',extent=e,cmap=FA,vmin=-.5,vmax=10.5,interpolation='nearest');L=np.where(W['g'],W['feld'].astype(float),-1);x=np.linspace(e[0],e[1],W['nu'],False)+W['ds']/2;y=W['h0']+np.arange(W['nv'])*W['dh']+W['dh']/2
        for d,ax in ((L[:,1:]!=L[:,:-1],1),(L[1:]!=L[:-1],0)):
            v,u=np.nonzero(d);a.plot(*((np.stack([x[u]+W['ds']/2]*2),np.stack([y[v]-W['dh']/2,y[v]+W['dh']/2])) if ax else (np.stack([x[u]-W['ds']/2,x[u]+W['ds']/2]),np.stack([y[v]+W['dh']/2]*2))),'k-',lw=.6)
        for i in np.unique(W['feld'][W['g']]):
            v,u=np.nonzero(W['g']&(W['feld']==i));q=(x[u].mean(),y[v].mean())
            if um is None or um[0]<q[0]<um[1]:a.text(*q,str(F['fels'][i]),ha='center',va='center',fontsize=8,color='white' if F['fels'][i]>6 else 'black')
        a.set_aspect('equal');a.set_title(titel or W['name'],fontsize=10)
    for w in D.kopf['wandnetze']:
        W=D.wand(w);rr=[r for r in R if r.get('wand')==w];b=W['nu']*W['ds'];h=W['nv']*W['dh'];n=3 if b>4.5*h and b>150 else 1;fig,ax=plt.subplots(n,1,figsize=(16,min(18,max(4,16*h/(b/n)))*n+1.5),squeeze=False)
        for i,a in enumerate(ax[:,0]):
            s0,s1=W['s0']+b*i/n,W['s0']+b*(i+1)/n;flaeche(a,W,(s0,s1));a.set_xlim(s0-1,s1+1);a.set_ylim(W['h0']-1,W['h0']+h*1.18+4);m=0
            for r in sorted(rr,key=lambda r:r['linie_wand'][-1][0]):
                l=np.array(r['linie_wand'])
                if not s0<=l[-1,0]<=s1:continue
                a.plot(l[:,0],l[:,1],'w-',lw=3.4);a.plot(l[:,0],l[:,1],'b-' if not any(x.get('abseilen') for x in r['abschnitte']) else 'm:',lw=1.6);a.text(l[-1,0],W['h0']+h*(1.02+.04*(m%4)),r['name'],ha='center',fontsize=8,color='navy');m+=1
        fig.tight_layout();fig.savefig(Z+'/wand_%s.jpg'%w[3:],dpi=75);plt.close(fig)
    for bl in range(0,len(R),24):
        q=R[bl:bl+24];fig,ax=plt.subplots(4,6,figsize=(24,18));ax=ax.ravel();[a.axis('off') for a in ax[len(q):]]
        for a,r in zip(ax,q):
            if r.get('wand'):W=D.wand(r['wand']);l=np.array(r['linie_wand']);m=l[:,0].mean();h=max(21,(W['nv']*W['dh'])*.45);flaeche(a,W,(m-h,m+h));a.set_xlim(m-h-1,m+h+1);a.plot(l[:,0],l[:,1],'w-',lw=4);a.plot(l[:,0],l[:,1],'b-',lw=2);a.plot(*l[0],'bo',ms=6)
            else:l=np.array(r['linie']);x0,x1,y0,y1=l[:,0].min()-60,l[:,0].max()+60,l[:,1].min()-60,l[:,1].max()+60;z,f,res,_=D.fenster(len(D.kopf['pyramide']['stufen'])-1,x0,y0,x1,y1);gy,gx=np.gradient(z,res);a.imshow(1/np.sqrt(1+gx*gx+gy*gy),cmap='gray',extent=[x0,x1,y1,y0]);a.plot(l[:,0],l[:,1],'r-',lw=3);a.plot(*l[0,:2],'ro')
            a.set_title('%s\nGrad %s, Fels %d, %d m'%(r['name'],r['grad_uiaa'] or 'ohne',r['wert_fels'],r['hoehenmeter']),fontsize=9)
        fig.tight_layout();fig.savefig(Z+'/routen_%d.jpg'%(bl//24+1),dpi=60);plt.close(fig)
    print(sorted(os.listdir(Z)))
def foto(k,aus,L):
    """Browseransicht (ansicht/) auf einem freien Port. three.js liegt in MM_THREE (sonst /tmp/three/package) oder kommt aus dem Netz"""
    import socket,asyncio;from playwright.async_api import async_playwright
    K=konfig(k);O=json.load(open(os.path.join(laden.MASSIVE,K['ordner'],'orte.json'),encoding='utf8'));O=O if isinstance(O,list) else O['orte'];O={o['name']:o for o in O};s=socket.socket();s.bind(('127.0.0.1',0));port=s.getsockname()[1];s.close();sv=subprocess.Popen([sys.executable,os.path.join(P,'ansicht','server.py'),str(port)],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL);TR=os.environ.get('MM_THREE','/tmp/three/package/');B=[]
    async def los():
        async with async_playwright() as p:
            kw=dict(executable_path='/usr/bin/google-chrome') if os.path.exists('/usr/bin/google-chrome') else {};b=await p.chromium.launch(headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'],**kw);pg=await b.new_page(viewport=dict(width=1220,height=900))
            async def lokal(r):await r.fulfill(body=open(os.path.join(TR,r.request.url.split('three@0.160.0/')[1]),'rb').read(),content_type='text/javascript',headers={'access-control-allow-origin':'*'})
            if os.path.isdir(TR):await pg.route('**/three@0.160.0/**',lokal)
            pg.on('pageerror',lambda e:print('FEHLER',str(e)[:300]));await pg.goto('http://127.0.0.1:%d/index.html?foto=1&massiv=%s'%(port,K['nr']));await pg.wait_for_function('window.MM&&MM.S.bereit',timeout=240000)
            for l in L:
                q=l.split('|');o=O[q[0]];ax,ay=map(float,q[1].split(','));bx,by=map(float,q[2].split(','));X,Y=o['x']+ax,o['y']-ay;await pg.evaluate('MM.zustand(%s);MM.blick(%f,%f,%f,%f,%f,%f)'%(q[5] if len(q)>5 else 0,o['x']+bx,o['z']+float(q[3]),o['y']-by,X,o['z']+float(q[4]),Y));await pg.wait_for_timeout(1500);await pg.evaluate('MM.bild()');await pg.wait_for_function('MM.S.lade===0',timeout=120000);await pg.wait_for_timeout(1500);await pg.evaluate('MM.bild()');B.append(cv2.imdecode(np.frombuffer(await pg.screenshot(),'u1'),1)[:,280:])
            await b.close()
    time.sleep(1)
    try:asyncio.run(los())
    finally:sv.terminate()
    if len(B)%2 and len(B)>1:B.append(B[-1]*0)
    cv2.imwrite(aus,np.vstack([np.hstack(B[i:i+2]) for i in range(0,len(B),2)]) if len(B)>1 else B[0],[1,85])
if __name__=='__main__':
    if len(sys.argv)<3:raise SystemExit(__doc__)
    k,b,a=sys.argv[1],sys.argv[2],sys.argv[3:]
    import karte as KA;KA.kerne_bauen()
    if b=='neu':anlegen(k,{q.split('=',1)[0]:json.loads(q.split('=',1)[1]) for q in a})
    elif b=='rechnen':import klettern_rechnen as R;R.rechnen(konfig(k),a[0] if a else None,[float(v) for v in a[1].split(',')] if len(a)>1 else None,a[2] if len(a)>2 else None)
    elif b=='nachbau':import klettern_rechnen as R;K=R.nachbau(konfig(k),*[v if v!='-' else None for v in a]);R.rechnen(K)
    elif b=='osm':osm(konfig(k),a[0],*[float(v) for v in a[1:]])
    elif b=='karte':karte(konfig(k),*a)
    elif b=='netz':netz(konfig(k),*a)
    elif b=='wege':wege(konfig(k),a)
    elif b=='stoert':stoert(k)
    elif b=='routen':routen(k,a[0])
    elif b=='bilder':      # die zwei Bilder für den Abschluss: ORDNER [FELS]
        import subprocess as sp;K=konfig(k);os.makedirs(a[0],exist_ok=True);sp.run([sys.executable,os.path.join(H,'bilder.py'),k,'uebersicht',os.path.join(a[0],'uebersicht.jpg')]);e,f=fels(K,a[1]) if len(a)>1 else max(((i+1,q) for i,q in enumerate(K['felsen'])),key=lambda q:sum(isinstance(l,dict) and str(l.get('wand')).split(':')[0]==q[1]['kurz'] for l in K['linien'].values()))
        import klettergarten as KG;w=(f.get('teile') or [f])[0];F_,O_=np.array(w['fuss'],float),np.array(w['oben'],float);n_=np.array(w.get('nullpunkt',f['nullpunkt']),float);O=json.load(open(os.path.join(laden.MASSIVE,K['ordner'],'orte.json'),encoding='utf8'));O=O if isinstance(O,list) else O['orte'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);G=[(math.hypot(*(np.array(T.transform(g['lon'],g['lat']))-n_)),g) for g in K['gipfel']];g=min(G,key=lambda v:v[0])[1];gp=np.array(T.transform(g['lon'],g['lat']))
        m=len(F_)//2;c=F_[m]+n_-gp;v=(F_-O_).mean(0) if not w.get('rund') else F_[m]-F_.mean(0);v=v/max(np.hypot(*v),1e-6);b=max(35,min(170,.9*float(np.hypot(*np.ptp(F_,axis=0)))));q=lambda d,z,far,s:'%s|%.0f,%.0f|%.0f,%.0f|%.0f|%.0f|%d'%(g['name'],*(c-v*3),*(c+d*far),z,-b*.12,s);s_=np.array([v[1],-v[0]]);foto(k,os.path.join(a[0],'wand_hauptwand.jpg'),[q(v,b*.25,b,0),q((v+s_)/1.41,b*.35,b,1)])
    elif b=='foto':foto(k,a[0],a[1:])
    else:raise SystemExit(__doc__)
