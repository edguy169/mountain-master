# Bericht TEXTE 1: alle Texte am Berg (02.01.2027)

Auftrag vom 01.01.2027, 23:08 Uhr, alle sechs Abschnitte in einem Zug. **Alle Abschnitte sind fertig**, Englisch und Deutsch, jede Sprache für sich geschrieben. Kein alter Satz ist mehr übrig.

## 1. Was da ist

| Abschnitt | Ereignisse | Fassungen |
|---|---|---|
| Unfälle und Rettung | 119 | 1048 |
| Gelände und Wetter | 87 | 811 |
| Körper, Kopf und Entscheidungen | 54 | 548 |
| Gipfel und andere Teams | 30 | 224 |
| Lager und Expedition | 72 | 557 |
| Abenteuer | 72 | 583 |
| **Zusammen** | **434** | **3771 je Sprache** |

Das Deutsche für die Abenteuer gab es vorher nicht, die Datei `spiel/texte/abenteuer.de.json` ist neu. Die neun Ereignisse, die still warteten, bis es einen Text gibt, werden jetzt erzählt.

## 2. Was sich beim Lesen wiederholt hat und geändert wurde

Gelesen wurden ganze Touren am Eiger (Nordwand und Westflanke) und an der Nose, in beiden Sprachen, mit ein bis vier Leuten. Dazu wurden 138 Touren durchgezählt, welcher Satz in wie vielen davon steht, und nach der Überarbeitung noch einmal 112.

| Gefunden | Geändert |
|---|---|
| „Die nächste Länge hat 85 m ...“ stand in fast jeder Tour, in der es schwer wurde (70 von 72) | Acht neue Fassungen mit gleichem Gewicht, jetzt 19 von 52 |
| Das Ende der Tour klang fast immer gleich | Je nach Ausgang drei bis vier statt einer Fassung |
| Rückkehr ohne Gipfel immer mit demselben Satz (56 von 60) | Vier Fassungen, jetzt 19 von 55 |
| Die Dohle und die Sardinendose bei fast jeder ersten Rast | 15 neue Rasten |
| „Du bist oben“ nach einer schweren Stelle klang wie der Gipfel | Heißt jetzt „geschafft“ oder „darüber hinweg“ |
| „Das hat 480 Minuten gedauert“ | Minuten nur noch bis drei Stunden |
| Sonne am Wandkopf um 3 Uhr früh | Nur noch am Morgen |
| „Den Schuh auszuziehen braucht zwei Pausen“ auf 3.370 m | Nur noch in großer Höhe |
| Sätze mit Seil oder Zelt, auch wenn keines dabei ist | 23 Sätze haben jetzt die Bedingung |
| Wetterbericht und Radio auf einer Bergtour ohne Radio (Wunsch von 5G) | Die Sätze zu `wetter_angesagt` reden nur noch mit Radio vom Radio |
| Süddeutsche Wörter, Vergleiche und Pointen | Herausgenommen |

**Warum ein Satz so oft kommt:** Das Spiel nimmt zuerst die Fassung, die am genauesten passt. Steht bei einem Ereignis nur eine genaue, kommt sie in jeder Tour. Wer später Sätze ergänzt, sollte eine genaue Fassung nie allein stehen lassen.

## 3. Ein Fehler im Spiel, gleich behoben

**Der Spieler las seinen eigenen Namen wie den eines Fremden.** War er es, der vorstieg, half oder abgelöst wurde, stand da „Hier steigt Tomaž vor, und du passt am Seil gut auf“, und Tomaž war er selbst. Ebenso „Franco schickt dich mit Franco los“. Jetzt nennt ein Satz niemanden, der der Spieler selbst oder schon die Hauptperson des Satzes ist. Das Spiel nimmt dann eine Fassung ohne Namen. An den Regeln ändert sich nichts.

Ebenso behoben: Die Antworten des Leiters, wenn man sich für den Gipfel meldet (`melden_ja`, `melden_nein`), waren für die falsche Person eingetragen und konnten nie erscheinen.

