"""Welches Gebiet enthält welchen Berg: dreht die Gebiete durch und sucht die genannten Berge."""
import sys
from hilf import *
g = neu(1); such = sys.argv[1:]; gesehen = []
for _ in range(300):
    a = wert(g, 'gebiet')
    if a in gesehen: break
    gesehen.append(a)
    erste = wert(g, 'berg')
    for i in range(40):
        for s in such:
            if s.lower() in wert(g, 'berg').lower(): print(s, '->', a, '/', wert(g, 'berg'))
        g.an('ziel', 'zeile_aendern', {'zeile': 'berg', 'richtung': 1})
        if wert(g, 'berg') == erste: break
    g.an('ziel', 'zeile_aendern', {'zeile': 'gebiet', 'richtung': 1})
print(len(gesehen), 'Gebiete')
g.ende()
