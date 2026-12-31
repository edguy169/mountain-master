"""Vergleichsbild einer Wand von vorn mit dem heutigen Punktabstand und mit doppeltem Abstand (Schritt 4c, Punkt 4).
Gleicher Blick, gleiche Felder: beim doppelten Abstand bleibt jeder zweite Punkt in jeder zweiten Zeile, die Feldnummern bleiben.
python3 verfahren/wandvergleich.py NN KURZ ORDNER   schreibt ORDNER/wand_KURZ_Am.png und ORDNER/wand_KURZ_Bm.png"""
import sys,os,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from pruefen import Daten
from kontrollbild import FARBE
def bild(D,W,k,breite=2200):
    jj=np.flatnonzero(W['g'].any(0));j0=max(0,jj.min()-4)//2*2;j1=jj.max()+5      # nur der Teil mit Wand, für beide Abstände gleich
    W=dict(W,feld=W['feld'][:,j0:j1],g=W['g'][:,j0:j1],steil=W['steil'][:,j0:j1],s0=W['s0']+j0*W['ds'])
    f=W['feld'][::-1][::k,::k];g=W['g'][::-1][::k,::k];st=W['steil'][::-1][::k,::k].astype('f4');nv,nu=f.shape;m=breite/nu
    v=np.maximum(D.F['fels'],D.F['eis'])[np.where(g,f,0)];img=FARBE[np.clip(v,0,10)].copy();sh=(st-60)/30;img=np.clip(img*(.75+.25*sh[...,None]),0,255).astype('u1');img[~g]=(235,225,215)
    img=cv2.resize(img,(breite,int(nv*m)),interpolation=cv2.INTER_NEAREST);fb=cv2.resize(np.where(g,f.astype(np.int64),-1).astype('f4'),(breite,int(nv*m)),interpolation=cv2.INTER_NEAREST)
    ed=(fb!=np.roll(fb,1,0))|(fb!=np.roll(fb,1,1));img[ed]=(img[ed]*.45).astype('u1')
    for r in D.routen:
        if r.get('wand')!=W['kurz'] or not r.get('linie_wand'):continue
        p=np.array([[(s-W['s0'])/W['ds']/k*m,(nv-1-(z-W['h0'])/W['dh']/k)*m] for s,z in r['linie_wand']],np.int32);cv2.polylines(img,[p],False,(255,255,255),3,cv2.LINE_AA);cv2.polylines(img,[p],False,(0,0,0),1,cv2.LINE_AA)
    ab=W['ds']*k;cv2.rectangle(img,(0,0),(820,58),(255,255,255),-1);cv2.putText(img,'%s, Punktabstand %g m'%(W['name'],ab),(14,40),cv2.FONT_HERSHEY_SIMPLEX,1.1,(20,20,20),2,cv2.LINE_AA)
    return img,set(np.unique(f[g]).tolist())
if __name__=='__main__':
    nr,kurz,O=int(sys.argv[1]),sys.argv[2],sys.argv[3];D=Daten(nr);W=D.wand(kurz);os.makedirs(O,exist_ok=True);alle=None
    for k in (1,2):
        img,fe=bild(D,W,k);fn=os.path.join(O,'wand_%s_%gm.png'%(kurz,W['ds']*k));cv2.imwrite(fn,img)
        if alle is None:alle=fe
        print(fn,'Punkte',int(W['g'][::k,::k].sum()),'Felder zu sehen',len(fe),'davon fehlen gegenüber dem heutigen Abstand',len(alle-fe))
