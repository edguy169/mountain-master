# Funde K1 (laufende Notizen)

F01 B | K060, K061 (P121, Konzept Z1339-1377) | Tabletten: Der Spieler kann unterwegs keine Schmerztablette und kein Aufputschmittel nehmen, auf keiner Seite gibt es den Knopf. Die Figur nimmt sie für ihn auch nicht (nur beim Überspringen). | `kern/Entscheiden/BergtourHelfen.cs` 34 `EntscheidetSelbst`, 42-44 `NimmTablette`; `kern/Leiten/ExpeditionLager.cs` 86 (`x.M.Spieler` ausgenommen); keine Seite ruft `NimmTablette` auf | Knopf "Tablette nehmen" mit den zwei Arten und der Zahl der Einheiten, am Berg und im Lager.
F02 B (S4e teils) | P170/TEXTLISTE C | Zehn Ereignisse werden gerechnet, aber nie erzählt: Leiter fällt aus und ein anderer führt, Gipfelgang abgesagt, Warten auf Wetter, Flaschen abgelegt, Zelt versetzt, Tag Arbeit am Weg, Vermisster kommt allein zurück (nur "Lager erreicht"), Sonne kommt in die Wand, Warnung übergangen, Umkehr war richtig. | `kern/Entscheiden/Bergereignis.cs` 65-67 `NochOhneText`; in `texte/berg.en.json` kein Satz. In `BRUECKE.md` als "noch ohne Satz" notiert. | Je ein Satz.
F03 C | K067 (P186) | Talent "niedrig" und "normal" fehlen in der Auswahl (Staatskader), und der Satz dazu wird nie gezeigt. Man sieht nicht, warum. | `kern/Kletterer/NeuerKletterer.cs` 189-193 `Hinweise()` ruft niemand auf; `texte/en.json` `kletterer.hinweis_staatskader`; `SpielwerteNeu.cs` 137-145 | Satz auf der Talentseite.

## Kindheit (gespielt nur mit MM_KARRIERE=1)

F04 | B | Kindheit, Wochenplan mit 13 (P188, Z2471-2478) | Der selbst eingestellte Plan zählt im ersten Abschnitt (13 auf 14) nicht. Egal ob alles auf Fels, Eis oder Kraft, es kommt Fels 2,69, Eis 1,28, Kraft 2,28 heraus. | Nachweis: `SpielwerteKindheit.PlanFertig` ruft erst `k.Antworte(..)`, darin setzt `KindheitSzenen` "wochenplan" eine feste Verteilung und rechnet das Jahr, erst danach wird der Plan des Spielers zurückgeschrieben. Nachgestellt: `k1wz wochenplan`. | Vorschlag: erst SetzeTraining mit dem Plan des Spielers, die Szene darf ihn nicht überschreiben. | reproduziert

F05 | B | Kindheit 15 bis 17, "Wie oft / wie schwer / mit wem" (P188) | Wer "An jedem freien Tag", "Das Schwerste", "Allein" wählt, kann sofort tot sein. Keine Frage nennt eine Gefahr, der Mentor rät hier nicht ab (das tut er nur bei einer selbst geplanten Tour). 2 von 12 starben so. | Nachweis: `Kindheit.PlaneEigene` (Tod gewürfelt, Stand = Gestorben). Nachgestellt: `k1wz pauschal`. | Vorschlag: Mentor sagt vor der Wahl einen Satz, und bei "schwer und allein" fragt er noch einmal. | reproduziert

F06 | B | Kindheit 13, Kalifornien (Z2719-2722) | Die Hakentour am Tahquitz im Frühling fehlt. Es gibt nur die Eistour zum Palisade Gletscher. | Nachweis: `Lehrplan.Dreizehn` hat nur Eis-Lektionen (steigeisen, seil, spalte, rettung, lawine), `kindheit.json` nennt beide Touren. Nachgestellt: `k1wz kalifornien`. | Vorschlag: zweite kurze Tour mit Haken davor, Lektionen wie bei der Wand mit 12. | reproduziert

F07 | C | Kindheit 7 (Z2424-2427 "Pause machen oder umkehren") | Auf der gespielten ersten Tour kann man nicht umkehren. Die Frage mit "Opa bitten umzukehren" gibt es nur, wenn die Tour nicht gespielt werden kann. | Nachweis: `Lehrplan` Tour "7" (nur Pause oder Weiter, Weiter ist "falsch"), `KindheitSzenen` tour_7 Antworten werden durch losgehen/überspringen ersetzt. | Vorschlag: Knopf "Opa, ich will heim". | im Programm gelesen

