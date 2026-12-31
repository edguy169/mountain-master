"""Gegenstück zu GesichterProbe.cs: rechnet mit verfahren/spiel/gesichter.py (S2.4)."""
import hashlib, json, os, sys, time
hier = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(hier, '..', '..', '..', 'verfahren', 'spiel'))
import gesichter as G

def kanon(x):
    if x is None: return 'n'
    if isinstance(x, bool): return 't' if x else 'f'
    if isinstance(x, (int, float)): return f'{float(x):.9f}'
    if isinstance(x, str): return x
    if isinstance(x, dict): return '{' + ';'.join(k + '=' + kanon(x[k]) for k in sorted(x)) + '}'
    return '[' + ';'.join(kanon(v) for v in x) + ']'

def h(zeilen): return hashlib.sha256('\n'.join(zeilen).encode('utf8')).hexdigest()

t0 = time.time()
voll = '--voll' in sys.argv
listen = sorted(G.NAMEN['listen'])
codes = sorted({c for m in ('laechelt', 'grimmig', 'skeptisch') for c in G.G['miene'][m]} | {'COLD_RESISTANT', 'ADVENTUROUS'})
bilder, mienen, erste = [], [], []
for i in range(3000):
    eig = [codes[(i * 7 + j * 5) % len(codes)] for j in range(i % 5)]
    a = G.aussehen(i * 1009 + 3, 1915 + i % 90, 1960 + (i * 3) % 75, listen[i % len(listen)], i % 4 == 1, eig)
    bilder.append(kanon(a))
    if i < 3: erste.append(a['haarton'])
    mienen.append(G.miene(i, eig, ('1960', '1970', '1980', '1990', '2000', '2010')[i % 6]))
unterwegs = []
for bart in (None, 'stoppeln', 'schnauz_schmal', 'schnauz_normal', 'schnauz_fett', 'kurz', 'vollbart'):
    for tage in (0, 1, 3, 4, 13, 14, 39, 40, 200):
        for frau, alter in ((False, 30), (False, 16), (True, 30)):
            unterwegs.append(kanon(G.bart_jetzt(bart, tage, frau, alter)))
for k in range(400):
    unterwegs.append(kanon(list(G.haar_jetzt(k % 13 * 0.09, 0.04 + k % 7 * 0.01, k))))
jetzt = []
for energie in (0, 29, 30, 100):
    for verfassung in (0, 39, 40, 100):
        for schwer in (False, True):
            for tage in (None, 0, 7, 8):
                jetzt.append(G.miene_jetzt('grimmig', energie, verfassung, schwer, tage))
ergebnis = {'bilder': h(bilder), 'mienen': h(mienen), 'unterwegs': h(unterwegs), 'jetzt': h(jetzt), 'anzahl': len(bilder) + len(unterwegs) + len(jetzt)}
if voll: ergebnis['erste'] = erste
print(json.dumps({'ergebnis': ergebnis, 'zeit_s': time.time() - t0}))
