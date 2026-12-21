"""Pruefung 7: Groesse der Bloecke. Arbeit = Eintraege, Ziel ohne Eintraege = 5, Klettergarten = max(10, Eintraege) je Fels.
Nur lesen."""
from laden import *
import collections
def arbeit(i,art):
    if art=='Klettergarten': return max(10,i['n'])
    return i['n'] if i['n']>0 else 5
res=collections.OrderedDict()
W,_,_=parse('WELLE1'); G,_,_=parse('GRUNDSPIEL'); T,_,_=parse('WELT')
blocks=collections.OrderedDict([('A',['1.2','7.1','8.1','9.1']),('B',['2.1','2.2']),('C',['4.1','4.2']),('D',['3.1']),('E',['3.3','3.4','3.5']),('F',['6.1','13.1']),('G',['10.1','11.1','12.1'])])
for k,ss in blocks.items(): res['W1 '+k]=[i for i in W if i['stueck'] in ss]
for b in ['Achttausender','Ostalpen','Westalpen und Südalpen','Klettergärten und USA']: res['GS '+b]=[i for i in G if i['block']==b]
for i in T: res.setdefault(i['block'],[]).append(i)
print(f"{'Block':28} {'St':>3} {'Z':>3} {'Eintr':>5} {'Arbeit':>6} {'Klettergarten-Ziele':>6}")
tot=[]
for k,v in res.items():
    a=sum(arbeit(i,stuecke[i['stueck']]['art']) for i in v); kg=sum(stuecke[i['stueck']]['art']=='Klettergarten' for i in v)
    print(f"{k:28} {len({i['stueck'] for i in v}):3} {len(v):3} {sum(i['n'] for i in v):5} {a:6} {kg:6}")
    tot.append((k,a))
import statistics
for lab,sel in [('WELT',[a for k,a in tot if k.startswith('M')]),('W1+GS',[a for k,a in tot if not k.startswith('M')])]:
    print(lab,'Median',statistics.median(sel),'min',min(sel),'max',max(sel))
