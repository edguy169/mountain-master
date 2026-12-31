"""Werte der Felder entlang einer Route. python3 -I routenfelder.py <Kartenordner> <Route-ID-Teil>"""
import json,sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from mmf import felder as lies
d=sys.argv[1]+'/';f,n,S=lies(d)
r=[x for x in json.load(open(d+'routen.json')) if sys.argv[2] in x['id']][0]
felder=r.get('felder_ids') or r['felder'];abs_=r['abschnitte']
if isinstance(felder,int):
    m=json.load(open(d+'massiv.json'));print('felder nur Zahl');
bs=f['verzeichnis']['baustein']
for i,a in enumerate(abs_):
    ids=felder[a['felder_von']:a['felder_bis']+1]
    h={}
    for x in ids:h[S['fels'][x]]=h.get(S['fels'][x],0)+1
    print(f"Abschnitt {a['name']}: laut Route fels {a['fels']}; Felder {len(ids)}, Fels je Feld {dict(sorted(h.items()))}, Wandfelder {sum(1 for x in ids if S['wand'][x])}")
