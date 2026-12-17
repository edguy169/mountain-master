"""Erkundete Hoehenquellen fuer die Massive der Welle 1. Ergaenzt werkzeug/daten.py, aendert es nicht.

Jede Ladefunktion nimmt (la0, lo0, la1, lo1, epsg, res) und gibt wie daten.dem() zurueck
    z     Hoehen in Metern ueber dem Meer als Raster (float32, NaN wo nichts da ist)
    ziel  Lage des Rasters (Affine, linke obere Ecke, Schrittweite res)
    q     Maske, wo die feine Quelle gilt (False heisst Copernicus 30 m oder leer)

Kurzform fuer das Verfahren
    z, ziel, q = quellen.hoehen('usgs_1m', la0, lo0, la1, lo1, epsg, res)
    quellen.QUELLEN zeigt alle Namen.

Stand je Quelle (getestet am 17.12.2026, Einzelheiten in UEBERSICHT.md) steht im Kommentar der Funktion.
Rohdaten landen in ~/mm_daten (MM_DATEN). Wo es geht, wird nur der Ausschnitt aus der Ferne gelesen
(Kacheln sind wolkentaugliche GeoTIFFs), nichts wird ganz heruntergeladen.
Der NASA-Schluessel wird hier nicht angefasst, das macht allein daten.dem().
"""
import os, sys, re, math, json, time, subprocess
import numpy as np, rasterio, requests
from rasterio.warp import transform_bounds, Resampling
from rasterio.windows import from_bounds, Window
from rasterio.merge import merge
from pyproj import Transformer

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'werkzeug'))
import daten                                    # noqa: E402
from daten import gitter, auf, holen, O         # noqa: E402

os.environ.setdefault('GDAL_DISABLE_READDIR_ON_OPEN', 'EMPTY_DIR')
os.environ.setdefault('GDAL_HTTP_MAX_RETRY', '4')
os.environ.setdefault('GDAL_HTTP_RETRY_DELAY', '2')
os.environ.setdefault('CPL_VSIL_CURL_ALLOWED_EXTENSIONS', '.tif,.tiff,.TIF')
os.environ.setdefault('VSI_CACHE', 'TRUE')
KOPF = {'User-Agent': 'TerrainResearch/1.0'}


# ---------------------------------------------------------------- gemeinsame Helfer
def _merk(name, holer):
    """Kleine Verzeichnisse (Kachellisten) als JSON in ~/mm_daten merken"""
    f = os.path.join(O, name)
    if os.path.exists(f):
        return json.load(open(f))
    d = holer()
    json.dump(d, open(f, 'w'))
    return d


