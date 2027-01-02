from plan import *
import json,re,os
for st in ['firma','/tmp/r9wm/fr/f95']:
    k=lade(st) if '/' not in st else None
    if k is None:
        k=K();import shutil;shutil.copy(st+'.json',k.ordner+'/spielstand.json');k.send('start_fragen');k.send('laden');w=k.auf()
        if k.seite=='karriere_frage':k.send('antwort',nr=0)
    zu_fragen(k)
    k.send('seite',id='karriere_vorhaben');w=k.auf()
    x=json.dumps(w,ensure_ascii=False)
    print(st,k.seite,x[:1200])
    speichern(k,'x_firma_'+os.path.basename(st))
    k.zu()
