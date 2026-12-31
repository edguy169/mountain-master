"""Probe zur Familie der NPCs (P196). Jeder wird einmal ausgewürfelt, danach läuft es nur noch mit dem Alter ab."""
import json,random,pathlib
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/familie_npc.json').read_text())
def wert(k,jahr):
    J,W=D['jahre'],D[k]
    if jahr<=J[0]:return W[0]
    for a,b,x,y in zip(J,J[1:],W,W[1:]):
        if jahr<=b:return x+(y-x)*(jahr-a)/(b-a)
    return W[-1]
def plan(geburt,frau,r,bedeutung='sehr_wichtig'):
    j=geburt+25;p=dict(zusammen=None,heirat=None,kinder=[],getrennt=None)
    h=max(19,r.gauss(wert('heirat_alter_frau' if frau else 'heirat_alter_mann',j),D['streuung_jahre']))
    nie=r.random()<wert('heiratet_nie',j)
    if nie and r.random()>=wert('nie_verheiratet_aber_fest_zusammen',j):return p
    p['zusammen']=max(18,h-wert('zusammen_jahre_vor_heirat',j))
    if not nie:p['heirat']=h
    if r.random()<wert('kinder_anteil',j):
        n=int(r.choices(list(D['anzahl_kinder']),list(D['anzahl_kinder'].values()))[0])
        p['kinder']=[h+2+3*i for i in range(n) if h+2+3*i<=D['mutter_hoechstens']+(0 if frau else 3)]
    if r.random()<wert('trennung',j)*D['trennung_mal'][bedeutung]:p['getrennt']=h+max(2,r.gauss(D['trennung_nach_jahren'],D['trennung_streuung']))
    if p['getrennt']:p['kinder']=[k for k in p['kinder'] if k<p['getrennt']]
    return p
def kletterin(p,ehrgeizig,r):
    """Kletterinnen schieben Kinder oft auf oder lassen es. Nur wer sonst Kinder hätte, wird verschoben."""
    if not p['kinder']:return p
    w=D['kletterinnen']['ehrgeizig_oder_wetteifernd' if ehrgeizig else 'sonst']
    was=r.choices(list(w),list(w.values()))[0]
    if was=='keine':p['kinder']=[]
    elif was=='spaet':
        v=max(0,D['kletterinnen']['erstes_kind_spaet_ab']+r.random()*4-p['kinder'][0])
        p['kinder']=[k+v for k in p['kinder'] if k+v<=D['mutter_hoechstens'] and (not p['getrennt'] or k+v<p['getrennt'])]
    return p
def stand(p,alter):
    if p['getrennt'] and alter>=p['getrennt']:s='getrennt'
    elif p['heirat'] and alter>=p['heirat']:s='verheiratet'
    elif p['zusammen'] and alter>=p['zusammen']:s='zusammen'
    else:s='allein'
    return s,sum(k<=alter for k in p['kinder'])
L=D['lohn_partner']
def lohn_partner(p,alter,lohn,arbeitet_wieder):
    """Lohn des Partners im Monat. Die Mutter ist im ersten Jahr zuhause, danach arbeitet sie halb oder gar nicht, bis das jüngste Kind 14 ist."""
    if stand(p,alter)[0] not in('zusammen','verheiratet'):return 0
    k=[alter-x for x in p['kinder'] if x<=alter]
    if not k:return lohn*L['ohne_kinder']
    if min(k)<1:return 0
    if min(k)>=L['voller_lohn_wenn_juengstes_kind_ab']:return lohn if arbeitet_wieder else 0
    return lohn*L['dann_lohn_mal'] if arbeitet_wieder else 0
if __name__=='__main__':
    r=random.Random(1);N=40000
    for jahr in(1963,1990,2020):
        print(jahr)
        for alter in(20,25,30,35,45):
            z={};k=0
            for _ in range(N):
                s,n=stand(plan(jahr-alter,r.random()<.05,r),alter);z[s]=z.get(s,0)+1;k+=n>0
            print('  Alter',alter,{a:round(100*z.get(a,0)/N) for a in('allein','zusammen','verheiratet','getrennt')},'Kinder',round(100*k/N))
    for jahr,alter,soll in((1988,30,66),(2023,30,30),(2023,45,60)):
        v=sum(stand(plan(jahr-alter,r.random()<.5,r),alter)[0]=='verheiratet' for _ in range(N))/N*100
        print('Vergleich',jahr,alter,'echt',soll,'Spiel',round(v))
    for name,e in(('ehrgeizige Kletterin',True),('andere Kletterin',False)):
        for jahr in(1963,2000):
            z={30:0,35:0,45:0}
            for _ in range(N):
                for a in z:
                    q=plan(jahr-a,True,r)
                    if e is not None:q=kletterin(q,e,r)
                    z[a]+=stand(q,a)[1]>0
            print(name,jahr,{f'mit {a}':round(100*v/N) for a,v in z.items()},'% haben Kinder')
    for hj in(1960,1970,1980,2000):
        z={'hobby':[0,0],'sehr_wichtig':[0,0],'lebensinhalt':[0,0]}
        for b in z:
            for _ in range(N):
                p=plan(hj-25,False,r,b)
                if p['heirat']:z[b][0]+=1;z[b][1]+=bool(p['getrennt'])
        print('Hochzeit um',hj,'trennt sich in %:',{b:round(100*y/x) for b,(x,y) in z.items()},'zusammen',round(sum(g*100*z[b][1]/z[b][0] for b,g in(('hobby',.3),('sehr_wichtig',.59),('lebensinhalt',.11)))))
    for jahr in(1963,2020):
        q=L['mutter_arbeitet_wieder'][str(jahr)];w=n=0
        for _ in range(N):
            p=plan(jahr-35,False,r)
            if stand(p,35)[0] in('zusammen','verheiratet') and stand(p,35)[1]:n+=1;w+=lohn_partner(p,35,600,r.random()<q)
        print(jahr,'Vater mit 35, die Mutter verdient im Schnitt',round(w/n),'M von 600')
