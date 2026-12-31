"""RED5-D, "wo noch" zur Art 26: öffentliche Methoden im Kern (ohne Karriere und Kindheit), die im Spiel niemand aufruft. Liest nur."""
import os, re, collections
def quellen(w):
    for d, _, fs in os.walk(w):
        if '/bin' in d or '/obj' in d: continue
        for f in fs:
            if f.endswith('.cs'): yield os.path.join(d, f)
def nackt(p): return re.sub(r'//[^\n]*|"(?:\\.|[^"\\\n])*"', ' ', open(p, encoding='utf-8-sig').read())
alle = {p: nackt(p) for w in ('kern', 'kern.tests') for p in quellen(w)}
for d in ('oberflaeche', '.'):
    for f in os.listdir(d):
        if f.endswith('.cs'): alle[os.path.join(d, f)] = nackt(os.path.join(d, f))
spiel = collections.Counter(w for p, s in alle.items() if not p.startswith('kern.tests') for w in re.findall(r'\b\w+\b', s))
probe = collections.Counter(w for p, s in alle.items() if p.startswith('kern.tests') for w in re.findall(r'\b\w+\b', s))
DEF = re.compile(r'^\s*public (?:static )?(?!class|record|struct|enum|interface|override|abstract|delegate|event|const)[\w<>\[\]?, ]+?\s+(\w+)\s*(?:<\w+>)?\(', re.M)
defs = collections.defaultdict(list)
for p, s in alle.items():
    if p.startswith('kern/') and 'Karriere' not in p and 'Kindheit' not in p:
        for m in DEF.finditer(s): defs[m[1]].append(f'{p[5:]}:{s[:m.start(1)].count(chr(10)) + 1}')
aus = sorted((v[0], n, probe[n]) for n, v in defs.items() if spiel[n] == len(v))
print('öffentliche Methodennamen', len(defs), ', ohne Aufruf im Spiel', len(aus))
for ort, n, t in aus: print(f'  {ort}  {n}  (in Prüfungen: {t})')
