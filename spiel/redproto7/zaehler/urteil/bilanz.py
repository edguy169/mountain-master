import collections
M=collections.Counter(); S=collections.defaultdict(set)
import glob
for f in [f'/tmp/b/{a}.tsv' for a in ['abenteuer','expedition','knopf2','knopf','szenen']]+glob.glob('/tmp/b3/*.tsv')+glob.glob('/tmp/b4/*.tsv'):
    for l in open(f):
        p=l.rstrip('\n').split('\t')
        if p[0]=='M': M[p[1].split(':',1)[1]]+=int(p[2])
        if p[0]=='S': S[p[1].split(':',1)[1]].add(p[2])
rows=[l.rstrip('\n').split('\t') for l in open('/home/claude/mountain-master/spiel/redproto7/zaehler/stellen.tsv',encoding='utf-8') if l.strip()]
aus=[]; C=collections.Counter(); fehlt=collections.Counter()
for r in rows:
    sorte,feld,ort=r[:3]; m=ort.split(' ',1)[1].strip() if ' ' in ort else ort
    m=m.split(' ')[0]
    n=M.get(m,0)
    if n==0: erg,gr='offen','in keinem Testspiel ausgeführt'; fehlt[ort]+=1
    elif m=='Bergtour.GehHin' and sorte=='Medizin': erg,gr='Fund','Fund 1'
    else: erg,gr='stimmt',f'{n} mal ausgeführt; '+('Änderungen dieser Funktion: '+', '.join(sorted(S[m])) if m in S else 'je Sorte vorher gleich nachher')
    if erg=='stimmt' and m=='Kinderregie.Danach' and sorte=='Essen': gr+='; Mentor füllt in der Kindheit auf mindestens eine Ration auf, Absicht'
    C[erg]+=1; aus.append((sorte,feld,ort,erg,gr))
HAND=['Expedition.ctor','Expedition.Gipfelhoehe','Expedition.SetzeReserve','Expedition.Nachfuellen','Expedition.Verliere','Expedition.GehHeim','Sauerstoff.LeereWeg','Spielwerte.GibWeiter','Marsch.ctor','Expeditionskarte.Platzgefahr','Expeditionskarte.Zeltfelder','Bergtour.NimmMit','Berggruppe.Zelt']
RUF={'Lager/Lager.cs:171':('Lagerbuch.LegeAb',528),'Lager/Lager.cs:185':('Lagerbuch.Iss',366),'Lager/Lager.cs:220':('Lagerbuch.Verliere',108),'Leiten/ExpeditionWeg.cs:97':('Expedition.Leere',408655),'Leiten/ExpeditionMorgen.cs:172':('Expedition.Waehle',141),'Leiten/ExpeditionTag.cs:153':('Expedition.Gang',40097),'Koerper/Koerperregeln.cs:251':('Koerperregeln.Atme',188312),'Seiten/Spiel/SpielkernTour.cs:70':('Spielkern.StelleGruppe',789)}
for i,(so,fe,ort,erg,gr) in enumerate(aus):
    if erg!='offen': continue
    wo=ort.split(' ')[0]; fn=ort.split(' ')[1]
    if fn in HAND: aus[i]=(so,fe,ort,'stimmt','von Hand nachgestellt und nachgezählt (spiel/redproto7/ergebnisse/konstrukt.txt)')
    elif wo in RUF: aus[i]=(so,fe,ort,'stimmt',f'Aufruf in {RUF[wo][0]}, {RUF[wo][1]} mal gelaufen; Verschieben zwischen Körper und Lager bzw. Verbrauch')
C=collections.Counter(r[3] for r in aus); print(C)
for r in aus:
    if r[3]=='offen': print(r)
open('/tmp/erg/bilanz.tsv','w').write('Sorte\tFeld\tStelle\tErgebnis\tGrund\n'+''.join('\t'.join(r)+'\n' for r in aus))
print(C); print(len(fehlt))
for k,v in fehlt.items(): print(' ',k,v)
