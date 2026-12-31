import sys;sys.argv=['x','.5'];from end import *
# Wie viel vom gefaehrlichen Hang sieht man von wo: Sichtlinie auf dem Gelaende
def sieht(z,a,bs,auge=2):
    o=[];za=z[a]+auge
    for b in bs:
        n=int(max(abs(b[0]-a[0]),abs(b[1]-a[1])));
        if n<2:o.append(True);continue
        t=np.arange(1,n)/n;r=np.round(a[0]+(b[0]-a[0])*t).astype(int);c=np.round(a[1]+(b[1]-a[1])*t).astype(int);o.append(bool((z[r,c]<=za+(z[b]+3-za)*t+1).all()))
    return np.array(o)
rng=np.random.default_rng(1)
for n,orte in(('Annapurna',{'Basislager':.0,'Lager 1':.2,'Mitte':.45,'oben':.7}),('K2',{'Fuss':0,'Mitte':.4,'Schulter':.75}),('Everest',{'Basislager':0,'Lager 1':.2,'Lager 2':.33,'Suedsattel':.75})):
    d=alles(n);d['I']=anteil(d,n);z=d['zz'];w1=z.shape[1];rc=lade_rc(d['b'])[0];r=list(R[n])[0];w=weg2(d,[rc(*q) for q in R[n][r]]+[d['top']],.5,1) if n!='Annapurna' else None
    if w is None:
        import wandtest as wt;wt.BR=999;w=weg2(d,[rc(*q) for q in R[n][r]]+[d['top']],.5,1);wt.BR=14
    # Haenge, die den Weg treffen koennen oder vom Weg gequert werden
    k=set(a[0]*w1+a[1] for a in w);zs=[]
    Fh=fall(z,d['Z'],d['s'],np_=40)
    for i,f in enumerate(Fh):
        if k&set(f[3].tolist()):zs.append(i)
    ce=[(int(np.median(d['Z'][i]//w1)),int(np.median(d['Z'][i]%w1))) for i in zs]
    for o,q in orte.items():
        a=w[int(q*(len(w)-1))];s=sieht(z,a,ce);print(n,'%-11s'%o,'Hoehe %d'%z[a],'Haenge am Weg %d, davon zu sehen %.0f%%'%(len(ce),s.mean()*100))
    nah=[]
    for a in w[::12]:
        u=[c for c in ce if math.hypot(c[0]-a[0],c[1]-a[1])*25<500];
        if u:nah.append(sieht(z,a,u).mean())
    print(n,'Haenge im Umkreis von 500 m, unterwegs zu sehen: %.0f%%'%(np.mean(nah)*100))
print('--- bester Aussichtspunkt im Tal')
for n in('Annapurna','K2','Everest'):
    d=alles(n);d['I']=anteil(d,n);z=d['zz'];w1=z.shape[1];rc=lade_rc(d['b'])[0];r=list(R[n])[0]
    import wandtest as wt;wt.BR=999 if n=='Annapurna' else 14;w=weg2(d,[rc(*q) for q in R[n][r]]+[d['top']],.5,1);k=set(a[0]*w1+a[1] for a in w)
    Fh=fall(z,d['Z'],d['s'],np_=40);ce=[(int(np.median(d['Z'][i]//w1)),int(np.median(d['Z'][i]%w1))) for i,f in enumerate(Fh) if k&set(f[3].tolist())]
    cand=np.argwhere((d['s']<25)&(z<z[w[0]]+900));cand=cand[rng.choice(len(cand),min(500,len(cand)),replace=False)]
    v=[(sieht(z,tuple(c),ce).mean(),tuple(c)) for c in cand];v.sort(reverse=True);b=v[0];print(n,'bester Punkt sieht %.0f%%'%(b[0]*100),'Hoehe %d'%z[b[1]],'Abstand vom Basislager %.1f km'%(math.hypot(b[1][0]-w[0][0],b[1][1]-w[0][1])*.025),'Median %.0f%%'%(np.median([x[0] for x in v])*100))
