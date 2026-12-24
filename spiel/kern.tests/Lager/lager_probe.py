"""Probe zu S3.6: Packliste wie in verfahren/spiel/packliste.py und Planen ohne Chef wie in verfahren/spiel/leiten.py (aus planen_probe.py).
Gegenstück ist LagerProbe.cs."""
import sys, os, json, time
W = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..'); sys.path.insert(0, os.path.join(W, 'verfahren', 'spiel'))
import packliste as PL
import leiten as L
from entscheiden import Person
from zufall import Zufall
ID = {m['name']: m['id'] for t in PL.MARKT for m in t['modelle']}
ARTEN = ['Allein ohne Seil', 'Allein', 'Alpinstil', 'Selbstständig', 'Unterstützt', 'Belagerung']

def feld(r):
    fels = r.randint(1, 10) if r.random() < .5 else 0; eis = r.randint(1, 8) if r.random() < .4 else 0
    return dict(steil=r.randint(0, 90), hoehe=float(r.randint(8, 120)), fels=fels, eis=eis, haken=r.randint(0, 4) if fels else 0, lager=r.randint(0, 3), spalten=r.randint(0, 3) if r.random() < .2 else 0,
                stein=.001 if r.random() < .3 else 0, law=1 if r.random() < .2 else 0, schnee=1 if r.random() < .4 else 0)

def kurz(x): return [x['stunden'], x['naechte'], '%.1f' % x['preis'], '%.1f' % x['kg'], sorted('%s|%d|%.1f|%.1f|%s' % (ID.get(y['modell'], t.lower()), y['menge'], y['preis'], y['kg'], y['stufe'] == 'Reserve') for t, y in x['teile'].items())]

def lauf():
    R = {}; r = Zufall(3); l = []
    for i in range(1500):
        auf = [feld(r) for _ in range(r.randint(1, 25))]; ab = [feld(r) for _ in range(r.randint(1, 15))]; art = r.randint(0, 5); n = 1 if art < 2 else r.randint(2, 12)
        k = [dict(fels=r.randint(1, 10), eis=r.randint(1, 10)) for _ in range(n)]; j = r.randint(1963, 2020); frei = r.random() < .3; steckt = r.random() < .2; lager = r.random() < .2
        l.append(kurz(PL.packliste(auf, ab, k, j, frei=frei, art=ARTEN[art], haken_stecken=steckt, lager_aus_material=lager)))
    R['packliste'] = l
    try:                                                                # Die Muster aus der Vorlage am El Capitan brauchen numpy
        S0 = PL.lade(); Ro, S, f = S0; nr = lambda n: PL.kette(next(x for x in Ro if x['name'] == n), f, S); k7 = [dict(fels=7, eis=4)]
        R['the_nose'] = [kurz(PL.packliste(nr('The Nose'), nr('East Ledges'), k7 * 2, 1963)), kurz(PL.packliste(nr('The Nose'), nr('East Ledges'), k7 * 4, 1963, art='Selbstständig')),
                         kurz(PL.packliste(nr('The Nose'), nr('East Ledges'), [dict(fels=10, eis=4)] * 2, 2000, frei=True)), kurz(PL.packliste(nr('Freerider'), nr('East Ledges'), [dict(fels=10, eis=4)], 2017, art='Allein ohne Seil'))]
    except ImportError: pass
    r = Zufall(4); l = []
    for i in range(500):
        n = r.randint(2, 7); G = [Person(str(q), ('verantwortungslos',) if r.random() < .2 else (), fuehrung=r.randint(1, 10), orientierung=r.randint(1, 10), risiko=r.randint(1, 10), ueberleben=r.randint(1, 10)) for q in range(n)]
        for p in G: p.vertrauen = {o.name: r.randint(20, 100) for o in G}
        lust = r.random() < .8; a = L.anfuehrer(G); auf = L.aufgaben_verteilen(G)
        l.append([L.wer_plant(G, G[0], lust).name, a.name if a else '-', '-' if n <= 2 else ''.join(auf[q][0] for q in ('Route', 'Wetter', 'Packen'))])
    R['ohne_chef'] = l
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
