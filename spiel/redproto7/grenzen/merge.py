import glob,collections,re,subprocess
rows=[l.rstrip('\n').split('\t') for l in open('/tmp/vergleiche.tsv')]
ids=[l.rstrip('\n').split('\t') for l in open('/home/claude/mess/repo/ids.tsv')]
M=collections.defaultdict(lambda:[0,0,0,None,set()])
for f in glob.glob('/home/claude/mess/v/*.tsv'):
    art=f.split('/')[-1][:-4]
    for l in open(f):
        p=l.rstrip('\n').split('\t')
        if len(p)<4: continue
        m=M[int(p[0])]
        for k in range(3): m[k]+=int(p[k+1])
        if len(p)>4 and p[4]:
            d=float(p[4]); m[3]=d if m[3] is None else min(m[3],d)
        m[4].add(art)
d=subprocess.run("cd /home/claude/mountain-master && git diff -U0 d1933a3f 6bfa6a1 -- spiel/kern",shell=True,capture_output=True,text=True).stdout
neu=collections.defaultdict(set); f=None
for l in d.split('\n'):
    if l.startswith('+++ '): f=l[6:].replace('spiel/kern/','')
    x=re.match(r'@@ -\S+ \+(\d+)(?:,(\d+))? @@',l)
    if x and f:
        a=int(x[1]); n=int(x[2] or 1); neu[f].update(range(a,a+n))
K={'Leben':r'Tot|Tod\b|\bTod|Lebt|Lebende|[Ss]tirb|[Ss]terb|Starb|[Ll]awine|Absturz|[Ss]turz|Verletz|Leiden|Erfrier|Rettung|Retten|Bergung|Hilflos|Notfall|\.Not\b|Verschuett|Verschütt|Unterkuehl|Waerme|Wärme|Kaelte|Kälte|Gesund|Oedem|Höhenkrank|Hoehenkrank|Vermisst|Energie|Erschoepf|Erschöpf|Schwere\b|Gehen\.Kann|Koerper',
 'Essen':r'Ration|Essen|Vorrat|Verpfleg|Hunger|Durst|Wasser|Kalorie|Brennstoff|Proviant',
 'Sauerstoff':r'Flasche|Sauerstoff|\bO2\b',
 'Zeiten':r'Uhr|Stunde|\bTag|Tag(e|en|Nr|es|Fertig)\b|Datum|Dauer|Zeit|Frist|Jetzt|Woche|Monat|Jahr|Seit|Nacht|Naechte|Nächte|Morgen|Abend|DateOnly|DateTime|\.Hour|\.Month|\.Year|TotalHours|Alter\b',
 'Verbote':r'[Dd]arf|[Dd]uerf|[Vv]erbot|[Ss]perr|[Ee]rlaubt|Genehm|Kann[A-Z]|\bKann\.|Moeglich|Möglich|Pflicht|Gesperrt'}
def gebiet(r):
    file,line=r[0].rsplit(':',1); line=int(line)
    text=' '.join(r[1:])
    g=[k for k,p in K.items() if re.search(p,text)]
    if file.startswith(('Notfall/','Gefahren/','Koerper/')) and 'Leben' not in g: g.append('Leben')
    n=line in neu.get(file,())
    return g,n
