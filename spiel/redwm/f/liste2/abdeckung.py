#!/usr/bin/env python3
"""Liest die Abdeckung (cobertura) und sagt je Zeile aus stellen.tsv, wie oft sie in den Läufen ausgeführt wurde."""
import sys, collections, xml.etree.ElementTree as ET
hits = collections.Counter()
for datei in sys.argv[1:]:
    for c in ET.parse(datei).getroot().iter('class'):
        f = c.get('filename', '')
        if '/kern/Karriere/' not in f: continue
        f = f.split('/kern/Karriere/')[1]
        for l in c.iter('line'): hits[(f, int(l.get('number')))] += int(l.get('hits'))
for z in open('stellen.tsv').read().splitlines():
    a = z.split('\t')
    print(f"{a[1]}\t{a[2]}\t{hits.get((a[1], int(a[2])), -1)}")
