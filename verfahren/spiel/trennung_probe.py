"""Probe zu P265: Ab wann trennt sich der Partner, und wie oft kommt das vor?"""
import json,os,random,copy
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json')));T,W=D['trennung'],D['wegsein']
def ehe(jahr):
    k=sorted((int(a),b) for a,b in T['ehe_tiefer'].items())
    if jahr<=k[0][0]:return k[0][1]
    for (a,x),(b,y) in zip(k,k[1:]):
        if jahr<=b:return x+(y-x)*(jahr-a)/(b-a)
    return k[-1][1]
def punkt(e,verheiratet=None,kinder=False):
    return T['punkt']+5*sum(x in e for x in T['frueher_je_5'])-5*sum(x in e for x in T['spaeter_je_5'])-10*sum(x in e for x in T['spaeter_10'])-(ehe(verheiratet) if verheiratet else 0)-(T['kinder_unter_18_tiefer'] if kinder else 0)
def chance(unter,anlass):
    if unter<=0:return 0
    return min(T['hoechstens'],T['chance_je_punkt_bei_anlass']*unter) if anlass else max(0,unter-T['ohne_anlass_ab_mehr_als'])*T['ohne_anlass_je_punkt_im_monat']
def leben(r,e,weg,verheiratet=None,jahre=10):
    gr=W['monate_im_jahr']
    for k,x in W['mal'].items():gr*=x if k in e else 1
    pkt=punkt(e,verheiratet);s=75;gewarnt=False
    for m in range(jahre*12):
        anlass=False
        if m%12>=weg:s=min(W['zuhause_bis'],s+W['zuhause_je_monat'])
        if m%12==weg:
            d=max(0,weg-gr*(W['mal_sympathie_ab_80'] if s>=80 else 1));g=int(d);minus=sum(5*(i+1) for i in range(g))+(d-g)*5*(g+1);s-=minus;anlass=minus>0
        if s>=pkt+T['gewarnt_bis_ueber_punkt']:gewarnt=False
        if s<pkt:
            if not gewarnt:gewarnt=True;continue
            if r.random()<chance(pkt-s,anlass):return m/12
if __name__=='__main__':
    g=P.D['grundgewicht']['Charakter'];alt=copy.deepcopy(g)
    for e in('Abenteuerlustig','Waghalsig','Furchtlos','Wetteifernd'):g[e]*=.5
    for e in('Vorsichtig','Ängstlich','Gesellig','Ohne Ehrgeiz'):g[e]*=2
    r=random.Random(5);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(3000)];g.update(alt)
    p=[punkt(e) for e in L];print('früher, normal, später in %:',[round(100*sum(f(x) for x in p)/len(p)) for f in(lambda x:x>45,lambda x:x==45,lambda x:x<45)])
    print('unter dem Punkt: mit Anlass, ohne Anlass im Monat',{u:(round(100*chance(u,1)),round(100*chance(u,0))) for u in(2,5,10,15,20)})
    Q={}
    for n,v in(('nur zusammen',None),('Ehe 1963',1963),('Ehe 2000',2000)):
        Q[n]=[round(100*sum((leben(r,e,w,v) or 99)<=5 for e in L)/len(L)) for w in(3,4,5,6)];print(n,'nach 5 Jahren weg bei 3, 4, 5, 6 Monaten: ',Q[n])
    assert Q['nur zusammen'][0]<=3 and Q['Ehe 1963'][2]<Q['nur zusammen'][2] and punkt({'treu'},1963,True)==15
    # Umziehen (P266)
    U=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json')))['umziehen']
    q=lambda e,l=0:sum(x in e for x in U['plus'])-sum(x in e for x in U['minus'])+l
    def kommt_mit(e,wohin,lage=0,zelt=False):return zelt or U['braucht'][wohin] is None or q(e,lage)>=U['braucht'][wohin]
    for w in U['braucht']:print('zieht mit,',w,[round(100*sum(kommt_mit(e,w,l) for e in L)/len(L)) for l in(0,1,-1)],'normal, liebt einen sehr, mit Schulkind')
    assert all(kommt_mit(e,'Ausland, andere Sprache',zelt=True) for e in L)
