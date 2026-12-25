"""Laufen Routen durch einen See? python3 seen_pruefen.py ORDNER [ORDNER ...] mit fertigen Karten (Ordner im Kartenprojekt). Gezählt werden Felder mit Boden Wasser, Bäche von einem Feld Breite sind meist in Ordnung"""
import sys,os,json,glob
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..'))
import numpy as np
import packung as PK
for o in sys.argv[1:]:
    o=o.rstrip('/')+'/'
    try:
        fj=json.load(open(o+'felder.json'));b=PK.felder_roh(o);F={c['name']:np.frombuffer(b,'<'+c['typ'],fj['n'],c['von']) for c in fj['spalten']};R=json.load(open(o+'routen.json'))
    except Exception as e:print(os.path.basename(o[:-1]),'!',repr(e)[:120]);continue
    B=F['boden'];L=[]
    for r in R:
        n=[f for f in r.get('felder') or [] if B[f]==7]
        if n and not r.get('folgt'):L.append((r['name'],len(n)))
    print(os.path.basename(o.rstrip('/')),'Routen mit Wasser',len(L),L)
