"""Bild einer Wand von vorn mit Feldern und Routen, aus dem Arbeitsstand: python3 wandblick.py NR EINHEIT ORDNER  (alle Wände ab 2.500 Punkten)"""
import sys,os,pickle,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import arbeit
FARBE=np.array([[150,150,150],[60,170,60],[90,200,70],[60,215,160],[40,220,230],[40,170,250],[40,110,245],[50,60,225],[60,30,160],[40,10,60],[10,0,20]],'u1')
nr,e,ziel=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3];os.makedirs(ziel,exist_ok=True);E=pickle.load(open(arbeit(nr)+'einheit_%02d.pkl'%e,'rb'));F=E['F'];m=5
for w in E['W']:
    if w['g'].sum()<2500:continue
    g=w['g'][::-1];f=(w['lab']+w['off'])[::-1];v=np.maximum(F['fels'],F['eis'])[np.where(g,f,0)];im=FARBE[np.clip(v,0,10)].copy();im[~g]=(235,225,215);im=cv2.resize(im,None,fx=m,fy=m,interpolation=cv2.INTER_NEAREST);fb=cv2.resize(np.where(g,f,-1).astype('f4'),None,fx=m,fy=m,interpolation=cv2.INTER_NEAREST);ed=(fb!=np.roll(fb,1,0))|(fb!=np.roll(fb,1,1));im[ed]=(im[ed]*.45).astype('u1')
    for r in E['routen']:
        if r.get('wand')!=w['kurz'] or len(r['linie_wand'])<2:continue
        p=np.array([[(s-w['s0'])/w['ds']*m,(w['nv']-1-(z-w['h0'])/w['dh'])*m] for s,z in r['linie_wand']],np.int32);cv2.polylines(im,[p],False,(255,255,255),3,cv2.LINE_AA);cv2.polylines(im,[p],False,(0,0,0),1,cv2.LINE_AA);cv2.putText(im,r['name'][:9],(int(p[0][0])-20,int(p[0][1])+14),0,.36,(0,0,0),1,cv2.LINE_AA)
    fn=ziel+'/'+w['name'].replace(' ','_').replace(',','')+'.png';cv2.imwrite(fn,im);print(fn,im.shape,'Felder',w['n'],'Steil im Mittel',round(float(w['steil'][w['g']].mean())))
