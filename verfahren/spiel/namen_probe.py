"""Probe zu P211: Spielnamen, echte Routennamen und wer bei jeder alten Route als Erster steht. Start: python3 verfahren/spiel/namen_probe.py"""
import json,collections
D='daten/'
R=json.load(open(D+'routen.json'));G=json.load(open(D+'personen_geschichte.json'))['leute'];P={p['name']:p for p in G}
def routenname(x,echt=False):return x['name'] if echt else x.get('name_spiel',x['name'])
def zeile(x):
    e=x['erste']
    if 'text' in e:return e['text']
    return ('' if e['jahr_art']=='genau' else 'um ')+str(e['jahr'])+', '+', '.join(w['name']+(' [Profil]' if w['profil'] else '') for w in e['wer'])
c=collections.Counter()
for l in R.values():
    for x in l:
        if x['entry_type']!='ROUTE':continue
        if x['route_status_1963']!='EXISTING_BY_1963':assert 'name_spiel' not in x and 'erste' not in x;continue
        e=x['erste'];c['alte Routen']+=1;c['mit eigenem Spielnamen']+='name_spiel' in x
        if 'text' in e:c['alte Wege']+=1;continue
        assert e['wer'] and 1780<=e['jahr']<=1962,(x['name'],e)
        for w in e['wer']:
            p=P.get(w['name'])
            if w['profil']=='Hall of Fame':assert p and p['hall_of_fame'],w
            if p and not p['hall_of_fame']:assert w['profil'] is None
            if p and p['gestorben']:assert e['jahr']<=p['gestorben'],(x['name'],w,e)
print(dict(c));h=[p for p in G if p['hall_of_fame']];print('Hall of Fame',len(h),'davon leben',sum(p['lebt_1963'] for p in h))
for i in('ROUTE_DENALI_WEST_BUTTRESS',):pass
for k,t in(('EIGER','Heckmair'),('MATTERHORN','Hörnli'),('EVEREST','South Col'),('COOK','Hillary'),('CIVETTA','Solleder')):
    for b,l in R.items():
        if k in b:
            for x in l:
                if t in x['name'] and 'erste' in x:print(routenname(x),'| echt:',routenname(x,True),'|',zeile(x))
