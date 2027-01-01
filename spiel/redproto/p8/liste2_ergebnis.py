#!/usr/bin/env python3
"""Gibt jeder Zeile von Liste 2 ein Ergebnis.
Aufruf: liste2_ergebnis.py <Wurzel> <ereignisse.tsv> <texte.tsv> <ohne_abruf.tsv> tour=<dateien,…> expedition=<…> abenteuer=<…>"""
import sys,collections,re
w,ev,tx,ohne=sys.argv[1:5]
beim=collections.Counter();gesagt=collections.Counter();gezeigt=set()   # gezeigt: jede Kennung, zu der je ein Satz kam
for arg in sys.argv[5:]:
    art,fs=arg.split('=')
    E=[];T=collections.defaultdict(set);D=[];S=collections.defaultdict(set)
    for f in fs.split(','):
        for z in open(f,encoding='utf-8'):
            p=z.rstrip('\n').split('\t')
            if p[0] in('S','T'): gezeigt.add(p[3])
            if p[0]=='E':E.append(p)
            elif p[0]=='T':T[p[1]].add(p[3])
            elif p[0]=='S':S[(p[1],int(p[2]))].add(p[3])
            elif p[0]=='D':D.append(p)
    if art=='tour':          # je Tour: Geschehnis beim Spieler, Satz dazu im Tagebuch
        for l,k in {(p[1],p[3]) for p in E if p[4]=='alle' or '1' in p[4].split(',')}:
            beim[(art,k)]+=1; gesagt[(art,k)]+= k in T[l]
    elif art=='expedition':  # D = selbst miterlebt
        for p in D:
            beim[(art,p[3])]+=1; gesagt[(art,p[3])]+= p[3] in S[(p[1],int(p[2]))]
    else:
        for p in E:
            if p[4]=='meine':
                beim[(art,p[3])]+=1; gesagt[(art,p[3])]+= p[8]=='Satz'
# Fälle mit 0 Sätzen, von Hand nachgesehen
hand={'berg.pendel_hinueber':('stimmt','andere Sätze zum Pendel stehen an seiner Stelle (Szenenfolge.cs, Verdraengt)'),
 'berg.beinahe':('stimmt','wird durch sturz_gehalten ersetzt; am Tourende bewusst weggelassen'),
 'berg.verschweigt':('stimmt','bei den 3 Fällen schwieg ein anderer, davon soll man nichts wissen'),
 'berg.freie_hand':('Verdacht','1 Fall, am selben Tag Tod und Gipfel, Platz für 4 Sätze war voll'),
 'berg.leiter_sagt_ja':('Verdacht','1 Fall, am selben Tag Tod und Gipfel, Platz für 4 Sätze war voll'),
 'berg.rueckweg':('Fund F8','wird am Tourende immer gestrichen'),
 'berg.depot':('Fund F9','wird nirgends ausgelöst')}
import json,os
blob=open('/tmp/alle_en.txt').read().lower() if os.path.exists('/tmp/alle_en.txt') else ''   # alle Texte aus den Klickläufen
berg=json.load(open(f'{w}/spiel/texte/berg.en.json'))
def auf_dem_schirm(k):
    vs=[]
    for a,v in berg.items():
        if a==k and isinstance(v,dict) and 'text' not in v: vs+=v.values()
        elif a.startswith((k+'_',k+'.')) and a[len(k)+1:].isdigit(): vs.append(v)
    for v in vs:
        t=max(re.split(r'\{\w+\}',v if isinstance(v,str) else v['text']),key=len).lower()
        if len(t)>14 and t in blob: return True
    return False
zahl=collections.Counter()
print('kennung\ttour gesagt/beim Spieler\texpedition\tabenteuer\tabrufstelle\tergebnis\tgrund')
for z in open(ev):
    p=z.rstrip('\n').split('\t'); k=p[0]; wo=p[4] if len(p)>4 else ''
    sp=[f"{gesagt[(a,k)]}/{beim[(a,k)]}" if beim[(a,k)] else '-' for a in ('tour','expedition','abenteuer')]
    b=sum(beim[(a,k)] for a in ('tour','expedition','abenteuer'));g=sum(gesagt[(a,k)] for a in ('tour','expedition','abenteuer'))
    if k in hand: erg,grund=hand[k]
    elif g: erg,grund='stimmt',''
    elif k in gezeigt: erg,grund='stimmt','Satz in den Läufen gezeigt (der Erzähler bildet das Geschehnis selbst)'
    elif auf_dem_schirm(k): erg,grund='stimmt','Satz in den Klickläufen auf dem Schirm'
    elif b: erg,grund='Verdacht','vorgekommen, nie ein Satz'
    else: erg,grund='Verdacht','Abrufstelle da, in keinem Lauf beim Spieler vorgekommen'
    zahl[erg.split()[0]]+=1
    print('\t'.join([k]+sp+[wo,erg,grund]))
print('# Ereignisse',dict(zahl),file=sys.stderr)
kein={p[2] for p in (z.rstrip('\n').split('\t') for z in open(ohne)) if p[3]=='kein Abruf'}
zahl=collections.Counter()
with open('/tmp/l2/teil_b_erg.tsv','w') as o:
    o.write('schluessel\tabruf\tin Läufen gesehen\tergebnis\ttext\n')
    for z in open(tx):
        k,wie,gez,v=z.rstrip('\n').split('\t')
        if k.startswith('expedition.marsch') or k.startswith('expedition.wahl_'): erg='Verdacht (Anmarsch gibt es im Prototyp nicht, Text liegt für später bereit)'
        elif k in kein: erg='Fund F10 (wird nirgends abgerufen)'
        elif k.startswith('berg.depot'): erg='Fund F9'
        elif wie=='nirgends': erg='Fund'
        else: erg='stimmt' if gez=='ja' else 'stimmt (Abrufstelle da, in keinem Lauf sicher gesehen)'
        zahl[erg.split(' (')[0]]+=1
        o.write('\t'.join([k,wie,gez,erg,v])+'\n')
print('# Texte',dict(zahl),file=sys.stderr)
