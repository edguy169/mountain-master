import random
from entscheiden import *
from krise import *
TR=[('waghalsig','vorsichtig'),('ehrgeizig','ohne_ehrgeiz'),('stur','anpassungsfaehig'),('mitfuehlend','gefuehlskalt'),('teamspieler','egoistisch'),('unsicher','selbstsicher'),('treu','unabhaengig'),('verantwortungsbewusst','verantwortungslos')]
def zufall_person(n,r,f=None):
    e=[]
    for a,b in TR:
        x=r.random()
        if x<.2:e.append(a)
        elif x<.4:e.append(b)
    return Person(n,e,fuehrung=f or r.randint(2,8))
def tod(titel,kl,ht,zk,ursache,tote,gefahr,enge,freunde,ht_naehe,f=7,N=1500,vertr=65,u=1,reich=False):
    r=random.Random(4);A={'macht weiter':0,'bleibt unten':0,'geht heim':0};ex=0;hx=0
    for _ in range(N):
        L=Person('L',[a for a in zufall_person('x',r).eig],fuehrung=f);T=[zufall_person('k%d'%i,r) for i in range(kl)];H=[zufall_person('h%d'%i,r) for i in range(ht)]
        vk,vh=r.gauss(vertr,12),r.gauss(vertr,12)           # der eine Leiter ist beliebter als der andere
        for p in T:p.vertrauen={'L':r.gauss(vk,10)}
        for p in H:p.vertrauen={'L':r.gauss(vh,10)}
        l,_x=nach_tod(L,'traum','team',ursache,tote,gefahr,[],None,unglueck=u);an=[]
        for i,p in enumerate(T):
            x,_a=nach_tod(p,zk,'eng' if i<enge else 'freund' if i<enge+freunde else 'team',ursache,tote,gefahr,[L],L,unglueck=u);A[x]+=1;an.append(x)
        ha=[nach_tod(p,'normal',ht_naehe,ursache,tote,gefahr,[L],L,hochtraeger=True,unglueck=u)[0] for p in H];hw=not H or hochtraeger_machen_weiter(ha)
        if not hw and reich:      # der Leiter bietet mehr Lohn und fragt noch einmal
            hw=hochtraeger_machen_weiter([nach_tod(p,'normal',ht_naehe,ursache,tote,gefahr,[L],L,hochtraeger=True,mehr_lohn=True,unglueck=u)[0] for p in H])
        hx+=hw
        ex+=l=='macht weiter' and an.count('macht weiter')>=2 and hw
    s=sum(A.values());print('%-46s weiter %3d %%, Kletterer %s, Hochträger machen weiter %3d %%'%(titel,100*ex/N,' '.join('%s %d %%'%(k,round(100*v/s)) for k,v in A.items()),100*hx/N))
if __name__=='__main__':
    print('NACH EINEM TODESFALL, echte Fälle')
    tod('Everest 1963, 1 Toter im Eisbruch (weiter)',19,37,'gross','route',1,30,0,3,'bekannter')
    tod('Everest 1970 Japan, 6 Tote im Eisbruch (weiter)',20,30,'gross','route',6,30,0,0,'team')
    tod('Everest 1982 Kanada, 4 Tote (Teil ging heim)',15,25,'gross','route',4,30,0,5,'team',u=2,reich=True)
    tod('Everest 1974 Frankreich, 6 Tote (Schluss)',15,30,'gross','route',6,33,0,6,'team',f=4)
    tod('Everest 2014, 16 Tote (Saison zu Ende)',10,30,'gross','route',16,30,0,0,'freund',reich=True)
    tod('Kleines Team, enger Freund tot',3,0,'gross','route',1,30,2,1,'team')
    print('\nLAGER ZERSTÖRT, 25 Tage übrig. Alles neu 22 Tage, weniger Lager 15, andere Route 18, nur ein schneller Versuch 10')
    def wege():return[Ausweg('alles reparieren',22,35,4,8),Ausweg('weniger Lager',15,42,4,4),Ausweg('andere Route',18,45,4,4,andere_route=True),Ausweg('ein schneller Versuch',10,50,2)]
    for tage in(40,25,18,12):
        for e in((),('vorsichtig',),('waghalsig',),('stur',),('starr',)):
            for f in(3,8):
                r=random.Random(2);Z={}
                for _ in range(1000):
                    w,_n=leiter_waehlt(Person('L',e,fuehrung=f),Stand(tage,10,20),wege(),'gross',r.gauss(0,1));n=w.name if w else 'Schluss';Z[n]=Z.get(n,0)+1
                print('  %2d Tage %-11s Führung %d: %s'%(tage,e[0] if e else 'normal',f,', '.join('%s %d %%'%(k,v/10) for k,v in sorted(Z.items(),key=lambda x:-x[1]))))
    print('\nAUSSICHT, Suchtrupp braucht 1 Tag hin')
    for h in(5500,6500,7500,8300):
        for s in('zelt','biwak','nichts'):print('  %d m %-6s'%(h,s),' '.join('Tag %s %s'%(str(t).replace('.',','),aussicht(h,s,t,1,2)) for t in(.5,1,2,3,4,6)))
    print('\nSUCHTRUPP von 8 Leuten, wie viele gehen'); 
    for g in(30,60,80,95):
        r=random.Random(3);print('  Gefahr',g,{a:round(sum(len(suchtrupp([zufall_person(str(i),r) for i in range(8)],{'0':'eng','1':'freund'},'gross',g,a)) for _ in range(400))/400,1) for a in('gut','gering','keine')})
    print('\nVON AUSSEN');
    for a in(('geht','steil',6400,3,1,5),('liegt','schnee',6400,5,1,5),('liegt','steil',7900,4,2,2),('liegt','steil',8500,10,1,1),('liegt','flach',5400,4,1,9)):print('  ',a,von_aussen(*a))
    print('   Beinbruch im Basislager ohne Funk, 12 Gehtage bis zum Telefon:',meldung_tage(False,12),'Tage bis zur Meldung')
    print('\nGELD');
    for z in('normal','gross','traum'):print('  ',z,geld_knapp(Person('L'),3000,8000,z,12,21,30),geld_knapp(Person('L'),3000,2000,z,12,21,30))
