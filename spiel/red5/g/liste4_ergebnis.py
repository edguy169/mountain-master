#!/usr/bin/env python3
"""Verbindet die Zeilen aus liste4_zahlen.py mit den Urteilen und zählt. Aufruf im Wurzelordner: liste4_ergebnis.py"""
import subprocess,collections
def lauf(extra,urteile,aus):
    z=subprocess.run(['python3','spiel/red5/g/liste4_zahlen.py','konzept/Konzept_v455.txt']+extra,capture_output=True,text=True).stdout.rstrip('\n').split('\n')
    u={}
    for l in open(urteile,encoding='utf-8'):
        l=l.rstrip('\n')
        if not l or l.startswith('#'): continue
        r,e,g=l.split('|',2); a,_,b=r.partition('-')
        for i in range(int(a),int(b or a)+1): u[i]=(e,g)
    c=collections.Counter()
    with open(aus,'w',encoding='utf-8') as f:
        for x in z:
            t=x.split('\t'); e,g=u.get(int(t[0]),('OFFEN',''))
            if e=='S': k='stimmt'
            elif e.startswith('F'): k='Fund '+e
            elif 'gehört zu' in g or 'nur in der Karriere' in g: k='gehört nicht dazu'
            elif e=='V': k='nicht geprüft'
            else: k='OFFEN'
            c[k if not k.startswith('Fund') else 'Fund']+=1
            f.write('\t'.join([t[0],t[1],t[3],k,g,t[4]])+'\n')
    print(aus,len(z),dict(c))
lauf([], 'spiel/red5/g/liste4_urteile.txt','spiel/red5/g/liste4_zeilen.tsv')
lauf(['koerper'],'spiel/red5/g/liste4_urteile_koerper.txt','spiel/red5/g/liste4_zeilen_koerper.tsv')
