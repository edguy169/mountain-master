"""P1-16 und P1-17: The Nose allein, Route ansehen und zurueck; Startzeit ohne Seil. Aufruf: python3 nose_route.py"""
import json, re
from hilf import *

def nose(saat, stil='Alone', frei='No'):
    g = neu(saat); stelle(g, 'gebiet', 'Yosemite'); stelle(g, 'berg', 'El Capitan', 40); stelle(g, 'route', 'The Nose', 40)
    ok = stelle(g, 'stil', stil, 8)
    if stil == 'Alone': stelle(g, 'frei', frei, 3)
    g.an('ziel', 'weiter')
    for _ in range(4):
        if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})
        elif g.seite == 'team': g.an('team', 'weiter')
    if g.seite == 'packliste': g.an('packliste', 'los')
    return g

def bild(g):
    e = g.werte.get('expedition', {}); return json.dumps({k: e.get(k) for k in ('jetzt', 'heute')}, ensure_ascii=False)

if __name__ == '__main__':
    g = nose(106)
    print('Stil', wert(g, 'stil'), wert(g, 'route'), '| Seite', g.seite)
    def pack():
        p = g.werte.get('packliste', {}); return json.dumps({k: v for k, v in p.items() if k != 'rucksaecke'}, ensure_ascii=False)
    print('vorher:', bild(g)[:600])
    g.an('expedition', 'jetzt', {'nr': 0, 'knopf': 4}) if False else None
    g.ende()
    g = nose(106)
    print([k for k in g.werte if k in ('packliste', 'expedition')]); print(pack()[:1500])
    g.ende()
    for s in (105, 301, 302, 303, 304, 305):
        g = nose(s, 'without a rope'); g2 = None
        print(s, wert(g, 'stil'), g.werte['expedition']['jetzt'][0]['titel']); g.ende()
