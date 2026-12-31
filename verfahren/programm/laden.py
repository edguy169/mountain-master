"""Schritt 1: Rohdaten einer Karte laden und als Raster in ~/mm_arbeit/SCHLUESSEL/ ablegen: python3 laden.py KARTE [z|eis|bild|osm ...]
KARTE ist der Schlüssel der Konfig (05, 14_denali), der Ordnername (massiv_14_denali) oder die Stücknummer (10.1). Fertige Teile werden übersprungen.
Hier steht auch, wo alles liegt (konfig, arbeit, stueck). Die Umgebung MM_PROBE=KUERZEL rechnet mit einer Kopie der Konfig in einem eigenen Ordner (ausschnitt.py)."""
import sys,os,json,math,glob,time,numpy as np
H=os.path.dirname(os.path.abspath(__file__));V=os.path.join(H,'..');P=os.path.join(V,'..')
for p_ in (os.path.join(P,'werkzeug'),H):
    if p_ in sys.path:sys.path.remove(p_)
    sys.path.insert(0,p_)
MASSIVE=os.environ.get('MM_MASSIVE',os.path.join(P,'massive'));FERTIG=os.environ.get('MM_FERTIG',os.path.join(P,'..','mountain-master-maps'));ARBEIT=os.path.expanduser(os.environ.get('MM_ARBEIT','~/mm_arbeit'))
LS=json.load(open(os.path.join(H,'landschaften.json'),encoding='utf8'))
def probe():return os.environ.get('MM_PROBE','')
def _dateien():
    """alle Konfigs: Schlüssel, Datei. Ältere Karten haben ihre Konfig im Ordner ihrer Landschaft (landschaften.json, karten)"""
    o={os.path.basename(f)[7:-5]:f for f in glob.glob(os.path.join(V,'konfig','massiv_*.json')) if not f.endswith('_wege.json')}
    for k,q in LS['karten'].items():
        if q.get('konfig'):o[k]=os.path.join(V,q['konfig'])
    return o
_S={}
def schluessel(karte):
    """Schlüssel der Konfig aus Schlüssel, Ordnername oder Stücknummer. Es gibt mehrere Karten mit derselben alten Nummer, deshalb gelten Ordner und Stück, nie die Nummer allein"""
    k=str(karte)
    if k in _S:return _S[k]
    D=_dateien();r=k if k in D else '%02d'%int(k) if k.isdigit() and '%02d'%int(k) in D else None
    if r is None:
        t=[]
        for q,f in D.items():
            K=json.load(open(f,encoding='utf8'))
            if k in (K.get('ordner'),str(K.get('stueck'))):t.append(q)
        if len(t)!=1:raise SystemExit('Keine eindeutige Konfig für „%s“: %s'%(k,t or 'nichts gefunden'))
        r=t[0]
    _S[k]=r;return r
def arbeit(nr):
    p=os.path.join(ARBEIT,schluessel(nr)+probe())+'/';os.makedirs(p,exist_ok=True);return p
def konfigdatei(nr):
    """Datei, in die auch geschrieben wird (Vergleichswerte der Wände, stueck.py). Eine Probe schreibt nur in ihre eigene Kopie"""
    f=_dateien()[schluessel(nr)]
    if not probe():return f
    p=arbeit(nr)+'konfig.json'
    if not os.path.exists(p):open(p,'w',encoding='utf8').write(open(f,encoding='utf8').read())
    return p
def konfig(nr):
    """Konfig der Karte. Darunter liegen die Vorgaben der Landschaft (landschaften.json), was in der Konfig steht, geht vor. Lagen von Hand (massiv_SCHLUESSEL_wege.json) kommen dazu"""
    k=schluessel(nr);K=json.load(open(konfigdatei(nr),encoding='utf8'));alt=LS['karten'].get(k,{});a={}
    for q in [LS['landschaften'][n] for n in ([K.get('landschaft')] if isinstance(K.get('landschaft'),str) else K.get('landschaft') or alt.get('landschaft',[]))]:a.update({x:v for x,v in q.items() if x!='was'})
    a.update(alt.get('dazu',{}));a.update(K);K=a;f=os.path.join(V,'konfig','massiv_%s_wege.json'%k)
    if os.path.exists(f):
        w=json.load(open(f,encoding='utf8'))
        if 'routen' in w:K['_wege']=w
        else:K.update(w)
    if K.get('kasten_rand') and not K.get('grob_rand'):K['grob_rand']=K['kasten_rand']
    if probe():K['ordner']='probe_%s_%s'%(k,probe())
    K['_schluessel']=k;K['_alt']=alt;return K
