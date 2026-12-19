"""Probe zu P255: Wie viele Jahre hält eine Beziehung, wenn man jedes Jahr gleich lange weg ist?"""
import json, os
W=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json')))['wegsein']
def grenze(eig=(),sympathie=70,kind=False):
    x=W['monate_im_jahr']
    for e in eig:x*=W['mal'].get(e,1)
    return x*(W['mal_sympathie_ab_80'] if sympathie>=80 else 1)*(W['mal_kind_unter_6'] if kind else 1)
def jahre(weg,eig=(),start=80,kind=False,hoechstens=30):
    s=start
    for j in range(1,hoechstens+1):
        d=max(0,weg-grenze(eig,s,kind));ganz=int(d);minus=sum(5*(i+1) for i in range(ganz))+(d-ganz)*5*(ganz+1)
        s=min(W['zuhause_bis'],s+(12-weg)*W['zuhause_je_monat'])-minus
        if s<W['ende_unter']:return j
    return None
if __name__=='__main__':
    P={'Keine passende Eigenschaft':(),'Unabhängig':('unabhängig',),'Gesellig':('gesellig',),'Gesellig und ängstlich':('gesellig','ängstlich')}
    for n,e in P.items():print('%-28s Grenze %.1f Monate |'%(n,grenze(e)),{m:('hält' if jahre(m,e) is None else '%d J.'%jahre(m,e)) for m in(2,3,4,5,6,8)},'| mit Kleinkind',{m:('hält' if jahre(m,e,kind=True) is None else '%d J.'%jahre(m,e,kind=True)) for m in(2,3,5)})
    assert jahre(3) is None and jahre(6) and jahre(5,('unabhängig',)) is None
