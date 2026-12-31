# Zaehler aller Laeufe zusammenzaehlen. Aufruf: python3 -I zaehler_auswerten.py <liste.tsv> <zaehler.tsv> ...
# N = so oft griff der Ersatz/Fang, D = so oft kam das Spiel an der Stelle vorbei.
import sys,collections
L={}
for z in open(sys.argv[1],encoding='utf-8'):
    t=z.rstrip('\n').split('\t')
    if t[0].isdigit(): L[int(t[0])]=t[1:]
N=collections.Counter(); D=collections.Counter()
for f in sys.argv[2:]:
    for z in open(f):
        i,n,d=z.split('\t'); N[int(i)]+=int(n); D[int(i)]+=int(d)
print('Nr\tArt\tDatei\tZeile\tgriff\tvorbei\tausgelassen\tText')
for i in sorted(L):
    a=L[i]; print(f'{i}\t{a[0]}\t{a[1]}\t{a[2]}\t{N[i]}\t{D[i]}\t{a[4] if len(a)>4 else ""}\t{a[3]}')
