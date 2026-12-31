"""Liste 5: je Auffangstelle eine Zeile mit Ergebnis. Aufruf im Projektordner: python3 spiel/red5/g/liste5_stellen.py"""
import subprocess
zeilen = subprocess.run(['python3', 'spiel/red5/g/fehlerstellen.py'], capture_output=True, text=True).stdout.strip().split('\n')
u = {}
def g(nr, erg, wer): 
    for n in nr: u[n] = (erg, wer)
g(range(1, 9), 'Verdacht', 'nicht ausgelöst, das Windows-Fenster läuft hier nicht, nur gelesen')
g([9, 12, 31, 32, 34, 35, 36, 37, 38, 39, 40, 48, 49, 50, 55, 56, 58, 60, 61, 64], 'stimmt', 'Spielstand: Meldung beim Laden')
g([10, 11, 62, 63], 'stimmt', 'Textdatei gesperrt oder kaputt: Meldung oder Protokoll (liste5_gezielt.tsv, liste5_daten.tsv)')
g(range(18, 22), 'stimmt', 'Datendatei: Meldung beim Start')
g([22, 23, 24, 25, 26, 27], 'stimmt', 'Kartendatei: Meldung beim Betreten (liste5_gezielt.tsv)')
g([13, 17, 28, 29], 'stimmt', 'Protokoll erfährt es')
g([15, 16], 'stimmt', 'Browser legt auf, nichts geht verloren')
g([41, 42], 'stimmt', 'Kopfbilder still neu gezeichnet, nichts geht verloren')
g([43], 'stimmt', 'Ersatzname aus dem Ordner, das kaputte Verzeichnis meldet der Start')
g([44], 'stimmt', 'reicht den Fehler weiter')
g([47, 51, 52, 54, 57], 'stimmt', 'Meldung spielstand.*')
g([53], 'stimmt', 'nimmt vorsichtig endgültigen Tod an')
g([59], 'stimmt', 'Stand steht als unlesbar in der Liste')
g([14], 'Fund F31', 'nur Protokoll, der Spieler sieht nichts')
g([30], 'Fund F36', 'niemand erfährt es')
g([45], 'Fund F32', 'niemand erfährt es')
g([33], 'Verdacht', 'V14')
g([46], 'Verdacht', 'V15')
g([65, 66], 'stimmt', 'Satz auf der Seite (liste5_js.tsv)')
g([67, 68, 69], 'stimmt', 'Protokoll erfährt es (liste5_js.tsv)')
with open('spiel/red5/g/liste5_stellen.tsv', 'w') as w:
    for z in zeilen:
        nr, ort, code = z.split('\t', 2); e = u[int(nr)]
        w.write(f'{nr}\t{ort}\t{e[0]}\t{e[1]}\t{code[:200]}\n')
import collections
print(len(zeilen), collections.Counter(v[0].split()[0] for v in u.values()))
