"""Probe zur zweiten Generation (P197): wie viele kletternde Kinder es gibt und wer sie kennt."""
import random,familie_probe as f
K=f.D['kind_klettert']
def reichweite(a):
    return 'nur Bekannte' if a<300 else 'eigenes Land, unter 1.000' if a<1000 else 'eigenes Land alle, Ausland unter 3.000' if a<3000 else 'alle'
def zaehlt(alter,eigenes,eltern_lebenswerk):
    return max(eigenes,eltern_lebenswerk) if alter<=K['lebenswerk_der_eltern_zaehlt_bis_alter'] else eigenes
if __name__=='__main__':
    r=random.Random(5);N=1000;W=40
    for jahr in(1970,1990,2010):
        k=0
        for _ in range(N*W):
            a=r.triangular(18,65,28);p=f.plan(jahr-18-a,r.random()<.08,r)
            k+=sum(a<=x<a+1 for x in p['kinder'])
        print(jahr,'werden 18:',round(k/W),'davon klettern:',round(k/W*K['chance_mit_18'],1))
    for alter,eig,elt in((18,0,200),(18,0,700),(18,0,3700),(26,150,3700)):print(alter,eig,elt,reichweite(zaehlt(alter,eig,elt)))
