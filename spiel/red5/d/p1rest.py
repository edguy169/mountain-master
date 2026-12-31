"""RED5-D: Prüfer 1, Funde 6, 7, 8, 36. python3 p1rest.py <saat> "<Gebiet>/<Berg>" <Routenteil> ..."""
import json, sys, time
from hilf import *
saat, ort, teile = int(sys.argv[1]), sys.argv[2], sys.argv[3:]
g = neu(saat); gebiet, _, gipfel = ort.partition('/')
assert stelle(g, 'gebiet', gebiet, 300) and stelle(g, 'berg', gipfel, 40)
z = g.werte['ziel']; print('ZIEL Felder:', sorted(z), '| Zeilen:', [q['id'] for q in z['zeilen']])
g.an('ziel', 'in_3d'); r = g.werte.get('route', {})
for _ in range(60):
    if not r.get('laedt'): break
    time.sleep(1); g.an('route', 'start_fragen'); r = g.werte['route']
print('laedt', r.get('laedt'), '| angaben', r.get('angaben'))
print('Seite', g.seite, '| Felder', sorted(r))
for q in r.get('routen', []): print('  ROUTE', {k: v for k, v in q.items() if k not in ('linie', 'punkte', 'profil')})
for teil in teile:
    x = [q for q in r.get('routen', []) if teil.lower() in q.get('name', '').lower()]
    if not x: continue
    g.an('route', 'waehlen', {'id': x[0]['id']}); w = g.werte['route']
    print('GEWÄHLT', teil, '| angaben', w.get('angaben'), '|', {k: w[k] for k in ('einschaetzung', 'urteil', 'text', 'naechte') if k in w})
    g.an('route', 'planen')
    for _ in range(3):
        if g.seite == 'team': g.an('team', 'weiter')
    p = g.werte.get(g.seite, {})
    print('  Seite', g.seite, '|', {k: p[k] for k in p if k not in ('spalten', 'leute', 'bild', 'profil', 'karte', 'gesicht', 'leiste')})
    g.an(g.seite, 'zurueck'); g.an('ziel', 'in_3d'); r = g.werte.get('route', r)
g.ende()
