"""Sucht Wolken im Satellitenbild fertiger Karten: python3 bild_wolken_suchen.py [KARTENPROJEKT]. Weiß, wo laut Karte weder Firn noch Eis liegt, ist verdächtig. Liest nur die gröbste Stufe.
Schnee neben dem Gletscher, Salz, heller Kalk und Brandung sind auch weiß, Treffer deshalb ansehen. Zahlen: Anteil weiß außerhalb von Firn und Eis in Prozent, größter Fleck in km2"""
import glob,os,json,cv2,sys,numpy as np
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'));import packung as PK
X=(sys.argv[1] if len(sys.argv)>1 else os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..','mountain-master-maps')).rstrip('/')+'/';o=[]
for d in sorted(glob.glob(X+'massiv_*/')):
    M=json.load(open(d+'massiv.json'));n=os.path.basename(d[:-1]);res=M['pyramide']['stufen'][0]['res'];F=PK.felder(d);V=json.load(open(d+'felder.json'))['verzeichnis']['boden'];eis=np.isin(F['boden'],[i for i,b in enumerate(V) if b in('Firn','Eis')]);ganz=0;w_=0;best=0
    for f in glob.glob(d+'gelaende/0_*.mmk'):
        j=f[:-4]+'.jpg'
        if not os.path.exists(j):continue
        i=PK.kachel_lesen(open(f,'rb').read())[3][:512,:512];inn=i<len(eis);e=np.zeros(i.shape,bool);e[inn]=eis[i[inn]];e=cv2.dilate(e.astype('u1'),np.ones((5,5),'u1'))>0
        k=cv2.imread(j);k=cv2.resize(k,(512,512),interpolation=cv2.INTER_AREA) if k.shape[0]!=512 else k;w=((k.min(2)>165)&(k.max(2).astype(int)-k.min(2)<45)&inn&~e).astype('u1');ganz+=inn.sum();w_+=w.sum()
        c,l,q,_=cv2.connectedComponentsWithStats(cv2.morphologyEx(w,cv2.MORPH_OPEN,np.ones((3,3),'u1')),connectivity=8)
        if c>1:best=max(best,q[1:,4].max()*(res/1000)**2)
    o.append((round(100*w_/max(1,ganz),2),round(float(best),2),n))
for q in sorted(o,reverse=True):
    if q[0]>.4 or q[1]>.5:print(*q)
