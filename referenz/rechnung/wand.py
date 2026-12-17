import gelaende as ge;from gelaende import *;import lawtest as lt;from lawtest import OH,F_,hf,stufen,SEH;from lawine import AUS,tod,KL;import pickle,os,sys
V=[1/100000,1/10000,1/1000,1/100]
G={'K2':((35.84,76.45,35.93,76.59,32643,['N35_00_E076']),'r14',(35.8818,76.5133)),
'EverestOst':((27.94,86.89,28.04,87.01,32645,['N27_00_E086','N28_00_E086','N27_00_E087','N28_00_E087']),'r15',(27.98806,86.92528)),
'Everest':((27.94,86.84,28.02,86.95,32645,['N27_00_E086','N28_00_E086']),'r15',(27.98806,86.92528)),
'Annapurna':((28.57,83.75,28.67,83.88,32644,['N28_00_E083']),'r15',(28.5957,83.8203)),
'ChoOyu':((28.06,86.57,28.16,86.70,32645,['N28_00_E086']),'r15',(28.09417,86.66083))}
def nachschub(z,s,eis,smin):
    h,w=z.shape;p=np.pad(z,1,constant_values=1e9);best=np.zeros(z.shape);D_=np.zeros(z.shape,int)
    for oy in(-1,0,1):
        for ox in(-1,0,1):
            if oy or ox:
                v=(z-p[1+oy:1+oy+h,1+ox:1+ox+w])/math.hypot(oy,ox);u=v>best;best[u]=v[u];D_[u]=oy*w+ox
    D_=D_.ravel();Zr=z.ravel();S=s.ravel();E=eis.ravel();acc=np.zeros(z.size);inn=np.zeros(z.size)
    for i in np.argsort(-Zr):
        if not E[i]:continue
        steil=S[i]>=smin
        if steil:inn[i]=acc[i];continue
        a=acc[i]+(1 if Zr[i]>5200 else 0);j=i+D_[i]
        if D_[i]:acc[j]+=a
    return inn   # Zellen Gletscher, die hier ueber die Kante schieben
def alles(n,smin=48):
    f='w_%s.pkl'%n
    if os.path.exists(f):return pickle.load(open(f,'rb'))
    b,shp,g=G[n];ge.SHP=glob.glob(D+'rgiall/%s/**/*.shp'%shp,recursive=True)[0];z,zz,s,asp,eis,rc=lade(*b);top=gipfel(z,*rc(*g))
    Z,F,N=bau(zz,s,asp,eis,5200 if n!='Annapurna' else 5000);za=np.array([np.bincount(((asp.ravel()[q]+45)//90%4).astype(int),minlength=4).argmax() for q in Z])
    M=np.zeros((4,4,z.size),'f4')
    for i,fx in enumerate(F):
        for L in range(4):M[za[i],L][fx[L]]+=1
    zid=np.full(z.size,-1)
    for i,q in enumerate(Z):zid[q]=i
    inn=nachschub(zz,s,eis,smin);yy,xx=np.indices(z.shape);m=(s>=smin)&eis;key=np.where(m,(yy//8)*100000+xx//8,-1).ravel();u,inv=np.unique(key,return_inverse=True);fl=np.bincount(inv,inn)
    SZ=[];SF=[]
    for i in range(1,len(u)):
        if fl[i]>=4:SZ.append(np.flatnonzero(inv==i));SF.append(fl[i]*625/1e6)   # km2
    mu,md=ge.MU.copy(),ge.MD.copy();ge.MU[:]=.30;ge.MD[:]=700;H=fall(zz,SZ,s);ge.MU[:]=mu;ge.MD[:]=md
    IS={}
    for thr in(.0025,.01,.02,.03,.05):
        I=np.zeros(z.size)
        for a,k in zip(SF,H):
            if a>=thr:I[k[0]]+=a
        IS[thr]=I
    d=dict(z=z,zz=zz,s=s,asp=asp,eis=eis,Z=Z,M=M,za=za,zid=zid,I=IS[.03],IS=IS,SF=SF,SZ=SZ,top=top,b=b);pickle.dump(d,open(f,'wb'));return d
def RC(n):
    d=alles(n);b=d['b'];*_,rc=lade_rc(b);return rc
def lade_rc(b):
    T=Transformer.from_crs(4326,b[4],always_xy=True);x0,_=T.transform(b[1],b[0]);_,y1=T.transform(b[3],b[2]);x0,y1=round(x0/100)*100,round(y1/100)*100
    return (lambda la,lo:(int((y1-T.transform(lo,la)[1])/C),int((T.transform(lo,la)[0]-x0)/C))),
KT=lambda s:np.where(s<40,1,np.where(s<50,2.5,np.where(s<60,4,7)))
def bewerte(d,W,c,wetter,ri=5,passes=(10,6,2.5),tdl=.5):
    z=d['zz'];zs=z.ravel();cell=np.array([a*z.shape[1]+b for a,b in W]);h=zs[cell];H=np.r_[0,np.diff(h)];ds=np.r_[0,[C*math.hypot(a[0]-b[0],a[1]-b[1]) for a,b in zip(W,W[1:])]];k=KT(d['s'].ravel()[cell])
    auf=np.array([max(x,0)/400*F_(y)+l/4000 for x,y,l in zip(H,h,ds)])*k;rel=(h-h[0])/(h[-1]-h[0]);ps=np.where(rel<.35,passes[0],np.where(rel<.7,passes[1],passes[2]));st=ps/2*auf*1.6
    ser=1-math.exp(-(st*d['I'][cell]*c/24).sum())
    zi=d['zid'][cell];zon={}
    for i,q in enumerate(zi):
        if q>=0:zon.setdefault(q,[]).append(i)
    tr=na=g_=0;sv=SEH[ri]
    for lv,stu in wetter:
        if stu:continue
        g=1-sv if max(lv)>=2 else 1;g_+=g;rate=sum(d['M'][q,lv[q]][cell]*V[lv[q]] for q in range(4))/24
        na+=g*(st*rate).sum();tr+=g*sum(AUS[lv[d['za'][q]]]*float(hf(d['s'].ravel()[cell[v]].mean()))*float(np.mean(ps[v])) for q,v in zon.items() if len(v)>=2)
    sl=1-math.exp(-(na+tr)/g_)
    return dict(std=auf.sum(),serac=ser*tdl*100,schnee=sl*tod(63)*100)
if __name__=='__main__':
    for n in G:
        d=alles(n);print(n,'Seraczonen',len(d['SF']),'Nachschub km2 groesste',[round(x,2) for x in sorted(d['SF'])[::-1][:8]],'Gipfel',round(float(d['z'][d['top']])))
