# Probe: Wie hoch, wie viele Nächte und wie oft soll man zum Anpassen hoch? (P60, P64, Vorschlag zu P172)
import random
def zw(tab,x):
    k=sorted(tab)
    if x<=k[0]:return tab[k[0]]
    for a,b in zip(k,k[1:]):
        if x<=b:return tab[a]+(tab[b]-tab[a])*(x-a)/(b-a)
    return tab[k[-1]]
LUECKE={1:.60,3:.66,5:.71,8:.80,10:.85};STUECK={1:850,3:1150,5:1450,8:1900,10:2200};GRENZE={1:6600,3:6800,5:7000,10:7000}
ZEHR=[(8000,70),(7500,35),(7000,20),(6500,10),(6000,5),(5500,2)];FAK={1:2,2:1.75,3:1.5,4:1.25,5:1,6:.8,7:.6,8:.4,9:.25,10:.1}
class P:
    def __init__(s,h,a,r):
        s.h=h;s.a=a;s.k=0.;s.deckel=100.;s.max=0.
        b=max(0,(10-h)/5) if h>5 else 1;s.g=1+(r.triangular(.75,1.35,1)-1)*b
    def tag(s,schlaf,hoch=None):
        """Ein Tag. schlaf: Schlafhöhe, hoch: höchster Punkt am Tag."""
        hoch=hoch or schlaf;d=1-(1-zw(LUECKE,s.h))**(1/7);g=zw(GRENZE,s.h)
        if schlaf>s.a:s.a+=d*(min(g,schlaf)-s.a) if min(g,schlaf)>s.a else 0
        elif hoch>s.a:s.a+=.45*d*max(0,min(g,hoch)-s.a)
        if schlaf<3000:s.a-=(s.a-2500)/3/7
        dk=45*((schlaf-s.a)*s.g-zw(STUECK,s.h))/1000
        s.k=min(100,max(0,s.k+max(-40,dk)));s.max=max(s.max,s.k)
        z=next((v for m,v in ZEHR if schlaf>=m),0)*FAK[s.h]/7
        s.deckel=max(30,min(100,s.deckel-z)) if z else min(100,s.deckel+(25 if schlaf<4500 else 10)/7)
def anmarsch(h,r,bl=5364):
    p=P(h,2500,r)
    for i in range(14):p.tag(2800+(bl-2800)*min(1,(i+1)/13))
    return p
LAGER={'Everest':(5364,[6065,6400,7200,7900],8849),'7.000er':(4600,[5400,6100,6600],7200),'6.000er':(4300,[5100],6300)}
def push_ok(p,bl,L,pech=1.15):
    """Schätzt der Leiter: Geht der Gipfelgang ohne ernste Höhenkrankheit? Ein Tag je Lager, dann wieder runter."""
    a=p.a;k=0.;d=1-(1-zw(LUECKE,p.h))**(1/7)
    for s in L:
        if s>a:a+=d*max(0,min(zw(GRENZE,p.h),s)-a)
        k=max(0,k+max(-40,45*((s-a)*(1+(pech-1)*(1 if p.h<=5 else (10-p.h)/5))-zw(STUECK,p.h))/1000))
    return k<24
def plan(h,ziel,anteil,naechte,pause,r,regel=True,wartet=0,pech=1.15):
    """Runden: immer so hoch, wie anteil mal das verträgliche Stück erlaubt, naechte oben, dann pause unten."""
    bl,L,_=LAGER[ziel];p=anmarsch(h,r,bl);t=0;runden=0
    for _ in range(wartet):p.tag(bl);t+=1
    while regel and not push_ok(p,bl,L,pech) and t<70 and runden<8:
        hin=[x for x in L if x<=p.a+anteil*zw(STUECK,h)] or [None]
        z=hin[-1];runden+=1
        if z is None or z>8000:
            for _ in range(3):p.tag(bl);t+=1
            continue
        weg=[x for x in L if x<z];
        for x in weg[-1:]:p.tag(x);t+=1               # eine Nacht auf halbem Weg
        for _ in range(naechte):
            if p.k>=46:break
            p.tag(z);t+=1
        for _ in range(pause):p.tag(bl);t+=1
    t1=t;vor=p.max;a=p.a;de=p.deckel;p.max=0
    for x in L+[L[-1],bl]:p.tag(x);t+=1                  # Gipfelgang
    return t1,runden,vor,p.max,a,de
