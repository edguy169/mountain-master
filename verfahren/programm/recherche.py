"""Recherche einer Karte lesen und berichtigen. Die Dateien in recherche/ bleiben immer, wie sie sind, jede Berichtigung steht mit Grund in der Konfig oder in einer Datei daneben.
recherche(K) gibt die Dateien der eigenen Ziele zurück. In einem Ordner können Ziele mehrerer Karten liegen, und eine Karte kann mehrere Ordner haben (Schalter recherche: Nummer, Name oder Liste, recherche_auch, recherche_dazu).

Werte und Verweise       routen_korrektur, route_korrektur, route_wert, eisgefahr_recherche (false), abschnitt_korrektur, folgt_route, stein_regel
Lagen von Hand           wegpunkte_berichtigt (Name, Berg|Name oder Kennung|Name: [Breite, Länge, Höhe]), wegpunkte_korrektur, wegpunkte_route, wegpunkte_neu, zwischenpunkte, wegpunkte_einfuegen, orte_korrektur, berichtigt,
                         konfig/massiv_SCHLUESSEL_wege.json (je Route alle Punkte)
Lagen gerechnet          konfig/wegpunkte_SCHLUESSEL.json (wegpunkte.py), konfig/lage_SCHLUESSEL.json (lage.py, Wände von vorn)
Orte und Lager           orte_zusatz (je Ziel), orte_dazu (ohne Berg), orte_ohne, lager_wert, lager_ohne_wert
Steinschlag aus der Recherche gilt nur bei brüchigem Fels, in Rinnen oder wo die Gefahr eigens beschrieben ist. Sonst zählt die Rechnung aus dem Gelände (Nachtrag vom 24.12.2026)."""
import os,re,json,glob,numpy as np
from laden import P,V,H,ziele,arbeit,probe
LEICHT=('Leichtester Weg','Üblicher Abstieg','Leichteste Route','Abstieg')
def ist_leicht(r):return str(r['name']).startswith(LEICHT) or str(r['id']).endswith(('LEICHTESTER_WEG','ABSTIEG'))
def ordner(K):
    q=K.get('recherche',K.get('recherche_nr',K['nr']));L=(q if isinstance(q,list) else [q])+list(K.get('recherche_auch',[]));return [os.path.join(P,'recherche',n if isinstance(n,str) and not n.isdigit() else 'massiv_%02d'%int(n)) for n in L]
WORT=dict(griffe={'henkel':1,'groß':1,'gut':2,'mittel':3,'klein':4,'glatt':5},haken={'keine':0,'wenige':0})
def zahlen(D):
    """In einem Teil der Recherche stehen Griffe und Haken als Wort. „wenige“ Haken heißt ohne Angabe, dann schätzt das Programm nach den Griffen"""
    for r in D['routen']:
        for a in r.get('abschnitte') or []:
            for k,W in WORT.items():
                v=a.get(k)
                if isinstance(v,str):a[k]=int(v) if v.strip().isdigit() else W.get(v.strip().lower(),0)
def dateien(K):
    zi={q['id'] for q in K.get('gipfel',[]) if q.get('id')}|set(ziele(K) if K.get('stueck') else [])|set(K.get('recherche_dazu',[]));o=[]
    for d in ordner(K):
        for f in sorted(glob.glob(os.path.join(d,'*.json'))):
            D=json.load(open(f,encoding='utf8'))
            if isinstance(D,dict) and D.get('ziel') not in zi and str(D.get('ziel')).startswith('NEU_'):      # manche Dateien schreiben NEU_Gebiet_Name statt NEU|Gebiet|Name
                D['ziel']=next((z for z in zi if z.replace('|','_')==D['ziel']),D['ziel'])
            if isinstance(D,dict) and D.get('routen') is not None and (D.get('ziel') in zi or not zi):zahlen(D);o.append((f,D))
    return o,zi
class Boden:
    """Höhe des gebauten Geländes an einer Stelle"""
    def __init__(s,K):
        from pyproj import Transformer
        A=arbeit(K['_schluessel']);s.da=os.path.exists(A+'z.npy')
        if s.da:s.z=np.load(A+'z.npy',mmap_mode='r');s.G=json.load(open(A+'gitter.json'))['ziel'];s.T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
    def __call__(s,la,lo):
        if not s.da:return None
        X,Y=s.T.transform(lo,la);y,x=(s.G[5]-Y)/s.G[0]-.5,(X-s.G[2])/s.G[0]-.5;i,j=int(np.floor(y)),int(np.floor(x))
        if not(0<=i<s.z.shape[0]-1 and 0<=j<s.z.shape[1]-1):return None
        a=np.asarray(s.z[i:i+2,j:j+2],'f8');u,v=y-i,x-j;return float((a[0,0]*(1-v)+a[0,1]*v)*(1-u)+(a[1,0]*(1-v)+a[1,1]*v)*u)
