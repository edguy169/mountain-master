# Setzt Ergebnisse: Zeilen "K531-541|ja|ja|-|Nachweis"
import sys,re
p='/home/claude/mountain-master/spiel/redprotoK2/stand.tsv'
L=open(p).read().split('\n'); d={l.split('\t')[0]:i for i,l in enumerate(L) if l.startswith('K')}
for z in sys.stdin.read().split('\n'):
    if not z.strip(): continue
    n,a,b,f,w=z.split('|',4)
    for part in n.split(','):
        m=re.match(r'K?(\d+)(?:-(\d+))?$',part)
        for i in range(int(m[1]),int(m[2] or m[1])+1):
            k=f'K{i}'; L[d[k]]='\t'.join([k,a,b,f,w])
open(p,'w').write('\n'.join(L))
print('offen:',sum(1 for l in L[1:] if l.startswith('K') and not l.split('\t')[1]))
