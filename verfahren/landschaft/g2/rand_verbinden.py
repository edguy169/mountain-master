"""Trägt in einem fertigen Nachbarstück das neue Stück ein (P312): python3 rand_verbinden.py ORDNER_NEU ORDNER_NACHBAR
Geändert werden nur rand.bin und rand.json des Nachbarn. Felder, Gelände und Routen bleiben, wie sie sind."""
import sys,os,json,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from stueck import felder_an
A,B=[p.rstrip('/')+'/' for p in sys.argv[1:3]];MA,MB=[json.load(open(p+'massiv.json',encoding='utf8')) for p in (A,B)];sn=MA['stueck']['nr'];res=MB['raster']['res'];J=json.load(open(B+'rand.json',encoding='utf8'));k=next(i for i,n in enumerate(J['nachbarn']) if n['stueck']==sn)+1
ga=cv2.imread(A+MA['stueck']['gebiet'],0)>127;gb=cv2.imread(B+MB['stueck']['gebiet'],0)>127;R=np.frombuffer(open(B+'rand.bin','rb').read(),[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]).copy()
di=int(round((MA['ursprung'][1]-MB['ursprung'][1])/res));dj=int(round((MB['ursprung'][0]-MA['ursprung'][0])/res))      # Zeile und Spalte in A = die in B plus di, dj
m=np.zeros(gb.shape,bool);h,w=gb.shape;a0,a1=max(0,-di),min(h,ga.shape[0]-di);b0,b1=max(0,-dj),min(w,ga.shape[1]-dj);m[a0:a1,b0:b1]=ga[a0+di:a1+di,b0+dj:b1+dj];print('Überlappung der Gebiete',int((m&gb).sum()),'Punkte')
G=[]
for oi,oj in ((0,1),(0,-1),(1,0),(-1,0)):
    v=np.zeros(gb.shape,bool);s1=(slice(max(0,-oi),h-max(0,oi)),slice(max(0,-oj),w-max(0,oj)));s2=(slice(max(0,oi),h-max(0,-oi)),slice(max(0,oj),w-max(0,-oj)));v[s1]=gb[s1]&m[s2];i,j=np.nonzero(v);G.append(np.stack([i,j,i+oi,j+oj],1))
G=np.concatenate(G);eig=felder_an(B,MB,G[:,0],G[:,1]);fre=felder_an(A,MA,G[:,2]+di,G[:,3]+dj);_,ix=np.unique(eig,return_index=True);paar=dict(zip(eig[ix].tolist(),fre[ix].tolist()))
alt=R['stueck']==k;R['stueck'][alt]=0;R['nachbarfeld'][alt]=0xFFFFFFFF;n=0
for q in range(len(R)):
    f=int(R['feld'][q])
    if f in paar and paar[f]!=0xFFFFFFFF:R['stueck'][q]=k;R['nachbarfeld'][q]=paar[f];n+=1
open(B+'rand.bin','wb').write(R.tobytes());J['nachbarn'][k-1]['gebaut']=True
for i,e in enumerate(J['nachbarn']):e['felder']=int((R['stueck']==i+1).sum())
J['felder_ohne_nachbarstueck']=int((R['stueck']==0).sum());json.dump(J,open(B+'rand.json','w',encoding='utf8'),ensure_ascii=False);print('Nachbar',MB['stueck']['nr'],'kennt jetzt',sn,'an',n,'Randfeldern, vorher vermutet',int(alt.sum()))
