"""Probe zu P273: Wie viele Mentorenpaare gibt es unter rund 620 Kletterern? Grobe Welt über 20 Jahre.
Angenommen ist nur, wie oft eine Tour mit einem viel Besseren zustande kommt, wenn man ihn fragt."""
import random,sys
import bekannte_probe as W,eigenschaften_probe as P,mentor_probe as M,begegnung_probe as G,bedeutung_probe as B,talent_und_bedeutung_probe as T
ENDE=M.D['ende']['schueler_fehlen_weniger_als_punkte']
AN=dict(niedrig=40,normal=30,gut=20,elite=9,aussergewoehnlich=1)
V={(s,t):T.verlauf(s,t,80) for s in T.TAGE for t in AN}
def mensch(r,land,ort,alter):
    sp,e=P.kletterer(r,'Westeuropa');e={x.lower() for x in e};t=r.choices(list(AN),list(AN.values()))[0]
    return dict(l=land,o=ort,a=alter,sp=sp,e=e,t=t,s=B.bedeutung(e,t),k=set(),m=None,z=[],lebt=True,war=False,h=False,dauer=0)
def koennen(p,feld):
    v=V[p['s'],p['t']][min(80,int(p['a']))];return v-(0 if p['sp']==feld else 1 if 'Allrounder' in(p['sp'],feld) else 2)
def lauf(r,tour,jahre=20,sucht=True):
    Q=W.welt(r);L=[mensch(r,x['l'],x['o'],int(x['a'])) for x in Q];orte=[(x['l'],x['o']) for x in Q];neu=0;stand=[];dauer=[];ende={'eingeholt':0,'weg':0}
    def kenne(p,n):
        for _ in range(n):
            f=r.random();g=250 if f<.5 else 2000 if f<.9 else 1e9
            K=[q for q in r.sample(L,min(len(L),200)) if q is not p and W.darf(p,q) and W.km(p['o'],q['o'])<=g]
            if K:q=r.choice(K);p['k'].add(id(q));q['k'].add(id(p))
    for p in L:kenne(p,min(15,max(0,p['a']-18))//2)
    for j in range(jahre):
        I={id(p):p for p in L}
        for p in L:
            kenne(p,1 if r.random()<.5 else 0)
        for p in L:                                                      # p ist der mögliche Schützling
            if p['h']:continue
            if p['m']:
                m=p['m'];p['dauer']+=1
                if not m['lebt'] or koennen(m,p['sp'])-koennen(p,p['sp'])<ENDE:
                    ende['eingeholt' if m['lebt'] else 'weg']+=1;dauer.append(p['dauer'])
                    if p in m['z']:m['z'].remove(p)
                    p['m']=None
                continue
            # Wer ernsthaft klettert und unter 30 ist, sucht einmal im Jahr gezielt, auch über gemeinsame Bekannte (P84)
            K=set(p['k'])
            if sucht and p['s']!='hobby' and p['a']<30:
                for i in p['k']:K|=I[i]['k'] if i in I else set()
                w=1
            else:w=0
            def geht(m):
                return m is not p and M.passt(koennen(m,p['sp'])-koennen(p,p['sp']),m['a']-p['a'],len(m['z']),m['h']) and G.punkt((p['sp'],p['e']),(m['sp'],m['e']))!='gegensatz' and M.will(m['e'],p['t'],m['h'])
            if w:
                C=[m for m in (I.get(i) for i in K) if m and m is not p and m['a']-p['a']>=8 and koennen(m,p['sp'])-koennen(p,p['sp'])>=M.D['muss_passen']['punkte_besser_im_schwerpunkt_des_schuelers']]
                C.sort(key=lambda m:-koennen(m,p['sp']));C=r.sample(C[:10],min(1,len(C)))     # einen von den zehn Besten, ob er will, weiß man vorher nicht
            else:C=[m for m in (I.get(i) for i in p['k']) if m and r.random()<.03]
            for m in C:
                if (not w or r.random()<tour) and geht(m):
                    p['m']=m;m['z'].append(p);p['dauer']=0;p['war']=True;neu+=1;break
        stand.append(sum(p['m'] is not None for p in L))
        for p in L:p['a']+=1
        # Im Jahr kommen 42 dazu und 42 hören auf. Wer ab 35 aufhört, geht zur Hälfte in Halbrente und bleibt als Mentor da
        aktiv=[p for p in L if not p['h']];g=[.2+max(0,p['a']-28)**1.3/20 for p in aktiv];raus=set()
        while len(raus)<len(aktiv)-611+42:raus.add(r.choices(range(len(aktiv)),g)[0])
        for i in raus:
            p=aktiv[i]
            if p['a']>=35 and r.random()<.5:p['h']=True
            else:p['lebt']=False
        for p in L:
            if p['h'] and p['a']>=70:p['lebt']=False
            if (not p['lebt'] or p['h']) and p['m']:p['m']['z'].remove(p);p['m']=None
        L=[p for p in L if p['lebt']]
        for _ in range(42):
            q=mensch(r,*r.choice(orte),r.choices((19,21,25),(30,50,20))[0]);L.append(q);kenne(q,3)
    J=[p for p in L if p['a']<35 and not p['h']];return neu/jahre,stand,sum(dauer)/max(1,len(dauer)),100*sum(p['war'] for p in J)/len(J),ende,L
if __name__=='__main__':
    print('Rund 620 Aktive, dazu die in Halbrente')
    for tour in(.25,.5,.75):
        X=[lauf(random.Random(s),tour) for s in range(3)];n=len(X);L=[p for x in X for p in x[5] if p['m']]
        print('Probetour klappt zu %d %%: neue Paare im Jahr %.0f | gleichzeitig %.0f | halten %.1f Jahre | unter 35 hatten schon einen %.0f %% | eingeholt %d, Mentor weg %d'%(100*tour,sum(x[0] for x in X)/n,sum(x[1][-1] for x in X)/n,sum(x[2] for x in X)/n,sum(x[3] for x in X)/n,sum(x[4]['eingeholt'] for x in X),sum(x[4]['weg'] for x in X)),'| Elite oder mehr %d %%, Mentor in Halbrente %d %%'%(100*sum(p['t'] in('elite','aussergewoehnlich') for p in L)/max(1,len(L)),100*sum(p['m']['h'] for p in L)/max(1,len(L))))
        assert sum(x[1][-1] for x in X)/n>15
