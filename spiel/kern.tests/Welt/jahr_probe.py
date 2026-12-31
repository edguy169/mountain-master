"""Probe zu S1.2: Was es in jedem Jahr von 1963 bis 2020 gibt, unabhängig aus den Daten gerechnet. Gegenstück ist JahrProbe.cs."""
import json, os, sys, time, math, re
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
def lies(*p): return json.load(open(os.path.join(WURZEL, *p), encoding='utf8'))

NAME = re.compile(r'Normalweg|[Ll]eichteste[rn]? (Weg|Route)|[Üü]bliche[rn]? Abstieg')
TEXT = re.compile(r'(^|\. )(Leichteste Route|Leichtester Weg|Üblicher Abstieg)(?! (der|des|in|durch) )')
def leicht(r): return r['art'] == 'ROUTE' and bool(NAME.search(r['name']) or TEXT.search(r['offen'] or ''))      # P335

def lauf():
    A = lies('daten', 'ausruestung.json'); H = lies('daten', 'hochtraeger.json')['je_saison']; V = lies('daten', 'versorgen_am_berg.json')['hoehenmedizin']; R = {}
    def zahl(reg, was, j):
        t = sorted((int(k), v[was]) for k, v in H[reg].items()); a, b = [(x, y) for x, y in zip(t, t[1:]) if x[0] <= j <= y[0]][0]
        return math.floor(a[1] + (b[1] - a[1]) * (j - a[0]) / (b[0] - a[0]) + 1e-9)
    erfolge = lies('daten', 'erfolge_bis_1962.json')['leistungen']; schon62 = {x.get('ziel_id') for x in erfolge}
    karten = {o: lies('massive', o, 'routen.json') for o in ('massiv_09_yosemite', 'massiv_06_eiger_moench_jungfrau')}
    for j in range(1963, 2021):
        e = dict(ausruestung=sorted(m['id'] for t in A['teile'] for m in t['modelle'] if m['kaufbar_ab'] <= j and (m['kaufbar_bis'] or 9999) >= j),
                 medizin=[j >= V['hirnoedem_ab_jahr'], j >= V['lungenoedem_ab_jahr']], hochtraeger={r: [zahl(r, 'sehr_gut', j), zahl(r, 'spitze', j)] for r in H}, routen={})
        for o, rt in karten.items():
            bek = []; ver = []; offen = []
            def da_(r): return r['jahr'] < j if r['jahr'] else True if r.get('vor_1963') else None
            oben = schon62 | {r['ziel'] for r in rt if da_(r) and r['art'] != 'ATTEMPT'}
            for r in rt:
                da = da_(r)
                if da is None and r.get('vor_1963') is None and leicht(r): da = r['ziel'] in oben
                (offen if da is None else ver if da and r['art'] == 'ATTEMPT' else bek if da else []).append(r['id'])
            e['routen'][o] = [len(bek), ver, sorted(offen), bek[-1]]
        R[str(j)] = e
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
