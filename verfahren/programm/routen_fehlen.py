"""Welche Routen der Recherche fehlen in fertigen Karten? python3 routen_fehlen.py ORDNERNAME [...] (Ordner im Kartenprojekt neben diesem Klon)"""
import json,glob,os,re
H=os.path.dirname(os.path.abspath(__file__));P=os.path.join(H,'..','..')+'/';M=os.path.join(P,'..','mountain-master-maps')+'/'
import sys
for o in sys.argv[1:]:
    m=json.load(open(M+o+'/massiv.json'));R=json.load(open(M+o+'/routen.json'));da={r['id'] for r in R};zi={r.get('ziel') for r in R}
    q=glob.glob(P+'recherche/massiv_*/*.json')
    n=[]
    for f in q:
        k=os.path.basename(f)[:-5]
        if k not in zi:continue
        J=json.load(open(f));L=J.get('routen') if isinstance(J,dict) else None
        for r in L or []:
            if r['id'] not in da:n.append(r['name'])
    print(o,len(R),'fehlen',n)
