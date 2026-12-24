"""Zeichnet bild/nose_profil.svg, El Capitan von der Seite mit der Nose (Seite Expedition an der Wand), aus der Linie im gebauten Massiv.
Gibt den Weg für beispiel_tour.json aus. Aufruf: python3 spiel/kern/Seiten/Beispiel/nose_zeichnen.py"""
import os,json,random
H=os.path.dirname(os.path.abspath(__file__));R=os.path.abspath(H+'/../../../..')
r=json.load(open(R+'/massive/massiv_09_yosemite/routen.json'));r=r if isinstance(r,list) else r['routen']
L=next(x for x in r if x['id']=='ROUTE_EL_CAPITAN_THE_NOSE')['linie']
BR,HO=716,372;TAL=1212;OBEN=L[-1][2];U,O=338,62;m=(U-O)/(OBEN-TAL);FUSS=350
hoehe=lambda z:U-(z-TAL)*m
# Der Weg im Schnitt: wie weit man von Süden her in die Wand hinein ist, und wie hoch
weit,wand=0,[]
for x,y,z in L:
    weit=max(weit,L[0][1]-y);wand.append((FUSS+weit*m,hoehe(z)))
tal=[(62,336),(140,335),(220,331),(290,325)]
weg=tal+wand
rand=[(0,338),(30,337)]+tal+wand+[(wand[-1][0]+40,wand[-1][1]-8),(wand[-1][0]+90,wand[-1][1]-10),(620,70),(716,96)]
r=random.Random(5);zack=[]
for (x,y),(u,v) in zip(rand,rand[1:]):
    n=max(1,int(max(abs(u-x),abs(v-y))/7))
    zack+=[(x+(u-x)*k/n+r.uniform(-1,1),y+(v-y)*k/n+r.uniform(-1,1)) for k in range(n)]
def kante(y):    # x der Wand auf dieser Höhe
    for (p,q),(u,v) in zip(weg,weg[1:]):
        if min(q,v)<=y<=max(q,v):return max(p,u)
    return None
st=[]
for _ in range(1500):
    y=r.uniform(rand[-3][1]+4,HO-6);k=kante(y)
    if k is None:k=0 if y>338 else wand[-1][0]+6
    x=k+4+r.random()**2.2*(BR-k-8);oben=70+max(0,x-620)*.27 if x>620 else wand[-1][1]-9 if x>wand[-1][0] else 0
    if y<oben+5:continue
    d=1-(x-k)/(BR-k)
    if r.random()<d*.75:l=r.uniform(8,22);st.append(f'<path d="M{x:.0f} {y:.0f}l{r.uniform(-1,2):.0f} {l:.0f}" stroke-opacity="{.15+.55*d:.2f}"/>')
p='M'+' L'.join(f'{x:.0f} {y:.1f}' for x,y in zack+[(716,96)])
open(R+'/spiel/oberflaeche/bild/nose_profil.svg','w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {BR} {HO}" width="{BR}" height="{HO}"><g fill="none" stroke="#2B261E" stroke-linecap="round" stroke-linejoin="round"><path d="{p}" stroke-width="1.8" stroke-opacity=".9"/>{"".join(st)}</g></svg>\n')
W=[[round(x),round(y)] for x,y in tal+wand[::4]+[wand[-1]]]
nr=lambda z:min(range(len(W)),key=lambda i:abs(W[i][1]-hoehe(z)) if i>=len(tal) else 999)
print(json.dumps(dict(weg=W,stellen={n:nr(z) for n,z in dict(turm=1745,camp4=1895,camp6=2065,sturz=1850,dolt=1620).items()},gipfel=W[-1],oben=OBEN),separators=(',',':')))
