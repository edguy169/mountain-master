import io,contextlib,random,math
with contextlib.redirect_stdout(io.StringIO()): exec(open('/home/claude/papier/planer2.py').read())
# Echtes Schema (Hunt 1953): vorgeschobenes Lager A, feste Pendelgruppen je Etappe, Seilgruppe oben, Ruhe, 2 Gipfelpaare + Helfer + Reserve
def needs(L,A,team,kl,o2,aus):
    n2=4 if team>=8 else 2; K=len(L); N=[0]*(K+1)
    oben=min(team,max(n2+2,round(team*.55)))
    for i in range(1,K+1):
        if i==A: N[i]=oben*(4+15*1)+40+(n2*6*3 if o2 else 0)*0
        elif i==K: N[i]=(n2+(2 if team>=8 else 0))*(4+3)+(n2*3+(4 if team>=8 else 0))*6*(1 if o2 else 0)+10
        elif i<A: N[i]=min(team,10)*(4+2)
        else: N[i]=min(6,max(2,team//4))*(4+3)+(12 if o2 else 0)+15
    return [x*aus for x in N]
def ex3(basis,L,A,gipfel,kl,ht,v,o2,r,aus=1.3,f=1.3,gel=lambda h:1.3,gut=(.75,.45),kraft=5,fehl=.1,detail=False):
    team=kl+ht;K=len(L);H=[basis]+L;need=[x*f for x in needs(L,A,team,kl,o2,aus)]
    lag=[1e9]+[0]*K;off=[0.]*K
    br=[max(1,stunden(v,H[i],H[i+1],1,gel(H[i]))*2.4/6*(1.5 if False else 1)) for i in range(K)]
    arb=[0]*team;mued=[r.randrange(0,2) for _ in range(team)];a=max(2500,min(basis,4600));tag=0;ereig={}
    s0=0
    while tag<200:
        s0=next((i for i in range(K) if off[i]<br[i]),K)
        tag+=1;u=r.random();tief,hoch=u<gut[0],u<gut[1]
        if team>=8 and tag%12 in (10,11): mued=[0]*team; continue
        if 'v' in ereig and 'p' not in ereig and s0>=A: ereig['p']=tag; tag+=3*(team>=8); mued=[0]*team
        s=next((i for i in range(K) if off[i]<br[i]),None)
        sch=H[K] if s is None else H[s]
        if sch>a:a+=(min(7000,sch)-a)*(1-.29**(1/7))
        ok=lambda i:(hoch if H[i+1]>6800 else tief) and H[i+1]-a<1450
        frei=[i for i in range(team) if mued[i]<=0];mued=[max(0,m-1) for m in mued]
        # Seilgruppe: geht vor, zwei Seilschaften im Wechsel
        if s is not None and ok(s) and len(frei)>=2:
            m=min(4,len(frei));off[s]+=.6 if m<4 else 1
            for i in frei[:m]: mued[i]=1
            frei=frei[m:]
            if off[s]>=br[s]: ereig[s+1]=tag
        # Pendelgruppen: je Etappe so viele wie der Rest an Lasten braucht
        offen=[i for i in range(K) if off[i]>=br[i] and ok(i)]
        rest={i:max(0,sum(need[i+1:])-sum(lag[i+1:])) for i in offen}
        c={i:cap(kraft,(H[i]+H[i+1])/2) for i in offen}
        ges=sum(rest[i]/c[i] for i in offen)
        if ges>0:
            F=len(frei)
            for i in sorted(offen,reverse=True):
                anz=min(len(frei),math.ceil(F*rest[i]/c[i]/ges),math.ceil(min(rest[i],lag[i])/c[i]))
                for _ in range(anz):
                    j=frei.pop()
                    if r.random()<fehl*.3: mued[j]=2;continue
                    arb[j]+=1
                    if H[i+1]>=6800: mued[j]=2
                    elif arb[j]%5==0: mued[j]=1
                    x=min(c[i],rest[i],lag[i]);rest[i]-=x;lag[i+1]+=x
                    if i:lag[i]-=x
        if 'v' not in ereig and off[A-1]>=br[A-1] and sum(lag[A:])>=sum(need[A:])*.98: ereig['v']=tag
        if s is None and all(sum(lag[i:])>=sum(need[i:])*.98 for i in range(1,K+1)):
            ereig['voll']=tag
            tag+=0 if team>=12 else 3      # Ruhe der Gipfelleute, grosse Teams ruhen waehrend die anderen tragen
            tag+=K-A+1
            while r.random()>gut[1]*.7: tag+=1
            return (tag,ereig,need) if detail else tag
    return 200
def m3(*a,N=300,**k):
    d=sorted(ex3(*a,r=random.Random(i),**k) for i in range(N));return '%d (%d bis %d)'%(d[N//2],d[N//10],d[9*N//10])
b,gi,ge,k,o=B['Everest Suedseite'];L=lager(b,gi,5,ge,k,o2=1);A=2
print(L,[round(x) for x in needs(L,A,38,10,1,1.3)],'Summe ueber ABC',round(sum(needs(L,A,38,10,1,1.3)[A:])))
for n,kl,ht,aus in(('1953',10,28,1.45),('1963',19,37,1.3),('1978',11,20,1.1),('klein',8,4,1.3),('vier',4,0,1.3)):
    print(n,kl,ht,m3(b,L,A,gi,kl,ht,5,1,aus=aus,gel=ge))
b,gi,ge,k,o=B['K2 Abruzzi'];L=lager(b,gi,5,ge,k,o2=1);print('K2 1954',L,m3(b,L,1,gi,11,10,5,1,aus=1.45,gel=ge,gut=(.5,.28)))
b,gi,ge,k,o=B['7.000er'];L=lager(b,gi,5,ge,k);print('7000er 4',L,m3(b,L,1,gi,4,0,5,0,gel=ge),'6+4',m3(b,L,1,gi,6,4,5,0,gel=ge))
