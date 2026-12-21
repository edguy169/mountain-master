"""Pruefung 4 (Pfade) und 5 (Zahlen) und 8 (Nebengipfel). Nur lesen."""
from laden import *
import collections, re
alle=[]; SK={}; BK={}
for n in LISTEN:
    it,sk,bk=parse(n); alle+=it; SK.update({k:dict(v,liste=n) for k,v in sk.items()}); BK[n]=bk
fd=[]
def F(l,st,txt,sev): fd.append((sev,l,st,txt))
paths=collections.defaultdict(list)
for i in alle: paths[i['pfad']].append(i)
for p,v in paths.items():
    if len(v)>1: F(v[0]['liste'],v[0]['stueck'],f'Pfad doppelt {p}: '+', '.join(x['stueck'] for x in v),'rot')
for i in alle:
    zi=zid(i['pfad']); d=os.path.basename(os.path.dirname(i['pfad']))
    mm=re.match(r'massiv_(\d+)$',d); mn=int(mm.group(1)) if mm else None
    ent=ziel.get(zi)
    if not ent:
        F(i['liste'],i['stueck'],f'Ziel {zi} nicht in massivliste.json (Zeile {i["zeile"]})','gelb'); continue
    nrs=[e[0] for e in ent]
    if len(ent)>1: F(i['liste'],i['stueck'],f'Ziel-ID {zi} steht in {len(ent)} Massiven {nrs}','gelb')
    if mn not in nrs: F(i['liste'],i['stueck'],f'Pfad {i["pfad"]} passt nicht zu Massivnr {nrs} (Zeile {i["zeile"]})','rot')
    z=ent[0][1]
    # Anzahl
    if not zi.startswith('NEU|'):
        r=len(routen.get(zi,[]))
        if r!=i['n']: F(i['liste'],i['stueck'],f'{zi}: Liste {i["n"]}, routen.json {r}, massivliste routen {z["routen"]}','rot')
        if z['routen']!=r: F(i['liste'],i['stueck'],f'{zi}: massivliste.routen {z["routen"]} != routen.json {r}','gruen')
    # Hoehe im Namen
    h=re.search(r'\((\d+) m\)',i['name'])
    if h and abs(int(h.group(1))-round(z['hoehe']))>1: F(i['liste'],i['stueck'],f'{zi}: Hoehe Liste {h.group(1)}, massivliste {z["hoehe"]}','gelb')
    for k in ('doppelt_von','nebengipfel_von','gestrichen'):
        if k in z: F(i['liste'],i['stueck'],f'{zi} hat {k}={z[k]} und steht trotzdem in der Liste (n={i["n"]})','pruef')
    if re.match(r'^(NEBEN_)',zi): F(i['liste'],i['stueck'],f'{zi} NEBEN_ in Liste','rot')
# Summen je Stueck
for s,v in SK.items():
    its=[i for i in alle if i['stueck']==s and i['liste']==v['liste']]
    if len(its)!=v['z']: F(v['liste'],s,f'Kopf nennt {v["z"]} Ziele, Liste hat {len(its)}','rot')
    if sum(i['n'] for i in its)!=v['e']: F(v['liste'],s,f'Kopf nennt {v["e"]} Eintraege, Summe der Zeilen {sum(i["n"] for i in its)}','rot')
    kz=len(stuecke[s]['ziele']) if s in stuecke else None
    if kz is not None and kz!=v['z']: F(v['liste'],s,f'karten.json hat {kz} Ziele','rot')
# Summen je Block
blk=collections.defaultdict(lambda:[0,0,0,set()])
for i in alle:
    b=blk[(i['liste'],i['block'])]; b[0]+=1; b[1]+=i['n']; b[3].add(i['stueck'])
for (l,b),v in blk.items():
    k=BK[l].get(b)
    if k and k['z']:
        if (int(k['st']),int(k['z']),int(k['e']))!=(len(v[3]),v[0],v[1]): F(l,b,f'Blockkopf {k["st"]}/{k["z"]}/{k["e"]} vs gezaehlt {len(v[3])}/{v[0]}/{v[1]}','rot')
# Uebersichtstabelle WELT
tab={}
for l in open(os.path.join(R,LISTEN['WELT']),encoding='utf-8'):
    m=re.match(r'^\| (M\d+) [^|]*\| (\d) \| ([^|]*) \| (\d+) \| (\d+) \|',l)
    if m: tab[m.group(1)]=(m.group(2),[x.strip() for x in m.group(3).split(',')],int(m.group(4)),int(m.group(5)))
for b,(ph,sts,z,e) in tab.items():
    v=blk[('WELT',b)]
    if (sorted(sts),z,e)!=(sorted(v[3]),v[0],v[1]): F('WELT',b,f'Uebersicht {z}/{e}/{len(sts)} vs gezaehlt {v[0]}/{v[1]}/{len(v[3])}','rot')
    k=BK['WELT'][b]
    if k['phase']!=ph: F('WELT',b,'Phase in Uebersicht und Kopf verschieden','rot')
# Gesamtkopf
tot=[sum(1 for i in alle if i['liste']==l) for l in LISTEN]
print('Ziele je Liste',dict(zip(LISTEN,tot)))
for l in LISTEN:
    print(l,'Eintraege',sum(i['n'] for i in alle if i['liste']==l),'Stuecke',len([1 for v in SK.values() if v['liste']==l]))
for f in sorted(fd): print(f)
print(len(fd))
# Zusatz: Ordner passt zur massivliste des Stuecks in karten.json
import re as _re
_bad=[i for i in alle if int(_re.search(r'massiv_(\d+)',i['pfad']).group(1)) not in stuecke[i['stueck']]['massivliste']]
print('Pfad-Ordner nicht in massivliste des Stuecks:',len(_bad))
