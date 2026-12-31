# Proben zu entscheiden.py (P170)
from zufall import Zufall
from collections import Counter
from entscheiden import *
M=Moeglichkeit
runter=lambda **k:M('umkehren',zum_ziel=False,**k)
CH={'ohne':(), 'vorsichtig':('vorsichtig',),'waghalsig':('waghalsig',),'ungeduldig':('ungeduldig',),'waghalsig, ehrgeizig':('waghalsig','ehrgeizig')}
LAGEN=[
 ('Hausberg, Gewitter zieht auf','normal',{},[M('weiter',3,.006,wetter='wind'),M('warten',5),runter(stunden=1,wetter='wind')],{}),
 ('Lawinenhang nach Neuschnee, erkannt','normal',{},[M('weiter',1,.02),M('umweg',3,.001),M('warten',30),runter()],{}),
 ('Derselbe Hang, kein Umweg, nicht erkannt','normal',{},[M('weiter',1,0),M('warten',30),runter()],{}),
 ('Eiger, Steinschlag am Nachmittag','gross',{},[M('weiter',1,.012),M('schnell',.6,.008,summe=-1),M('warten',12,.0006),runter(chance=.012)],{}),
 ('Eiger, Schneesturm kündigt sich an, Partner mittel verletzt','gross',{'kalt':1},[M('weiter',12,.012,summe=-1,wetter='wind_schnee',vorrat_knapp=True),runter(stunden=14,chance=.004,wetter='wind_schnee')],{'partner':2}),
 ('Stelle 2 Punkte zu schwer, erster Versuch','normal',{},[M('weiter',1,.005,summe=-2),M('haken',2,.0006,summe=2),runter()],{}),
 ('Dieselbe, ohne Haken, dreimal gescheitert','normal',{},[M('weiter',1,.005,summe=-2,fehlversuche=3),runter()],{}),
 ('Stelle 4 Punkte zu schwer','traum',{},[M('weiter',1,.01,summe=-4),runter()],{}),
 ('Ohne Seil, gleich schwer, Grad 6','gross',{},[M('weiter',.3,.03,summe=0),M('seil',1,.0003,summe=0),runter(chance=.005)],{}),
 ('Everest 8.500 m, 11 Uhr, alles gut','traum',{'hoehenkrank':1,'energie':60},[M('weiter',3,.002,rueckweg=1.6),runter()],{}),
 ('Everest 8.500 m, 15 Uhr, Rückweg knapp','traum',{'hoehenkrank':1,'energie':40},[M('weiter',3,.002,rueckweg=1.1,nacht=True),runter()],{}),
 ('Dasselbe bei Schneesturm','traum',{'hoehenkrank':1,'energie':40},[M('weiter',3,.004,rueckweg=.95,nacht=True,wetter='wind_schnee'),runter(wetter='wind_schnee')],{}),
 ('Steigeisen kaputt, Firngrat','normal',{},[M('weiter',2,.012,summe=-2),M('flicken',1,.001,summe=0),runter(chance=.003)],{}),
 ('Verirrt im Nebel am Gletscher','normal',{},[M('weitersuchen',1,.004,wetter='schnee',rueckweg=1.3),M('warten',4,.0006,rueckweg=1.3),runter(stunden=2,wetter='schnee')],{}),
 ('Erschöpft, zwei Stunden vor dem Lager, dunkel','normal',{'energie':20},[M('weiter',2,.004,nacht=True,rueckweg=1.1),M('biwak',10,.0006,rueckweg=1.3),runter(stunden=5,chance=.004,nacht=True)],{}),
]
print('%-60s'%'Lage'+''.join('%-26s'%c for c in CH))
for n,z,zu,ms,ex in LAGEN:
    r=[]
    for c,e in CH.items():
        p=Person('x',e,**zu);gr=[p]+([Person('partner',verletzt=ex['partner'])] if 'partner' in ex else [])
        m,h,g=wunsch(p,ms,grenze(p,z),gr);r.append('%s, %s (%d/%d)'%(m.art,h,g,grenze(p,z)))
    print('%-60s'%n+''.join('%-26s'%x[:25] for x in r))

# zufällige Leute
PAARE=[('waghalsig','vorsichtig'),('furchtlos','aengstlich'),('stur',),('geduldig','ungeduldig'),('ruhig','panik'),('entschlossen','unentschlossen'),('optimistisch','pessimistisch'),('anpassungsfaehig','starr'),('diszipliniert','undiszipliniert'),('stolz','bescheiden'),('teamspieler','egoistisch'),('treu',),('mitfuehlend','gefuehlskalt'),('aufopfernd',),('abgebrueht',),('verantwortungsbewusst','verantwortungslos'),('konfliktscheu','streitlustig'),('selbstsicher','unsicher'),('vertrauensvoll','misstrauisch'),('geborener_anfuehrer',),('kontrollierend','gelassen'),('unabhaengig',),('gesellig','verschlossen'),('ehrgeizig','ohne_ehrgeiz'),('wetteifernd',),('widerstandsfaehig','entmutigt'),('abenteuerlustig',),('visionaer',),('feminist',),('fels',)]
def zufall(r,name='x',**k):
    n=r.choices((3,4,5,6),(15,35,35,15))[0];e=[r.choice(p) for p in r.sample(PAARE,n)]
    kk={x:max(1,min(10,round(r.gauss(5.5,1.6)))) for x in KOENNEN};kk.update(k);return Person(name,e,**kk)
