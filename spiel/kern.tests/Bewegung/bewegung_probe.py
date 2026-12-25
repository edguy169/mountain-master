"""Probe zu S3.1 und S3.2: Stellen und Etappen aus verfahren/spiel/etappen_probe.py an allen Routen im Yosemite-Tal und an den drei Routen von Hand,
dazu Seilschaften, allein losgehen und Fixseile legen aus verfahren/spiel/nicht_allein.py. Gegenstück ist BewegungProbe.cs.
Die Vorlage rechnet Längen mit halber Genauigkeit (float32), hier wird mit voller gerechnet und dann ihre eigene Einteilung benutzt."""
import sys, os, json, time, itertools
import numpy as np
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
sys.path.insert(0, os.path.join(WURZEL, 'verfahren', 'spiel'))
sys.path.insert(0, os.path.join(WURZEL, 'verfahren'))
import packung                                          # gepackte Karten seit Schritt 4c
import etappen_probe as E
import nicht_allein as N
def z(x): return '%.6f' % (x + 0.0)
def kurz(e): return [[x['n'], z(x['l']), z(x['hm']), x['w'], x['g'], bool(x['p']), z(x['min'])] for x in e]

def routen():
    d = json.load(open(E.M + '/felder.json', encoding='utf8')); b = packung.felder_roh(E.M); n = d['n']
    C = {s['name']: np.frombuffer(b, '<' + s['typ'], n, s['von']).astype('f8' if s['typ'] == 'f4' else 'i8').tolist() for s in d['spalten'] if s['name'] in ('x', 'y', 'z', 'fels', 'eis', 'gefahr_stein', 'gefahr_law', 'gefahr_serac')}
    platz = {o['feld'] for o in json.load(open(E.M + '/orte.json', encoding='utf8')) if o['art'] in ('lager', 'gipfel', 'huette')}
    aus = {}
    for r in json.load(open(E.M + '/routen.json', encoding='utf8')):
        F = r['felder']
        if len(F) < 2 or r.get('pendel'): continue          # das Pendeln (P346) kennt die Vorlage nicht
        P = [(C['x'][i], C['y'][i], C['z'][i]) for i in F]; D = [np.sqrt((a[0] - c[0]) ** 2 + (a[1] - c[1]) ** 2 + (a[2] - c[2]) ** 2) for a, c in zip(P, P[1:])]
        k = r['laenge_m'] / max(1, sum(D)); m = len(F)
        f = [(float(((D[i - 1] / 2 if i else 0) + (D[i] / 2 if i < m - 1 else 0)) * k), (P[min(i + 1, m - 1)][2] - P[max(i - 1, 0)][2]) / 2, max(C['fels'][j], C['eis'][j]),
              max(C['gefahr_stein'][j], C['gefahr_law'][j], C['gefahr_serac'][j]), 'x' if j in platz else '') for i, j in enumerate(F)]
        st = E.stellen(f); aus[r['id']] = [len(st), z(sum(s['min'] for s in st)), kurz(E.etappen(st))]
    return aus

def lauf():
    R = dict(routen=routen(), hand={k: kurz(E.etappen(E.stellen(E.teile(f)))) for k, f in E.HAND.items()})
    R['seilschaften'] = [[N.seilschaften(n, g) for n in range(0, 41)] for g in ('gletscher', 'fels', 'firn')]
    R['firn_bleibt'] = [N.seilschaften(sum(j), 'firn', j) for j in ([4], [2, 2], [3, 2, 4], [5], [1, 3], [6, 2])]
    R['darf_los'] = [N.darf_los(n, *k)[0] for n in (1, 2) for k in itertools.product((False, True), repeat=9)]
    R['seile_legen'] = [None if (x := N.seile_legen(l, m, k)) is None else z(x) for l in (2, 3, 4, 6) for m in (100, 300, 500, 900) for k in (3, 6, 9)]
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
