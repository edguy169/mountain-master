"""Probe zu P306"""
from zusammen_weg import *
print('Wochenende, Woche, zwei Wochen zu zweit in M ohne Fahrt',[kosten(t) for t in(2,7,14)],'mit zwei Kindern',[kosten(t,2) for t in(2,7,14)])
def jahre(weg,reise,n=10):
    s=75
    for j in range(n):
        d=max(0,weg-3);g=int(d);s-=sum(5*(i+1) for i in range(g))+(d-g)*5*(g+1);s=min(80,s+12-weg)
        if reise:s=wirkt(s,reise)
        if s<45:return j+1
    return 'hält'
for w in(3,4,5,6):print(w,'Monate weg im Jahr, ohne Reise und mit zwei Wochen zusammen:',jahre(w,0),jahre(w,14))
assert [sympathie(t) for t in(1,2,6,7,14,30)]==[0,1,1,3,5,5] and wirkt(79,14)==80 and wirkt(90,14)==90 and wirkt(60,14,4)==62 and kosten(14)==560
print('Verfassung 35 nach zwei Wochen Urlaub, und zwei Wochen Arbeit auf Normal',verfassung(35,14),35+10*1+4*3)
assert verfassung(35,14)==91 and verfassung(35,14,30)==70
print('ok')
