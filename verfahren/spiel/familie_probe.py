"""Probe zur Familie der NPCs (P196). Jeder wird einmal ausgewürfelt, danach läuft es nur noch mit dem Alter ab."""
import json,random,pathlib
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/familie_npc.json').read_text())
def wert(k,jahr):
    J,W=D['jahre'],D[k]
    if jahr<=J[0]:return W[0]
    for a,b,x,y in zip(J,J[1:],W,W[1:]):
        if jahr<=b:return x+(y-x)*(jahr-a)/(b-a)
    return W[-1]
def plan(geburt,frau,r):
    j=geburt+25;p=dict(zusammen=None,heirat=None,kinder=[],getrennt=None)
    h=max(19,r.gauss(wert('heirat_alter_frau' if frau else 'heirat_alter_mann',j),D['streuung_jahre']))
    nie=r.random()<wert('heiratet_nie',j)
    if nie and r.random()>=wert('nie_verheiratet_aber_fest_zusammen',j):return p
    p['zusammen']=max(18,h-wert('zusammen_jahre_vor_heirat',j))
    if not nie:p['heirat']=h
    if r.random()<wert('kinder_anteil',j):
        n=int(r.choices(list(D['anzahl_kinder']),list(D['anzahl_kinder'].values()))[0])
        p['kinder']=[h+2+3*i for i in range(n) if h+2+3*i<=D['mutter_hoechstens']+(0 if frau else 3)]
    if r.random()<wert('trennung',j):p['getrennt']=h+max(2,r.gauss(D['trennung_nach_jahren'],D['trennung_streuung']))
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
    for name,e in(('ehrgeizige Kletterin',True),('andere Kletterin',False),('Frau, die nicht klettert',None)):
        for jahr in(1963,2000):
            z={30:0,35:0,45:0}
            for _ in range(N):
                for a in z:
                    q=plan(jahr-a,True,r)
                    if e is not None:q=kletterin(q,e,r)
                    z[a]+=stand(q,a)[1]>0
            print(name,jahr,{f'mit {a}':round(100*v/N) for a,v in z.items()},'% haben Kinder')
