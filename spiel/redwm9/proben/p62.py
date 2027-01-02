from plan import *
import json,re
k=lade('x_zugspitze');w=k.auf()
if k.seite!='karriere_reise':k.send('seite',id='karriere_reise');w=k.auf()
print(k.seite);k.send('knopf',id='zum_berg');print(k.seite)
k.send('los',seite='packliste');zu_fragen(k)
alt=None
for i in range(80):
    w=k.auf();s=k.seite
    if s=='expedition':
        j=(w.get('jetzt') or [])
        if j:
            namen=j[0]['knoepfe'];ziel=next((n for n in ['Set out','Go home','Start climbing','Go on'] if n in namen),namen[0])
            k.send('jetzt',nr=0,knopf=namen.index(ziel))
        else:k.send('vorspulen',wie='ereignis')
    elif s=='berg':
        g=[x for x in (w.get('wahl') or []) if x.get('geht',True)]
        if w.get('abbrechen'):k.send('abbrechen')
        elif g:k.send('wahl',nr=g[0]['nr'])
        else:k.send('hinunter')
        if k.seite=='berg' and i%7==6:k.send('hinunter')
    elif s=='frage':k.send('antwort',nr=0)
    elif s=='karriere_frage':zu_fragen(k)
    elif s=='bericht':
        if not getattr(k,'m',0):
            k.m=1;x=json.dumps(w,ensure_ascii=False);print('BERICHT',list(w.keys()),re.findall(r'"(?:knoepfe|weiter|knopf)[a-z_]*": [^}]{0,120}',x)[:4])
        for a in ('neue_tour',):
            k.send(a)
            if k.seite!='bericht':print('aus bericht mit',a);break
        else:break
    elif s=='karriere_zuhause' or s=='karriere_reise':
        d=w['kopf']['datum']
        if s=='karriere_zuhause':break
        k.send('weiter',tage=1)
    else:
        print('unbekannt',s,list(w.keys()));break
    if (k.seite,i//10)!=alt:print(i,k.seite,flush=True);alt=(k.seite,i//10)
w=k.auf();print('ENDE',k.seite,w.get('kopf',{}).get('datum'),w.get('kopf',{}).get('geld'))
k.send('seite',id='karriere_zuhause');k.send('knopf',id='zu_arbeit');w=k.auf()
print('KONTO',[ (z['name'],z.get('wert')) for b in w['bloecke'] if b['id'].startswith('konto') for z in b['zeilen']][:8])
k.zu()
