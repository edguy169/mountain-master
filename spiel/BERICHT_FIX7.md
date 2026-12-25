# FIX-7, Reste aus RED-C und dem Wetter (S4c, 25.12.2026)

Alle sechs Punkte sind erledigt. Für die zwölf Stellen gibt es jetzt je eine Prüfung in `kern.tests/Suche/Luecken2Tests.cs`. In Nepal schneit es im Juli an 97 % der Tage (gemessen in Kathmandu 96), ein Teil des Sommerregens ist nach zwei bis drei Stunden vorbei, und die Grenze für harten Firn folgt der neuen Temperatur. Fünf Fragen mit Vorschlag stehen unten.

## 1. Die zwölf Prüfungen

Jede Stelle habe ich so verdreht, wie es in `BERICHT_RED2_C.md` steht. Alle zwölf Prüfungen wurden rot. Danach ist die Verdrehung wieder zurückgenommen, und alle sind grün. Ob inzwischen auch eine ältere Prüfung eine davon bemerkt, habe ich nicht nachgesehen, jede Stelle hat jetzt ihre eigene.

| Nr. | Was geprüft wird | Prüfung |
|---|---|---|
| 12 | Wer oben mit Flasche geht, verbraucht sie, beim halben Weg halb so viel | `L12` |
| 14 | Von einem zerstörten Lager bleiben ein Fünftel Material, drei Zehntel Essen und die Hälfte der Flaschen | `L14` |
| 15 | Nach dem Leiter führt der beste Kletterer, ein Hochträger erst, wenn kein Kletterer mehr da ist | `L15` |
| 19 | Je 50 cm Schnee geht jedes verlassene Zelt eine Stufe kaputt | `L19` |
| 31 | Auch Retter können verunglücken, dann kommt an dem Tag niemand mehr | `L31` |
| 34 | Weitererzählt ist alles eine Stufe ungenauer, über zwei Ecken zwei Stufen | `L34` |
| 38 | Der Weg zum Verletzten kostet die Helfer genau die Kraft, die er kostet | `L38` |
| 39 | Nach dem 1., 3. und 6. Fehlversuch wird wieder gefragt, dazwischen nicht | `L39` |
| 42 | Jeder Tote steht mit Namen und Ursache im Bericht | `L42` |
| 43 | Dasselbe steht im Lager erst nach drei Tagen wieder da | `L43` |
| 47 | Was auf dem Anmarsch verloren geht, fehlt im Basislager | `L47` |
| 49 | Gehen sie doch nicht zum Gipfel, liegen alle Flaschen wieder im Lager | `L49` |

## 2. Die acht Vermutungen

| Nr. | Ergebnis |
|---|---|
| 1 Heimweg, solange jemand oben ist | **Behoben.** Der Rückmarsch beginnt erst, wenn alle unten sind. Ruft eine Seite ihn zu früh auf, kommt eine klare Meldung, und nichts ändert sich. Prüfung `V1` |
| 4 Überspringen sagt immer Ja | **Behoben.** Der Kletterer wägt ab wie jeder andere Leiter, ob er hilft oder zusammen weitergeht. In der Prüfung hilft ein neutraler Mensch, ein Egoist nicht. Prüfung `V4` |
| 2 Meldung doppelt nach dem Laden | Stimmt. Nach dem Laden kann „Schlange an der Engstelle“ oder „jemand ist über euch“ ein zweites Mal kommen. An der Tour ändert es nichts. So lassen |
| 3 Meldung fehlt am Tag des Ladens | Stimmt. Es geht nur um den Satz, dass andere Teams zu sehen sind. Am nächsten Tag kommt er wieder. So lassen |
| 5 Auf eigene Faust aus dem vorletzten Lager | Kein Fehler, das Konzept erlaubt es (P178, „in einem der oberen Lager oder auf dem Weg dorthin“). Ungenau ist nur, dass der Weg vom vorletzten ins letzte Lager dabei keine Kraft und Zeit kostet. Kleinigkeit für S4e |
| 6 Erkundung mit leerer Liste | Stimmt, kann aber nicht vorkommen. Die einzige Seite, die es aufruft, schickt immer den Spieler mit |
| 7 Von Hand veränderter Spielstand | Stimmt, passiert nur, wenn jemand die Datei selbst umschreibt. So lassen |
| 8 Mut beim Anmarsch | Stimmt, macht höchstens beim Anmarsch einen kleinen Unterschied, und nur, wenn sich die Führung des Leiters unterwegs ändert. So lassen |

## 3. Bhutan

Hochträger in Bhutan kommen jetzt aus Nepal, und die Expedition bricht nicht mehr ab. Bhutanische Kletterer kennt das Spiel nicht, auch keine Namen. Beim Prüfen aller Berge der Liste fiel noch ein Fall auf: Am Roraima (Guyana, Venezuela, Brasilien) brach es genauso ab. Dort kommt jetzt einfach niemand. Siehe Fragen 1 und 2.

