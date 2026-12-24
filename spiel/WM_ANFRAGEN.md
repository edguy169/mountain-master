# Anfragen zwischen den Themen

Wer etwas von einem anderen Thema oder vom Gerüst braucht, trägt hier eine Zeile ein und baut mit einem Platzhalter weiter. Wem die Anfrage gilt, der baut es, trägt die Antwort ein und setzt sie auf erledigt. Nur Zeilen dazulegen, nie fremde löschen.

| Nr. | Datum | Von | An | Was gebraucht wird | Stand oder Antwort |
|---|---|---|---|---|---|
| 1 | 24.12.2026 | Gerüst | 8 Seiten | Nach jedem Tag am Berg `Kern.KarriereFolgtDemBerg()` rufen, am Ende der Tour des Spielers `Kern.KarriereVomBerg(...)`. Die Stelle liegt in `kern/Seiten` und gehört bis zur Abgabe von S6 dorthin | offen |
| 2 | 24.12.2026 | Gerüst | 1 Zeit | Nach einer Tour am Berg die Folgen in die Welt tragen: Tote mit `K.Leute.Stirbt`, Verletzte mit `K.Leute.Verletze`, neue Vertrauenswerte mit `K.Beziehungen.Aendere`. Gilt für den Spieler (`Kern.KarriereVomBerg`) und für genau gerechnete Teams in seiner Nähe | offen |
| 3 | 24.12.2026 | Gerüst | 7 Ruhm, 1 Zeit | Das Rekordbuch am Berg (`kern/Wert/Rekordbuch.cs`) nimmt für die Zeit nach 1962 die echten Jahre der Geschichte. Mit World Mode muss es die Chronik dieser Welt nehmen (`K.Ruhm.SchonGeschafft`, `ChronikAm`) | offen |
| 4 | 24.12.2026 | Gerüst | 3 Beziehungen | Vor einer Tour am Berg die Werte der Welt in `Kern.Beziehungen` legen, denn dort rechnet S4e Streit und Vertrauen, und danach zurückholen | offen |
| 5 | 24.12.2026 | Gerüst | 2 Leute | Körper des Kletterers (`Kern.Koerper`) zu Beginn einer Tour aus Form, Alter und Verletzungen der Welt aufbauen | offen |
| 6 | 24.12.2026 | Gerüst | 6 Geld | Was jemand an Ausrüstung hat, als `Ausstattung` für den Berg liefern und Verlorenes danach abziehen | offen |
| 7 | 24.12.2026 | Gerüst | S6, danach 8 Seiten | Getrennte Spielstände im Menü, der Kern kann es schon (`kern/Spielstand/SpielkernStaende.cs`). In dieser Reihenfolge: (1) `SpielstandPfad` in `kern/Seiten/SpielkernSeiten.cs` gibt `Standpfad` zurück, `KannLaden` heißt `Spielstaende.Count > 0`. Erst danach (2) New tour ruft zuerst `Kern.NeuerSpielstand()`, New career genauso, dann die eigene Figur anlegen und `Kern.BeginneKarriere(...)`. (3) Load zeigt die Liste `Kern.Spielstaende` mit Art (Tour oder Karriere), Gebiet, Berg, Tag, Name und Uhrzeit und lädt mit `Kern.LadeStand(kennung)`. Unlesbare stehen mit Hinweis da. (4) Die Fragen `LosgehenErsetzt` und `SpeichernErsetzt` fallen weg, es wird nichts mehr überschrieben. (5) Wer will, bietet Kopieren an, `Kern.KopiereStand(kennung)`, nicht bei endgültigem Tod | offen |
