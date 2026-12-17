import random
SEH={3:.5,5:.67,8:.89,9:.95,10:1}
AUS=[1/20000,1/5000,1/1000,1/200]      # selbst ausgeloest je Querung, Hang 35-40
VON=[.0002,.002,.02,.2]                # von selbst je Tag und Hang
def tod(jahr,helfer=2):                # P72
    f,t={63:((.27,.09),(.20,.06)),80:((.70,.29),(.50,.24)),100:((.91,.50),(.78,.31))}[jahr][0 if helfer==2 else 1]
    return .05+.95*(.13*(1-f)+.10*(1-t))
def stufe(x): return 0 if x<10 else 1 if x<30 else 2 if x<60 else 3
# Klima: (P Schneetag, P Sturm nach Schneetag.., cm normal, cm Sturm, P Wind, halbwert Tage)
KL={'Himalaya Fruehling':(.30,.06,12,45,.30,1.5),'Himalaya Herbst':(.18,.04,12,50,.35,1.5),'Alpen Winter':(.35,.08,12,40,.25,1.2),'Alpen Sommer 4000':(.15,.04,8,25,.2,.7),'Annapurna':(.45,.10,14,50,.3,1.5)}
def wetter(k,n,r):
    ps,pst,c,cs,pw,hw=KL[k];x=0;o=[]
    for i in range(n+10):
        u=r.random();st=u<pst;sn=u<ps;w=r.random()<pw
        x*=.5**(1/hw);x+=(cs if st else c if sn else 0)*r.uniform(.5,1.5)*(1.6 if w else 1)
        o.append((stufe(x),st))
    return o[10:]
def anteile(k,n=20000,s=1):
    r=random.Random(s);w=wetter(k,n,r);return [round(sum(a==j for a,_ in w)/n*100,1) for j in range(4)]
def leben(k,tage,quer,stunden,hf,ri,jahr,N,wart=2,s=1,nacht=0):
    r=random.Random(s);erw=0;d=tod(jahr);gew=0;m=0
    for _ in range(N):
        for lv,st in wetter(k,tage,r):
            if st: continue
            p=0;sieht=r.random()<SEH[ri]
            if sieht and lv>=wart: gew+=1;continue
            m+=1
            p=quer*AUS[lv]*hf+stunden/24*VON[lv]*min(1.5,hf)
            erw+=p
    return erw/N, erw/N*d, gew/(gew+m)
if __name__=='__main__':
    print('Tod wenn mitgerissen',{j:round(tod(j),3) for j in(63,80,100)},{j:round(tod(j,1),3) for j in(63,80,100)})
    for k in KL: print(k,'Anteil Stufen',anteile(k))
    for ri in SEH:
        e=leben('Himalaya Fruehling',14,2,2,1,ri,63,4000)      # 14 Tage in oder unter Haengen
        a=leben('Annapurna',14,3,5,1.5,ri,63,4000)
        b=leben('Alpen Winter',1,2,1,.3,ri,100,40000)
        g=leben('Alpen Sommer 4000',100,1.5,.5,.3,ri,63,1000)
        print(ri,'Everest S tot %.2f%%'%(e[1]*100),'Annapurna %.2f%%'%(a[1]*100),'Skitour heute je Mio Tage %.1f'%(b[1]*1e6),'100 Alpentage Sommer %.2f%%'%(g[1]*100),'wartet',round(e[2],2),round(a[2],2))
