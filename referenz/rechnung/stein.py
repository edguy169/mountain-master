import gelaende as ge;from gelaende import *;from wand import lade_rc,KT;import pickle,os
G={'Gouter':((45.83,6.80,45.87,6.86,32632,['N45_00_E006']),(45.8506,6.8297)),
'Eiger':((46.55,7.96,46.60,8.04,32632,['N46_00_E007','N46_00_E008']),(46.5775,8.0053)),
'Matterhorn':((45.95,7.62,46.00,7.69,32632,['N45_00_E007','N46_00_E007']),(45.9765,7.6586))}
def bau_(n,grenze=2500):
    b,g=G[n];ge.SHP=glob.glob(D+'rgi/*.shp')[0];z,zz,s,asp,eis,rc=lade(*b);top=gipfel(z,*rc(*g),q=10);h,w=z.shape;zf=zz.ravel();rng=np.random.default_rng(1)
    q=np.flatnonzero(((~eis)&(s>45)&(z>grenze)).ravel());W=40;st=np.repeat(q,W);gew=np.repeat(np.clip((s.ravel()[q]-40)/20,.25,1.5),W)/W
    nb=np.array([-w-1,-w,-w+1,-1,1,w-1,w,w+1]);ln=np.array([1.414,1,1.414,1,1,1.414,1,1.414])*C;cur=st.copy();v2=np.full(len(cur),25.);prev=np.full(len(cur),-1);R_=np.zeros(z.size)
    for it in range(300):
        r,k=cur//w,cur%w;ok=(r>1)&(r<h-2)&(k>1)&(k<w-2)&(v2>9);cur,v2,prev,gew=cur[ok],v2[ok],prev[ok],gew[ok]
        if not len(cur):break
        g_=(zf[cur][:,None]-zf[cur[:,None]+nb])/ln;bon=np.where(prev[:,None]>=0,.25*(1-np.minimum(np.abs(np.arange(8)[None]-prev[:,None]),2)/2),0)
        p=np.maximum(g_+bon,0)**3+1e-12;p/=p.sum(1,keepdims=True);j=(p.cumsum(1)>rng.random(len(cur))[:,None]).argmax(1);n_=cur+nb[j];l=ln[j];v2=(v2+2*9.81*(zf[cur]-zf[n_]-.58*l))*np.exp(-2*l/900);v2=np.minimum(v2,2500)
        cur=n_;prev=j;m=v2>9;np.add.at(R_,cur[m],gew[m])
    return dict(z=z,zz=zz,s=s,eis=eis,R=R_,top=top,b=b,rc=lade_rc(b)[0])
if __name__=='__main__':
    for n in G:
        d=bau_(n);rr=d['R'];print(n,d['z'].shape,'Gipfel',round(float(d['z'][d['top']])),'Last 50/90/99/max',[round(float(x),1) for x in np.percentile(rr[(d['z'].ravel()>2600)],[50,90,99,100])])
        d.pop('rc');pickle.dump(d,open('st_%s.pkl'%n,'wb'))
