exec(open('/home/claude/mountain-master/spiel/redproto7/grenzen/merge.py').read())
assert all(ids[i][1]==rows[i][0] and ids[i][0]==str(i) for i in range(len(ids)))
WAHR={'<':{0},'<=':{0,1},'>':{2},'>=':{1,2},'==':{1},'!=':{0,2}}
C=collections.Counter(); N=collections.Counter(); out=[]; ein=[]
for i,r in enumerate(rows):
    g,n=gebiet(r); st=ids[i][2]; m=M.get(i)
    op=r[2].split()[-1]
    drin=bool(g) or n
    if not drin: erg,gr='nicht geprüft, gestrichen','weder Leben, Essen, Sauerstoff, Zeiten, Verbote noch neu'
    elif st!='gemessen': erg,gr='offen','mit dem Zähler nicht messbar ('+st+')'
    elif not m or sum(m[:3])==0: erg,gr='offen','in keinem Lauf erreicht'
    else:
        seiten={k for k in range(3) if m[k]}
        if op not in WAHR: erg,gr='offen','Vergleichsart '+op
        else:
            wahr=bool(seiten&WAHR[op]); falsch=bool(seiten-WAHR[op])
            if wahr and falsch:
                if len(seiten)==3: erg,gr='stimmt','darunter, genau darauf und darüber erreicht, mal ja mal nein'
                elif 1 in seiten: erg,gr='stimmt','genau darauf und eine Seite erreicht, mal ja mal nein'
                else: erg,gr='stimmt','beide Seiten erreicht, genau darauf nie'
            else:
                erg,gr='offen','in allen Läufen immer '+('ja' if wahr else 'nein')
                ein.append((i,r,g,n,m,wahr,op))
    if erg=='offen' and r[0] in ('Bewegung/UnterwegsWurf.cs:290','Bewegung/UnterwegsWurf.cs:291','Bewegung/UnterwegsWurf.cs:293'): gr='Regel ist absichtlich abgeschaltet (daten/bewegung.json, kleine_fehler je_100_m = 0)'
    C[(erg,gr if erg!='nicht geprüft, gestrichen' else '')]+=1
    if drin: N[(erg,'neu' if n else 'alt')]+=1
    out.append([str(i),r[0],r[1],r[2],r[3],','.join(g)+(' neu' if n else ''),*(map(str,m[:3]) if m else ('0','0','0')),erg,gr])
open('/home/claude/mountain-master/spiel/redproto7/ergebnisse/listen/grenzen.tsv','w').write('nr\tstelle\tin\tvergleich\tausdruck\tgebiet\tdarunter\tgenau\tdarüber\tergebnis\tgrund\n'+''.join('\t'.join(x)+'\n' for x in out))
for k,v in sorted(C.items()): print(v,k)
print(N); print(len(ein),'einseitig')
import pickle; pickle.dump(ein,open('/tmp/g/ein.pkl','wb'))
