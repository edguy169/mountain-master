"""Prüfer 9: welche Auswahl des Programms wurde in welchem Lauf gedrückt."""
import json,glob,collections,sys,os
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER); import quellen
R9=os.environ.get('R9','/tmp/r9')
def zaehlen():
    P=collections.defaultdict(set)
    for f in glob.glob(R9+'/affe/*.json'):
        for k in json.load(open(f)).get('posts',{}):P['/'.join(k.split('/')[:2])].add('Durchlauf')
    for f in glob.glob(R9+'/kn/*.json'):
        if 'stand' in os.path.basename(f):continue
        for z in json.load(open(f)).get('knoepfe',[]):
            for q in z.get('post') or []:P[q].add('Knopfprobe')
    for f in glob.glob(R9+'/posts/*.json'):
        for k in json.load(open(f)):P[k].add('Spielprobe')
    return P,quellen.auswahlen()
if __name__=='__main__':
    P,a=zaehlen();N=F=0
    for s,v in a.items():
        fehl=[n for n in v if not P.get(f'{s}/{n}')];N+=len(v);F+=len(fehl)
        if fehl:print(s,fehl)
    print(N,F)
