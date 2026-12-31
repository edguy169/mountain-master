# Art 27: prueft alle Karten (MM_KARTEN) gegen sich selbst und gegen die Massivliste. Aufruf: python3 spiel/red5/e/karten_pruefen.py
import json, os, sys, math, gzip, collections, numpy as np
from pyproj import Transformer
K = os.environ['MM_KARTEN']
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
L = lambda p: json.load(open(p, encoding='utf-8'))
liste = L(f'{WURZEL}/daten/massivliste.json')['list'] if isinstance(L(f'{WURZEL}/daten/massivliste.json'), dict) else L(f'{WURZEL}/daten/massivliste.json')
ziele = {z['id']: z for m in liste for z in m['ziele']}
erst = {z['ziel']: z for z in L(f'{WURZEL}/daten/erstbesteigungen.json')['ziele']}
F = collections.defaultdict(list)          # Art des Fundes -> Zeilen
n = collections.Counter()
ids = collections.Counter()
for eintrag in L(f'{K}/index.json'):
    o = eintrag['ordner']; d = f'{K}/{o}'
    if o.startswith('abenteuer'): continue
    kopf = L(f'{d}/massiv.json'); fj = L(f'{d}/felder.json'); N = fj['n']
    roh = gzip.decompress(open(f'{d}/{fj["datei"]}', 'rb').read()); assert roh[:4] == b'MMF1' and int.from_bytes(roh[4:8], 'little') == N
    pos = {}; o0 = 8
    for c in fj['spalten']:
        k = {'u1':1,'u2':2,'i2':2,'u4':4,'f4':4}[c['typ']]; pos[c['name']] = (o0, k); o0 += N*k
    sp = {s['name']: s for s in fj['spalten']}
    def col(name): 
        s = sp[name]; von, k = pos[name]; teil = np.frombuffer(roh, 'u1', N*k, von).reshape(k, N).T.copy()   # Byteebenen wie in Packung.cs
        return teil.view({'f4':'<f4','u1':'u1','u2':'<u2','i2':'<i2','u4':'<u4'}[s['typ']]).reshape(N)
    X, Y, Z, A = col('x'), col('y'), col('z'), col('flaeche')
    ox, oy = kopf['ursprung']; tr = Transformer.from_crs(f'EPSG:{kopf["epsg"]}', 'EPSG:4326', always_xy=True)
    ru = Transformer.from_crs('EPSG:4326', f'EPSG:{kopf["epsg"]}', always_xy=True)
    routen = L(f'{d}/routen.json'); orte = L(f'{d}/orte.json'); n['karten'] += 1
    # y-Richtung der Karte bestimmen: aus Wegpunkten mit lat/lon
    wp = [w for r in routen for w in r.get('wegpunkte', []) if 'lat' in w][:200]
    vz = 1
    if wp:
        fehl = {}
        for v in (1, -1):
            e = [math.hypot(*(np.subtract(ru.transform(w['lon'], w['lat']), (ox + w['x'], oy + v*w['y'])))) for w in wp[:30]]
            fehl[v] = float(np.median(e))
        vz = min(fehl, key=fehl.get)
        if fehl[vz] > 50: F['karte_lage'].append(f'{o}: Wegpunkte passen nicht zu lat/lon, Median {fehl[vz]:.0f} m')
    # Gipfel
    gipfel = [p for p in orte if p['art'] == 'gipfel']
    n['gipfel'] += len(gipfel)
    for p in gipfel:
        f = p.get('feld', -1)
        if f is None or f < 0: F['gipfel_ohne_feld'].append(f'{o}: {p["name"]}'); continue
        if p.get('hoehe_echt') and abs(Z[f] - p['hoehe_echt']) > 100: F['gipfelfeld_hoehe'].append(f'{o}: {p["name"]} echt {p["hoehe_echt"]} Feld {Z[f]:.0f}')
        ab = math.hypot(X[f]-p['x'], Y[f]-p['y'])
        if ab > 150: F['ort_weit_vom_feld'].append(f'{o}: {p["name"]} {ab:.0f} m')
    # Massivliste gegen Karte
    namen = collections.defaultdict(list)
    for p in gipfel:
        if p.get('feld') is not None and p['feld'] >= 0: namen[p['name']].append(p)
    zielort = {}
    for m in liste:
        for z in m['ziele']:
            if not any(r['ziel'] == z['id'] for r in routen): continue
            alle = namen.get(z['name'])
            if not alle: F['ziel_ohne_gipfel_auf_karte'].append(f'{o}: {z["name"]}'); continue
            if z.get('lat') is not None:
                x, y = ru.transform(z['lon'], z['lat'])
                p = min(alle, key=lambda p: math.hypot(x-(ox+p['x']), y-(oy+vz*p['y'])))
            else: p = alle[0]
            if len(alle) > 1: F['gipfelname_doppelt'].append(f'{o}: {z["name"]} {len(alle)} mal, Hoehen {[int(a["z"]) for a in alle]}')
            zielort[z['id']] = p
            n['liste_gegen_karte'] += 1
            if z.get('hoehe') and abs(Z[p['feld']] - z['hoehe']) > 100: F['liste_hoehe'].append(f'{o}: {z["name"]} Liste {z["hoehe"]:.0f} Karte {Z[p["feld"]]:.0f}')
            if z.get('lat') is not None:
                x, y = ru.transform(z['lon'], z['lat']); ab = math.hypot(x-(ox+p['x']), y-(oy+vz*p['y']))
                if ab > 700: F['liste_lage'].append(f'{o}: {z["name"]} {ab:.0f} m neben der Liste ({z.get("koord")})')
    nach = {r['id']: r for r in routen}
    for r in routen:
        n['routen'] += 1; ids[r['id']] += 1
        felder = r.get('felder')
        if felder is None and r.get('folgt') in nach: continue
        if not felder: n['ohne_linie'] += 1; continue
        felder = np.array(felder)
        if felder.min() < 0 or felder.max() >= N: F['feld_ausserhalb'].append(f'{o}: {r["id"]}'); continue
        n['routen_mit_linie'] += 1
        dx = np.hypot(np.diff(X[felder]), np.diff(Y[felder])); dz = np.diff(Z[felder])
        seite = np.sqrt(np.maximum(A[felder[:-1]], 1)); seite2 = np.sqrt(np.maximum(A[felder[1:]], 1))
        grenze = np.maximum(250, 2.5*(seite+seite2))
        sprung = np.where((dx > grenze))[0]
        if len(sprung): F['luecke'].append(f'{o}: {r["id"]} {len(sprung)} mal, groesste {dx.max():.0f} m waagrecht, {abs(dz[sprung]).max():.0f} m Hoehe')
        p = zielort.get(r['ziel']); name = r.get('name','')
        if p is not None and r.get('art') != 'ATTEMPT' and not name.startswith('Abstieg'):
            n['route_gegen_gipfel'] += 1
            ab = float(np.hypot(X[felder]-p['x'], Y[felder]-p['y']).min()); hoch = float(Z[felder].max())
            if ab > 400: F['route_fern_vom_gipfel'].append(f'{o}: {r["id"]} bleibt {ab:.0f} m vom Gipfel, hoechstes Feld {hoch:.0f}, Gipfel {p["z"]:.0f} ({name[:70]}) wand={r.get("wand")}')
        z = ziele.get(r['ziel'])
        if z is None and not r['ziel'].startswith('NEU'): F['ziel_unbekannt'].append(f'{o}: {r["id"]} -> {r["ziel"]}')
        if z and z.get('hoehe'):
            top = Z[felder].max()
            if top > z['hoehe'] + 120: F['route_ueber_gipfel'].append(f'{o}: {r["id"]} steigt bis {top:.0f}, {z["name"]} hat {z["hoehe"]:.0f}')
            if Z[felder[-1]] < z['hoehe'] - 150: F['route_endet_tief'].append(f'{o}: {r["id"]} endet {Z[felder[-1]]:.0f}, {z["name"]} {z["hoehe"]:.0f} (Art {r.get("art")}, {r["name"][:60]})')
        if Z[felder[-1]] < Z[felder[0]] - 50: F['route_endet_unter_start'].append(f'{o}: {r["id"]} {Z[felder[0]]:.0f} -> {Z[felder[-1]]:.0f} ({r["name"][:60]})')
        for w in r.get('wegpunkte', []):
            n['wegpunkte'] += 1
            ab = float(np.hypot(X[felder]-w['x'], Y[felder]-w['y']).min())
            i = int(np.argmin(np.hypot(X[felder]-w['x'], Y[felder]-w['y'])))
            if ab > 300: F['wegpunkt_neben_route'].append(f'{o}: {r["id"]} "{str(w.get("name"))[:40]}" {ab:.0f} m')
            elif abs(Z[felder][np.hypot(X[felder]-w['x'], Y[felder]-w['y']) < ab+150] - w['z']).min() > 250: F['wegpunkt_hoehe'].append(f'{o}: {r["id"]} "{str(w.get("name"))[:40]}" soll {w["z"]} ist {Z[felder[i]]:.0f}')
        hm = r.get('hoehenmeter'); unt = Z[felder[-1]] - Z[felder[0]]
        if hm and abs(hm - unt) > max(400, .4*abs(unt)): F['hoehenmeter'].append(f'{o}: {r["id"]} Angabe {hm} Linie {unt:.0f}')
        for feld, lo, hi in (('wert_fels', 0, 10), ('wert_eis', 0, 10)):
            v = r.get(feld)
            if v is not None and not lo <= v <= hi: F['wert_ausserhalb'].append(f'{o}: {r["id"]} {feld}={v}')
        e = erst.get(r['ziel'])
        if e and r.get('jahr') and e.get('jahr') and r['jahr'] < e['jahr'] and r.get('art') != 'ATTEMPT': F['route_vor_erstbesteigung'].append(f'{o}: {r["id"]} Route {r["jahr"]}, Gipfel erst {e["jahr"]} ({e.get("herkunft")})')
print('Gezaehlt:', dict(n))
doppelt = {k: v for k, v in ids.items() if v > 1}
print('Doppelte Routenkennungen:', len(doppelt), list(doppelt)[:10])
for k, v in sorted(F.items()):
    print(f'\n== {k}: {len(v)}')
    for z in v[: int(sys.argv[1]) if len(sys.argv) > 1 else 15]: print('  ', z)
json.dump(F, open('/home/claude/scratch/karten_funde.json', 'w'), ensure_ascii=False, indent=1)
