# RED Prototyp gegen das Konzept, Prüfer K1 (K001 bis K530 und Kindheit)

## In einfachen Worten

Gefragt war zu jeder Regel zweierlei. Rechnet das Spiel sie, und kommt sie beim Spieler an?

Das Spiel rechnet das meiste. Die meisten Lücken liegen beim Spieler, einige auch in der Rechnung. Es sind **31 Funde** (15 mittel, 16 klein, kein Absturz). 9 davon sind nur aus dem Programm belegt und heißen deshalb Verdacht. Dazu 10 weitere Vermutungen.

Am wichtigsten
1. Schmerztablette und Aufputschmittel kann der Spieler nie nehmen.
2. Tempo, Uhrzeit, Umkehrzeit, Vorsteiger und Sicherung kann er nicht wählen.
3. Fixseile ohne Leute daran reißen nie ab.
4. Man kann jemanden allein und ohne Seil über Spalten schicken.
5. Einmal gesehene Schneegefahr bleibt für immer bekannt.
6. In der Kindheit wirkt der erste eigene Trainingsplan nicht, und eine Antwort kann ohne Warnung tödlich sein.

## Wie weit wirklich geprüft

Alle 530 Regeln haben eine Zeile in `redproto/k1/zeilen.tsv`. Keine ist mehr gruppenweise beurteilt.

| Ergebnis je Regel | Zeilen |
|---|---|
| stimmt (oder keine Wahl nötig) | 441 |
| Fund | 30 |
| Verdacht | 8 |
| schon bekannt | 6 |
| offen, Häufigkeitsprobe oder Zahl nicht nachgemessen (Grund in der Zeile) | 27 |
| gibt es im Prototyp nicht | 18 |

**Wichtig.** "Stimmt" heißt meistens im Programm nachgelesen, nicht mit einem Lauf belegt. Das ist weniger, als `RED_PROTOKOLL.md` für "in Ordnung" verlangt. Bei 79 Zeilen stammt die Antwort zur Rechnung noch aus der alten Regelliste.

Die Spalte "Beleg" bei den Funden
* **Knöpfe** heißt im echten Spiel im Browser durchgeklickt und alle Knöpfe mitgeschrieben (`redproto/k1/knoepfe.py`). F17 stammt aus früheren Läufen über die Knöpfe.
* **Prüflauf** heißt mit einem kleinen eigenen Programm nachgestellt (`redproto/k1/werkzeug`).
* **Verdacht** heißt nur gelesen oder gesucht. Das sind fehlende Dinge oder seltene Fälle, die ich nicht vorführen konnte.

Außerdem alle Aufrufe des Kerns, die nur Prüfungen benutzen, in `redproto/k1/ungenutzt.md`. Kindheit mit 34 eigenen Regeln in `redproto/k1/kindheit.md`.

## Zu entscheiden

1. **Die Kindheit ist nur mit dem Schalter `MM_KARRIERE=1` erreichbar.** Vorschlag, eigener Knopf "Kindheit" auf der Startseite.
2. **Fremdes Können ist genau sichtbar (F13).** Vorschlag, im Prototyp so lassen und erst mit der Karriere ungenau machen.
3. **Verletzte irren sich nie über die Schwere (F31).** Vorschlag, im Prototyp so lassen.
4. **Anlässe für Vertrauen und Sympathie (F28).** Das Konzept nennt die zweite Tabelle "alter Stand". Vorschlag, festlegen ob sie auf Touren noch gilt.

## Funde

B heißt, eine Regel fehlt, wirkt nicht oder der Spieler wird übergangen. C heißt klein. "(S4e)" heißt Expedition, wird gerade umgebaut.