def dazu(o,t):
    t=(t or '').strip()
    if t and t not in (o.get('offen') or ''):o['offen']=((o.get('offen') or '')+' '+t).strip()
def grenzen(r,um):
    """die Abschnitte beginnen und enden an derselben Stelle wie bisher: alte Höhe eines Wegpunkts durch die neue ersetzen"""
    for a in r['abschnitte']:
        for k in ('von_z','bis_z'):a[k]=um.get(a.get(k),a.get(k))
def verweise(K,R):
    """Leichtester Weg und Abstieg sind Verweise (P336): auf die Route, mit der sie die meisten Punkte teilen (mindestens die Hälfte), bei Gleichstand auf die, deren Namen sie nennen. Vor dem Umlegen der Punkte"""
    wt=lambda n:set(re.findall(r'\w{3,}',str(n).lower()))-{'route','der','die','das','über','weg','leichtester','üblicher','abstieg','leichteste','von','zum','zur','auf'};pk=lambda o:{(p['name'],p['z']) for p in o['wegpunkte']};fo=K.get('folgt_route',{})
    for D in R:
        echt=[o for o in D['routen'] if not ist_leicht(o)]
        for r in D['routen']:
            if r['id'] in fo:
                r['folgt']=fo[r['id']]
                if r['folgt'] is None:r['gleich_wie']=None
                continue
            q=next((o for o in D['routen'] if o['id']==r.get('gleich_wie')),None)
            if q and q.get('gleich_wie')==r['id'] and q['id'] not in fo:(q if ist_leicht(r) and not ist_leicht(q) else r)['gleich_wie']=None      # zwei Einträge verweisen aufeinander: einer behält seine eigene Linie, sonst gibt es keine
            if ist_leicht(r) and not r.get('gleich_wie') and q:continue
            if not ist_leicht(r) or r.get('folgt') or r.get('gleich_wie') or not echt or not r['wegpunkte']:continue
            mx=lambda o,k:max([a.get(k) or 0 for a in o.get('abschnitte') or []] or [0]);mehr=lambda o:max(mx(o,'fels')-mx(r,'fels'),mx(o,'eis')-mx(r,'eis'))      # um so viel ist die Route schwerer als der gesuchte leichte Weg
            halb=[o for o in echt if 2*len(pk(o)&pk(r))>=len(pk(r))]
            if halb and 'bstieg' not in r['name']:      # der leichteste Weg folgt keiner deutlich schwereren Route (an der Rax wurde ein Klettersteig daraus). Beim Abseilen über eine schwere Route ist das dagegen richtig
                halb=[o for o in halb if mehr(o)<2]
                if not halb:print('Leichtester Weg behält seine eigene Linie, alle Routen mit denselben Punkten sind schwerer:',D.get('name'),'|',r['name'],flush=True);continue
            if not halb:continue
            b=max(halb,key=lambda o:(o.get('art')!='ATTEMPT',-max(0,mehr(o)) if 'bstieg' not in r['name'] else 0,len(pk(o)&pk(r))/len(pk(r)),len(wt(o['name'])&wt(r['name'])),-len(pk(o))))
            if 2*len(pk(b)&pk(r))>=len(pk(r)):r['folgt']=b['id']
