"""Zeichnet die zwei Bilder der Beispieltour am Everest aus echten Höhen (verfahren/spiel/everest_sued_60m.npz):
  bild/everest_profil.svg  der Weg über den Südsattel von der Seite, für die Seite Expedition (Lager zeichnet die Oberfläche darüber)
  bild/everest_tour.jpg    Blick ins Westliche Cwm, Standbild für die Seite am Berg, bis die 3D-Karte da ist (S6.3)
und gibt die Punkte von Weg und Lagern für beispiel_tour.json aus.
Braucht numpy, scipy, cairocffi, opencv und Pillow. Aufruf: python3 spiel/kern/Seiten/Beispiel/everest_zeichnen.py"""
import sys,os,types,math,json,random,numpy as np
from scipy.ndimage import distance_transform_edt,map_coordinates
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__));R=os.path.abspath(H+'/../../../..');B=R+'/spiel/oberflaeche/bild/'
z=np.load(R+'/verfahren/spiel/everest_sued_60m.npz');a=z['z'].astype(float);O={str(n):tuple(map(float,o)) for n,o in zip(z['namen'],z['orte'])}
i=distance_transform_edt(a<4000,return_distances=False,return_indices=True);a=a[tuple(i)]
hoch=lambda i,j:float(map_coordinates(a,[[i],[j]],order=1)[0])
# Der Weg: gerade von Punkt zu Punkt, alle 60 m eine Höhe
P=['basis','eisbruch','lager1','lager2','lhotse','suedsattel','gipfel'];W=[];ORT={}
for p,q in zip(P,P[1:]+[None]):
    ORT[p]=len(W)
    if q is None:W.append(O[p]);break
    n=max(2,int(math.dist(O[p],O[q])));W+=[(O[p][0]+(O[q][0]-O[p][0])*k/n,O[p][1]+(O[q][1]-O[p][1])*k/n) for k in range(n)]
# ---- 1. Von der Seite, 716 mal 372 wie im Entwurf
BR,HO,GX,GY=716,372,548,48
s=[0]
for p,q in zip(W,W[1:]):s.append(s[-1]+math.dist(p,q))
hs=np.array([hoch(*p) for p in W]);hs=np.maximum.accumulate(np.convolve(np.pad(hs,2,mode='edge'),np.ones(5)/5,'valid'));hs[-1]=8726;X0=62
prof=[(X0+(GX-X0)*t/s[-1],336-(336-GY)*(h-hs[0])/(hs[-1]-hs[0])) for t,h in zip(s,hs)]
rand=[(0,341),(30,338)]+prof+[(590,82),(630,118),(672,140),(716,172)]
def y_(x):
    for (p,q),(u,v) in zip(rand,rand[1:]):
        if p<=x<=u:return q+(v-q)*(x-p)/max(u-p,1e-6)
    return rand[-1][1]
r=random.Random(8);zack=[(x,y_(x)+r.uniform(-3,3)) for x in range(0,717,9)];zack=[(x,y) if abs(x-GX)>5 else (GX,GY) for x,y in zack];st=[]
for _ in range(1500):
    x=r.uniform(4,712);y0=y_(x);t=r.random()**1.7*(HO-y0)*.8;y=y0+6+t;re=x>GX;l=r.uniform(7,20);n=.55 if re else .2;k=(.62 if re else .30)*(1-t/(HO-y0+1))
    if r.random()<k*1.5:st.append(f'<path d="M{x:.0f} {y:.0f}l{l*n*(1 if re else -1):.0f} {l:.0f}" stroke-opacity="{min(.75,k+.12):.2f}"/>')
open(B+'everest_profil.svg','w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {BR} {HO}" width="{BR}" height="{HO}"><g fill="none" stroke="#2B261E" stroke-linecap="round" stroke-linejoin="round"><path d="M{" L".join(f"{x:.0f} {y:.1f}" for x,y in zack)}" stroke-width="1.8" stroke-opacity=".9"/>{"".join(st)}</g></svg>\n')
# ---- 2. Der Blick ins Cwm, mit dem Zeichner für Berge aus oberflaeche/stich.py
m=types.ModuleType('berg');m.M={};g=tuple(int(v) for v in O['gipfel']);m.load=lambda n:(a.copy(),60.,60.,g,None,None);sys.modules['berg']=m;sys.path.insert(0,R+'/oberflaeche')
from stich import stich
V=dict(azi=262,dist=9500,hoch=2700,f=560,cy=-.02);W2,H2=833,816
def proj(i,j):
    A=math.radians(V['azi']);ex,ey=math.sin(A)*V['dist'],math.cos(A)*V['dist'];bl=math.atan2(-ex,-ey);dx,dy=(j-g[1])*60-ex,-(i-g[0])*60-ey;q=math.hypot(dx,dy);ph=math.atan2(dx,dy)-bl;q*=math.cos(ph)
    return W2/2+math.tan(ph)*V['f'],H2*V['cy']-(hoch(i,j)-a[g]-V['hoch'])/q*V['f']
stich('E','/tmp/everest_tour.png',W2,H2,V['azi'],V['dist'],V['hoch'],V['f'],V['cy'],.02,n=70000)
s_=Image.open('/tmp/everest_tour.png').convert('RGBA');p=Image.open(B+'papier.jpg').convert('RGB').resize((s_.width*2,s_.height)).crop((0,0,*s_.size)).convert('RGBA');p.alpha_composite(s_);p.convert('RGB').save(B+'everest_tour.jpg',quality=85)
f=lambda L:[[round(x),round(y)] for x,y in L]
print(json.dumps(dict(profil=f(prof[::2]+[(GX,GY)]),profil_orte={k:f([prof[v]])[0] for k,v in ORT.items()},blick=f([proj(*q) for q in W[::3]]+[proj(*W[-1])]),blick_orte={k:f([proj(*O[k])])[0] for k in P},hoehen={k:round(hoch(*O[k])) for k in P}),separators=(',',':')))
