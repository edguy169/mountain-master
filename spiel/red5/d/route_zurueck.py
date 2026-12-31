"""P1-16: beim Aendern East Ledges ansehen, planen, auf der Packseite zurueck. Aufruf: python3 route_zurueck.py <saat>"""
import json, sys
from nose_route import *

def lage(g):
    e = g.werte['expedition']; return json.dumps({'jetzt': [(j['titel'], j.get('grund')) for j in e['jetzt']], 'leiste': e['leiste'].get('wetter'), 'rest': {k: v for k, v in e.items() if k in ('werte', 'angaben', 'kurz', 'zeilen', 'route')}}, ensure_ascii=False)

def naechte(g):
    s = json.dumps({k: v for k, v in g.werte['expedition'].items()}, ensure_ascii=False)
    i = s.find('Nights on the way'); return s[i-10:i+90] if i >= 0 else 'keine Zeile'

saat = int(sys.argv[1]) if len(sys.argv) > 1 else 106
g = nose(saat); print('vorher :', naechte(g), '|', g.werte['expedition']['jetzt'][0]['grund'])
g.an('expedition', 'jetzt', {'nr': 0, 'knopf': 4})
g.an('route', 'waehlen', {'id': 'MM_NEU_EL_CAPITAN_EAST_LEDGES'}); g.an('route', 'planen'); print('Seite', g.seite, [k for k in g.werte.get(g.seite, {}) if k != 'rucksaecke'])
g.an(g.seite, 'zurueck'); print('Seite', g.seite)
if g.seite == 'route':
    print('Routenliste an:', [r['name'] for r in g.werte['route']['routen'] if r['an']]); g.an('route', 'zurueck'); print('Seite', g.seite)
print('nachher:', naechte(g), '|', g.werte['expedition']['jetzt'][0]['grund'], '| Route:', wert(g, 'route') if 'ziel' in g.werte else '')
g.ende()