STEIN=re.compile(r'steinschl|bergsturz|felssturz|brüchig|morsch|schlechtem fels|\blose|locker|schutt|geröll|rinne|schlucht|couloir|goulotte|flaschenhals|eisschlauch',re.I)
def steinschlag(K,R):
    s=K.get('stein_regel') or {}
    for D in R:
        for r in D['routen']:
            for a in r['abschnitte']:
                g=str(a.get('gefahr') or '').lower();a['gefahr']='stein' if 'steinschlag' in g else 'spalten' if 'spalte' in g else 'serac' if g=='eisschlag' else 'wechte' if g=='wechte' else a.get('gefahr')      # die Recherche schreibt dieselbe Gefahr verschieden
                if a.get('gefahr') in ('serac','wechte','spalten') and K.get('eisgefahr_recherche') is False:a['gefahr']=None      # in manchen Recherchen steht „Eisschlag“ an trockenen Felsrissen
                if a.get('gefahr')=='lawine' and K.get('stein_nur_beschrieben') and not a.get('gefahr_stufe'):a['gefahr_stufe']=3 if 'Lawinenkegel' in a['name'] else 2
                if a.get('gefahr')=='serac' and K.get('stein_nur_beschrieben') and not a.get('gefahr_stufe'):a['gefahr_stufe']=2
                if a.get('gefahr')!='stein':continue
                if s:      # Liste von Hand: stark sind bekannte Stellen (Stufe 3), mittel Rinnen und Nordwände (Stufe 2), der Rest zählt nach dem Gelände
                    t=' '.join((a['name'],a.get('baustein') or '',r['name']));a['markant']=any(w in a['name'] for w in s['stark'])
                    if not a['markant'] and not any(w in t for w in s['mittel']):a['gefahr']=None
                elif K.get('stein_nur_beschrieben'):
                    if a.get('fest')=='sehr brüchig' or re.search('teinschlag|schlechtem Fels|morsch',a['name']):a['gefahr_stufe']=3
                    elif a.get('fest')=='brüchig' or STEIN.search(a['name']):a['gefahr_stufe']=2
                    else:a['gefahr']=None
                elif not (a.get('fest') in ('brüchig','sehr brüchig') or a.get('baustein')=='Rinne' or STEIN.search(a['name']+' '+str(a.get('text') or a.get('beschreibung') or ''))):a['stein_unbelegt']=True      # zählt nur, wenn das Feld selbst brüchig ist (bau.py)
def werte(K,R):
    q=K.get('routen_korrektur',[]);q=[dict(route=k,setze=v) for k,v in q.items()] if isinstance(q,dict) else q;nach={}
    ab=K.get('abschnitt_korrektur',[]);nur_name=isinstance(ab,dict) and all(isinstance(v,dict) for v in ab.values())
    for D in R:
        for r in D['routen']:
            for x in q:
                if x['route']==r['id']:
                    for k,v in x['setze'].items():
                        if k=='grund':dazu(r,v)
                        else:r[k]=v
            for x in K.get('route_korrektur',[]):      # Wert der Route und je Abschnitt der Wert, mit Grund
                if x['route']==r['id']:
                    r['wert_fels']=x['fels'];dazu(r,x.get('grund'))
                    for a,v in zip(r['abschnitte'],x['abschnitte']):a['fels']=v
            for x in K.get('route_wert',[]):      # Versuche ohne überlieferten Grad stehen in der Recherche überall mit 3. In einer senkrechten Wand gilt der Wert der leichtesten echten Route daneben
                if x['route']==r['id']:
                    r['wert_fels']=x['fels']
                    for a in r['abschnitte']:a['fels']=x['fels'];a.update(x.get('setze',{}))
            tb=False
            for x in K.get('abschnitte_berichtigt',[]):      # Werte, die an der fertigen Karte nach dem Konzept berichtigt wurden (House-Kamin, Flaschenhals): Berg, Name und Höhe des Abschnitts
                if x['ziel']!=D['ziel']:continue
                for a in r['abschnitte']:
                    if x['name'] in a['name'] and (a['von_z'],a['bis_z'])==(x['von_z'],x['bis_z']):a.update({k:x[k] for k in ('fels','eis','griffe','haken','baustein') if k in x});tb=True
            if tb:
                for k,w in (('fels','wert_fels'),('eis','wert_eis')):r[w]=max([int(a.get(k) or 0) for a in r['abschnitte'] if not a.get('abseilen')]+[int(r.get(w) or 0)])
            t=False
            if nur_name:      # {Name der Route: {Name des Abschnitts: {fels, eis, ...}}}
                C=ab.get(r['name'],{})
                for a in r['abschnitte']:
                    if a['name'] in C:a.update(C[a['name']]);t=True
                if t:dazu(r,K.get('abschnitt_grund'))
            elif isinstance(ab,dict):      # {Kennung: [{name, ..., grund}]}
                for x in ab.get(r['id'],[]):
                    a=next((a for a in r['abschnitte'] if a['name']==x['name']),None)
                    if a is None:print('Berichtigung ohne Abschnitt',r['id'],x['name'],flush=True);continue
                    a.update({k:v for k,v in x.items() if k not in ('name','grund')});dazu(r,x.get('grund'));t=t or 'fels' in x or 'eis' in x
            else:      # [{route, abschnitt, setze, route_setze, grund}]
                fest=set()
                for x in ab:
                    if x['route']!=r['id']:continue
                    for a in r['abschnitte']:
                        if a['name'].startswith(x['abschnitt']):a.update(x['setze']);t=True
                    r.update(x.get('route_setze',{}));fest|=set(x.get('route_setze',{}))
                if t:      # der Wert der Route ist die schwerste Stelle ihrer berichtigten Abschnitte
                    for k,w in (('fels','wert_fels'),('eis','wert_eis')):
                        if w not in fest and not any(x['route']==r['id'] and w in x['setze'] for x in q):r[w]=max([int(a.get(k) or 0) for a in r['abschnitte'] if not a.get('abseilen')]+[0])
