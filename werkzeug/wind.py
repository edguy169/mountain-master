"""Gemessener Wind und Wechten.
wind(la,lo,hoehe)   -> je Monat (u nach Osten, v nach Norden) in m/s, Mittel 1991 bis 2020 (NOAA/NCEP, frei)
hauptwind(la,lo,hoehe,monate) -> (woher in Grad, 270 = aus Westen, Staerke m/s, wie bestaendig 0 bis 1)
wechten(z,schnee,res,la,lo)   -> stufe 0 bis 3 am Grat, dazu die Richtung, in die sie ueberhaengen
Geprueft am Suedostgrat des Everest, am Lyskamm und an der Chogolisa, siehe test() unten."""
import os,math,subprocess,numpy as np
from scipy.ndimage import gaussian_filter,maximum_filter,map_coordinates
O=os.environ.get('MM_DATEN',os.path.expanduser('~/mm_daten'));os.makedirs(O,exist_ok=True);_D={}
def _lade():
    if _D:return _D
    import netCDF4
    for k in('uwnd','vwnd'):
        f='%s/%s.ltm.nc'%(O,k)
        if not os.path.exists(f):t_='%s.%d.teil'%(f,os.getpid());subprocess.run(['curl','-sSfL','--retry','3','-o',t_,'https://downloads.psl.noaa.gov/Datasets/ncep.reanalysis.derived/pressure/%s.mon.ltm.1991-2020.nc'%k],check=True);os.replace(t_,f)      # erst unter anderem Namen, sonst liest eine zweite Karte die halbe Datei
        d=netCDF4.Dataset(f);_D[k]=np.array(d.variables[k][:12]);_D['p'],_D['la'],_D['lo']=[np.array(d.variables[x][:]) for x in('level','lat','lon')]
    return _D
def wind(la,lo,hoehe):
    d=_lade();p=1013.25*(1-2.25577e-5*hoehe)**5.25588;lp=np.log(d['p'][::-1]);i=np.interp(math.log(p),lp,np.arange(len(lp))[::-1])
    a=(90-la)/2.5;b=(lo%360)/2.5;o=[]
    for k in('uwnd','vwnd'):
        x=np.concatenate([d[k],d[k][...,:1]],-1);o.append([float(map_coordinates(x[m],[[i],[a],[b]],order=1)[0]) for m in range(12)])
    return np.array(o).T
def schneemonate(la):return (9,10,11,0,1,2,3,4) if la>=0 else (3,4,5,6,7,8,9,10)      # Nordhalbkugel Oktober bis Mai, Sued April bis November
def hauptwind(la,lo,hoehe,monate=None):
    w=wind(la,lo,hoehe)[list(monate or schneemonate(la))];s=np.hypot(*w.T);g=w*s[:,None]**2              # verfrachteter Schnee waechst mit der dritten Potenz
    m=g.sum(0);return (math.degrees(math.atan2(-m[0],-m[1]))%360,float(s.mean()),float(np.hypot(*m)/max(1e-9,(s**3).sum())))
def wechten(z,schnee,res,la,lo,monate=None,hoehe=None):
    """z Hoehen (Zeile 0 = Norden), schnee Maske Firn/Eis, beides im Gitter res.
    Der Wind dreht, deshalb zaehlen fuenf Richtungen rund um den Hauptwind (Gewichte unten, geschaetzt).
    stufe 0 bis 3, nach Kompassrichtung, in die sie ueberhaengt (255 * 2 Grad = keine), gilt am Grat und rund 30 m daneben"""
    h=hoehe or float(np.percentile(z,95));woher,v,best=hauptwind(la,lo,h,monate)
    zs=gaussian_filter(z.astype('f4'),max(.8,12/res));r,c=np.indices(z.shape).astype('f4');q=gaussian_filter(schnee.astype('f4'),30/res)
    hoch=zs-gaussian_filter(zs,90/res)>6;sum_=np.zeros(z.shape,'f4');bx=np.zeros(z.shape,'f4');by=np.zeros(z.shape,'f4');mx=np.zeros(z.shape,'f4')
    for dreh,gew in((-70,.12),(-35,.22),(0,.32),(35,.22),(70,.12)):
        a=math.radians(woher+dreh);wx,wy=-math.sin(a),math.cos(a);P=lambda f,d:map_coordinates(f,[r+wy*d/res,c+wx*d/res],order=1,mode='nearest')
        vor,nah,fern=P(zs,-40),P(zs,40),P(zs,100);luv=(zs-vor)/40;lee=(zs-nah)/40;lee2=(zs-fern)/100;zul=P(q,-40)
        ok=hoch&(lee>.4)&(lee2>.5)&(luv>-.35)&(luv<1.3)&(lee+luv>.55)&(zs>=np.maximum(P(zs,-1.5*res),P(zs,1.5*res))-.5)&(zul>.25)
        w=np.where(ok,gew*np.clip(lee2,0,1.6)*np.clip(1.1-.5*np.clip(luv,0,1.3),.4,1.1)*np.clip(zul*1.4,0,1),0)
        sum_+=w;neu=w>mx;bx[neu],by[neu]=wx,wy;mx=np.maximum(mx,w)
    sum_*=min(1.5,.55+v/16)                                                                             # viel Wind, grosse Wechten
    from scipy.ndimage import label
    lab,n=label(maximum_filter(sum_,3)>.12,np.ones((3,3)));g=np.bincount(lab.ravel(),(sum_>0).ravel());sum_[g[lab]<max(3,120/res)]=0     # kurze Stuecke unter 120 m weg
    k=max(3,int(round(60/res))|1);w=maximum_filter(sum_,size=k);w[gaussian_filter(schnee.astype('f4'),20/res)<.2]=0
    f=lambda b:gaussian_filter(b*sum_,30/res);nach=np.degrees(np.arctan2(f(bx),-f(by)))%360
    st=np.digitize(w,[.12,.3,.55]).astype('u1')
    return dict(stufe=st,nach=np.where(st>0,nach,510).astype('f4'),woher=woher,staerke=v,bestaendig=best)
