# Liest Ausgaben von "Lauf tour" (eine ganze Tour mit Texten) und zaehlt seltsame Angebote. Aufruf: python3 spiel/red5/e/angebote.py <Datei> ...
import re, sys, collections
n = collections.Counter(); bsp = {}
def merk(k, pfad, nr):
    n[k] += 1; bsp.setdefault(k, []).append(f'{pfad.split("/")[-1]} [{nr}]')
for pfad in sys.argv[1:]:
    text = open(pfad, encoding='utf-8').read()
    for block in re.split(r'\n(?=\[\d+\] )', text):
        m = re.match(r'\[(\d+)\] ', block)
        if not m: continue
        nr = m.group(1); n['Fragen'] += 1
        opt = re.findall(r'^    - (.+?), etwa (.+?)(?: bis unten)?  \((.+?)\)', block, re.M)
        d = {a: (b, c) for a, b, c in opt}
        for a in ('Weitergehen', 'Hinunterklettern', 'Abseilen'):
            if a in d and 'Schnell durch' in d:
                n['mit Schnell durch'] += 1
                if d[a][0] == d['Schnell durch'][0]: merk('Schnell durch dauert genauso lang', pfad, nr)
    for z in sorted(set(l for l in text.split('\n') if len(l) > 60 and not l.startswith('    -'))):
        k = text.count(z)
        if k >= 4: merk('Satz viermal oder oefter in einer Tour', pfad, f'{k}x {z.strip()[:70]}')
for k, v in n.items(): print(f'{k}: {v}' + ('  z. B. ' + '; '.join(bsp[k][:4]) if k in bsp else ''))
