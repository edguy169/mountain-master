"""Pruefung 6: Kopf der Listen (P319, 'Jedes Ziel bekommt echte Routen', Obergrenze zehn) und 0-Eintraege-Regel. Nur lesen."""
from laden import *
import re
for n,p in LISTEN.items():
    t=open(os.path.join(R,p),encoding='utf-8').read(); kopf=t.split('\n## ')[0].split('\n# Block')[0]
    print(n,'| P319 im Kopf:', 'P319' in kopf,'| "Jedes Ziel ... Routen":',bool(re.search(r'Jedes Ziel[^.]*Routen',kopf)),'| "höchstens zehn":','höchstens zehn' in kopf,'| "alle Einträge aus daten/routen.json":','alle Einträge aus `daten/routen.json`' in kopf,'| "Bei 0 alle echten Routen selbst suchen":','Bei 0 alle echten Routen' in kopf or 'bei 0 alle echten Routen' in kopf)
print()
for n in ('GRUNDSPIEL','WELT'):
    it,sk,bk=parse(n)
    for s,v in sk.items():
        its=[i for i in it if i['stueck']==s]
        if all(i['n']==0 for i in its) and stuecke[s]['art']!='Klettergarten':
            print(n,s,v['name'],'(Massiv, alle Ziele 0 Einträge, ohne Klettergarten-Vermerk in der Zeile)', 'Vermerk' if 'Klettergarten' in v['rest'] else '')
print()
for n in LISTEN:
    it,sk,bk=parse(n)
    k=[i for i in it if stuecke[i['stueck']]['art']=='Klettergarten' and i['n']>10]
    print(n,'Klettergarten-Ziele mit mehr als 10 Einträgen:',[(i['stueck'],i['name'],i['n']) for i in k])
    print('   Vermerk "Klettergarten" in Stückzeile fehlt bei Art Klettergarten:',[s for s,v in sk.items() if stuecke[s]['art']=='Klettergarten' and 'Klettergarten' not in v['rest']][:5])