def karten():return json.load(open(os.path.join(P,'daten','karten.json'),encoding='utf8'))
def stueck_daten(nummer):return next(s for g in karten()['gebiete'] for s in g['stuecke'] if str(s['nr'])==str(nummer))
def ziele(K):z=stueck_daten(K['stueck'])['ziele'];return json.loads(z) if isinstance(z,str) else z
def rechteck(K):
    """kleine Karte: genau der Kasten aus der Konfig (grenzen), ohne Grenze im Tal"""
    return bool(K.get('grenzen')) and not K.get('kachel_km') and not K.get('felsen')
# ---------- Hilfen beim Laden ----------
def geduldig(d):
    """OpenStreetMap bremst bei vielen Anfragen (429, 509). Früher fehlten diese Kacheln still in der Karte. Hier wird gewartet, und jede Antwort wird aufgehoben"""
    import hashlib,requests as R,types
    o=os.path.join(d.O,'osm_kacheln');os.makedirs(o,exist_ok=True)
    def get(u,params=None,**k):
        if 'openstreetmap' not in u:return R.get(u,params=params,**k)
        f=os.path.join(o,hashlib.md5((u+json.dumps(params,sort_keys=True)).encode()).hexdigest())
        if os.path.exists(f):return types.SimpleNamespace(status_code=200,ok=True,content=open(f,'rb').read(),text='')
        for i in range(40):
            try:r=R.get(u,params=params,**k)
            except R.RequestException:time.sleep(10);continue
            if r.status_code==200:q='%s.%d'%(f,os.getpid());open(q,'wb').write(r.content);os.replace(q,f);return r
            if r.status_code==400:return r      # zu viele Punkte, daten.py viertelt die Kachel
            w=int(r.headers.get('Retry-After') or 0) or min(20*(i+1),120);print('OSM bittet um Pause',w,'s',flush=True);time.sleep(min(w,600)+2)
        raise RuntimeError('OSM antwortet nicht, die Karte wäre unvollständig')
    d.requests=types.SimpleNamespace(get=get,post=R.post,head=R.head,RequestException=R.RequestException)
def ecken(K,xa,ya,xb,yb):
    from pyproj import Transformer
    Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);E=[Ti.transform(x,y) for x in (xa,xb) for y in (ya,yb)];return min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E)
