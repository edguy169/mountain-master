from plan import *
import json,re
def txt(k,key):
    w=k.auf();return json.dumps(w,ensure_ascii=False)
def konto(k):
    k.send('seite',id='karriere_arbeit');w=k.auf();x=json.dumps(w,ensure_ascii=False);return x
def zeil(w):
    out=[]
    for b in w.get('bloecke',[]):
        for z in b.get('zeilen',[]):
            if re.search(r'\d M|Travel|Cost|Food|All together|Back|When|day',z['name']+str(z.get('wert',''))):out.append((b['id'],z['name'],z.get('wert')))
    return out
k=lade('heim');k.send('seite',id='karriere_vorhaben');k.send('knopf',id='neu');k.send('knopf',id='vorschlag0');w=k.auf()
print('PLAN',k.seite,zeil(w))
k.send('knopf',id='planen');zu_fragen(k)
w=k.auf();print('FAHRT',k.seite,zeil(w))
n=0;print('vorher konto',w['kopf']['geld'],w['kopf']['datum'])
while n<60:
    if k.seite!='karriere_zuhause':k.send('seite',id='karriere_zuhause')
    k.send('weiter',tage=7);n+=1;zu_fragen(k)
    if k.seite in('karriere_reise',):break
    w=k.auf()
    if w and re.search('May 1963|June 1963',w.get('kopf',{}).get('datum','')) and n>18:break
w=k.auf();print('DANN',k.seite,w['kopf']['geld'],w['kopf']['datum'])
k.send('seite',id='karriere_zuhause');k.send('knopf',id='zu_arbeit');w=k.auf()
print('KONTO',[ (z['name'],z.get('wert')) for b in w['bloecke'] if b['id'].startswith('konto') for z in b['zeilen']][:30])
speichern(k,'x_zugspitze');k.zu()
