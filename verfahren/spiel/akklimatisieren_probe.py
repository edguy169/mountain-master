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