## 4. Monsun in Nepal

Im Monsun schneit es jetzt auch in guten Phasen fast jeden Nachmittag oder Abend zwei bis drei Stunden leicht, rund 1 cm. Dafür fällt an den schlechten Tagen etwas weniger. Der Morgen bleibt in guten Phasen trocken. Wind und Dauer der Phasen sind gleich geblieben.

Alle zwölf Gebiete Nepals auf 6.500 m, Tage mit Niederschlag und Menge im Monat:

| | Mai | Juni | Juli | August | September | Oktober |
|---|---|---|---|---|---|---|
| Tage vorher | 48 % | 66 % | 76 % | 75 % | 65 % | 38 % |
| Tage jetzt | 48 % | 87 % | 97 % | 97 % | 86 % | 38 % |
| Menge vorher | 84 cm | 172 cm | 248 cm | 223 cm | 162 cm | 47 cm |
| Menge jetzt | 84 cm | 168 cm | 245 cm | 220 cm | 159 cm | 47 cm |

- Die 63 % aus dem Bericht FIX-W waren überschlagen. Tag für Tag gezählt waren es im Juli vorher 76 %.
- Gemessen ist nur der Juli. Juni, August und September sind nach der Regenmenge geschätzt.
- Ganz trockene Tage gibt es am Everest im Juli fast keine mehr (vorher 25 %, jetzt 2 %).
- Die Zeit der Expeditionen im Frühling und Herbst ist unverändert.

## 5. Kurze Schauer

Im Sommer dauert die Hälfte des Regens nur zwei bis drei Stunden, Gewitterregen immer. Davor und danach ist es trocken, und der Fels trocknet gleich wieder. Zwei Schauer hintereinander zählen nicht als Dauerregen. Zahl der Regentage und Menge sind genau gleich.

| Eiger im Juli | Vorher | Jetzt |
|---|---|---|
| Regentage auf 2.000 m | 59 % | 59 % |
| Stunden Regen an einem Regentag, 2.000 m | 18 | 12 |
| Stunden Regen an einem Regentag, 3.000 m | 16 | 10 |
| Durchnässt nach zehn Stunden draußen, 2.000 m | 46 % | 46 % |

Die letzte Zeile ändert sich nicht, weil man schon nach zwei Stunden Regen ganz nass ist. Man ist aber schneller wieder trocken und hat danach mehr trockene Stunden.

## 6. Harter Firn

Die Schneegrenze je Monat kommt jetzt aus derselben Temperatur wie das Wetter. In den 69 Gebieten mit gemessenen Werten am Boden verschiebt sie sich, sonst kommt dasselbe heraus wie vorher. Beispiele, die Grenze im Sommer habe ich hier zum Vergleich angenommen:

| Gebiet | Sommer | April vorher | April jetzt | Oktober vorher | Oktober jetzt |
|---|---|---|---|---|---|
| Alaska | 2.100 m | 590 m | 300 m | 1.020 m | 40 m |
| Japan | 3.100 m | 1.680 m | 890 m | 2.080 m | 1.520 m |
| Schottland | 1.500 m | 60 m | 20 m | 470 m | 360 m |

An Eiger, Everest und im Yosemite ändert sich nichts, dort gibt es keine gemessenen Bodenwerte.

## Je 1.000 Touren vorher und nachher, auf demselben Stand

| Tour | Oben | Gar nicht los | Touren mit Toten |
|---|---|---|---|
| Nordwand, Können 6 | 2 / 5 | 24 / 24 | 84 / 99 |
| Nordwand, Können 4 | 0 / 0 | 193 / 113 | 9 / 11 |
| Westflanke, Können 4 | 413 / 557 | 461 / 272 | 12 / 12 |
| Westflanke, Können 2 | 0 / 0 | 1.000 / 1.000 | 0 / 0 |
| The Nose 1963, Können 6 | 952 / 954 | 0 / 0 | 4 / 5 |
| The Nose 1963, Können 4 | 23 / 27 | 0 / 0 | 12 / 12 |
| The Nose 1975, Können 6 | 968 / 971 | 0 / 0 | 4 / 4 |
| The Nose 1975, Können 4 | 358 / 359 | 0 / 0 | 7 / 7 |

Am Eiger gehen mehr Leute los, und an der Westflanke kommen deshalb mehr hinauf. Vorher blieben viele bei gutem Wetter unten, weil es ihnen zu gefährlich war. Bei gutem Wetter hat sich nur der Fels geändert, er ist nach einem Schauer schneller trocken. 84 und 99 an der Nordwand liegen im Rahmen des Zufalls. Dass dort mit Können 6 fast niemand hinaufkommt, war schon vorher so und gehört zum Eichen.

## Annahmen