if __name__=='__main__':
    N=2000
    def zeile(h,z,an,na,pa,pech):
        r=random.Random(1);R=[plan(h,z,an,na,pa,r,pech=pech) for _ in range(N)];m=lambda i:sum(x[i] for x in R)/N
        return '%4.0f Tage, %.1f Runden, krank beim Anpassen %2.0f %%, beim Gipfelgang %2.0f %%, angepasst %5.0f m, Obergrenze %3.0f'%(m(0),m(1),100*sum(x[2]>=46 for x in R)/N,100*sum(x[3]>=46 for x in R)/N,m(4),m(5))
    print('Everest. Runde so hoch wie 0,9 mal das verträgliche Stück. Nächte oben und Tage unten, dazu wie vorsichtig der Leiter rechnet')
    for h in(3,4,5,6,8):
        for name,pech in(('mutig',1.0),('normal',1.15),('vorsichtig',1.3)):
            print('  Höhe %d %-10s'%(h,name),zeile(h,'Everest',.9,3,3,pech))
    print('Everest, normal, andere Längen')
    for na,pa in((1,2),(2,2),(3,2),(3,3),(4,3),(5,3)):print('  %d oben, %d unten  Höhe 5:'%(na,pa),zeile(5,'Everest',.9,na,pa,1.15))
    print('Andere Ziele, normal')
    for z in('7.000er','6.000er'):
        for h in(3,5,8):print('  %s Höhe %d'%(z,h),zeile(h,z,.9,3,3,1.15))
    print('Nur im Basislager warten, Höhe 5')
    for w in(7,21,42):
        r=random.Random(1);R=[plan(5,'Everest',0,0,0,r,False,w) for _ in range(N)]
        print('  %d Tage: krank beim Gipfelgang %2.0f %%'%(w,100*sum(x[3]>=46 for x in R)/N))

def stufen(h,ziel,naechte,pause,runden,r,arzt=True):
    """Ablauf aus P173: jede Runde ein Lager höher, oben naechte Nächte, dann ins Basislager. Auf dem Weg je Lager eine Nacht.
    Wer Stufe 2 erreicht, bricht die Runde ab und wiederholt das Lager."""
    bl,L,_=LAGER[ziel];p=anmarsch(h,r,bl);t=0;i=0;ab=0;n=0
    while i<runden and n<12:
        n+=1;ok=True
        for x in L[:i]+[L[i]]*naechte:
            p.tag(x);t+=1
            if arzt and p.k>=24:ok=False;ab+=1;break
        for _ in range(pause):p.tag(bl);t+=1
        while p.k>=10:p.tag(bl);t+=1
        if ok:i+=1
    vor=p.max;a=p.a;de=p.deckel;p.max=0
    for x in L+[L[-1],bl]:p.tag(x);t+=1
    return t-len(L)-2,ab,vor,p.max,a,de
if __name__=='__main__':
    print('\nP173, Lager für Lager. Everest mit Lagern auf 6.065, 6.400, 7.200, 7.900 m')
    for h in(3,4,5,6,8):
        for na in(1,2):
            for ru in(1,2,3):
                r=random.Random(1);R=[stufen(h,'Everest',na,3,ru,r) for _ in range(N)];m=lambda i:sum(x[i] for x in R)/N
                print('  Höhe %d, %d Nächte, bis Lager %d: %4.1f Tage, abgebrochen %.1f, krank beim Anpassen %2.0f %%, beim Gipfelgang leicht %2.0f %% ernst %2.0f %%, angepasst %.0f m, Obergrenze %3.0f'%(h,na,ru,m(0),m(1),100*sum(x[2]>=46 for x in R)/N,100*sum(24<=x[3]<46 for x in R)/N,100*sum(x[3]>=46 for x in R)/N,m(4),m(5)))

