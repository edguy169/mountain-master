"""Probe: wen die Kletterer 1963 schon kennen (P204). Grobe Welt mit Städten und Bergregionen, gut 600 Leute."""
import json,math,random,pathlib,collections,statistics as st
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/bekannte_zum_start.json').read_text());G=D['passung']
L={ # Land: (Leute, Städte, Bergregionen)
'Deutschland':(45,[(48.1,11.6),(48.8,9.2),(50.9,7),(52.5,13.4),(51,13.7)],[(47.6,13),(47.4,11.1),(50.9,14.2),(49.7,11.4)]),
'Österreich':(54,[(48.2,16.4),(47.3,11.4),(47.8,13),(47.1,15.4)],[(47.1,12.7),(47.6,12.3),(47.5,13.6),(46.9,10.9),(47.2,11.9),(47.2,10.4),(47.4,11.4)]),
'Schweiz':(58,[(47.4,8.5),(46.9,7.4),(46.2,6.1)],[(46.5,8),(46.4,9.9),(46.3,9.6),(46,7.7),(46.9,10.1),(46.8,8.6)]),
'Großbritannien':(37,[(51.5,-.1),(53.5,-2.2),(53.4,-1.5),(55.9,-4.3)],[(56.8,-5),(53.1,-4),(54.5,-3.2),(57.1,-3.7)]),
'Frankreich':(34,[(48.9,2.4),(45.2,5.7),(45.8,4.8)],[(45.9,6.9),(42.8,.1),(44.9,6.4)]),
'Italien':(32,[(45.5,9.2),(45.1,7.7),(46.5,11.4),(45.9,9.4)],[(46.5,11.9),(46.2,10.9),(46.5,10.5),(45.5,7.3),(45.9,7.7),(42.5,13.6)]),
'USA':(90,[(39.7,-105),(47.6,-122.3),(37.8,-122.4),(34.1,-118.2),(40.7,-74)],[(37.2,-118.7),(37.7,-119.6),(40.2,-105.6),(48.6,-121.2),(47.5,-121),(45.4,-121.7),(43.7,-110.8),(43,-109.6),(47.8,-123.7),(43.9,-103.5),(33.8,-116.7)]),
'Kanada':(45,[(49.3,-123.1),(51,-114.1),(43.7,-79.4)],[(51.2,-115.6),(51.2,-117.5),(49.7,-123.1)]),
'Japan':(46,[(35.7,139.7),(34.7,135.5),(35.2,136.9)],[(36.3,137.6),(35.4,138.7),(36.8,138.9),(36,138.4),(35.6,138.2)]),
'Polen':(29,[(50.1,19.9),(52.2,21)],[(49.2,20)]),
'Tschechoslowakei':(18,[(50.1,14.4),(49.2,16.6),(48.1,17.1),(49.1,20.3)],[(49.2,20.1)]),
'Sowjetunion':(30,[(55.8,37.6),(59.9,30.3),(43.2,76.9),(41.7,44.8),(42.9,74.6)],[(43.3,42.5),(43,77)]),
'China':(18,[(39.9,116.4),(30.7,104)],[(29.6,101.9)]),'Indien':(20,[(28.6,77.2),(27,88.3)],[(32.2,77.2),(30.7,79)]),
'Neuseeland':(9,[(-43.5,172.6),(-41.3,174.8)],[(-43.6,170.1)]),'Argentinien':(9,[(-34.6,-58.4),(-32.9,-68.8)],[(-41.1,-71.4)]),
'Südkorea':(10,[(37.6,127),(35.9,128.6)],[]),'Spanien':(8,[(40.4,-3.7),(41.4,2.2),(43.3,-2.9)],[(42.6,.5)]),'Australien':(4,[(-33.9,151.2),(-37.8,145)],[(-33.7,150.3)]),
'Chile':(2,[(-33.4,-70.7)],[]),'Peru':(2,[(-12,-77),(-9.5,-77.5)],[]),'Norwegen':(2,[(59.9,10.8),(60.4,5.3)],[]),'Schweden':(2,[(59.3,18.1)],[]),'Slowenien':(5,[(46.1,14.5)],[(46.4,13.8)]),'Südafrika':(2,[(-33.9,18.4),(-26.2,28)],[])}
def seite(a):
    if a['l']=='China':return 'China'
    return 'Ost' if a['l'] in('Polen','Tschechoslowakei','Sowjetunion') or a['o'] in((51,13.7),(50.9,14.2)) else 'West'
