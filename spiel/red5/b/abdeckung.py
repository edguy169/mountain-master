# Zeilenmessung aller Laeufe zusammenlegen. Aufruf: python3 -I abdeckung.py <a.xml> <b.xml> ...
# Gibt je Datei die nie gelaufenen Zeilen und die nie gerufenen Methoden aus (ohne Karriere und Kindheit).
import sys,collections,xml.etree.ElementTree as ET,re
zeilen=collections.defaultdict(int); meth=collections.defaultdict(int); meth_z=collections.defaultdict(set)
for f in sys.argv[1:]:
    for c in ET.parse(f).getroot().iter('class'):
        d=c.get('filename').replace('\\','/')
        if '/spiel/kern/' not in d or any(x in d for x in ('Karriere','Kindheit','/obj/','Lehre')): continue
        d=d.split('/spiel/kern/')[1]
        for m in c.iter('method'):
            k=(d,c.get('name'),m.get('name')+m.get('signature',''))
            for l in m.iter('line'):
                n=int(l.get('number')); h=int(l.get('hits'))
                zeilen[(d,n)]+=h; meth[k]+=h; meth_z[k].add(n)
je=collections.defaultdict(lambda:[0,0])
for (d,n),h in zeilen.items(): je[d][0]+=1; je[d][1]+=(h==0)
ges=sum(a for a,b in je.values()); nie=sum(b for a,b in je.values())
print(f'# Zeilen gesamt {ges}, nie gelaufen {nie} ({100*nie/ges:.1f} %), Dateien {len(je)}')
print('## Dateien mit den meisten nie gelaufenen Zeilen')
for d,(a,b) in sorted(je.items(),key=lambda x:-x[1][1])[:40]: print(f'{b:5} von {a:5}  {d}')
print('## Nie gerufene Methoden (ab 3 Zeilen)')
for k,h in sorted(meth.items()):
    if h==0 and len(meth_z[k])>=3: print(f'{k[0]}:{min(meth_z[k])}  {len(meth_z[k]):3} Z  {k[1].split(".")[-1]}.{k[2].split("(")[0]}')