def bild(d,K,A,xa,yb,h,w,res):
    """Satellitenbild. Drei Wege: von Hand gewählte Aufnahmen (bild_aufnahmen), von Hand gewählte Tage (bild_tage), sonst die klarsten der Monate bild_monate.
    Gerechnet wird in Streifen, sonst liegen alle Aufnahmen zugleich im Speicher. Fehlt eine Aufnahme im Archiv, geht es ohne sie weiter"""
    import re
    from rasterio.transform import from_origin
    rb=K.get('bild_res',res);fb=(int(h*res//rb),int(w*res//rb));info={}
    if K.get('bild_tage'):import bilder_wahl;return bilder_wahl.tage(K,A,xa,yb,h*res,w*res)
    if K.get('bild_klar'):import bilder_wahl;b,info=bilder_wahl.klar(K,A,xa,yb,h,w,res)
    elif K.get('bild_aufnahmen'):
        import bilder_wahl;b=bilder_wahl.aufnahmen(K['bild_aufnahmen'],ecken(K,xa,yb-h*res,xa+w*res,yb),K['epsg'],from_origin(xa,yb,rb,rb),fb);info=dict(aufnahmen=K['bild_aufnahmen'],datum=', '.join(sorted(i.split('_')[2] for i in K['bild_aufnahmen'])))
    else:
        b=np.zeros(fb+(3,),'f4');sperre=set();alt=d.requests.post;auf=[];n=int(K.get('bild_teile') or max(1,math.ceil(fb[0]*fb[1]/7e6)))
        def post(*a,**k):
            r=alt(*a,**k);j=r.json
            def ohne():
                o=j()
                if 'features' in o:o['features']=[f for f in o['features'] if not any(q in f['id'] for q in sperre)]
                return o
            r.json=ohne;return r
        d.requests.post=post
        for t in range(n):
            r0,r1=fb[0]*t//n,fb[0]*(t+1)//n;B=ecken(K,xa,yb-r1*rb,xa+w*res,yb-r0*rb);i_={};letzter=''
            for v in range(25):
                try:b[r0:r1]=d.bild(*B,K['epsg'],from_origin(xa,yb-r0*rb,rb,rb),(r1-r0,fb[1]),monate=K.get('bild_monate'),anzahl=int(K.get('bild_anzahl',6)),info=i_);break
                except Exception as e:
                    letzter=repr(e)[:200];m=re.search(r'/(\d+)/([A-Z])/([A-Z]+)/(\d+)/(\d+)/(S2[^/]+)/',str(e))
                    if m:sperre.add(m[6]);print('Aufnahme fehlt im Archiv, weiter ohne',m[6],flush=True)
                    else:time.sleep(10)
                    if v>5 and not m:raise
            else:raise RuntimeError('Bild geht nicht: '+letzter)
            for v in range(3):      # antwortet das Archiv bei einer Kachel nicht, bleibt ein ganzes Rechteck leer und wird später zu Fels (Marmolada, 25.12.2026). Dann noch einmal, nur Leeres wird gefüllt
                leer=b[r0:r1].sum(2)<=0
                if leer.mean()<.02:break
                print('Streifen',t,'zu %.0f %% leer, wird noch einmal geladen'%(100*leer.mean()),flush=True);time.sleep(20*(v+1))
                try:n_=d.bild(*B,K['epsg'],from_origin(xa,yb-r0*rb,rb,rb),(r1-r0,fb[1]),monate=K.get('bild_monate'),anzahl=int(K.get('bild_anzahl',6)),info={});neu=leer&(n_.sum(2)>0);b[r0:r1][neu]=n_[neu]
                except Exception as e:print('ging nicht',repr(e)[:150],flush=True);continue
                if neu.sum()<.02*leer.sum():break      # wirklich nichts da
            auf+=[a for a in i_.get('aufnahmen',[]) if a not in auf]
        d.requests.post=alt;info['aufnahmen']=auf;t=sorted(str(a.get('datum',a) if isinstance(a,dict) else a) for a in auf)
        if t and isinstance(auf[0],dict) and auf[0].get('datum'):info['datum']='%s bis %s'%(t[0][:4],t[-1][:4])
    np.save(A+'bild.npy',b);json.dump(info,open(A+'bild.json','w'),default=str);leer_=float((b[::5,::5].sum(2)<=0).mean())*100;print('Bild',b.shape,'leer %.2f %%'%leer_,flush=True)
    if leer_>5:print('! ACHTUNG, das Satellitenbild ist zu %d %% leer, dort sind Farben und Boden falsch. Andere Aufnahmen wählen (bild_aufnahmen, bild_monate oder mehr mit bild_anzahl)'%leer_,flush=True)
def grob_laden(d,K,A,b):
    gr=K.get('grob_rand') or (K.get('grenze') or {}).get('rand_grad') or ([.2,.25,.2,.25] if (K.get('grenze') or {}).get('dazu') is not None else [.05,.1,.06,.09]);B0=(b[0]-gr[0],b[1]-gr[1],b[2]+gr[2],b[3]+gr[3]);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False)
    np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
def ausschnitt_vorbereiten(K,A,d,b,regel):
    """ein Rechteck statt des Stücks (Süd, West, Nord, Ost). Außen 400 m Streifen"""
    from pyproj import Transformer
    grob_laden(d,dict(K,grob_rand=[.02,.03,.02,.03]),A,b);G=json.load(open(A+'grob.json'));z=np.load(A+'grob.npy');T=Transformer.from_crs(4326,K['epsg'],always_xy=True);Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);x0,y1,r=G['ziel'][2],G['ziel'][5],G['ziel'][0]
    E=[T.transform(lo,la) for la in (b[0],b[2]) for lo in (b[1],b[3])];xa,xb=[math.floor(f(e[0] for e in E)/100)*100 for f in (min,max)];ya,yb=[math.floor(f(e[1] for e in E)/100)*100 for f in (min,max)]
    st=np.zeros(z.shape,bool);st[int((y1-yb+400)/r):int((y1-ya-400)/r),int((xa+400-x0)/r):int((xb-400-x0)/r)]=True;np.save(A+'stueck.npy',st)
    c=[(xa+400,yb-400),(xb-400,yb-400),(xb-400,ya+400),(xa+400,ya+400)];json.dump(dict(stueck=K['stueck'],km2=round((xb-xa-800)*(yb-ya-800)/1e6,1),regel=regel,linie=[[round(v,5) for v in Ti.transform(*p)[::-1]]+[1000] for p in c+c[:1]]),open(A+'grenze.json','w'));return xa,ya,xb,yb
