# Art 27/10: waehlbare Routen, die ein paar Meter neben dem Gipfelfeld enden (der Gipfel wird dann nicht eingetragen).
import json, os, sys, math, gzip, collections, numpy as np
K = os.environ['MM_KARTEN']; L = lambda p: json.load(open(p, encoding='utf-8'))
aus = []; alle = 0
for e in L(f'{K}/index.json'):
    o = e['ordner']; d = f'{K}/{o}'
    if o.startswith('abenteuer'): continue
    fj = L(f'{d}/felder.json'); N = fj['n']; roh = gzip.decompress(open(f'{d}/{fj["datei"]}', 'rb').read()); pos = {}; o0 = 8
    for c in fj['spalten']:
        k = {'u1':1,'u2':2,'i2':2,'u4':4,'f4':4}[c['typ']]; pos[c['name']] = (o0, k, c['typ']); o0 += N*k
    def col(n):
        von, k, t = pos[n]; return np.frombuffer(roh, 'u1', N*k, von).reshape(k, N).T.copy().view({'f4':'<f4','u1':'u1','u2':'<u2','i2':'<i2','u4':'<u4'}[t]).reshape(N)
    X, Y, Z = col('x'), col('y'), col('z')
    orte = L(f'{d}/orte.json'); gipfel = [p for p in orte if p['art'] == 'gipfel' and (p.get('feld') or -1) >= 0]; gf = {p['feld'] for p in gipfel}
    for r in L(f'{d}/routen.json'):
        if r.get('art') != 'ROUTE' or len(r.get('felder', [])) < 2: continue
        alle += 1; f = r['felder'][-1]
        if f in gf: continue
        nah = [(math.hypot(float(X[p['feld']])-float(X[f]), float(Y[p['feld']])-float(Y[f])), abs(float(Z[p['feld']])-float(Z[f])), p) for p in gipfel]
        nah = [a for a in nah if a[0] <= 60 and a[1] <= 25]
        if nah:
            a = min(nah, key=lambda a: a[0]); aus.append((o, r['id'], a[2]['name'], a[0], a[1], r.get('jahr')))
json.dump(aus, open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "knapp_funde.json"), 'w'), ensure_ascii=False)
print('Routen', alle, 'enden neben dem Gipfel (bis 60 m weit, 25 m Hoehe):', len(aus), 'Karten', len({a[0] for a in aus}), 'Gipfel', len({(a[0], a[2]) for a in aus}))
for (o, g), n in collections.Counter((a[0], a[2]) for a in aus).most_common(15): print(o, g, n)
