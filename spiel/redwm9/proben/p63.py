from plan import *
import json
d=json.load(open('st/x_leiter.json'));t=d['stand']['karriere']['themen']['expeditionen'];t['antraege']=[a for a in t['antraege'] if a[0]!=12900];d.pop('summe',None)
json.dump(d,open('st/x_leiter_frei.json','w'),ensure_ascii=False)
k=lade('x_leiter_frei')
def nein():
    for i in range(10):
        if k.seite!='karriere_frage':return
        w=k.auf();a=w.get('antworten') or w.get('wahl') or []
        x=json.dumps(w,ensure_ascii=False);kopf=w['kopf']['datum'] if 'kopf' in w else ''
        nr=max(0,len(a)-1)
        if 'permit' in x.lower() and 'Baintha' in x: nr=1
        if 'Go anyway with' in x: nr=2
        print('FRAGE',kopf,json.dumps({y:w.get(y) for y in ('titel','text','frage','antworten')},ensure_ascii=False)[:500],'->',nr)
        k.send('antwort',nr=nr)
def genehm():
    zu_fragen(k)
    if k.seite!='karriere_genehmigung':
        k.send('knopf',id='gelesen');nein()
        k.send('seite',id='karriere_vorhaben');w=k.auf()
        b=[x for bl in w['bloecke'] for x in (bl.get('knoepfe') or []) if x['text']=='Permits']
        k.send('knopf',id=b[0]['id'])
    return k.auf()
def zeig(w,titel):
    print('==',titel,w['kopf']['datum'],w['kopf']['geld'])
    for b in w['bloecke']:
        for z in b['zeilen']:
            print('  ',b['id'],z.get('name'),'|',z.get('wert'),'|',z.get('unten',''),'|',[(x['text'],x['id'],x.get('aus','')) for x in z.get('knoepfe',[])])
        if b.get('knoepfe'):print('  ',b['id'],'KNOEPFE',[(x['text'],x['id'],x.get('aus','')) for x in b['knoepfe']])
k.send('seite',id='karriere_zuhause')
for i in range(60):
    nein()
    w=k.auf()
    if k.seite!='karriere_zuhause':k.send('seite',id='karriere_zuhause');w=k.auf()
    dat=w['kopf']['datum']
    if 'November 1986' in dat and int(dat.split()[1])>=14:break
    k.send('weiter',tage=7);nein()
w=genehm()
speichern(k,'x_frist');k.zu()
d=json.load(open('st/x_frist.json'));t=d['stand']['karriere']['themen']['expeditionen'];t['antraege']=[a for a in t['antraege'] if 'BAINTHA' not in a[6]];d.pop('summe',None);json.dump(d,open('st/x_frist_ohne.json','w'),ensure_ascii=False)
k=lade('x_frist_ohne');w=genehm();zeig(w,'vorher')
btn=[x for b in w['bloecke'] for x in (b.get('knoepfe') or []) if x['text']=='Apply']
if btn:
    k.send('knopf',id=btn[0]['id']);w=k.auf();print('SEITE',k.seite,json.dumps({y:w.get(y) for y in ('text','antworten')},ensure_ascii=False)[:800] if k.seite!='karriere_genehmigung' else '')
    if k.seite=='karriere_frage':
        k.send('antwort',nr=0)
    for i in range(6):
        zu_fragen(k)
        if k.seite!='karriere_zuhause':k.send('seite',id='karriere_zuhause')
        k.send('weiter',tage=7)
        if k.seite=='karriere_frage':
            w=k.auf();print('FRAGE',json.dumps({x:w.get(x) for x in ('titel','text','frage','antworten')},ensure_ascii=False)[:600])
    w=genehm();zeig(w,'nachher')
    print('ANTRAG', [a for a in json.load(open(k.speichern(k,'x_leiter_nach') if False else 'st/x_leiter_frei.json'))['stand']['karriere']['themen']['expeditionen']['antraege'] if a[0]==12900])
    p=speichern(k,'x_leiter_nach');t=json.load(open('st/x_leiter_nach.json'))['stand']['karriere']['themen']['expeditionen'];print('ANTRAG nachher',[a for a in t['antraege'] if a[0]==12900])
k.zu()
