# Zaehlt je Route die Felder mit Lawinenhang und die Lawinentage der Karte. Aufruf: python3 spiel/red5/e/lawinen.py <Karte> <Route> [...]
import json, os, sys, gzip, numpy as np
K = os.environ['MM_KARTEN']
def lies(o):
    d = f'{K}/{o}'; fj = json.load(open(f'{d}/felder.json')); N = fj['n']
    roh = gzip.decompress(open(f'{d}/{fj["datei"]}', 'rb').read()); pos = {}; o0 = 8
    for c in fj['spalten']:
        k = {'u1':1,'u2':2,'i2':2,'u4':4,'f4':4}[c['typ']]; pos[c['name']] = (o0, k, c['typ']); o0 += N*k
    def col(name):
        von, k, typ = pos[name]; return np.frombuffer(roh, 'u1', N*k, von).reshape(k, N).T.copy().view({'f4':'<f4','u1':'u1','u2':'<u2','i2':'<i2','u4':'<u4'}[typ]).reshape(N)
    return d, col, list(pos)
for karte, route in zip(sys.argv[1::2], sys.argv[2::2]):
    d, col, namen = lies(karte)
    r = next(x for x in json.load(open(f'{d}/routen.json')) if x['id'] == route); f = np.array(r['felder'])
    law = ['law_richtung', 'law_hang', 'law_1', 'law_2', 'law_3', 'law_4']
    z = col('z')
    print(f'{route}: {len(f)} Felder, {z[f].min():.0f} bis {z[f].max():.0f} m; ' + ', '.join(f'{n}: {int((col(n)[f] != 0).sum())} Felder' for n in law))
    print('   groesster Wert auf der Route: ' + ', '.join(f'{n} {col(n)[f].max():.3f}' for n in ('steil', 'stein')))
