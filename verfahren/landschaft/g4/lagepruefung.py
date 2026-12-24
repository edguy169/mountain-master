"""Liegen die Routen auf der Bergseite, die ihr Name nennt, und stehen die Hütten an ihrem Platz? python3 lagepruefung.py NN  (Nachtrag vom 24.12.2026, Punkt 1)
Verglichen wird die Lage nach der Recherche und die berichtigte Lage in der Konfig. Hütten und benannte Punkte gegen OpenStreetMap, Routen nach der Himmelsrichtung ihres oberen Teils vom Gipfel aus."""
import sys,json,re,math,numpy as np
from laden import *
RI=[('nordost',45),('nordwest',315),('südost',135),('südwest',225),('nord',0),('süd',180),('ost',90),('west',270)]
nr=int(sys.argv[1]);K=konfig(nr);A=arbeit(nr);O=json.load(open(A+'osm.json'));kw={(q['name'],q['z']):q for q in K['wegpunkte_korrektur']};GP={g['name']:(g['lat'],g['lon']) for g in K['gipfel']}
m=lambda a,b:math.hypot((a[0]-b[0])*111200,(a[1]-b[1])*111200*math.cos(math.radians(a[0])))
wink=lambda a,b:math.degrees(math.atan2((b[1]-a[1])*math.cos(math.radians(a[0])),b[0]-a[0]))%360
diff=lambda a,b:abs((a-b+180)%360-180)
P=[p for p in O['punkte'] if p.get('name')]
def in_osm(n):
    n=re.sub('^Gipfel ','',n).lower();return [(p['la'],p['lo']) for p in P if p['name'].lower()==n or (len(n)>8 and (n in p['name'].lower()))]
def gebaeude(la,lo):      # Hütten sind in der Landkarte Gebäude, die der Bau nicht mitlädt: im Umkreis von 700 m nachfragen
    import requests,time,xml.etree.ElementTree as E
    for _ in range(12):
        r=requests.get('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%(lo-.009,la-.0063,lo+.009,la+.0063)),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=90)
        if r.status_code!=429:break
        time.sleep(30)
    if not r.ok:return []
    X=E.fromstring(r.content);N={n.get('id'):(float(n.get('lat')),float(n.get('lon'))) for n in X.findall('node')};aus=[]
    for w in X.findall('way')+X.findall('node'):
        t={q.get('k'):q.get('v') for q in w.findall('tag')}
        if t.get('tourism') in ('alpine_hut','wilderness_hut') or t.get('amenity')=='shelter' or t.get('natural')=='water':
            p=[N[q.get('ref')] for q in w.findall('nd') if q.get('ref') in N] or [(float(w.get('lat') or 0),float(w.get('lon') or 0))];aus.append(min(p,key=lambda x:m(x,(la,lo))) if t.get('natural') else (sum(a for a,b in p)/len(p),sum(b for a,b in p)/len(p)));print('     Landkarte:',t.get('name'),round(m(aus[-1],(la,lo))),'m')
    return aus
fertig=set();hf=0;hn=0;schlimm=[]
for d in recherche_dateien(K):
    D=json.load(open(d))
    for p in [p for r in D['routen'] for p in r['wegpunkte']]+D.get('orte',[]):
        k=(p['name'],p['z'])
        if k in fertig:continue
        fertig.add(k);q=kw.get(k)
        if re.search('hütte|haus|biwak|hospiz|stausee|becherhaus',p['name'],re.I) and not re.search('über|unter|hinter',p['name']):
            hn+=1;neu=(q['lat'],q['lon']) if q else (p['lat'],p['lon']);c=in_osm(p['name']) or gebaeude(*neu);w0=m((p['lat'],p['lon']),neu);w1=min((m(neu,x) for x in c),default=None);hf+=w0>150
            print('Hütte',p['name'],p['z'],'| Recherche',round(w0),'m daneben | jetzt zur Landkarte',None if w1 is None else round(w1),'m')
print('Hütten',hn,'davon in der Recherche über 150 m daneben',hf)
nf=nn=0
for d in recherche_dateien(K):
    D=json.load(open(d))
    for r in D['routen']:
        if r.get('folgt') or r['name'].startswith(('Leichtester','Üblicher')) or r['name'].startswith(('Abstieg',)):continue
        g=GP.get(D['name']);alt=[(p['lat'],p['lon'],p['z']) for p in r['wegpunkte']];neu=[]
        for p in r['wegpunkte']:q=kw.get((p['name'],p['z']));neu.append((q['lat'],q['lon'],p['z']) if q else (p['lat'],p['lon'],p['z']))
        weg=[m(a,b) for a,b in zip(alt,neu)];nn+=len(weg);nf+=sum(w>150 for w in weg)
        t=(r['name']+' '+' '.join(a['name'] for a in r['abschnitte'])).lower();ri=[(n,w) for n,w in RI if re.search(n+'(anstieg|grat|wand|flanke|rücken|pfeiler)|von '+n+'en',r['name'].lower())][:1]
        oben=lambda L:[round(wink(g,p)) for p in L[:-1] if 40<m(g,p)][-2:]
        s=''
        if ri:
            a,b=oben(alt),oben(neu);ok=lambda x:bool(x) and min(diff(v,ri[0][1]) for v in x)<=60;s='soll %s | Recherche %s %s | jetzt %s %s'%(ri[0],a,'ok' if ok(a) else 'FALSCH',b,'ok' if ok(b) else 'PRÜFEN')
        print('Route',D['name'],'|',r['name'][:40],'| Punkte daneben',[round(w) for w in weg],'|',s or 'ohne Himmelsrichtung, jetzt %s'%oben(neu))
print('Wegpunkte',nn,'davon in der Recherche über 150 m daneben',nf)
