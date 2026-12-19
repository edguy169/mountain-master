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
    G=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json')))['gefahr']
    def stufe(hoehe=0,wochen=1,grosse_wand=False,tote=0,winter=False,allein=False,ohne_seil=False):
        gross=hoehe>=6000 or wochen>4 or grosse_wand;gef=hoehe>=8000 or tote>=10 or(gross and(winter or allein))
        return 4 if ohne_seil or((hoehe>=8000 or tote>=10)and(winter or allein)) else 3 if gef else 2 if gross else 1
    def aerger(st,eig=(),kind=False,gesagt='wahrheit',bergwert=10,vertrauen=70):
        grenze=G['ruhig_bis']+sum(e in G['plus'] for e in eig)-sum(e in G['minus'] for e in eig)-kind
        if gesagt=='halb so wild' and bergwert<100 and vertrauen>=50:st-=1
        d=max(0,st-grenze);return 0 if not d else G['darueber_sympathie'][min(d,3)-1]
    T={'Alpen im Sommer':stufe(4000),'Erster 7.000er':stufe(7100,8),'Everest':stufe(8849,12),'Eiger-Nordwand':stufe(3967,1,True,25),'Große Wand im Winter':stufe(3900,1,True,0,True),'K2 im Winter':stufe(8611,12,False,0,True),'Ohne Seil':stufe(500,ohne_seil=True)}
    for n,s in T.items():print('%-22s %-11s'%(n,G['stufen'][s-1]),{k:-aerger(s,e,c) for k,e,c in(('normal',(),0),('abenteuerlustig',('abenteuerlustig',),0),('ängstlich und vorsichtig',('ängstlich','vorsichtig'),0),('normal mit Kind',(),1))})
    assert list(T.values())==[1,2,3,3,3,4,4] and aerger(1,('ängstlich','vorsichtig'))==5
