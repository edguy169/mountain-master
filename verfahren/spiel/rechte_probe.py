"""Probe zu P292 bis P294: Ehrung, was die anderen aus einer Tour machen, und wem die Geschichte gehört"""
import json,os,random
import eigenschaften_probe as P
from ruhm_probe import vermarktung
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','erzaehlen.json')));T,R,V,E=D['trickst'],D['rechte'],D['vermarktung_der_anderen'],D['ehrung'];ST=['jeder alles','erst der Leiter','alles dem Leiter']
def macht(e,lebt_davon=False,braucht_geld=False):
    if lebt_davon:return ['interviews','vorträge','buch','film']
    n=len(e&set(V['plus']))-len(e&set(V['minus']))
    return V['mehr_plus'] if n>0 else ['interviews'] if n==0 or braucht_geld else []
def rechte(lage,e):return ST[min(2,max(0,ST.index(R['normal'][lage])+bool(e&set(R['strenger']))-bool(e&set(R['lockerer']))))] if lage!='geschichte vorab verkauft' else ST[2]
def darf(stufe,was,jahre=0):
    s=R['stufen'][stufe];return was in s.get('andere_sofort',[]) or any(jahre>=int(j) and was in w for j,w in s.get('andere_nach_jahren',{}).items())
def bricht(e,symp,ziel,oben=True,lebt_davon=False):
    A,U=T['anstand'],T['versuchung'];a=A['immer']+(symp-50)/5+sum(A.get(x,0) for x in e)
    return U.get(ziel,0)+10*oben+10*lebt_davon+sum(U[x] for x in e if x in('wetteifernd','ehrgeizig','stolz'))+sum(T['versuchung_nur_veroeffentlichen'].get(x,0) for x in e)>a+T['schwere']['trotzdem veröffentlichen']
def ehrung_ruhm(lw,**v):return lw/10*vermarktung(**v)
if __name__=='__main__':
    r=random.Random(5);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(8000)];n=len(L);W=[macht(e) for e in L]
    print('Normaler Beruf: nur Schlagzeile %.0f %%, Interviews %.0f %%, auch Vorträge und Buch %.0f %%'%tuple(100*sum(len(w)==k for w in W)/n for k in(0,1,3)))
    for l in ('verein, staat, großer leiter','freunde'):print(l,{s:'%.0f %%'%(100*sum(rechte(l,e)==s for e in L)/n) for s in ST})
    for t,s,z,b in (('Leiter neutral, großes Projekt',50,'gross',False),('Leiter neutral, Lebenstraum',50,'traum',False),('mag ihn nicht (30), Lebenstraum',30,'traum',False),('mag ihn nicht (30), Lebenstraum, lebt davon',30,'traum',True)):print('Veröffentlicht trotzdem, %-45s %.0f %%'%(t,100*sum(bricht(e,s,z,True,b) for e in L)/n))
    for t,f in (('treu, verantwortungsbewusst, mitfühlend, Teamspieler',{'treu','verantwortungsbewusst','mitfühlend','teamspieler'}),('ehrgeizig, wetteifernd, stolz',{'ehrgeizig','wetteifernd','stolz'}),('egoistisch, verantwortungslos, gefühlskalt',{'egoistisch','verantwortungslos','gefühlskalt'}),('stur, streitlustig, unabhängig',{'stur','streitlustig','unabhängig'})):
        X=[e for e in L if e&f];print('Lebenstraum, %-54s'%t,*['%.0f %%'%(100*sum(bricht(e,s,'traum',True,b) for e in X)/len(X)) for s,b in((50,False),(30,False),(30,True))])
    assert round(ehrung_ruhm(2000))==20 and round(ehrung_ruhm(2000,interviews=1,vortraege=1))==120
    assert not darf(ST[2],'interviews',5) and darf(ST[1],'interviews') and not darf(ST[1],'buch') and darf(ST[1],'buch',1) and darf(ST[0],'film')
