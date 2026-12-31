#!/usr/bin/env python3
"""Schreibt liste3.tsv: je Satz eine Zeile mit Ergebnis. Aufruf: liste3_ergebnis.py <saetze.tsv> <notizen.tsv> <ziel.tsv>"""
import sys,re
F={'F13':[69,80,503,697,721,809,1541,1559,2117,2126,2149,2341,2381],'F14':[2401],'F15':[383,451],'F16':[2320,2323,2331,2336,2620],'F17':[2731]}
fund={n:f for f,l in F.items() for n in l}
notiz={}
for z in open(sys.argv[2],encoding='utf-8'):
    n,art,t=z.rstrip('\n').split('\t')
    if not (t=='ok' or re.search(r'(^ok|: ok|^Orte: ok)',t)): notiz[int(n)]=t
c={'stimmt':0,'Fund':0,'Verdacht':0}
with open(sys.argv[3],'w',encoding='utf-8') as w:
    w.write('nr\tdatei\tschluessel\tbedingung\tergebnis\tgrund\ttext\n')
    for z in open(sys.argv[1],encoding='utf-8'):
        n,d,k,b,t=z.rstrip('\n').split('\t'); n=int(n)
        e='Fund' if n in fund else 'Verdacht' if n in notiz else 'stimmt'
        c[e]+=1
        w.write('\t'.join([str(n),d,k,b,e,(fund.get(n,'')+' '+notiz.get(n,'')).strip(),t])+'\n')
print(c,sum(c.values()))
