"""P1-52/53: Abenteuer packen, warnt die Packseite beim Essen? Und was passiert am ersten Tag.
Aufruf: python3 abent_pack.py <saat> <Name> [<essen-klicks: -1 weniger, +1 mehr>]"""
import json, os, sys
from hilf import *
saat, name = int(sys.argv[1]), sys.argv[2]; klicks = int(sys.argv[3]) if len(sys.argv) > 3 else 0
g = neu(saat); stelle(g, 'art', 'Adventur', 6); stelle(g, 'gebiet', name, 40)
g.an('ziel', 'weiter')
for _ in range(4):
    if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})
    elif g.seite == 'team':
        if os.environ.get('ZWEI'): g.an('team', 'gewuerfelt')
        print('Team', len(g.werte['team']['leute'])); g.an('team', 'weiter')
def p(): return g.werte['proviant']
for _ in range(abs(klicks)): g.an('proviant', 'zeile_aendern', {'zeile': 'essen', 'richtung': 1 if klicks > 0 else -1})
print('Packen:', wert(g, 'gebiet'), [(z['name'], z['wert']) for z in p()['zeilen']][:2], [(a['name'], a['wert'], a['art']) for a in p()['angaben']])
g.an('proviant', 'los'); 
for i in range(int(sys.argv[4]) if len(sys.argv) > 4 else 3):
    w = g.werte.get(g.seite, {}); print(' ', g.seite, ' / '.join(w.get('text', []))[:400], w.get('frage', ''), [x.get('name') for x in w.get('wahl', [])])
    if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})
    elif g.seite == 'abenteuer' and w.get('wahl'): g.an('abenteuer', 'wahl', {'nr': w['wahl'][0].get('nr', 0)})
    elif g.seite == 'abenteuer': g.an('abenteuer', 'weiter', {'wie': 'tag'})
    else: break
g.ende()
