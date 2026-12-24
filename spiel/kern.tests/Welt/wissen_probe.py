"""Probe zu S1.4: Sicht von den Routen, Bilder und die schnelle Rechnung aus verfahren/spiel/wissen_lernen.py am Yosemite-Tal, mit denselben Würfen wie dort.
Gegenstück ist WissenProbe.cs."""
import sys, os, json, time, hashlib
import numpy as np
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
sys.path.insert(0, os.path.join(WURZEL, 'verfahren', 'spiel'))
sys.path.insert(0, os.path.join(WURZEL, 'verfahren'))
import packung                                          # gepackte Karten seit Schritt 4c
import wissen_lernen as WL
from zufall import Zufall
W = WL.W
def summe(a, art='<i4'): return hashlib.sha256(np.asarray(a, art).tobytes()).hexdigest()
def z(x): return '%.9f' % x

def stufe_im_spiel(ordner):
    """Die Stufe der Höhen, die das Spiel nimmt (S4.5c): die gröbste mit höchstens 20 m je Punkt, im Klettergarten die feinste"""
    M = json.load(open(os.path.join(ordner, 'massiv.json'), encoding='utf8')); R = [s['res'] for s in M['pyramide']['stufen']]
    return len(R) - 1 if M.get('art') == 'Klettergarten' else next((i for i, r in enumerate(R) if r <= 20), len(R) - 1)

def lauf():
    O = os.path.join(WURZEL, 'massive', 'massiv_09_yosemite'); si = WL.Sicht(O, stufe_im_spiel(O)); r = Zufall(5); nR = len(si.linien); R = {}
    R['sicht'] = dict(routen=nR, felder=[len(si.felder), summe(si.felder)], zahl=summe(si.zahl), neben=summe(si.neben, 'u1'), linien=summe(np.concatenate(si.linien)), stein=int(si.stein.sum()),
                      seite=summe(si.seite), reihe=[int(q) for q in si.reihe], bilder=[[int(q), z(si.bilder[q][0]), int(si.bilder[q][1].sum())] for q in si.reihe])
    R['vergleich'] = {}
    for fa in (.8, .4, .2):                              # genau gegen schnell, wie im Hauptteil dort
        V = WL.Vorrat(si, fa); X = {k: [] for k in W['nebenbei_schwierigkeit'] if k != '_'}
        for i in range(4500):
            art = list(X)[i % 3]; geh = np.array(r.ganze(0, nR - 1, r.randint(0, 8)), int); ch = dict(zip(*map(list, np.unique(geh, return_counts=True)))); gr = r.choice([.05, .15, .15, .15, .3]); fr = r.ganze(0, nR - 1, r.choice([0, 0, 0, 1, 2])); w = WL.genau(si, fa, geh, art, Zufall(i), fr)
            for j in r.ganze(0, nR - 1, 6):
                if j not in geh and j not in fr: X[art].append((1 - w[si.linien[j]].mean(), V.unbekannt(j, ch, art, freunde=fr), gr))
        for art, x in X.items():
            x = np.array(x); g, s = (x[:, 0] <= x[:, 2] + 1e-9).mean(), (x[:, 1] <= x[:, 2] + 1e-9).mean(); assert abs(g - s) <= .05 * g
            R['vergleich']['%s|%s' % (fa, art)] = [len(x), z(g), z(s), z(x[:, 0].mean()), z(x[:, 1].mean())]
        R['vergleich'][str(fa)] = [int(si.foto(fa).sum()), z(V.offen.sum()), z(V.daneben.sum()), z(V.sichtbar.sum())]
    st = np.nonzero(si.stein)[0]; R['gefahr'] = {}
    for ri in (3, 5, 8):                                 # erkannte Steinschlagstellen nach seinen Touren
        a = WL.gefahr_chance(ri); G = []; S = []
        for i in range(1500):
            geh = np.array(r.ganze(0, nR - 1, r.randint(0, 8)), int); k = si.zahl[geh][:, st].sum(0) if len(geh) else np.zeros(len(st), int); m = max(1, k.max())
            q = np.array(r.zahlen(len(st) * m)).reshape(len(st), m) < a; G.append((q & (np.arange(m)[None] < k[:, None])).any(1).mean()); S.append((1 - (1 - a) ** k).mean())
        R['gefahr'][str(ri)] = [z(a), z(np.mean(G)), z(np.mean(S))]
    R['regeln'] = dict(spanne=[z(WL.spanne(1, x)) for x in range(1, 11)], haeufigkeit=[[z(WL.spanne_gefahr(s, x)) for x in range(1, 11)] for s in (1, 2, 3)], zuschauen=[WL.zuschauen(x) for x in (0, 1, 2, 13, 14, 30)],
                       erkennt=[z(WL.zwischen(W['risikoeinschaetzung'], x)) for x in range(1, 11)])
    F = json.load(open(O + '/felder.json', encoding='utf8')); roh = packung.felder_roh(O); c = {x['name']: np.frombuffer(roh, '<' + x['typ'], F['n'], x['von']) for x in F['spalten']}; fo = F['verzeichnis']['baustein']
    R['griffe'] = {}
    for wo in ('bild', 'fernglas', 'daneben'):           # Griffe und Risse an allen Kletterfeldern
        k = np.flatnonzero(c['art'] == 2); s = [WL.schaetzt_schwere(int(c['fels'][i]), float(c['steil'][i]), fo[c['baustein'][i]], int(c['haken'][i]), wo) for i in k]
        R['griffe'][wo] = [len(k), summe(np.round(np.array(s) * 1e6).astype('<i4')), int(sum(bool(WL.sieht_griffe(fo[c['baustein'][i]], int(c['haken'][i]), wo)) for i in k))]
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
