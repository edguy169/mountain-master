import sys;sys.path.insert(0,'/home/claude')
import numpy as np,math,cv2
from scipy.ndimage import map_coordinates,gaussian_filter,zoom
from berg import load
def blick(name,W,H,azi,dist,hoch,f,cy,nah):
    a,dx,dy,g,_,_=load(name);k=3;a=zoom(a,k,order=3);dx/=k;dy/=k;i,j=g[0]*k+1,g[1]*k+1;w=a[i-20:i+20,j-20:j+20];u=np.unravel_index(w.argmax(),w.shape);g=(i-20+u[0],j-20+u[1]);a=a-a[g]
    gy,gx=np.gradient(a,dy,dx);gy=-gy;A=math.radians(azi);ex,ey=math.sin(A)*dist,math.cos(A)*dist;b=math.atan2(-ex,-ey)
    phi=b+np.arctan((np.arange(W)-W/2)/f);top=np.full(W,H-1.);V={n:np.zeros((H,W),np.float32) for n in('Z','GX','GY','HH','X','Y')}
    for d in np.arange(dist*nah,dist*1.8,5.):
        r=d/np.cos(phi-b);x=ex+np.sin(phi)*r;y=ey+np.cos(phi)*r;c=x/dx+g[1];ro=-y/dy+g[0];ok=(c>2)&(c<a.shape[1]-3)&(ro>2)&(ro<a.shape[0]-3)
        z,p,q=(map_coordinates(t,[ro,c],order=1,mode='nearest') for t in(a,gx,gy));s=H*cy-(z-hoch)/d*f
        for i in np.where(ok&(s<top))[0]:
            u=int(max(0,math.ceil(s[i])));v=int(top[i])
            for n,w in zip(V,(d,p[i],q[i],z[i],x[i],y[i])):V[n][u:v+1,i]=w
            top[i]=s[i]
    def proj(x,y):
        h=float(map_coordinates(a,[[-y/dy+g[0]],[x/dx+g[1]]],order=1)[0]);rx,ry=x-ex,y-ey;d=rx*math.sin(b)+ry*math.cos(b);s=rx*math.cos(b)-ry*math.sin(b)
        px,py=W/2+s/d*f,H*cy-(h-hoch)/d*f;i,j=int(round(py)),int(round(px));frei=0<=i<H and 0<=j<W and V['Z'][min(H-1,i+2),j]>d-90
        return px,py,frei
    hoehe=lambda x,y:map_coordinates(a,[-np.asarray(y)/dy+g[0],np.asarray(x)/dx+g[1]],order=1)
    return V,proj,hoehe
def farbe(V,azsonne,hsonne,seed=2):
    Z,GX,GY,HH=V['Z'],V['GX'],V['GY'],V['HH'];H,W=Z.shape;da=Z>0;r=np.random.default_rng(seed);st=np.degrees(np.arctan(np.hypot(GX,GY)))
    az,ho=map(math.radians,(azsonne,hsonne));L=np.array([math.sin(az)*math.cos(ho),math.cos(az)*math.cos(ho),math.sin(ho)]);sh=np.clip((-GX*L[0]-GY*L[1]+L[2])/np.sqrt(1+GX**2+GY**2),0,1)
    # Rauschen am Gelände festgemacht, lang in Fallrichtung
    n=sum(g*gaussian_filter(r.normal(size=(H,W)),(s*2.6,s*.8)) /gaussian_filter(r.normal(size=(200,200)),(s*2.6,s*.8)).std() for s,g in((1,.5),(2.5,.7),(7,.8)))
    fels=np.stack([np.full_like(Z,v) for v in(112,104,94)],-1)+n[...,None]*13;schnee=np.stack([np.full_like(Z,v) for v in(236,240,245)],-1)
    m=np.clip((47-st+n*5+(HH+900)/170)/9,0,1)*np.clip((HH+1650+n*60)/260,0,1);gras=np.stack([np.full_like(Z,v) for v in(116,112,84)],-1)+n[...,None]*8;t=np.clip((-1300-HH)/400,0,1)[...,None]
    c=(fels*(1-t)+gras*t)*(1-m[...,None])+schnee*m[...,None];licht=.36+.86*sh;c=c*licht[...,None]*np.array([1.02,1.0,.97])+(1-sh[...,None])*np.array([2,8,20])
    nebel=np.clip((Z-5800)/7500,0,.62)[...,None];himmel=np.stack([np.linspace(x,y,H)[:,None].repeat(W,1) for x,y in((110,196),(142,206),(168,212))],-1);c=c*(1-nebel)+np.array([186,199,208])*nebel
    out=np.where(da[...,None],c,himmel);return np.clip(out,0,255)
def grat(hoehe,az0,weite,R,schritt=40):
    P=[(0.,0.)];az=az0
    for r in np.arange(schritt,R,schritt):
        W=np.radians(np.arange(az-weite,az+weite+.1,1.5));z=hoehe(np.sin(W)*r,np.cos(W)*r);k=W[int(np.argmax(z-np.abs(np.degrees(W)-az)*.8))];az=.5*az+.5*math.degrees(k);P.append((math.sin(k)*r,math.cos(k)*r))
    P=np.array(P);P[1:-1]=(P[:-2]+2*P[1:-1]+P[2:])/4;return P
if __name__=='__main__':
    S=2;W,H=880,640
    V,proj,hoehe=blick('Matterhorn',W*S,H*S,38,7000,-380,2350*S/1.25,.335,.66);im=farbe(V,110,38)
    import json;R={'hoernli':grat(hoehe,57,14,1750),'zmutt':grat(hoehe,300,18,1500),'furggen':grat(hoehe,140,16,1400)}
    R['schmid']=np.array([(math.sin(math.radians(a))*r,math.cos(math.radians(a))*r) for r,a in((0,350),(120,335),(300,338),(480,346),(650,356),(820,2),(960,6),(1060,8))])
    R['idee']=np.array([(math.sin(math.radians(a))*r,math.cos(math.radians(a))*r) for r,a in((60,20),(200,24),(380,27),(560,27),(740,24),(900,22),(1030,20))])
    out={};v=im.copy()
    for n,P in R.items():
        Q=[proj(*p) for p in P];out[n]=[(round(x/S,1),round(y/S,1),bool(s)) for x,y,s in Q];print(n,out[n][::4])
        for (x,y,s),(x2,y2,s2) in zip(Q,Q[1:]):
            if s and s2:cv2.line(v,(int(x),int(y)),(int(x2),int(y2)),(255,60,30),4,cv2.LINE_AA)
    json.dump(out,open('linien.json','w'));cv2.imwrite('bild/berg3d.jpg',im[...,::-1].astype('uint8'),[cv2.IMWRITE_JPEG_QUALITY,88]);cv2.imwrite('v3.jpg',cv2.resize(v[...,::-1].astype('uint8'),(W,H),interpolation=cv2.INTER_AREA))
