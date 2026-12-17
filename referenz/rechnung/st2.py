from stein import *;from wandtest import BR
def korr(d,pts,br=8,meid=False,sch=1.):
    z=d['zz'];yy,xx=np.indices(z.shape);o=[];base=1+(d['R'].reshape(z.shape)*1.5 if meid else 0)
    for a,b in zip(pts,pts[1:]):
        v=np.array(b)-np.array(a);t=np.clip(((yy-a[0])*v[0]+(xx-a[1])*v[1])/max((v**2).sum(),1),0,1);ab=np.hypot(yy-a[0]-t*v[0],xx-a[1]-t*v[1]);o+=weg(z,np.minimum(d['s'],59),d['eis'],a,b,np.where(ab<=br,base,base*500))[(1 if o else 0):]
    return o
d=pickle.load(open('st_Gouter.pkl','rb'));rc=lade_rc(d['b'])[0];z=d['zz'];R=d['R'].reshape(z.shape)
m=(z>3230)&(z<3380)&(np.indices(z.shape)[1]>62)&(np.indices(z.shape)[1]<100)&(np.indices(z.shape)[0]>65)&(np.indices(z.shape)[0]<110)
print('Goûter Querung 3230-3380 m: Last Median %.1f 75%% %.1f max %.1f'%tuple(np.percentile(R[m&(R>2)],[50,75,100])))
Rc=np.percentile(R[m&(R>2)],75);k=.005/Rc   # 0,5 % je Stunde im Couloir
W={'Eiger':{'Nordwand 1938':([(46.5865,7.9945),(46.5815,7.9985),(46.5785,8.0030)],20,35),'Westflanke':([(46.5735,7.985),(46.5755,7.9975)],6,7),'Mittellegigrat':([(46.5855,8.0215),(46.5805,8.0125)],8,9)},
'Matterhorn':{'Hörnligrat':([(45.9825,7.6735),(45.9795,7.6665)],8,9),'Ostwand':([(45.975,7.6705),(45.976,7.664)],9,12),'Nordwand':([(45.9835,7.6585),(45.9795,7.6585)],14,22),'Westwand':([(45.976,7.645),(45.9763,7.652)],14,22),'Südwand':([(45.968,7.661),(45.972,7.660)],14,22)}}
for n in W:
    d=pickle.load(open('st_%s.pkl'%n,'rb'));rc=lade_rc(d['b'])[0];z=d['zz'];R=d['R'].reshape(z.shape)
    for r,(p,hj,ha) in W[n].items():
        pts=[rc(*q) for q in p]+[d['top']]
        for mei in(0,1):
            w=korr(d,pts,meid=mei);hm=np.abs(np.diff([z[a] for a in w]));zeit=np.r_[0,hm+3];zeit=zeit/zeit.sum();last=sum(R[a]*t for a,t in zip(w,zeit));
            f=lambda h,t:(1-math.exp(-k*last*h))*100
            print('%-11s %-14s %s Start %d Last %.1f | getroffen %.2f%% (heute %d h) %.2f%% (1963, %d h) | tot 40%%: %.2f / %.2f%%'%(n,r,('direkt  ','meidet  ')[mei],z[pts[0]],last,f(hj,0),hj,f(ha,0),ha,f(hj,0)*.4,f(ha,0)*.4))
print('je Std bei Last: Goûter .5%%, Eiger 99%%-Feld %.1f%%, max %.1f%%'%(k*np.percentile(R[R>2],99)*100,k*R.max()*100))
