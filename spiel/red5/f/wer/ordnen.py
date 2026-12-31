import csv,glob,collections
L=list(csv.DictReader(open('stellen.tsv',encoding='utf-8'),delimiter='\t',quoting=csv.QUOTE_NONE))
M=collections.defaultdict(lambda:[0,0,0,0])
for f in glob.glob('w_*.tsv')+glob.glob('y_*.tsv'):
    for z in open(f):
        i,*w=map(int,z.split()); M[i]=[a+b for a,b in zip(M[i],w)]
for x in L:
    a,leer,tot,fort=M[int(x['nr'])]; x.update(aufrufe=a,leer=leer,tot=tot,fort=fort)
    if x['messung']=='ohne': x['klasse']='nicht messbar'
    elif a==0: x['klasse']='nie ausgeführt'
    elif tot or fort: x['klasse']='gefiltert, mit Toten/Fernen erreicht' if x['filter']!='ohne Filter' else 'LESEN'
    elif leer: x['klasse']='nur leer erreicht'
    else: x['klasse']='nie mit Toten, Fernen, Leeren'
