from plan import *
import json,re
k=lade('x_zugspitze')
for i in range(40):
    w=k.auf()
    if k.seite=='karriere_reise':
        k.send('knopf',id='zum_berg') if False else None
    k.send('weiter',seite=k.seite,tage=1);zu_fragen(k);w=k.auf()
    d=(w or {}).get('kopf',{}).get('datum','')
    if '20 May' in d:break
k.send('seite',id='karriere_zuhause');k.send('knopf',id='zu_arbeit');w=k.auf()
print(w['kopf']['datum'],w['kopf']['geld'])
print('KONTO',[ (z['name'],z.get('wert')) for b in w['bloecke'] if b['id'].startswith('konto') for z in b['zeilen']][:10])
k.zu()
