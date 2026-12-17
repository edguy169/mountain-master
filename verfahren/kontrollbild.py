"""Kontrollbilder aus dem gespeicherten Datensatz: python3 verfahren/kontrollbild.py NN  (nach /tmp/kontrolle/)"""
import sys,os,json,gzip,struct,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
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
if __name__=='__main__':
    D=Daten(int(sys.argv[1]));os.makedirs('/tmp/kontrolle',exist_ok=True)
    for k in D.kopf.get('wandnetze',[]):wandbild(D,k,'/tmp/kontrolle/wand_%s.png'%k)