F08 | C | Kindheit 16, Bonus (Z2574-2578) | Der zweite Mentor mag einen bei einer großen Leistung mehr, sagt aber den Satz "Wow, Junge..." nie. Der Spieler erfährt nichts. | Nachweis: `LeuteKindheit` rechnet `Spektakulaer` nur in die Sympathie, in texte/ gibt es keinen solchen Satz. | Vorschlag: ein Satz beim Treffen. | im Programm gelesen

F09 | C | Kindheit, Training mit dem Freund (Z2478 "wenn man ihn einträgt") | Im Wochenplan kann man den Freund nicht eintragen. Er trainiert immer für sich nach Spalte Normal. | Nachweis: `Kindheit.SetzeTraining` hat nur Fels, Eis, Ausdauer, Kraft, `EinJahr` rechnet den Freund fest mit "normal". | Vorschlag: Zeile "Mit {Freund}" im Plan. | im Programm gelesen

## Halbe Regeln der Liste

F10 | B | K075, K222 (§ 20, P71, Z3180, Z6490-6496) Tempo als Wahl | "Vorsichtig, normal oder schnell" kann man weder vor noch auf der Tour einstellen. "Vorsichtig" gibt es für den Spieler nirgends, "Schnell" nur als gelegentlichen Vorschlag am Berg (wenn es mit der Zeit knapp ist) und im Modus auf Zeit. Organisation, Stil, Seil und Frei sind auf der Zielseite wählbar (die Liste ist da veraltet). | Nachweis: `SpielwerteZiel` keine Zeile für Tempo, `BergtourEntscheiden` bietet nur `Was.Schnell`, `Gangart.Vorsichtig` wird in Entscheiden, Leiten und Seiten nie gesetzt. | Vorschlag: Zeile "Tempo" mit drei Stufen beim Planen und am Berg. | im Programm gelesen

F11 | C | K492 (P211, Z16727-16737) | Beim Anklicken von Berg oder Route steht nicht, wer sie wann als Erster gemacht hat. | Nachweis: keine Seite zeigt Erstbegeher oder Jahr (`SpielwerteZiel`, Routenseite), Texte dazu fehlen. Die Liste führt es als "Karriere", es ist aber eine Regel für jede Auswahl. | Vorschlag: eine Zeile "Erstbegehung 1938, Name" auf der Zielseite. | im Programm gelesen

F12 | C | K088, K947 (P171, P170, Z14986) | Auf einer Tour zählt die passende Rolle bei Uneinigkeit nicht, niemand bekommt die 6 Punkte. Nur auf Expeditionen. | Nachweis: `Bergtour.Rolle` wird nur gelesen (`BergtourEntscheiden` 394), nirgends gesetzt. Die Liste führt es als halb, das stimmt noch. | Vorschlag: beim Anlegen der Tour setzen oder die Rollenwahl dort weglassen. | im Programm gelesen

F13 | C | K458 (P305, Z10826-10876) | Fremdes Können soll man nur ungefähr kennen (Spanne 3, ab 3 gemeinsamen Touren genau). Das Profil jedes Mitgehers zeigt alle Werte genau. | Nachweis: `SpielwerteTeam.Profil` ruft `Faehigkeitsliste(k)` für jeden. | Vorschlag: Spanne anzeigen, oder im Prototyp ausdrücklich so lassen (Entscheidung Betreuer). | im Programm gelesen

Erledigt seit der Liste (nachgesehen): K151 (Lhotse Shar und Middle gelten als unbestiegen), K320 (Eiger-Nordwand Eis 6, Mittellegi Eis 2), K360, K362, K469, K508, K520 (die dort verwiesenen Zeilen sind mit FIX-5a und 5b behoben).
Bleibt: K168 (kein Fernglas, als Frage in FIX-12), K491 (keine erfundenen Routennamen, kein Umschalter, Routen tragen echte Namen).

## Still entschieden

