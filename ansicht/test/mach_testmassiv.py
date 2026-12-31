#!/usr/bin/env python3
"""Erzeugt ein kleines kuenstliches Massiv genau nach FORMAT.md, zum Entwickeln der Ansicht.
Aufruf: python3 ansicht/test/mach_testmassiv.py [zielordner]   (Standard /tmp/mm_test/massive)
Nichts davon ist echt. Der Ordner gehoert nicht ins Projekt."""
import sys, os, json, gzip, struct, io
import numpy as np
from scipy import ndimage as ndi
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import dijkstra
from PIL import Image

ZIEL = sys.argv[1] if len(sys.argv) > 1 else '/tmp/mm_test/massive'
ORD = 'massiv_99_testberg'
RES = 5.0
NX, NY = 2400, 2000
rng = np.random.default_rng(7)


def rauschen(form, wellen, seed):
    r = np.random.default_rng(seed)
    o = np.zeros(form, 'f4')
    for w, a in wellen:
        k = max(2, int(form[0] / w) + 2), max(2, int(form[1] / w) + 2)
        g = r.standard_normal(k).astype('f4')
        o += a * ndi.zoom(g, (form[0] / (k[0] - 1), form[1] / (k[1] - 1)), order=3)[:form[0], :form[1]]
    return o


print('Gelaende')
yy, xx = np.mgrid[:NY, :NX].astype('f4')
X, Y = xx * RES, yy * RES
W, H = NX * RES, NY * RES


def kegel(cx, cy, h, r, p=1.3):
    d = np.hypot(X - cx, Y - cy) / r
    return h * np.maximum(0, 1 - d ** p)


z = 2600 + 0.03 * (H - Y) + rauschen((NY, NX), [(700, 260), (300, 120), (120, 45), (50, 16), (20, 5), (8, 1.6)], 1)
z += kegel(5200, 4300, 2300, 4200, 1.15) + kegel(8300, 5600, 1700, 3200, 1.2) + kegel(3000, 6800, 1200, 2600, 1.3)
grat = np.abs(rauschen((NY, NX), [(500, 1.0), (200, 0.5)], 2))
z += 380 * (1 - np.minimum(1, grat * 1.6)) * np.clip((z - 3000) / 1500, 0, 1)
# eine grosse steile Wand nach Sueden unter dem Hauptgipfel
wand = np.exp(-((X - 5200) / 1500) ** 2) * (np.tanh((4900 - Y) / 60) * 0.5 + 0.5) * np.clip((Y - 3900) / 600, 0, 1)
z += 520 * wand
# flacher Gletscherboden im Suedosten
kessel = np.exp(-(((X - 7000) / 1500) ** 2 + ((Y - 7700) / 900) ** 2))
z = z * (1 - 0.55 * kessel) + (3650 + 0.05 * (X - 7000)) * 0.55 * kessel
z = ndi.gaussian_filter(z, 1.0).astype('f4')
# See
see = (np.hypot(X - 1900, Y - 8800) < 420)
zsee = float(z[see].min()) + 6
see &= z < zsee + 25
z[see] = zsee

gy, gx = np.gradient(z, RES)
steil = np.degrees(np.arctan(np.hypot(gx, gy)))
richt = (np.degrees(np.arctan2(-gx, gy)) + 360) % 360      # wohin der Hang schaut, 0 Nord (Norden ist oben, y nach Sueden)
gletscher = ((z > 3550) & (steil < 38) & (rauschen((NY, NX), [(400, 1)], 3) > -0.4)) | (kessel > 0.45)
gletscher &= ~see
weg = np.zeros((NY, NX), bool)
t = np.linspace(0, 1, 4000)
wx = 600 + t * 6000 + 300 * np.sin(t * 9)
wy = 9600 - t * 1500 + 200 * np.sin(t * 14)
weg[np.clip((wy / RES).astype(int), 0, NY - 1), np.clip((wx / RES).astype(int), 0, NX - 1)] = True
weg = ndi.binary_dilation(weg, iterations=2) & (steil < 35) & ~see

