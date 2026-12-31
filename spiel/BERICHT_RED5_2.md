# RED5, Prüfer 2 (Schalter), Arten 5, 18, 19, 26 und 32

Stand: Zwischenbericht 1. Geprüfter Stand: Zweig red5, Commit 6e7076e. Am Spiel wurde nichts geändert, Prüfskripte liegen in spiel/red5/b/.

## Kurz für den Auftraggeber

1. Beim Klettern und im Vorbeigehen soll man den Berg kennenlernen. Dieser Teil ist gebaut, aber nicht angeschlossen.
2. Als normales Mitglied einer Expedition kann man nicht heimgehen und sich nicht für den Gipfel melden. Ein Nein zum Auftrag hat keine Folgen.
3. Die zweite Planungsart „Selbst einteilen“ lässt sich nicht einschalten.
4. Gruppen ohne Chef planen nie gemeinsam.
5. Bei wenig Essen kehrt deine Gruppe von selbst um, obwohl im Programm steht, dass du das entscheidest.
6. Was im Basislager nicht geht, ist einfach weg. Die fertigen Begründungen sieht nie jemand.

## Funde

### F1 (Art 26, Schwere B) Lernen beim Klettern und im Vorbeigehen ist nie angeschlossen

**Was der Spieler erlebt.** Auch nach vielen Touren kennt seine Figur die Stellen direkt neben der gekletterten Route nicht. Ob jemand gern neue Routen sucht, ändert unterwegs nichts an dem, was er vom Berg lernt.

**Nachstellen.** `spiel/red5/b/gleich_bauen.sh`, dann `dotnet /home/claude/work/g/bin/Gleich.dll lernen 25` (vier Touren an Nose und Eiger, je 25 mal).

**Erwartet.** Konzept, Tabelle „Wann man was lernt (P221)“ (Zeile 5612): „Auf der Route und direkt daneben“ sofort bekannt, „Im Vorbeigehen bis 5 km“ ein Teil der sichtbaren Felder.

**Bekommen.** Die Felder der Route sind danach zu 56 bis 91 % bekannt, die direkt daneben zu 0 %.

**Ursache.** spiel/kern/Welt/Lernen.cs: `Geklettert` (Zeile 47, mit Nachbarn) und `Vorbeigehen` (Zeile 60) ruft niemand auf. BergtourGehen.cs:63 und BergtourNotfall.cs:368 benutzen `EigeneKarte.Geklettert` (EigeneKarte.cs:141), das nur die begangenen Felder einträgt. Beide Methoden liefen auch in 1.316 ganzen Spielen nie.

**Wo noch.** Verdacht, nicht gemessen: Dieselbe kurze Methode trägt alle Gefahren der begangenen Felder sicher ein, das Konzept sagt „mal Risikoeinschätzung“.

**Vorschlag.** Die beiden Lernregeln aus Lernen.cs dort aufrufen, wo heute die kurze Methode steht.

### F2 (Art 26, Schwere B) Die Rechte des einfachen Mitglieds sind nie angeschlossen

**Was der Spieler erlebt.** Ist er in einer Expedition nicht der Leiter, gibt es kein Heimgehen und kein Melden für den Gipfel. „Heute bleiben“ statt seines Auftrags geht, zählt aber beim Leiter nicht.

**Erwartet.** Konzept Zeile 3455 („Er kann ablehnen. Ohne guten Grund zählt das beim Leiter wie egoistisch gehandelt“), Zeile 3905 (sich für Gruppe oder Gipfel melden), Zeile 3910 („Wer nur Mitglied ist, kann heimgehen“).

**Nachstellen.** `grep -rn "GehHeim\|MeldetSich\|LehntAb" spiel/kern spiel/fenster` zeigt nur die Stellen, an denen die drei gebaut sind, keinen Aufruf. `GehHeim` und `MeldetSich` liefen in 1.316 ganzen Spielen nie.

**Ursache.** Leiten/ExpeditionLager.cs:223 (`GehHeim`), Leiten/ExpeditionMorgen.cs:275 (`MeldetSich`) und :282 (`LehntAb`) haben keinen Aufrufer. Die Seite (Seiten/Spiel/SpielwerteExpedition.cs, „Dein Tag“) teilt bei „heute bleiben“ nur Ruhe ein.

**Wo noch.** Weil andere nach ihrem Charakter heimgehen (ExpeditionMorgen.cs:59) und der Spieler davon ausgenommen ist, geht seine Figur nie heim.

**Vorschlag.** Drei Knöpfe auf der Expeditionsseite, „heute bleiben“ über `LehntAb` führen.

### F3 (Art 26, Schwere B) „Selbst einteilen“ lässt sich nicht einschalten

**Was der Spieler erlebt.** Er kann einzelne Leute umstellen, aber nie ganz selbst planen. Die Führung der eigenen Figur zählt immer beim Plan, und die Figur schickt von selbst Leute zum Gipfel.

**Erwartet.** Konzept, Tabelle bei P67 (Zeile 3304): „Planen lassen“ oder „Selbst einteilen“, jederzeit wechselbar.

