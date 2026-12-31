import io,contextlib,random,math
with contextlib.redirect_stdout(io.StringIO()): exec(open('planer.py').read())
def lager(basis,gipfel,v,gel,kein=(),tag=16,o2=0):
    L=[basis]
    while True:
        h=L[-1]
        if stunden(v,h,gipfel,1,gel(h),o2)+stunden(v,gipfel,h,1,gel(h),o2)<=tag: return L[1:]
        def suche(mx):
            x=h;b=None
            while x<gipfel-100:
                x+=50
                if stunden(v,h,x,1.17,gel((h+x)/2))>mx:break
                if not any(p<x<q for p,q in kein):b=x
            return b,x
        b,x=suche(6)
        if b is None or b-h<.6*(x-h): b=suche(9)[0] or x
        L.append(b)
SIG={2:.35,4:.25,6:.15,8:.08,10:.03};FEHL={2:.25,4:.18,6:.10,8:.05,10:.02}
def cap(k,h): return (9+4.5*k)*(1 if h<4500 else .88 if h<6000 else .76 if h<7000 else .62 if h<8000 else .48)*.9
def exped(basis,camps,gipfel,kl,ht,v,o2,fue,res,r,kraft=5,gel=lambda h:1.3,gut=(.75,.45),acc=None):
    team=kl+ht;n=2 if kl<6 else 4;H=[basis]+camps;K=len(camps);f=res+1
    err=r.lognormvariate(0,SIG[fue])*f
    wahr=[0]*(K+1)
    for i in range(1,K+1):
        oben=i==K;bett=n if oben else max(n,min(team//3,10))
        wahr[i]=bett*4+(n*3 if oben else bett*3)+(n*6*(2 if oben else 0) if o2 else 0)+12
    wahr=[w*1.3 for w in wahr]           # was am Ende wirklich gebraucht wird
    ziel=[w/1.3*err for w in wahr]
    lag=[1e9]+[0]*K;mued=[0.]*team;off=[0.]*K;brauch=[max(1,stunden(v,H[i],H[i+1],1,gel(H[i]))*2.4/6) for i in range(K)]
    a=acc or max(2500,min(basis,4600));tag=0;nach=False;fehl=0;hoch_=0
    while tag<150:
        tag+=1;u=r.random();tief=u<gut[0];oben=u<gut[1]
        s=next((i for i in range(K) if off[i]<brauch[i]),None);schlaf=H[max(0,(K if s is None else s)-0)] if (s is None or s>0) else H[0]
        a+=(min(7000,schlaf)-a)*(1-.29**(1/7)) if schlaf>a else 0
        frei=sorted((i for i in range(team) if mued[i]<=0));mued=[max(0,m-1) for m in mued]
        mied=[i for i in range(team) if i not in frei]
        x=sum(r.random()<FEHL[fue] for _ in frei)if mied else 0
        fehl+=x
        gehts=lambda i:(oben if H[i+1]>6800 else tief) and H[i+1]-a<1450
        if s is not None and len(frei)>=2 and gehts(s):
            m=min(4,len(frei));off[s]+=.6 if m<4 else 1
            for i in frei[:m]:mued[i]=1
            frei=frei[m:]
        for i in range(K-1,-1,-1):
            if off[i]<brauch[i] or not gehts(i):continue
            z=max(0,sum(ziel[i+1:])-sum(lag[i+1:]));z=min(z,lag[i])
            while z>.5 and frei:
                c=min(z,cap(kraft,(H[i]+H[i+1])/2));j=frei.pop();schl=x>0
                if schl:x-=1;c*=.7
                mued[j]=(1 if H[i+1]<6800 else 2)+(2 if schl else 0);lag[i+1]+=c
                if i:lag[i]-=c
                z-=c
        if all(o>=b for o,b in zip(off,brauch)) and all(sum(lag[i:])>=sum(ziel[i:])-1 for i in range(1,K+1)):
            if not nach and any(ziel[i]<wahr[i] for i in range(1,K+1)) and r.random()<.7:
                nach=True;ziel=[max(p,q) for p,q in zip(ziel,wahr)];continue
            # Gipfelgang: Wetterfenster
            for _ in range(60):
                if r.random()<gut[1]*.5:break
                tag+=1
            return tag+K
    return 150
def mw(*a,N=250,**k):
    d=sorted(exped(*a,r=random.Random(i),**k) for i in range(N));return '%d (%d bis %d)'%(d[N//2],d[N//10],d[9*N//10])
if __name__=='__main__':
    for n,(b,gi,ge,k,o) in B.items():
        print(n,{v:lager(b,gi,v,ge,k,o2=o) for v in(3,5,7,9)})
    b,gi,ge,k,o=B['Everest Suedseite'];L=lager(b,gi,5,ge,k,o2=1)
    for kl,ht in((4,0),(8,4),(12,20),(19,37)):
        print('Everest',kl,ht,{f:mw(b,L,gi,kl,ht,5,1,f,.3,gel=ge) for f in(2,4,6,8,10)})
    b,gi,ge,k,o=B['K2 Abruzzi'];L=lager(b,gi,5,ge,k,o2=1);print('K2',L,{f:mw(b,L,gi,11,10,5,1,f,.3,gel=ge,gut=(.5,.28)) for f in(2,6,10)})
    b,gi,ge,k,o=B['7.000er'];L=lager(b,gi,5,ge,k);print('7000er',L,{f:mw(b,L,gi,4,0,5,0,f,.3,gel=ge) for f in(2,6,10)},{f:mw(b,L,gi,6,4,5,0,f,.3,gel=ge) for f in(2,6,10)})
