# Aufruf im Ordner liste2: python3 einordnen.py   (liest ../zaehler/stellen.tsv und die vier Zählungen)
import collections
st=[l.rstrip('\n').split('\t') for l in open('../zaehler/stellen.tsv')]
z=collections.Counter()
for f in ['bz_knopf','bz_exp','bz_ab','bz_sz']:
    for l in open(f+'.tsv'):
        p=l.rstrip('\n').split('\t')
        if p[0]=='Z': z[int(p[1])]+=int(p[2])
kar=('Karriere','Kinder','Kindheit','KarteiFern','SpielkernFern','KoerperForm')
aus=[]
for i,(sorte,feld,wo) in enumerate(st):
    meth=wo.split(' ')[1]
    if any(k in wo for k in kar): e,g='nicht im Auftrag','Karriere oder Kindheit'
    elif meth=='Expedition.Bringe' and z[i]: e,g='Fund F11','Essen und Flaschen aus liegen gebliebener Last werden zu Baumaterial'
    elif meth=='Expedition.Waehle' and z[i]: e,g='Fund F10','Vorräte des gestrichenen Lagers sind weg'
    elif z[i]: e,g='stimmt',f'{z[i]}-mal durchlaufen, Bestand je Methode nachgezählt'
    elif meth.startswith('Marsch.'): e,g='Verdacht','Anmarsch wird im Spiel nie gestartet (F13)'
    elif '[ctor]' in wo: e,g='stimmt','Anlegen der Expedition, läuft in jedem Expeditionsspiel'
    elif meth.startswith(('Vorraete.','Lagerbuch.')): e,g='Verdacht','Vorräte im Tourenlager werden im Spiel nie abgelegt'
    elif meth.split('.')[1].startswith('Lade') : e,g='stimmt','Laden aus dem Spielstand, über Liste 1 geprüft'
    else: e,g='Verdacht','in 1.967 Spielen nie erreicht'
    aus.append((i,sorte,feld,wo,str(z[i]),e,g))
with open('stellen_ergebnis.tsv','w') as o:
    o.write('nr\tsorte\tfeld\two\tdurchlaeufe\tergebnis\tgrund\n')
    for a in aus: o.write('\t'.join(map(str,a))+'\n')
c=collections.Counter(a[5] for a in aus); print(len(aus), c)
print(collections.Counter(a[6] for a in aus if a[5]=='Verdacht'))
s=collections.defaultdict(collections.Counter)
for a in aus:
    if a[5]!='nicht im Auftrag': s[a[1]][a[5].split()[0]]+=1
for k,v in s.items(): print(k,dict(v))
