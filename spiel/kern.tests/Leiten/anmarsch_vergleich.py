"""Probe zu S4.7: der grobe Anmarsch aus verfahren/spiel/anmarsch_probe.py mit dem Würfel, den Python und C# gleich rechnen. Gegenstück ist MarschProbe.cs."""
import sys, os, json, time
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'verfahren', 'spiel'))
import anmarsch_probe as A
from zufall import Zufall
WEGE = (('Everest Süd', 1963, 0, 200, 0, 0), ('Everest Süd', 1975, 1, 60, 0, 0), ('Everest Süd', 2010, 1, 20, 0, 0), ('K2', 1963, 0, 150, 1, 0), ('K2', 2000, 0, 100, 1, 0), ('Masherbrum und Hushe-Tal', 1963, 0, 80, 1, 0), ('Nanga Parbat Diamir', 1963, 0, 60, 1, 0), ('Makalu', 1963, 0, 150, 0, 1), ('Cordillera Blanca', 1963, 0, 0, 0, 0))
ART = {'Träger streiken': 1, 'Brücke oder Weg weg': 2, 'Last verloren': 3, 'jemand krank': 4, 'Schnee oder Sturm': 5}
def lauf(n=400):
    r = Zufall('anmarsch'); aus = []
    for name, jahr, flug, tr, ka, nass in WEGE:
        b, s, t, h0 = A.weg(name, jahr, flug); g = []; z = [0] * 6
        for i in range(n):
            tage, c, p = A.lauf(b, t, h0, ('mutig', 'normal', 'vorsichtig')[i % 3], r, tr, ka, nass, 2 + i % 9); g.append(tage)
            for k, v in c.items(): z[ART[k]] += v
        z[0] = sum(g); aus.append('%s %d: %d Gehtage, %s, %s' % (name, jahr, t, ' '.join(map(str, z)), ' '.join(map(str, sorted(g)[::n // 20]))))
    return aus
if __name__ == '__main__':
    t0 = time.perf_counter(); e = lauf(); print(json.dumps({'ergebnis': {'wege': e}, 'zeit_s': time.perf_counter() - t0}, ensure_ascii=False))
