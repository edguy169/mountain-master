import statistics as st,itertools
from zufall import Zufall
from entscheiden import Person,Moeglichkeit
import entscheiden as E, krise as KR
from leiten import *
PAARE=[('waghalsig','vorsichtig'),('ehrgeizig','ohne_ehrgeiz'),('stur','anpassungsfaehig'),('mitfuehlend','gefuehlskalt'),('teamspieler','egoistisch'),('unsicher','selbstsicher'),('treu','unabhaengig'),('verantwortungsbewusst','verantwortungslos'),('stolz','bescheiden'),('diszipliniert','undiszipliniert'),('geduldig','ungeduldig'),('kontrollierend','gelassen'),('gesellig','verschlossen'),('wetteifernd','konfliktscheu')]
def zp(n,r,**k):                                        # 3 bis 6 Eigenschaften wie im Konzept
    e=[r.choice(a) for a in r.sample(PAARE,r.randint(3,6))];w={x:r.randint(4,8) for x in('eis','fels','risiko','ueberleben','fuehrung','ausdauer','hoehe')};w.update(k);return Person(n,e,**w)
def pz(x,n):return '%3d %%'%round(100*x/n)
if __name__=='__main__':
    r=Zufall(1);N=4000
    print('KRANKHEIT VERSCHWEIGEN (krank 30, Vertrauen zum Leiter 60)')
    L=Person('L',fuehrung=6)
    for ziel in('normal','gross','traum'):
        z=0;ez=0;en=0
        for _ in range(N):
            p=zp('p',r);p.vertrauen={'L':r.gauss(60,12)};v=verschweigt(p,30,ziel,L);z+=v
            if p.eig&{'ehrgeizig','stolz'}:en+=1;ez+=v
        print('  Ziel %-7s'%ziel,pz(z,N),'insgesamt,',pz(ez,en),'der Ehrgeizigen und Stolzen')
    for a,b,n in((Person('A',ueberleben=8),Person('B',ueberleben=5),'Arzt 8, Nachbar 5'),(None,Person('B',ueberleben=5),'kein Arzt, Nachbar 5'),(None,None,'allein im Zelt')):
        t=[next((d for d in range(1,15) if faellt_auf(30,a,b,'team',r)),15) for _ in range(2000)];print('   ',n,'fällt auf nach',st.median(t) if st.median(t)<15 else 'nie','Tagen')
    print('\nDER LEITER UND DER ARZT. Ab wann schickt er runter?')
    for e in((),('vorsichtig',),('waghalsig',),('waghalsig','egoistisch')):
        for v,k in((30,5),(50,5),(70,8)):
            A=Person('A',ueberleben=k);q=Person('L',e);q.vertrauen={'A':v};print('  %-22s Vertrauen %d, Können %d: ab %d'%('+'.join(e) or 'normal',v,k,next(x for x in range(24,101) if kranker(q,x,arzt=A) in('runter','sofort runter'))))
    print('\nREDEN. 12 Leute, 60 Tage, jedem geht es im Schnitt jeden Tag 0,7 schlechter')
    for f in(3,6,9):
        ve=[];an=[]
        for _ in range(60):
            q=Person('L',fuehrung=f);T=[zp(str(i),r) for i in range(12)];V={p.name:r.gauss(75,8) for p in T};zu={};g=0
            for tag in range(60):
                for p in T:V[p.name]=max(0,V[p.name]-max(0,r.gauss(.7,1)))
                for was,w in mit_wem_reden(q,T,V,{},zu,tag,r):
                    if was=='Mut machen':V[w]+=1 if f<=4 else 2 if f<=7 else 3
                    zu[w]=tag;g+=1
            ve.append(st.mean(V.values()));an.append(g)
        print('  Führung',f,'Verfassung am Ende %.0f, Gespräche %.0f'%(st.mean(ve),st.mean(an)))
    print('\nAUFBRUCH');
    for n,h,g in(('Eisbruch, 5 Stunden, 4 davon müssen gefroren sein',5,4),('Lhotse-Flanke 6 Stunden',6,None),('Alpengrat 7 Stunden, Rinne nach 2',7,2),('Gipfeltag 12 Stunden',12,None)):
        print('  %-52s'%n,{e or 'normal':aufbruch(Person('x',(e,) if e else ()),h,g) for e in('','waghalsig','vorsichtig')})
    print('\nFUNK. Falscher Alarm, weil zweimal hintereinander nichts durchkommt, je Gruppe in 60 Tagen')
    for j,q in((1963,.62),(1990,.69),(2020,.76)):
        m=(1-q)**Z['funk']['versuche_je_meldung'];print('  ',j,'eine Meldung fällt aus %.1f %%, falscher Alarm %.0f %%'%(100*m,100*(1-(1-m*m)**119)))
    print('\nSEILE. Anteil nicht mehr guter Stücke 1963 nach 10 Wochen (4 % je Woche)')
    for pr in(0,.55):
        a=0.
        for _ in range(10):a=(a+(1-a)*.04)*(1-pr)
        print('   wöchentlich geprüft, Risikoeinschätzung 6' if pr else '   nie geprüft','%.1f %%'%(100*a))
    print('\nAUFGABEN. 10 am Tag, 12 Leute');
    for f in(3,8):
        for e in('','kontrollierend','gelassen'):
            o=[]
            for _ in range(300):
                q=Person('L',(e,) if e else (),fuehrung=f);T=[zp(str(i),r) for i in range(12)];q.vertrauen={p.name:r.gauss(56,10) for p in T};s,an,li=abgeben(q,10,T);o.append(li)
            print('  Führung %d %-14s schafft selbst %d, bleibt liegen %.1f'%(f,e or 'normal',s,st.mean(o)))
    print('\nSAUERSTOFF Everest, 2 Gipfelleute (23 Stunden steigen, 2 Nächte) und 2 Helfer (12 Stunden, 1 Nacht):',{e or 'normal':sauerstoff(Person('x',(e,) if e else ()),[(23,2),(23,2),(12,1),(12,1)]) for e in('','waghalsig','vorsichtig')})
    print('\nHOCHTRÄGER WEIGERN SICH, schwerer Tag im Eisbruch')
    for ch,n in((.001,'ruhig'),(.004,'gefährlich'),(.02,'sehr gefährlich'),(.06,'lebensgefährlich')):
        z={}
        for _ in range(600):
            q=Person('L',fuehrung=6);H=[zp(str(i),r) for i in range(8)]
            for p in H:p.vertrauen={'L':r.gauss(58,12)}
            x=weigerung(H,q,Moeglichkeit('weiter',6,chance=ch,summe=3),[Moeglichkeit('umweg',7,chance=ch/4,summe=2)] if r.random()<.3 else [])[0];z[x]=z.get(x,0)+1
        print('   %-16s'%n,{k:pz(v,600) for k,v in z.items()})
    print('\nUMKEHRZEIT Everest, dunkel um 18:30, Abstieg 5 Stunden:',{e or 'normal':umkehrzeit(Person('x',(e,) if e else ()),18.5,5) for e in('','waghalsig','vorsichtig')})
    print('\nHÄLT ER DIE UMKEHRZEIT EIN?')
    for ziel in('normal','gross','traum'):
        print('  Ziel %-7s'%ziel,', '.join('noch %s Stunden %s'%(h,pz(sum(haelt_absprache((lambda p:(p.vertrauen.update({'L':r.gauss(62,12)}),p)[1])(zp('p',r)),L,ziel,h) for _ in range(N)),N)) for h in(4,2,1)))
    print('\nAUF EIGENE FAUST, je großer Expedition (8 Leute in den oberen Lagern, 2 gute Gipfeltage)')
    def solo(vorne_eng,ziel,M=3000):
        z=0
        for _ in range(M):
            q=Person('L',fuehrung=6);ja=False
            for i in range(8):
                p=zp(str(i),r,eis=r.randint(5,8));p.energie=r.gauss(72,14);p.vertrauen={'L':r.gauss(58,13)}
                m=Moeglichkeit('weiter',11,chance=r.choice([.002,.004,.008]),summe=p.k['eis']-4,rueckweg=r.choice([1.1,1.3,1.6]),allein=True)
                ja|=alleingang(p,ziel,m,q,0,r.random()<.5,'eng' if vorne_eng and i==0 else 'freund' if r.random()<.15 else None)
            z+=ja
        return pz(z,M)
    print('   niemand Enges vorne',solo(False,'gross'),'| ein Bruder vorne',solo(True,'gross'))
    G=Person('Günther',('ehrgeizig','wetteifernd','ungeduldig'),eis=7,fels=8,energie=80);G.vertrauen={'L':50};m=Moeglichkeit('weiter',10,chance=.004,summe=2,rueckweg=1.1,allein=True);q=Person('L',fuehrung=5)
    print('   Nanga Parbat 1970, Ehrgeiziger, Bruder vorne:',alleingang(G,'gross',m,q,0,True,'eng'),'| niemand vorne:',alleingang(G,'gross',m,q,0,True,None))
    print('\nGIPFELSTART. Wetter oben zu 45 % gut, bleibt meistens ein paar Tage gleich. 30 Tage Zeit, 5 Tage bis oben, 8 Tage im Ganzen')
    def wetter(n):
        w=[r.random()<.45]
        for _ in range(n):w.append(r.random()<(.75 if w[-1] else .2))
        return w
    for jahr,g in((1963,(.71,.60,.49)),(2020,(.94,.80,.65))):
        for e in('waghalsig','','vorsichtig'):
            gut=los=0;wt=[]
            for _ in range(3000):
                w=wetter(60);p=Person('p',(e,) if e else ())
                for t in range(31):
                    vh=[]
                    for d in range(10):
                        q=g[0] if d<=3 else g[1] if d<=7 else g[2];ri=r.random()<q;vh.append('gut' if w[t+d]==ri else 'schlecht')
                    x=gipfelstart(p,vh,5,30-t,8)
                    if x=='los':los+=1;gut+=w[t+5];wt.append(t);break
                    if x=='zu spät':break
            print('  %d %-10s geht los %s, Gipfeltag dann wirklich gut %s, wartet im Schnitt %.0f Tage'%(jahr,e or 'normal',pz(los,3000),pz(gut,los),st.mean(wt)))
    print('\nANDERE EXPEDITIONEN. Darf man die Seile mitbenutzen?')
    for s in(35,50,65):
        print('  Sympathie',s,{b or 'nichts':pz(sum(darf_mitbenutzen(zp('a',r),None,s,(b,) if b else ()) for _ in range(800)),800) for b in('','wissen','hilft_seile_legen')},'Rivalen mit Hilfe',pz(sum(darf_mitbenutzen(zp('a',r),None,s,('hilft_seile_legen',),True) for _ in range(800)),800))
    print('\nHEIMGEHEN');p=Person('p',ueberleben=5)
    for n,a in(('Alpenhütte, 1 Gehtag',(1,False,2,100,50)),('Everest 1963, 16 Gehtage allein',(16,False,20,2000,1700)),('Everest mit einem Träger',(16,True,20,2000,1700)),('mit Träger, aber ohne Geld',(16,True,20,200,1700))):print('  %-34s'%n,kann_heim(p,*a))
    print('\nABBAU',abbauen(Person('L'),[('Lager 4',60,900,55,2),('Lager 3',90,1200,38,2),('Lager 2',250,2500,25,3),('Lager 1',80,800,30,1)],8,[Person(str(i),energie=r.choice([40,60,75])) for i in range(8)]))
