"""Wand von vorn aus der fertigen Karte, über alle Wandnetze hinweg, mit Schwierigkeit und Routen: python3 bild_vorn.py NN WAND aus.jpg [mass] [ohne]   (Wände aus lage.json)"""
import sys,os,json,numpy as np,cv2
from scipy.spatial import cKDTree
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..'));sys.path.insert(0,H)
from wandblick import Wand
from pruefen import Daten
FARBE=np.array([[150,150,150],[60,170,60],[90,200,70],[60,215,160],[40,220,230],[40,170,250],[40,110,245],[50,60,225],[60,30,160],[40,10,60],[10,0,20]],'u1')
def bild(nr,name,aus,mass=3,routen=True):
    D=Daten(nr);J=json.load(open(os.path.join(H,'lage.json'),encoding='utf8'));A=os.path.expanduser('~/mm_arbeit/%02d/'%nr);z=np.load(A+'z.npy',mmap_mode='r');G=json.load(open(A+'gitter.json'))['ziel'];w=Wand(z,G,D.kopf['epsg'],J['waende'][name]);S,h,T=w.bild(4,4);u=D.kopf['ursprung']
    ok=np.isfinite(T);SS,HH=np.meshgrid(S,h);X=w.a[0]+w.e[0]*SS+w.d[0]*T-u[0];Y=u[1]-(w.a[1]+w.e[1]*SS+w.d[1]*T);x0,x1,y0,y1=X[ok].min()-40,X[ok].max()+40,Y[ok].min()-40,Y[ok].max()+40
    P=[];Fd=[]
    kopf={k['kurz']:k for k in D.kopf.get('wandnetze_liste',[])}
    for k in D.kopf['wandnetze'] if not kopf else kopf:
        if kopf and not (x0-900<kopf[k]['ort'][0]<x1+900 and y0-900<kopf[k]['ort'][1]<y1+900):continue
        n=D.wand(k);g=n['g'];Zn=np.broadcast_to((n['h0']+np.arange(n['nv'])*n['dh'])[:,None],g.shape);P.append(np.stack([n['X'][g],n['Y'][g],Zn[g]],1));Fd.append(n['feld'][g])
    st=len(D.kopf['pyramide']['stufen'])-1;Zg,Fg,r,(i0,j0)=D.fenster(st,x0,y0,x1,y1);ii,jj=np.nonzero(Fg!=0xFFFFFFFF);P.append(np.stack([(jj+j0)*r,(ii+i0)*r,Zg[ii,jj]],1));Fd.append(Fg[ii,jj]);P=np.concatenate(P);Fd=np.concatenate(Fd);m=(P[:,0]>x0)&(P[:,0]<x1)&(P[:,1]>y0)&(P[:,1]<y1);P,Fd=P[m],Fd[m]
    f=np.full(T.shape,-1,np.int64);f[ok]=Fd[cKDTree(P).query(np.stack([X[ok],Y[ok],HH[ok]],1))[1]];F=D.F;v=np.maximum(F['fels'],F['eis'])
    gy,gx=np.gradient(np.where(ok,T,np.nan),4.);li=np.nan_to_num(np.clip((.6+.45*gx+.4*gy)/np.sqrt(1+gx**2+gy**2),.15,1.1),nan=.6);img=np.where(ok[...,None],FARBE[np.clip(v[np.maximum(f,0)],0,10)]*(.45+.6*li[...,None]),235).clip(0,255).astype('u1')[::-1];img=cv2.resize(img,None,fx=mass,fy=mass,interpolation=cv2.INTER_NEAREST)
    fb=cv2.resize(f[::-1].astype('f4'),None,fx=mass,fy=mass,interpolation=cv2.INTER_NEAREST);ed=(fb!=np.roll(fb,1,0))|(fb!=np.roll(fb,1,1));img[ed]=(img[ed]*.6).astype('u1');nh=len(h);zahl=0;pal=[(255,255,255),(255,255,120),(120,255,255),(255,160,255),(160,255,160)]
    if routen:
        for r in D.routen:
            L=np.array(r['linie']) if r.get('linie') else np.zeros((0,3))
            if not len(L):continue
            s_=(L[:,0]+u[0]-w.a[0])*w.e[0]+(u[1]-L[:,1]-w.a[1])*w.e[1];t_=(L[:,0]+u[0]-w.a[0])*w.d[0]+(u[1]-L[:,1]-w.a[1])*w.d[1];inn=(s_>0)&(s_<w.L)&(t_>-30)&(t_<w.tief);v0=np.interp(s_,S,np.arange(len(S)));tv=np.array([T[int(np.clip((q-h[0])/4,0,nh-1)),int(np.clip(round(a),0,len(S)-1))] for a,q in zip(v0,L[:,2])]);inn&=np.isfinite(tv)&(np.abs(t_-np.nan_to_num(tv))<30)      # was hinter der Wand liegt, nicht zeigen
            if inn.sum()<3:continue
            zahl+=1;p=np.stack([v0*mass,(nh-1-(L[:,2]-h[0])/4)*mass],1).astype(np.int32);c=pal[zahl%5]
            for a,b,ia,ib in zip(p[:-1],p[1:],inn[:-1],inn[1:]):
                if ia and ib:cv2.line(img,tuple(int(q) for q in a),tuple(int(q) for q in b),(0,0,0),3,cv2.LINE_AA);cv2.line(img,tuple(int(q) for q in a),tuple(int(q) for q in b),c,1,cv2.LINE_AA)
            k=np.flatnonzero(inn);q=p[k[len(k)//(2+zahl%3)]];cv2.putText(img,r['name'].encode('ascii','replace').decode()[:20],(int(q[0])+3,int(q[1])),cv2.FONT_HERSHEY_SIMPLEX,.36,(0,0,0),2,cv2.LINE_AA);cv2.putText(img,r['name'].encode('ascii','replace').decode()[:20],(int(q[0])+3,int(q[1])),cv2.FONT_HERSHEY_SIMPLEX,.36,(255,255,255),1,cv2.LINE_AA)
    cv2.imwrite(aus,img,[cv2.IMWRITE_JPEG_QUALITY,88]);print(aus,img.shape,'Routen',zahl)
if __name__=='__main__':bild(int(sys.argv[1]),sys.argv[2],sys.argv[3],int(sys.argv[4]) if len(sys.argv)>4 else 3,'ohne' not in sys.argv)
