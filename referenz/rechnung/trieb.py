import end as e0;from end import *
def stufen2(kl,tr,n=4000,seed=3):
    ps,pst,c,cs,pw,hw=KL[kl];r=random.Random(seed);x=[0]*4;o=[]
    from lawine import stufe
    for i in range(n+20):
        u=r.random();st=u<pst;sn=u<ps;w=r.random()<pw;neu=(cs if st else c if sn else 0)*r.uniform(.5,1.5)
        x=[v*.5**(1/hw) for v in x]
        if w:
            a=tr*x[3]; b=tr/2*(x[0]+x[2])/2; x=[x[0]*(1-tr/2),x[1]+a+b*1,x[2]*(1-tr/2),x[3]*(1-tr)]
        wf=[1,1.6,1,.6] if w else [1]*4
        x=[v+neu*f for v,f in zip(x,wf)];o.append(([stufe(v) for v in x],st))
    return o[20:]
import random
for kl in('Himalaya Fruehling','Annapurna','Alpen Winter'):
    for tr in(0,.3,.5):
        s=stufen2(kl,tr);print(kl,tr,'Anteil Tage je Stufe Lee (Ost)',[round(sum(a[0][1]==j for a in s)/len(s)*100) for j in range(4)],'Luv (West)',[round(sum(a[0][3]==j for a in s)/len(s)*100) for j in range(4)],'Lee ab gross bei 3+ Tagen ohne Schnee')