r=Zufall(7);N=20000
print('\nVon 100 zufälligen Leuten am Everest auf 8.500 m')
for t,kw in(('11 Uhr',dict(rueckweg=1.6)),('13 Uhr',dict(rueckweg=1.3)),('15 Uhr',dict(rueckweg=1.1,nacht=True)),('15 Uhr, Schnee und Wind',dict(rueckweg=.95,nacht=True,wetter='wind_schnee'))):
    c=Counter()
    for _ in range(N):
        p=zufall(r,hoehenkrank=r.choice((0,1,1,2)));p.energie=r.randint(25,60);p.verfassung=r.randint(40,90)
        m,h,g=wunsch(p,[M('weiter',3,.002,**kw),runter()],grenze(p,'traum',halb=True));c[h]+=1
    print('  %-26s'%t,{k:round(100*v/N) for k,v in c.items()})

print('\nGruppen am großen Projekt, Wetter wird schlecht. Was einer erkennt, wissen alle')
ERK={1:.2,2:.35,3:.5,4:.58,5:.67,6:.74,7:.81,8:.89,9:.95,10:1}
def lauf(art,ver,fk,n=4,N=5000):
    c=Counter();h=Counter();un=geg=gew=0
    for _ in range(N):
        g=[zufall(r,str(i)) for i in range(n)];g[0].k['fuehrung']=fk
        for p in g:
            p.energie=r.randint(30,80);p.verfassung=r.randint(45,95)
            for o in g:
                if o is not p:p.vertrauen[o.name]=max(0,min(100,r.gauss(ver,12)))
        kl=r.choice((.001,.004,.012)) if any(r.random()<ERK[p.k['risiko']] for p in g) else .0001
        rw=r.choice((1.1,1.3,1.6));we=r.choice(('wind','schnee','wind_schnee'));ms={};gz={}
        for p in g:
            s=max(-2,min(3,max(p.k['fels'],p.k['eis'])-6))
            ms[p.name]=[M('weiter',4,kl,summe=s+1,wetter=we,rueckweg=rw),runter(stunden=3,wetter=we),M('allein',4,max(kl,{3:0,2:.0005,1:.002,0:.01}.get(s,.06)),summe=s,wetter=we,rueckweg=rw,allein=True)]
            gz[p.name]=grenze(p,'gross')
        e=gruppe_entscheidet(g,ms,gz,'wetter',None if art=='ohne' else g[0],art,auftrag=art=='expedition')
        w=[x[0] for x in e['wunsch'].values()]
        if len(set(w))>1:
            un+=1;m=Counter(w[1:]).most_common(1)[0]
            if m[0]!=w[0] and m[1]*2>n-1:geg+=1;gew+=e['plan']==w[0]
            c['trennt sich']+=any(x in('weigert sich','geht allein weiter') for x in e['haltung'].values())
            c['jemand widerspricht']+=any(x=='widerspricht' for x in e['haltung'].values())
            for x in e['haltung'].values():h[x]+=1
    print('  %-10s %d Leute, Vertrauen %d, Führung %d: uneinig %d %%, gegen die Mehrheit gewinnt der Führer %d %%, von den uneinigen: trennt sich %d %%, jemand widerspricht laut %d %%'%(art,n,ver,fk,100*un/N,100*gew/max(1,geg),100*c['trennt sich']/un,100*c['jemand widerspricht']/un))
for a in(('ohne',70,5,4),('freunde',70,5,2),('freunde',70,5,4),('freunde',50,5,4),('freunde',30,5,4),('expedition',60,8,4),('expedition',50,5,4),('expedition',30,3,4),('expedition',60,8,8)):lauf(*a)

print('\nWer hilft? Von 100 zufälligen Leuten, Ziel ist der Lebenstraum')
# Lage des Helfers: Reserve für seinen eigenen Rückweg, wenn er so hilft (runterbringen, versorgen)
for t,en,hk,(rb,rv),cb,au in (('Alpen, harmlos',(50,90),(0,),(2,2),.0006,'gut'),('Alpen, Steinschlag',(50,90),(0,),(2,2),.006,'gut'),
  ('8.300 m, Helfer fit, er kann noch gehen',(50,75),(0,1),(1.3,1.6),.003,'gut'),('8.300 m, Helfer müde, er kann noch gehen',(25,45),(0,1),(1.05,1.3),.004,'gut'),
  ('8.300 m, Helfer müde, er kann kaum gehen',(25,45),(1,),(.95,1.2),.008,'gering'),('8.300 m, Helfer selbst am Ende',(10,20),(1,2),(.7,.95),.02,'gering'),
  ('8.300 m, nichts mehr zu machen',(25,45),(1,),(.5,1),.02,'keine')):
    print('  '+t)
    for nah in('fremder','bekannter','team','freund','eng'):
        c=Counter()
        for _ in range(4000):
            p=zufall(r,hoehenkrank=r.choice(hk));p.energie=r.randint(*en);p.verfassung=r.randint(40,90)
            c[helfen(p,nah,'traum',[('bringt ihn runter',M('a',3,cb,rueckweg=rb)),('versorgt ihn',M('b',.5,cb/3,rueckweg=rv))],au)]+=1
        print('     %-10s'%nah,', '.join('%s %d'%(k,round(v/40)) for k,v in c.most_common()))
