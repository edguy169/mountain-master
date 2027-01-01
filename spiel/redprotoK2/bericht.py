# Baut BERICHT_REDPROTO_K2.md aus funde.tsv und stand.tsv
import csv,os,collections
h=os.path.dirname(os.path.abspath(__file__))
F=[z.split('\t') for z in open(h+'/funde.tsv').read().rstrip('\n').split('\n')]
S=[z.split('\t') for z in open(h+'/stand.tsv').read().rstrip('\n').split('\n')][1:]
offen=sum(1 for z in S if len(z)<2 or not z[1]); gepr=len(S)-offen
nichtbar=sum(1 for z in S if len(z)>2 and z[1]=='-')
s=sorted(F,key=lambda f:{'A':0,'B':1,'C':2}[f[1]])
n=collections.Counter(f[1] for f in F)
kopf=open(h+'/kopf.md').read()
out=[kopf.rstrip(),'',f'**Stand:** {gepr} von {len(S)} Zeilen geprüft, {offen} offen. Davon sind {nichtbar} nicht über das Spiel prüfbar (Karriere, Geld, Zielzahlen, Technik). Funde: {n["A"]} schwer (A), {n["B"]} mittel (B), {n["C"]} klein (C).','',
 '## Funde','','| Nr | Schwere | Regel | Was fehlt | Was der Spieler merkt | Nachweis | Vorschlag |','| --- | --- | --- | --- | --- | --- | --- |']
out+=['| '+' | '.join(f)+' |' for f in s]
out+=['','## Alle Zeilen','','Rechnet und Spieler: ja, halb, nein, Strich heißt nicht prüfbar, leer heißt noch offen.','','| Nr | Rechnet | Spieler | Fund | Nachweis |','| --- | --- | --- | --- | --- |']
out+=['| '+' | '.join((z+['','','',''])[:5])+' |' for z in S]
open(h+'/../BERICHT_REDPROTO_K2.md','w').write('\n'.join(out)+'\n')
print(gepr,offen,n)
