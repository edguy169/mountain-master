"""Probe zu S1.4: die eigene Karte aus verfahren/spiel/karte.py in den Lagen von karte_probe.py, jede Zahl einzeln. Gegenstück ist KarteProbe.cs.
Die Fotos (zusammenhängende Flecken) kommen aus scipy, deshalb liegen sie für C# fertig in karte_eingabe.json. Neu schreiben mit --eingabe."""
import sys, os, json, time, hashlib, base64, struct
import numpy as np
HIER = os.path.dirname(os.path.abspath(__file__)); WURZEL = os.path.join(HIER, '..', '..', '..')
sys.path.insert(0, os.path.join(WURZEL, 'verfahren', 'spiel'))
import karte_probe as P
import karte as K
import entscheiden as E
Person = E.Person
ART = {'reparieren und weiter wie geplant': 0, 'weniger Lager': 1, 'andere Route': 2, 'erst erkunden, dann andere Route': 3}

def bits(x): return struct.pack('<d', float(x)).hex()
def summe(l): return hashlib.sha256(np.asarray(l, '<i4').tobytes()).hexdigest()[:16]
def linien(R): return [[len(r['felder']), summe(r['felder']), bits(r['stunden']), bits(r['gefahr']), bits(r['schwerste']), bits(r['grau']), [len(x) for x in r['luecken']], bool(r['geht'])] for r in R]
def schaetzung(w, p, tag=0): a, b = w.schaetzt(p, tag); return hashlib.sha256(a.astype('<f8').tobytes() + b.astype('<f8').tobytes()).hexdigest()

def fotos():
    r = {}
    for anteil in (0, .4, .85):
        w = K.Wissen(P.B, 'f'); P.foto(w, anteil, 3); r[str(anteil)] = base64.b64encode(np.packbits(w.s > 0).tobytes()).decode()
    return r