| Nr | Schwere | Regel | Was fehlt | Was der Spieler merkt | Beleg | Nachweis | Vorschlag |
|---|---|---|---|---|---|---|---|
| F01 | B | K060, K061 | Knopf für Schmerztablette und Aufputschmittel | Er kann nie selbst eine Tablette nehmen, auch wenn Medizin dabei ist | Knöpfe | `NimmTablette` rufen nur die Prüfungen auf, keine Seite (`SpielkernLeiten.cs` 253) | Knopf am Berg und im Lager |
| F02 | B (S4e) | P170 | Sätze zu zehn gerechneten Vorfällen | Anderer Führer, abgesagter Gipfelgang, Warten aufs Wetter und mehr passieren stumm | Verdacht | `Bergereignis.cs` 65, Liste `NochOhneText` | Je ein Satz |
| F04 | B | Kindheit, P188 | Der eigene Trainingsplan zählt von 13 auf 14 nicht | Die Werte sind gleich, egal was er einstellt | Prüflauf | Nachgestellt (`k1wz wochenplan`), `SpielwerteKindheit.PlanFertig` | Erst den Plan setzen, dann das Jahr rechnen |
| F05 | B | Kindheit, P188 | Warnung bei "jeden Tag, das Schwerste, allein" | Die Figur ist plötzlich tot, 2 von 12 Läufen | Prüflauf | Nachgestellt (`k1wz pauschal`) | Mentor warnt vor der Wahl und fragt noch einmal |
| F06 | B | Kindheit, Z2719 | Hakentour in Kalifornien mit 13 | Nur die Eistour kommt | Prüflauf | Nachgestellt (`k1wz kalifornien`) | Zweite kurze Tour mit Haken |
| F10 | B | K075, K222 | Wahl "vorsichtig, normal, schnell" | Vorsichtig gibt es nie, schnell nur manchmal als Vorschlag | Knöpfe | Zielseite hat keine Zeile dafür, `Gangart.Vorsichtig` wird nie gesetzt | Zeile "Tempo" beim Planen und am Berg |
| F16 | B (Expedition S4e) | K091, K666 | Uhrzeit zum Losgehen und Umkehrzeit | Er kann nur einen Tag warten, die Stunden setzt das Spiel | Knöpfe | Planseite ohne diese Zeilen (`SpielwerteExpedition.Planung`), `Bergtour.cs` 270 | Zwei Zeilen: früher, wie vorgeschlagen, später |
| F17 | B | K406 | Füllstand der Flasche | Er sieht nur, wie viele Flaschen da sind, und merkt erst, wenn eine leer ist | Knöpfe | `Sauerstoff.Anzeige` ruft niemand auf | Füllstand beim Rucksack und am Berg zeigen |
| F22 | B | K103, K526 (S4e) | Fixseile ohne Leute daran reißen nie durch Lawine, Stein oder Eis | Liegende Seile bleiben ganz, außer beim Beben | Prüflauf | `k1wz seile`, 6 Läufe, 151 von 438 Stücken wären gerissen. Der Aufruf `Unterwegs.AmBerg` fehlt | Im Tagesablauf nach den Leuten aufrufen |
| F23 | B | K119 (S4e) | Prüfung, ob jemand allein losdarf | Man kann jemanden allein ohne Seil über Spalten schicken | Prüflauf | `k1wz allein`, 4 von 4. `Seilschaften.DarfLos` ruft niemand | Beim Einteilen prüfen und den Grund nennen |
| F25 | B | K018, K034, K037 | Wirkung des Zugs "Nie frei allein" | Wer ihn hat, klettert trotzdem allein ohne Seil | Prüflauf | `k1wz freiallein`, mit und ohne Zug dieselbe Tour | Ohne Seil allein verbieten |
| F26 | B | K176 | Fremde Auskunft macht die eigene Schätzung enger | Nachfragen bringt oft nichts | Prüflauf | `k1wz meinung`, 4 bis 7 bleibt 4 bis 7 | Beide Spannen zusammenführen |
| F27 | B | K385, K159 | Wissen über Schneegefahr verfällt beim nächsten Wetter | Einmal gesehen, kennt er die Gefahr für immer genau | Prüflauf | `k1wz schneewissen`, Januar gesehen, im März noch genau | Tag merken, nach Neuschnee oder Wind wieder unbekannt |
| F28 | B | K457 | Viele Anlässe für Vertrauen und Sympathie (Wort gehalten, recht behalten, alle gefährdet und weitere) | Auf Tour und Expedition ändert sich dabei nichts | Verdacht | Liste der Anlässe in `Expeditionsteile.cs:21-30` kennt sie nicht, Werte stehen nur bei der Karriere | Eintragen oder im Konzept streichen |
| F29 | B | K468, K475 | Wahl von Vorsteiger, Sicherung und Seilschaften | Das Spiel bestimmt beides | Knöpfe | Touren an East Ledges, Nose und Westflanke durchgeklickt, nur Weiter, Rast, Biwak, Umkehren, Abklettern | Bei schwerer Stelle und in der Gruppe fragen |
| F03 | C | K067 | Erklärung, warum im Staatskader Talente fehlen | Zwei Talentstufen fehlen ohne Grund | Knöpfe | `NeuerKletterer.Hinweise()` ruft niemand auf | Satz auf der Talentseite |
| F07 | C | Kindheit mit 7 | Umkehren auf der ersten Tour | Nur Pause oder weiter | Knöpfe | `Lehrplan`, Tour 7 | Knopf "Opa, ich will heim" |
| F08 | C | Kindheit mit 16 | Der Satz, wenn man den Mentor überrascht | Der Vorteil wirkt still | Verdacht | `Spektakulaer` nur in `LeuteKindheit.cs`, kein Text | Satz beim Treffen |
| F09 | C | Kindheit, Z2478 | Freund ins Training eintragen | Keine Zeile dafür | Knöpfe | `Kindheit.SetzeTraining` kennt nur vier Arten | Zeile "mit dem Freund" |
| F11 | C | K492 | Wer die Route wann zuerst gemacht hat | Steht nirgends | Knöpfe | Zielseite und Routenseite ohne diese Angabe | Zeile "Erstbegehung, Jahr, Name" |
| F12 | C | K088, K947 | Punkte für die passende Rolle bei Streit auf Touren | Die Rolle zählt auf Touren nicht | Verdacht | `Bergtour.Rolle` wird nie gesetzt | Setzen oder Wahl weglassen |
| F13 | C | K458 | Fremdes Können nur ungefähr | Er sieht alle Werte der anderen genau | Knöpfe | `SpielwerteTeam.Profil` | Siehe "Zu entscheiden" |
| F14 | C | K245 | Wahl bei klemmendem Seil | Das Spiel entscheidet, ob seine Figur noch einmal hinauf muss | Knöpfe | Nose durchgeklickt, bei "The rope is stuck" gibt es nur "Go on". `BergtourEreignisse.SeilKlemmt` | Frage mit zwei Antworten |
| F15 | C | K293 | Wahl, ob eine Schneehöhle gegraben wird | Er erfährt nur das Ergebnis | Verdacht | `BergtourEreignisse.GrabenHoehle` | Wahl, wenn seine Figur führt |
| F18 | C | K092, K672 | Wer in einer Gruppe ohne Chef führt und was übernimmt | Nichts davon wird gesagt oder wirkt | Knöpfe | `Gruppenplan.cs`, `Anfuehrer` und `Aufgaben` liest niemand | Beim Aufbruch nennen und nutzen |
| F19 | C | K403 | Satz "keine Wechte gesehen" | Ein Schneegrat ohne Hinweis sieht sicher aus | Verdacht | Satz nicht in `texte/` | In der Feldanzeige zeigen |
| F20 | C (S4e) | Kindheit, P173 | Erklärung der Runden zum Anpassen vor der ersten Expedition | Nur die Zeile in der Planung | Knöpfe | Kein Text dazu | Kurzer Satz beim ersten Planen |
| F21 | C | Kindheit, P170 | Mentor prüft bei eigenen Touren keine Gefahren | Er warnt nicht vor Lawine oder Steinschlag | Verdacht | `SpielwerteEigene.Rat()` | Wie beim Erwachsenen einschätzen |
| F24 | C | K497, K523 | Eintrag ins Rekordbuch | Eine Erstbegehung gilt danach weiter als nie gemacht | Prüflauf | `k1wz erste`, 4 von 4. `Tourwertung.Merke` ruft niemand | Nach jedem Gipfel eintragen |
| F30 | C | K512 (S4e) | Funk je nach Jahr und halbiert im Sturm | Immer 62 von 100, auch in späten Jahren | Verdacht | `ExpeditionLager.cs:251`, der Wert wird nie gesetzt | Jahreswert übergeben, im Sturm halbieren |
| F31 | C | K040 | Man kann sich in der Schwere einer Verletzung irren | Die Meldung stimmt immer genau | Verdacht | `BergtourGehen.cs:186-197` | Betreuer entscheidet |

