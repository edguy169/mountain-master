# Bericht RED5, Prüfer 1 (der Spieler)

Stand: Zwischenbericht nach 4 von 24 Spielen. Geprüfter Stand: Zweig red5, 6e7076e.

## Eine Seite in einfachen Worten

Die vier schwersten Punkte bisher:

1. Wer unterwegs die Route kürzt, steigt beim "Abstieg" erst wieder nach oben, oft bis fast auf den Gipfel.
2. Am El Capitan klettert die Figur schwere Stellen ohne Seil, obwohl niemand Free Solo gewählt hat.
3. Vom El Capitan geht es über dieselbe schwere Wand zurück, obwohl es leichte Wege nach unten gibt.
4. Ein Wanderweg auf die Zugspitze verlangt Klettern bis Stufe 7 und gilt als zu schwer.

## Funde

### 1 (A, Art 20 und 6) Gekürzte Route: "Abstieg" führt nach oben
- Erlebt: Route mitten in der Tour geändert, so dass sie dort endet, wo ich stehe. Das Spiel sagt "You are up" auf 793 m, nennt 12 Nächte für den Abstieg, und "Climb down" führt bis 2.266 m hinauf.
- Nachstellen: Saat 101, Zugspitze, Reintal. Losgehen, ein paar Mal "Go on", "Change the route", "Clear", "Take this way", "Climb down". Zweiter Nachweis Saat 103, Snowdon, Crib Goch: von 890 m auf 1.063 m.
- Erwartet: Ich gehe von hier nach unten.
- Bekommen: Erst hinauf, dann hinunter. Bericht "Top of the route a spot at 790 m", 18 Tage bei 2 Tagen Essen.
- Ursache: spiel/kern/Seiten/Spiel/SpielkernTour.cs, Hinueber (Zeile 27 bis 36). Für eine Linie ohne festen Namen wird nur die höchste erreichbare Stelle des leichten Wegs genommen (Abbruch nach dem ersten Treffer von oben), nicht die nächste.
- Wo noch: LenkeUm und der Start mit selbst gemalter Linie nutzen dieselbe Stelle. Eigene Linien prüfe ich noch beim Entdecker.
- Vorschlag: Unter allen erreichbaren Stellen den kürzesten Weg nach unten nehmen, auch den eigenen Weg zurück.

### 2 (A, Art 6 und 29) Free Solo ohne Wahl
- Erlebt: Allein am El Capitan mit Seil und 24 kg Gepäck, "Free climbing: No". Mitten in der Wand: "You climb with nothing on you but your clothes. There is no second try on this one."
- Nachstellen: Saat 104 und 201 bis 210, The Nose, allein, Figur mit Fels 8 und Nerven 8, Tod beliebig, immer "Go on".
- Erwartet: Allein heißt selbst gesichert (Konzept, Liste "Der Stil ändert die Liste": "Man sichert sich selbst"). Ohne Seil nur, wenn ich es wähle.
- Bekommen: In 10 von 10 Durchgängen ein Satz über Klettern ohne Seil. Die Stellen der Route haben Fels 6 bis 8.
- Ursache: spiel/kern/Karriere/Fern/Fernblick.cs, etwa Zeile 270. Bei einer Person wird "ohne Seil" immer mitgeprüft und genommen, wenn es unter der gespürten Gefahr liegt und schneller ist.
- Wo noch: jede Tour allein mit Seil.
- Vorschlag: "Ohne Seil" in steilem, schwerem Gelände nur bei gewähltem Stil oder nach Rückfrage.

### 3 (B, Art 12 und 6) Abstieg über die Wand trotz leichtem Weg
- Erlebt: Nach "The top of the Nose" seilt die Figur The Nose hinunter. Bericht "Up The Nose, down The Nose". Gefragt werde ich nicht, "Change the route" gibt es oben nicht.
- Nachstellen: wie Fund 2, Saat 201, 202, 206.
- Erwartet: Der übliche Abstieg zu Fuß (East Ledges oder Wanderweg), Protokoll Abschnitt 5.
- Ursache: spiel/kern/Teams/SpielkernTeams.cs, Abstieg (Zeile 78 bis 85). Der leichte Weg zählt nur, wenn er im selben Feld endet oder höchstens 300 m entfernt ist (im Code als ANNAHME markiert). Vom Ausstieg der Nose sind es 441 m und 849 m.
- Wo noch: Great Slab am Snowdon (Saat 103, "Up Great Slab, down Great Slab"). Jede Route, deren Ausstieg weiter als 300 m vom leichten Weg liegt.
- Vorschlag: Grenze anheben oder den Ausstieg mit dem leichten Weg verbinden.