F14 | C | K245 (P125, Z6777-6778 "noch einmal hinauf oder abschneiden") | Klemmt das Seil, entscheidet das Spiel, auch wenn die eigene Figur gemeint ist. Gefragt wird man nie. | Nachweis: `BergtourEreignisse.SeilKlemmt` (nur Gefahr gegen Grenze, keine Frage). | Vorschlag: Frage mit zwei Antworten, wenn die eigene Figur hinauf müsste. | im Programm gelesen

F15 | C | K293 (Schneehöhle, P178) | Ob gegraben wird, entscheidet das Spiel. Es gräbt, wenn noch drei Stunden Nacht bleiben. Der Spieler erfährt nur das Ergebnis. | Nachweis: `BergtourEreignisse.GrabenHoehle`. | Vorschlag: Wahl "Höhle graben / so biwakieren", wenn die eigene Figur führt. | im Programm gelesen

F16 | B | K091, K666 (P182, Z3333-3353) | Beim Planen soll man "Uhrzeit zum Losgehen" und "Umkehrzeit" in Stunden verstellen können. Beides geht weder auf der Tour noch auf der Expedition. Die Umkehrzeit setzt das Spiel allein. | Nachweis: Planseite der Expedition hat nur Route, Lager, Anpassung, Reserve, Funk, Bericht, Rollen (`SpielwerteExpedition.Planung`); `Bergtour.cs` 270 und `ExpeditionTag.cs` 340 rechnen die Umkehrzeit ohne Wahl. Die Liste sagt "kommt in S6.4", S6.4 ist als fertig gemeldet. (Expedition: S4e) | Vorschlag: zwei Zeilen auf der Planseite und vor der Tour, "früher / wie vorgeschlagen / später". | im Programm gelesen

F17 | B | K406 (P9, Z9177) | Der Füllstand der Flasche (voll, drei Viertel, halb, ein Viertel, leer) wird nie angezeigt. Man sieht nur die Zahl der Flaschen beim Rucksack und erfährt erst, wenn eine leer ist. | Nachweis: `Sauerstoff.Anzeige` ruft niemand auf, auch in 6 Läufen über die Knöpfe nie; `SpielwertePacken.Rucksaecke` zeigt nur `Teile.Count`. Die Liste führt es als stimmt. | Vorschlag: den Füllstand beim Rucksack und am Berg dazuschreiben. | im Programm gelesen

F18 | C | K092, K672 (P182, Z3354-3398) | Gruppe ohne Chef: Das Spiel rechnet aus, wer anführt (ab vier) und wer Route, Wetter und Packen übernimmt. Niemand erfährt es und es wirkt nicht. | Nachweis: `Gruppenplan.cs` gibt `Anfuehrer` und `Aufgaben` zurück, beides liest kein anderes Programmstück. | Vorschlag: auf der Einwandseite oder beim Aufbruch nennen und den Anführer als Führer der Gruppe setzen. | im Programm gelesen

F19 | C | K403 (P114, Z9143) | Auf Schneegraten soll ohne Erkennen "keine Wechte gesehen" stehen. Der Satz fehlt ganz. | Nachweis: in `texte/` und den Seiten nicht vorhanden. | Vorschlag: in der Feldanzeige auf Schneegraten zeigen. | im Programm gelesen

## Verdacht (nicht nachgestellt)

V1 | C | K040 (Z999) | Dass sich der Verletzte in der Schwere täuschen kann, habe ich nirgends gefunden. Die Stufe wird immer richtig gemeldet. | Vorschlag: Betreuer entscheidet, ob das gewollt ist.

V2 | C | K113 (P99, Z3624-3628) | Reißt das Seil, soll es danach fehlen. Gehört es nicht dem Gestürzten, bleibt es offenbar ganz (`UnterwegsWurf.cs` ab 300: bei Absturz wird nichts am Seil geändert). | Vorschlag: nach einem Seilriss das Seil halbieren oder streichen.

F20 | C | Kindheit, P173 (Z2779), S4e | Die Runden zum Anpassen mit mehreren Lagern soll das Spiel vor der ersten Expedition erklären. Ohne Kindheit und mit Kindheit kommt keine Erklärung, die Planung zeigt nur "Runden zum Anpassen bis". | Nachweis: kein Erklärtext in `texte/` und `oberflaeche/`, nur `seite.plan_anpassung*` und am Berg `seite.grund_anpassen`. | Vorschlag: ein kurzer Satz beim ersten Öffnen der Planung. | im Programm gelesen