def ablauf(h,ziel,folge,naechte,r,gipfel,warm=0,pause=3):
    """folge: Lagernummer je Runde. gipfel: Schlafhöhen beim Gipfelgang. warm: Nächte vorher an einem anderen Berg auf 6.000 m."""
    bl,L,_=LAGER[ziel];p=anmarsch(h,r,bl);t=0
    for _ in range(warm):p.tag(6000)
    for i in folge:
        for x in L[:i]+[L[i]]*naechte:
            p.tag(x);t+=1
            if p.k>=24:break
        for _ in range(pause):p.tag(bl);t+=1
        while p.k>=10:p.tag(bl);t+=1
    vor=p.max;p.max=0
    for x in gipfel+[bl]:p.tag(x);t+=1
    return t-len(gipfel)-1,0,vor,p.max,p.a,p.deckel
if __name__=='__main__':
    def z(name,h,*a,**k):
        r=random.Random(1);R=[ablauf(h,*a[:3],r,*a[3:],**k) for _ in range(N)]
        print('  Höhe %d %-44s %4.1f Tage, krank beim Anpassen %2.0f %%, beim Gipfelgang leicht %2.0f %% ernst %2.0f %%, Ödemgefahr (ab 72) %2.0f %%'%(h,name,sum(x[0] for x in R)/N,100*sum(x[2]>=46 for x in R)/N,100*sum(24<=x[3]<46 for x in R)/N,100*sum(x[3]>=46 for x in R)/N,100*sum(x[3]>=72 for x in R)/N))
    G=LAGER['Everest'][1]+[7900]
    print('\nSchwächere brauchen mehr Runden, das letzte Lager wird wiederholt')
    for h in(3,4):
        for f in([0,1,2],[0,1,2,2],[0,1,1,2,2],[0,0,1,1,2,2]):z('Runden '+'-'.join(str(i+1) for i in f)+', 2 Nächte',h,'Everest',f,2,G)
    print('7.000er, Runden bis vorletztes Lager')
    for h in(3,5,8):
        for f in([0],[0,1]):
            for na in(1,2):z('Runden bis %d, %d Nächte'%(f[-1]+1,na),h,'7.000er',f,na,LAGER['7.000er'][1]+[6600])
    print('6.000er ohne Runde')
    for h in(1,3,5):z('keine Runde',h,'6.000er',[],1,LAGER['6.000er'][1]+[5100])
    print('Sprint am Everest: normale Runden oder keine, dann mit wenigen Nächten hoch und runter')
    for h in(5,6,8,10):
        z('ohne Runde, 4 Lager',h,'Everest',[],1,G)
        z('ohne Runde, 2 Nächte',h,'Everest',[],1,[6400,7900])
        z('ohne Runde, 1 Nacht auf 7.900',h,'Everest',[],1,[7900])
        z('bis Lager 2, 1 Nacht auf 7.900',h,'Everest',[0,1],1,[7900])
        z('bis Lager 3, 1 Nacht auf 7.900',h,'Everest',[0,1,2],2,[7900])