## Vermutungen

| Nr | Schwere | Regel | Was |
|---|---|---|---|
| V3 | C | P118 (S4e) | Zelte flach legen kostet keine Zeit |
| V4 | C | K139 (S4e) | Selbst angelegte weitere Teams gehen alle am selben Tag los |
| V5 | C | K018 | Der Zug "Anpassungsfähig" tut am Berg nichts |
| V6 | C | K104 (S4e) | Ausbessern von Fixseilen kostet keine Zeit |
| V7 | C | K128 | Die Expeditionsseite zeigt auch verschwiegene Beschwerden |
| V8 | B | K138 | Wer vorne ist, wird nicht gefragt, ob er auf den Nachsteigenden wartet |
| V9 | B | K139 | Andere um Seile, Spur oder Lager bitten ist keine Wahl des Spielers |
| V10 | C | K190 | Durch Stürze leidet nur das Seil, keine andere Ausrüstung |
| V11 | B | K359 | Wer selbst zum Gipfel geht, sieht keine Einschätzung zum Rückweg |
| V12 | C | K449 | Dass nah und fern gleich rechnen, ist nur an zwei Eigerrouten ohne Tote geprüft |

Einzelheiten mit Fundstelle in `redproto/k1/funde.md`. Die frühere Vermutung V1 ist jetzt F31. V2 war mein Lesefehler, das gerissene Fixseil wird richtig entfernt.

## Nebenbei

* Seit der alten Liste erledigt sind K151, K320, K360, K362, K469, K508, K520. Bewusst offen und schon gemeldet sind K168 und K491.
* Das Konzept nennt 28 Zustände, dann 26, die Tabelle führt 25. Mit Höhenkrankheit und Hunger sind es 27.
* Eine Prüfung ist rot, `LinienplanerTests.Jeder_findet_nach_Koennen_Wissen_und_Charakter_andere_Linien` (0,27 statt mindestens 0,3), auch allein gestartet.
* Die Werte mit 18 nach der Kindheit passen grob zur Tabelle im Konzept (20 Läufe je Feld, bei "außergewöhnlich" beim Fels um eine Stufe darunter).
