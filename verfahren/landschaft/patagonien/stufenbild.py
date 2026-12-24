"""Bild vom Gelände in Stufen (Schritt 4c): links das Gelände so, wie die Karte es speichert (Schummerung aus den Kacheln),
rechts dasselbe mit den Stufen eingefärbt (fein rot, mittel gelb, grob blau). Dazu die Abweichung zur echten Höhe.
python3 verfahren/stufenbild.py NN x0 y0 breite hoehe datei.png   (Meter im Massiv)"""
import sys,os,json,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
sys.path.append(os.path.join(H,'..','..'));from pruefen import Daten
from laden import arbeit
import packung as PK
def schummer(z,res):
    gy,gx=np.gradient(z,res);n=1/np.sqrt(1+gx*gx+gy*gy);s=np.clip(-gx*n*.5-gy*n*.5+n*.7,0,1);return (s*235+20).astype('u1')
if __name__=='__main__':
    nr=int(sys.argv[1]);x0,y0,bw,bh=map(float,sys.argv[2:6]);aus=sys.argv[6];D=Daten(nr);K=D.kopf;res=K['raster']['res'];fein=len(K['pyramide']['stufen'])-1
    Z,Fd,_,(i0,j0)=D.fenster(fein,x0,y0,x0+bw,y0+bh)
    zr=np.load(arbeit(nr)+'z.npy',mmap_mode='r');ZR=np.asarray(zr[i0:i0+Z.shape[0],j0:j0+Z.shape[1]]).astype('f4')
    # Stufen wie beim Bauen (packung.gelaende), im Ausschnitt mit 300 m Rand gerechnet
    r=int(300/res);a0,b0=max(0,i0-r),max(0,j0-r);zz=np.asarray(zr[a0:i0+Z.shape[0]+r,b0:j0+Z.shape[1]+r]).astype('f4')
    Z2,F2,_,(c0,d0)=D.fenster(fein,b0*res,a0*res,(b0*res)+zz.shape[1]*res,(a0*res)+zz.shape[0]*res);F2=F2[:zz.shape[0],:zz.shape[1]];zz=zz[:F2.shape[0],:F2.shape[1]]
    import cv2 as _c;mb=_c.imread(os.path.join(D.O,K['maske']),_c.IMREAD_GRAYSCALE)[a0:a0+zz.shape[0],b0:b0+zz.shape[1]]
    dom=None
    if K.get('stueck',{}).get('gebiet'):dom=(_c.imread(os.path.join(D.O,K['stueck']['gebiet']),_c.IMREAD_GRAYSCALE)[a0:a0+zz.shape[0],b0:b0+zz.shape[1]]>0).astype('u1')
    pk=[(o['x']-b0*res,o['y']-a0*res) for o in D.orte if o.get('art') in ('huette','lager','gipfel','scharte','markant','ort')];li=[[(p[0]-b0*res,p[1]-a0*res) for p in r_['linie']] for r_ in D.routen if r_.get('linie')]
    fe,mi=PK.stufen_masken(zz,res,F2,D.F,mb,dom,pk,li);need=PK.stufen_bedarf(zz,res,fein+1,PK.GROB,fe,mi)[i0-a0:i0-a0+Z.shape[0],j0-b0:j0-b0+Z.shape[1]]
    s=schummer(Z,res);bild=cv2.cvtColor(s,cv2.COLOR_GRAY2BGR);farb=bild.copy().astype('f4')
    for st,c in ((fein,(60,60,230)),(fein-1,(40,200,240)),(fein-PK.GROB,(230,150,60))):farb[need==st]=farb[need==st]*.45+np.array(c,'f4')*.55
    fb=np.where(Fd<D.n,Fd.astype(np.int64),-1);ed=(fb!=np.roll(fb,1,0))|(fb!=np.roll(fb,1,1));farb[ed]*=.6
    farb=farb.astype('u1');ab=np.abs(Z-ZR)
    oben=np.concatenate([bild,np.full((bild.shape[0],12,3),255,'u1'),farb],1);k=max(1,int(round(1100/oben.shape[1]*2)));
    m=min(2.,1800/oben.shape[1]);oben=cv2.resize(oben,None,fx=m,fy=m,interpolation=cv2.INTER_NEAREST)
    kopf=np.full((90,oben.shape[1],3),255,'u1')
    t=['links: Gelände wie gespeichert, Schummerung aus den Kacheln (%g m Gitter)'%res,'rechts: rot fein, gelb mittel (%g m), blau grob (%g m), Linien sind Feldgrenzen'%(2*res,2**PK.GROB*res),'Abweichung von der echten Höhe: fein 0, mittel bis %.1f m, grob bis %.1f m'%(float(ab[need==fein-1].max()) if (need==fein-1).any() else 0,float(ab[need==fein-PK.GROB].max()) if (need==fein-PK.GROB).any() else 0)]
    for q,tx in enumerate(t):cv2.putText(kopf,tx,(12,26+q*28),cv2.FONT_HERSHEY_SIMPLEX,.7,(20,20,20),1,cv2.LINE_AA)
    cv2.imwrite(aus,np.concatenate([kopf,oben],0));print(aus,'Anteile fein, mittel, grob',[round(float((need==q).mean()),2) for q in (fein,fein-1,fein-PK.GROB)],'größte Abweichung',round(float(ab.max()),2))