# Echte Programme, Nacht für Nacht. Quellen: Pugh und Ward 1957 (Alpine Journal), IMG Everest 2024, Global Summit Guide Gasherbrum I
def anm(bis,tage):return [2800+(bis-2800)*min(1,(i+1)/(tage-1)) for i in range(tage)]
ECHT={
 'Everest 1953 (Hunt)':(anm(4000,16)+([5500]*3+[4000]*3)*3+[5000,5460]+([5460]*2+[5900,6200,6460]+[5460]*2)*4+[5000]*3+[5460,6200,6460],[7000,7300,7900,8500,7900]),
 'Everest 2024 (IMG)':(anm(5364,10)+[5364]*3+[4900,5300]+[5364]*5+[6065]*2+[6400]*2+[6065]+[5364]*5+[6400]*2+[7200,6400]+[5364]*5,[6400,6400,7200,7900,7900]),
 'Gasherbrum I, drei Runden':(anm(5000,10)+[5000]*3+[5900]+[5000]*3+[5900,6400,6400]+[5000]*4+[5900,6400,7100]+[5000]*6,[5900,6400,7100,7100]),
 'Everest, nur Basislager':(anm(5364,14)+[5364]*21,[6065,6400,7200,7900,7900]),
}
def echt(h,vor,gipfel,r,o2):
    p=P(h,2500,r)
    for x in vor:p.tag(x)
    a=p.a;v=p.max;p.max=0
    for x in gipfel:
        if o2 and x>=7000:          # Flasche: Lücke zählt über 6.000 m nur halb (P64)
            g=p.g;d=x-p.a;dk=45*(d/2*g-zw(STUECK,h))/1000;p.k=min(100,max(0,p.k+max(-40,dk)));p.max=max(p.max,p.k)
        else:p.tag(x)
    return v,p.max,a,p.deckel
if __name__=='__main__':
    print('\nEchte Programme mit unseren Regeln')
    for n,(v,g) in ECHT.items():
        for o2 in(False,True):
            for h in(3,4,5,6,8):
                r=random.Random(1);R=[echt(h,v,g,r,o2) for _ in range(N)]
                print('  %-26s %-12s Höhe %d, %d Tage vorher, angepasst %.0f m, beim Anpassen ernst %2.0f %%, beim Gipfelgang leicht %2.0f %% ernst %2.0f %%, Obergrenze %3.0f'%(n,'mit Flasche' if o2 else 'ohne',h,len(v),sum(x[2] for x in R)/N,100*sum(x[0]>=46 for x in R)/N,100*sum(24<=x[1]<46 for x in R)/N,100*sum(x[1]>=46 for x in R)/N,sum(x[3] for x in R)/N))

def p173(h,ziel,extra,r,gipfel):
    """Regel P173: Runde 1 bis Lager 1 (2 Nächte), Runde 2 bis Lager 2 (2 Nächte), Runde 3 bis Lager 3 (1 Nacht), nicht über 7.300 m,
    nie ins letzte Lager. Pausen unten 3, 4, 5 Tage. Kopfweh: runter und Runde wiederholen. extra: letzte Runde so oft zusätzlich."""
    bl,L,_=LAGER[ziel];p=anmarsch(h,r,bl);t=0;ziele=[i for i,x in enumerate(L[:-1]) if x<=7300]
    plan=[(i,[2,2,1][min(i,2)]) for i in ziele]+[(ziele[-1],1)]*extra if ziele else []
    i=0;wdh=0
    while i<len(plan) and t<90:
        k,na=plan[i];ok=True
        for x in L[:k]+[L[k]]*na:
            p.tag(x);t+=1
            if p.k>=24:ok=False;break
        for _ in range([3,4,5][min(k,2)]):p.tag(bl);t+=1
        while p.k>=10:p.tag(bl);t+=1
        if ok:i+=1
        else:
            wdh+=1
            if wdh>4:i+=1
    v=p.max;p.max=0;a=p.a
    for x in gipfel:p.tag(x)
    return t,wdh,v,p.max,a,p.deckel
