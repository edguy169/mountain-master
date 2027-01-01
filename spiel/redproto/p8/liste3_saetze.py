#!/usr/bin/env python3
"""Liste 3: jeder Satz mit seiner Bedingung in einer Zeile. Aufruf: liste3_saetze.py <Wurzel>  (schreibt nach stdout: nummer TAB datei TAB schluessel TAB bedingung TAB text)"""
import sys,json
w=sys.argv[1]; n=0
def zeile(datei,k,c,t):
    global n; n+=1; print('\t'.join([str(n),datei,k,c,t.replace('\n',' ').replace('\t',' ')]))
for datei in ('berg.en.json','abenteuer.en.json'):
    d=json.load(open(f'{w}/spiel/texte/{datei}',encoding='utf-8'))
    def lauf(o,p=''):
        for k,v in o.items():
            if k.startswith('_') or k=='version': continue
            if isinstance(v,str): zeile(datei,p+k,'',v)
            elif 'text' in v: zeile(datei,p+k,';'.join(f'{a}={b if not isinstance(b,list) else "|".join(map(str,b))}' for a,b in v.items() if a!='text'),v['text'])
            else: lauf(v,p+k+'.')
    lauf(d)
d=json.load(open(f'{w}/spiel/texte/en.json',encoding='utf-8'))
def lauf(o,p=''):
    for k,v in o.items():
        if isinstance(v,dict) and 'text' not in v: lauf(v,p+k+'.')
        elif (p+k).startswith('szene.'): zeile('en.json',p+k,'',v if isinstance(v,str) else v['text'])
lauf(d)