E='abenteuerlustig geduldig ungeduldig vorsichtig waghalsig teamspieler egoistisch gesellig verschlossen unabhängig kontrollierend gelassen diszipliniert undiszipliniert verantwortungsbewusst verantwortungslos anpassungsfähig starr entschlossen unentschlossen wetteifernd mitfühlend gefühlskalt treu aufopfernd'.split()+['x%d'%i for i in range(24)]
GEGEN=[('unabhängig','kontrollierend'),('vorsichtig','waghalsig'),('teamspieler','egoistisch'),('verantwortungsbewusst','verantwortungslos'),('mitfühlend','gefühlskalt'),('diszipliniert','undiszipliniert'),('anpassungsfähig','starr'),('geduldig','ungeduldig'),('entschlossen','unentschlossen'),('gesellig','verschlossen')]
GLEICH=['geduldig','gesellig','vorsichtig','waghalsig','teamspieler','verantwortungsbewusst','treu']
def km(a,b):
    p,q=math.radians(a[0]),math.radians(b[0]);d=math.radians(b[1]-a[1])
    return 1.25*6371*math.acos(min(1,math.sin(p)*math.sin(q)+math.cos(p)*math.cos(q)*math.cos(d)))
def passung(a,b):
    e,f=a['e'],b['e'];s=sum(x in e and x in f for x in GLEICH)+('aufopfernd' in e and 'teamspieler' in f)+('unabhängig' in e and 'gelassen' in f)
    s+=G['gegensatz_P94']*sum((x in e and y in f)or(y in e and x in f) for x,y in GEGEN)
    return s+G['gleicher_schwerpunkt']*(a['sp']==b['sp'])+G['je_100_km']*km(a['o'],b['o'])/100
def darf(a,b):return seite(a)==seite(b)
def welt(r):
    W=[]
    for l,(n,st_,be) in L.items():
        for _ in range(n):
            k=r.choices((0,1,2,3),(5,20,20,55))[0];al=[r.uniform(18,20),r.uniform(20,23),r.uniform(24,26),27+r.expovariate(1/8)][k]
            best=r.choices((3,4,5,6,7,8,9),[(17,33,50,0,0,0,0),(0,25,38,25,12,0,0),(0,0,43,29,14,9,5),(0,0,43,28,14,9,6)][k])[0]
            W.append(dict(l=l,o=r.choice(st_ if r.random()<.6 or not be else be),a=min(al,60),b=best,e=set(r.sample(E,r.choices((3,4,5,6),(15,35,35,15))[0])),sp=r.randrange(4),p=None,t=set()))
    return W
def verteilen(W,r):
    kand=[]
    for i,a in enumerate(W):
        for j in range(i):
            b=W[j]
            if darf(a,b) and abs(a['b']-b['b'])<=D['koennen_abstand_hoechstens'] and abs(a['a']-b['a'])<=D['alter_abstand_hoechstens']:
                d=km(a['o'],b['o']);s=passung(a,b)
                kand.append((d>D['umkreis_km'],-(s+r.random()*.5),i,j,d,s))
    kand.sort()
    will=[r.random()<(D['partner_anteil']['Unabhängig oder Verschlossen'] if a['e']&{'unabhängig','verschlossen'} else D['partner_anteil']['normal']) for a in W]
    platz=[(2 if a['a']<20 else 3 if a['a']<24 else 4 if a['a']<27 else 5)+('gesellig' in a['e'])-('verschlossen' in a['e']) for a in W]
    for w,_,i,j,d,s in kand:
        if will[i] and will[j] and W[i]['p'] is None and W[j]['p'] is None and s>=G['mindestens']-(3 if w else 0):W[i]['p']=(j,d);W[j]['p']=(i,d)
    for w,_,i,j,d,s in kand:
        if w or s<G['mindestens']:continue
        if (W[i]['p'] or(0,0))[0]==j and W[i]['p']:continue
        if len(W[i]['t'])<platz[i]-1 and len(W[j]['t'])<platz[j]-1:W[i]['t'].add(j);W[j]['t'].add(i)
