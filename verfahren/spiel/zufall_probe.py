"""Probe des eigenen Würfels (S0.3). Je Aufruf 100.000 Würfe mit fester Startzahl. Dieselbe Probe läuft in C#
(spiel/kern.tests, ZufallProbe.cs), der Vergleich muss in jedem Wurf gleich sein.

Aufruf
  python3 verfahren/spiel/zufall_probe.py            Kurzfassung für Menschen
  python3 verfahren/spiel/zufall_probe.py --json     Ergebnis als JSON (für den Probenvergleich)
  python3 verfahren/spiel/zufall_probe.py --voll     wie --json, mit den ersten 200 Werten je Aufruf (Referenzdatei)
"""
import array
import hashlib
import json
import math
import os
import struct
import sys
import time

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from zufall import Zufall, ln, startzahl  # noqa: E402

WUERFE = 100000
TEILE = list(range(100, 117))
GEWICHTE = [5, 1, 0.5, 9, 2.25, 0]


def gemischt(z, n):
    x = list(range(n))
    z.shuffle(x)
    return x


# (Name, Art der Werte, Aufruf). Art d = Kommazahl, q = ganze Zahl mit Vorzeichen, Q = ganze Zahl ohne Vorzeichen (je 8 Byte)
AUFRUFE = [
    ('random', 'd', lambda z: [z.random()]),
    ('uniform', 'd', lambda z: [z.uniform(-3.5, 12.25)]),
    ('triangular_mit_mitte', 'd', lambda z: [z.triangular(-2.0, 9.0, 1.5)]),
    ('triangular_ohne_mitte', 'd', lambda z: [z.triangular(0.25, 4.0)]),
    ('randint_klein', 'q', lambda z: [z.randint(-10, 1000)]),
    ('randint_gross', 'q', lambda z: [z.randint(1, 10 ** 12)]),
    ('randrange_zweierpotenz', 'q', lambda z: [z.randrange(2 ** 40)]),
    ('randrange_schritt', 'q', lambda z: [z.randrange(3, 1000, 7)]),
    ('randrange_rueckwaerts', 'q', lambda z: [z.randrange(100, 0, -3)]),
    ('getrandbits_17', 'q', lambda z: [z.getrandbits(17)]),
    ('getrandbits_33', 'q', lambda z: [z.getrandbits(33)]),
    ('getrandbits_64', 'Q', lambda z: [z.getrandbits(64)]),
    ('gauss_standard', 'd', lambda z: [z.gauss()]),
    ('gauss_10_2_5', 'd', lambda z: [z.gauss(10, 2.5)]),
    ('choice', 'q', lambda z: [z.choice(TEILE)]),
    ('choices_gewichte', 'q', lambda z: z.choices(range(6), GEWICHTE, k=3)),
    ('choices_gleich', 'q', lambda z: z.choices(range(7), k=2)),
    ('sample_klein', 'q', lambda z: z.sample(range(50), 7)),
    ('sample_gross', 'q', lambda z: z.sample(range(1000), 6)),
    ('shuffle', 'q', lambda z: gemischt(z, 20)),
]

STARTS = [0, 1, 42, -7, 2 ** 31, 2 ** 32, 2 ** 70 + 5, 'Müller|Ströme 1963', 'x', 'Everest|Südsattel|1963-05-01|3', b'Bytes']
LN_WERTE = [5e-324, 1e-300, 1e-10, 0.1, 0.5, 0.7071067811865476, 0.9999999999999999, 1.0, 1.0000000000000002, 1.5, 2.0, 10.0, 12345.678, 1e300, 1.7976931348623157e308]


def bits_d(x):
    return struct.pack('<d', x).hex()


def wert_text(art, x):
    return bits_d(x) if art == 'd' else str(x)


def lauf_aufruf(name, art, f, voll):
    z = Zufall(f'probe|{name}')
    feld = array.array('d' if art == 'd' else art)
    for _ in range(WUERFE):
        feld.extend(f(z))
    if sys.byteorder != 'little':
        feld.byteswap()
    h = hashlib.sha256(feld.tobytes()).hexdigest()
    k = 200 if voll else 8
    return {'name': name, 'art': art, 'wuerfe': WUERFE, 'werte': len(feld), 'sha256': h,
            'erste': [wert_text(art, x) for x in feld[:k]]}


def zustand_text(s):
    g = 'keiner' if s['gauss'] is None else bits_d(s['gauss'])
    return f"{s['art']}|{s['pos']}|{','.join(map(str, s['z']))}|{g}"


def lauf_start():
    R = []
    for s in STARTS:
        z = Zufall(s)
        R.append({'start': ('int:' + str(s)) if isinstance(s, int) else ('text:' + s) if isinstance(s, str) else 'bytes:' + s.decode(),
                  'startzahl': str(startzahl(s)),
                  'random': [bits_d(z.random()) for _ in range(5)], 'bits32': [z.getrandbits(32) for _ in range(3)],
                  'gauss': [bits_d(z.gauss()) for _ in range(3)]})
    return R


def lauf_zustand(voll=False):
    z = Zufall(7)
    for _ in range(1001):     # ungerade, damit die zweite Gaußzahl noch aufgehoben ist
        z.gauss()
    s = z.getstate()
    nach = [bits_d(z.gauss()) for _ in range(50)] + [z.randint(1, 6) for _ in range(50)]
    z2 = Zufall(0)
    z2.setstate(json.loads(json.dumps(s)))
    nach2 = [bits_d(z2.gauss()) for _ in range(50)] + [z2.randint(1, 6) for _ in range(50)]
    assert nach == nach2, 'Zustand laden ergibt nicht dieselben Zahlen'
    erg = {'sha256': hashlib.sha256(zustand_text(s).encode()).hexdigest(), 'gauss_aufgehoben': s['gauss'] is not None,
           'danach_sha256': hashlib.sha256(json.dumps(nach).encode()).hexdigest(), 'erste': nach[:3]}
    return erg, {'stand': s, 'danach': nach}


def lauf_ln():
    R = [bits_d(ln(x)) for x in LN_WERTE]
    schlimmster = max(abs(ln(x) - math.log(x)) / max(1e-300, abs(math.log(x))) for x in LN_WERTE if x != 1.0)
    assert schlimmster < 1e-14, f'ln zu ungenau {schlimmster}'
    return R


def lauf(voll=False):
    zustand, datei = lauf_zustand(voll)
    return {'aufrufe': [lauf_aufruf(n, a, f, voll) for n, a, f in AUFRUFE], 'start': lauf_start(),
            'zustand': zustand, 'ln': lauf_ln()}, datei


if __name__ == '__main__':
    voll = '--voll' in sys.argv
    t = time.perf_counter()
    erg, zdatei = lauf(voll)
    dt = time.perf_counter() - t
    if '--json' in sys.argv or voll:
        ausgabe = {'probe': 'zufall', 'ergebnis': erg, 'zeit_s': round(dt, 4)}
        if voll:
            ausgabe['zustand_datei'] = zdatei        # ganzer Würfelstand aus Python, C# muss ihn laden und weiterwürfeln können
        print(json.dumps(ausgabe, ensure_ascii=False))
    else:
        print('Würfelprobe, %d Würfe je Aufruf' % WUERFE)
        for a in erg['aufrufe']:
            print('  %-24s %6d Werte  %s...' % (a['name'], a['werte'], a['sha256'][:16]))
        print('Zustand speichern und laden: gleich, Gaußzahl aufgehoben: %s' % erg['zustand']['gauss_aufgehoben'])
        print('Zeit %.2f s' % dt)
