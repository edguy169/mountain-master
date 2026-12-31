import sys,collections,re
exec(open('ordnen.py').read())
S=collections.OrderedDict(); KL=sys.argv[3] if len(sys.argv)>3 else 'LESEN'; NUR=open('lesen_neu.txt').read().split() if len(sys.argv)>4 else None
for x in L:
    if x['klasse']==KL: S.setdefault(x['stelle'],[]).append(x)
keys=sorted(S,key=lambda k:(k.split(':')[0],int(k.split(':')[1])))
if NUR: keys=[k for k in keys if k in NUR]
a,b=int(sys.argv[1]),int(sys.argv[2])
for n,k in enumerate(keys[a:b],a):
    f,z=k.split(':'); z=int(z); line=open('../../../kern/'+f,encoding='utf-8-sig').read().split('\n')[z-1].strip()
    xs=S[k]; info=' ; '.join(sorted({f"{x['quelle'][:30]}.{x['wie']} t{x['tot']}/f{x['fort']}/{x['aufrufe']}" for x in xs}))
    p=line.find(xs[0]['quelle'].split('(')[0][:20]); p=max(p,0)
    sn=line if len(line)<=260 else ('…' if p>90 else '')+line[max(0,p-90):p+200]
    print(f"[{n}] {f}:{z} {xs[0]['in'].split('.',1)[1]} | {info}\n    {sn}")
print(len(keys),'Zeilen')
