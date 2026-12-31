#!/usr/bin/env python3
"""Erzeugt aus dem Programm alle Stellen der Karriere, die eine Bestandssorte ändern."""
import os, re, sys
W = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..', 'kern', 'Karriere'))
SORTEN = {
    'Geld': r'(\bBuche|\bZahle|\bMuss|\bBekomme)\(',
    'Schulden': r'Kredite\.(Add|Remove|Insert)|RatenOffen *(\+|-)?=[^=]|\.Bezahlt *(\+\+|=[^=])',
    'Vertrag': r'\.(Rest|Vorgriff|Fixum|Beitrag) *(\+|-)?=[^=]|Topf\.(Add|Remove|Clear)|\.(Lege|Nimm)\(|_vertraege(\.Remove|\[)',
    'Ausruestung': r'Sachen\.(Add|Remove|Insert|Clear)|\bBekommt\(|\bVerliert\(|Stuecke?\.(Add|Remove)',
    'Urlaub': r'UrlaubWeg|Frei\.(Add|Remove)|MeldeAn\(|GibZurueck\(|NurZurueck\(',
    'Plaetze': r'Fahrten\.(Dazu|Heraus|SageAb|Plane)\(|Leute\.(Add|Remove)\(',
    'Leute': r'Bestand\.(Neu|Stirbt)\(|\.Stirbt\(|\.Trenne[nt]?\(|ZiehtUm\(',
}
KOPF = re.compile(r'^\s*(?:(?:public|private|internal|protected|static|override|partial|virtual|sealed)\s+)*(?:void|bool|int|double|string|[A-Z][\w<>\[\]?,]*|\([^)]*\)\??)\s+([A-ZÄÖÜ]\w*)\s*\(')
EREIGNIS = re.compile(r'(Auf<\w+>|Faellig\("[^"]+"|BeiAntwort\("[^"]+"|Biete\("[^"]+")')
def methode(z, i):
    m = EREIGNIS.search(z[i])
    if m: return m.group(1)
    for j in range(i, -1, -1):
        s = z[j]
        m = KOPF.match(s)
        if m and not s.rstrip().endswith(';') or m and '=>' in s: return m.group(1)
        if j < i:
            e = EREIGNIS.search(s)
            if e and s.startswith('        ') : return e.group(1)
    return '?'
def stellen():
    for d, _, fs in sorted(os.walk(W)):
        for f in sorted(fs):
            if not f.endswith('.cs') or 'Platzhalter' in d: continue
            p = os.path.join(d, f); z = open(p, encoding='utf-8-sig').read().split('\n')
            for sorte, r in SORTEN.items():
                for i, s in enumerate(z):
                    t = s.strip()
                    if t.startswith('//') or not re.search(r, s): continue
                    if re.match(r'(public|private|internal|protected)\s+[\w<>\[\]?]+\s+(Buche|Zahle|Muss|Bekomme|Lege|Nimm|Bekommt|Verliert|MeldeAn|GibZurueck|NurZurueck|ZiehtUm|Stirbt)\(', t): continue
                    yield sorte, os.path.relpath(p, W), i + 1, methode(z, i), t
if __name__ == '__main__':
    for x in stellen(): print('\t'.join(map(str, x))[:400])
