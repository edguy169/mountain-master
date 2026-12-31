#!/usr/bin/env python3
"""Texte, die nur in einer Zuordnung stehen, die niemand abruft (ohne Karriere und Prüfungen).
Aufruf: liste2_ohne_abruf.py <Wurzel>. Liest die Zuordnungen *texte.cs, zählt die Aufrufe je Aufzählung und sucht jeden Schlüssel sonst im Programm."""
import sys,re,glob
w=sys.argv[1]
# Aufzählungen, die außerhalb von Karriere wirklich an Schluessel() gegeben werden (von Hand je Aufrufstelle nachgesehen, Befehl:
#   grep -rnoP "\w+texte\.(Schluessel|Meinung)\([^;]{0,40}" spiel/kern --include=*.cs | grep -v Karriere)
benutzt={'Expeditionsstand','Tagwerk','Haltegrund','Auswegart','Teamrolle','Was','Lagenart','Nothandlung','HilfeAussicht','Nachtlager','Unterkunft','Zustandsart','Todesursache'}
dateien={f:open(f,encoding='utf-8').read() for f in glob.glob(f'{w}/spiel/kern/**/*.cs',recursive=True) if '/bin/' not in f and '/obj/' not in f and 'Karriere' not in f}
karte=[f for f in dateien if f.endswith('texte.cs')]
def literal(k,ohne):
    for f,c in dateien.items():
        if f not in ohne and f'"{k}"' in c: return f.split('/kern/')[1]
    for f in glob.glob(f'{w}/spiel/oberflaeche/*.js'):
        c=open(f).read()
        if f"'{k}'" in c or f'"{k}"' in c: return f.split('/spiel/')[1]
for f in sorted(karte):
    c=dateien[f]
    felder={n:re.findall(r'"([a-z]+\.[a-z0-9_]+)"',b) for n,b in re.findall(r'private static readonly string\[\] (\w+) =\s*\{(.*?)\};',c,re.S)}
    typen={feld:typ for typ,feld in re.findall(r'string Schluessel\((\w+) \w+\) =>[^\n]*?(\w+)\[\(int\)',c)}
    for feld,keys in felder.items():
        typ=typen.get(feld,'?')
        if typ=='?' or typ in benutzt: continue
        for k in keys:
            sonst=literal(k,karte)
            print('\t'.join([f.split('/kern/')[1],typ,k,'sonst: '+sonst if sonst else 'kein Abruf']))
