P_=__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'..','..','daten','')
import json,math,collections,os,sys,numpy as np
import rasterio
from rasterio.windows import from_bounds
from rasterio.enums import Resampling
from concurrent.futures import ThreadPoolExecutor
from skimage.segmentation import watershed
from hoehe import kachel
D=json.load(open(P_+'massivliste.json'))
LINK=30;MAX=40;RAND=3;UM=6
def km(a,b):
    p=math.radians;x=math.sin(p(b[0]-a[0])/2)**2+math.cos(p(a[0]))*math.cos(p(b[0]))*math.sin(p(b[1]-a[1])/2)**2
    return 12742*math.asin(min(1,x**.5))
Z=[dict(id=z['id'],name=z['name'],h=z['hoehe'],p=(z['lat'],z['lon']),nr=x['nr'],w=x['welle'],wich=z['wichtig'],k=z['koord'],r=z['routen']) for x in D if x['art']=='Massiv' for z in x['ziele'] if not z.get('doppelt_von')]
class U:
    def __init__(s,n):s.p=list(range(n))
    def f(s,i):
        while s.p[i]!=i:s.p[i]=s.p[s.p[i]];i=s.p[i]
        return i
u=U(len(Z));PA=[]
for i in range(len(Z)):
    for j in range(i):
        if abs(Z[i]['p'][0]-Z[j]['p'][0])<.4:
            k=km(Z[i]['p'],Z[j]['p'])
            if k<=LINK:PA.append((i,j,k));u.p[u.f(i)]=u.f(j)
C=collections.defaultdict(list)
for i in range(len(Z)):C[u.f(i)].append(i)
NET=sorted(C.values(),key=lambda v:(min(Z[i]['w'] for i in v),min(Z[i]['nr'] for i in v)))
RES=250.
EIGER='Eiger,Mönch,Jungfrau,Trugberg,Gletscherhorn,Ebnefluh,Lauterbrunner Breithorn,Gross Fiescherhorn,Hinteres Fiescherhorn,Grünhorn,Aletschhorn,Schreckhorn,Agassizhorn,Lauteraarhorn,Finsteraarhorn,Gross Wannenhorn,Gspaltenhorn,Wetterhorn,Mittelhorn,Rosenhorn,Äbeni Flue / Ebnefluh,Bietschhorn,Oberaarhorn,Nesthorn'.split(',')
FEST=[(lambda z:z['nr']==9,1),(lambda z:z['nr']==1,1),(lambda z:z['nr']==6 and z['name'] in EIGER,1)]
def raster(la0,lo0,la1,lo1):
    """Hoehen im Netz von 250 m (flach gerechnet um die Mitte)"""
    lm=(la0+la1)/2;cx=111200*math.cos(math.radians(lm));cy=111200
    nx=int((lo1-lo0)*cx/RES)+1;ny=int((la1-la0)*cy/RES)+1;A=np.zeros((ny,nx),'f4');L=[(a,o) for a in range(math.floor(la0),math.floor(la1)+1) for o in range(math.floor(lo0),math.floor(lo1)+1)]
    def lies(t):
        a,o=t
        for _ in range(3):
            try:
                with rasterio.open(kachel(a,o)) as d:
                    n=int(111200/RES);return t,d.read(1,out_shape=(n,max(8,int(cx/RES))),resampling=Resampling.average)
            except rasterio.errors.RasterioIOError as e:
                if '404' in str(e) or 'not exist' in str(e):return t,None
        return t,None
    with ThreadPoolExecutor(10) as e:T=list(e.map(lies,L))
    y=la1-(np.arange(ny)+.5)*RES/cy;x=lo0+(np.arange(nx)+.5)*RES/cx;fehlt=[]
    for (a,o),z in T:
        if z is None:fehlt.append((a,o));continue
        iy=np.nonzero((y>=a)&(y<a+1))[0];ix=np.nonzero((x>=o)&(x<o+1))[0]
        if len(iy) and len(ix):
            ry=np.clip(((a+1-y[iy])*z.shape[0]).astype(int),0,z.shape[0]-1);rx=np.clip(((x[ix]-o)*z.shape[1]).astype(int),0,z.shape[1]-1);A[np.ix_(iy,ix)]=z[np.ix_(ry,rx)]
    return A,y,x,cy,cx,fehlt
