from plan import *
import json,re
k=lade('x_leiter')
k.send('seite',id='karriere_vorhaben');w=k.auf()
def b(n):
    speichern(k,n);d=json.load(open(f'st/{n}.json'))
    t=json.dumps(d);print(n,'antraege Baintha',len(re.findall(r'\[12900, 2000,',t)),re.findall(r'\[12900, 2000[^\]]*\]',t),'konto',re.findall(r'"stand": \[\[1, \{"k": \[[0-9-]+',t))
b('a0')
x=json.dumps(w);print([m for m in re.findall(r'"id": "([^"]*12900[^"]*)"',x)])
for m in re.findall(r'"id": "(fahrt12900|k?fahrt12900|offen12900|[a-z_]*12900)"',x)[:1]:
    k.send('knopf',id=m);print(k.seite)
    for i in (1,2,3):
        k.send('knopf',id='antrag');print(k.seite);b('a%d'%i)
    k.send('weiter',tage=30) if False else None
k.zu()
