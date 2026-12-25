"""Sucht leere (schwarze) Stellen im Satellitenbild fertiger Karten: python3 bild_leer_suchen.py [KARTENPROJEKT]. Liest nur die gröbste Stufe. Seen, Meer und Schatten sind auch dunkel, Treffer deshalb ansehen. Echte Lücken sind Rechtecke mit geraden Kanten"""
import glob,os,json,cv2,sys,numpy as np
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'));import packung as PK
X=(sys.argv[1] if len(sys.argv)>1 else os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..','mountain-master-maps')).rstrip('/')+'/';o=[]
for d in sorted(glob.glob(X+'massiv_*/')):
    M=json.load(open(d+'massiv.json'));n=os.path.basename(d[:-1]);L=glob.glob(d+'gelaende/0_*.jpg');st=M['pyramide']['stufen'][0];res=st['res'];ganz=0;schw=0;fl=0;best=(0,)
    for f in glob.glob(d+'gelaende/0_*.mmk'):
        _,x,y=os.path.basename(f)[:-4].split('_');i=PK.kachel_lesen(open(f,'rb').read())[3][:512,:512];inn=i<0xFFFFFFF0;ganz+=inn.sum();j=f[:-4]+'.jpg'
        if not os.path.exists(j):schw+=inn.sum();best=max(best,(inn.sum()*(res/1000)**2,'Datei fehlt',x,y));continue
        k=cv2.imread(j);k=cv2.resize(k,(512,512),interpolation=cv2.INTER_AREA) if k.shape[0]!=512 else k
        s=((k.max(2)<=5)&inn).astype('u1');schw+=s.sum();s=cv2.morphologyEx(s,cv2.MORPH_OPEN,np.ones((5,5),'u1'));c,l,q,_=cv2.connectedComponentsWithStats(s,connectivity=4)
        if c>1:a=1+q[1:,4].argmax();best=max(best,(q[a,4]*(res/1000)**2,'schwarz',x,y,q[a,:4].tolist(),round(q[a,4]/(q[a,2]*q[a,3]),2)))
        g=k.astype('f4');b=inn.reshape(64,8,64,8).all((1,3));u=g.reshape(64,8,64,8,3);fb=((u.std((1,3)).max(2)<.4)&b);fl+=fb.sum()*64
    o.append((round(100*schw/max(1,ganz),2),round(100*fl/max(1,ganz),2),n,len(L),[round(float(best[0]),2)]+list(best[1:])))
for q in sorted(o,reverse=True):
    if q[0]>.3 or q[4][0]>.5 or q[1]>3 or q[3]==0:print(q)
