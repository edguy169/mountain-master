# Nachkontrolle Prototyp, Chat 5C (Expeditionen und Touren nach FIX-16, FIX-17, FIX-18)

**Fertig, 02.01.2027.** Geprüfter fester Stand: main `e1b05b86` (02.01.2027, 18:35), Karten `4bcf4848`. Nur geprüft, nichts geändert.

Gespielt wurde im laufenden Spiel über die Brücke (dieselben Knöpfe und Texte wie in der Oberfläche) (rund 20 lange Expeditionen, dazu Touren an Eiger und anderen Bergen) und mit den Klickproben `touren_1` und `touren_2`. Schwere: **A** das Spiel geht nicht weiter oder entscheidet unsinnig über Leben und Ausgang, **B** klar falsch, **C** klein.

## Ergebnis je Nummer

| Punkt | Urteil | Nachgestellt |
|---|---|---|
| 16.1 Plan mit üblichem Wind | nicht im Spiel sichtbar | nur mittelbar über die Zahl der Lager, siehe 17.6 |
| 16.2 Kranker geht mit Begleitung hinunter | behoben, soweit gesehen | Cho Oyu 1995, einer ging mit. Niemand blieb neben schwerem Rucksack sitzen. Führer von dort gibt es in der Einzeltour nicht |
| 16.3 Hergerichtete Wege mit Seilen bis oben | **nicht behoben** | Fund A3 und B2 |
| 16.4 Haken an der Nordwand, Waghalsige | durch Nachspielen nicht messbar | Heckmoser Route 3 mal zu zweit mit Haken gespielt, Verlauf plausibel. Die Todeszahlen brauchen viele Läufe |
| 17.1 Heimgehen nach dem Gipfel | teils, **nicht behoben** am Kilimandscharo | Fund B3 |
| 17.2 Kein Pendeln | **nicht behoben** | Fund B4 |
| 17.3 und 17.4 Wetter, Abstieg bei Sturm | **nicht behoben** | Fund A2 |
| 17.5 Kondition | nichts geändert | |
| 17.6 So wenige Lager wie nötig | **nicht behoben** | Fund B5 |
| 17.7 Abstürze ohne Ort | nichts Auffälliges | |
| 18A.1 Gäste tragen nicht | nicht nachstellbar | Gäste einer Firma gibt es in der Einzeltour nicht |
| 18A.2 Nepalesische Führer | nicht nachstellbar | ebenso |
| 18A.3 Kein Ausweg nach einer Krise | behoben, soweit gesehen | kein Abbruch durch das Spiel wegen Gefahr. Lager wurden neu aufgebaut. Aber lange Stillstände, Fund B6 |
| 18A.4 Gemischte Teams mit Flaschen | nicht messbar | Anteile brauchen viele Läufe. Im Alpinstil verhindert A1 jeden Versuch mit Flasche |
| 18A.5 Nordwand allein | nichts geändert | 3 mal gespielt (einmal tot, zweimal sicher zurück), dabei Fund B8 |
| 18B Aufgabe verpatzt | behoben | „Stephen left the load below Camp 1. You gave him that job, and it isn't done.“ (K2 1975, Startzahl 14) |
| 18B Leiter redet hinein, Unglück verhindert, durch Fehler gescheitert | nicht nachstellbar | in keiner Expedition vorgekommen |
| 18B Hochträger entdeckt, verlassene Zelte | nichts Auffälliges | Lager gingen öfter verloren („Camp 4 is gone“), danach ging es weiter |

## Funde

### A1. Alpinstil mit Sauerstoff: man kommt nicht los (Absturz im Kern)
Einzeltour, Stil „Alpine style“, „Oxygen for you: Yes“ (Vorgabe ist No), dann auf der Teamseite weiter. Meldung „That didn't work. Everything stays as it was.“ `InvalidOperationException: Sequence contains no matching element` in `WerOhneGeht`, aufgerufen aus `SpielwertePackgrund.cs:90`.
Jedes Mal, Startzahl 1 und 2, zu zweit: Everest Südsattel Mai 2000, Makalu November 1979, K2 Juli 1995, Manaslu April 1995. Mit „No“ geht es.
Derselbe Fehler bei Lagern und Fixseilen am Everest Nordgrat (Juli 1975, auch 1989): „Start climb“, Frage „Go as one rope team instead?“, Antwort „Yes, in one push“. Auch die Zufallsklickproben laufen hinein (Touren 20, 46, 80).

### A2. Abstieg ins Basislager mitten im Sturm, „You're worn out“, obwohl ausgeruht
Manaslu April 1975, Siege, 6 Leute gewünscht, Startzahl 3. 14. April: „A storm is raging and nobody can go out. That should last until about 15 April.“ 15. April, 12 Uhr nachts, Sturm und −11 °C: „Go down, Base camp. You're worn out.“ Alle Figuren stehen auf „rested“. Die ganze Mannschaft (rund 30) steigt von 4.900 m auf 3.850 m ab, ist dafür bis 21. April unterwegs, am 16. April tötet eine Lawine Keshav, alle haben Erfrierungen, am Tag 21 ist die Expedition zu Ende. Zweimal gleich.
Ebenso Manaslu Startzahl 11 (9. April, Gewitter, ausgeruht), K2 1975 Startzahl 14 (20. August), Kilimandscharo 2000 Startzahl 10 (23. Januar, Gewitter, „You wait for good weather at base camp“, am Vortag fehlte in Lager 1 noch Material).

