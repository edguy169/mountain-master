# Aufruf im Ordner liste3: python3 ergebnis.py  -> ergebnis.tsv
exec(open('ordnen.py').read())
import collections
ANZEIGE=('Seiten','Szenen','Texte','Daten','Spielstand')
HILFE=('Bergtexte.cs','Bruecke.cs','Texte.cs','Zufall.cs','Tempo.cs')
C=collections.Counter(); out=open('ergebnis.tsv','w')
out.write('nr\tstelle\tvergleich\tdarunter\tgenau\tdarueber\tergebnis\tgrund\n')
for i in range(n):
    f=V[i][0]; o=f.split('/')[0].split(':')[0]; datei=f.split(':')[0]; zeile=int(f.split(':')[1]); k=K[i]
    anz= o in ANZEIGE or f.split(':')[0] in HILFE
    if k=='Schleife': e,g='keine Regel','Zählschleife'
    elif datei=='Leiten/Leiterregeln.cs' and zeile==192 and 'neuschnee' in V[i][3]: e,g='Fund','F14: Neuschnee wird beim Aufruf nie mitgegeben'
    elif datei=='Leiten/Marsch.cs' and k=='nie erreicht': e,g='Fund','F13: Anmarsch wird von keiner Seite gestartet'
    elif anz: e,g='Verdacht','Anzeige, Texte oder Einlesen, nicht einzeln geprüft'
    elif k=='Grenze getroffen': e,g='stimmt','im Lauf genau auf der Grenze und mit beiden Ergebnissen, Zeile gelesen'
    elif k=='Grenze nie getroffen': e,g='Verdacht','beide Ergebnisse gesehen, aber nie genau auf der Grenze'
    elif k=='immer gleich': e,g='Verdacht','in allen Läufen immer dasselbe Ergebnis'
    elif k=='nie erreicht': e,g='Verdacht','in den Läufen nie ausgeführt'
    else: e,g='Verdacht','nicht messbar (Muster oder feste Werte), nur gelesen'
    C[(e,g)]+=1
    out.write(f"{i}\t{f}\t{V[i][3]}\t{kl[i]}\t{gl[i]}\t{gr[i]}\t{e}\t{g}\n")
for x,c in sorted(C.items()): print(c,x)
print(n, sum(C.values()))
