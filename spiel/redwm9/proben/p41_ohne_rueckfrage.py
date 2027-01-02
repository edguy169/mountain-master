from plan import *
import json,os,re,sys
sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
def gleich(x,y):
    d=[]
    def g(x,y,p):
        if len(d)>6:return
        if type(x)!=type(y):d.append(p)
        elif isinstance(x,dict):
            for k in sorted(set(x)|set(y)):
                if k not in('seite','ueber','teile','summe','koepfe') and not re.fullmatch('[0-9A-F]{16}',k):g(x.get(k),y.get(k),p+'.'+k)
        elif isinstance(x,list):
            if len(x)!=len(y):d.append(f'{p} Länge {len(x)}>{len(y)}')
            for i,(u,v) in enumerate(zip(x,y)):g(u,v,f'{p}[{i}]')
        elif x!=y:d.append(f'{p}: {str(x)[:40]} > {str(y)[:40]}')
    g(x,y,'');return d
def stand(k):
    k.send('menue');k.send('speichern',seite='menue');k.send('schliessen',seite='menue')
    f=max((k.ordner+'/'+x for x in os.listdir(k.ordner) if x.endswith('.json') and x not in('einstellungen.json','koepfe.json')),key=os.path.getmtime);return json.load(open(f))
def probe(name,weg):
    k=lade('heim');k.auf();zu_fragen(k)
    a=stand(k)
    for a_,s,x in weg:k.send(a_,seite=s or k.seite,**x);k.auf()
    w=k.werte.get(k.seite) or {}
    knoepfe=[(b.get('id'),[z.get('name') for z in b.get('zeilen',[])][:3]) for b in w.get('bloecke',[])]
    b=stand(k);print(name,'Unterschiede:',gleich(a['stand'],b['stand']),flush=True);k.zu()
    return w
def probe2(name,zu,knopf,n=1):
    k=lade('heim');k.auf();zu_fragen(k)
    a=stand(k)
    k.send('seite',id='karriere_zuhause');k.auf();k.send('knopf',seite='karriere_zuhause',id=zu);k.auf()
    for i in range(n):k.send('knopf',seite=k.seite,id=knopf);k.auf()
    m=(k.werte.get(k.seite) or {}).get('kopf',{}).get('geld')
    k.send('menue');k.send('beenden',seite='menue');q=(k.seite,k.unter)
    if k.seite=='menue':print(name,'Beenden ohne Rückfrage, Geld',m,q,flush=True)
    else:print(name,'Beenden ->',q,m,flush=True)
    k.zu()
    k=lade('heim');k.auf();zu_fragen(k)
    k.send('seite',id='karriere_zuhause');k.auf();k.send('knopf',seite='karriere_zuhause',id=zu);k.auf()
    for i in range(n):k.send('knopf',seite=k.seite,id=knopf);k.auf()
    b=stand(k);print(name,'Unterschiede:',gleich(a['stand'],b['stand']),flush=True);k.zu()
probe2('Verkaufen','zu_ausruestung','verkaufen_trittleitern')
probe2('Job kündigen','zu_arbeit','kuendigen',2)
probe2('Berg-Ausrüstung Lebensstil','zu_wohnung','leben_Sparsam')
