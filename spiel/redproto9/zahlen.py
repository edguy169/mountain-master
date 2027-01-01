"""Prüfer 9, Liste 4: dieselbe Angabe auf verschiedenen Seiten, aus den Texten aller Läufe (spieler.py).
Je Lauf: Alter je Name, Höhe je Lager/Gipfel, Essen in Tagen je Kasten, Nächte. Aufruf: python3 zahlen.py"""
import json,glob,re,os,collections
R9=os.environ.get('R9','/tmp/r9')
def lauf():
    for f in sorted(glob.glob(R9+'/lauf/*/schritte.jsonl')):
        yield f.split('/')[-2],[json.loads(l) for l in open(f)]
zahl=lambda s:int(re.sub(r'[.,]','',s))
aus={}
for name,S in lauf():
    alter=collections.defaultdict(set);hoehe=collections.defaultdict(lambda:collections.defaultdict(set));spruenge=[]
    for d in S:
        t=d.get('text','');seite=d.get('seite');z=t.split('\n')
        for i,x in enumerate(z):
            m=re.match(r'^(\d\d), (?:from |aus )?(.+)$',x)
            if m and i and len(z[i-1].split())>=2:alter[z[i-1]].add(m.group(1))
        for m in re.finditer(r'(Camp [0-9IV]+|Lager \d|Base camp|Basislager|Starting point|Ausgangspunkt)(?:, [^\n]*?(?: at| auf))?[ \n](\d{1,2}[.,]?\d{3}) ?(m|Fuß|ft)\b',t):
            hoehe[(m.group(1),m.group(3))][zahl(m.group(2))].add(seite)
    a={n:sorted(v) for n,v in alter.items() if len(v)>1}
    h={f'{k[0]} [{k[1]}]':{w:sorted(s) for w,s in v.items()} for k,v in hoehe.items() if len(v)>1}
    aus[name]=dict(namen=len(alter),alter_verschieden=a,lager=len(hoehe),hoehe_verschieden=h)
if __name__=='__main__':
    for n,v in aus.items():print(n,'Namen',v['namen'],'Alter verschieden',v['alter_verschieden'],'| Lager',v['lager'],'verschieden',v['hoehe_verschieden'])
