"""Traegt je Abschnitt ab Fels 6 nach, wie gut man dort mit Haken klettern kann (haken 1 bis 4, recherche/FORMAT_RECHERCHE.md).
Grundlage ist der technische Grad der Route aus der Recherche, verfeinert nach Baustein, Griffen und Namen des Abschnitts."""
import json,re,sys,os
f=os.path.join(os.path.dirname(os.path.abspath(__file__)),'OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN.json');D=json.load(open(f))
FREI={'FREERIDER':1,'GOLDEN_GATE':2,'DAWN_WALL':3,'WEST_FACE':2,'EAST_BUTTRESS':1}   # frei erstbegangene Linien: wie die technische Route, der sie folgen
for r in D['routen']:
    g=r['grad_original'];kurz=r['id'].replace('ROUTE_EL_CAPITAN_','')
    basis=FREI.get(kurz) or (3 if re.search(r'A4|A5',g) else 2 if re.search(r'A3|C3|C4|A2\+',g) else 1)
    for a in r['abschnitte']:
        if a['fels']<6:a['haken']=0;continue
        n=a['name'];b=a['baustein']
        if b in('Riss','Verschneidung') and re.search('Bohrhaken|Nieten',n):h=2      # Riss mit einzelnen Bohrhaken: es zählt der Riss
        elif re.search('Bohrhaken|Nieten',n):h=4
        elif b in('Riss','Kamin','Verschneidung'):h=max(1,basis-1)      # wo ein Riss oder eine Verschneidung ist, gibt es Risse für Haken, also höchstens 2
        elif b=='Leichter Fels':h=1
        elif a.get('griffe')==5:h=min(basis+1,3)
        else:h=basis
        a['haken']=h
    r['offen']=(r.get('offen','')+' Die Angabe haken stammt aus dem technischen Grad der Route und dem Baustein des Abschnitts, nicht aus einer Beschreibung jeder Länge.').strip() if 'Angabe haken' not in r.get('offen','') else r['offen']
json.dump(D,open(f,'w'),ensure_ascii=False,indent=1)
import collections;print(collections.Counter(a['haken'] for r in D['routen'] for a in r['abschnitte']))
