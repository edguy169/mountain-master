# RED Prototyp gegen das Konzept, Prüfer K1 (K001 bis K530 und Kindheit)

## In einfachen Worten

Gefragt war zu jeder Regel zweierlei: Rechnet das Spiel sie, und kommt sie beim Spieler an (Wahl über Knöpfe, Meldung, Anzeige)?

Das Spiel rechnet das meiste. Die Lücken liegen beim Spieler. Ich habe **21 Funde** (8 mittel, 13 klein, keinen Absturz) und 2 Vermutungen.

Am wichtigsten:
1. Schmerztablette und Aufputschmittel kann der Spieler nie nehmen.
2. Tempo, Uhrzeit zum Losgehen und Umkehrzeit kann er nicht wählen.
3. Wie voll eine Sauerstoffflasche ist, sieht er nie.
4. Zehn Vorfälle am Berg passieren, ohne dass ein Wort dazu erscheint.
5. In der Kindheit wirkt der erste eigene Trainingsplan nicht, und eine Antwort kann ohne Warnung tödlich sein.

## Wie weit wirklich geprüft

Alle 530 Regeln haben eine Zeile in `redproto/k1/zeilen.tsv`, aber nicht alle sind gleich gründlich geprüft.

| Frage: Rechnet das Spiel sie? | Zeilen |
|---|---|
| selbst nachgesehen | 54 |
| aus der alten Regelliste übernommen, dort nachgerechnet | 282 |
| aus der alten Regelliste übernommen, dort ohne Nachrechnen | 146 |
| in der Liste unfertig, hier als Fund oder bekannter Punkt | 7 |
| Häufigkeitstabelle, **nicht geprüft** (Grund steht in der Zeile) | 24 |
| gibt es im Prototyp nicht | 17 |

Bei den übernommenen Zeilen habe ich nur Stichproben nachgesehen.

| Frage: Kommt sie beim Spieler an? | Zeilen |
|---|---|
| einzeln angesehen | 116 |
| zusammen mit gleichartigen Regeln beurteilt | 373 |
| Häufigkeitstabelle ohne Teil für den Spieler | 24 |
| gibt es im Prototyp nicht | 17 |

Den Weg über die Knöpfe habe ich meist im Programm verfolgt und nicht selbst gedrückt. Wirklich nachgestellt sind F04, F05, F06 und Teile der Kindheit. Nach `RED_PROTOKOLL.md` wären die anderen nur Vermutungen. Ich führe sie als Fund, weil hier etwas fehlt und der Auftrag die Stelle im Programm als Nachweis gelten lässt.

Kindheit: 34 eigene Regeln in `redproto/k1/kindheit.md`.

Ob in der alten Liste sonst etwas fehlt, habe ich nur stichprobenartig gesucht (Konzeptsätze, die dem Spieler eine Wahl geben). Außer der Kindheit fiel nichts Wichtiges auf.

## Zu entscheiden

1. **Die Kindheit ist nur mit dem Schalter `MM_KARRIERE=1` erreichbar.** Im gelieferten Prototyp sieht man sie nicht. Vorschlag: eigener Knopf "Kindheit" auf der Startseite.
2. **Fremdes Können ist genau sichtbar (F13).** Vorschlag: für den Prototyp so lassen und erst mit der Karriere ungenau machen.
3. **Verletzte irren sich nie über die Schwere (V1).** Vorschlag: im Prototyp so lassen.

## Funde

Schwere B heißt: Regel fehlt, wirkt nicht oder der Spieler wird übergangen. C heißt: klein. "(S4e)" heißt: Expedition, wird gerade umgebaut.

