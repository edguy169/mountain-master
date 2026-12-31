"""P237: Wie viele gehen zusammen zum Gipfel? Rechnet mit dem Planer (P98), was jeder zusätzliche Mann an Tagen kostet."""
exec(open('p98.py').read().split("import sys\ndef setr")[0])
RW,RS=2,3
G,T=2,2            # Leute je Gipfelgruppe, Zahl der Gruppen
def needs(L,A,team,kl,o2,aus):
    n=G*T;helf=2 if team>=8 else 0;K=len(L);N=[0]*(K+1);oben=min(team,max(n+2,round(team*.55)))
    for i in range(1,K+1):
        if i==A:N[i]=oben*(4+15)+40
        elif i==K:N[i]=(G+helf)*4+(n+helf)*3+(n*3+(4 if helf else 0))*6*(1 if o2 else 0)+10
        elif i<A:N[i]=min(team,10)*6
        else:N[i]=min(6,max(2,team//4))*7+(12 if o2 else 0)+15+max(0,G-4)*4
    return [x*aus for x in N]
b,gi,ge,k,o=B['Everest Suedseite'];L,A=([6060,6400,7250,8000],2)
print('Lasten im letzten Lager:',{(g,t,x):round((globals().update(G=g,T=t),needs(L,A,32,12,x,1)[-1])[1]) for g in(2,4,8) for t in(1,2) for x in(0,1)})
for kl,ht in((6,2),(8,4),(12,20),(19,37)):
    for o2 in(1,0):
        z={}
        for g,t in((2,1),(2,2),(3,2),(4,1),(4,2),(6,1),(8,1),(8,2)):
            if g*t>kl:continue
            G,T=g,t;z[f'{t}x{g}']=m3(b,L,A,gi,kl,ht,5,o2,gel=ge)
        print(f'{kl}+{ht}','mit Flasche ' if o2 else 'ohne Flasche',z)