print('\nKeine Aussicht mehr auf 8.300 m. Wer bleibt, bis der andere tot ist? Reserve des Helfers danach')
for rw in(1.6,1.3,1.1,.95):
    o=[]
    for nah in('team','freund','eng'):
        j=0
        for _ in range(4000):
            p=zufall(r,hoehenkrank=r.choice((0,1)));p.energie=r.randint(25,60);p.verfassung=r.randint(30,80)
            j+=helfen(p,nah,'traum',[],'keine',dableiben=M('bleiben',2,.0006,rueckweg=rw))!='geht'
        o.append('%s %d'%(nah,j/40))
    print('  %.2f: '%rw,', '.join(o))
print('\nWeg wiederfinden in einer Stunde:',{(o,w):round(100*findet_weg(o,0,1,w)) for o in(3,5,8) for w in('gut','schnee','sturm')})
print('Vermissten finden in 4 Stunden:',{(o,k):round(100*findet_vermissten(o,o,k,4,'gut')) for o in(3,5,8) for k in(0,1)})

print('\nTeilen')
A,B,C_=Person('A'),Person('B'),Person('C',verletzt=2)
ok=dict(allein_gefahr=20,grenze=55)
for n,t,w,sa in(('Zwei weiter, einer bringt den Verletzten runter',[[A,Person('D')],[B,C_]],[dict(summe_bester=1),dict(summe_bester=2)],True),
 ('Zwei weiter, der Verletzte allein runter',[[A,B],[C_]],[dict(summe_bester=1),dict(ok)],True),
 ('Der Verletzte wartet in der Hütte',[[A,B],[C_]],[dict(summe_bester=1),dict(ok,sicherer_platz=True)],True),
 ('Einer geht allein in schweres Gelände',[[A,C_],[B]],[dict(summe_bester=1),dict(allein_gefahr=60,grenze=55)],True),
 ('Nur ein Seil, beide Wege brauchen eins',[[A,Person('D')],[B,Person('E')]],[dict(summe_bester=1),dict(summe_bester=1)],False)):
    print('  %-50s'%n,darf_teilen(t,w,sa))
print('Zusammenschließen')
def zz(n,*a,v=50,eig=(),**k):
    x,y=Person('a',eig),Person('b');x.vertrauen['b']=y.vertrauen['a']=v;print('  %-50s'%n,zusammenschliessen(x,y,*a,**k))
zz('Hüfttiefer Schnee, beide müde, gleich schnell',33,18,33,18)
zz('Gutes Wetter, keiner braucht den anderen',18,18,18,18)
zz('Die anderen sind viel langsamer',33,28,40,18,tempo_ab=.6)
zz('Die anderen kommen ohne Seil nicht mehr runter',18,25,70,18)
zz('Dasselbe, aber auch für uns sehr gefährlich',30,50,90,50)
zz('Wir kommen allein nicht mehr runter',80,30,25,30)
zz('Beide wollen dieselbe Erstbesteigung',33,18,33,18,rivalen=True)
zz('Man traut ihnen nicht',33,18,33,18,v=25)
zz('Schneesturm, gemeinsam runter',50,35,50,35)
import time
g=[zufall(r,str(i)) for i in range(4)];gz={p.name:55 for p in g};ms={p.name:[M('weiter',4,.004,summe=0),M('umweg',6,.001),M('warten',12),runter()] for p in g}
t=time.time()
for _ in range(5000):gruppe_entscheidet(g,ms,gz,'wetter',g[0])
print('\nZeit je Gruppenentscheidung zu viert: %.3f ms'%((time.time()-t)/5))
print('\nWeigerung auflösen')
g=[Person(x) for x in 'ABCD'];e=dict(plan=0,haltung=dict(A='dafür',B='dafür',C='weigert sich',D='weigert sich'))
print('  zwei zu zwei:',weigerung_aufloesen(g,e,dict(summe_bester=1),dict(summe_bester=2))[0])
g=g[:2];e=dict(plan=0,haltung=dict(A='dafür',B='weigert sich'))
print('  zu zweit am schweren Berg:',weigerung_aufloesen(g,e,dict(allein_gefahr=70,grenze=55),dict(allein_gefahr=50,grenze=55)))
print('  zu zweit auf leichtem Weg:',weigerung_aufloesen(g,e,dict(allein_gefahr=20,grenze=55),dict(allein_gefahr=15,grenze=55))[0])
