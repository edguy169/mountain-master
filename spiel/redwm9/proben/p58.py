from plan import *
import json,re,os,shutil
k=K();shutil.copy('/tmp/r9wm/fr/f95.json',k.ordner+'/spielstand.json');k.seite='start';k.send('start_fragen');k.send('laden');print(k.seite,k.unter)
for i in range(6):
    w=k.auf();x=json.dumps(w,ensure_ascii=False)
    if k.seite=='karriere_frage':
        print('FRAGE',w.get('text','')[:200],w.get('antworten'))
        k.send('antwort',nr=0);print('->',k.seite);
    else:break
k.send('seite',id='karriere_vorhaben');w=k.auf();x=json.dumps(w,ensure_ascii=False)
print(k.seite,re.findall(r'"id": "[a-z_]*(?:leit|firma)[^"]*"',x)[:8], re.findall(r'"(?:titel|name)": "[^"]*(?:Hellerkamm|Lead|lead)[^"]*"',x)[:8])
speichern(k,'x_leiter');k.zu()