### 4 (B, Art 12 und 29) Wanderweg verlangt Klettern
- Erlebt: Zugspitze durchs Reintal: "too hard for now", "Hardest spot 7 to 8", Strickleitern und Haken im Rucksack, stundenlang Klettertexte auf 793 m.
- Nachstellen: Saat 101, Juni 1975.
- Bekommen: Die Route nennt für alle Abschnitte Fels 0 bis 1. Die Felder der Karte haben im Abschnitt "Partnachklamm, Forstweg und Karrenweg" bei 29 von 104 Feldern Fels 4 bis 7.
- Ursache: Das Spiel rechnet mit den Feldern (spiel/kern/Welt/Gelaende.cs), der Wert des Abschnitts zählt nicht.
- Wo noch: Skript spiel/red5/a/wege.py über 320 Karten: 217 Routen haben Wegabschnitte mit Feldern ab Fels 4, 17 davon ab Fels 6, 7 reine Wege-Routen (darunter Ben Nevis Mountain Track mit Fels 4).
- Vorschlag: Auf Wegabschnitten die Feldwerte deckeln.

### 5 (B, Art 6) Partner sagt nein, ich werde nicht gefragt
- Erlebt: Partner sagt "We should go back", ich wähle "Go on". Danach ist die Tour zu Ende ("You turned back before you had really started") oder die Seilschaft trennt sich.
- Nachstellen: Saat 102, Ben Nevis Mountain Track beziehungsweise Ledge Route.
- Erwartet: Konzept (Er führt): nachgeben, darauf bestehen oder teilen.
- Ursache: offen.
- Wo noch: wird noch gezählt.

### 6 (C, Art 29) Nächte und Dauer widersprechen sich
Routenseite 27 Nächte, Expedition 1 Nacht, am Berg "About 60 hours, 10 nights". Saat 101.

### 7 (C, Art 8 und 29) Einschätzung passt nicht zum Verlauf
Llanberis Path "too hard for now", Level 10, 2 Nächte. Die Tour dauert 9 Stunden, Level 1. Saat 103. Ursache offen.

### 8 (C, Art 8) "Where and when" zeigt keine Schwierigkeit
Weder Schwere noch Dauer noch Warnung vor dem Weiter. Erst in "See it in 3D" sichtbar.

### 9 (C, Art 20 und 21) Zweimal "Stay here"
Gleicher Name, einmal 15 Minuten, einmal eine Stunde. Saat 101, 103, 104, auf jedem Gipfel.

### 10 (C, Art 12) "Bivouac until morning" am Morgen
Um 7 Uhr auf dem Gipfel wird "Bivouac until morning, about 21 hours" angeboten. Saat 104 und 202.

### 11 (C, Art 29) Sonne um 2 Uhr nachts
"The sun has gone behind the mountains" um 2 Uhr nachts auf der Nose. Saat 201.

### 12 (C, Art 21) Liste "Why" ohne Zusammenhang
Im Bericht steht "Why" ohne Frage davor, darunter "Around 8 am (Rush through). The others wanted it that way." Saat 101.

### 13 (C, Art 21) Szene nur mit Zitat
Eine Szene ohne Text, nur "Come on. It won't get any easier". Saat 101, einmal gesehen.

### 14 (C, Art 29) "A storm is raging" bei Regen
Expedition sagt Sturm, die Kopfzeile "3 °C, rain". Saat 102.

### Verdacht
- Alle gewürfelten Leute einer Klasse haben dieselben Werte (6 Würfe).
- "New: First free ascent of the route", obwohl "Free climbing: No".
- Zugspitze mit 2.941 m und 2.962 m.

## Zu meinen Arten (Zwischenstand)

| Art | Was | Stand |
|---|---|---|
| 6 Entscheidung ohne den Spieler | Funde 1, 2, 3, 5 | weiter offen |
| 7 Keine Rückmeldung | bisher nichts | Zahl der Klicks folgt am Ende |
| 8 Folgen vorher unsichtbar | Funde 7, 8 | weiter offen |
| 12 Läuft, ist aber Unsinn | Funde 3, 4, 10 | weiter offen |
| 16 Prüfung nach der Zusage | noch nicht fertig geprüft | weiter offen |
| 20 Beschriftung falsch herum | Funde 1, 9 | Einstellungen folgen |
| 21 Meldung ohne Zusammenhang | Funde 12, 13 | weiter offen |
| 29 Text passt nicht zur Lage | Funde 2, 6, 11, 14 | 3.000 Sätze folgen |

Speichern und Laden: nach Neustart gleicher Bildschirm in 4 Fällen (Saat 101, 102, 103, 104).