def _datei(K,n):
    if probe():      # eine Probe schreibt und liest zuerst in ihrem eigenen Ordner
        f=arbeit(K['_schluessel'])+n+'_probe.json'
        if os.path.exists(f):return f
    f=os.path.join(V,'konfig','%s_%s.json'%(n,K['_schluessel']));alt=K['_alt'].get(n)
    return f if os.path.exists(f) or not alt else os.path.join(V,alt)
def schreibdatei(K,n):return arbeit(K['_schluessel'])+n+'_probe.json' if probe() else os.path.join(V,'konfig','%s_%s.json'%(n,K['_schluessel']))
def wegpunktdatei(K):return _datei(K,'wegpunkte')
def lagedatei(K):return _datei(K,'lage')
def lagen(K,R):
    B=K.get('wegpunkte_berichtigt',{});hoch=None;gp={q.get('id'):q for q in K.get('gipfel',[])};wk=K.get('wegpunkte_korrektur',[]);wg=K.get('_wege') or {}
    kw={(q['name'],q.get('z')):q for q in wk} if isinstance(wk,list) else {}
    def setze(p,la,lo,z=None):p['lat'],p['lon'],p['_neu']=la,lo,True;p['z']=p['z'] if z is None else z
    for D in R:
        g=gp.get(D['ziel'])
        if g and g.get('lage'):      # der Gipfel ist auf seine gemessene Stelle gerückt, seine Wegpunkte gehen mit
            for p in D.get('orte',[])+[p for r in D['routen'] for p in r['wegpunkte']]:
                if abs(p['lat']-D['lat'])<2e-5 and abs(p['lon']-D['lon'])<2e-5:setze(p,g['lat'],g['lon'])
        for r in D['routen']:
            w=wg.get('routen',{}).get(r['id'])
            if isinstance(w,dict):      # neue Punkte der Route und der Punkt, an dem jeder Abschnitt endet (Front Range)
                r['wegpunkte']=[dict(p,_neu=True) for p in w['wegpunkte']];z=[p['z'] for p in r['wegpunkte']];e=[0]+w['ende_punkt'];assert len(e)==len(r['abschnitte'])+1,r['id']
                for a,i,j in zip(r['abschnitte'],e,e[1:]):a['von_z'],a['bis_z']=z[i],z[j]
                r['ende_punkt']=w['ende_punkt'];r['_ende_n']=len(r['wegpunkte'])
                if w.get('verlauf'):r['verlauf']=w['verlauf']
            elif w:      # alle Punkte der Route von Hand auf die richtige Bergseite gesetzt
                assert len(w)==len(r['wegpunkte']),r['id'];grenzen(r,{p['z']:x[2] for p,x in zip(r['wegpunkte'],w)})
                for p,x in zip(r['wegpunkte'],w):
                    setze(p,*x[:3])
                    if len(x)>3:p['name']=x[3]
                for pos,name,la,lo,z in wg.get('zusatz',{}).get(r['id'],[]):r['wegpunkte'].insert(pos,dict(r['wegpunkte'][pos-1],name=name,lat=la,lon=lo,z=z))
                zs=wg.get('zustieg',{}).get(r['id'])
                if zs:a0=r['abschnitte'][0];r['abschnitte'].insert(0,dict(a0,name='Zustieg über den Gletscher',bis_z=zs[0],fels=zs[1],eis=zs[2],baustein='Flacher Gletscher',griffe=None,gefahr=None,markant=None));a0['von_z']=zs[0]
            for x in K.get('wegpunkte_route',[]):      # eigene Linie für eine einzelne Route
                if x['route']!=r['id']:continue
                grenzen(r,{p['z']:v[2] for p,v in zip(r['wegpunkte'],x['punkte']) if v})
                for p,v in zip(r['wegpunkte'],x['punkte']):
                    if v:setze(p,*v);p['genau']='geschätzt'
            N=K.get('wegpunkte_neu',{}).get(r['id'])
            if N:      # Lage mit dem Werkzeug neu bestimmt (lagen.py setzen), die Abschnitte enden an den Höhen dieser Punkte
                r['wegpunkte']=[dict(name=n,lat=la,lon=lo,z=z,genau='geschätzt',_neu=True) for n,la,lo,z in N['punkte']];von=N['punkte'][0][3]
                if N.get('enden'):
                    for a,b in zip(r['abschnitte'],N['enden']+[N['punkte'][-1][3]]):a['von_z']=von;a['bis_z']=b;von=b
                dazu(r,K.get('wegpunkte_grund'))
            if isinstance(wk,dict):
                for x in wk.get(r['id'],[]):
                    if x.get('neu'):r['wegpunkte'].insert(x['nach']+1,dict(name=x.get('name') or 'Zwischenpunkt',lat=x['lat'],lon=x['lon'],z=x['z'],genau='geschätzt',_neu=True))
                    elif x.get('weg'):r['wegpunkte']=[p for p in r['wegpunkte'] if p['name']!=x['name']]
                    else:p=next(p for p in r['wegpunkte'] if p['name']==x['name']);p.update({k:x[k] for k in ('lat','lon','z') if k in x},genau='geschätzt',_neu=True)
                    dazu(r,x.get('grund'))
            n=0
            for p in r['wegpunkte']:
                q=kw.get((p['name'],p['z'])) or kw.get((p['name'],None))
                if q:
                    if 'z_neu' in q:grenzen(r,{p['z']:q['z_neu']})
                    setze(p,q['lat'],q['lon'],q.get('z_neu'));n+=1
                q=B.get(r['id']+'|'+p['name']) or B.get(D['name']+'|'+p['name']) or B.get(p['name'])      # Name für alle Routen, Berg|Name oder Kennung|Name. Ein vierter Wert ist der richtige Name
                if q:
                    setze(p,*q[:3]);n+=1
                    if len(q)>3:p['name']=q[3]
            if n:r['_berichtigt']=n
            for x in K.get('zwischenpunkte',[]):      # Punkte zwischen zwei Wegpunkten, wo die gerade Linie durch falsches Gelände liefe
                if x.get('route',r['id'])!=r['id'] or x.get('berg',D['name'])!=D['name']:continue      # gleiche Lagernamen an zwei Bergen
                na=[p['name'] for p in r['wegpunkte']];i=next((i for i in range(len(na)-1) if na[i]==x['von'] and na[i+1]==x['nach']),None)
                if i is None:continue
                r['wegpunkte'][i+1:i+1]=[dict(name=p[0],lat=p[1],lon=p[2],z=p[3],genau='geschätzt',_neu=True) if isinstance(p,list) else dict(p,genau='geschätzt',_neu=True) for p in x['punkte']]
                if x.get('abschnitt') and i==0 and r['abschnitte'][0]['bis_z']>x['abschnitt']['bis_z']:r['abschnitte'].insert(0,dict(x['abschnitt'],von_z=r['abschnitte'][0]['von_z']));r['abschnitte'][1]['von_z']=x['abschnitt']['bis_z']
            x=(K.get('berichtigt') or {})
            if r['id'] in x.get('gelaende',[]):r['verlauf']='gelaende'      # geht über Eis und Geröll, nie durch ein Wandnetz
            x=dict(x.get('routen',{}).get(r['id'],{}))
            if x:      # Höhen aus dem Gelände, die Grenzen der Abschnitte wandern mit
                hoch=hoch or Boden(K);um={};f=lambda la,lo,z:z if hoch(la,lo) is None else int(round(hoch(la,lo)))
                for y in x.pop('dazu',[]):i=next(i for i,p in enumerate(r['wegpunkte']) if p['name']==y['nach']);r['wegpunkte'].insert(i+1,dict(name=y['name'],lat=y['lat'],lon=y['lon'],z=f(y['lat'],y['lon'],r['wegpunkte'][i]['z']),genau='geschätzt',_neu=True))
                for p in r['wegpunkte']:
                    if p['name'] in x:la,lo=x[p['name']][:2];z=f(la,lo,p['z']);um[p['z']]=z;setze(p,la,lo,z)
                grenzen(r,um);dazu(r,'Lage im Gelände berichtigt: '+', '.join(x)+'.')
        for o in D.get('orte',[]):
            q=kw.get((o['name'],o['z'])) or kw.get((o['name'],None))
            if q:setze(o,q['lat'],q['lon'],q.get('z_neu'))
            q=B.get(D['name']+'|'+o['name']) or B.get(o['name'])
            if q:
                setze(o,*q[:3])
                if len(q)>3:o['name']=q[3]
            q=wg.get('orte',{}).get('%s|%s'%(o['name'],o['z'])) or wg.get('orte',{}).get(o['name'])
            if isinstance(q,dict):
                setze(o,q['lat'],q['lon'],q['z'])
                if q.get('lager') is not None:o['lager']=q['lager']
            elif q:setze(o,*q[:3])
            q=K.get('orte_korrektur',{});q=q.get(D['name']+'|'+o['name']) or q.get(o['name'])      # Berg|Name geht vor
            if q:o.update(q)
            q=(K.get('berichtigt') or {}).get('orte',{}).get(o['name'])
            if q:hoch=hoch or Boden(K);h=hoch(*q[:2]);setze(o,q[0],q[1],None if h is None else int(round(h)))
    f=wegpunktdatei(K)
    if os.path.exists(f):      # Lage auf dem wirklichen Grat, in der Rinne oder in der Wand (wegpunkte.py)
        W=json.load(open(f,encoding='utf8'))
        for D in R:
            for r in D['routen']:
                if r['id'] in W['routen']:r['wegpunkte']=W['routen'][r['id']]
            for o in D.get('orte',[]):
                q=W['orte'].get('%s|%s'%(o['name'],o['z']))
                if q:o['lat'],o['lon']=q
    f=lagedatei(K)
    if os.path.exists(f):import lage;R=lage.setzen(K,R,json.load(open(f,encoding='utf8')))
    verlegt(K,R)
    return R
