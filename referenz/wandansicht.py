from massivbau import *
from skimage.measure import find_contours
from scipy.spatial import cKDTree
def wand(m,box,mitte,z0,z1,dh=100,ds=100,start=None):
    (la0,lo0),(la1,lo1)=box; x0,y1=m.xy(la0,lo0); x1,y0=m.xy(la1,lo1); sl=(slice(int(y0/10),int(y1/10)),slice(int(x0/10),int(x1/10)))
    z=m.z[sl]; c=lambda h:max(find_contours(z,h),key=len)*10.
    M=c(mitte); M=M if M[0,1]<M[-1,1] else M[::-1]; L=np.r_[0,np.cumsum(np.hypot(*np.diff(M,axis=0).T))]
    n=int(L[-1]//ds); out=np.full((int((z1-z0)/dh),n),np.nan); lv=[]
    for h in range(z0,z1+1,dh):
        qq=[q for q in find_contours(z,h) if len(q)>15]; lv.append(cKDTree(np.concatenate(qq)*10.) if qq else cKDTree(np.array([[1e7,1e7]])))
    pos=[]
    for j in range(n):
        p=np.array([np.interp((j+.5)*ds,L,M[:,i]) for i in(0,1)]); pos.append((p[1]+sl[1].start*10,p[0]+sl[0].start*10))
        for rng in(range(int((mitte-z0)/dh),len(lv)-1),range(int((mitte-z0)/dh)-1,-1,-1)):
            q=p.copy(); up=rng.step>0
            for k in rng:
                t=lv[k+1 if up else k]; d,i=t.query(q); out[k,j]=math.degrees(math.atan2(dh,max(d,1))); q=t.data[i]
                if d>dh*1.6: out[k,j]=-out[k,j]; break
    return out,np.array(pos)
if __name__=='__main__':
    np.set_printoptions(linewidth=250)
    m=Massiv('yose'); w,p=wand(m,((37.7262,-119.6480),(37.7420,-119.6240)),1700,1200,2300)
    inv=Transformer.from_crs(32611,4326,always_xy=True)
    print('El Capitan',w.shape); 
    for k in range(w.shape[0]-1,-1,-1): print(1200+k*100,[' --' if np.isnan(v) else '%3d'%v for v in w[k]])
    lo=[inv.transform(m.x0+a,m.y1-b) for a,b in p]; print([round(a[0],4) for a in lo]); print([round(a[1],4) for a in lo])
    np.savez('dem/wand_elcap.npz',w=w,p=p)
    hd=m.feld(37.74611,-119.53194); ly=m.feld(37.7320,-119.5155); r=m.weg([ly,hd]); print('Half Dome',len(r),list(dict.fromkeys(m.typ[r])),'Ø',m.st[r].mean().round(),'Abstand Seilaufstieg',round(m.abst(r,37.7472,-119.5297)),[round(q) for q in m.cz[r][-6:]],'gipfel',m.zmax[hd].round())
    el=m.feld(37.7422,-119.6358); tal=m.feld(37.7265,-119.6360); r=m.weg([tal,el]); print('El Cap vom Tal',len(r),list(dict.fromkeys(m.typ[r])),'max',m.st[r].max().round(), 'Länge km',(np.hypot(np.diff(m.cx[r]),np.diff(m.cy[r])).sum()/1000).round(1))
