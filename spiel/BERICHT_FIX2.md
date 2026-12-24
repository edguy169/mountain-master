# Bericht FIX-2, Körper, Lager, Leute

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_FIX.md`, Funde aus `spiel/BERICHT_RED_C.md` und `spiel/BERICHT_RED_K.md`.

## Kurz gesagt

Alle zwölf Funde waren am neuen Stand noch da und sind behoben. Der Gesamtlauf am Ende dauerte knapp 3 Minuten, 302 Prüfungen und alle Proben ohne Fehler. Geprüft ist nur unter Linux, nicht unter Windows.

| Fund | Was falsch war | Was jetzt gilt | Prüfung, die es bemerkt |
|---|---|---|---|
| A3 und K1 | Beim Windschutz der Lager waren Norden und Süden vertauscht | Geschützt ist, wer den Berg gegen den Wind hat | `Geschuetzt_ist_der_Platz_hinter_dem_Berg`, sechs Windrichtungen auf erfundenen Karten und alle Nordhänge am Eiger |
| K3 | Jeder begann auf 2.500 m angepasst | Angepasst wie nach 14 Nächten Anmarsch, das ist der Weg aus der Probe zu P64 | `Am_Ausgangspunkt_ist_man_schon_angepasst`. Am Everest-Basislager höchstens 100 m neben der Tabelle in P64, am ersten Tag wird kaum jemand krank |
| B2 | Waren alle Lager abgebaut, fing die Zählung nach dem Laden bei 1 an, und andere Zelte gingen kaputt | Die Nummer steht im Spielstand | `Auch_ohne_Lager_zaehlt_die_Nummer_nach_dem_Laden_weiter` |
| B10 | Eine fast leere Flasche half die ganze Rast | Nur die Zeit mit Sauerstoff zählt | `Nur_die_Zeit_mit_Sauerstoff_zaehlt_mit`, beim Rasten, Schlafen, Festsitzen und Gehen |
| K4 | Hochträger gab es nur als Zahl | Sie sind Leute wie alle anderen, siehe unten | `HochtraegerTests` und `Hochtraeger_bekommen_ihre_Ausruestung` |
| K11 | Ausrüstung nutzte sich nie ab | Je Einsatztag Seil 1 %, Stoff 0,5 %, Metall 0,25 %. Nach der Lebensdauer angeschlagen und nicht mehr zu flicken | `AbnutzungTests` |
| K15 | 19 statt 67 % der Nepalesen waren Sherpas | Zwei von drei, davon 90 % aus dem Khumbu, der Rest aus Kathmandu | `In_Nepal_sind_zwei_von_drei_Kletterern_Sherpas` |
| K20 | Essen reichte mit Überleben nicht länger | Mit 5 um 10 %, mit 8 um 20 %, der Beste im Lager zählt | `Mit_Ueberleben_reicht_das_Essen_laenger` |
| K22 | Steile Wände und kleine Tritte ließen im Alter nicht nach, Dauerschäden machten nur bei der Erholung älter | Die ganze Tabelle aus § 10.6 gilt, Dauerschäden zählen in jeder Spalte | `So_hoch_kommt_der_Koerper_im_Alter_noch` |
| K23 | Leichte Schläfer merkten Gefahren nicht eher | Der Wert ist da (1,2-mal und 0,78-mal), benutzt wird er noch nicht, siehe Frage | `Leichter_und_tiefer_Schlaf` |
| K24 | Abgerissene Hütten blieben stehen | Im Jahr des Abrisses steht die Hütte noch, danach nicht mehr | `Huetten_stehen_vom_Baujahr_bis_zum_Abriss` |
| K26 | Junge Sherpas hatten zu 25 % nur 20 Punkte und nie 65 | Mit 20 bis 23 sind es 30 bis 65. Der Spieler darf weiter auch 20 wählen (P186) | `Junge_Sherpas_haben_schon_30_bis_65_Punkte` |

Zuerst rot waren die Prüfungen zu A3, K3, B2, B10, K15 und K26. Bei K4, K11, K20, K22, K23 und K24 fehlte die Regel ganz oder zum Teil, dort steht die Lage aus dem Konzept als feste Prüfung.

## Hochträger (K4)

Jeder hat Namen, Charakter, Körper und Können und steht in der Kartei wie alle anderen. Am Berg zählen nur seine Werte, auch beim Fixseile legen. Zum Gipfel geht er nie.

| Stufe | Trägt auf 6.500 und 7.500 m | Konzept | Kann einen Trupp führen | Konzept |
|---|---|---|---|---|
| Einfach | 15 und 13 kg | 15 und 13 | 0 % | Nein |
| Solide | 19 und 15 kg | 19 und 15 | 4 % | Selten |
| Sehr gut | 22 und 18 kg | 22 und 18 | 77 % | Meistens |
| Spitze | 25 und 21 kg | 25 und 20 | 96 % | Ja |

- Eis, Kraft, Ausdauer, Höhe und Überleben liegen im Schnitt höchstens 0,5 Punkte neben der Tabelle in P163.
- Sie kommen aus dem Land der Bergseite, Spitzenleute im Himalaya sind immer Sherpas aus Nepal. Fehlen gute, kommt die Stufe darunter.
- Die Packliste für Everest 1963 mit 12 Kletterern und 20 Hochträgern ergibt genau 12.304 M wie im Konzept.
- Nach der Tour verschwinden sie aus Kartei und Spielstand.

## Dabei mit gefunden und behoben

- **Tiefer Schlaf half an schlechten Plätzen gar nicht.** Ein Deckel in der Rechnung hob ihn auf. Ohne Schutz bringt die Nacht jetzt 27 statt 25 Energie.
- **Halbe Nacht mit Flasche.** Bei Höhenkrankheit und Auszehrung zählte sie ganz oder gar nicht. Jetzt zählt jede Stunde.
- **Sherpas in Indien** kamen auch von außerhalb Darjeelings. Jetzt nur noch von dort (P207).
- **Nummern der Kletterer** hätten nach dem Laden neu gezählt, wenn die Kartei leer ist, derselbe Fehler wie B2.

## Annahmen

- Das Alter der Hochträger nennt das Konzept nicht. Genommen sind 20 bis 40 wie bei Leuten aus Vorlagen. Es sind alles Männer.
- 65 Punkte haben junge Sherpas so oft wie andere mit 24 bis 26, die Spalte für 20 bis 23 nennt dafür keine Zahl.
- Steile Wände und kleine Tritte sind Fels und Eis ab Wert 5, dieselbe Grenze wie bei verlorenen Zehen und Fingern.
- Was an einem Tag im Einsatz ist, folgt aus dem Stück. Im Fels sind es Helm, Seil und Felssicherung, auf Schnee Steigeisen, Pickel und Suchgerät.

## Frage mit Vorschlag

| Worum es im Spiel geht | Jetzt gebaut | Vorschlag |
|---|---|---|
| **Leichter Schlaf (K23).** Wer leicht schläft, merkt Gefahren 20 % eher. Nirgends im Konzept steht aber, was man nachts überhaupt merken kann | Der Wert ist da, wirkt aber noch nirgends | Mit dem Notfall (S4.4) einbauen. Geht nachts ein Hang ab oder gibt das Zelt nach, wacht der leichte Schläfer eher auf |

## Für S4a

Kein Name und kein Aufruf hat sich geändert, alles ist dazugekommen.

| Wann | Aufruf |
|---|---|
| Die Tour beginnt | `Spielkern.BeginneTour(leute, ausgangspunkt, tag)`. Nur so sind alle richtig angepasst |
| Hochträger holen und am Ende gehen lassen | `HeureHochtraeger(ziel, wunsch, land)` und `EntlasseHochtraeger()` |
| Darf er zum Gipfel, kann er einen Trupp führen | `Kletterer.DarfZumGipfel`, `Hochtraegerregeln.FuehrtTrupp(koerper)` |
| Packliste mit Hochträgern | `Packliste.Baue(..., hochtraeger: zahl)` |
| Einen Tag aus dem Lager essen | `Lagerbuch.Iss(lager, tag, leute, tageBisEnde)` |
| Ausrüstung | Am Tag nutzt `TrageEin` sie von selbst ab. Nachts `NutzeNachts(geher, unterkunft, tag)`, flicken mit `Abnutzung.Flicke` |

Der Zustand der Ausrüstung steht noch nicht im Spielstand, weil das ganze Gepäck dort noch fehlt. Wer es in S4 dazulegt, muss auch Kaufjahr und letzten Einsatztag speichern.

## Offen für andere

- **Hütten.** In keiner Karte steht bisher ein Abriss. Das Feld `abriss` ist in `FORMAT.md` beschrieben und wird gelesen, das Bauprogramm der Karten muss es noch mitschreiben.
- **Fremde Ordner.** Kleine Einfügungen gab es in `Geher.cs` (Kaufjahr), `Massiv.cs`, `MassivTeile.cs` und `Weltjahr.cs` (Abriss).

## Zeiten (Linux)

| Was | 2 Leute | 20 Leute | 100 Leute |
|---|---|---|---|
| Ein ganzer Tag am Eiger | 1,4 ms | 11 ms | 57 ms |
| Davon nur der Körper | 0,06 ms | 0,2 ms | 0,6 ms |

Während der Rechnung wird keine Datei gelesen oder geschrieben. 100 Körper brauchen im Spielstand weiter 30 KB, nach 600 Tagen genauso viel wie nach 200. Ältere Stände lassen sich laden.
