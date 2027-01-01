# Bericht FIX-14 Teil A, Seiten und Speichern (Chat S6, 01.01.2027)

Fehlerliste `BERICHT_REDPROTO.md`, Schlussbericht von Prüfer 9 und die Nacharbeit zu WM-SEITEN Teil D. Feste Prüfungen in `kern.tests/Fix14/`, Bilder mit langen Namen und vielen Leuten macht `probe_fix14.py`.

## Zuerst

| Punkt | Ergebnis |
|---|---|
| 70 | Behoben. Beim Anlegen der Kindheitsfigur ist das Team noch leer, und genau das wurde beim Laden abgelehnt. Alle vier Seiten vor der Tour sind nachgerechnet |
| 5 | Behoben. Der Bericht wird am Ende der Tour einmal festgeschrieben, was danach geschieht, ändert ihn nicht mehr. Das gilt auch nach dem Speichern und Laden |

## Bericht am Ende

| Punkt | Ergebnis |
|---|---|
| 6 | Behoben. Unfall, Rettung und Hilfe für andere haben eigene Zeilen, der Ausgang heißt auch „gerettet“ oder „verletzt umgekehrt“ |
| 7 | Behoben. Die Verletzungen der Toten zählen mit, bei Tour, Expedition und Abenteuer nach derselben Regel |
| 8 | Behoben. Kurz vor Mitternacht steht der richtige Tag da |
| 9 | Gestrichen, tritt nicht mehr auf. Rastplätze zählen seit FIX-13 mit. An 16 Touren nach jeder Entscheidung verglichen, der Bericht lag nie unter dem, was zu sehen war. Die Prüfung bleibt |
| 52 | Behoben. Alle gespeicherten Sätze von Bericht und Tagebuch wechseln mit Sprache und Einheiten |
| Fund 57 | Behoben. Wer ein Fenster schließt oder lädt, findet die Seite dahinter mit allen Wörtern und mit seiner gewählten Route wieder |
| Fund 60 | Behoben. Am höchsten Punkt steht kein Haken mehr, wenn es nicht der Gipfel war |
| Fund 61 | Behoben. Auch in den Namen der Lager steht die Höhe in Fuß, wenn man Fuß gewählt hat |

## Laden und Speichern

| Punkt | Ergebnis |
|---|---|
| 72 | Behoben. „Für später speichern“ legt die Route sofort im Spielstand ab |
| 73 | Behoben. Die Antwort beim Versorgen wird mitgespeichert |
| 75 | Behoben. Der Grund, warum es keinen Plan mit Lagern gibt, bleibt nach dem Laden derselbe |
| 76 | Behoben. Der Satz zur Sturmnacht bleibt nach dem Laden |
| 77 | Gestrichen. Seit jede Figur ihren eigenen Spielstand hat, gibt es die falsche Meldung nicht mehr, geprüft |
| 78 | Behoben. „Beenden“ fragt auch zwischen zwei Touren der Kindheit nach |
| 79 | Behoben, soweit etwas verloren ging. Die gewählte Route kommt wieder. Man landet weiter auf der Hauptseite statt im offenen Fenster, siehe Frage 1 |
| 80 | Behoben. Ein leerer Spielstand sagt jetzt, dass nichts darin ist |
| 81 | Behoben. Statt Rechnertext steht ein verständlicher Satz da, auch beim Laden, bei den Einstellungen und beim Start |
| 82 | Bleibt, wie in der Liste vorgeschlagen |
| 83 | Behoben. In der Liste der Spielstände steht kein falsches Jahr mehr |

## Bedienung und Anzeige