| Nr | Schwere | Regel | Was fehlt | Was der Spieler merkt | Nachweis | Vorschlag |
|---|---|---|---|---|---|---|
| F01 | B | K060, K061 | Knopf für Schmerztablette und Aufputschmittel | Er kann nie selbst eine Tablette nehmen, auch wenn Medizin dabei ist | `NimmTablette` rufen nur die Prüfungen auf, keine Seite (`SpielkernLeiten.cs` 253) | Knopf am Berg und im Lager |
| F02 | B (S4e) | P170 | Sätze zu zehn gerechneten Vorfällen | Anderer Führer, abgesagter Gipfelgang, Warten aufs Wetter und mehr passieren stumm | `Bergereignis.cs` 65, Liste `NochOhneText` | Je ein Satz |
| F04 | B | Kindheit, P188 | Der eigene Trainingsplan zählt von 13 auf 14 nicht | Die Werte sind gleich, egal was er einstellt | Nachgestellt (`k1wz wochenplan`), `SpielwerteKindheit.PlanFertig` | Erst den Plan setzen, dann das Jahr rechnen |
| F05 | B | Kindheit, P188 | Warnung bei "jeden Tag, das Schwerste, allein" | Die Figur ist plötzlich tot, 2 von 12 Läufen | Nachgestellt (`k1wz pauschal`) | Mentor warnt vor der Wahl und fragt noch einmal |
| F06 | B | Kindheit, Z2719 | Hakentour in Kalifornien mit 13 | Nur die Eistour kommt | Nachgestellt (`k1wz kalifornien`) | Zweite kurze Tour mit Haken |
| F10 | B | K075, K222 | Wahl "vorsichtig, normal, schnell" | Vorsichtig gibt es nie, schnell nur manchmal als Vorschlag | Zielseite hat keine Zeile dafür, `Gangart.Vorsichtig` wird nie gesetzt | Zeile "Tempo" beim Planen und am Berg |
| F16 | B (Expedition S4e) | K091, K666 | Uhrzeit zum Losgehen und Umkehrzeit | Er kann nur einen Tag warten, die Stunden setzt das Spiel | Planseite ohne diese Zeilen (`SpielwerteExpedition.Planung`), `Bergtour.cs` 270 | Zwei Zeilen: früher, wie vorgeschlagen, später |
| F17 | B | K406 | Füllstand der Flasche | Er sieht nur, wie viele Flaschen da sind, und merkt erst, wenn eine leer ist | `Sauerstoff.Anzeige` ruft niemand auf | Füllstand beim Rucksack und am Berg zeigen |
| F03 | C | K067 | Erklärung, warum im Staatskader Talente fehlen | Zwei Talentstufen fehlen ohne Grund | `NeuerKletterer.Hinweise()` ruft niemand auf | Satz auf der Talentseite |
| F07 | C | Kindheit mit 7 | Umkehren auf der ersten Tour | Nur Pause oder weiter | `Lehrplan`, Tour 7 | Knopf "Opa, ich will heim" |
| F08 | C | Kindheit mit 16 | Der Satz, wenn man den Mentor überrascht | Der Vorteil wirkt still | `Spektakulaer` nur in `LeuteKindheit.cs`, kein Text | Satz beim Treffen |
| F09 | C | Kindheit, Z2478 | Freund ins Training eintragen | Keine Zeile dafür | `Kindheit.SetzeTraining` kennt nur vier Arten | Zeile "mit dem Freund" |
| F11 | C | K492 | Wer die Route wann zuerst gemacht hat | Steht nirgends | Zielseite und Routenseite ohne diese Angabe | Zeile "Erstbegehung, Jahr, Name" |
| F12 | C | K088, K947 | Punkte für die passende Rolle bei Streit auf Touren | Die Rolle zählt auf Touren nicht | `Bergtour.Rolle` wird nie gesetzt | Setzen oder Wahl weglassen |
| F13 | C | K458 | Fremdes Können nur ungefähr | Er sieht alle Werte der anderen genau | `SpielwerteTeam.Profil` | Siehe "Zu entscheiden" |
| F14 | C | K245 | Wahl bei klemmendem Seil | Das Spiel entscheidet, ob seine Figur noch einmal hinauf muss | `BergtourEreignisse.SeilKlemmt` | Frage mit zwei Antworten |
| F15 | C | K293 | Wahl, ob eine Schneehöhle gegraben wird | Er erfährt nur das Ergebnis | `BergtourEreignisse.GrabenHoehle` | Wahl, wenn seine Figur führt |
| F18 | C | K092, K672 | Wer in einer Gruppe ohne Chef führt und was übernimmt | Nichts davon wird gesagt oder wirkt | `Gruppenplan.cs`, `Anfuehrer` und `Aufgaben` liest niemand | Beim Aufbruch nennen und nutzen |
| F19 | C | K403 | Satz "keine Wechte gesehen" | Ein Schneegrat ohne Hinweis sieht sicher aus | Satz nicht in `texte/` | In der Feldanzeige zeigen |
| F20 | C (S4e) | Kindheit, P173 | Erklärung der Runden zum Anpassen vor der ersten Expedition | Nur die Zeile in der Planung | Kein Text dazu | Kurzer Satz beim ersten Planen |
| F21 | C | Kindheit, P170 | Mentor prüft bei eigenen Touren keine Gefahren | Er warnt nicht vor Lawine oder Steinschlag | `SpielwerteEigene.Rat()` | Wie beim Erwachsenen einschätzen |

## Vermutungen

| Nr | Regel | Was |
|---|---|---|
| V1 | K040 | Dass sich ein Verletzter in der Schwere irren kann, habe ich nirgends gefunden |
| V2 | K113 | Nach einem Seilriss bleibt ein fremdes Seil offenbar ganz |

## Nebenbei

Seit der alten Liste erledigt: K151, K320, K360, K362, K469, K508, K520. Bewusst offen und schon gemeldet: K168, K491. Die Werte mit 18 nach der Kindheit passen grob zur Tabelle im Konzept (20 Läufe je Feld, bei "außergewöhnlich" um eine Stufe beim Fels darunter).