print('Felder')
zs = ndi.gaussian_filter(steil, 12)


def voronoi(schritt, seed):
    r = np.random.default_rng(seed)
    gx_, gy_ = int(W / schritt) + 3, int(H / schritt) + 3
    sx = (np.arange(gx_)[None, :] - 1 + 0.5 + r.uniform(-.42, .42, (gy_, gx_))) * schritt
    sy = (np.arange(gy_)[:, None] - 1 + 0.5 + r.uniform(-.42, .42, (gy_, gx_))) * schritt
    ci, cj = (X / schritt).astype(int) + 1, (Y / schritt).astype(int) + 1
    best = np.full((NY, NX), 1e18, 'f4')
    bid = np.zeros((NY, NX), 'i8')
    verz = rauschen((NY, NX), [(60, 14), (25, 6)], seed + 5)
    for dj in (-1, 0, 1):
        for di in (-1, 0, 1):
            a, b = np.clip(ci + di, 0, gx_ - 1), np.clip(cj + dj, 0, gy_ - 1)
            d = (X + verz - sx[b, a]) ** 2 + (Y - verz - sy[b, a]) ** 2
            m = d < best
            best[m] = d[m]
            bid[m] = (b * gx_ + a)[m]
    return bid


fein, grob = voronoi(100, 11), voronoi(300, 12)
klasse = see.astype('i8') * 1 + weg.astype('i8') * 2 + gletscher.astype('i8') * 4
key = np.where(zs < 20, grob + 10_000_000, fein) * 8 + klasse
key[see] = 5
_, fid = np.unique(key, return_inverse=True)
fid = fid.reshape(NY, NX).astype('u4')
N = int(fid.max()) + 1
print('  Felder', N)
idx = np.arange(N)
cnt = np.bincount(fid.ravel(), minlength=N).astype('f8')
mitt = lambda a: np.bincount(fid.ravel(), weights=a.ravel().astype('f8'), minlength=N) / cnt
fx, fy, fz = mitt(X), mitt(Y), mitt(z)
fsteil = mitt(steil)
fstd = np.sqrt(np.maximum(0, mitt(steil ** 2) - fsteil ** 2))
fr = (np.degrees(np.arctan2(mitt(np.sin(np.radians(richt))), mitt(np.cos(np.radians(richt))))) + 360) % 360
fflaeche = np.bincount(fid.ravel(), weights=(RES * RES / np.cos(np.radians(np.minimum(steil, 85)))).ravel(), minlength=N)
fzmin = ndi.minimum(z, fid, idx)
fzmax = ndi.maximum(z, fid, idx)
fgl = mitt(gletscher) > 0.5
fsee = mitt(see) > 0.5
fweg = (mitt(weg) > 0.5) & ~fsee
art = np.where(fsee, 3, np.where(fweg, 0, np.where(np.where(fgl, fsteil < 30, fsteil < 35), 1, 2))).astype('u1')
BODEN = ["Fels", "Geröll", "Wiese", "Wald", "Firn", "Eis", "Moräne", "Wasser", "Weg"]
boden = np.where(fsee, 7, np.where(fweg, 8, np.where(fgl, np.where(fsteil > 32, 5, 4),
        np.where(fsteil > 42, 0, np.where(fz > 3700, np.where(fsteil < 30, 4, 0), np.where(fz > 3300, 1, np.where(fz > 3000, 2, 3))))))).astype('u1')
BAUST = ["Wanderweg", "Wiese und Wald", "Geröll und Blockwerk", "Moräne", "Schneefeld", "Firnflanke", "Flacher Gletscher", "Gletscherbruch",
         "Eiswand", "Eisrinne", "Mixed-Gelände", "Felsgrat", "Schneegrat", "Platte", "Wand", "Kamin und Riss", "Verschneidung",
         "Dach und Überhang", "Band und Absatz", "Wasser"]
baust = np.where(art == 3, 19, np.where(art == 0, 0, np.where(boden == 4, np.where(fsteil > 35, 5, np.where(fgl, 6, 4)),
        np.where(boden == 5, 8, np.where(boden == 0, np.where(fsteil > 60, 14, 13), np.where(boden == 1, 2, 1)))))).astype('u1')
