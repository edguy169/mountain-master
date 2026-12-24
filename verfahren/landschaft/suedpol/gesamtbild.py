"""Alle Abenteuerkarten auf einem Blatt. python3 gesamtbild.py, liest beispielbilder/muster_KURZ/Uebersicht_vN.jpg (N ist die Version der Karte) in der Reihenfolge der Kartenliste"""
import os,sys,json,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path[:0]=[H];import format as F
B=os.path.abspath(H+'/../../../beispielbilder');L=[(e['ordner'][10:],e['version']) for e in json.load(open(F.karten()+'/index.json',encoding='utf8')) if e['art']=='Abenteuer'];b,h=760,620;R=[]
for k,v in L:
    a=cv2.imread(f'{B}/muster_{k}/Uebersicht_v{v}.jpg');f=min((b-20)/a.shape[1],(h-20)/a.shape[0]);a=cv2.resize(a,None,fx=f,fy=f,interpolation=cv2.INTER_AREA);t=np.full((h,b,3),255,'u1');y,x=(h-a.shape[0])//2,(b-a.shape[1])//2;t[y:y+a.shape[0],x:x+a.shape[1]]=a;t[-1]=t[:,-1]=210;R.append(t)
while len(R)%3:R.append(np.full((h,b,3),255,'u1'))
os.makedirs(B+'/abenteuer',exist_ok=True);cv2.imwrite(B+'/abenteuer/Alle_Abenteuerkarten_v2.jpg',np.vstack([np.hstack(R[i:i+3]) for i in range(0,len(R),3)]),[cv2.IMWRITE_JPEG_QUALITY,86]);print(len(L),'Karten')
