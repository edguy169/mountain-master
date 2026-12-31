import io,contextlib
src=open('p98.py').read().split("import sys\ndef setr")[0]
exec(src);RW,RS=2,3
def setr(a,b):
    global RW,RS
    RW,RS=a,b
b,gi,ge,k,o=B['Everest Suedseite'];P=lager(b,gi,5,ge,k,o2=1);print('Planer',b,P)
PL={'3':([6400,7300,8000],1),'4':([6060,6400,7250,8000],2),'5':([6060,6400,6950,7450,8000],2),'6':([6060,6400,6800,7200,7600,8000],2),'8':([5900,6200,6460,6750,7050,7350,7650,8000],3)}
for n,(L,A) in PL.items():
    print(n,'Lager',L,'Etappe hoechstens',max(y-x for x,y in zip([b]+L,L)),'m')
    for kl,ht in((4,0),(8,4),(12,20),(19,37)):
        for o2 in (0,1):
            print('   %2d+%2d %s'%(kl,ht,'mit Flasche ' if o2 else 'ohne Flasche'),m3(b,L,A,gi,kl,ht,5,o2,gel=ge),'kg',round(sum(needs(L,A,kl+ht,kl,o2,1.3))))