GEST = ["Gneis", "Granit", "Kalk"]
gest = np.where(fz > 4600, 2, np.where(fx > 7000, 1, 0)).astype('u1')
h = lambda s: (np.sin(idx * 12.9898 + s) * 43758.5453) % 1
fest = np.clip((h(1) * 4).astype(int) - (gest == 1), 0, 3).astype('u1')
griffe = np.where(art == 2, 1 + (h(2) * 5).astype(int), 0).astype('u1')
klett = art == 2
vf = np.clip(np.round((fsteil + fstd - 28) / 8 + (griffe - 3) * .7), 1, 9)
ve = np.clip(np.round((fsteil - 22) / 9), 1, 8)
eisig = np.isin(boden, (4, 5))
fels = np.where(klett & ~eisig, vf, 0).astype('u1')
eis = np.where(klett & eisig, ve, 0).astype('u1')
mixed = klett & (fz > 4200) & ~eisig & (h(3) < .4)
eis[mixed] = np.clip(vf[mixed] - 1, 1, 8)
anteil = np.where(mixed, 40, np.where(eis > 0, 100, 0)).astype('u1')
lager = np.where(art == 3, 0, np.where(fsteil < 8, 3, np.where(fsteil < 18, 2, np.where(fsteil < 32, 1, 0)))).astype('u1')
# Gefahren, zusammenhaengende Zonen
n1 = mitt(rauschen((NY, NX), [(900, 1), (350, .6)], 21))
n2 = mitt(rauschen((NY, NX), [(800, 1), (300, .6)], 22))
n3 = mitt(rauschen((NY, NX), [(700, 1), (300, .5)], 23))
schnee = np.isin(boden, (4, 5))
g_law = np.where(schnee | (fz > 3900), np.clip(np.round((fsteil - 22) / 9 + n1 * 1.3), 0, 3), 0).astype('u1')
g_law[(fsteil > 58) | (art == 3)] = 0
g_stein = np.where((boden <= 1) & (fz > 3300), np.clip(np.round((fsteil - 30) / 12 + n2 * 1.5 + (fest - 1) * .5), 0, 3), 0).astype('u1')
unter_eis = (fx > 5800) & (fx < 8200) & (fy > 6300) & (fy < 7500)
g_serac = np.where(unter_eis, np.clip(np.round(2 + n3 * 1.5), 0, 3), np.where(fgl & (fsteil > 30), np.clip(np.round(1 + n3), 0, 3), 0)).astype('u1')
spalt = np.where(fgl, np.clip(np.round((fsteil - 6) / 9 + n3 * 1.2 + .4), 0, 3), 0).astype('u1')
spalt[fsteil > 50] = 0
sp_r = np.where(spalt > 0, ((fr + 90) % 180).astype(int), 255).astype('u1')          # quer zur Falllinie
steilmask = ndi.binary_dilation(steil > 44, iterations=8)
randk = (fgl & (fsteil < 30) & (mitt(steilmask) > 0.25)).astype('u1')
h_sp = np.where(fgl, np.where(h(4) < .15, 3, np.where(h(5) < .05, 1, 0)), 0).astype('u1')
kamm = (mitt((grat < 0.05) & (z > 4000)) > 0.15)
wechte = np.where(kamm & schnee, 1 + (h(6) * 3).astype(int), 0).astype('u1')
law_hang = np.where(g_law > 0, 1 + (fx // 280 + (fy // 280) * 64).astype(int), 0).astype('u4')
serac = np.where(g_serac > 0, 0.02 * 4.0 ** g_serac, 0).astype('f4')
stein = np.where(g_stein > 0, 0.0004 * 3.0 ** g_stein, 0).astype('f4')

print('Nachbarn')
a = np.concatenate([fid[:, :-1].ravel(), fid[:-1, :].ravel()]).astype('u8')
b = np.concatenate([fid[:, 1:].ravel(), fid[1:, :].ravel()]).astype('u8')
m = a != b
lo, hi = np.minimum(a[m], b[m]), np.maximum(a[m], b[m])
paar = np.unique(lo * (1 << 32) + hi)
pa, pb = (paar >> 32).astype('u4'), (paar & 0xffffffff).astype('u4')
plen = np.minimum(65535, np.sqrt((fx[pa] - fx[pb]) ** 2 + (fy[pa] - fy[pb]) ** 2 + (fz[pa] - fz[pb]) ** 2)).astype('u2')
pdz = np.clip(fz[pb] - fz[pa], -32768, 32767).astype('i2')
print('  Paare', len(pa))

print('Routen')
schw = np.maximum(fels, eis).astype('f8')
kost = plen * (1 + 0.5 * (schw[pa] + schw[pb]) ** 1.6 / 4 + (art[pa] == 3) * 50 + (art[pb] == 3) * 50)
G = coo_matrix((np.concatenate([kost, kost]), (np.concatenate([pa, pb]), np.concatenate([pb, pa]))), shape=(N, N)).tocsr()
feld_bei = lambda x, y: int(fid[int(y / RES), int(x / RES)])
gipfel = []
zz = ndi.maximum_filter(z, 301)
for (cx, cy, name) in ((5200, 4300, 'Testhorn'), (8300, 5600, 'Ostspitze'), (3000, 6800, 'Kleiner Zahn')):
    j0, i0 = int(cy / RES), int(cx / RES)
    s = z[j0 - 200:j0 + 200, i0 - 200:i0 + 200]
    jj, ii = np.unravel_index(np.argmax(s), s.shape)
    gipfel.append((name, (i0 - 200 + ii) * RES, (j0 - 200 + jj) * RES, float(s[jj, ii])))
routen = []
h_fels = np.full(N, 3, 'u1')
h_eis = np.full(N, 3, 'u1')
h_griffe = np.full(N, 3, 'u1')
nrouten = np.zeros(N, 'u2')


def route(rid, name, jahr, start, ziel_i, grad_o, grad_u, wf, we, stufe, ueber=None, quellen=()):
    pts = [start] + (ueber or []) + [(gipfel[ziel_i][1], gipfel[ziel_i][2])]
    kette = []
    for p, q in zip(pts[:-1], pts[1:]):
        fa, fb = feld_bei(*p), feld_bei(*q)
        d, pr = dijkstra(G, indices=fa, return_predecessors=True)
        w = [fb]
        while w[-1] != fa:
            w.append(int(pr[w[-1]]))
        w.reverse()
        kette += w if not kette else w[1:]
    k = np.array(kette)
    # Werte der Route setzen, schwerstes Feld gleich Grad
    kl = art[k] == 2
    fels[k[kl & (fels[k] > wf)]] = wf
    eis[k[kl & (eis[k] > we)]] = we
    if wf:
        fels[k[np.argmax(np.where(kl, fsteil[k], -1))]] = wf
    if we:
        eis[k[np.argmax(np.where(kl & (eis[k] > 0), fsteil[k], -1))]] = we
    h_fels[k] = 1
    h_eis[k] = 1
    h_griffe[k] = 1
    nrouten[k] += 1
    lin = np.stack([fx[k], fy[k], fz[k]], 1)
    if len(lin) > 400:
        lin = lin[np.linspace(0, len(lin) - 1, 400).astype(int)]
    lz = z[np.clip((lin[:, 1] / RES).astype(int), 0, NY - 1), np.clip((lin[:, 0] / RES).astype(int), 0, NX - 1)]
    lin[:, 2] = lz
    d3 = np.sqrt(((lin[1:] - lin[:-1]) ** 2).sum(1)).sum()
    auf = np.maximum(0, np.diff(fz[k])).sum()
    routen.append(dict(id=rid, ziel='OBJ_' + gipfel[ziel_i][0].upper().replace(' ', '_'), name=name, jahr=jahr, erstbegeher='Erfunden, nur zum Testen',
                       art='ROUTE', wichtig='A' if stufe == 'A' else 'B', grad_original=grad_o, grad_uiaa=grad_u, wert_fels=wf, wert_eis=we, stufe=stufe,
                       laenge_m=int(d3), hoehenmeter=int(auf), felder=[int(v) for v in k],
                       wegpunkte=[dict(name='Einstieg', x=float(pts[0][0]), y=float(pts[0][1]), z=float(fz[k[0]]), lat=0, lon=0, genau='geschätzt'),
                                  dict(name=gipfel[ziel_i][0], x=gipfel[ziel_i][1], y=gipfel[ziel_i][2], z=gipfel[ziel_i][3], lat=0, lon=0, genau='belegt')],
                       abschnitte=[dict(name='Unterer Teil', von=int(fz[k[0]]), bis=int(fz[k[len(k) // 2]]), baustein='Firnflanke', fels=0, eis=2, markant=False, felder_von=0, felder_bis=len(k) // 2),
                                   dict(name='Gipfelaufbau', von=int(fz[k[len(k) // 2]]), bis=int(fz[k[-1]]), baustein='Felsgrat', fels=wf, eis=we, markant=True, felder_von=len(k) // 2, felder_bis=len(k) - 1)],
                       linie=[[round(float(v), 1) for v in p] for p in lin], quellen=list(quellen), offen='Alles erfunden'))


route('MM_TEST_1', 'Südostflanke (Normalweg)', 1931, (6900, 8300), 0, 'PD+, 45 Grad', 'II', 2, 3, 'A', [(6700, 6300)], ['https://example.org/testhorn/normalweg', 'https://example.org/buch/seite12'])
route('MM_TEST_2', 'Südwand direkt', 1966, (5200, 5700), 0, 'ED1, VI A1', 'VI', 6, 4, 'B', None, ['https://example.org/testhorn/suedwand'])
route('MM_TEST_3', 'Westgrat', 1958, (2600, 8600), 0, 'AD, IV', 'IV', 4, 2, 'C', [(3000, 6800)], [])
route('MM_TEST_4', 'Ostspitze, Nordflanke', 1975, (8600, 3000), 1, 'D, 55 Grad', 'III', 3, 4, 'B', None, ['https://example.org/ostspitze'])

print('Dateien')
ziel = os.path.join(ZIEL, ORD)
os.makedirs(os.path.join(ziel, 'gelaende'), exist_ok=True)
for f in os.listdir(os.path.join(ziel, 'gelaende')):
    os.remove(os.path.join(ziel, 'gelaende', f))
spalten = [
    ('x', 'f4', fx, 'm', 'gemessen'), ('y', 'f4', fy, 'm', 'gemessen'), ('z', 'f4', fz, 'm', 'gemessen'),
    ('steil', 'u1', np.clip(fsteil, 0, 90), 'Grad', 'gemessen'), ('steil_leicht', 'u1', np.clip(fsteil - fstd * .6, 0, 90), 'Grad', 'gemessen'),
    ('steil_schwer', 'u1', np.clip(fsteil + fstd * 1.3, 0, 90), 'Grad', 'gemessen'),
    ('richtung', 'u1', np.where(fsteil < 3, 255, (fr / 2).astype(int) % 180), '2 Grad', 'gemessen'), ('flaeche', 'f4', fflaeche, 'm²', 'gemessen'),
    ('zmin', 'f4', fzmin, 'm', 'gemessen'), ('zmax', 'f4', fzmax, 'm', 'gemessen'), ('art', 'u1', art, '', 'berechnet'),
    ('baustein', 'u1', baust, '', 'berechnet'), ('boden', 'u1', boden, '', 'berechnet'), ('gletscher', 'u1', fgl, '', 'gemessen'),
    ('gestein', 'u1', gest, '', 'geschätzt'), ('griffe', 'u1', griffe, '', 'geschätzt'), ('fest', 'u1', fest, '', 'geschätzt'),
    ('fels', 'u1', fels, '', 'geschätzt'), ('eis', 'u1', eis, '', 'geschätzt'), ('anteil_eis', 'u1', anteil, '%', 'geschätzt'),
    ('lager', 'u1', lager, '', 'berechnet'), ('law_hang', 'u4', law_hang, '', 'berechnet'),
    ('law_1', 'u2', (g_law >= 3) * 1, '', 'berechnet'), ('law_2', 'u2', (g_law >= 2) * 2, '', 'berechnet'), ('law_3', 'u2', (g_law >= 1) * 3, '', 'berechnet'),
    ('law_4', 'u2', (g_law >= 1) * 5, '', 'berechnet'), ('law_richtung', 'u1', np.where(g_law > 0, 1 << ((fr / 45 + .5).astype(int) % 8), 0), '', 'berechnet'),
    ('law_wand', 'u1', (g_law > 0) & (h(7) < .2), '', 'berechnet'), ('serac', 'f4', serac, 'je Tag', 'berechnet'), ('stein', 'f4', stein, 'je Stunde', 'berechnet'),
    ('spalten', 'u1', spalt, '', 'gemessen'), ('spalten_richtung', 'u1', sp_r, 'Grad', 'gemessen'), ('randkluft', 'u1', randk, '', 'berechnet'),
    ('h_spalten', 'u1', h_sp, '', ''), ('wechte', 'u1', wechte, '', 'geschätzt'),
    ('gefahr_law', 'u1', g_law, '', 'berechnet'), ('gefahr_stein', 'u1', g_stein, '', 'berechnet'), ('gefahr_serac', 'u1', g_serac, '', 'berechnet'),
    ('routen', 'u2', nrouten, '', 'belegt'), ('h_griffe', 'u1', h_griffe, '', ''), ('h_fels', 'u1', h_fels, '', ''), ('h_eis', 'u1', h_eis, '', ''),
    ('h_fest', 'u1', np.full(N, 3), '', ''), ('h_gestein', 'u1', np.full(N, 3), '', ''), ('h_lager', 'u1', np.full(N, 2), '', ''), ('h_wechte', 'u1', np.full(N, 3), '', ''),
]
TYP = {'u1': '<u1', 'u2': '<u2', 'u4': '<u4', 'i2': '<i2', 'f4': '<f4'}
buf = io.BytesIO()
kopf = []
for name, typ, werte, einheit, her in spalten:
    kopf.append(dict(name=name, typ=typ, von=buf.tell(), einheit=einheit, herkunft=her))
    buf.write(np.asarray(werte).astype(TYP[typ]).tobytes())
open(os.path.join(ziel, 'felder.bin'), 'wb').write(buf.getvalue())
huette_feld = feld_bei(6900, 8300)
json.dump(dict(n=N, spalten=kopf, verzeichnis=dict(art=["Wanderweg", "Gehgelände", "Klettern", "Wasser"], baustein=BAUST, boden=BODEN, gestein=GEST,
               fest=["fest", "normal", "brüchig", "sehr brüchig"], herkunft=["gemessen", "belegt", "berechnet", "geschätzt"]),
               huetten={str(huette_feld): dict(name='Testhütte', baujahr=1930)}), open(os.path.join(ziel, 'felder.json'), 'w'), ensure_ascii=False)
nb = np.zeros(len(pa), dtype=[('a', '<u4'), ('b', '<u4'), ('l', '<u2'), ('d', '<i2')])
nb['a'], nb['b'], nb['l'], nb['d'] = pa, pb, plen, pdz
nb.tofile(os.path.join(ziel, 'nachbarn.bin'))
json.dump(dict(n=len(pa), satz=12), open(os.path.join(ziel, 'nachbarn.json'), 'w'))
json.dump(routen, open(os.path.join(ziel, 'routen.json'), 'w'), ensure_ascii=False)
orte = [dict(art='gipfel', name=g[0], x=g[1], y=g[2], z=g[3], feld=feld_bei(g[1], g[2]), hoehe_echt=round(g[3]) + 4, hoehe_modell=round(g[3]), baujahr=None, lager=0, quelle='erfunden', herkunft='geschätzt') for g in gipfel]
def ort(a, n, x, y, **k):
    f = feld_bei(x, y)
    orte.append(dict(art=a, name=n, x=x, y=y, z=float(z[int(y / RES), int(x / RES)]), feld=f, hoehe_echt=None, hoehe_modell=round(float(fz[f])), baujahr=k.get('baujahr'), lager=int(lager[f]), quelle='erfunden', herkunft='geschätzt'))
ort('huette', 'Testhütte', 6900, 8300, baujahr=1930)
ort('lager', 'Lager 1', 6700, 6300)
ort('lager', 'Lager 2', 6000, 5200)
ort('scharte', 'Zahnlücke', 4000, 5800)
ort('markant', 'Eisbruch im Kessel', 6900, 7100)
ort('ort', 'Seeboden', 1900, 8800)
json.dump(orte, open(os.path.join(ziel, 'orte.json'), 'w'), ensure_ascii=False)
open(os.path.join(ziel, 'offen.md'), 'w').write('# Testberg\n\nAlles erfunden, nur zum Entwickeln der Ansicht.\n')

print('Bild')
sl = np.array([-0.55, -0.5, 0.67])
nrm = np.stack([-gx, -gy, np.ones_like(gx)], -1)
nrm /= np.linalg.norm(nrm, axis=-1, keepdims=True)
licht = np.clip(nrm @ sl, 0, 1)
nz = rauschen((NY, NX), [(40, 1), (12, .6), (4, .4)], 31)
schneeig = np.clip((z - 3500 + nz * 120 - np.maximum(0, steil - 35) * 28) / 260, 0, 1)
schneeig = np.maximum(schneeig, gletscher * np.clip((45 - steil) / 12, 0, 1))
felsf = np.stack([112 + nz * 16, 100 + nz * 14, 88 + nz * 13], -1)
wiese = np.stack([96 + nz * 10, 112 + nz * 12, 70 + nz * 8], -1)
wald = np.stack([52 + nz * 8, 76 + nz * 10, 50 + nz * 6], -1)
gras = np.clip((3350 - z + nz * 80) / 250, 0, 1) * np.clip((40 - steil) / 10, 0, 1)
tief = np.clip((3050 - z + nz * 60) / 150, 0, 1) * np.clip((36 - steil) / 8, 0, 1)
farbe = felsf * (1 - gras[..., None]) + wiese * gras[..., None]
farbe = farbe * (1 - tief[..., None]) + wald * tief[..., None]
farbe = farbe * (1 - schneeig[..., None]) + np.stack([243 + nz * 3, 246 + nz * 3, 250 + nz * 2], -1) * schneeig[..., None]
eisf = (gletscher & (steil > 30))[..., None]
farbe = np.where(eisf, farbe * 0.6 + np.array([150, 185, 205]) * 0.4, farbe)
farbe = farbe * (0.42 + 0.72 * licht[..., None])
farbe[see] = (38, 74, 92)
farbe[weg & ~see] = farbe[weg & ~see] * 0.5 + np.array([170, 150, 120]) * 0.5
bild = np.clip(farbe, 0, 255).astype('u1')
BILD_RES = 10.0
bild10 = np.asarray(Image.fromarray(bild).resize((NX // 2, NY // 2), Image.LANCZOS))

print('Kacheln')
stufen = [dict(stufe=0, res=20.0, nx=NX // 4, ny=NY // 4), dict(stufe=1, res=10.0, nx=NX // 2, ny=NY // 2), dict(stufe=2, res=5.0, nx=NX, ny=NY)]
vorhanden = {}
mb = 0
for st in stufen:
    S, schritt = st['stufe'], int(st['res'] / RES)
    zz_, ff_, ss_ = z[::schritt, ::schritt], fid[::schritt, ::schritt], steil[::schritt, ::schritt]
    ny, nx = zz_.shape
    liste = []
    for Yk in range((ny - 2) // 512 + 1):
        for Xk in range((nx - 2) // 512 + 1):
            j0, i0 = Yk * 512, Xk * 512
            if S == 2 and ss_[j0:j0 + 513, i0:i0 + 513].mean() < 27 and nrouten[ff_[j0:j0 + 513:8, i0:i0 + 513:8]].max() == 0:
                continue
            ji, ii = np.minimum(j0 + np.arange(513), ny - 1), np.minimum(i0 + np.arange(513), nx - 1)
            zk, fk = zz_[np.ix_(ji, ii)], ff_[np.ix_(ji, ii)]
            z0 = float(np.floor(zk.min()))
            zs_ = max(0.05, float(np.ceil((zk.max() - z0) / 65535 * 1000) / 1000))
            q = np.round((zk - z0) / zs_).astype('i8')
            dlt = np.empty_like(q)
            dlt[:, 1:] = q[:, 1:] - q[:, :-1]
            dlt[1:, 0] = q[1:, 0] - q[:-1, 0]
            dlt[0, 0] = q[0, 0]
            roh = b'MMK1' + struct.pack('<HHff', 513, 0, z0, zs_) + (dlt % 65536).astype('<u2').tobytes() + fk.astype('<u4').tobytes()
            p = os.path.join(ziel, 'gelaende', f'{S}_{Xk}_{Yk}.mmk')
            open(p, 'wb').write(gzip.compress(roh, 6))
            mb += os.path.getsize(p)
            liste.append([Xk, Yk])
            if S <= 1:
                # Bild deckt genau die 512 mal 512 Zellen
                pix = 1024 if st['res'] > BILD_RES else 512
                f = BILD_RES / st['res'] if pix == 512 else 1
                bx0, by0 = int(i0 * st['res'] / BILD_RES), int(j0 * st['res'] / BILD_RES)
                n10 = int(512 * st['res'] / BILD_RES)
                jb, ib = np.minimum(by0 + np.arange(n10), bild10.shape[0] - 1), np.minimum(bx0 + np.arange(n10), bild10.shape[1] - 1)
                im = Image.fromarray(bild10[np.ix_(jb, ib)]).resize((pix, pix), Image.BILINEAR)
                pj = p[:-4] + '.jpg'
                im.save(pj, quality=88)
                mb += os.path.getsize(pj)
    vorhanden[str(S)] = liste
    print('  Stufe', S, len(liste), 'Kacheln')
mb += sum(os.path.getsize(os.path.join(ziel, f)) for f in ('felder.bin', 'felder.json', 'nachbarn.bin', 'routen.json', 'orte.json'))
kopf = dict(format=1, nr=99, name='Testberg (erfunden)', ordner=ORD, art='Massiv', version=1, epsg=32645, ursprung=[480000.0, 3100000.0],
            groesse=[W, H], zmin=float(z.min()), zmax=float(z.max()), halbkugel='N', hauptwind_grad=270, baumgrenze=3050, schneegrenze=3600,
            raster=dict(res=RES, nx=NX, ny=NY), pyramide=dict(kachel=512, stufen=stufen, vorhanden=vorhanden),
            bild=dict(res=BILD_RES, bis_stufe=1, quelle='Erfundenes Bild', datum='nie'),
            waende=[dict(name='Testhorn Südwand', mitte=[5200.0, 4800.0, float(z[960, 1040])], blick_grad=0, breite=3600, hoehe=2200),
                    dict(name='Ostspitze Westseite', mitte=[7700.0, 5600.0, float(z[1120, 1540])], blick_grad=90, breite=2400, hoehe=1500)],
            felder=N, routen=len(routen),
            quellen=[dict(was='Höhen', name='Erfundenes Gelände', anteil=1.0, datum='nie'), dict(was='Bild', name='Erfundenes Bild')],
            hinweise=['Testberg, alles erfunden', 'Nicht zur Tourenplanung geeignet'])
json.dump(kopf, open(os.path.join(ziel, 'massiv.json'), 'w'), ensure_ascii=False)
json.dump([dict(nr=99, ordner=ORD, name='Testberg (erfunden)', art='Massiv', welle=0, felder=N, routen=len(routen), mb=round(mb / 1e6, 1), version=1)],
          open(os.path.join(ZIEL, 'index.json'), 'w'), ensure_ascii=False)
print('fertig', ziel, round(mb / 1e6, 1), 'MB')
