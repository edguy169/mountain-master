"""Kontrollbilder aus dem gespeicherten Datensatz: python3 verfahren/kontrollbild.py NN  (nach /tmp/kontrolle/)"""
import sys,os,json,gzip,struct,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung,form
sys.path.append(os.path.join(H,'..','..'))
from pruefen import Daten
FARBE=np.array([[150,150,150],[60,170,60],[90,200,70],[60,215,160],[40,220,230],[40,170,250],[40,110,245],[50,60,225],[60,30,160],[40,10,60],[10,0,20]],'u1')  # BGR fuer Wert 0..10
def wandbild(D,kurz,pfad,spalte='fels',mass=3):
    W=D.wand(kurz);nu,nv=W['nu'],W['nv'];f=W['feld'][::-1];g=W['g'][::-1];v=D.F[spalte][np.where(g,f,0)];img=FARBE[np.clip(v,0,10)].copy();sh=(W['steil'][::-1].astype('f4')-60)/30;img=np.clip(img*(.75+.25*sh[...,None]),0,255).astype('u1');img[~g]=(235,225,215)
    img=cv2.resize(img,None,fx=mass,fy=mass,interpolation=cv2.INTER_NEAREST);fb=cv2.resize(np.where(g,f.astype(np.int64),-1).astype('f4'),None,fx=mass,fy=mass,interpolation=cv2.INTER_NEAREST)
    ed=(fb!=np.roll(fb,1,0))|(fb!=np.roll(fb,1,1));img[ed]=(img[ed]*.45).astype('u1')
    for r in D.routen:
        if r.get('wand')!=kurz:continue
        p=np.array([[(s-W['s0'])/W['ds']*mass,(nv-1-(z-W['h0'])/W['dh'])*mass] for s,z in r['linie_wand']],np.int32);cv2.polylines(img,[p],False,(255,255,255),2);cv2.polylines(img,[p],False,(0,0,0),1)
    cv2.imwrite(pfad,img)
def routenbilder(D,pfad='/tmp/kontrolle/',je=9,gr=440):
    """jede Route einmal auf einem Bild: Gelaende von oben mit Schatten, die Linie in der Farbe der Schwierigkeit ihrer Felder, Einstieg (Kreis) und Ende (Quadrat). Neun Routen je Blatt."""
    R=[r for r in D.routen if r.get('felder') and not r.get('gleich_wie')];py=D.kopf['pyramide'];st=max(0,len(py['stufen'])-2);F=D.F;bl=[]
    for n,r in enumerate(R):
        L=np.array(r['linie']);x0,y0=L[:,0].min(),L[:,1].min();x1,y1=L[:,0].max(),L[:,1].max();m=max(x1-x0,y1-y0,400)*.62+120;cx,cy=(x0+x1)/2,(y0+y1)/2;Z,_,res,(i0,j0)=D.fenster(st,cx-m,cy-m,cx+m,cy+m)
        gy,gx=np.gradient(Z,res);nz=1/np.sqrt(1+gx*gx+gy*gy);sch=np.clip((-gx*-.5-gy*-.6+.62)*nz,0,1);img=np.repeat((70+170*sch).astype('u1')[...,None],3,2);f=gr/max(img.shape[:2]);img=cv2.resize(img,None,fx=f,fy=f,interpolation=cv2.INTER_AREA if f<1 else cv2.INTER_CUBIC)
        k=np.array(r['felder']);w=np.maximum(F['fels'][k],F['eis'][k]);P=np.stack([(F['x'][k]/res-j0)*f,(F['y'][k]/res-i0)*f],1).astype(np.int32);Q=np.stack([(L[:,0]/res-j0)*f,(L[:,1]/res-i0)*f],1).astype(np.int32)
        cv2.polylines(img,[Q],False,(0,0,0),4,cv2.LINE_AA)
        for a_,b_,w_ in zip(P[:-1],P[1:],w[1:]):cv2.line(img,tuple(int(v) for v in a_),tuple(int(v) for v in b_),tuple(int(v) for v in FARBE[min(int(w_),10)]),2,cv2.LINE_AA)
        cv2.circle(img,tuple(int(v) for v in Q[0]),6,(255,255,255),2,cv2.LINE_AA);cv2.rectangle(img,tuple(int(v)-5 for v in Q[-1]),tuple(int(v)+5 for v in Q[-1]),(255,255,255),2)
        bild=np.full((gr+46,gr,3),245,'u1');bild[:img.shape[0],:img.shape[1]]=img[:gr,:gr]
        cv2.putText(bild,('%d %s'%(n+1,r['name'])).encode('ascii','replace').decode()[:52],(4,gr+17),cv2.FONT_HERSHEY_SIMPLEX,.42,(0,0,0),1,cv2.LINE_AA)
        cv2.putText(bild,'Fels %s Eis %s  %d Felder  %d bis %d m  Stufe %s'%(r['wert_fels'],r.get('wert_eis') or 0,len(k),F['z'][k[0]],F['z'][k[-1]],r.get('stufe')),(4,gr+37),cv2.FONT_HERSHEY_SIMPLEX,.4,(60,60,60),1,cv2.LINE_AA);bl.append(bild)
    sp=int(np.sqrt(je));aus=[]
    for q in range(0,len(bl),je):
        t_=bl[q:q+je]+[np.full_like(bl[0],245)]*(je-len(bl[q:q+je]));blatt=np.vstack([np.hstack(t_[i:i+sp]) for i in range(0,je,sp)]);fn=pfad+'routen_%02d.jpg'%(q//je+1);cv2.imwrite(fn,blatt,[cv2.IMWRITE_JPEG_QUALITY,82]);aus.append(fn)
    return aus
if __name__=='__main__':
    D=Daten(int(sys.argv[1]));os.makedirs('/tmp/kontrolle',exist_ok=True)
    if 'routen' in sys.argv:print(routenbilder(D))
    else:
        for k in D.kopf.get('wandnetze',[]):wandbild(D,k,'/tmp/kontrolle/wand_%s.png'%k)