def netz(v,nr):
    P=[Z[i]['p'] for i in v];lm=sum(p[0] for p in P)/len(P);cl=math.cos(math.radians(lm));m=(UM+2)/111.2
    import pickle,hashlib
    bb=(min(p[0] for p in P)-m,min(p[1] for p in P)-m/cl,max(p[0] for p in P)+m,max(p[1] for p in P)+m/cl);os.makedirs('cache',exist_ok=True);cf='cache/'+hashlib.md5(repr(bb).encode()).hexdigest()
    if os.path.exists(cf):A,y,x,cy,cx,fehlt=pickle.load(open(cf,'rb'))
    else:A,y,x,cy,cx,fehlt=raster(*bb);pickle.dump((A,y,x,cy,cx,fehlt),open(cf,'wb'))
    ny,nx=A.shape;YY=(np.arange(ny)+.5)*RES/1000;XX=(np.arange(nx)+.5)*RES/1000
    Q=[((y[0]+RES/2/cy-p[0])*cy/1000,(p[1]-x[0]+RES/2/cx)*cx/1000) for p in P]
    dist=np.stack([np.hypot(YY[:,None]-a,XX[None,:]-b).astype('f4') for a,b in Q]);nah=dist.min(0)
    mask=nah<=UM
    ix={i:k for k,i in enumerate(v)};S=set(v)
    for i,j,k in PA:
        if i in S:
            mask|=(dist[ix[i]]+dist[ix[j]]<=k+2.5)
    from scipy.ndimage import binary_fill_holes
    mask=binary_fill_holes(mask)
    # jedes Feld gehoert zu dem Ziel, das es ueber den hoechsten Weg erreicht -> Grenzen liegen im Tal
    M=np.zeros(A.shape,int)
    for k,(a,b) in enumerate(Q):
        r,c=min(ny-1,max(0,int(a*1000/RES))),min(nx-1,max(0,int(b*1000/RES)))
        while M[r,c] and M[r,c]!=k+1:c+=1
        M[r,c]=k+1
    W=watershed(-A,M,mask=mask)
    # hoechster Uebergang zwischen je zwei Zielgebieten
    U_={}
    for a,b,za,zb in((W[:-1],W[1:],A[:-1],A[1:]),(W[:,:-1],W[:,1:],A[:,:-1],A[:,1:])):
        q=(a!=b)&(a>0)&(b>0);h=np.minimum(za,zb)[q]
        for p,r,t in zip(a[q],b[q],h):
            e=(min(p,r)-1,max(p,r)-1);U_[e]=max(U_.get(e,-9),float(t))
    HO=[Z[i]['h'] or float(A[min(ny-1,int(q[0]*1000/RES)),min(nx-1,int(q[1]*1000/RES))]) for i,q in zip(v,Q)]
    n=len(v);g=list(range(n));box=[(q[0],q[0],q[1],q[1]) for q in Q]
    pix=[None]*n
    ys,xs=np.nonzero(W);la=W[ys,xs]-1
    G={k:[k] for k in range(n)};gr=list(range(n))
    def ver(a,b):a_,b_=box[a],box[b];return(min(a_[0],b_[0]),max(a_[1],b_[1]),min(a_[2],b_[2]),max(a_[3],b_[3]))
    fk=np.bincount(la,minlength=n)*RES*RES/1e6
    def fl_(a):return sum(fk[t] for t in G[a])
    # schon gebaut oder fest geplant, bleibt zusammen (Yosemite zusätzlich ohne Zuwachs, es steht schon)
    zu=set()
    for F_,fest in FEST:
        l=[k for k,i in enumerate(v) if F_(Z[i])]
        if len(l)>1:
            a=l[0];gr=[a if t in l else t for t in gr];G[a]=l
            for b in l[1:]:G.pop(b);box[a]=ver(a,b)
            if fest:zu.add(a)
    while True:
        K={};W_={}
        for (a0,b0),h in U_.items():
            a,b=gr[a0],gr[b0]
            if a!=b:
                e=(min(a,b),max(a,b));K[e]=max(K.get(e,-9),h)
                # nah beieinander und wenig Abstieg dazwischen gehoert zuerst zusammen (1 km Abstieg zaehlt wie 3 km Weg)
                g_=math.hypot(Q[a0][0]-Q[b0][0],Q[a0][1]-Q[b0][1])+3*max(0,min(HO[a0],HO[b0])-h)/1000;W_[e]=min(W_.get(e,1e9),g_) if not zu&{a,b} else 1e8
        ok=False
        for (a,b),h in sorted(W_.items(),key=lambda t:t[1]):
            if h>=1e8:continue
            bx=ver(a,b)
            if fl_(a)+fl_(b)<=1600:
                box[a]=bx;G[a]+=G.pop(b);gr=[a if t==b else t for t in gr];ok=True;break
        if not ok:
            # ein Rest unter 30 km2 ist kein eigenes Stueck
            fl=np.bincount(np.array(gr)[la],minlength=n)*RES*RES/1e6
            kl=[(h,a,b) for (a,b),h in W_.items() if min(fl[a],fl[b])<30 and h<1e8]
            if not kl:break
            h,a,b=min(kl);box[a]=ver(a,b);G[a]+=G.pop(b);gr=[a if t==b else t for t in gr]
    T=[]
    f=RES*RES/1e6;lab=np.array(gr)[la]
    for a,l in G.items():
        s=lab==a;T.append(dict(ziele=[v[k] for k in l],km2=round(s.sum()*f),grenzen=[round(float(y[ys[s].max()]),3),round(float(x[xs[s].min()]),3),round(float(y[ys[s].min()]),3),round(float(x[xs[s].max()]),3)],key=a))
    nb={}
    for (a,b),h in K.items():nb.setdefault(a,[]).append((b,round(h)));nb.setdefault(b,[]).append((a,round(h)))
    for t in T:t['nachbar']=nb.get(t['key'],[])
    return T,fehlt,(np.where(W>0,np.array([0]+[g+1 for g in gr])[W],0),A,y,x)
if __name__=='__main__':
    import pickle,time
    print(len(Z),'Ziele',len(NET),'Netze');R=[];t0=time.time()
    for n,v in enumerate(NET):
        T,f,b=netz(v,n);R.append((v,T,f))
        if len(T)>1:pickle.dump((v,T,b),open(f'bild_{n}.pkl','wb'))
        if len(T)>1 or f:print(n,round(time.time()-t0),'s |',len(v),'Ziele',len(T),'Stücke',sum(t['km2'] for t in T),'km²',sorted({D[Z[i]['nr']-1]['gebiet'] for i in v})[:7],'fehlt' if f else '',f[:3],flush=True)
    pickle.dump((Z,R),open('teile.pkl','wb'));print('fertig',sum(len(r[1]) for r in R),'Stücke',sum(t['km2'] for r in R for t in r[1]),'km²',round(time.time()-t0))
