# Art 13: zeigt aus "verlaeufe" die schnellsten, langsamsten, toedlichsten und 5 zufaellige Touren je Messberg in Kurzform.
# Aufruf: python3 spiel/red5/e/kurzspur.py <verlaeufe-Ausgabe> <Ordner mit spur_<berg>.txt> <berg>
import re, sys, random
verl, ordner, berg = sys.argv[1:4]
wahl, an = {}, False
for z in open(verl, encoding='utf-8'):
    if z.startswith('== '): an = z.startswith(f'== {berg}:'); continue
    m = re.match(r' (schnellste oben|langsamste|toedlichste): (.*)', z)
    if an and m:
        for n in re.findall(r'Nr (\d+):', m.group(2))[:5]: wahl.setdefault(int(n), m.group(1)[:4])
touren, nr = {}, None
for z in open(f'{ordner}/spur_{berg}.txt', encoding='utf-8'):
    m = re.search(r' Nr (\d+), Können ([\d/]+)', z)
    if m: nr = int(m.group(1)); touren[nr] = [z.strip().split(' Nr ')[1].split(', Plan')[0], [], '']; continue
    m = re.match(r'\s+\* (\d\d)\.\d\d\.\s+([\d.]+)\s+(\d+) m berg\.(\S+)', z)
    if m and nr is not None and not m.group(4).startswith(('wird_', 'murrt', 'platz_erreicht', 'wird')): touren[nr][1].append((m.group(1), float(m.group(2)), m.group(3), m.group(4)))
    if z.startswith('oben ') and nr is not None: touren[nr][2] = z.strip()
rnd = random.Random(5)
for n in rnd.sample([x for x in sorted(touren) if x not in wahl and len(touren[x][1]) > 1], 5): wahl[n] = 'zufa'
for n, art in wahl.items():
    kopf, ev, ende = touren[n]
    aus, letzt = [], None
    for tag, uhr, h, k in ev:
        if (k, h) == letzt: continue
        letzt = (k, h); aus.append(f'{tag}/{uhr:.0f} {h} {k}')
    if len(aus) > 22: aus = aus[:11] + [f'... {len(aus)-20} ...'] + aus[-9:]
    print(f'[{art}] {kopf} | ' + '; '.join(aus) + f' | {ende[:90]}')
