import sys;sys.path.insert(0,'/home/claude')
import numpy as np,math,cv2,cairocffi as cairo
from scipy.ndimage import map_coordinates,gaussian_filter,zoom
from berg import M,load
def stich(name,aus,W,H,azi,dist,hoch,f,cy,nah,seed=3,n=26000,tinte=(.16,.13,.10)):
    a,dx,dy,g,_,_=load(name);k=3;a=zoom(a,k,order=3);dx/=k;dy/=k;g=(g[0]*k+1,g[1]*k+1);a=a-a[g[0]-9:g[0]+9,g[1]-9:g[1]+9].max()
    gy,gx=np.gradient(a,dy,dx);gy=-gy   # gy nach Norden
    A=math.radians(azi);ex,ey=math.sin(A)*dist,math.cos(A)*dist     # Auge, in dieser Richtung vom Gipfel
    blick=math.atan2(-ex,-ey);cols=np.arange(W);phi=blick+np.arctan((cols-W/2)/f)
    top=np.full(W,H-1.);Z=np.zeros((H,W),np.float32);GX=np.zeros_like(Z);GY=np.zeros_like(Z);HH=np.zeros_like(Z)
    for d in np.arange(dist*nah,dist*1.8,6.):
        r=d/np.cos(phi-blick);x=ex+np.sin(phi)*r;y=ey+np.cos(phi)*r
        c=x/dx+g[1];ro=-y/dy+g[0];ok=(c>2)&(c<a.shape[1]-3)&(ro>2)&(ro<a.shape[0]-3)
        z,p,q=(map_coordinates(t,[ro,c],order=1,mode='nearest') for t in(a,gx,gy))
        s=H*cy-(z-hoch)/d*f
        for i in np.where(ok&(s<top))[0]:
            u=int(max(0,math.ceil(s[i])));v=int(top[i]);Z[u:v+1,i]=d;GX[u:v+1,i]=p[i];GY[u:v+1,i]=q[i];HH[u:v+1,i]=z[i];top[i]=s[i]
    da=Z>0;L=np.array([math.sin(A+1.15)*.75,math.cos(A+1.15)*.75,.62]);L/=np.linalg.norm(L)
    sh=(-GX*L[0]-GY*L[1]+L[2])/np.sqrt(1+GX**2+GY**2);dunkel=np.clip(.80-sh*1.15,0,1)
    dunkel=np.clip(dunkel+.35*np.clip((np.hypot(GX,GY)-1.2)/1.5,0,1)*(sh<.55),0,1)
    # Fallinie im Bild
    rx,ry=math.cos(-blick),math.sin(-blick);qx=-GX*math.cos(blick)+GY*math.sin(blick);tief=-GX*math.sin(blick)-GY*math.cos(blick);steil=np.hypot(GX,GY)+1e-3
    vx=qx;vy=steil**2+tief*.35;nn=np.hypot(vx,vy)+1e-6;vx/=nn;vy/=nn;vx=gaussian_filter(vx,1.2);vy=gaussian_filter(vy,1.2)
    S=2;fl=cairo.ImageSurface(cairo.FORMAT_ARGB32,W*S,H*S);c=cairo.Context(fl);c.scale(S,S);c.set_line_cap(cairo.LINE_CAP_ROUND);R=np.random.default_rng(seed)
    def aussen(x,y):
        rand=min(1,x/(W*.22),(W-x)/(W*.16),(H-y)/(H*.30));return max(0,rand)
    for _ in range(n):
        x,y=R.random()*W,R.random()*H;i,j=int(y),int(x)
        if not da[i,j]:continue
        D=dunkel[i,j]*aussen(x,y)**.7
        if R.random()>D*1.5:continue
        l=int(5+R.random()*13);c.move_to(x,y);z0=Z[i,j]
        for s in range(l):
            x+=vx[i,j]*1.4+R.normal()*.12;y+=vy[i,j]*1.4+R.normal()*.12;i,j=int(y),int(x)
            if not(0<=i<H and 0<=j<W) or abs(Z[i,j]-z0)>140:break
            z0=Z[i,j];c.line_to(x,y)
        c.set_source_rgba(*tinte,.45+.45*D);c.set_line_width(.35+.75*D);c.stroke()
    # Umrisse, wo die Tiefe springt
    for j in range(1,W):
        for i in range(1,H):
            if Z[i,j]>0 and (Z[i-1,j]==0 or Z[i-1,j]-Z[i,j]>130):
                r=aussen(j,i)
                if r>.03:
                    c.set_source_rgba(*tinte,.85*min(1,r*1.6));c.rectangle(j-.6+R.normal()*.15,i-.55,1.35,.9+.5*R.random());c.fill()
    fl.write_to_png(aus);return da.mean()
if __name__=='__main__':
    print(stich('Matterhorn','matterhorn.png',620,300,48,5600,-900,1150,.43))
    print(stich('Eiger','eiger.png',620,300,335,5200,-1300,900,.46))
