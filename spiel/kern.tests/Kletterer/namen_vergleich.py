"""Python-Seite der Namensprobe: benutzt die unveränderte Vorlage verfahren/spiel/namen.py. Gegenstück: NamenProbe.cs."""
import sys, json, time, math, hashlib, pathlib
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[3] / 'verfahren/spiel'))
import namen as P

ECHT = ['Reinhold Messner', 'Hermann Buhl', 'Edmund Hillary', 'Toni Kurz', 'Toni Berger', 'Wanda Rutkiewicz', 'Jerzy Kukuczka', 'Peter Habeler', 'Müller Jürgen', 'Šime Žagar']


def h(zeilen):
    return hashlib.sha256('\n'.join(zeilen).encode()).hexdigest()


def lauf(voll=False):
    anteile, kulturen, namen, erste = [], [], [], []
    vergeben = set()
    z = 0
    for land, orte in P.N['heimat'].items():
        for ort in orte:
            for jahr in (1963, 1975, 1993, 2020):
                a = P.anteile(land, ort, jahr)
                anteile.append(land + '|' + ort + '|' + str(jahr) + '|' + ','.join(f'{k}={math.floor(a[k] * 1000000 + 0.5)}' for k in sorted(a)))
            for i in range(30):
                z += 1
                geboren = 1925 + (i * 3) % 70
                k = P.kultur(z, land, ort, geboren)
                n = P.name(z, k, i % 6 == 5, geboren, land, vergeben)
                vergeben.add(n)
                kulturen.append(k)
                namen.append(n)
        if voll:
            erste.extend(namen[-3:])
    for i in range(1200):                       # viele Sherpas: Doppelnamen und volle Listen
        n = P.name(100000 + i, 'SHERPA', i % 5 == 0, 1945, 'NEPALESE', vergeben)
        vergeben.add(n)
        namen.append(n)
    for i in range(300):                        # Kinder erben den Nachnamen
        namen.append(P.name(200000 + i, 'DEUTSCH', i % 2 == 0, 1970, 'GERMAN', (), 'Berger'))
    erg = {'anteile': h(anteile), 'kulturen': h(kulturen), 'namen': h(namen), 'anzahl': len(namen), 'echt': [P.echt(x) for x in ECHT]}
    if voll:
        erg['erste'] = erste
    return erg


if __name__ == '__main__':
    t = time.perf_counter()
    erg = lauf('--voll' in sys.argv)
    print(json.dumps({'probe': 'namen', 'ergebnis': erg, 'zeit_s': round(time.perf_counter() - t, 4)}, ensure_ascii=False))
