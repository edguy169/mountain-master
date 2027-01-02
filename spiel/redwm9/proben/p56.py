from plan import *
import json,re
def tag(k):
    k.send('menue');k.send('speichern',seite='menue');k.send('schliessen',seite='menue')
    f=max([os.path.join(k.ordner,x) for x in os.listdir(k.ordner) if x.endswith('.json') and x not in('einstellungen.json','koepfe.json')],key=os.path.getmtime)
    return json.load(open(f))['angaben']['tag']
import os
k=lade('heim');k.send('bis_etwas_passiert',seite='karriere_zuhause');print(k.seite,tag(k),k.seite)
k.send('weiter',seite='karriere_zuhause',tage=1);print('danach',k.seite,tag(k))
k.zu()
