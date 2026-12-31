"""Liste 5: jede Stelle unter spiel/kern/Karriere, die einen Fehler abfaengt oder Fehlendes ersetzt.
Aufruf aus der Wurzel. Schreibt liste5.tsv (Datei, Zeile, Muster, Text)."""
import re, pathlib
base = pathlib.Path('spiel/kern/Karriere')
muster = [
 ('faengt', r'\bcatch\b'),
 ('ersatz', r'\?\?|GetValueOrDefault|OrDefault\('),
 ('fehlt', r'TryGetValue|TryGetProperty|TryParse|=> *null;'),
 ('sonst', r'\b_ *=> '),
 ('still', r'(is null|is not \{|== null|TryGetValue\()[^;]*\)\s*(return|continue)\b'),
]
rows = []
for f in sorted(base.rglob('*.cs')):
    for i, l in enumerate(f.read_text(encoding='utf-8-sig').split('\n'), 1):
        t = l.strip()
        if t.startswith('//'): continue
        code = re.split(r'\s//\s', t)[0]
        m = [n for n, p in muster if re.search(p, code)]
        if m: rows.append((str(f.relative_to(base)), i, '+'.join(m), code))
pathlib.Path('spiel/redwm/g/liste5.tsv').write_text(''.join(f'{a}\t{b}\t{c}\t{d}\n' for a,b,c,d in rows))
from collections import Counter
print(len(rows), 'Zeilen', Counter(x for r in rows for x in r[2].split('+')))
print(sum(min(len(r[3]),170)+30 for r in rows), 'Zeichen')