def _lesen(pfade, la0, lo0, la1, lo1, epsg, res, rand=0.003, nodata=None, grenze=(-500, 9000)):
    """Liest aus einer Liste von GeoTIFFs (Adresse oder Datei) nur den Ausschnitt und legt ihn auf das Zielgitter.
    Spaetere Dateien fuellen nur, was frueher leer blieb. Ist das Ziel groeber als die Quelle, wird gemittelt
    und dafuer eine passende Uebersichtsstufe der Datei gelesen."""
    ziel, form = gitter(la0, lo0, la1, lo1, epsg, res)
    z = np.full(form, np.nan, 'f4')
    for p in pfade:
        pf = p if os.path.exists(p) else '/vsicurl/' + p
        try:
            d = rasterio.open(pf)
        except rasterio.errors.RasterioIOError as e:
            print('nicht lesbar', p.split('/')[-1], str(e)[:80])
            continue
        with d:
            b = transform_bounds('EPSG:4326', d.crs, lo0 - rand, la0 - rand, lo1 + rand, la1 + rand, densify_pts=21)
            w = from_bounds(*b, d.transform).round_offsets().round_lengths()
            try:
                w = w.intersection(Window(0, 0, d.width, d.height))
            except rasterio.errors.WindowError:
                continue
            if w.width < 2 or w.height < 2:
                continue
            m = d.res[0] * (111320 * math.cos(math.radians((la0 + la1) / 2)) if d.crs.is_geographic else 1)   # Meter je Bildpunkt
            f = max(1, int(res / m / 1.5))                                    # so viel groeber darf gelesen werden
            a = d.read(1, window=w, out_shape=(max(1, int(w.height // f)), max(1, int(w.width // f))),
                       resampling=Resampling.average, masked=True).astype('f4')
            a = np.where(np.ma.getmaskarray(a), np.nan, np.ma.getdata(a))
            nd = d.nodata if nodata is None else nodata
            if nd is not None:
                a[a == nd] = np.nan
            a[(a < grenze[0]) | (a > grenze[1])] = np.nan
            t = d.window_transform(w) * rasterio.Affine.scale(w.width / a.shape[1], w.height / a.shape[0])
            h = auf(a, d.crs, t, ziel, epsg, form, np.nan,
                    Resampling.average if res > 1.5 * m * f else Resampling.bilinear)
        ok = np.isfinite(h) & ~np.isfinite(z)
        z[ok] = h[ok]
    return z, ziel, np.isfinite(z)


def mit_copernicus(z, ziel, q, la0, lo0, la1, lo1, epsg, res, angleichen=False):
    """Fuellt Luecken der feinen Quelle mit Copernicus 30 m. angleichen=True hebt die feine Quelle vorher
    auf die Nullhoehe von Copernicus (noetig bei Hoehen ueber dem Ellipsoid, etwa ArcticDEM)."""
    c, _, _ = daten.dem(la0, lo0, la1, lo1, epsg, res, hma=False)
    v = 0.0
    if angleichen and q.sum() > 100:
        v = float(np.nanmedian(c[q] - z[q]))
        z = z + v
    z = np.where(q, z, c)
    return z, ziel, q, v


def gipfel(z, ziel, epsg, lat, lon, umkreis=150):
    """Hoechster Punkt im Umkreis um (lat, lon). Fuer den Vergleich mit der echten Gipfelhoehe."""
    T = Transformer.from_crs(4326, epsg, always_xy=True)
    x, y = T.transform(lon, lat)
    res = ziel.a
    j, i = int((x - ziel.c) / res), int((ziel.f - y) / res)
    r = max(1, int(umkreis / res))
    a = z[max(0, i - r):i + r + 1, max(0, j - r):j + r + 1]
    if a.size == 0 or not np.isfinite(a).any():
        return None
    k = np.unravel_index(np.nanargmax(a), a.shape)
    xi, yi = ziel.c + (max(0, j - r) + k[1] + .5) * res, ziel.f - (max(0, i - r) + k[0] + .5) * res
    lo, la = Transformer.from_crs(epsg, 4326, always_xy=True).transform(xi, yi)
    return float(a[k]), round(la, 5), round(lo, 5)


# ---------------------------------------------------------------- Copernicus und NASA (aus daten.py)
def copernicus30(la0, lo0, la1, lo1, epsg, res=30):
    """Copernicus GLO-30, weltweit. Getestet (Everest, Fitz Roy, Paine). Scharfe Tuerme fehlen darin."""
    z, ziel, q = daten.dem(la0, lo0, la1, lo1, epsg, res, hma=False)
    return z, ziel, q


def hma8(la0, lo0, la1, lo1, epsg, res=10):
    """NASA HMA 8 m (Himalaya, Karakorum), Luecken mit Copernicus gefuellt. Braucht ~/.nasa.hdr.
    Kacheln sind 100 mal 100 km und je 250 bis 400 MB gross, sie werden einmal ganz nach ~/mm_daten geladen."""
    return daten.dem(la0, lo0, la1, lo1, epsg, res, hma=True)


# ---------------------------------------------------------------- USA
USGS = 'https://prd-tnm.s3.amazonaws.com/'


def _s3_liste(vorsilbe, trenner=None):
    """Verzeichnis im oeffentlichen USGS-Speicher auflisten (geht auch, wenn die Suche tnmaccess 403 gibt)"""
    o, marke = [], None
    while True:
        p = {'list-type': 2, 'prefix': vorsilbe, 'max-keys': 1000}
        if trenner:
            p['delimiter'] = trenner
        if marke:
            p['continuation-token'] = marke
        t = requests.get(USGS, params=p, headers=KOPF, timeout=90).text
        o += re.findall(r'<Prefix>([^<]+)</Prefix>', t)[1:] if trenner else re.findall(r'<Key>([^<]+)</Key>', t)
        m = re.search(r'<NextContinuationToken>([^<]+)<', t)
        if not m:
            return o
        marke = m.group(1)


def usgs_1m_projekte():
    """Alle Lidar-Projekte mit 1-m-Hoehen (rund 980 Namen)"""
    return _merk('usgs_1m_projekte.json', lambda: [p.split('/')[-2] for p in _s3_liste('StagedProducts/Elevation/1m/Projects/', '/')])


def usgs_1m_kacheln(projekt):
    """Kacheln eines Projekts als {'11_x26y418': Adresse}. Kachel = 10 mal 10 km im UTM-Netz (NAD83),
    x = Ostwert/10000 abgerundet, y = Nordwert der Oberkante/10000."""
    def hol():
        o = {}
        for k in _s3_liste('StagedProducts/Elevation/1m/Projects/%s/TIFF/' % projekt):
            m = re.search(r'USGS_1[Mm]_(\d+)_(x\d+y\d+)_', k)
            if m and k.endswith('.tif'):
                o['%s_%s' % m.groups()] = USGS + k
        return o
    return _merk('usgs_1m_%s.json' % projekt, hol)


def usgs_1m_suche(la0, lo0, la1, lo1):
    """Projekte ueber die Suche der USGS finden (kann 403 geben, dann Projektnamen von Hand angeben)"""
    r = requests.get('https://tnmaccess.nationalmap.gov/api/v1/products', headers=KOPF, timeout=120, params=dict(
        datasets='Digital Elevation Model (DEM) 1 meter', bbox='%f,%f,%f,%f' % (lo0, la0, lo1, la1), max=400, outputFormat='JSON'))
    r.raise_for_status()
    it = r.json().get('items', [])
    it.sort(key=lambda i: i.get('publicationDate', ''), reverse=True)
    return list(dict.fromkeys(i['downloadURL'].split('/Projects/')[1].split('/')[0] for i in it))


def usgs_1m(la0, lo0, la1, lo1, epsg, res=2, projekte=None):
    """USGS 3DEP Lidar 1 m. GETESTET Yosemite (El Capitan, Half Dome). Hoehen NAVD88.
    projekte: Namen in der Reihenfolge des Vorrangs, z. B. ['CA_YosemiteNP_2019_D19','CA_SierraNevada_B22'].
    Ohne Angabe wird die Suche gefragt. Gelesen wird nur der Ausschnitt aus der Ferne."""
    if projekte is None:
        projekte = usgs_1m_suche(la0, lo0, la1, lo1)
    zone = int((((lo0 + lo1) / 2 + 180) // 6) + 1)
    pf = []
    for zo in sorted({int(((lo0 + 180) // 6) + 1), int(((lo1 + 180) // 6) + 1)}, key=lambda v: v != zone):
        T = Transformer.from_crs(4326, 26900 + zo, always_xy=True)
        X, Y = zip(*[T.transform(a, b) for a in np.linspace(lo0, lo1, 9) for b in np.linspace(la0, la1, 9)])
        for pr in projekte:
            K = usgs_1m_kacheln(pr)
            for x in range(int(min(X) // 10000), int(max(X) // 10000) + 1):
                for y in range(int(math.ceil(min(Y) / 10000)), int(math.ceil(max(Y) / 10000)) + 1):
                    u = K.get('%d_x%dy%d' % (zo, x, y))
                    if u:
                        pf.append(u)
    return _lesen(pf, la0, lo0, la1, lo1, epsg, res)


def usgs_13(la0, lo0, la1, lo1, epsg, res=10):
    """USGS 3DEP 1/3 Bogensekunde (rund 10 m), ganze USA ausser Teilen Alaskas. GETESTET Yosemite und Denali.
    In Alaska ist diese Stufe meist nur aus 5-m-Radar hochgerechnet, dort lieber alaska_5m oder arcticdem."""
    pf = []
    for la in range(math.floor(la0), math.floor(la1) + 1):
        for lo in range(math.floor(lo0), math.floor(lo1) + 1):
            n = 'n%02dw%03d' % (la + 1, -lo)
            pf.append(USGS + 'StagedProducts/Elevation/13/TIFF/current/%s/USGS_13_%s.tif' % (n, n))
    return _lesen(pf, la0, lo0, la1, lo1, epsg, res)
