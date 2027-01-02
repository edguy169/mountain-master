from plan import *
import sys
k=lade('leben_2005')
def dat(): 
    w=k.werte.get(k.seite) or {}; kp=w.get('kopf') or w.get('leiste') or {}
    return k.seite, kp.get('datum'), kp.get('ort'), kp.get('geld')
print('vor',dat())
k.send('knopf',seite='karriere_reise',id='zum_berg');w=k.auf();print('packliste',dat())
k.send('los',seite='packliste');zu_fragen(k) if k.seite=='karriere_frage' else None;k.auf();print('am Fuss',dat(),k.seite)
k.send('seite',seite=k.seite,id='planung');k.auf();print('planung',k.seite)
k.send('absagen',seite='planung');k.send('antwort',nr=0);k.auf();print('nach Absagen',dat())
k.send('zurueck',seite=k.seite);k.auf();print('Zurueck',k.seite,json.dumps(k.werte.get(k.seite),ensure_ascii=False)[:150])
