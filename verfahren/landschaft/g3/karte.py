"""Arbeitskarte eines Ausschnitts zum Setzen von Wegpunkten: python3 karte.py NN x0 y0 x1 y1 [bild]  (Meter im Gitter, x nach Osten, y nach Sueden) schreibt /tmp/karte.jpg
Schatten, Hoehenlinien je 50 m (rot je 500 m, alle 100 m beschriftet), steiler als 60 Grad orange, Raster alle 200 m mit Zahlen. bild: Satellitenbild statt Schatten"""
import sys,os,json,math,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit
def karte(nr,x0,y0,x1,y1,bild=False,linien=(),fn='/tmp/karte.jpg',px=1500,abst=50):
    A=arbeit(nr);K=konfig(nr);res=K['res'];z=np.load(A+'z.npy',mmap_mode='r');i0,i1,j0,j1=int(y0/res),int(y1/res),int(x0/res),int(x1/res);s=np.asarray(z[i0:i1,j0:j1]);f=px/max(s.shape)
    gy,gx=np.gradient(s,res);st=np.degrees(np.arctan(np.hypot(gx,gy)));nz=1/np.sqrt(1+gx*gx+gy*gy);g=lambda a,b,c:np.clip((gx*a+gy*b+c)*nz,0,1);sch=.6*g(.55,.55,.6)+.4*g(-.55,.3,.75)
    im=np.repeat((50+200*sch).astype('u1')[...,None],3,2)
    if bild:
        b=np.load(A+'bild.npy',mmap_mode='r');k=int(K['bild_res']/res);b=np.asarray(b[i0//k:i1//k+1,j0//k:j1//k+1]);b=np.clip(b/np.percentile(b,97),0,1)**.8;im=(cv2.resize(b,(s.shape[1],s.shape[0]),interpolation=cv2.INTER_CUBIC).clip(0,1)*255).astype('u1')[...,::-1].copy()
    else:
        m=st>60;im[m]=(im[m]*.6+np.array([0,90,255])*.4).astype('u1')
    W,Hh=int(s.shape[1]*f),int(s.shape[0]*f);im=cv2.resize(im,(W,Hh),interpolation=cv2.INTER_CUBIC);sb=cv2.resize(cv2.GaussianBlur(s,(3,3),0),(W,Hh))
    for lv in range(int(s.min()//abst+1)*abst,int(s.max())+1,abst):
        c=cv2.findContours((sb>lv).astype('u1'),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0];cv2.drawContours(im,c,-1,(0,0,220) if lv%500==0 else (160,110,0) if lv%100==0 else (190,170,120),1)
        if lv%100==0:
            for q in sorted(c,key=len,reverse=True)[:3]:
                if len(q)>150:
                    for w in range(len(q)//4,len(q),max(len(q)//2,500)):p=q[w][0];cv2.putText(im,str(lv),(int(p[0])-14,int(p[1])+4),0,.38,(140,0,0),1,cv2.LINE_AA)
    sch=200 if x1-x0<=5000 else 500
    for v in range(int(math.ceil(x0/sch)*sch),int(x1),sch):u=int((v-x0)/res*f);cv2.line(im,(u,0),(u,Hh),(255,255,255) if not bild else (0,255,255),1);cv2.putText(im,str(v),(u+2,11),0,.4,(0,0,0),1,cv2.LINE_AA)
    for v in range(int(math.ceil(y0/sch)*sch),int(y1),sch):u=int((v-y0)/res*f);cv2.line(im,(0,u),(W,u),(255,255,255) if not bild else (0,255,255),1);cv2.putText(im,str(v),(2,u-2),0,.4,(0,0,0),1,cv2.LINE_AA)
    F=[(40,40,255),(30,170,30),(255,80,40),(0,200,255),(255,0,255),(170,170,0),(0,120,255),(180,0,120)]
    for n,(na,P) in enumerate(linien):
        q=np.array([[(x-x0)/res*f,(y-y0)/res*f] for x,y in P],np.int32);c=F[n%8];cv2.polylines(im,[q],False,c,2,cv2.LINE_AA);[cv2.circle(im,tuple(int(v) for v in a),4,c,-1) for a in q];a=q[len(q)//2];cv2.putText(im,str(n+1),(int(a[0])+5,int(a[1])-4),0,.6,c,2);cv2.putText(im,'%d %s'%(n+1,na.encode('ascii','replace').decode()[:44]),(8,Hh-8-17*n),0,.45,(255,255,255),3);cv2.putText(im,'%d %s'%(n+1,na.encode('ascii','replace').decode()[:44]),(8,Hh-8-17*n),0,.45,c,1)
    cv2.imwrite(fn,im,[cv2.IMWRITE_JPEG_QUALITY,88])
if __name__=='__main__':karte(int(sys.argv[1]),*[float(v) for v in sys.argv[2:6]],bild='bild' in sys.argv)
