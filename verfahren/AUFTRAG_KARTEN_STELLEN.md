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

# KARTEN-S 2, Nacharbeit und alle Karten nachtragen (31.12.2026, Chat G1)

Abnahme durch den Betreuer an den Karten selbst: Bänder, Markierungen, Eisbalkon und Neubau ohne Schlüssel sind in Ordnung. Fragen 1 und 2 des Berichts: Weg A für alle, Weg B erst nach dem Eichen, C nur bei Bedarf. Frage 3 (10 Hektar) bleibt als Startwert, geeicht wird am K2.

## Teil 1, Nacharbeit an K2 und Annapurna

1. **Eis am Abruzzi-Sporn an der falschen Stelle.** Summe der Treffer je Monat auf den Routenfeldern: 5.400 bis 7.100 m früher 0,31, jetzt 0,91, davon 0,40 zwischen 6.700 und 7.100 m (früher 0,07). Flaschenhals und Quergang (8.100 bis 8.450 m) 0,20. Der Sporn ist eine Rippe, Eis fällt dort links und rechts vorbei, die Hauptgefahr ist oben. Ursache suchen (breite Bahn läuft über die Rippe, falscher Abbruch, oder Weg liegt neben der Rippe) und an der Ursache beheben. Kein Wert von Hand. Dasselbe für die Lawinen: Stufe 2 und mehr auf 81 von 125 Feldern der Route, früher 43 von 146.
2. **Steinschlag auf den Wegen von 1938, 1939 und 1953.** Zwischen 5.400 und 5.900 m Summe 10,75 je Monat, größter Wert 2,22 auf einem Feld. Auf dem normalen Weg daneben ist der größte Wert 0,10. Die Linien laufen seit dem Neubau durch eine Steinrinne. Linie berichtigen.
3. **Lagerplätze ohne Lagerplatz.** Als „fertig“ markiert, das Feld hat aber Güte 0: am K2 Negrotto-Sattel, Schulter am Südgrat, Schneeband am Turm, Fantasy Island, an der Annapurna Roc Noir. Güte eintragen. Eine Prüfung dafür ins Programm, damit es bei den übrigen Karten auffällt.
4. Danach beide Prüfungen für die Karten und die Etappenblätter neu. Vorher und nachher als Tabelle in den Bericht, je Route und Höhe.

Die Ursache aus Punkt 1 gilt auch für Weg B später, deshalb gleich im gemeinsamen Programm beheben.

## Teil 2, Weg A für die übrigen 317 Karten

- Nur nachtragen: Bänder, berühmte Stellen mit Namen, Güte der Lager auf den zehn betroffenen Karten. Felder, Feldnummern, Routen und Gefahren bleiben unverändert, das wird je Karte geprüft.
- Zuerst fünf verschiedene Karten (Everest, Eiger, Dolomiten, Patagonien, ein Klettergarten), ansehen, dann alle.
- Die 232 Stellen „nur Name“ markieren. Die 49 fehlenden eintragen, wo Route und Höhe klar sind, sonst mit Grund offen lassen. Unsichere Lagen im Bericht nennen, nicht im Spiel.
- Nach je rund 40 Karten hochladen.
- Am Ende: Tabelle je Karte (Bänder, Stellen, Lager), alle Karten laden, Liste `verfahren/BERUEHMTE_STELLEN.md` neu.

Bericht als Abschnitt in `verfahren/berichte/KARTEN_STELLEN.md`.
