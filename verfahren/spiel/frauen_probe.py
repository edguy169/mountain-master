"""Probe zu P274: Wer nimmt Frauen mit, und kommen Expeditionen nur mit Frauen überhaupt zustande?"""
import json,os,random
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','frauen.json')));M=D['leiter_nimmt_frau_mit'];X=D['frauenexpedition']
def braucht(jahr,klein=False):
    w=[v for k,v in sorted(M['braucht_grosse_expedition'].items()) if int(k)<=jahr][-1];return None if w is None else w+(M['kleine_tour'] if klein else 0)
def punkte(e,kennt=False,zureden=False):
    return 3*any(x in e for x in M['plus_3'])+sum(x in e for x in M['plus'])-sum(x in e for x in M['minus'])+kennt+zureden
def nimmt(e,jahr,klein=False,kennt=False,zureden=False):
    b=braucht(jahr,klein);return b is None or punkte(e,kennt,zureden)>=b
def anteil(jahr):return .05 if jahr<1970 else .05+.05*(jahr-1970)/10 if jahr<1980 else .10+.05*(jahr-1980)/10 if jahr<1990 else .15
def lauf(r,von,bis,mit_will):
    """Jede Kletterin erreicht über Bekannte rund 120 von 620 Leuten. mit_will: so viele davon haben Zeit, Können und Lust."""
    n=0;W=[]
    for j in range(von,bis):
        while len(W)<620*anteil(j):W.append(dict(e={x.lower() for x in P.kletterer(r,'Westeuropa')[1]},f=r.random()<.4,nein=-9,pause=0))
        W=[w for w in W if r.random()>.07]
        for w in W:
            if not w['f'] or j<w['pause']:continue
            L={x.lower() for x in P.kletterer(r,'Westeuropa')[1]}                 # einmal im Jahr fragt sie wegen einer großen Expedition
            if not nimmt(L,j,kennt=r.random()<.3):w['nein']=j
            traum=r.random()<(.06 if 'feminist' in w['e'] or 'geborener anführer' in w['e'] else .005)
            if traum or(j-w['nein']<=3 and w['e']&{'feminist','ehrgeizig','entschlossen','geborener anführer'} and r.random()<1/3):
                da=sum(r.random()<mit_will for _ in range(int(120*anteil(j))))
                if da>=X['mindestens']-1:n+=1;w['pause']=j+4;w['nein']=-9
    return n
if __name__=='__main__':
    r=random.Random(2);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(8000)];a=lambda f:round(100*sum(map(f,L))/len(L))
    for j in(1963,1975,1985,2000):print(j,'große Expedition %d %%, kennt sie gut %d %% | kleine Tour %d %%'%(a(lambda e:nimmt(e,j)),a(lambda e:nimmt(e,j,kennt=True)),a(lambda e:nimmt(e,j,True))),'| Feministen %d %%'%(100*sum(nimmt(e,j) for e in L if 'feminist' in e)/sum('feminist' in e for e in L)))
    for m in(.15,.3,.45):print('von den erreichbaren Frauen kommen %d %% mit | Frauenexpeditionen in zehn Jahren:'%(100*m),{'%d bis %d'%(v,b-1):round(sum(lauf(random.Random(s),v,b,m) for s in range(30))/30,1) for v,b in((1963,1973),(1973,1983),(1983,1993))})
    assert nimmt({'feminist'},1963) and not nimmt({'starr'},1975) and nimmt({'starr','stur'},2005)
