"""Probe zu P289 bis P291: Wann wird jemand ruhiger, was macht er in Halbrente, und wann ist ganz Schluss?"""
import json,os,random
from collections import Counter
import eigenschaften_probe as P,bedeutung_probe as B
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten');D=json.load(open(os.path.join(H,'ruhiger_werden.json')));Z={z['nr']:z for z in json.load(open(os.path.join(H,'ziele.json')))['ziele']}
O=['voll dabei','ruhiger','Halbrente','Rente'];W=D['halbrente_ziele']
def punkte(e,alter,schaden=0,tote=0,profi=False):
    n=D['start']+min([0]+[v for k,v in D['alter'].items() if alter>=int(k)])+D['bedeutung'][B.bedeutung(e)]+sum(D['eigenschaften'].get(x,0) for x in e)
    return n+max(D['hoechstens_je'],schaden*D['je_bleibender_schaden'])+max(D['hoechstens_je'],tote*D['je_toter_freund'])+profi*D['muss_davon_leben']
def stand(n):return O[0] if n>=0 else O[1] if n>=-2 else O[2] if n>=-5 else O[3]
def wahl(r,e,mag,profi,darf_leiten):
    """Ein Ziel für die Halbrente, gewürfelt unter den fünf, die am besten passen (P216)"""
    ehr=bool({'ehrgeizig','wetteifernd'}&e);ohne='ohne ehrgeiz' in e;M=W['mal'];L=[]
    for nr in W['gross']+W['kleiner']:
        z=Z[nr];s=(z.get('schwere') or {}).get('schritte',1);g=nr in W['gross']
        if (160<=nr<=165 and not darf_leiten) or s>(6 if ehr else 3 if ohne else 5):continue
        w=2.**sum(x in mag for x in z['mag'])*1.4**sum(c.lower() in e for c in z['charakter'])*(M['gross_und_ehrgeizig_oder_wetteifernd'] if g and ehr else 1)*(M['gross_und_ohne_ehrgeiz'] if g and ohne else 1)*(M['verkauft_sich_und_er_lebt_davon'] if profi and nr in W['verkauft_sich'] else 1)
        L.append((w,r.random(),nr))
    L=sorted(L,reverse=True)[:5];return r.choices([x[2] for x in L],[x[0] for x in L])[0]
def leben(r,e):
    """Angenommen: alle acht Jahre endet ein Traum, 1,5 % im Jahr bleibender Schaden, 2 % ein toter Freund, in Halbrente je 0,5 %"""
    s=t=0;i=0;geb=r.randint(25,36) if r.random()<.6 else 0;V={}
    for a in range(20,90):
        V[a]=O[i];g=(a>=40 and a%5==0) or r.random()<.12 or a==geb
        if r.random()<(.015 if i<2 else .005):s+=1;g=True
        if r.random()<(.02 if i<2 else .005):t+=1;g=True
        if g and i<3:i=max(i,O.index(stand(punkte(e,a,s,t))))
    return V
if __name__=='__main__':
    r=random.Random(7);N=6000;K=[P.kletterer(r,'Westeuropa')[1] for _ in range(N)];E=[{x.lower() for x in k} for k in K];V=[leben(r,e) for e in E]
    for a in (30,40,50,60,70,80):print(a,{o:'%.0f %%'%(100*sum(v[a]==o for v in V)/N) for o in O})
    for o in O[2:]:
        x=sorted(min(a for a in v if v[a]==o) for v in V if o in v.values());print('im Mittel mit',x[len(x)//2],'in',o)
    AB=range(166,173);HR=[(e,{x[4:] for x in k if x.startswith('Mag ')}) for e,k,v in zip(E,K,V) if v[55]=='Halbrente' or v[60]=='Halbrente']
    for n,f in (('alle',lambda e:True),('ehrgeizig oder wetteifernd',lambda e:{'ehrgeizig','wetteifernd'}&e),('ohne Ehrgeiz',lambda e:'ohne ehrgeiz' in e)):
        for p in (False,True):
            X=[wahl(r,e,m,p,r.random()<.25) for e,m in HR if f(e)];print('%-27s %-13s Abenteuer %2.0f %%, leiten %2.0f %%, kleiner %2.0f %%'%(n,'lebt davon' if p else 'normaler Job',*(100*sum(x in g for x in X)/len(X) for g in(AB,range(160,166),W['kleiner']))))
    m=punkte({'ehrgeizig','stur','abenteuerlustig','unabhängig'},42,1,1);assert stand(m)=='voll dabei' and stand(punkte({'vorsichtig','gesellig'},35))=='ruhiger'
    feuer=lambda e:D['start']+D['bedeutung'][B.bedeutung(e)]+sum(D['eigenschaften'].get(x,0) for x in e);HH=[e for e,v in zip(E,V) if v[60]=='Halbrente'];x=sum(feuer(e)>=D['comeback']['feuer_ab'] for e in HH)/len(HH)
    print('Feuer für ein Comeback (P296) haben %.1f %% der Leute in Halbrente'%(100*x));assert .005<x<.06
