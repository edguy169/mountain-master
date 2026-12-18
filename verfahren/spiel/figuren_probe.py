"""Probe zu P209: prüft die 59 neuen Figuren und ihre Beziehungen. Start: python3 verfahren/spiel/figuren_probe.py"""
import json
D='daten/'
F=json.load(open(D+'figuren_neu.json'))['figuren'];B=json.load(open(D+'beziehungen_1963.json'))['paare'];O=json.load(open(D+'organisatoren_und_gaeste.json'))['organisatoren']
KOST=[0,1,2,3,4,5,6,8,10,13,16]
assert len(F)==59 and len({f['name'] for f in F})==59 and [f['id'] for f in F]==list(range(91,150))
for f in F:
    assert sum(KOST[v] for v in f['skills'].values())==f['skill_budget_weighted_cost'],f['name']
    assert 3<=len(f['personality_trait_ids'])<=6 and len(f['physical_trait_ids'])<=2 and 2<=len(f['positive_preference_ids'])<=4 and len(f['region_interest_ids'])<=2 and len(f['hard_aversions_or_constraints'])<=2,f['name']
    if f['rolle']=='Organisator':assert 5<=f['skills']['leadership']<=9
org=[f for f in F if f['rolle']=='Organisator'];assert len(org)==20 and len(O['vorgefertigt'])==21
s={frozenset((p['a'],p['b'])) for p in B};assert len(s)==len(B)==134
for p in B:
    for v,y in(p['a_zu_b'],p['b_zu_a']):assert 0<=v<=100 and v<=y+30,p
L=json.load(open(D+'erfolge_bis_1962.json'))['leistungen'];n={f['name'] for f in F}
assert all(any(x in l['wer'] for l in L) for x in n)
print('59 Figuren, 39 Kletterer, 20 Organisatoren, 134 Paare, jede Figur hat mindestens einen Erfolg. Alles stimmt.')
print('Klettert nicht:',[f['name'] for f in org if 'NO_CLIMBING' in f['hard_aversions_or_constraints']])