def auffuellen(W,r):
    """Wer in der Gegend nicht genug findet, bekommt Freunde von weiter weg, auch aus anderen Ländern."""
    for i in r.sample(range(len(W)),len(W)):
        a=W[i];ziel=1 if a['a']<24 else 2
        while len(a['t'])+(a['p'] is not None)<ziel:
            k=[j for j,b in enumerate(W) if j!=i and j not in a['t'] and not(a['p'] and a['p'][0]==j) and darf(a,b) and abs(a['b']-b['b'])<=2 and abs(a['a']-b['a'])<=15]
            if not k:break
            j=max(k,key=lambda j:passung(a,W[j])+r.random()*.5);a['t'].add(j);W[j]['t'].add(i)
def bekannte(W,r):
    h=D['bekannte_herkunft'];voll=[max(1,min(D['bekannte_hoechstens'],int(a['a']-18))) for a in W]
    for a in W:a['k']=set()
    for i in r.sample(range(len(W)),len(W)):
        a=W[i]
        for _ in range(voll[i]*3):
            if len(a['k'])>=voll[i]:break
            w=r.choices((0,1,2),list(h.values()))[0];j=r.randrange(len(W))
            for _ in range(200):
                b=W[j]
                if j!=i and len(b['k'])<voll[j] and darf(a,b) and j not in a['k'] and j not in a['t'] and not(a['p'] and a['p'][0]==j) and (w==2 or (w==1 and km(a['o'],b['o'])<=2000) or (w==0 and km(a['o'],b['o'])<=250)):
                    a['k'].add(j);b['k'].add(i);break
                j=r.randrange(len(W))
if __name__=='__main__':
    r=random.Random(4);W=welt(r);verteilen(W,r);auffuellen(W,r);bekannte(W,r);n=len(W)
    print(n,'Leute, mit Partner',round(100*sum(a['p'] is not None for a in W)/n),'%, Partner im Umkreis',round(100*sum(a['p'] is not None and a['p'][1]<=250 for a in W)/n),'%')
    for lo,hi in((18,20),(20,24),(24,27),(27,61)):
        g=[a for a in W if lo<=a['a']<hi];print(lo,'bis',hi,'| Leute',len(g),'| Truppe ohne Partner',round(st.mean(len(a['t']) for a in g),1))
    print('ganz allein',sum(a['p'] is None and not a['t'] for a in W))
    for l in('Schweiz','Großbritannien','USA','Kanada','Japan','Polen','Sowjetunion','Neuseeland','Norwegen'):
        g=[a for a in W if a['l']==l];print(l,'Partner',round(100*sum(a['p'] is not None for a in g)/len(g)),'% Truppe',round(st.mean(len(a['t']) for a in g),1))
    gg=[sum((x in a['e'] and y in W[a['p'][0]]['e'])or(y in a['e'] and x in W[a['p'][0]]['e']) for x,y in GEGEN)>0 for a in W if a['p']]
    print('Partner mit Gegensatz',round(100*sum(gg)/len(gg)),'%')
    alle=lambda i:W[i]['k']|W[i]['t']|({W[i]['p'][0]} if W[i]['p'] else set())
    print('Bekannte im Schnitt',round(st.mean(len(a['k']) for a in W),1))
    for l in ('Norwegen','Neuseeland','Schweiz','Deutschland','Großbritannien','USA','Japan','Polen','Tschechoslowakei','Sowjetunion','China'):
        g=[i for i,a in enumerate(W) if a['l']==l]
        aus=[sum(W[j]['l']!=l for j in alle(i)) for i in g]
        uber=[len({k for j in alle(i) for k in alle(j)}|alle(i)) for i in g]
        print(l,'| kennt',round(st.mean(len(alle(i)) for i in g),1),'| davon Ausland',round(st.mean(aus),1),'| ohne Ausland',round(100*sum(x==0 for x in aus)/len(g)),'% | über gemeinsame Bekannte erreichbar',round(st.mean(uber)))
