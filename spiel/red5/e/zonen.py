import json,glob,collections
import os
M=os.environ['MM_KARTEN']
W=json.load(open('daten/wetter.json')); berge=W['berge']; Z=W['zonen']
for f in sorted(glob.glob(M+'/massiv_*/routen.json')):
    d=json.load(open(f)); R=d if isinstance(d,list) else d['routen']
    zs=collections.Counter(berge[r['ziel']] for r in R)
    if len(zs)<2: continue
    haupt=sorted(zs.items(),key=lambda x:(-x[1],x[0]))[0][0]
    for z,n in zs.items():
        if z==haupt: continue
        a,b=Z[z],Z[haupt]
        diff=[k for k in ('wind','niederschlag','sturm','schnee_mal','monsun','boden','grosswetterlage','fenster_tage') if a.get(k)!=b.get(k)]
        ziele=sorted(set(r['ziel'].replace('OBJ_','')[-28:] for r in R if berge[r['ziel']]==z))
        print(f.split('/')[-2], f'| {z} ({len(ziele)} Berge: {", ".join(ziele[:3])}) rechnet mit {haupt} | {a["grosswetterlage"]}/{b["grosswetterlage"]}', diff)