F21 | C | Kindheit, P170 (Z2652 ff.) | Der Mentor soll eigene Touren von 15 bis 17 wie eine normale Tour einschätzen, nur mit dem Können des Schülers. Er sieht nur Schwierigkeit, Höhe, Winter und Alleingang, nie Lawine, Steinschlag oder Eisschlag. | Nachweis: `SpielwerteEigene.cs` `Rat()`. | Vorschlag: dieselbe Einschätzung wie für den Erwachsenen mit anderem Können. | im Programm gelesen

F22 | B | K103 (Z3549), K526 (Z18538), S4e | Fixseile, an denen gerade niemand ist, reißt keine Lawine, kein Steinschlag und kein Eis je ab. Die Rechnung dafür ist da (`Unterwegs.AmBerg`, UnterwegsBerg.cs:31), hat aber keinen Aufrufer. Die Lager haben auf der Expedition einen eigenen Weg, die Seile nicht. Auf der Expedition reißt ein Seil nur, wenn gerade eine Gruppe dort getroffen wird oder beim Beben. | Nachgestellt `k1wz seile`, 6 Saaten, Jungfrau im Juli, alle Seile gelegt, 30 Tage. Die Rechnung hätte 151 von 438 Seilstücken abgerissen, im Tagesablauf wird sie nie gerufen. `BERICHT_FIX1.md:80` verlangt den Aufruf, `BERICHT_FIX12.md` führt K103 als erledigt. | Vorschlag: `AmBerg` im Tagesablauf der Expedition nach den Leuten rufen.

F23 | B | K119 (P309, Z3796), S4e | Allein soll ein Leiter nur jemanden gehen lassen, der gesund ist, bei Tag und guter Sicht auf bekanntem Weg ohne Spalten oder mit Fixseilen. Teilt der Spieler als Leiter morgens nur eine andere Person zum Aufstieg ein, geht sie auch über einen Gletscher mit Spalten ohne jedes Seil. Das Spiel lehnt nichts ab, am Knopf steht nur „Solo“. Die Regel dazu ist da (`Seilschaften.DarfLos`), hat aber keinen Aufrufer. Der eigene Plan des Spiels achtet nur auf Wetter und Höhenkrankheit (Expedition.cs:346), nicht auf Spalten. | Nachgestellt `k1wz allein`, 4 Saaten, Jungfrau, Auftrag wie beim OK auf der Morgenseite. 4 von 4 gehen allein über die Spalten nach Lager 1. Im eigenen Plan des Spiels in 30 Tagen 1 Fall (Saat 2, 10.07.). | Vorschlag: `DarfLos` beim Einteilen und im Plan fragen, dem Spieler den Grund nennen.

F24 | C | K497, K523 (P127) | Das Rekordbuch bekommt nie eine Tour eingetragen (`Tourwertung.Merke`, Tourwertung.cs:502, ohne Aufrufer). Auch was man selbst oder ein anderes Team auf derselben Tour oder Expedition zuerst geschafft hat, gilt danach weiter als noch nie gemacht. | Nachgestellt `k1wz erste`, Mönch, neuer Weg 1963: Spieler oben, danach im Rekordbuch 0 Begehungen, 4 von 4. Dass ein zweites Team am selben Berg dann auch die Erstbegehung bekommt, ist im Programm gelesen, nicht nachgestellt. | Vorschlag: nach jeder Gipfelankunft eintragen, auch die der anderen Teams.

V3 | C | P118 (Z18863), S4e | Zelte flach legen soll 30 Minuten je Zelt kosten. Die Zahl ist da (`Lagerregeln.FlachlegenStunden`), hat aber keinen Aufrufer, der Tag kostet dadurch nichts extra. „Länger als eine Woche weg“ als zweiter Grund fürs Flachlegen habe ich auch nicht gefunden. | Nur im Programm gelesen. | Vorschlag: beim Flachlegen die Zeit abziehen.

V4 | C | K139 (P180, Z4672), S4e | Teams, die keine Rivalen sind, sollen absprechen, wer zuerst geht, je einen Tag versetzt. Selbst angelegte weitere Teams gehen alle am selben Tag los (SpielwerteTour.cs:43, steht so im Kommentar), `Gemeinschaft.WerZuerst` ruft niemand. | Nur im Programm gelesen. | Vorschlag: Betreuer entscheidet, ob das für selbst angelegte Teams so bleiben soll.