### A3. Tod durch Absturz ohne Seil auf hergerichtetem Weg
Everest Südsattel April 2015, Lager und Fixseile, Sauerstoff Yes, 3 Leute, Startzahl 16 (ebenso 21). 2. April, „Go up to acclimatize, Camp 1“: „You're at the foot of it, and you haven't got a rope.“ Tödlicher Sturz bei 5.796 m im Eisbruch, mit 350 Leuten der Firmen im Basislager. (Die Figur warnte vorher, der Prüfer hat trotzdem weitergehen gewählt.)
Ebenso Mai 2018 (Startzahl 31, 9. Mai, 5.796 m; 33 und 34 „no rope to catch you“) und K2 Abruzzi Juni 2018 (Startzahl 13, Sturz bei 5.178 m, „There was no rope“).
Im Code legt `RichtetHer` Seile nur auf Kletterstellen (`st.Klettern`). Steiles Eis bleibt dabei ohne.

### B1. Nachschlag zu A1 für die Bedienung
Nach dem Absturz steht nur „That didn't work“. Der Spieler erfährt nicht, dass es am Sauerstoff liegt, und kann die Tour so nie beginnen.

### B2. Seile prüfen und flicken auf hergerichteten Wegen
Everest 1995, Siege, Startzahl 4: „Your job today: Check the fixed ropes, Camp 1“ und die Frage „The fixed rope below Camp 1 is damaged“ mit „Fix it before going past“. Laut FIX-16 legen und prüfen Expeditionen dort keine Seile mehr.

### B3. „Back in base camp. What now?“, obwohl alle noch oben sind
Kilimandscharo 2000, Lager und Fixseile, 4 Leute, Startzahl 10. 28. Januar Gipfel. 30. Januar: „Back in base camp. What now?“, Figur und ganze Gruppe stehen auf 5.100 m in Lager 1. Nach „Rest and try again“ erscheint „You made it to the top. Now you only have to get down safely“, die Gruppe ruht in Lager 1 und geht nicht hinunter. Die Frage kommt am 2., 3., 4., 5., 6. und 8. Februar wieder.
An anderen Bergen (Rainier, Dhaulagiri) steht „Go home“ da und wirkt. Am Dhaulagiri wird am 25. Mai „Rest and try again“ angeboten, obwohl alle Lager weg sind, ohne Hinweis darauf.

### B4. Pendeln zwischen Basislager und Lager 1
Dhaulagiri April 1990, Siege, 5 Leute, Startzahl 6: die eigene Figur geht neunmal zwischen 4.680 und 5.120 m hin und her und kommt nie über Lager 1. 23. April „Go down, wait for good weather at base camp“, 24. April „Go up to acclimatize, Camp 1“, dann 29. ab, 2. Mai auf, 4. ab, 8. auf, 9. ab. Cho Oyu 1995 ähnlich (5.500 und 5.690 m).

### B5. Viel mehr Lager als angekündigt
FIX-17 nennt Cho Oyu 2 bis 4, Dhaulagiri 4 bis 5, Manaslu 3 bis 7. Im Spiel: Cho Oyu 1995 sechs, Manaslu 1975 sechs und acht, Manaslu 2018 sieben, Everest zu dritt 2015 mit Lagern und Fixseilen **zehn** („Ten camps, and then the summit“), Everest Siege 7 bis 9.

### B6. Wochenlanger Stillstand im Aufbau
Everest 1995, Siege, Startzahl 4: vom 28. April bis 22. Juni 5 von 8 Lagern, Füllstand 55 bis 61 %, Ende „Out of time“. Lager 1 hat dabei Essen für 274 Tage, Lager 4 für 1 bis 16. Annapurna 2015, Startzahl 7: 2 von 5 Lagern vom 13. April bis 18. Mai, Füllstand fällt von 62 auf 30 %. K2 1975, Startzahl 14: 5 von 6 Lagern vom 8. Juli bis 25. August.

### B7. Unsinnige Zeiten beim Abstieg
„About 101 hours, 30 nights to get down“, „7 hours, 7 nights“, „10 hours, 4 nights“.

### B8. Wer auf Rettung wartet, liest den Satz der Suchenden
Eiger, 1938 Heckmoser Route, August 1975, Solo, Startzahl 1. Die eigene Figur wartet verletzt auf Hilfe und liest: „There's no hope of finding anyone alive any more.“ (`notfall.aussicht_keine`). Kurz darauf stirbt sie.

### C1. „Go up to acclimatize, Camp 1“ für Leute, die schon in Lager 1 sind
Oft in allen Siege-Läufen.

### C2. Gruppenzeilen nur mit Trägern beginnen mit „ and 6 high-altitude porters“
Wo nur Träger in einer Gruppe sind, steht kein Name vor dem „and“ (aus den Daten der Brücke, Darstellung noch ansehen).

### C3. „Camp 1: Food for 369 days“
Auch 274, 142, 280 Tage, während der ganze Vorrat 50 bis 100 Tage reicht.

## Klickproben
`touren_1` und `touren_2` (je 50 Touren): die Meldungen „nach dem Laden steht etwas anderes da“ liegen an der Probe. Sie kennt die neue Liste der Spielstände nicht und lädt irgendeinen. Mit Auswahl des neuesten Spielstands waren 19 von 19 Laden gleich. „Nach dem Team kommt nicht die Packliste“ ist Absicht („Look at it first“). Echt sind nur die Abstürze (A1).

## Zur Reihenfolge
Zuerst A1 (Losgehen mit Sauerstoff), dann A2 (Abstieg im Sturm) und A3 (Seile auf hergerichteten Wegen). Danach wäre B4 bis B6 vor dem Eichen wichtig, weil sie Wege und Zahlen verfälschen.
