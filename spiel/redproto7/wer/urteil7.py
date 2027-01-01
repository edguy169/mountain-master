"""Liste 4: jede Stelle mit einer Liste bekommt ein Ergebnis. Eingaben: /tmp/w/stellen.tsv und die Zählungen /tmp/w/w_*.tsv."""
import csv,glob,collections,os,sys
L=list(csv.DictReader(open('/tmp/w/stellen.tsv',encoding='utf-8'),delimiter='\t',quoting=csv.QUOTE_NONE))
M=collections.defaultdict(lambda:[0,0,0,0])
for f in glob.glob('/tmp/w/w_*.tsv'):
    for z in open(f):
        q=z.split()
        if len(q)!=5: continue
        i,*w=map(int,q); M[i]=[a+b for a,b in zip(M[i],w)]
VERDACHT={'Entscheiden/BergtourEntscheiden.cs:416':'zählt auch die Seile von Toten',
 'Entscheiden/BergtourTempo.cs:70':'Tote zählen mit, wenn es um Funk und Wetterbericht geht',
 'Notfall/BergtourSuche.cs:93':'bei der Suche zählen Vorräte und Biwaksack eines Toten mit'}
def urteil(x,a,leer,tot,fort):
    s=x['stelle']
    if x['messung']=='ohne': return 'offen','mit dem Zähler nicht messbar'
    if a==0: return 'offen','in keinem Lauf erreicht'
    if tot and (s.startswith('Bewegung/') or s.startswith('Entscheiden/Vorausschau') or s in('Entscheiden/Bergtour.cs:99','Entscheiden/Bergtour.cs:106','Entscheiden/Bergtour.cs:108')) and x['filter']=='ohne Filter':
        return 'Fund','Fund 5, bekommt den Toten über die Zeitplanung'
    if s in VERDACHT and (tot or fort): return 'Verdacht',VERDACHT[s]
    if tot or fort:
        return 'stimmt',('mit Toten oder Entfernten gelaufen, Filter greift' if x['filter']!='ohne Filter' else 'mit Toten oder Entfernten gelaufen, Zeile von Hand angesehen')
    if x['filter']=='Quelle schon gefiltert': return 'offen','nur gelesen: Quelle siebt vorher, im Lauf kam nie ein Toter an'
    return 'offen',('gelaufen, auch leer, aber nie mit Toten oder Entfernten' if leer else 'gelaufen, aber nie mit Toten, Entfernten oder Leeren')
C=collections.Counter();G=collections.Counter();OHNE=[]
with open('redproto7/ergebnisse/listen/wer.tsv','w') as o:
    o.write('nr\tstelle\tin\tsorte\tquelle\twie\tfilter\taufrufe\tleer\ttot\tfort\tergebnis\tgrund\ttext\n')
    for x in L:
        a,leer,tot,fort=M[int(x['nr'])];u,g=urteil(x,a,leer,tot,fort);C[u]+=1;G[(u,g)]+=1
        if u=='stimmt' and x['filter']=='ohne Filter': OHNE.append(x['stelle'])
        o.write('\t'.join(map(str,[x['nr'],x['stelle'],x['in'],x['sorte'],x['quelle'],x['wie'],x['filter'],a,leer,tot,fort,u,g,x['text']]))+'\n')
print(len(L),dict(C))
for k,v in sorted(G.items()): print(v,k)
open('/tmp/erg/wer_gesehen.txt','w').write('\n'.join(sorted(set(OHNE))))
