"""Prüfregel für Bergseiten und Hütten: python3 lagepruefung.py KARTE   oder   python3 lagepruefung.py ORDNER_EINER_FERTIGEN_KARTE [...] [--ohnenetz] [--json DATEI]
Bergseiten: Steht im Namen einer Route eine Himmelsrichtung (Nordwand, Hörnli-Südostgrat, West Face, Arête Nord), muss die Route dort liegen. Zwei Messungen: wohin schauen ihre steilen Felder, und auf welcher
  Seite des Endpunkts liegen ihre letzten 700 m. FALSCH: beide (oder die einzige) liegen über 90 Grad daneben. PRÜFEN: über 60 Grad daneben. So bleibt Platz für Grate, die sich krümmen.
Hütten, Pässe: Gleicher Name in der Landkarte (OpenStreetMap) im Umkreis von 3 km. FALSCH: über 300 m daneben (Pässe 400 m). PRÜFEN: über 150 m, oder wenn die Namen nicht ganz gleich sind.
Ohne Netz, ohne Treffer oder ohne Himmelsrichtung im Namen gibt es nur einen Hinweis, keinen Fehler. Die Prüfung ändert nichts an der Karte."""
import sys,os,re,json,math,hashlib,time,difflib,unicodedata,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
R4=dict(n=0,ne=45,no=45,e=90,o=90,se=135,so=135,s=180,sw=225,w=270,nw=315)
WORT={'nordnordost':22,'ostnordost':67,'ostsüdost':112,'südsüdost':157,'südsüdwest':202,'westsüdwest':247,'westnordwest':292,'nordnordwest':337,'nordost':45,'südost':135,'südwest':225,'nordwest':315,'nord':0,'ost':90,'süd':180,'west':270}
GRATE='grat|kante|sporn|rippe|rücken|schulter';WAENDE='wand|flanke|pfeiler|couloir|rinne|seite|gletscher|schlucht|verschneidung|eisfeld|firn|platte|hang'
EN={'northeast':45,'north-east':45,'southeast':135,'south-east':135,'southwest':225,'south-west':225,'northwest':315,'north-west':315,'north':0,'east':90,'south':180,'west':270}
RO={'nord-est':45,'sud-est':135,'sud-ouest':225,'sud-ovest':225,'nord-ouest':315,'nord-ovest':315,'nordest':45,'sudest':135,'sudouest':225,'sudovest':225,'nordouest':315,'nordovest':315,'noreste':45,'sureste':135,'suroeste':225,'noroeste':315,'nord':0,'norte':0,'sud':180,'sur':180,'est':90,'este':90,'ouest':270,'ovest':270,'oeste':270}
EN_G='ridge|arete|arête|buttress|rib|spur|edge|shoulder';EN_W='face|couloir|pillar|gully|wall|flank|side|glacier|slope|chimney'
RO_G='arête|arete|éperon|eperon|cresta|spigolo|arista|espolón|espolon|filo';RO_W='face|versant|pilier|couloir|parete|pilastro|canalone|cara|pared|pilar|voie'
def richtungen(name):
    """[(Grad, 'grat' oder 'wand', Text)] aus dem Namen. Nur eindeutige Wörter, sonst keine"""
    t=unicodedata.normalize('NFC',name.lower());o=[]
    t=re.sub(r'\((erst|vor|direkt von)[^)]*\)','',t);t=re.sub(r'\b(north|south|east|west) (america|tyrol|africa)n?\b','',t)      # North America Wall ist keine Nordwand
    for m in re.finditer(r'\b('+'|'.join(WORT)+r')[ -]?('+GRATE+'|'+WAENDE+r')\w{0,4}\b',t):o.append((WORT[m[1]],'grat' if re.match(GRATE,m[2]) else 'wand',m[0]))
    for m in re.finditer(r'\b(nno|no|ono|oso|so|sso|ssw|sw|wsw|wnw|nw|nnw|n|o|s|w)-(grat|kante|sporn|rippe|wand|flanke|pfeiler)\b',t):
        q={'nno':22,'ono':67,'oso':112,'sso':157,'ssw':202,'wsw':247,'wnw':292,'nnw':337}.get(m[1],R4.get(m[1]));o.append((q,'grat' if re.match(GRATE,m[2]) else 'wand',m[0]))
    for m in re.finditer(r'\b('+'|'.join(EN)+r')\s+(?:\w+\s+)?('+EN_G+'|'+EN_W+r')\b',t):o.append((EN[m[1]],'grat' if re.match(EN_G,m[2]) else 'wand',m[0]))
    for m in re.finditer(r'\b('+RO_G+'|'+RO_W+r')\s+('+'|'.join(RO)+r')\b',t):o.append((RO[m[2]],'grat' if re.match(RO_G,m[1]) else 'wand',m[0]))
    for m in re.finditer(r'\b(?:südlich|nördlich|östlich|westlich|unter|neben|links|rechts|bis zu[rm]?|zu[rm]?|gegenüber)\w*\s+(?:de[rsmn]\s+)?(\S+)',t):o=[q for q in o if not q[2].startswith(m[1][:8]) or len(m[1])<5]      # „links der Nordwand“ sagt nichts über die eigene Seite
    u={}
    for q in o:u.setdefault(q[0],q)
    return list(u.values())
