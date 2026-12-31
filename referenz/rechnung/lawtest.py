from gelaende import *;from lawine import SEH,AUS,VON,stufe,tod,KL;import random,sys,pickle,os
OH=[(0,1),(3500,1),(4000,1.1),(5000,1.3),(6000,1.6),(7000,2.2),(8000,3.7),(8850,5.5)]
F_=lambda h:float(np.interp(h,*zip(*OH)))
G={'Annapurna':((28.57,83.75,28.67,83.88,32644,['N28_00_E083']),[('BC',28.6435,83.787)],(28.5957,83.8203),'Annapurna'),
'Everest':((27.94,86.84,28.02,86.95,32645,['N27_00_E086','N28_00_E086']),[('BC',28.0043,86.8573),('L1',27.9855,86.8770),('L2',27.9800,86.9020),('Suedsattel',27.9733,86.9297)],(27.98806,86.92528),'Himalaya Fruehling'),
'ChoOyu':((28.06,86.57,28.16,86.70,32645,['N28_00_E086']),[('ABC',28.12,86.600)],(28.09417,86.66083),'Himalaya Herbst')}
def hf(s):return np.where(s<30,0,np.where(s<35,.25,np.where(s<40,1,np.where(s<50,2,.5))))
def stufen(kl,n=4000,seed=3):
    ps,pst,c,cs,pw,hw=KL[kl];r=random.Random(seed);x=[0]*4;o=[]
    wf=[1,1.6,1,.6]         # Hang schaut nach N,O,S,W, Wind aus Westen
    for i in range(n+20):
        u=r.random();st=u<pst;sn=u<ps;w=r.random()<pw;neu=(cs if st else c if sn else 0)*r.uniform(.5,1.5)
        for q in range(4):x[q]=x[q]*.5**(1/hw)+neu*(wf[q] if w else 1)
        o.append(([stufe(v) for v in x],st))
    return o[20:]
def lade2(n):
    f='/home/claude/papier/%s.pkl'%n
    b,wp,g,kl=G[n]
    z,zz,s,asp,eis,rc=lade(*b);top=gipfel(z,*rc(*g));Z,F,N=bau(zz,s,asp,eis,5200 if n!='Annapurna' else 5000)
    pts=[rc(a,o) for _,a,o in wp]+[top];o=[]
    za=np.array([np.bincount(((asp.ravel()[q]+45)//90%4).astype(int),minlength=4).argmax() for q in Z])
    M=np.zeros((4,4,z.size),'f4')                      # Richtung, Stufe, Zelle -> Zahl der Haenge darueber (ohne eigenen Hang)
    for i,f in enumerate(F):
        for L in range(4):M[za[i],L][f[L]]+=1
    zid=np.full(z.size,-1);
    for i,q in enumerate(Z):zid[q]=i
    return dict(z=z,zz=zz,s=s,asp=asp,eis=eis,Z=Z,M=M,za=za,zid=zid,pts=pts,kl=kl)
def route(d,ext=None):
    o=[]
    for a,b in zip(d['pts'],d['pts'][1:]):o+=weg(d['zz'],d['s'],d['eis'],a,b,ext)[(1 if o else 0):]
    return o
def rechne(d,w,ri,jahr=63,q_aus=1,q_von=1,wart=2,verbose=False,passes=(10,6,2.5)):
    z=d['zz'];cell=np.array([a*z.shape[1]+b for a,b in w]);h=z.ravel()[cell];H=np.r_[0,np.diff(h)]
    ds=np.r_[0,[C*math.hypot(a[0]-b[0],a[1]-b[1]) for a,b in zip(w,w[1:])]]
    auf=np.array([max(x,0)/400*F_(y)+l/4000 for x,y,l in zip(H,h,ds)]);ab=auf*.6
    rel=(h-h[0])/(h[-1]-h[0]);ps=np.where(rel<.35,passes[0],np.where(rel<.7,passes[1],passes[2]))
    st=np.array(ps)/2*(auf+ab)                     # Stunden je Zelle ganze Expedition
    sl=d['s'].ravel()[cell];zi=d['zid'][cell]
    zon={}
    for i,k in enumerate(zi):
        if k>=0:zon.setdefault(k,[]).append(i)
    days=stufen(d['kl']);SV=SEH[ri];tr=na=0;geh=0
    for lv,sturm in days:
        if sturm:continue
        # Stufe je Zelle des Weges von oben und eigener Hang
        rate=sum(d['M'][q,lv[q]][cell]*VON[lv[q]] for q in range(4))/24*q_von
        mx=max(lv);g=1-SV if mx>=wart else 1
        geh+=g
        na+=g*(st*rate).sum();tr+=g*q_aus*sum(AUS[lv[d['za'][k]]]*float(hf(sl[v].mean()))*float(np.mean(ps[v])) for k,v in zon.items() if len(v)>=2)
    na/=geh;tr/=geh
    return tr,na,tod(jahr),st.sum(),len([1 for v in zon.values() if len(v)>=2]),geh/len(days)
if __name__=='__main__':
    for n in G:
        d=lade2(n);w=route(d);pickle.dump((d,w),open(n+'.pkl','wb'))
        z=d['zz'];hh=[z[a] for a in w];print(n,'Weg km',round(sum(C*math.hypot(a[0]-b[0],a[1]-b[1]) for a,b in zip(w,w[1:]))/1000,1),'Start',round(float(hh[0])),'Gipfel',round(float(hh[-1])),'Zonen',len(d['Z']),'Haenge ueber Wegzelle (Stufe1..4) Mittel',[round(float(d['M'][:,L].sum(0)[[a*z.shape[1]+b for a,b in w]].mean()),1) for L in range(4)])
        for ri in(3,5,8,10):
            tr,na,t,sd,nz,g=rechne(d,w,ri);print('  Ri',ri,'mitgerissen selbst %.2f%% von oben %.2f%%'%(tr*100,na*100),'tot %.2f%%'%((tr+na)*t*100),'Stunden %.0f Haenge %d geht %.2f'%(sd,nz,g))
