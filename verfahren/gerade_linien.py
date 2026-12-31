import json,glob,os,math,collections
S={}
for p in glob.glob('/home/claude/mountain-master-maps/massiv_*/routen.json')+glob.glob('/home/claude/mountain-master/massive/massiv_*/routen.json'):
    S[os.path.basename(os.path.dirname(p))]=p
ges=lin=0;A=collections.Counter();Y=[];wich=[]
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
            wich.append((k,r.get('id'),r['name'],r.get('wichtig') or '',round(h),round(d)))
z=os.path.join(os.path.dirname(os.path.abspath(__file__)),'GERADE_LINIEN.md')
wich.sort(key=lambda x:(x[3]!='A',x[0]!='massiv_09_yosemite',x[0],x[2]))
with open(z,'w',encoding='utf-8') as f:
    f.write(f"# Wandrouten, die fast schnurgerade sind\n\nGeschrieben von `verfahren/gerade_linien.py`. {lin} von {ges} Wandrouten ab 200 m weichen weniger als 2 % ihrer Länge zur Seite ab, {sum(x[3]=='A' for x in wich)} davon sind wichtig (A).\n\n| Karte | Kennung | Route | Wichtig | Höhe m | Abweichung m |\n|---|---|---|---|---|---|\n")
    f.writelines('| '+' | '.join(str(y) for y in x)+' |\n' for x in wich)
print(ges,lin)