def lauf():
    assert fotos() == json.load(open(os.path.join(HIER, 'karte_eingabe.json')))['fotos'], 'karte_eingabe.json ist veraltet, bitte mit --eingabe neu schreiben'
    B, L, st, w = P.B, P.L, P.st, P.w; O = P.P; lager = st[1:-1]; R = {'normalweg': [len(L), summe(L)]}
    i0 = int(np.flatnonzero(L == O['lager2'])[0]); i1 = int(np.flatnonzero(L == O['lhotse'])[0]); kaputt = [int(f) for f in L[i0 + 6:i1 + 1]]
    yy, xx = np.divmod(np.arange(B.n), w); ka = set(kaputt)
    for f in kaputt[::3]: ka |= set(np.flatnonzero((abs(yy - f // w) <= 4) & (abs(xx - f % w) <= 4)).tolist())
    ka -= {O['lager2']}; R['lawine'] = [len(ka), summe(sorted(ka))]
    F = {'normalweg': P.szene('a', 0), 'fotos_40': P.szene('b', .4), 'fotos_85': P.szene('c', .85), 'fernglas': P.szene('d', .4)}
    q = [f for f in range(B.n) if np.hypot(yy[f] - O['lager2'] // w, xx[f] - O['lager2'] % w) < 45 and K.sieht(B, O['lager2'], f, w)]
    F['fernglas'].lerne(q, 2); R['vom_lager_2'] = [len(q), summe(q)]; F['alles'] = P.alles('x')
    R['schaetzt'] = {}; R['auswege'] = {}
    for n, wi in F.items():                               # 1 dasselbe Unglück, verschiedene Karten
        for f in lager: wi.erfaehrt(('lager', int(f)), 'steht', 10)
        wi.erfaehrt(('lager', O['lhotse']), 'weg', 30); wi.passiert(ka, 30, 'lawine')
        for e in ((), ('vorsichtig',), ('waghalsig', 'abenteuerlustig'), ('pessimistisch',), ('optimistisch',)):
            p = Person('L', e, eis=7, fels=6, fuehrung=7); k = n + '|' + ','.join(e); R['schaetzt'][k] = [schaetzung(wi, p, 30), schaetzung(wi, p, 99)]
            if len(e) and e[0].endswith('mistisch'): continue
            A, Z = K.auswege(p, wi, O['basis'], O['gipfel'], L, lager, [], list(ka), 30)
            R['auswege'][k] = [[ART[a.name], bits(a.tage), bits(a.gefahr), len(z), summe(z)] for a, z in zip(A, Z)]
    R['alter_stand'] = {}
    for funk in (True, False):                            # 2 wer es noch nicht weiß, plant mit dem alten Stand
        wi = P.szene('m', .4); bote = P.szene('n', .4); T = []
        for f in lager: wi.erfaehrt(('lager', int(f)), 'steht', 10)
        bote.erfaehrt(('lager', O['lhotse']), 'weg', 30)
        for tag in (30, 31, 32, 33):
            if tag >= (30 if funk else 32): wi.erzaehlt_von(bote, dinge=[('lager', O['lhotse'])])
            weg = wi.stand[('lager', O['lhotse'])][0] == 'weg'; A, _ = K.auswege(P.normal, wi, O['basis'], O['gipfel'], L, lager, [], list(ka) if weg else [], tag); T.append([weg, bits(A[0].tage)])
        R['alter_stand']['funk' if funk else 'ohne'] = T
    x = K.Wissen(B, 'x'); y = P.alles('y'); x.erzaehlt_von(y); x.erfaehrt('seil', 'kaputt', 5); y.erfaehrt('seil', 'gut', 3); x.erzaehlt_von(y); t = K.Wissen(B, 't'); t.erzaehlt_von(P.szene('u', .85), .5, zufall=P.Zufall(11))
    R['erzaehlen'] = [int(x.s.max()), int(x.s.min()), list(x.stand['seil'][:2]), [int(v) for v in np.bincount(t.s, minlength=4)], [int(v) for v in np.bincount(t.g, minlength=4)], hashlib.sha256(t.s.tobytes()).hexdigest()]
    R['suchen'] = {}                                      # 4 Vermisste suchen
    for n, v, li, seit in (('heute', ('gesehen', O['suedsattel']), L, 0), ('plan', ('meldung', O['lager2']), L, 1), ('richtung_1', ('meldung', O['lager2']), None, 1), ('richtung_3', ('meldung', O['lager2']), None, 3), ('nichts', None, None, 1)):
        wi = P.szene('s', .4)
        if v: wi.erfaehrt(('gruppe', 'A'), v, 30)
        fe, o = K.weiss_ort(wi, 'A', li, 30 + seit); r = [len(fe), summe(sorted(fe)), bits(o)]; such = Person('S', orientierung=6, ueberleben=6)
        for wt in ('gut', 'schnee', 'nebel'): wi.abgesucht = set(); c, f = K.findet(such, wi, fe, o, 4, wt); r += [bits(round(c, 12)), len(f)]
        wi.abgesucht = set(); r += [bits(round(K.findet(such, wi, fe, o, 4)[0], 12)) for _ in range(3)]; R['suchen'][n] = r
    R['neue_linien'] = {n: linien(K.wege(P.normal, F[n], O['basis'], O['suedsattel'])) for n in F}      # 5
    ch = lambda g: [0, .00001, .00003, .0001, .0003, .0008, .002, .005, .01, .02, .04][int(round(g))]
    R['unterwegs'] = {}; rest = L[i0:int(np.flatnonzero(L == O['suedsattel'])[0]) + 1]                   # 6
    for n in F:
        for e in ((), ('vorsichtig',), ('waghalsig',)):
            p = Person('p', e, eis=7, fels=6); U = K.unterwegs(p, F[n], O['lager2'], O['suedsattel'], O['lager1'], rest, ch, tag=30, tageslicht=10)
            R['unterwegs'][n + '|' + ','.join(e)] = [[{'weiter': 0, 'umweg': 1, 'zurück': 2}[m.art], bits(m.stunden), bits(m.chance), bits(m.summe), bool(m.nacht), bool(m.zum_ziel), summe(l)] for m, l in U]
    O7 = os.path.join(WURZEL, 'massive', 'massiv_09_yosemite'); Y, sp = K.berg_aus_massiv(O7); R['el_capitan'] = {}                 # 7 am fertigen Massiv
    ec = [r for r in json.load(open(os.path.join(O7, 'routen.json'), encoding='utf8')) if r.get('wand') in ('elcap', 'e01elcap') and r['felder']]; nose = next(r for r in ec if r['name'] == 'The Nose'); a, b = nose['felder'][0], nose['felder'][-1]
    wand = np.flatnonzero((abs(sp['x'] - sp['x'][a]) < 1500) & (abs(sp['y'] - sp['y'][a]) < 1200)); alt = [r for r in ec if r['jahr'] and r['jahr'] <= 1963]
    for n, tun in (('nose', lambda q: q.lerne(nose['felder'], 2)), ('routen_1963', lambda q: [q.lerne(r['felder'], 2) for r in alt]), ('dazu_fotos', lambda q: (q.lerne(wand, 1), [q.lerne(r['felder'], 2) for r in alt])), ('alles', lambda q: q.lerne(np.arange(Y.n), 3))):
        for fe in (8, 5):
            q = K.Wissen(Y, n); tun(q); R['el_capitan']['%s|%d' % (n, fe)] = linien(K.wege(Person('k', fels=fe), q, a, b, 'fels'))
    return R

if __name__ == '__main__':
    if '--eingabe' in sys.argv: json.dump({'_': 'Erzeugt von karte_vergleich.py --eingabe. Felder auf den Fotos von karte_probe.py, je Feld ein Bit', 'fotos': fotos()}, open(os.path.join(HIER, 'karte_eingabe.json'), 'w'), ensure_ascii=False, indent=1); sys.exit()
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