def verlegt(K,R):
    """Linien, die durch viel steileres Gelände liefen als in der Recherche (KARTEN-E, linien_steil.py): geschätzte Punkte an ihrer neuen Lage und Zwischenpunkte"""
    f=os.path.join(V,'karten_eichen_wege.json')
    if not os.path.exists(f):return
    U=json.load(open(f,encoding='utf8')).get(K.get('ordner'),[])
    for D in R:
        for r in D['routen']:
            for u in U:
                if u['route']!=r['id'] or not u.get('felder'):continue
                for v in u['verschoben']:
                    for p in r['wegpunkte']:
                        if p['name']==v['name'] and abs(p['z']-v['z'])<=1 and p.get('genau') not in ('belegt','genau',True):p.update(lat=v['lat'],lon=v['lon'],_neu=True)
                for v in reversed(u['dazu']):
                    i=next((i for i,p in enumerate(r['wegpunkte']) if p['name']==v['nach'] and abs(p['z']-v['nach_z'])<=1),None)
                    if i is not None and i<len(r['wegpunkte'])-1:r['wegpunkte'].insert(i+1,dict(name='Zwischenpunkt',lat=v['lat'],lon=v['lon'],z=v['z'],genau='geschätzt',zwischen=True,_neu=True))
def einfuegen(K,R,nur_anker=False):
    """Zusätzliche Punkte für einzelne Routen (wegpunkte_einfuegen, mit Grund). Mit teilt wird der Abschnitt an dieser Höhe geteilt, der untere Teil bekommt Namen und Wert"""
    for q in K.get('wegpunkte_einfuegen',[]):
        if nur_anker and not q.get('anker'):continue
        for D in R:
            for r in D.get('routen',[]):
                if q['route'] not in (r['name'],r['id']):continue
                n=[p.get('name') for p in r['wegpunkte']];t=q.get('teilt')
                if q['nach'] in n and q['name'] not in n:r['wegpunkte'].insert(n.index(q['nach'])+1,dict(name=q['name'],lat=q['lat'],lon=q['lon'],z=q['z'],genau='geschätzt',**({} if q.get('anker') else dict(zwischen=True))))
                if t and not any(a['name']==t['name'] for a in r['abschnitte']):
                    i=next((i for i,a in enumerate(r['abschnitte']) if a['von_z']<q['z']<a['bis_z']),None)
                    if i is not None:a=r['abschnitte'][i];r['abschnitte'].insert(i,dict(a,name=t['name'],bis_z=q['z'],fels=t.get('fels',0),eis=t.get('eis',0),gefahr=None,markant=False,baustein=t.get('baustein','Flacher Gletscher')));a['von_z']=q['z']
