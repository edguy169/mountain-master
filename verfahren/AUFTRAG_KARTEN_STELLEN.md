# Auftrag KARTEN-S, Bänder, Eisabbrüche und berühmte Stellen (31.12.2026, freigegeben, Chat G1)

Anlass: Am K2 fehlt der Eisabbruch über dem Flaschenhals, begehbare Bänder gibt es als Eigenschaft nicht, und berühmte Stellen stehen höchstens als Name an der Route. Vorher lesen: `verfahren/programm/ANLEITUNG.md`, `spiel/BERICHT_EICHEN_J.md` (Breite, Engstellen), in `spiel/MERKLISTE_NAECHSTE_VERSION.md` die beiden Punkte „Berühmte Stellen“ und „Bänder“.

1. **Liste aller berühmten Stellen** aller Routen, `verfahren/BERUEHMTE_STELLEN.md`: Berg, Route, Name, Höhe, was sie ist, was sie für die Route bedeutet, Stand (fehlt, nur Name, fertig). Aus Routen, Recherche und Wissen, unsichere Lagen kennzeichnen.
2. **Eigenschaft Band.** Felder bekommen die Angabe, ob man darauf stehen und entlanglaufen kann, auf allen Wänden, aus dem Gelände und aus den Routen. Sie ist etwas anderes als Griffe. Ein schmales Band unter der Feldgröße wird als Markierung am Feld eingetragen. Alte Karten ohne die Angabe müssen weiter laden (`spiel/kern/Daten/Massiv.cs`).
3. **Berühmte Stellen als Markierung mit Namen** auf dem richtigen Feld. Die Eigenschaften dort müssen stimmen, auch Lagerplatz, Schwierigkeit und Gefahr.
4. **Bekannte Eisabbrüche** je Karte in der Konfig angeben können, wenn das Programm sie nicht selbst findet.
5. **Drei Probekarten neu bauen:** K2, Annapurna, Yosemite, mit 2 bis 4 und den breiteren Lawinen und Eisschlägen aus EICHEN-J. Am K2 muss das Eis über dem Flaschenhals hängen und auf die Route fallen können. An der Half Dome muss die Thank God Ledge ein begehbares Band sein.
6. **Bericht** `verfahren/berichte/KARTEN_STELLEN.md`: vorher und nachher mit Bildern, Größe der Karten, Bauzeit je Karte und Hochrechnung für alle übrigen, welche davon Schlüssel oder Rohdaten brauchen. Die übrigen Karten **nicht** bauen, das gibt der Auftraggeber frei.

Etappenblätter der drei Karten neu schreiben (`spiel/WM_ANFRAGEN.md`, Zeile 15). Der NASA-Schlüssel liegt nur in `~/.nasa.hdr`, nie ins Projekt. Fehlt er im Chat, mit allem weitermachen, was ohne geht (1 bis 4, Yosemite), und es als Erstes melden.
Geschätzte Werte (zum Beispiel ab welcher Breite ein Band begehbar ist) in den Bericht und nach `spiel/ZAHLEN_OFFEN.md`.
