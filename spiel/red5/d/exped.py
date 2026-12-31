"""P1-27/28/30/31: Expedition laufen lassen und mitschreiben.
Aufruf: python3 exped.py <saat> <Berg> [tag|ereignis] [<schritte>] [<monat>]
Ausgabe je Schritt: Datum, Meldungen der Seite, Essenstage; am Ende Namen der Toten."""
import json, sys, re
from hilf import *
saat, berg, wie = int(sys.argv[1]), sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else 'ereignis'
n = int(sys.argv[4]) if len(sys.argv) > 4 else 60
g = neu(saat); stelle(g, 'art', 'Exped', 6); stelle(g, 'berg', berg, 40) or stelle(g, 'gebiet', berg, 80)
if len(sys.argv) > 5: stelle(g, 'monat', sys.argv[5], 12)
import os
if os.environ.get('STIL'): stelle(g, 'stil', os.environ['STIL'], 8)
print({z['id']: z['wert'] for z in g.werte['ziel']['zeilen']})
g.an('ziel', 'weiter')
for _ in range(5):
    if g.seite == 'route':
        g.an('route', 'waehlen', {'id': g.werte['route']['routen'][0]['id']}); g.an('route', 'planen')
    elif g.seite == 'team':
        if os.environ.get('WUERFELN'): g.an('team', 'gewuerfelt')
        print('Team', len(g.werte['team']['leute'])); g.an('team', 'weiter')
    elif g.seite == 'packliste': g.an('packliste', 'los')
    elif g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})
print('Seite', g.seite, '|', wert(g, 'berg'))
essen, letzt = [], ''
for i in range(n):
    if g.seite == 'frage':
        print('  FRAGE', str(g.werte['frage'])[:200]); g.an('frage', 'antwort', {'nr': 0}); continue
    if g.seite == 'berg':
        b = g.werte['berg']; m = [w for w in b['wahl'] if w['geht'] and 'Turn back' not in w['name']]
        if not m: print('  BERG', b['titel'], [(w['name'], w['geht']) for w in b['wahl']]); break
        print('  BERG', b['leiste']['datum'], b['leiste']['uhr'], b['leiste']['ort'], [(w['name'], w['geht'], w.get('warum')) for w in b['wahl']], b['titel'], b['text'][:200]); g.an('berg', 'wahl', {'nr': m[0]['nr']}); continue
    if g.seite != 'expedition': break
    e = g.werte['expedition']
    essen.append(' '.join(v['wert'] for v in e.get('vorraete', []) if v['name'] in ('Food', 'Essen')))
    zeile = f"{e['leiste']['datum']} | jetzt: {[j['titel'] for j in e['jetzt']]} | {e.get('heute')} | {e.get('ablauf') or ''}"
    print(' ', zeile[:600])
    if os.environ.get('LEUTE'): print('     ', [(x['ort'][:14], [l.get('name', '') + ':' + l.get('text', '') for l in x['leute']]) for x in e.get('gruppen', [])])
    if e['jetzt'] and 'Set out' in e['jetzt'][0]['knoepfe']: g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': e['jetzt'][0]['knoepfe'].index('Set out')})
    elif e.get('kann_vorspulen'): g.an('expedition', 'vorspulen', {'wie': wie})
    elif e['jetzt']: g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': 0})
    else: break
    if g.seite == 'expedition' and g.werte['expedition']['leiste']['datum'] + str(g.werte['expedition'].get('heute')) + str(g.werte['expedition']['jetzt']) == e['leiste']['datum'] + str(e.get('heute')) + str(e['jetzt']):
        if not e['jetzt']: break
        g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': 0})
print('Essen', essen); print('Ende auf Seite', g.seite)
if g.seite == 'bericht': print(json.dumps(g.werte['bericht'], ensure_ascii=False)[:1500])
g.ende()
