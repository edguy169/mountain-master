"""Probe zu S1.3: das Wetter aus verfahren/spiel/wetter.py, Schritt für Schritt. Gegenstück ist WetterProbe.cs."""
import sys, os, json, time, hashlib
from datetime import date, timedelta
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
sys.path.insert(0, os.path.join(WURZEL, 'verfahren', 'spiel'))
import wetter as W

START = date(1963, 1, 1); STUFEN = list(W.W['windstufen_kmh']); PH = ['gut', 'schlecht', 'sturm']
def z(x): return int(round(x * 10))
def text(x): return '%d|%d|%d|%d|%d|%d|%d|%d|%d|%d|%d|%d' % (z(x['grad']), x['wind'], STUFEN.index(x['stufe']), z(x['gefuehlt']), x['regen_mm'], x['schnee_cm'], x['gewitter'], x['nebel'], PH.index(x['phase']), x['von'], x['bis'], x['bewoelkt'])
def summe(l): return hashlib.sha256('\n'.join(l).encode()).hexdigest()
ORTE = [('KHUMBU_MAHALANGUR_HIMAL', 8849), ('BALTORO_MUZTAGH', 8611), ('BERNESE_ALPS', 3967), ('CHALTEN_MASSIF', 3128), ('ALASKA_RANGE', 6190), ('YOSEMITE_VALLEY', 2300)]

def lauf():
    R = {'zwoelf_jahre': {}, 'alle_zonen': {}, 'im_jahr_2020': {}, 'hell': {}}
    for o, h in ORTE:                                    # dieselben zwölf Jahre wie in wetter.py
        V = W.verlauf(o, h, START, 365 * 12); T = [[V[3 * d + s][2] for s in range(3)] for d in range(365 * 12)]
        R['zwoelf_jahre'][o] = [summe([text(x) for _, _, x in V]), sum(W.guter_tag(t) for t in T), text(V[0][2]), text(V[-1][2])]
    for i, o in enumerate(W.Z):                          # jede Zone 100 Tage mit anderer Saat, Höhe je Zone verschieden
        R['alle_zonen'][o] = summe([text(x) for _, _, x in W.verlauf(o, 500 + 43 * i, START, 100, 77)])
    d0 = (date(2020, 5, 1) - START).days                 # spät im Spiel, nur dreißig Tage davon
    for o, h in ORTE:
        P = W.phasen(W.Z[o]['grosswetterlage'], 5, START, d0 + 30); i = 0; L = []
        for d in range(d0, d0 + 30):
            for s in range(3):
                while P[i][1] <= d + s / 3: i += 1
                L.append(text(W.schritt(o, h, START + timedelta(days=d), s, P[i], W.Zufall(f'5|{o}|{d}|{s}'), W.schneefall(5, o, d, s))))
        R['im_jahr_2020'][o] = [summe(L), L[0], round(P[i][0], 6)]
    for b in (28, 36, 46.6, 63, 37.7, -49.3, 0, 89):     # Tageslicht auf die Minute, jeder zehnte Tag
        L = []
        for n in range(0, 365, 10):
            h = W.hell(b, START + timedelta(days=n)); L.append('nie' if h is None else '%d-%d' % (round(h[0] * 60), round(h[1] * 60)))
        R['hell'][str(b)] = L
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))
