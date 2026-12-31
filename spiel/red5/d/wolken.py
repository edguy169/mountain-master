"""RED5-D, Lücke "Bewölkung hält keinen auf": Expedition vorspulen und zählen, an welchen Tagen oben "cloudy" steht und trotzdem gewartet wird.
Aufruf: python3 wolken.py <saat> <Berg> <schritte>"""
import sys, json, collections
from hilf import *
saat, berg, n = int(sys.argv[1]), sys.argv[2], int(sys.argv[3])
g = neu(saat); stelle(g, 'art', 'Exped', 6); stelle(g, 'berg', berg, 40) or stelle(g, 'gebiet', berg, 80); stelle(g, 'stil', 'porters', 8)
g.an('ziel', 'weiter')
for _ in range(6):
    if g.seite == 'route': g.an('route', 'waehlen', {'id': g.werte['route']['routen'][0]['id']}); g.an('route', 'planen')
    elif g.seite == 'team': g.an('team', 'gewuerfelt'); g.an('team', 'weiter')
    elif g.seite == 'packliste': g.an('packliste', 'los')
    elif g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})
z = collections.Counter(); erst = True
for i in range(n):
    if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0}); continue
    if g.seite != 'expedition': break
    e = g.werte['expedition']
    if erst: print(sorted(e.keys()), e['leiste']); erst = False
    text = json.dumps(e, ensure_ascii=False); w = str(e['leiste'].get('wetter'))
    wart = 'weather is too bad' in text
    z[(w.split(', ')[-1], wart)] += 1
    if wart and 'cloudy' in w:
        import re as _r; print('  WARTET', e['leiste']['datum'], e['leiste']['ort'], w, _r.findall(r'[^"]{0,80}weather is too bad[^"]{0,60}', text)[:2])
    if 'cloudy' in w: print('   ', e['leiste']['datum'], w, '|', str(e.get('heute'))[:160], '|', str(e.get('ablauf'))[:0], [j['titel'] for j in e['jetzt']], str([x.get('grund') or x.get('text') for x in e.get('gruppen', [])])[:200])
    if e.get('kann_vorspulen'): g.an('expedition', 'vorspulen', {'wie': 'tag'})
    elif e['jetzt']: g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': 0})
    else: break
print(dict(z)); g.ende()
