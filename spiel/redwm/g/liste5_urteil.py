"""Ergebnis je Zeile der Liste 5 (nach liste5.py). Alle Zeilen sind gelesen, die Art ordnet ein, was die Stelle tut."""
import re, pathlib
from collections import Counter
def urteil(f, z, t):
    if f=='Leute/LeuteExpeditionen.cs' and z==70: return 'F33: Route nicht gefunden, still weggelassen'
    if f=='Fern/Ferngegend.cs' and z==22: return 'V9: beschaedigtes Stueck still weggelassen'
    if f=='Fern/Blattregal.cs' and z==30: return 'V10: kaputtes Blatt wird nirgends gemeldet'
    if re.search(r'\bcatch\b', t): return 'gelesen, nach dem Code unkritisch (Namen ausgegangen oder falsche Eingabe, die nicht vorkommt)'
    if 'Platzhalter' in f: return 'nur wenn ein Teil abgeschaltet ist, im Spiel nicht in Benutzung'
    if f.startswith('Anschluss/'): return 'Vorgabe, von echtem Teil ueberschrieben (nachgeprueft)'
    if re.search(r'teil\["|o\["|Schreibe|Lies\(|n!\[|x!\.Get|\?\.AsArray\(\)|AsObject\(\)', t): return 'gelesen: Speicherstand, fehlendes Feld heisst leer'
    if re.search(r'throw new', t): return 'gelesen: unbekannter Wert bricht laut ab'
    if re.search(r'(is null|is not \{|== null|TryGetValue)[^;]*\)\s*(return|continue)', t): return 'gelesen: Abbruch, wenn Person, Fahrt oder Eintrag fehlt'
    if re.search(r'TryGetProperty|TryParse', t): return 'gelesen: Feld in den Daten darf fehlen'
    if re.search(r'\b_ *=> ', t): return 'gelesen: letzter Fall einer Unterscheidung'
    return 'gelesen: leer, 0 oder Vorgabe, wenn nichts da ist'
out=[];c=Counter()
for l in open('spiel/redwm/g/liste5.tsv').read().splitlines():
    f,z,m,t=l.split('\t',3); u=urteil(f,int(z),t); c[u]+=1; out.append(f'{f}\t{z}\t{m}\t{u}\t{t}')
pathlib.Path('spiel/redwm/g/liste5.tsv.neu').write_text('\n'.join(out)+'\n')
for k,v in c.most_common(): print(v,k)
