"""RED5-D, Art 31: Prüfungen ohne jede Behauptung, mit Behauptung nur unter 'if', oder mit sehr weiten Grenzen. Liest nur."""
import os, re, sys
wurzel = sys.argv[1] if len(sys.argv) > 1 else 'spiel/kern.tests'
alle = []
for w, _, fs in os.walk(wurzel):
    if any(x in w for x in ('/bin', '/obj', 'Karriere', 'Kindheit')): continue
    for f in fs:
        if not f.endswith('.cs'): continue
        roh = open(os.path.join(w, f), encoding='utf-8-sig').read()
        # Texte und Bemerkungen ausblenden, damit die Klammern zaehlbar bleiben
        s = re.sub(r'//[^\n]*|/\*.*?\*/|@"(?:""|[^"])*"|\$?"(?:\\.|[^"\\\n])*"|\'(?:\\.|[^\'\\\n])\'', lambda m: re.sub(r'[^\n]', ' ', m[0]), roh, flags=re.S)
        for m in re.finditer(r'\[Pruefung[^\]]*\]\s*(?:public|internal)?\s*(?:static)?\s*[\w<>\[\]]+\s+(\w+)\s*\(', s):
            i = s.index('(', m.start(1)); d = 0
            while True:                       # Klammer der Parameter zu
                d += {'(': 1, ')': -1}.get(s[i], 0); i += 1
                if d == 0: break
            j = i
            while s[j] not in '{=': j += 1
            if s[j] == '{':
                d, k = 0, j
                while True:
                    d += {'{': 1, '}': -1}.get(s[k], 0); k += 1
                    if d == 0: break
            else:
                k = s.index(';\n', j) + 1
            alle.append((os.path.relpath(os.path.join(w, f), wurzel), m.start(), m.group(1), s[j:k]))
HILFE = re.compile(r'^[ \t]*(?:(?:public|private|internal|protected|static|async)[ \t]+)+[^=\n(]*?(?:\([^()\n]*\)[ \t]+)?\b(\w+)[ \t]*(?:<[\w, ]+>)?\(', re.M)
def _rumpf(s, i):
    d = 0
    while i < len(s):                  # Klammer der Parameter zu
        d += {'(': 1, ')': -1}.get(s[i], 0); i += 1
        if d == 0: break
    while i < len(s) and s[i] not in '{=;': i += 1
    if s[i:i+2] == '=>': return s[i:s.find(';\n', i) + 1]
    d, k = 0, i
    while k < len(s):
        d += {'{': 1, '}': -1}.get(s[k], 0); k += 1
        if d == 0: break
    return s[i:k]
helfer = {}
for w, _, fs in os.walk(wurzel):
    if any(x in w for x in ('/bin', '/obj')): continue
    for f in fs:
        if f.endswith('.cs'):
            t = open(os.path.join(w, f), encoding='utf-8-sig').read()
            t = re.sub(r'//[^\n]*|"(?:\\.|[^"\\\n])*"', ' ', t)
            for m in HILFE.finditer(t): helfer.setdefault(m[1], []).append(_rumpf(t, m.end() - 1))
pruefend = set()
DIREKT = re.compile(r'\bIst\.|PruefungFehlt|PruefungFaelltAus|\bthrow new')
WORT = re.compile(r'\b(\w+)\s*(?:<\w+>)?\(')
rufe = {n: set().union(*(set(WORT.findall(r)) for r in rs)) for n, rs in helfer.items()}
pruefend = {n for n, rs in helfer.items() if any(DIREKT.search(r) for r in rs)}
for _ in range(6): pruefend |= {n for n in helfer if rufe[n] & pruefend}
BEH = re.compile(r'\bIst\.|Pruefung(Fehlt|FaelltAus)|\bthrow\b|\bAssert')
aufruf = re.compile(r'\b(%s)\s*(?:<\w+>)?\(' % '|'.join(pruefend - {n for _, _, n, _ in alle}))
ohne = [(a, n) for a, _, n, b in alle if not BEH.search(b) and not aufruf.search(b)]
print('Prüfungen gesamt', len(alle))
print('Ohne eigene Behauptung im Rumpf', len(ohne))
for a, n in ohne: print(' ', a, n)
weit = []
for a, _, n, b in alle:
    for z in b.split('\n'):
        if re.search(r'Ist\.Wahr\([^,]*(>\s*0\b|>=\s*0\b|>=\s*1\b|\.Count\s*>\s*0|\.Any\()', z) and b.count('Ist.') <= 1: weit.append((a, n, z.strip()[:150])); break
print('Nur eine Behauptung, und die ist "mehr als nichts"', len(weit))
for x in weit: print(' ', *x)
