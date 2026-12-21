"""Pruefung 8: Nebengipfel, doppelt_von, doppelte Routenkennungen. Nur lesen."""
from laden import *
import collections
inl={}
for n in LISTEN:
    for i in parse(n)[0]: inl[zid(i['pfad'])]=i
# doppelt_von
for zi,e in ziel.items():
    z=e[0][1]
    if 'doppelt_von' in z:
        h=z['doppelt_von']
        print('DOPPELT',zi,'->',h,'| selbst in Liste:',zi in inl,'| Haupt in Liste:',h in inl,'| routen eigen',len(routen.get(zi,[])),'Haupt',len(routen.get(h,[])), 'Haupt-Listenzahl', inl[h]['n'] if h in inl else None)
        a={r['id'] for r in routen.get(zi,[])}; b={r['id'] for r in routen.get(h,[])}
        print('   gleiche Routen-IDs',a&b, [r['name'] for r in routen.get(zi,[])])
# route ids doppelt
rid=collections.defaultdict(list)
for zi,rs in routen.items():
    for r in rs: rid[r['id']].append(zi)
print('Routen-IDs unter mehreren Zielen:',{k:v for k,v in rid.items() if len(v)>1})
# Ziele mit Eintraegen in routen.json, aber in keiner Liste
inlist=set(inl)
print('Ziele mit routen.json-Eintraegen und ohne Listenplatz:')
for zi,rs in routen.items():
    if zi not in inlist and rs:
        e=ziel.get(zi); z=e[0][1] if e else {}
        print('  ',zi,len(rs),'massiv',e[0][0] if e else None,{k:v for k,v in z.items() if k in('doppelt_von','nebengipfel_von','gestrichen')})
print('routen.json-Schluessel nicht in massivliste:',[k for k in routen if k not in ziel])
# Ziele in massivliste ohne Listenplatz
miss=[(zi,e[0][0],e[0][1]['name'],{k:v for k,v in e[0][1].items() if k in('doppelt_von','nebengipfel_von','gestrichen')}) for zi,e in ziel.items() if zi not in inlist]
print('Ziele der massivliste ohne Listenplatz:',len(miss))
c=collections.Counter()
for zi,nr,nm,fl in miss:
    c[('doppelt' if 'doppelt_von' in fl else 'gestr' if 'gestrichen' in fl else 'neben' if 'nebengipfel_von' in fl else 'sonst')]+=1
print(c)
for zi,nr,nm,fl in miss:
    if not fl and not zi.startswith('NEBEN_'): print('   OHNE Marke',nr,zi)
print(collections.Counter(zi.split('_')[0] for zi,_,_,_ in miss))
