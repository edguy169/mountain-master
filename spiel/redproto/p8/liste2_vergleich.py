#!/usr/bin/env python3
"""Wie oft kam ein Geschehnis vor (beim Spieler), wie oft stand im selben Schritt ein Satz dazu?
Aufruf: liste2_vergleich.py <Aus.tsv> tour=<dateien,…> expedition=<…> abenteuer=<…>"""
import sys,collections
aus=sys.argv[1]; R={}
for arg in sys.argv[2:]:
    art,fs=arg.split('=')
    E=[];S=collections.defaultdict(set)
    for f in fs.split(','):
        for z in open(f,encoding='utf-8'):
            p=z.rstrip('\n').split('\t')
            if p[0]=='E': E.append(p)
            elif p[0]=='S': S[(p[1],p[3])].add(int(p[2]))
    z=collections.defaultdict(lambda:[0,0,0,0]) # vorgekommen, beim Spieler, Satz gleich, Satz bis 3 Schritte später
    for p in E:
        lauf,schritt,k,wer=p[1],int(p[2]),p[3],p[4]
        x=z[k]; x[0]+=1
        mein = wer in('alle','meine') or (art!='abenteuer' and wer!='andere' and wer!='ungelesen' and '1' in wer.split(',')) 
        if art=='expedition': mein=wer!='ungelesen'
        if not mein: continue
        x[1]+=1; st=S.get((lauf,k),())
        if schritt in st: x[2]+=1
        if any(schritt<=s<=schritt+3 for s in st): x[3]+=1
    R[art]=z
with open(aus,'w') as o:
    o.write('art\tkennung\tvorgekommen\tbeim_spieler\tsatz_gleich\tsatz_bis_3_spaeter\n')
    for art,z in R.items():
        for k,x in sorted(z.items()): o.write('\t'.join([art,k]+[str(v) for v in x])+'\n')
