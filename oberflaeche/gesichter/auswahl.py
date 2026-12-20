"""Wählt je Herkunft und Geschlecht 30 Gesichter mit großer Verschiedenheit aus einem Vorrat von 120 (Konzept P311, P325).
Ganz extreme Köpfe (oberste 8 % nach Abstand von der Mitte) fallen vorher raus, damit alle passen."""
import sys,random,json,math
sys.path.insert(0,'/home/claude/mountain-master/verfahren/spiel')
from gesichter import form,KOPF,REGLER,PAAR
TY=['europa','suedasien','ostasien','zentralasien','anden','afrika','gemischt']
def vek(seed,frau):
    r=random.Random(seed*7919+1);g=lambda s:max(-1,min(1,r.gauss(0,.48)))*s
    c=r.choice(KOPF);u=r.uniform(.25,.7);v=[0.0]*len(KOPF);v[KOPF.index(c)]=u*1.2
    for o,n,a,b,s in REGLER:v.append(g(s*(.75 if frau else 1)))
    for o,n,a,b,s in PAAR:v.append(g(s*(.75 if frau else 1)));[r.uniform(-.06,.06) for _ in 'lr']
    return v
seed=lambda ti,z,fr:1000+z*37+fr*5000+ti*100000
A={}
for ti,t in enumerate(TY):
    for fr in(0,1):
        P=[(z,vek(seed(ti,z,fr),fr)+[random.Random(z+ti*1000).uniform(0,.35)*2]) for z in range(120)]
        n=len(P[0][1]);m=[sum(p[1][i] for p in P)/len(P) for i in range(n)]
        d=lambda a,b:math.dist(a,b)
        P.sort(key=lambda p:d(p[1],m));P=P[:int(len(P)*.92)]
        W=[P[0]]
        while len(W)<30:W.append(max((p for p in P if p not in W),key=lambda p:min(d(p[1],w[1]) for w in W)))
        A[f'{t}{fr}']=[dict(seed=seed(ti,z,fr),mager=round(random.Random(z+ti*1000).uniform(0,.35),3)) for z,_ in W]
json.dump(dict(stand='Auswahl v1, 30 je Herkunft und Geschlecht, nach Verschiedenheit aus 120',gesichter=A),open('/home/claude/mountain-master/daten/gesichter_auswahl.json','w'),indent=1)
print({k:len(v) for k,v in A.items()})
