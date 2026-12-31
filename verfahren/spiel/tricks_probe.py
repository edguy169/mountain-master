"""Probe zu P240: Wie viele Kletterer machen welchen Trick?"""
import json, os, random
W=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
T=json.load(open(os.path.join(W,'erzaehlen.json')))['trickst'];E=json.load(open(os.path.join(W,'eigenschaften_verteilung.json')))
A,V,S=T['anstand'],T['versuchung'],T['schwere']
def punkte(charakter,sympathie,ziel,rivale):
    c=[x.lower() for x in charakter]
    a=A['immer']+(sympathie-50)/5+sum(A.get(x,0) for x in c)
    v=V.get(ziel,0)+(V['rivale_will_dasselbe'] if rivale else 0)+sum(V.get(x,0) for x in c if x in('wetteifernd','ehrgeizig','stolz'))
    return a,v
def macht(trick,charakter,sympathie,ziel,rivale=True):
    a,v=punkte(charakter,sympathie,ziel,rivale);return v>a+S[trick]
if __name__=='__main__':
    r=random.Random(2);G=E['grundgewicht']['Charakter'];N=E['anzahl']['Charakter'];X=E['schliesst_aus']
    aus={}
    for x in(X if isinstance(X,list) else X.get('Charakter',[])):
        if isinstance(x,list):
            for a in x:aus.setdefault(a,set()).update(set(x)-{a})
    def wurf():
        n=int(r.choices(list(N),list(N.values()))[0]);c=[]
        while len(c)<n:
            t=r.choices(list(G),list(G.values()))[0]
            if t not in c and not any(t in aus.get(y,()) for y in c):c.append(t)
        return c
    L=[wurf() for _ in range(20000)]
    print('%-24s'%'Anteil der Leute',*['%-22s'%x for x in('gross, fremd (40)','Traum, fremd (40)','Traum, zerstritten (20)','Traum, Freund (60)')])
    for t in S:print('%-24s'%t,*['%-22s'%('%.1f %%'%(100*sum(macht(t,c,s,z) for c in L)/len(L))) for z,s in(('gross',40),('traum',40),('traum',20),('traum',60))])
    print(macht('opfer beschuldigen',['Egoistisch','Gefühlskalt','Wetteifernd'],25,'traum'),macht('falsches erzählen',['Treu','Ehrgeizig'],30,'traum'))
