import csv,sys,collections
r=list(csv.reader(open('spiel/redwm/f/liste3/ergebnis.tsv'),delimiter='\t'))
off=[x for x in r[1:] if x[0]=='nicht geprüft' and x[1] in ('Geld','Tor')]
by=collections.defaultdict(list)
for x in off: by[x[2]].append(x)
if len(sys.argv)>1:
    for f in sys.argv[1:]:
        src=open('spiel/kern/Karriere/'+f).read().split('\n')
        for x in by[f]:
            print(f'--- {f}:{x[3]} [{x[1]}] {x[4]}'); print(x[6][:int(__import__("os").environ.get("N","800"))])
else:
    print(len(off), collections.Counter(x[1] for x in off)); print(sorted(((len(v),k) for k,v in by.items()),reverse=True))
