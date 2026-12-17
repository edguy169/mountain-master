import sys;sys.argv=['x','.5'];exec(open('trieb.py').read().split("for kl in(")[0])
import wandtest as wt
def schnee(d,w,wx,ri=5):
    z=d['zz'];ka=kante(d);k=np.array([a[0]*z.shape[1]+a[1] for a in w]);h=z.ravel()[k];H=np.r_[0,np.diff(h)];ds=np.r_[0,[C*math.hypot(a[0]-b[0],a[1]-b[1]) for a,b in zip(w,w[1:])]]
    auf=np.array([max(x,0)/400*F_(y)+l/4000 for x,y,l in zip(H,h,ds)])*KT(d['s'].ravel()[k]);rel=(h-h[0])/(h[-1]-h[0]);ps=np.where(rel<.35,10,np.where(rel<.7,6,2.5));st=ps/2*auf*1.6
    TS=np.where(ka[k],.9,tod(63));zon={}
    for i,q in enumerate(d['zid'][k]):
        if q>=0:zon.setdefault(q,[]).append(i)
    x=g_=0;sv=SEH[ri]
    for lv,stu in wx:
        if stu:continue
        g=1-sv if max(lv)>=2 else 1;g_+=g;rate=sum(d['M'][q,lv[q]][k]*V[lv[q]] for q in range(4))/24
        x+=g*(st*rate*TS).sum()+g*sum(AUS[lv[d['za'][q]]]*float(hf(d['s'].ravel()[k[v]].mean()))*float(np.mean(ps[v]))*TS[v].mean() for q,v in zon.items() if len(v)>=2)
    return (1-math.exp(-x/g_))*100
for n in('Everest','Annapurna','K2','EverestOst'):
    d=alles(n);d['I']=anteil(d,n);rc=lade_rc(d['b'])[0];kl='Annapurna' if n=='Annapurna' else 'Himalaya Fruehling'
    for r,pt in R[n].items():
        wt.BR=999 if r.startswith('Normalweg N') else 14;w=weg2(d,[rc(*q) for q in pt]+[d['top']],.5,0)
        print('%-20s'%r,'Schnee ohne/mit Wind-Verfrachtung',[round(schnee(d,w,stufen2(kl,t,1500)),2) for t in(0,.5)])
