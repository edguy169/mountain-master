import sys,glob,collections,re
exec(open('ordnen.py').read())
W=collections.defaultdict(list)
for f in sorted(glob.glob('x_*.weg')):
    nat='_n.' in f
    for z in open(f):
        i,was,w=z.rstrip('\n').split('\t'); W[(int(i),was)].append((nat,w))
def zeig(stellen,was='tot'):
    for s in stellen:
        for x in L:
            if x['stelle']==s:
                e=W.get((int(x['nr']),was),[])
                if not e: continue
                nat=[w for n,w in e if n]; w=(nat or [w for n,w in e])[0]
                print(s,x['quelle'][:25],x['wie'],'natürlich' if nat else 'NUR erzwungen','|',' < '.join(p.split(':',1)[0]+':'+p.split(':',1)[1] for p in w.split(' < ')[:6]));break
zeig(sys.argv[1].split(), sys.argv[2] if len(sys.argv)>2 else 'tot')
