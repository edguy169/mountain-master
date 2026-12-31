"""RED5-D: P1-47 (Essen und Seil bleiben unten) und P8-F18 (Alpinstil ohne Traeger)."""
import json
from hilf import *

g = neu(119); stelle(g, 'berg', 'Eiger', 320) or stelle(g, 'gebiet', 'Eiger', 320); stelle(g, 'route', 'Japanese', 30); g.an('ziel', 'weiter')
for _ in range(3):
    if g.seite == 'team': g.an('team', 'weiter')
w = g.werte['packliste']; namen = [s['name'] for s in w['spalten']]; print('Spalten', namen)
unten = next(i for i, n in enumerate(namen) if 'Stays' in n)
for weg in ('Food', 'Rope', 'Down', 'Bivouac', 'Helmet'):
    for i, s in enumerate(g.werte['packliste']['spalten']):
        if i == unten: continue
        for j, t in enumerate(s['teile']):
            if t['name'].startswith(weg): g.an('packliste', 'verschieben', {'von': i, 'teil': j, 'nach': unten}); break
w = g.werte['packliste']; print('unten:', [t['name'] for t in w['spalten'][unten]['teile']], '| gepackt', w.get('gepackt'), '| fehlt', str(w.get('fehlt'))[:400])
g.an('packliste', 'los')
for _ in range(3):
    if g.seite == 'frage': print('FRAGE', json.dumps(g.werte['frage'], ensure_ascii=False)[:400]); g.an('frage', 'antwort', {'nr': 0})
e = g.werte.get('expedition', {}); print('Seite', g.seite, '|', [j['titel'] for j in e.get('jetzt', [])], '|', json.dumps({k: e[k] for k in e if k in ('vorraete', 'heute', 'ablauf', 'plan')}, ensure_ascii=False)[:700])
g.ende()

for stil in ('Alpine', 'porters', 'Siege'):
    g = neu(5); stelle(g, 'art', 'Exped', 6); stelle(g, 'berg', 'Annapurna', 60) or stelle(g, 'gebiet', 'Annapurna', 320); stelle(g, 'stil', stil, 8)
    print('Stil', stil, '| Zeilen', [(z['id'], z['wert']) for z in g.werte['ziel']['zeilen'] if z['id'] in ('stil', 'traeger', 'flaschen', 'hochtraeger')], [z['id'] for z in g.werte['ziel']['zeilen']]); g.ende()