**Nachstellen.** `grep -rn "SelbstEinteilen *=" spiel` findet nur das Laden eines Spielstands und den Zufallstest (kern.tests/Suche/Zufallslauf.cs:55). Die Oberfläche setzt den Schalter nie.

**Ursache.** Leiten/Expedition.cs:61, kein Aufrufer in Seiten.

**Wo noch.** Alle Regeln, die hinter diesem Schalter stehen (ExpeditionMorgen.cs:60, 170, 200, Expedition.cs:371), sind damit im Spiel tot.

**Vorschlag.** Den Umschalter auf die Expeditionsseite setzen.

### F4 (Art 26, Schwere B) Gruppen ohne Chef planen nie gemeinsam

**Was der Spieler erlebt.** Begleiter bringen beim Planen keine eigenen Wege und keine Einwände aus diesem Teil ein.

**Erwartet.** Konzept „Gruppen ohne Chef (P182)“ (Zeile 3354).

**Nachstellen.** `grep -rn "Gruppenplan\b" spiel/kern` findet außer der Datei selbst nur die Eigenschaft in Leiten/SpielkernLeiten.cs:27, die niemand liest. Leiten/Gruppenplan.cs: 33 von 33 Zeilen nie gelaufen.

**Wo noch.** Ebenfalls ohne Aufrufer: `Umplanen.Aenderungen` (Plan ändern, P183). Ob andere Teile der Seiten einzelne Einwände ersetzen, ist nicht geprüft.

**Vorschlag.** Beim Planen mit mehreren anschließen oder im Konzept als „noch nicht im Prototyp“ kennzeichnen.

### F5 (Art 19, Schwere B) Die Gruppe des Spielers kehrt ohne Frage um

**Was der Spieler erlebt.** Er spielt mit „selbst entscheiden“. Reicht das Essen nicht für Gipfel und Rückweg, dreht die Seilschaft um, ohne ihn zu fragen.

**Nachstellen.** `dotnet /home/claude/work/g/bin/Gleich.dll aus 8` (alle mit halber Tagesration Vorrat, Spielweise selbst). Nose 1963, Nose 1975 und Eiger Nordwand: 24 von 24 Touren kehren so um. Nachgewiesen mit einer Meldung in einer Kopie an Entscheiden/Bergtour.cs:164.

**Erwartet.** Der Kommentar direkt an der Regel: „Der Spieler entscheidet das selbst.“

**Ursache.** Entscheiden/BergtourSchlafen.cs `Aus` (Zeile 70) fragt nirgends nach dem Spieler, Bergtour.cs:164 ruft direkt `KehreUm`.

**Wo noch.** Die Regel gilt auch bei einem Toten oder bei Lungenentzündung in der Gruppe (dieselbe Zeile, nicht eigens nachgestellt).

**Vorschlag.** Wird der Spieler gefragt (FragtSpieler), als Frage mit Rat stellen, sonst wie bisher.

**Verwandt.** Leiten/ExpeditionTag.cs:318 sagt, mit Spieler gehe die Gruppe wie bisher, „seine Wahl kommt erst später“. Eine spätere Wahl gibt es nicht. Ein Gipfelteam mit der Spielerfigur nimmt nie die schnelle Art (Verdacht für die Wirkung, sie ist auch sonst sehr selten: 2 mal in 100 Expeditionen).

### F6 (Art 18, Schwere B) Was nicht geht, verschwindet ohne Grund

**Was der Spieler erlebt.** Trainieren, reden, erkunden und so weiter stehen mal da und mal nicht. Warum, erfährt er nie.

**Erwartet.** Konzept Zeile 20928: „Was nicht geht, sagt warum. Der Knopf ist grau und nennt den Grund.“

**Nachstellen.** In texte/de.json stehen 14 Sätze `expedition.grund_…` („Dafür fehlt die Kraft.“). Seiten/Spiel/SpielwerteExpedition.cs:228 behält nur, was geht (`KannHeute(…) == Lagergrund.Geht`). Keine Seite ruft den Text zum Grund ab.

**Wo noch.** Ausschauen am Berg (SpielwerteExpedition.cs:72, Gründe „kein Essen“, „kein Platz“, „nichts Neues“). Die zehn Gründe, warum ein Kletterversuch nicht geht (Bewegung/Bewegungstexte.cs), werden nie abgerufen. Richtig gemacht ist nur „keine Trittleitern“ (Szenen/Szenenfolge.cs:316).

**Vorschlag.** Alle Wahlen zeigen, die nicht möglichen grau mit dem vorhandenen Satz.

### F7 (Art 26, Schwere C) Die Seite eines Grenzbergs wählt nie die Rettung

**Nachstellen.** `LandDerSeite` (Notfall/SpielkernNotfall.cs:25) wird nur beim Laden gesetzt. Der Ersatz in Notfall/Notfallregeln.cs:95 griff 9.855 von 9.855 mal. Damit gilt an jedem Grenzberg das erste Land der Karte.

**Wo noch.** Die Träger bekommen die Seite (SpielwerteExpedition.cs), die Rettung nicht. Wie sehr sich die Rettung je Seite unterscheidet, ist nicht gemessen.

