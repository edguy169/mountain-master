import json,glob,os,math,collections
S={}
for p in glob.glob('/home/claude/mountain-master-maps/massiv_*/routen.json')+glob.glob('/home/claude/mountain-master/massive/massiv_*/routen.json'):
    S[os.path.basename(os.path.dirname(p))]=p
ges=lin=senk=0;A=collections.Counter();Y=[];wich=[]
for k,p in sorted(S.items()):
    R=json.load(open(p,encoding='utf-8-sig'));R=R['routen'] if isinstance(R,dict) and 'routen' in R else R
    for r in R:
        w=r.get('linie_wand')
        if not w or len(w)<6: continue
        w=[q for q in w if q and q[0] is not None]
        if len(w)<6: continue
        h=max(q[1] for q in w)-min(q[1] for q in w)
        if h<200: continue
        ges+=1;(u0,z0),(u1,z1)=w[0][:2],w[-1][:2];L=math.hypot(u1-u0,z1-z0) or 1
        d=max(abs((q[0]-u0)*(z1-z0)-(q[1]-z0)*(u1-u0))/L for q in w)
        if d<.02*L:
            lin+=1;A[k]+=1
            if r.get('wichtig')=='A': wich.append((k,r['name'],round(h),round(d)))
        if k.endswith('09_yosemite'): Y.append((r['name'],round(h),round(d),r.get('wichtig')))
print('Wandrouten ab 200 m',ges,'gerade (unter 2 % Abweichung)',lin); print(A.most_common(25)); print('wichtig A',len(wich)); print(wich[:70]); print(sorted(Y,key=lambda x:x[2]))