diff=lambda a,b:abs((a-b+180)%360-180)
def meter(a,b):return math.hypot((a[0]-b[0])*111200,(a[1]-b[1])*111200*math.cos(math.radians(a[0])))
def mittel(w,g):
    x,y=float((np.sin(w)*g).sum()),float((np.cos(w)*g).sum());s=math.hypot(x,y)/max(float(np.sum(g)),1e-9);return (math.degrees(math.atan2(x,y))%360,s)
class Karte:
    def __init__(s,O):
        import packung as PK
        s.O=O.rstrip('/')+'/';s.kopf=json.load(open(s.O+'massiv.json',encoding='utf8'));fj=json.load(open(s.O+'felder.json'));b=PK.felder_roh(s.O);s.n=fj['n'];s.F={c['name']:np.frombuffer(b,'<'+c['typ'],s.n,c['von']) for c in fj['spalten'] if c['name'] in ('x','y','z','steil','richtung','art')}
        s.routen=json.load(open(s.O+'routen.json',encoding='utf8'));s.orte=json.load(open(s.O+'orte.json',encoding='utf8'))
        from pyproj import Transformer
        T=Transformer.from_crs(s.kopf['epsg'],4326,always_xy=True);u=s.kopf['ursprung'];s.ll=lambda x,y:(lambda q:(q[1],q[0]))(T.transform(u[0]+x,u[1]-y))
def seiten(K):
    """je Route mit Himmelsrichtung: gemessene Seite und Urteil"""
    F=K.F;o=[];ohne=0;gz={q['name']:q for q in K.orte if q['art']=='gipfel'}
    for r in K.routen:
        L=richtungen(r['name']);k=np.array(r.get('felder') or [],int)
        if r.get('folgt') or not len(k):continue
        if not L:ohne+=1;continue
        z=r['linie'][-1];d=np.hypot(F['x'][k]-z[0],F['y'][k]-z[1]);M={}
        q=k[(F['steil'][k]>=45)&(F['richtung'][k]<255)&(F['z'][k]>z[2]-1200)]
        if len(q)>=3:
            a,s=mittel(F['richtung'][q]*2.*math.pi/180,F['steil'][q].astype(float))
            if s>.35:M['felder']=a
        q=k[(d>40)&(d<700)&(F['z'][k]<z[2]-15)]
        if len(q)>=2:
            a,s=mittel(np.arctan2(F['x'][q]-z[0],z[1]-F['y'][q]),np.ones(len(q)))
            if s>.35:M['lage']=a
        if not M:ohne+=1;continue
        def daneben(g,art):
            w=[diff(M[x],g) for x in (('lage','felder') if art=='grat' else ('felder','lage')) if x in M]
            if art=='grat' and 'lage' in M:return w[0]
            return min(w)
        w,b=min(((daneben(g,art),(g,art,t)) for g,art,t in L),key=lambda q:q[0]);u='ok' if w<=60 else 'PRÜFEN' if w<=90 or (w<=125 and re.search('pfeiler|buttress|pillar|pilier|pilastro|abseil',r['name'].lower())) else 'FALSCH'      # ein Pfeiler heißt oft nach seinem Platz in der Wand, nicht nach der Bergseite
        o.append(dict(route=r['name'],id=r['id'],ziel=r['ziel'],name=b[2],soll=b[0],gemessen={x:round(v) for x,v in M.items()},daneben=round(w),urteil=u,mehrere=len(L)>1))
    return o,ohne
