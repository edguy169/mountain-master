"""Probe zu S4.2: Wie viele Tage der Aufbau einer Lagerkette dauert, wie in verfahren/spiel/lagerplan/p98.py, aber mit dem Würfel des Spiels. Gegenstück ist LagerplanProbe.cs."""
import sys, os, json, time, io, contextlib
H = os.path.dirname(os.path.abspath(__file__)); S = os.path.join(H, '..', '..', '..', 'verfahren', 'spiel'); sys.path.insert(0, S)
from zufall import Zufall
alt = os.getcwd(); os.chdir(os.path.join(S, 'lagerplan'))
try:
    G = {'__name__': 'probe'}
    with contextlib.redirect_stdout(io.StringIO()): exec(open('p98.py', encoding='utf8').read().split("import sys\ndef setr")[0], G)
finally: os.chdir(alt)
PL = [(5300, 8850, 1.3, [6400, 7300, 8000], 1), (5300, 8850, 1.3, [6060, 6400, 7250, 8000], 2), (5300, 8850, 1.3, [6060, 6400, 6950, 7450, 8000], 2), (5300, 8850, 1.3, [5900, 6200, 6460, 6750, 7050, 7350, 7650, 8000], 3), (4600, 7200, 1.3, [5600, 6400], 1)]
def summe(l):
    """Neueres Python rechnet sum() mit Ausgleich der Rundung, C# nicht. Hier zählt einfaches Addieren."""
    s = 0
    for x in l: s += x
    return s
G['sum'] = summe
def lauf():
    A = []
    for b, gi, ge, L, a in PL:
        for kl, ht in ((4, 0), (8, 4), (12, 20)):
            for o2 in (0, 1):
                for rw, rs in ((2, 3), (0, 0)):
                    G['RW'], G['RS'] = rw, rs
                    A.append(' '.join(str(G['ex3'](b, L, a, gi, kl, ht, 5, o2, Zufall(i), gel=lambda h: ge)) for i in range(20)))
    return {'tage': A}
if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
