"""Probe zu S3.3: Anpassung, Höhenkrankheit und Auszehrung wie in verfahren/spiel/akklimatisieren_probe.py, mit denselben Würfen.
Gegenstück ist KoerperProbe.cs."""
import sys, os, json, time
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'verfahren', 'spiel'))
import akklimatisieren_probe as A
from zufall import Zufall
class P(A.P):
    """Wie die Vorlage, nur zählt das Glück der Tour auch beim Anpassen (Entscheidung vom 24.12.2026, S3.8). Die Vorlage selbst bleibt unverändert."""
    def tag(s, schlaf, hoch=None):
        alt = A.LUECKE; d = 1 - (1 - A.zw(alt, s.h)) ** (1 / 7)
        A.LUECKE = {s.h: 1 - (1 - d * (2 - s.g)) ** 7}              # so holt die Vorlage je Tag genau d mal (2 - Glück) auf
        try: super().tag(schlaf, hoch)
        finally: A.LUECKE = alt
A.P = P
def z(x): return '%.6f' % x

def lauf():
    R = {}
    for name, (vor, gipfel) in A.ECHT.items():                       # Echte Programme, Nacht für Nacht, ohne Flasche
        for h in (1, 3, 4, 5, 6, 8, 10):
            r = Zufall(7); X = []
            for _ in range(300): X.append(A.echt(h, vor, gipfel, r, False))
            R['%s|%d' % (name, h)] = [z(sum(x[i] for x in X) / 300) for i in range(4)] + [sum(x[1] >= g for x in X) for g in (24, 46, 72)]
    for h in (3, 5, 8):                                              # Tagesausflüge nach oben, geschlafen wird unten, danach ganz hinunter
        r = Zufall(11); p = A.P(h, 2500, r); l = []
        for d in range(40):
            p.tag(*((4500, 5600) if d < 20 else (6900,) if d < 30 else (2000,))); l.append('%s|%s|%s' % (z(p.a), z(p.k), z(p.deckel)))
        R['ausfluege|%d' % h] = l
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
