"""Abstecher in der gezeichneten Linie einer Route: Punkte neben dem Weg, zu denen sie hinausläuft und gleich zurückkommt, obwohl die Route dort kein Feld hat.
    python3 verfahren/routen_abstecher.py KARTENPROJEKT [ORDNER ...] [--mach]      ohne --mach nur melden
Es ändern sich nur linie und laenge_m, nie Felder oder Werte. Wegpunkte bleiben."""
import sys,json,os;H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,"programm"))
import packung as PK,numpy as np
from scipy.spatial import cKDTree
M=sys.argv[1];nur=sys.argv[2:]
n=0;MACH='--mach' in nur;nur=[x for x in nur if x!='--mach']
import math
from routen_glatt import verloren
for o in sorted(os.listdir(M)):
    if not os.path.exists(M+'/'+o+'/routen.json') or nur and o not in nur:continue
    T=open(M+'/'+o+'/routen.json').read();d=json.loads(T);geaend=0;R=d if isinstance(d,list) else d['routen'];F=None
    for r in R:
        P=np.array([q[:3] for q in r.get('linie') or []],float)
        if len(P)<5 or len(r['felder'])<3:continue
        W=np.array([[w['x'],w['y']] for w in r['wegpunkte'] if w.get('x') is not None]).reshape(-1,2)
        s=np.linalg.norm(np.diff(P,axis=0),axis=1);dd=np.r_[0,np.cumsum(s)];i=0
        weg=set()
        while i<len(P)-2:
            g=0
            for j in range(min(i+12,len(P)-1),i+1,-1):
                w=dd[j]-dd[i];c=np.linalg.norm(P[j]-P[i])
                if 60<w<500 and c<.4*w:
                    X=P[i+1:j]
                    if len(W) and np.linalg.norm(X[:,None,:2]-W,axis=2).min()<15:continue
                    if F is None:F=PK.felder(M+'/'+o)
                    f=np.array(r['felder']);C=np.stack([F['x'][f],F['y'][f],F['z'][f]],1).astype(float);rad=np.sqrt(F['flaeche'][f]/3.14).astype(float)
                    q=(np.linalg.norm(X[:,None]-C,axis=2)-1.5*rad).min(1);e=(np.linalg.norm(P[[i,j]][:,None]-C,axis=2)-1.5*rad).min(1)
                    if q.min()>12 and e.max()<=8 and c<=60:
                        n+=1;g=j;print(o,'|',r['id'],'|',r['name'][:40],'| Punkte',i+1,j-1,'von',len(P),'Umweg',round(w),'statt',round(c),'z',round(P[i,2]),'daneben',round(q.min()),flush=True);weg.update(range(i+1,j));break
            i=g or i+1
        if MACH and weg:
            L=[p for k,p in enumerate(r['linie']) if k not in weg]
            if verloren(r['linie'],L,W):print('   Wegpunkt, bleibt');continue
            L=[p for k,p in enumerate(L) if k==0 or p!=L[k-1]];r['linie']=L;r['laenge_m']=int(sum(math.dist(a[:3],b[:3]) for a,b in zip(L,L[1:])));geaend+=1
    if geaend:open(M+'/'+o+'/routen.json','w').write(json.dumps(d,ensure_ascii=False,separators=(',',':') if '": ' not in T[:400] else None));print('   geschrieben',o,geaend)
print('Funde',n)