## 4. Geändert außerhalb der Texte

| Datei | Was |
|---|---|
| `kern/Entscheiden/Bergangaben.cs`, `kern/Szenen/Erzaehler.cs`, `kern/Abenteuer/Abenteuererzaehler.cs` | Der eigene Name fällt weg, siehe 3 |
| `kern/Bergtexte.cs` | Im Abenteuer dürfen Fürwörter (er, sie, ihm) im Deutschen an anderer Stelle stehen als im Englischen, wie schon am Berg |
| `kern/Entscheiden/Bergereignis.cs` | Liste der Ereignisse ohne Text ist leer |
| `daten/ereignisliste.json` | Person bei `melden_ja` und `melden_nein` |
| `kern.tests` | Vier Prüfungen an die neuen Sätze angepasst: Fix14 sucht Wettersätze in neuer Wortwahl, die Namensprüfung erwartet jetzt deutsche Sätze, die Abenteuerprüfung erlaubt Fürwörter, die Werteliste kennt Werte, die das Spiel mitgibt, die Prüfung aber übersah |

## 5. Was fehlt oder auffiel

1. **Zahlen auf Deutsch** stehen mit Komma statt Punkt („2,250 m“). Das macht das Spiel beim Ausgeben, nicht der Text. Vorschlag: im Deutschen Punkt.
2. **„Seit Stunden bist du auf derselben Höhe“** und die Sätze daneben kommen aus der allgemeinen Textdatei und sind noch im alten Ton. Sie standen nicht in diesem Auftrag. Vorschlag: im nächsten Textpaket mitmachen.
3. Nach dem Trennen steht „allein weiter“ vor dem Ausmachen des Treffpunkts. Die Reihenfolge bestimmt das Spiel. Vorschlag: umdrehen.
4. Der Spieler ist es, der vorsteigt oder hilft: Dafür gibt es jetzt nur Fassungen ohne Namen. Vorschlag: Das Spiel gibt mit, dass er es war, dann lassen sich eigene Sätze schreiben („Du hast ihn am Seil gehalten“).
5. `noch` (wie viele Zelte noch stehen) kommt als Wort, mit „mindestens“ lässt es sich nicht abfragen. „Zu dritt“ kann der Text nicht bilden.
6. `zelt_eng` und `zelt_freunde` melden immer nur den einen als Hauptperson. Ist der Spieler der andere, liest er es aus fremder Sicht.

## 6. Was hier nicht zu prüfen war

Die Karten für Everest, Wadi Rum und die Abenteuer liegen nicht in diesem Projekt. Darum konnte **keine ganze Expedition am Everest und kein ganzes Abenteuer gelesen werden**. Von einer Expedition gab es nur die kurze Probe aus den Prüfungen. Für die Abenteuer wurde nachgerechnet, dass jedes Ereignis in jeder Gegend mindestens zwei Sätze ohne Bergwörter hat (bei Krankheiten mindestens einen). Vorschlag: Ein Chat, der die Karten hat, lässt `AbenteuertexteTests`, `SzenenTests` und `SaetzeTests` laufen und liest je eine ganze Fahrt.

## 7. Prüfungen

Grün: `BergtexteTests` 13, `TextwerteTests` 11, `AbenteuertexteTests` 3, `TexteTests`, `Fix14TexteTests` 7, `SzenenTests` 18, `ExpeditionNotTests` 9. Was Karten von Everest, Wadi Rum oder Abenteuern braucht, fällt hier aus.

Rot und **schon vor diesem Auftrag rot** (am alten Stand nachgeprüft), nicht von den Texten: `SaetzeTests.F75` (eine Route lässt sich nicht einstellen) und `SaetzeTests.F34_F126` (bricht ab, bevor das Abenteuer losgeht, wohl wegen der fehlenden Karten).

## 8. Zu entscheiden

Nichts Dringendes. Die Vorschläge stehen in Abschnitt 5, gebaut ist davon nichts.