def recherche(K,roh=False):
    L,zi=dateien(K);R=[D for _,D in L];fehlt=zi-{D['ziel'] for D in R}
    if fehlt and not roh:print('Ziele ohne Recherche',sorted(fehlt),flush=True)
    if roh:return R
    verweise(K,R);steinschlag(K,R);werte(K,R);R=lagen(K,R);lw=K.get('lager_wert',{})
    for D in R:
        if K.get('orte_ohne'):D['orte']=[o for o in D.get('orte',[]) if o['name'] not in K['orte_ohne']]
        for r in D['routen']:      # beginnt die Beschreibung erst am Wandfuß, die Linie aber an der Hütte: eigener Abschnitt für den Zustieg, sonst gilt dort der Grad der Wand
            a,w=r['abschnitte'],r['wegpunkte']
            if a and w and not r.get('ende_punkt') and a[0]['von_z']-w[0]['z']>30 and max(a[0].get('fels') or 0,a[0].get('eis') or 0)>=3 and not a[0].get('abseilen'):
                a.insert(0,dict(a[0],name='Zustieg zum Wandfuß',von_z=w[0]['z'],bis_z=a[0]['von_z'],baustein='Weg und Geröll',fels=0,eis=0,haken=0,griffe=0,markant=False,gefahr=None,abseilen=False,fest=None));b_=a[1]['von_z'];n_=next((i for i,p in enumerate(w) if i and not p.get('zwischen') and abs(p['z']-b_)<=30),0);w[1:n_]=[p for p in w[1:n_] if not p.get('zwischen')]      # ohne dichte Punkte sucht sich der Zustieg selbst den leichtesten Weg
        D['orte']=D.get('orte',[])+[dict(o) for o in K.get('orte_zusatz',[]) if o.get('ziel',D['ziel'])==D['ziel']]
        nr_=any(isinstance(q.get('lager'),(int,float)) and q['lager']>3 for q in D['orte'])
        for o in D['orte']:
            if nr_ and isinstance(o.get('lager'),(int,float)) and (re.search(r'\bLager %d\b'%o['lager'],o['name']) or o['lager']==0 and 'asislager' in o['name']):o['lager']=None      # hier steht die Nummer des Lagers statt der Güte des Platzes (K2, Broad Peak und neun weitere Karten)
            elif isinstance(o.get('lager'),(int,float)) and o['lager']>3:o['lager']=3 if o['art']=='huette' else None      # bei Hütten stand hier die Zahl der Betten
            if o.get('lager') is None and o['name'] in lw:o['lager']=lw[o['name']]      # wie gut man dort liegt (0 bis 3)
            if o['art']=='lager' and K.get('lager_ohne_wert'):      # ein bekanntes Lager ohne Angabe ist ein enger Platz, ein Biwak oder eine Schneehöhle ein Notbiwak
                if isinstance(o.get('lager'),str):o['_unterkunft']=o['lager']
                if not isinstance(o.get('lager'),(int,float)):o['lager']=1 if any(q in o['name'] for q in ('Biwak','Schneehöhle','Eishöhle')) else K['lager_ohne_wert']
    for D in R:
        for r in D['routen']:
            n=sum(1 for p in r['wegpunkte'] if p.get('_neu'))
            if n:dazu(r,'%d Wegpunkte lagen in der Recherche neben ihrem Platz und sind am gemessenen Gelände neu gesetzt.'%n)
    einfuegen(K,R)
    if K.get('orte_dazu'):q=K['orte_dazu'];R.append(dict(ziel='ORTE',name='Orte im Tal',lat=q[0]['lat'],lon=q[0]['lon'],hoehe=0,routen=[],orte=[dict(o) for o in q]))      # Dorf, Zeltplätze und Pässe ohne Berg
    return R
