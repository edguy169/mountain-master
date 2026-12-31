# Liest Ausgaben von "bergspur --nur X --nr 0 --anzahl 600" und zaehlt Nachtlager, die ohne sichtbaren Grund vor dem Mittag beginnen
# und Gruppen, die bei gutem Wetter mehrere Naechte an derselben Stelle liegen. Aufruf: python3 spiel/red5/e/schlafen.py <Datei> ...
import re, sys
E = re.compile(r'^(\d\d)\.(\d\d)\. (\d\d):(\d\d)\s+(\d+) m (auf|ab) \d+/\d+ (\w+) => (\w+) \| Grenze \d+ En (\d+)(.*)')
for pfad in sys.argv[1:]:
    touren, nr, liste = {}, None, []
    for z in open(pfad, encoding='utf-8'):
        m = re.search(r' Nr (\d+), ', z)
        if m: nr = int(m.group(1)); touren[nr] = []; continue
        m = E.match(z)
        if m and nr is not None: touren[nr].append(m.groups())
    frueh, lang = {}, {}
    for n, es in touren.items():
        serie, hoehe = [], None
        for tag, mon, st, mi, h, ri, lage, wahl, en, rest in es:
            g = re.search(r'Biwak \d+ \([^)]*?h (W\w*)', rest)
            gut = bool(g) and g.group(1) == 'WGut'
            if wahl == 'Biwak' and gut and 3 <= int(st) < 12 and int(en) >= 60: frueh.setdefault(n, []).append(f'{tag}.{mon}. {st}:{mi} {h} m En {en} {lage}')
            if wahl == 'Biwak' and gut:
                if h != hoehe: serie, hoehe = [], h
                serie.append(f'{tag}.{mon}.')
                if len(set(serie)) >= 2 and len(set(serie)) > len(set(lang.get(n, ([], None))[0])): lang[n] = (list(serie), h)
            else: serie, hoehe = [], None
    print(f'{pfad.split("spur_")[-1]}: {len(touren)} Touren; Nachtlager bei gutem Wetter mit Kraft ab 60 zwischen 3 und 12 Uhr in {len(frueh)} Touren; '
          f'zwei oder mehr Tage gut Wetter an derselben Stelle in {len(lang)} Touren, drei oder mehr in {sum(len(set(v[0])) >= 3 for v in lang.values())}')
    for n, v in list(frueh.items())[:3]: print(f'   frueh Nr {n}: {v[0]}')
    for n, v in sorted(lang.items(), key=lambda x: -len(set(x[1][0])))[:3]: print(f'   lang  Nr {n}: {len(set(v[0]))} Tage auf {v[1]} m ({v[0][0]} bis {v[0][-1]})')
