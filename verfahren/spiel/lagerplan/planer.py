import random,statistics as st
g=open('gehzeit.py').read().split("print('1.200")[0];exec(g)
# Route = Liste (hoehe, art) ; art: Aufschlag Gelaende; Plaetze alle 50-100 m ausser wo kein
def stunden(v,a,b,last,gel,o2=0):
    n=20;t=0;hm=150+50*v
    for i in range(n):
        h=a+(b-a)*(i+.5)/n;t+=abs(b-a)/n/hm*(ip(MIT if o2 else OH,h) if b>a else 1+(ip(MIT if o2 else OH,h)-1)/2)/(1 if b>a else 5/3)
    return t*gel*last*1.15
def lager(basis,gipfel,v,gel,kein=(),maxh=6,tag=16,o2=0):
    L=[basis]
    while True:
        h=L[-1]
        if stunden(v,h,gipfel,1,gel(h),o2)+stunden(v,gipfel,h,1,gel(h),o2)<=tag: return L[1:]
        x=h;best=None
        while x<gipfel-100:
            x+=50
            if stunden(v,h,x,1.17,gel((h+x)/2))>maxh:break
            if not any(a<x<b for a,b in kein):best=x
        if best is None:best=x
        L.append(best)
B={'Everest Suedseite':(5300,8850,lambda h:1.3,((5500,5950),(6700,7200)),1),
'K2 Abruzzi':(5000,8611,lambda h:1.6,((5200,5900),(6200,6600),(7400,7600)),1),
'Nanga Parbat':(4250,8125,lambda h:1.4,(),0),
'7.000er':(4600,7200,lambda h:1.3,(),0),'6.500er':(4500,6500,lambda h:1.3,(),0),'Mont Blanc ab Tal':(1000,4808,lambda h:1.1,(),0),'Viertausender ab Huette':(2900,4200,lambda h:1.6,(),0)}
if __name__=='__main__':
    for n,(b,gi,ge,k,o) in B.items():
        for v in(3,5,7,9): print(n,'Tempo',v,lager(b,gi,v,ge,k,o2=o))
        print('   ohne Flasche, Tempo 5',lager(b,gi,5,ge,k,o2=0))