def laden_karte(nr,was=('z','eis','bild','osm')):
    """Ein Stück aus daten/karten.json (P312): Grenze im Tal aus groben Höhen, dazu 2 km Streifen der Nachbarn. Ohne Stück zählt der Kasten der Konfig (grenzen).
    dom.npy: 1 eigenes Stück, 2 Streifen der Nachbarn (wird mitgerechnet, aber nicht gespeichert), 0 außerhalb."""
    import daten as d,grenze,nachbar,quellen,aus_karte
    from scipy import ndimage as ndi
    from rasterio.features import rasterize
    from rasterio.transform import from_origin
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);res=K['res'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);kasten=K.get('ausschnitt') if probe() else None;regel='Probe'
    if not kasten and rechteck(K):q=K['grenzen'];m=440/111200;c=math.cos(math.radians(q[0]));kasten=[q[0]-m,q[1]-m/c,q[2]+m,q[3]+m/c];regel='Rechteck um den Berg'
    ganz=bool(kasten) and not probe() and aus_karte.gitter(K) is not None      # volles Rechteck aus der fertigen Karte: ihr Gitter, kein Streifen außen
    if os.path.exists(A+'gitter.json'):
        G=json.load(open(A+'gitter.json'));ziel=from_origin(G['ziel'][2],G['ziel'][5],res,res);form=tuple(G['form'])
    else:
        if kasten:xa,ya,xb,yb=ausschnitt_vorbereiten(K,A,d,kasten,regel);ziel=from_origin(xa,yb,res,res);form=(int((yb-ya)//res),int((xb-xa)//res))
        if ganz:
            xa,yb,form=aus_karte.gitter(K);ziel=from_origin(xa,yb,res,res);aus_karte.rechteck_grenze(K,A)
        else:
            if not os.path.exists(A+'grob.npy'):grob_laden(d,K,A,stueck_daten(K['stueck'])['grenzen'])
            if not os.path.exists(A+'grenze.json') and not aus_karte.grenze(K,A):grenze.stueck(nr)
            G=json.load(open(A+'grob.json'));stg=np.load(A+'stueck.npy');x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];rr,cc=np.nonzero(ndi.distance_transform_edt(~stg)*rg<=2000)
            xa,xb,ya,yb=x0+cc.min()*rg-100,x0+cc.max()*rg+100,y1-rr.max()*rg-100,y1-rr.min()*rg+100;xa,yb=math.floor(xa/100)*100,math.ceil(yb/100)*100;form=(int((yb-ya)//res),int((xb-xa)//res))
            mj=os.path.join(MASSIVE,K['ordner'],'massiv.json')
            if os.path.exists(mj):      # Neubau: dasselbe Gitter wie der gespeicherte Stand, damit Felder und ihre Nummern an derselben Stelle bleiben
                M0=json.load(open(mj))
                if M0.get('raster',{}).get('res')==res:xa,yb=M0['ursprung'][0]-res/2,M0['ursprung'][1]+res/2;form=(M0['raster']['ny'],M0['raster']['nx'])
            if aus_karte.gitter(K):xa,yb,form=aus_karte.gitter(K)      # aus der fertigen Karte neu gebaut (aus_karte.py)
            ziel=from_origin(xa,yb,res,res)
        B=ecken(K,ziel.c,ziel.f-form[0]*res,ziel.c+form[1]*res,ziel.f);json.dump(dict(ziel=list(ziel)[:6],form=list(form),B=B),open(A+'gitter.json','w'));print('Gitter',form,'Kasten',[round(v,4) for v in B],'km²',round(form[0]*form[1]*res*res/1e6),flush=True)
    G=json.load(open(A+'gitter.json'));B=G['B'];dom=None
    for f in ('z','z_roh','bild','eis','eis_archiv'):      # nach einem Abbruch mit anderer Grenze kann ein altes Raster in anderer Größe liegen, dann läge alles verschoben
        f=A+f+'.npy'
        if not os.path.exists(f):continue
        q=np.load(f,mmap_mode='r').shape;t=max(1,round(G['form'][0]/q[0]))      # das Bild darf ein ganzes Vielfaches gröber sein
        if any(abs(G['form'][i]/t-q[i])>1 for i in(0,1)):os.remove(f);print('Altes Raster in anderer Größe gelöscht',f,flush=True)
    if not os.path.exists(A+'dom.npy'):
        if ganz:dom=np.ones(form,'u1')
        elif kasten:m=int(400/res);dom=np.full(form,2,'u1');dom[m:-m,m:-m]=1
        else:
            L=json.load(open(A+'grenze.json'))['linie'];xy=[T.transform(lo,la) for la,lo,_ in L];dom=aus_karte.gebiet(K,form)
            if dom is None:dom=rasterize([dict(type='Polygon',coordinates=[xy+[xy[0]]])],out_shape=form,transform=ziel,dtype='uint8')
            dom=nachbar.anschliessen(K,A,G,dom)
            k=6;kl=dom[::k,::k]>0;s=np.kron((ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl,np.ones((k,k),bool))[:form[0],:form[1]];dom[:s.shape[0],:s.shape[1]][s&(dom[:s.shape[0],:s.shape[1]]==0)]=2
        np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if os.path.exists(A+'dom.npy') and dom is None:dom=np.load(A+'dom.npy')
    if 'z' in was and not os.path.exists(A+'z.npy') and (ganz or not kasten):
        z=aus_karte.hoehen(K,A,G)
        if z is not None and any('profil' in t_ for t_ in K.get('tuerme') or []):import tuerme;tuerme.formen(nr,z)      # nur für turm.npz (Umriss und Eis der Türme), ihre Form steckt schon in den Höhen
        if z is not None:np.save(A+'z.npy.teil.npy',z.astype('f4'));os.replace(A+'z.npy.teil.npy',A+'z.npy');print('Höhen',z.shape,round(float(z.min())),round(float(z.max())),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        z=quellen.hoehen(K,A,B,ziel,form,res,dom);n=int((np.isnan(z)&(dom>0)).sum()) if dom is not None else int(np.isnan(z).sum())
        if n:print('Höhen fehlen im Gebiet an',n,'Punkten, dort gilt Copernicus',flush=True)
        if np.isnan(z).any():
            if dom is not None and n:      # im Gebiet wie eine weitere Quelle angeglichen, damit am Rand der Lücke keine Stufe bleibt
                c=quellen.modul('copernicus').hoehen(B,K['epsg'],ziel,form,res);z,_=quellen.zusammen(z,c,res)
            else:
                z0,zl,_=d.dem(*B,K['epsg'],30,hma=False);i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(z0),[(zl.f-(ziel.f-(i+.5)*res))/30-.5,(ziel.c+(j+.5)*res-zl.c)/30-.5],order=1,mode='nearest')
        import formen;z=formen.anwenden(nr,K,A,G,z,dom)
        np.save(A+'z.npy.teil.npy',z.astype('f4'));os.replace(A+'z.npy.teil.npy',A+'z.npy');print('Höhen',z.shape,round(float(z.min())),round(float(z.max())),flush=True);del z
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        if K.get('eis_antarktis') and B[0]<-82.5:import antarktis;geduldig(d);antarktis.bild_ersatz(K,A,B,ziel.c,ziel.f,*form,res)
        else:bild(d,K,A,ziel.c,ziel.f,*form,res)
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);km=lambda e:round(float(e.sum())*res*res/1e6,2)
        for r_ in K.get('rgi_dazu',[]):e|=d.gletscher(*B,K['epsg'],ziel,form,int(r_))      # Karte auf der Grenze zweier Gletschergegenden (Wakhan: 14 und 13)
        if not e.any():print('ACHTUNG, kein einziger Gletscher im Archiv. Gibt es dort welche, ist die Gletschergegend rgi (%s) in der Konfig falsch'%K['rgi'],flush=True)
        if K.get('eis_antarktis'):import antarktis;geduldig(d);e=antarktis.eis(K,A,B,ziel,form)
        if (K.get('vulkan') or {}).get('eis_heute'):import vulkan;np.save(A+'eis_archiv.npy',e);print('Gletscher km² laut Archiv',km(e),flush=True);eh=K['vulkan']['eis_heute'];e=vulkan.eis_heute(e,np.load(A+'bild.npy'),np.load(A+'z.npy'),res,**(eh if isinstance(eh,dict) else {}))
        if K.get('eis_bild'):      # kleine Gletscher stehen im Archiv oft nur als runde Scheiben. eis_bild {"weiter_m": 400, "hell": .42}: Scheibe um weiter_m größer, darin gilt das Eis im Satellitenbild
            import vulkan,cv2;eh=dict(K['eis_bild']) if isinstance(K['eis_bild'],dict) else {};w_=int(float(eh.pop('weiter_m',400))/res);np.save(A+'eis_archiv.npy',e);print('Gletscher km² laut Archiv',km(e),flush=True)
            e=vulkan.eis_heute(cv2.dilate(e.astype('u1'),cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*w_+1,)*2))>0,np.load(A+'bild.npy'),np.load(A+'z.npy'),res,**eh)
        for q in K.get('eis_dazu',[]):      # Eis, das im Gletscherarchiv fehlt (Konfig, mit Grund): Mittellinie und Breite in Metern
            import cv2
            L=np.array([[(x-ziel.c)/res-.5,(ziel.f-y)/res-.5] for x,y in (T.transform(lo,la) for la,lo in q['linie'])],np.int32).reshape(-1,1,2);m=np.zeros(form,'u1');cv2.polylines(m,[L],False,1,int(q['breite']/res));e=np.where(m>0,1,e).astype(e.dtype)
        np.save(A+'eis.npy',e);print('Gletscher km²',km(e),flush=True)
        if any('profil' in t_ for t_ in K.get('tuerme') or []):import tuerme;tuerme.eis_setzen(nr)      # Türme ohne profil (grobe Kegel, hoehen_putzen.nachformen) haben keine eigene Eismaske
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        # der Kasten steht im Dateinamen, sonst bliebe nach geänderter Grenze die alte Landkarte
        geduldig(d);o=d.osm_alles(*B,teile=int(K.get('osm_teile',max(1,min(10,math.ceil(max(form)*res/12000))))),name='osm_%s%s_%s.json'%(K['_schluessel'],probe(),'_'.join('%.3f'%v for v in B)));json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
    if K['gestein'].get('karte') and not os.path.exists(A+'gestein.npz'):import geologie;geologie.rechnen(nr)
if __name__=='__main__':
    K=konfig(sys.argv[1])
    if K.get('felsen'):import klettergarten;klettergarten.laden_kg(sys.argv[1]);klettergarten.wege(sys.argv[1])
    else:laden_karte(sys.argv[1],tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
