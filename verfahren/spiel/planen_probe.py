from zufall import Zufall
from entscheiden import Person,Moeglichkeit
import entscheiden as E
from leiten import *
from leiten_probe import zp
A=Person('Anna',('waghalsig',),fuehrung=5,orientierung=4,risiko=4);B=Person('Ben',(),fuehrung=7,orientierung=7,risiko=8);C=Person('Carl',('vorsichtig',),fuehrung=4,risiko=5,ueberleben=8);G=[A,B,C]
for p in G:p.vertrauen={o.name:62 for o in G}
plan=[Moeglichkeit('Plan',9,chance=.004,summe=2,rueckweg=1.1),Moeglichkeit('früher los',10,chance=.001,summe=2,rueckweg=1.5),Moeglichkeit('anderes Ziel',6,chance=.0002,summe=3,rueckweg=1.6)]
print('Wer plant:',wer_plant(G,A).name,'| ohne Lust:',wer_plant(G,A,False).name,'| Aufgaben',aufgaben_verteilen(G))
n,mit,ab=plan_einigen(G,{p.name:plan for p in G},A,{p.name:E.grenze(p,'normal') for p in G});print('Annas knapper Plan wird zu:',plan[n].art,'| kommen mit',mit,'| sagen ab',ab)
r=Zufall(1);z=0;N=3000;U={};AB=0
for _ in range(N):
    T=[zp(str(i),r,fuehrung=r.randint(2,8)) for i in range(5)]
    for p in T:p.vertrauen={o.name:r.gauss(60,8) for o in T}
    z+=anfuehrer(T) is not None
    i=T[0];ms={p.name:plan for p in T};k,_,ab=plan_einigen(T,ms,wer_plant(T,i),{p.name:E.grenze(p,'normal') for p in T});U[plan[k].art]=U.get(plan[k].art,0)+1;AB+=len(ab)
print('Fünf Freunde: Anführer bestimmt %d %%, aus dem knappen Plan wird'%(100*z/N),{k:'%d %%'%(100*v/N) for k,v in U.items()},'Absagen je Gruppe %.2f'%(AB/N))