1. Sommer sind die drei wärmsten Monate, im Süden also Dezember bis Februar. In den Tropen ist immer Sommer.
2. In einer Sturmphase regnet es durch.
3. Bei einem Gewitter bleibt die Gefahr durch Blitze acht Stunden, auch wenn der Regen kürzer ist.
4. Abenteuer rechnen in Schritten von acht Stunden. Dort wird man von einem Schauer nur nass, wenn er mitten in diese Zeit fällt, dann aber richtig. Im Mittel kommt dasselbe heraus. Für Flüsse, Sicht und Regenlager zählt der Regen weiter die ganzen acht Stunden.

## Fragen mit Vorschlag

1. **Woher kommen Hochträger in Bhutan?** Vorschlag: aus Nepal, so wie die Spitzenleute im ganzen Himalaya. So ist es eingebaut.
2. **Gibt es am Roraima Hochträger?** Das ist ein 2.800 m hoher Tafelberg im Urwald. Vorschlag: nein. So ist es eingebaut.
3. **Wie viel vom Sommerregen soll kurz sein?** Messwerte habe ich dafür nicht. Vorschlag: die Hälfte, Gewitterregen immer. So ist es eingebaut.
4. **Soll der Monsun auch in Bhutan und Nordindien so kommen?** Der Auftrag nennt nur Nepal. In Bhutan ist es derselbe Monsun. Vorschlag: Bhutan genauso, Nordindien erst, wenn dort jemand Messwerte nachsieht. Noch nicht eingebaut.
5. **Ist es in Ordnung, dass es im Juli am Everest fast keinen ganz trockenen Tag gibt?** Klettern geht trotzdem, morgens ist es an guten Tagen klar. Vorschlag: so lassen.

## Prüfungen

Ein Gesamtlauf in Teilen über alle 87 Prüfklassen. 706 Prüfungen waren grün, 11 rot, keine davon wegen des neuen Wetters. Neun waren schon vor meiner ersten Änderung rot (Stand `18469670`), die anderen zwei vor der Wetteränderung (Stand `26e8f592`). Das ist aus ihnen geworden:

| Prüfung | Ursache | Stand jetzt |
|---|---|---|
| Welt der Karriere über zwei Jahre | **Echter Absturz.** Weigerte sich in einer fernen Tour einer, und es gab an der Stelle gerade kein Zurück, brach das Spiel ab. Jetzt bleiben sie zusammen und nehmen das Ungefährlichste (`Entscheidung.Aufloesen`), mit eigener Prüfung | Behoben |
| Schmerztabletten, Länge am Trugberg, drei Prüfungen zu mehreren Teams | Die Prüfungen verließen sich auf bestimmte Zufälle oder alte Routen | Berichtigt, grün |
| Lasten werden abgelegt (`Fix5bTests`) | Seit den neuen Werten für den Everest legt in den sechs Läufen niemand mehr Last ab | Offen, S4e |
| Japaner Direttissima und Mittellegigrat (`TeamTests`) | Seit die Routen am Eiger neu gerechnet sind, passt die erwartete Schwierigkeit nicht mehr. Für die Direttissima wird jetzt Können 8 und 7 statt 7 verlangt, für den Mittellegigrat 4 statt 5 | Offen, Kartenbau oder Betreuer |
| Tour und Karriere nebeneinander (`SpielstaendeTests`) | Die Rollen im Team (S6 Nachträge) stehen nach dem Laden im Spielstand und vorher nicht | Offen, S6 |
| Klick in der Bergansicht und tausende zufällige Klicks (`BergansichtTests`, `SeitenTests`) | Zu langsam, einzelne Klicks brauchen 0,4 bis 0,6 statt höchstens 0,2 Sekunden, vor allem Linien vorschlagen | Offen, S6 |

Die Prüfungen zu FIX-7, zum Wetter und zur Ferne sind grün, die zu FIX-7 und zum Wetter auch nach dem Zusammenführen mit S4e und S6. Die 1.000 Touren liefen vor diesem Zusammenführen.

Die Wetterrechnung in Python (`verfahren/spiel/wetter.py`) ist genauso geändert. Beide geben in allen Gebieten dasselbe Wetter. Die Monsunwerte rechnet `werkzeug/monsun.py`.

## Für andere Chats

- **S6:** `BeginneRueckmarsch` geht erst, wenn die Expedition zu Ende ist und niemand mehr oben ist, sonst kommt ein Fehler.
- **S4e:** In `kern/Leiten` ist nur diese eine Abfrage dazugekommen. In `kern/Koerper` fragt nur `Umgebung.Von` jetzt nach der Stunde des Schauers.
- **Alle:** `Wetter.Um` gibt das Wetter zur Stunde. `Wetter.Schritt` gibt die ganzen acht Stunden, mit `NassVon` und `NassBis`.

## Abnahme durch den Betreuer (25.12.2026)

Angenommen, Fragen 1, 2, 3 und 5 wie eingebaut. Frage 4: Bhutan genauso, mit den Werten aus Nepal, Nordindien später. Die zwei Prüfungen zu den Routen am Eiger macht der Betreuer, wenn alle Routen gerechnet sind, die zwei in S6 kommen dort als Nachtrag.