FUELL=set('rifugio bivacco bivouac refuge hütte huette hut cabane capanna biwak schutzhaus haus gite refugio lager camp col passo joch sattel scharte forcella forcola colle brèche breche bocchetta paß pass alte alter neue neues altes nuovo vecchio ancien nouveau ruine cai sac cas dav sat club alpin alpino monte mont cima della delle dello degli dell des der die das von vom und oder zum zur bei auf the les'.split())
def woerter(t):return {w for w in re.findall(r'[a-z0-9]{3,}',unicodedata.normalize('NFKD',t.replace('ß','ss')).encode('ascii','ignore').decode().lower())}
def passt(a,b):
    a,b=woerter(a),woerter(b);x,y=a-FUELL,b-FUELL
    if not x or not y:x,y=a,b
    n=sum(any(p==q or (len(p)>4 and difflib.SequenceMatcher(None,p,q).ratio()>.86) or (len(q)>5 and (p.startswith(q) or q.startswith(p))) for q in y) for p in x);return n>=max(1,len(x) if 'zwischen' in a else min(len(x),len(y)))
SORTE=[('brèche','breche','scharte','forcella','bocchetta','notch','gap'),('col','colle','passo','pass','joch','sattel','la','paß')]
def genau_gleich(a,b):
    """meinen zwei Namen sicher dasselbe? Kein Zusatz wie „supérieur“, keine Brèche statt eines Col"""
    k=lambda t:re.sub(r'\(.*?\)','',t);x,y=woerter(k(a))-FUELL,woerter(k(b))-FUELL;f=lambda x,y:all(any(p==q or difflib.SequenceMatcher(None,p,q).ratio()>.8 or p.startswith(q) or q.startswith(p) for q in y) for p in x);s=lambda t:{i for i,w in enumerate(SORTE) if set(re.findall(r'\w+',t.lower()))&set(w)}
    return f(x,y) and f(y,x) and not(s(k(a)) and s(k(b)) and not s(k(a))&s(k(b)))
