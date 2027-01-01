#!/usr/bin/env python3
"""Liste 4: jeder Absatz (oder Tabellenblock) des Konzepts mit einer Zahl, in den Teilen zu Tour, Expedition und Abenteuer.
Aufruf: liste4_zahlen.py <Konzept.txt> [koerper]   Ausgabe: nr TAB erste Zeile TAB letzte Zeile TAB Überschrift TAB Text"""
import re,sys
L=open(sys.argv[1],encoding='utf-8').read().split('\n')
BEREICH=[(3163,5063),(5496,10855),(13354,15467),(18699,19922)]
# Zweiter Lauf mit "koerper": Fähigkeiten, Eigenschaften, Verletzungen und Krankheiten (Kapitel 2) und Anreise
if len(sys.argv)>2: BEREICH=[(66,1408),(2861,3162)]
def zahl(s):
    s=re.sub(r'\b[PSD]\s?\d+(\.\d+)*\b','',s); s=re.sub(r'§\s?[\d.]+( (bis|und) [\d.]+)*','',s); s=re.sub(r'daten/\S+','',s)
    return re.search(r'\d',s) is not None or re.search(r'\b(zwei|drei|vier|fünf|sechs|sieben|acht|neun|zehn|zwölf|halb|Hälfte|Drittel|Viertel|doppelt|dreimal)\b',s) is not None
kopf=''; n=0; block=[]
def raus():
    global n,block
    if block:
        t=' '.join(re.sub(r'\s{2,}',' | ',x.strip()) for _,x in block)
        if zahl(t): n+=1; print(n,block[0][0],block[-1][0],kopf,t,sep='\t')
    block=[]
for i,l in enumerate(L,1):
    s=l.replace('\f','')
    if re.match(r'^\s+\d+ / \d+\s*$',s): continue
    if not any(a<=i<=b for a,b in BEREICH): raus(); continue
    if s.strip()=='': continue_ = True; 
    if s.strip()=='': raus(); continue
    if 2<len(s)<70 and not s.startswith(' ') and '   ' not in s and i>1 and L[i-2].strip()=='' and not re.search(r'[.,;:]$',s) and s[0].isupper(): raus(); kopf=s; continue
    if s.lstrip().startswith('•'): raus()
    block.append((i,s))
raus()