if __name__=='__main__':
    print('\nRegel P173 (ohne Flasche)')
    for z in LAGER:
        L=LAGER[z][1]
        for h in(3,4,5,6,8):
            for e in(0,1,2):
                r=random.Random(1);R=[p173(h,z,e,r,L+[L[-1]]) for _ in range(N)]
                print('  %-8s Höhe %d, %d Zusatzrunden: %4.1f Tage, wiederholt %.1f, beim Anpassen ernst %2.0f %%, Gipfelgang leicht %2.0f %% ernst %2.0f %%'%(z,h,e,sum(x[0] for x in R)/N,sum(x[1] for x in R)/N,100*sum(x[2]>=46 for x in R)/N,100*sum(24<=x[3]<46 for x in R)/N,100*sum(x[3]>=46 for x in R)/N))

def nach_hoehe(h,bl,L,extra,r,schritt=900,top=7300,start=14):
    """P173 ohne feste Lagerzahl: Jede Runde endet im höchsten Lager, das höchstens 'schritt' über dem Schlafplatz der letzten Runde liegt.
    Unterwegs wird nur geschlafen, wo der Tag endet (rund 900 Höhenmeter)."""
    p=anmarsch(h,r,bl);t=0;ziele=[];letzt=bl;frei=[x for x in L[:-1] if x<=top]
    while True:
        k=[x for x in frei if letzt<x<=letzt+schritt]
        if not k:
            k=[x for x in frei if x>letzt][:1]
            if not k:break
        letzt=k[-1];ziele.append(letzt)
    ziele+=ziele[-1:]*extra
    def weg(a,z):
        o=[];c=a
        while z-c>900:
            k=[x for x in L if c<x<=c+900 and x<z] or [x for x in L if c<x<z][:1]
            if not k:break
            c=k[-1];o.append(c)
        return o
    for n,z in enumerate(ziele):
        for x in weg(bl,z)+[z]*(1 if z>=7000 else 2):
            p.tag(x);t+=1
            if p.k>=24:break
        for _ in range(min(3+n,5)):p.tag(bl);t+=1
        while p.k>=10:p.tag(bl);t+=1
    v=p.max;p.max=0
    for x in weg(bl,L[-1])+[L[-1]]*2:p.tag(x)
    return t,ziele,v,p.max
if __name__=='__main__':
    print('\nRunden nach Höhe, gleicher Berg mit verschiedenen Lagerplänen')
    PL={'Everest 1953, acht Lager':(5460,[5900,6200,6460,6700,7000,7300,7900,8500]),'Everest heute, vier Lager':(5364,[6065,6400,7200,7900]),
        'Everest mit drei Lagern':(5364,[6400,7200,7900]),'Everest mit zwei Lagern':(5364,[6400,7900]),'7.000er mit fünf Lagern':(4600,[5000,5400,5800,6200,6600]),'7.000er mit zwei Lagern':(4600,[5500,6400])}
    for n,(b,L) in PL.items():
        for h in(4,5,6,8):
            r=random.Random(1);R=[nach_hoehe(h,b,L,0,r) for _ in range(N)]
            print('  %-26s Höhe %d, Runden bis %s: %4.1f Tage, beim Anpassen ernst %2.0f %%, Gipfelgang leicht %2.0f %% ernst %2.0f %%'%(n,h,R[0][1],sum(x[0] for x in R)/N,100*sum(x[2]>=46 for x in R)/N,100*sum(24<=x[3]<46 for x in R)/N,100*sum(x[3]>=46 for x in R)/N))
    print('\nHöhe 5: so viele Zusatzrunden, bis höchstens 10 % ernst krank werden')
    for n,(b,L) in PL.items():
        for h in(4,5,6):
            for e in range(8):
                r=random.Random(1);R=[nach_hoehe(h,b,L,e,r) for _ in range(800)]
                q=100*sum(x[3]>=46 for x in R)/800
                if q<=10:break
            print('  %-26s Höhe %d: %d Runden %s, %3.0f Tage, ernst %2.0f %%'%(n,h,len(R[0][1]),R[0][1],sum(x[0] for x in R)/800,q))
