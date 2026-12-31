from wandtest import *
R['Annapurna']={'Normalweg Nord':[(28.6435,83.787)]};R['ChoOyu']={'Normalweg':[(28.12,86.600)]};W['Annapurna']=stufen('Annapurna',1500);W['ChoOyu']=stufen('Himalaya Herbst',1500)
VOLL=.55
def Teis(s):return np.where(s>=40,VOLL*.98+(1-VOLL)*.85,np.where(s>=30,VOLL*.98+(1-VOLL)*.5,VOLL*.98+(1-VOLL)*.2))
def anteil(d,n):
    f='an_%s.npy'%n
    if os.path.exists(f):return np.load(f)
    A=np.zeros(d['z'].size);mu,md=ge.MU.copy(),ge.MD.copy();ge.MU[:]=.30;ge.MD[:]=700;w1=d['z'].shape[1];rng=np.random.default_rng(2)
    for q,a in zip(d['SZ'],d['SF']):
        if a<.03:continue
        for e in range(30):
            c=rng.choice(q);u=q[(abs(q//w1-c//w1)<=1)&(abs(q%w1-c%w1)<=1)];A[fall(d['zz'],[u],d['s'],seed=e,np_=14)[0][0]]+=a/30
    ge.MU[:]=mu;ge.MD[:]=md;np.save(f,A);return A
def kante(d):
    z=d['zz'];w1=z.shape[1];p=np.pad(z,1,mode='edge');best=np.zeros(z.shape);D_=np.zeros(z.shape,int);h,w=z.shape
    for oy in(-1,0,1):
        for ox in(-1,0,1):
            if oy or ox:
                v=(z-p[1+oy:1+oy+h,1+ox:1+ox+w])/math.hypot(oy,ox);u=v>best;best[u]=v[u];D_[u]=oy*w+ox
    D_=D_.ravel();s=d['s'].ravel();c=np.arange(z.size);m=np.zeros(z.size,bool)
    for i in range(12):m|=s[c]>=55;c=c+D_[c]
    return m
if __name__=='__main__':
    c=float(sys.argv[1])
    for n in('Everest','Annapurna','ChoOyu','K2','EverestOst'):
        d=alles(n);d['I']=anteil(d,n);ka=kante(d);rc=lade_rc(d['b'])[0];z=d['zz'];hoch=z.ravel()>5200;P=d['I'][hoch]*c/24*100
        print(n,'Eis je Std max %.2f  Flaeche >.5%%/h %.1f%%'%(P.max(),(P>.5).mean()*100))
        for r,pt in R[n].items():
            o=[]
            for m in(0,1):
                pts=[rc(*q) for q in pt]+[d['top']]
                if r in('Normalweg Nord','Normalweg'):
                    import wandtest as wt;b0=wt.BR;wt.BR=999;w=weg2(d,pts,c,m);wt.BR=b0
                else:w=weg2(d,pts,c,m)
                k=np.array([a[0]*z.shape[1]+a[1] for a in w]);h=z.ravel()[k];H=np.r_[0,np.diff(h)];ds=np.r_[0,[C*math.hypot(a[0]-b[0],a[1]-b[1]) for a,b in zip(w,w[1:])]]
                auf=np.array([max(x,0)/400*F_(y)+l/4000 for x,y,l in zip(H,h,ds)])*KT(d['s'].ravel()[k]);rel=(h-h[0])/(h[-1]-h[0]);ps=np.where(rel<.35,10,np.where(rel<.7,6,2.5));st=ps/2*auf*1.6
                eis=1-math.exp(-(st*d['I'][k]*c/24*Teis(d['s'].ravel()[k])).sum())
                TS=np.where(ka[k],.9,tod(63));zi=d['zid'][k];zon={}
                for i,q in enumerate(zi):
                    if q>=0:zon.setdefault(q,[]).append(i)
                x=g_=0;sv=SEH[5]
                for lv,stu in W[n]:
                    if stu:continue
                    g=1-sv if max(lv)>=2 else 1;g_+=g;rate=sum(d['M'][q,lv[q]][k]*V[lv[q]] for q in range(4))/24
                    x+=g*(st*rate*TS).sum()+g*sum(AUS[lv[d['za'][q]]]*float(hf(d['s'].ravel()[k[v]].mean()))*float(np.mean(ps[v]))*TS[v].mean() for q,v in zon.items() if len(v)>=2)
                o.append('%s Eis %.2f Schnee %.2f = %.2f%%'%(('blind','weicht')[m],eis*100,(1-math.exp(-x/g_))*100,eis*100+(1-math.exp(-x/g_))*100))
            print('   %-20s'%r,' | '.join(o))
