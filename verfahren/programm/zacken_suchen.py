import json,glob,os,numpy as np
out=[];nk=nr=0
for p in sorted(glob.glob('/home/claude/mountain-master-maps/massiv_*/routen.json')):
    nk+=1
    for r in json.load(open(p)):
        L=r.get('linie') or []
        if len(L)<4:continue
        nr+=1
        P=np.array([q[:3] for q in L],float);k=[0]
        for q in range(1,len(P)):
            if abs(P[q]-P[k[-1]]).max()>8:k.append(q)
        if len(k)<4:continue
        P=P[k];d=np.r_[0,np.cumsum(np.linalg.norm(np.diff(P,axis=0),axis=1))]
        W=np.array([[w['x'],w['y'],w['z']] for w in r.get('wegpunkte',[]) if w.get('z') is not None and w.get('x') is not None],float).reshape(-1,3)
        i=0;best=[]
        while i<len(P)-2:
            je=int(np.searchsorted(d,d[i]+500,'right'));cc=np.linalg.norm(P[i+2:je]-P[i],axis=1);ss=d[i+2:je]-d[i];js=np.nonzero((ss>=60)&(cc<=0.35*ss))[0]+i+2;f=None
            for j in js:
                s=d[j]-d[i];c=np.linalg.norm(P[j]-P[i])
                if s<60 or c>0.35*s or s<2*((f or (0,))[0]):continue
                m=i+1+int(np.argmax(np.linalg.norm(P[i+1:j]-(P[i]+P[j])/2,axis=1)));a=float(np.linalg.norm(P[m]-(P[i]+P[j])/2))
                if a<30:continue
                gew=len(W) and np.min(np.linalg.norm(W-P[m],axis=1))<40
                if f is None or a>f[0]:f=(a,m,j,bool(gew))
            if f and not f[3]:best.append((round(f[0]),[round(v) for v in P[f[1]]]));i=f[2]
            elif f:i=f[2]
            else:i+=1
        if best:out.append(dict(karte=os.path.basename(os.path.dirname(p)),route=r['name'],w=r.get('wichtig'),z=best))
json.dump(out,open('/home/claude/werk/zacken.json','w'),ensure_ascii=False)
from collections import Counter
print(nk,'Karten',nr,'Routen',len(out),'Routen mit Zacken',sum(len(o['z']) for o in out),'Zacken',len({o['karte'] for o in out}),'Karten',Counter(o['w'] for o in out))
print([o for o in out if 'spitzkoppe' in o['karte']])
for k,n in Counter(o['karte'] for o in out).most_common(25):print(n,k)
for t in ('eiger','matterhorn','mont_blanc','yosemite','everest','k2','baltoro','patagon','fitz','dolomit','nanga'):
    print(t,sum(t in o['karte'] for o in out),[(o['route'][:30],o['z'][0][0]) for o in out if t in o['karte']][:5])