| Punkt | Ergebnis |
|---|---|
| 28 | Behoben. Zwei schnelle Klicks auf dieselbe Stelle sind eine Entscheidung. Pfeile und „Rückgängig“ darf man weiter schnell drücken |
| 55 | Behoben. „back (slight), fingers (slight)“ |
| 58 | Behoben. Die Wetterwörter haben Abstand und passen in ihre Spalte |
| 60 | Behoben. Das Feld nahm den Namen der Figur, jetzt hat die Route ihren eigenen |
| 91 | Behoben. Der Zustieg zählt unterwegs nicht mehr zur eigenen Linie |
| 93 | Behoben. Der linke Pfeil geht in jeder Zeile zurück |
| 94 | Behoben. Solo bleibt gewählt, wenn man durch die Stile blättert |
| 95 | Behoben. Was weitergeht, läuft unten aus und hat einen Balken. Bei mehreren Zielen steht oben je Ziel eine Zeile, ein Druck springt hin |
| 96 | Behoben. Höhenbild und Team haben einen Mindestplatz |
| 97 | Behoben. Namen und Zustände brechen um, statt zu verschwinden, die Schilder der Lager halten Abstand |
| 98 | Behoben. Lange Warnungen brechen im Knopf um |
| 99 | Behoben. Kurze Überschrift, darunter je Grund eine Zeile mit den Namen |
| 100 | Behoben. Lange Namen passen ins Rollenfenster und in die Knöpfe |
| 101 | Behoben. Der Umschalter und der Knopf zum Einteilen stehen oben im Kasten vom Team |
| 102 | Behoben. Beim Packen, im Wochenplan, beim Zeichnen und bei den Eigenschaften ist der Knopf grau, wenn er nichts tut, und der Grund steht dabei |
| 104 | Behoben. Alle Gesichter in der Planung, Rollen mit Namen, ein Satz bei „Ganze Tour“ und „Am Berg“, wenn es nichts gibt, und im Bericht ist die Zeile unter dem Bild ganz zu lesen |

## Merkliste, Sprache, Nacharbeit zu Teil D

| Punkt | Ergebnis |
|---|---|
| Merkliste 59 | Erledigt. Am Buch schreibt nur, wer einen laufenden Vertrag hat. Im Prototyp gibt es die Aufgabe deshalb nicht |
| Deutsch | In der Sprachwahl ausgeblendet, auch wer es schon eingestellt hatte, bekommt Englisch. Gelöscht ist nichts. Schalter `MM_DEUTSCH=1`, die Stelle steht in `kern/Einstellungen.cs` |
| D1 | Behoben. Zuhause und „Lead an expedition“ zeigen alle Zeilen |
| D2 | Behoben. Die Überschrift passt zur Meldung (Rekordzeit, höher als alle vorher, Altersrekord). Von einem Berg steht im Monat höchstens eine gewöhnliche Tour und eine Rekordzeit in der Zeitung. Schon gedruckte Ausgaben bleiben, wie sie sind |
| D3 | Behoben. Frauen bekommen statt des Huts eine Mütze, auch zur Auswahl steht er nicht |
| D4 | Die Rechnung stimmt mit dem Konzept (wer schon 1.000 m höher war, hat eine lockere Tour), nur das Wort war falsch. Jetzt steht „below your best“ statt „easy for you“. Siehe Frage 2 |
| D5 | Behoben. Der Monat in Einladungen und Fragen wechselt mit der Sprache. Alte Nachrichten behalten ihren Text |

## Fragen mit Vorschlag

1. **Nach dem Laden auf der Hauptseite statt im offenen Fenster.** Man verliert nichts, muss das Fenster nur neu öffnen. Vorschlag: so lassen.
2. **Die Eiger-Nordwand zählt als lockere Tour, weil die Figur schon 1.000 m höher war.** So steht es im Konzept, auch wenn die Wand viel schwerer ist als alles, was sie bisher geklettert hat. Dann wird sie davon kaum besser. Vorschlag: Die 1.000 m gelten nur, wenn die Route nicht schwerer ist als das Schwerste, was er schon geschafft hat. Nicht eingebaut, es ändert das Lernen.

## Was nicht hierher gehört

- `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei` und `BasislagerTests.Ein_kleineres_Ziel` sind rot, beide nicht durch diesen Auftrag (Texte und Wege der Expedition). Gehört zu S4c und S4e.

## Prüfungen

- Alle betroffenen Prüfungen einzeln gelaufen und grün: FIX-14, FIX-13, Spielstände, Kindheit, Abenteuer, Karriere, Leute, Lebensseiten, Zeitung, Einladungen, Texte, Brücke. Rot sind nur die zwei oben genannten, sie waren es auch ohne diesen Auftrag. Einen Gesamtlauf gab es nicht.
- Über die echten Knöpfe geklickt, Deutsch und Englisch: Anlegen bis Laden (`durchklicken`), El Capitan bis zum Bericht und Everest in kleiner Größe (`fotos_tour_de_1280`), der World Mode (`wm_welt`) und die übertriebenen Bilder (`fix14_bilder`, `fix14_berg`, `fix14_bericht`). Der Lauf am Everest brach ganz am Ende ab, weil dem Rechner der Speicher ausging, bis dahin war alles in Ordnung.
