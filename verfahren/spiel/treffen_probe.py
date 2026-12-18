"""Probe zum Treffen mit dem zweiten Mentor (P188): wie viel Ansehen hat man mit 16 und 17?
Nur ein Überschlag. Bergwerte und Stufen wie P127, jede weitere Leistung zählt 5 % weniger."""
import random
MAL={5:.5,6:1,7:2,8:3,9:5,10:7}
def mal(s):return .2 if s<=4 else MAL[min(s,10)]
BERG=((100,.05),(50,.15),(25,.40),(10,.40))
def ansehen(fels,tage,jahre,rng):
    w=[]
    for i in range(int(tage/2*jahre)):            # im Schnitt zwei Tage je Tour
        b=rng.choices([x for x,_ in BERG],[y for _,y in BERG])[0]
        s=round(fels)+rng.choices((-1,0,1),(.3,.5,.2))[0]
        w.append(b*mal(s))
    w.sort(reverse=True)
    return sum(x*.95**i for i,x in enumerate(w))
# Fels mit 16 und 17 (Mitte) aus jugend_probe.py
F={('normal','normal'):(4.2,4.6),('normal','gut'):(4.6,4.9),('normal','elite'):(5.0,5.5),('normal','aussergewoehnlich'):(5.3,5.8),
   ('alles','normal'):(5.0,5.1),('alles','gut'):(5.2,5.3),('alles','elite'):(6.1,6.15),('alles','aussergewoehnlich'):(6.3,6.7)}
if __name__=='__main__':
    rng=random.Random(1)
    for (art,t),(f16,f17) in F.items():
        tage=20 if art=='normal' else 50
        a=sorted(ansehen(f16,tage,1.25,rng) for _ in range(4000));b=sorted(ansehen((f16+f17)/2,tage,2.25,rng) for _ in range(4000))
        q=lambda x,g:round(100*sum(v>=g for v in x)/len(x))
        print(f'{art:7}{t:18} mit 16 Mitte {a[2000]:4.0f}, mit 17 {b[2000]:4.0f} | ueber 150/200/300 mit 16: {q(a,150)}/{q(a,200)}/{q(a,300)} %, mit 17: {q(b,150)}/{q(b,200)}/{q(b,300)} %')
