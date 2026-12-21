"""Pruefung 7: Gegend je Stueck und Block (Land, Mitte). Nur lesen."""
from laden import *
mv={m['nr']:m for m in massiv}
for n in LISTEN:
    it,sk,bk=parse(n)
    cur=None
    for s,v in sk.items():
        if v['block']!=cur: cur=v['block']; print('\n##',n,cur)
        st=stuecke[s]; ms=[mv[x] for x in st['massivliste']]
        zs=[z for z in st['ziele']]
        lat=sum(g for g in [(st['grenzen'][0]+st['grenzen'][2])/2])/1; lon=(st['grenzen'][1]+st['grenzen'][3])/2
        print(f"{s:7} {v['name'][:38]:38} z{v['z']:3} e{v['e']:3} w{st['welle']} {st['art'][:4]} | {'/'.join(sorted({m['land'] for m in ms}))[:34]:34} | {lat:6.1f} {lon:7.1f}")
