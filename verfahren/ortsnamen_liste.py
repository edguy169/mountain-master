"""Orte, die auf einer Karte mehrfach vorkommen, auch leicht verschieden geschrieben (KARTEN-S 6). python3 verfahren/ortsnamen_liste.py [KARTENVERZEICHNIS]"""
import sys,os,re,json,glob,math,collections
def kern(n):
    s=re.sub(r'\([^)]*\)','',n);s=re.sub(r'^(Der|Die|Das|The|Le|La|Il|El) (?=[A-ZÄÖÜ])','',s.strip());s=s.lower().strip(' ,.')
    for a,b in((r'[-’\'"„“ ]',''),('ä','a'),('ö','o'),('ü','u'),('ß','ss'),('é|è|ê','e'),('ramp$','rampe')):s=re.sub(a,b,s)
    return re.sub('s$|e$|n$','',s)
def gruppen(O,lager=True):
    G=collections.defaultdict(list)
    for i,o in enumerate(O):
        if o['name'] and o['art']!='verweis' and (lager or o['art']!='lager') and not o['name'].startswith('Punkt '):G[kern(o['name'])].append(i)
    return {k:v for k,v in G.items() if len(v)>1}
if __name__=='__main__':
    P=sys.argv[1]
    for p in sorted(glob.glob(os.path.join(P,'massiv_*','orte.json'))):
        O=json.load(open(p,encoding='utf8'));G=gruppen(O);aus=[]
        for k,I in G.items():
            a=O[I[0]];aus.append('  '+' || '.join('%d %s %s %d%s'%(i,O[i]['art'],O[i]['name'],O[i]['z'],'' if i==I[0] else ' %dm'%math.hypot(O[i]['x']-a['x'],O[i]['y']-a['y'])) for i in I))
        if aus:print('##'+os.path.basename(os.path.dirname(p))[7:]);print('\n'.join(aus))
