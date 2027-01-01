#!/usr/bin/env python3
"""Lesefassung von Liste 3: je Geschehnis eine Kopfzeile mit dem, was das Programm darüber sagt, darunter Nummer, Bedingung, Satz.
Aufruf: liste3_lesen.py <Wurzel> <saetze.tsv>"""
import sys,re,glob,collections
w=sys.argv[1]
src=''.join(open(f,encoding='utf-8').read() for f in glob.glob(f'{w}/spiel/kern/**/*.cs',recursive=True) if '/bin/' not in f and '/obj/' not in f)
besch={m.group(1):m.group(2) for m in re.finditer(r'new\("((?:berg|abenteuer)\.[a-z_0-9]+)",[^\n]*?"([^"]*)"\)',src)}
kurz={'person=er':'E','person=du':'D','person=dich':'DICH','spricht=True':'S'}
alt=None
for z in open(sys.argv[2],encoding='utf-8'):
    n,datei,k,c,t=z.rstrip('\n').split('\t')
    g=re.sub(r'(_\d+|\.\d+)$','',k)
    if g!=alt: print(f'== {g}  ({besch.get(g,"")})');alt=g
    c=' '.join(kurz.get(x,x) for x in c.split(';') if x)
    print(f'{n}{" ["+c+"]" if c else ""} {t}')
