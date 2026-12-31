# Probe zum Anmarsch (P74, P171). Wie lange dauert er mit Pausen, wie oft passiert etwas, wie viel Zeit geht verloren?
import json,os,random
from collections import Counter
A=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/anmarsch.json'),encoding='utf8'))['basislager']
PAUSE={'mutig':.5,'normal':1,'vorsichtig':1.5}          # Ruhetage je 500 m Schlafhöhe über 3.000 m
def weg(name,jahr,flug=False):
    b=next(x for x in A if x['basislager']==name);s=[x for x in b['start'] if x['ab']<=jahr][-1];t=s['gehtage'];h0=s['hoehe_m']
    if flug:
        f=[x for x in b['flug'] if x['ab']<=jahr];
        if f:t=f[-1]['gehtage'];h0=2800
    return b,s,t,h0
def pausen(b,h0,art): return round(max(0,b['hoehe_m']-max(3000,h0))/500*PAUSE[art])
def lauf(b,t,h0,art,r,traeger,karakorum,nass,fuehrung=5):
    """Ein Anmarsch Tag für Tag. Gibt Tage und was passiert ist."""
    tag=0;geh=0;c=Counter();p=pausen(b,h0,art)
    while geh<t:
        tag+=1;geh+=1;rest=t-geh
        if traeger>=20 and r.random()<(.02 if karakorum else .01)*(4 if rest<2 else 1):
            c['Träger streiken']+=1
            if r.random()>.1*fuehrung:tag+=1             # sonst geeinigt oder mehr bezahlt
        if r.random()<(.02 if nass else .005):c['Brücke oder Weg weg']+=1;tag+=r.choice((1,1,2))
        if r.random()<.005*(traeger>0):c['Last verloren']+=1
        if r.random()<.08/7*4:c['jemand krank']+=1        # 8 % je Person und Woche (P65), vier Leute
        if geh/t>.6 and b['hoehe_m']>3800 and r.random()<.04:c['Schnee oder Sturm']+=1;tag+=1
    return tag+p,c,p
if __name__=='__main__':
    r=random.Random(3)
    print('%-42s %5s %7s %7s %14s  %s'%('Weg','Gehen','Pausen','gesamt','meistens','was je Anmarsch passiert'))
    for n,j,fl,tr,ka,na in(('Everest Süd',1963,0,200,0,0),('Everest Süd',1975,1,60,0,0),('Everest Süd',2010,1,20,0,0),('K2',1963,0,150,1,0),('K2',2000,0,100,1,0),('Masherbrum und Hushe-Tal',1963,0,80,1,0),('Nanga Parbat Diamir',1963,0,60,1,0),('Makalu',1963,0,150,0,1),('Cordillera Blanca',1963,0,0,0,0)):
        b,s,t,h0=weg(n,j,fl);G=[];C=Counter()
        for _ in range(4000):
            g,c,p=lauf(b,t,h0,'normal',r,tr,ka,na);G.append(g);C+=c
        G.sort();print('%-42s %5d %7d %7.1f %6d bis %-4d  %s'%(n+' '+str(j)+(' mit Flug' if fl else ''),t,p,sum(G)/len(G),G[400],G[3600],', '.join('%s %.2f'%(k,v/4000) for k,v in C.most_common()) ))
