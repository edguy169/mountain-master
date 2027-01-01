#!/usr/bin/env python3
"""Trägt je Regel die zwei Antworten ein. Aufruf mit Zeilen 'K|rechnet|spieler|Nachweis|Notiz' auf der Standardeingabe."""
import sys,os
P=os.path.join(os.path.dirname(os.path.abspath(__file__)),'zeilen.tsv')
z={}
if os.path.exists(P):
    for l in open(P,encoding='utf-8'):
        if l.strip() and not l.startswith('K\t'): t=l.rstrip('\n').split('\t'); z[int(t[0])]=t
for l in sys.stdin:
    if not l.strip(): continue
    t=l.rstrip('\n').split('|'); t+=['']*(5-len(t)); z[int(t[0])]=t[:5]
with open(P,'w',encoding='utf-8') as f:
    f.write('K\trechnet\tspieler\tnachweis\tnotiz\n')
    for k in sorted(z): f.write('\t'.join([str(k)]+z[k][1:])+'\n')
print(len(z),'Zeilen von 338')
