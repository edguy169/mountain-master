import numpy as np,heapq,math,json
W=np.load('dem/wand_elcap.npz'); S=np.abs(W['w'])[1:11]  # 1300..2200
nr,nc=S.shape; ok=np.isfinite(S)&(S>0)
# zusammenhaengende Wand: ab unterstem steilen Feld
for j in range(nc):
    st=[i for i in range(nr) if ok[i,j] and S[i,j]>=45]
    if not st: ok[:,j]=False;continue
    ok[:st[0],j]=False; ok[st[-1]+1:,j]=False
def gestein(seed,risse=7):
    r=np.random.default_rng(seed); G=np.where(r.random(S.shape)<.35,4,5).astype(int); R=np.zeros(S.shape,bool)
    for _ in range(risse):
        j=r.integers(0,nc); 
        for i in range(nr):
            if ok[i,j]: R[i,j]=True; G[i,j]=r.choice([2,3,3,4])
            j=int(np.clip(j+r.choice([-1,0,0,0,1]),0,nc-1))
    return G,R
def schwer(s,g): return np.clip((s-30)/60*4.5+(g-1)*1.35,1,11)
def linie(D,start=None):
    c=np.where(ok,np.exp(D/1.2),np.inf); Q=[];f={}
    for j in range(nc):
        u=[i for i in range(nr) if ok[i,j]]
        if u and (start is None or j in start): heapq.heappush(Q,(c[u[0],j],(u[0],j),None))
    while Q:
        k,u,p=heapq.heappop(Q)
        if u in f: continue
        f[u]=p; i,j=u
        if i+1>=nr or not ok[i+1,j]:
            r=[]
            while u: r.append(u);u=f[u]
            return r[::-1]
        for a,b,w in((1,0,1),(1,1,1.3),(1,-1,1.3),(0,1,1.1),(0,-1,1.1)):
            n=(i+a,j+b)
            if 0<=n[1]<nc and n[0]<nr and ok[n]: heapq.heappush(Q,(k+c[n]*w,n,u))
if __name__=='__main__':
    print('Wandfelder',ok.sum())
    G,R=gestein(1963); D=schwer(S,G); l=linie(D); ls=linie(schwer(S,np.full(S.shape,3)))
    a=lambda l:(len(l),[l[0][1],l[-1][1]],'max %.1f'%max(D[x] for x in l),'Riss %d%%'%(100*np.mean([R[x] for x in l])))
    print('nach Steilheit+Griffen',a(l)); print('nur Steilheit',a(ls))
    # Planung nach Wissen, viele Waende
    for wissen,(sg,ss) in {'Foto':(1.5,6),'unten mit Fernglas':(.8,3),'perfekt':(0,0)}.items():
        for orient in(3,6,9):
            fak=1.35-.08*orient; ub=[];ab=[];ver=[]
            for n in range(300):
                r=np.random.default_rng(n); G,_=gestein(n); D=schwer(S,G)
                Gg=np.clip(G+r.normal(0,sg*fak,S.shape),1,5); Dg=schwer(S+r.normal(0,ss*fak,S.shape),Gg); p=linie(Dg); best=linie(D)
                mx=lambda l:max(D[x] for x in l); ub.append(sum(D[x]>Dg[x]+1.5 for x in p)); ver.append(mx(p)-mx(best)); ab.append(mx(p)>8.5 and mx(best)<=8.5)
            print(wissen,'Orientierung',orient,'| boese Ueberraschungen je Route %.1f'%np.mean(ub),'| schwerste Stelle +%.1f'%np.mean(ver),'| unnoetig gescheitert %d%%'%(100*np.mean(ab)))