NETZ=[True]
def landkarte(la,lo,weit=.02):
    """benannte Hütten, Pässe und Gebäude der Landkarte rund um eine Stelle. Antworten bleiben in ~/mm_daten/osm_kacheln. None ohne Netz"""
    import requests,xml.etree.ElementTree as ET
    D=os.path.join(os.environ.get('MM_DATEN',os.path.expanduser('~/mm_daten')),'osm_orte');os.makedirs(D,exist_ok=True);la,lo=round(la,3),round(lo,3);f=os.path.join(D,'%.3f_%.3f_%.3f.json'%(la,lo,weit))
    if os.path.exists(f):return json.load(open(f))
    if not NETZ[0]:return None
    o=[];k=1/math.cos(math.radians(la))
    def hol(b,t=0):
        for v in range(6):
            try:r=requests.get('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%b),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=90)
            except requests.RequestException:time.sleep(5);continue
            if r.status_code in (429,509):time.sleep(min(int(r.headers.get('Retry-After') or 20*(v+1)),180));continue
            break
        else:raise ConnectionError
        if r.status_code==400 and t<3:
            x,y=(b[0]+b[2])/2,(b[1]+b[3])/2
            for q in ((b[0],b[1],x,y),(x,b[1],b[2],y),(b[0],y,x,b[3]),(x,y,b[2],b[3])):hol(q,t+1)
            return
        if not r.ok:raise ConnectionError
        X=ET.fromstring(r.content);N={n.get('id'):(float(n.get('lat')),float(n.get('lon'))) for n in X.findall('node')}
        for e in X:
            if e.tag not in ('node','way'):continue
            t_={q.get('k'):q.get('v') for q in e.findall('tag')};na=[t_[x] for x in ('name','name:de','name:en','name:it','name:fr','alt_name','old_name','official_name') if t_.get(x)]
            if not na:continue
            art='huette' if t_.get('tourism') in ('alpine_hut','wilderness_hut','hotel','guest_house','hostel','chalet','camp_site') or t_.get('amenity') in ('shelter','restaurant') or t_.get('building') else 'scharte' if t_.get('natural')=='saddle' or t_.get('mountain_pass') else 'gipfel' if t_.get('natural')=='peak' else 'ort' if t_.get('place') or t_.get('aerialway')=='station' or t_.get('natural')=='water' else None
            p=[N[e.get('id')]] if e.tag=='node' else [N[q.get('ref')] for q in e.findall('nd') if q.get('ref') in N]
            if art and p:o.append([na,art,round(sum(q[0] for q in p)/len(p),6),round(sum(q[1] for q in p)/len(p),6)])
        time.sleep(.5)
    try:hol((lo-weit*k,la-weit,lo+weit*k,la+weit))
    except ConnectionError:NETZ[0]=False;print('Kein Netz zur Landkarte, Hütten bleiben ungeprüft (Hinweis, kein Fehler)',flush=True);return None
    json.dump(o,open(f,'w'),ensure_ascii=False);return o
def orte(K,arten=('huette','scharte')):
    o=[]
    for p in K.orte:
        if p['art'] not in arten:continue
        la,lo=K.ll(p['x'],p['y']);L=landkarte(la,lo);e=dict(ort=p['name'],art=p['art'],z=p['z'],lat=round(la,5),lon=round(lo,5));best=None
        for na,art,a,b in L or []:
            if art!=p['art']:continue      # eine Hütte nur gegen Hütten, ein Pass nur gegen Pässe
            if any(passt(p['name'],n) for n in na):
                m=meter((la,lo),(a,b))
                if best is None or m<best[0]:best=(m,next(n for n in na if passt(p['name'],n)),a,b)
        g,s=(300,150) if p['art']=='huette' else (400,200)
        if L is None:e['urteil']='ohne Netz'
        elif best is None:e['urteil']='ohne Treffer'
        else:e.update(landkarte=best[1],daneben=round(best[0]),dort=[best[2],best[3]],urteil='ok' if best[0]<=s else 'PRÜFEN' if best[0]<=g or not genau_gleich(p['name'],best[1]) or re.search(r'\balte|ehemalig|ruine|frühere|vecchi|ancien',p['name'].lower()) else 'FALSCH')      # alte und neue Hütte stehen oft an verschiedenen Stellen
        o.append(e)
    return o
def pruefen(O,laut=True):
    K=Karte(O);S,ohne=seiten(K);P=orte(K);z=lambda L,u:sum(q['urteil']==u for q in L)
    if laut:
        print('Karte',K.kopf['ordner'],K.kopf['name'])
        for q in sorted((q for q in S if q['urteil']!='ok'),key=lambda q:-q['daneben']):print('  %-7s Route „%s“ (%s), soll %d Grad, gemessen %s'%(q['urteil'],q['route'],q['ziel'].split('|')[-1][-40:],q['soll'],q['gemessen']))
        for q in P:
            if q['urteil'] in ('FALSCH','PRÜFEN'):print('  %-7s %s „%s“ %d m neben der Landkarte (%s bei %.5f, %.5f)'%(q['urteil'],{'huette':'Hütte','scharte':'Pass'}[q['art']],q['ort'],q['daneben'],q['landkarte'],*q['dort']))
        print('Routen mit Himmelsrichtung %d: falsch %d, prüfen %d (ohne Himmelsrichtung %d) | Hütten und Pässe %d: falsch %d, prüfen %d, ohne Treffer %d%s'%(len(S),z(S,'FALSCH'),z(S,'PRÜFEN'),ohne,len(P),z(P,'FALSCH'),z(P,'PRÜFEN'),z(P,'ohne Treffer'),', ohne Netz %d'%z(P,'ohne Netz') if z(P,'ohne Netz') else ''))
    return dict(ordner=K.kopf['ordner'],name=K.kopf['name'],routen=S,ohne_richtung=ohne,orte=P)
if __name__=='__main__':
    print('ACHTUNG: Keine Webseiten öffnen (kein WebFetch, WebSearch, Browser), jede müsste der Auftraggeber von Hand erlauben. Unklares mit OpenStreetMap und Gelände klären, als geschätzt kennzeichnen, weiterbauen.',file=sys.stderr,flush=True)
    a=sys.argv[1:];NETZ[0]='--ohnenetz' not in a;aus=a[a.index('--json')+1] if '--json' in a else None;a=[q for i,q in enumerate(a) if not q.startswith('--') and (i==0 or a[i-1]!='--json')];E=[]
    for q in a:
        if not os.path.exists(os.path.join(q,'massiv.json')):from laden import konfig,MASSIVE;q=os.path.join(MASSIVE,konfig(q)['ordner'])
        E.append(pruefen(q))
    if aus:json.dump(E,open(aus,'w',encoding='utf8'),ensure_ascii=False,indent=1)
    sys.exit(1 if any(q['urteil']=='FALSCH' for e in E for q in e['routen']+e['orte']) else 0)
