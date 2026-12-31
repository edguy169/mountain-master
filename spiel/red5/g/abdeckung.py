#!/usr/bin/env python3
"""Welche Stellen aus Teil A liefen in den Spielen? Aufruf: abdeckung.py stellen.tsv lauf1.xml ..."""
import sys,xml.etree.ElementTree as ET,collections
hit=set(); da=set()
for f in sys.argv[2:]:
    try: it=ET.iterparse(f,events=('end',))
    except OSError: continue
    for _,e in it:
        if e.tag=='class':
            fn=e.get('filename').replace('\\','/')
            if '/spiel/kern/' in fn:
                rel=fn.split('/spiel/kern/')[1]
                for l in e.iter('line'):
                    da.add((rel,int(l.get('number'))))
                    if l.get('hits')!='0': hit.add((rel,int(l.get('number'))))
            e.clear()
for z in open(sys.argv[1],encoding='utf-8'):
    k=z.rstrip('\n').split('\t')
    rel,nr=k[1],int(k[2])
    stand='gelaufen' if (rel,nr) in hit else 'nie gelaufen' if (rel,nr) in da else 'keine eigene Zeile'
    print(f'{k[0]}\t{stand}\t{k[3]}\t{k[4]}')
