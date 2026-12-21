"""Pruefung 1 und 4: Vollstaendigkeit, Doppelte, Pfade. Nur lesen."""
from laden import *
import collections
alle=[]; sk_all={}
for n in LISTEN:
    it,sk,bk=parse(n); alle+=it
    for k,v in sk.items(): sk_all.setdefault(k,[]).append((n,v))
print('Eintraege je Liste', collections.Counter(i['liste'] for i in alle))
bad=[i for i in alle if i['haken']=='?']; print('nicht lesbare Zeilen',len(bad), bad[:3])
# Stuecke
fehl=[s for s in stuecke if s not in sk_all]; print('Stuecke in keiner Liste:',fehl)
dop={k:[x[0] for x in v] for k,v in sk_all.items() if len(v)>1}; print('Stuecke in mehreren Listen/mehrfach:',dop)
print('Stuecke in Liste aber nicht in karten.json:',[k for k in sk_all if k not in stuecke])
# Ziele je Stueck
cnt=collections.Counter((i['stueck'],zid(i['pfad'])) for i in alle)
print('Doppelte (Stueck,Ziel):',[k for k,v in cnt.items() if v>1])
bylz=collections.defaultdict(list)
for i in alle: bylz[zid(i['pfad'])].append((i['liste'],i['stueck']))
print('Ziele in mehreren Stuecken:',{k:v for k,v in bylz.items() if len(v)>1})
for s,st in stuecke.items():
    if s not in sk_all: continue
    inl=[zid(i['pfad']) for i in alle if i['stueck']==s]
    soll=st['ziele']
    # karten.json ziele sind IDs; NEU ziele?
    fe=[z for z in soll if z not in inl]; ue=[z for z in inl if z not in soll]
    if fe or ue: print('STUECK',s,st['name'],'| fehlt in Liste:',fe,'| zuviel in Liste:',ue)