**Vorschlag.** Beim Wählen der Route die Seite mitgeben.

## Messungen

### Was in ganzen Spielen nie läuft (Art 26)

1.316 ganze Spiele über die Brücke mit Zeilenmessung: 800 Touren (`ganze --ab 0 --zahl 400`, `--ab 400`), 316 Karten (`ganze-karten`), 200 Abenteuer (`ganze-abenteuer`). Ohne Karriere und Kindheit: 17.446 Zeilen, davon 2.769 nie (15,9 %). Zusammengelegt mit `python3 -I spiel/red5/b/abdeckung.py <Messdateien>`, Aufrufer mit `verweise.py`.

Kein Fund: Der Anmarsch (Leiten/Marsch.cs, 110 Zeilen, nie gelaufen) ist laut Konzept nicht Teil des Prototyps.

Grenze dieser Messung: Die Testspiele klicken zufällig. „Nie gelaufen“ allein ist kein Beweis, darum steht bei jedem Fund zusätzlich der fehlende Aufruf.

### Ersatzwerte und Fänge (Art 5)

In einer Kopie zählt jede Stelle, wie oft sie erreicht wird und wie oft der Ersatz greift (`spiel/red5/b/zaehler_bauen.sh`, `zaehler_auswerten.py`). Gleiche 1.316 Spiele.

| | Stellen |
|---|---|
| Ersatzwerte, mindestens einmal gegriffen | 617 |
| Ersatzwerte, erreicht, nie gegriffen | 318 |
| Ersatzwerte, nie erreicht | 280 |
| Fänge (catch), in keinem Spiel ausgelöst | 57 von 57 |

14 Stellen konnte die Zählung nicht einbauen. Die allermeisten oft greifenden Ersatzwerte heißen „noch nichts da“ (leere Liste, noch kein Eintrag). Zwei ersetzen eine echte Angabe: die Seite des Grenzbergs (F7) und die Aufbruchzeit fremder Teams (Teams/SpielkernTeams.cs:134, 1.406 von 3.121 mal 7 Uhr, begründet im Kommentar, weil es sich an einem Tag nicht ausgeht).

Still wären, falls sie je auslösen: eine kaputte Abenteuerkarte fehlt ohne Meldung in der Auswahl (SpielwerteAbenteuer.cs:76, Verdacht, nicht ausgelöst), eine unlesbare Ortsnamenliste (Reiseziele.cs:56) und ein unlesbarer Stand bei der Suche nach der gespeicherten Tour (SpielkernSeiten.cs:43).

### Annahmen und Schalter (Art 19)

250 Zeilen mit „ANNAHME“ außerhalb von Karriere und Kindheit, Liste in spiel/red5/b/annahmen.tsv, dazu Annahmen in neun Datendateien.

| Schalter | Stand | Passt zur Umgebung |
|---|---|---|
| Hobbygruppen (SpielkernTeams.cs:19) | an, beim Nachholen kurz aus | ja |
| Firmenteams (SpielkernTeams.cs:202) | an | ja |
| Erst einen anderen Weg (BergtourEntscheiden.cs:353) | an, nur Tests schalten aus | ja |
| Funk, Schlitten (Abenteuer) | Wahl des Spielers | ja |
| Endgültiger Tod | an, wählbar | ja |
| Selbst einteilen | immer aus, nicht wählbar | nein, F3 |
| Seite des Grenzbergs | nie gesetzt | nein, F7 |

### Ablehnungen (Art 18)

| Ablehnung | Grund sichtbar |
|---|---|
| Haken ohne Trittleitern | ja, grau mit Satz |
| Team nicht vollständig beim Start | ja |
| 13 Gründe im Basislager | nein, F6 |
| Ausschauen am Berg (3 Gründe) | nein, F6 |
| 9 Gründe, warum ein Kletterversuch nicht geht | nein, F6 |
| Heimgehen (5 Gründe), Melden für den Gipfel (4 Gründe) | nie, F2 |

Ob eine Abstufung besser wäre als ein Verbot, ist noch nicht je Fall mit Läufen knapp davor und dahinter geprüft.

## Stand je Art

| Art | Versucht | Gefunden |
|---|---|---|
| 5 Stilles Ausweichen | 1.272 Stellen in 1.316 Spielen gezählt | kein Fang löst aus, ein Ersatz verdeckt eine fehlende Angabe (F7) |
| 18 Harte Sperre | Ablehnungsgründe im Kern durchgesehen | F6 |
| 19 Versteckt eingeschaltet | 7 Schalter, 250 Annahmen aufgelistet, die mit Vorbehalt zum Spieler gelesen | F5, sonst noch offen |
| 26 Nie angeschlossen | Zeilenmessung über 1.316 Spiele, Aufrufer gesucht | F1, F2, F3, F4, F7 |
| 32 Zwei Regeln widersprechen sich | noch offen | noch offen |

## Nicht geprüft

Bisher nicht: die übrigen Annahmen einzeln gegen das Verhalten, Art 32, die Frage „besser Abstufung“, jede Wahl aus dem Konzept mit Gegenlauf.
