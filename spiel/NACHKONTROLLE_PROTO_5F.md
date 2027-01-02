# Nachkontrolle Prototyp, Prüfer 5F

Geprüfter Stand. Spiel `adb62f0`, Karten `4bcf4848`. Nur geprüft, nichts behoben.

Auf main kam nach diesem Stand unter anderem die Änderung „STABIL: Alleinbegehung mit Lagern kommt wieder nach oben“ dazu. Sie könnte N1 betreffen und gehört nicht zu dieser Prüfung.

## In einfachen Worten

Die meisten Funde sind wirklich behoben. Durch eine der Korrekturen ist aber etwas Schweres neu kaputtgegangen. Wer allein auf eine Expedition geht, kommt nie über den Fels hinaus (N1). Außerdem baut ein geladener Spielstand die Lager an andere Stellen als das ungeladene Spiel (N2).

Nicht behoben sind die genauen Werte fremder Leute (K1 F13, K2 F6), die Vorschläge nach einer gescheiterten Expedition und F31 (so gewollt). Teilweise offen sind K1 F23 und F28 sowie K2 F1.

Das ganze Durchspielen lief ohne Absturz und ohne Sackgasse.

## Neue Funde

| Nr | Schwere | Was passiert | So stellt man es nach |
|---|---|---|---|
| N1 | A | Expedition mit einem Menschen. Man startet „Prepare the route“ mit „Go“ und klettert den Tag selbst. Beim Abrechnen macht das Spiel daraus „Ruhen“, weil die Regel „niemand allein über Spalten“ den selbst gewählten Auftrag nicht erkennt. Der Weg zum Lager wird nie fertig, die Seite sagt jeden Tag „noch etwa 1 Tag“. | The Nose, November 1968, „Camps and fixed ropes“, 1 Person, Elite, Saat 3. Nach 90 Tagen „Out of time“, höchster Punkt 1.517 m. Stelle `kern/Leiten/ExpeditionFragen.cs`, `NiemandAllein`. Gegenprobe in einer Wegwerfkopie ohne die Regel bei Alleingehern, dann steht Lager 1 nach 2 Tagen. |
| N2 | B | Nach Speichern und Laden legt die Expedition die Lager einer neuen Route auf andere Stellen als das durchgespielte Spiel. Die Prüfung `ZwillingTests.Nach_dem_Laden_geht_die_Expedition_gleich_weiter` ist rot. | Everest South Col, 6 Leute, Siege, Saat 4, bis zur Frage „Take a different route“ am 15.04. Felder 19185/29695/30261/28291 gegen 21133/29698/29889/29252. |
| N3 | B | Rest von F23. Allein und ohne Seil geht es noch immer über Spalten, wenn es bergab geht. | Einzelexpedition, Saat 3, am 10.07. von Lager 2 ins Basislager, 5 Spaltenstellen ohne Seil. |
| N4 | C | Bei der Wahl des Abstiegs stehen „The way you came“ und „Stay with the plan“ doppelt mit gleichen Angaben da, nur eine ist als sicherster Weg markiert. | Eiger Westflanke und Mönch, Juli 1972, 2 Leute, Elite, auf dem Gipfel „umplanen“. |
| N5 | C | Im Abschlussbericht steht „near Khumbu Ice Icefall“, das Wort Eisfall ist doppelt. | Everest South Col, Expedition mit einem Todesfall im Eisfall, Zeile „Deaths“. |
| N6 | C | In der Kindheit, bei der ersten Bergstunde („At the bottom“, Opa erklärt das Drehen), öffnet der Menüknopf das Menü hinter dem hervorgehobenen Berg. Man sieht nichts und kann nicht speichern, bis man den Berg gedreht hat. | Kindheit bis zum ersten gespielten Berg, vor dem Drehen oben rechts das Menü öffnen. |

## Liste Prüfer K1 (meine eigene)

| Nr | Ergebnis | So nachgestellt |
|---|---|---|
| F01 | behoben | Zwei Tablettenknöpfe im Lager und am Berg, Vorrat sinkt, beim zweiten Mal Warnung. |
| F02 | behoben | Alle Sätze zu den Vorfällen sind vorhanden. |
| F03 | behoben | Satz zum Staatskader steht auf der Talentseite. |
| F04 | behoben | Wochenplan gerechnet, Fels 4,01, Eis 3,42, Kraft 3,86. |
| F05 | behoben | Mentor warnt und fragt noch einmal. |
| F06 | behoben | In Kalifornien kommt die Hakentour vor der Eistour. |
| F07 | behoben | Knopf „Grandpa, I want to go home“, danach Umkehr ohne Gipfel. |
| F08 | behoben | Satz beim Staunen des Mentors erscheint (Lage künstlich hergestellt). |
| F09 | behoben | Zeile „Training partner“, der Freund lernt mehr. |
| F10 | behoben | Drei Tempoknöpfe am Berg und beim Planen, die Rechnung nutzt sie. |
| F11 | behoben | Zeile „First ascent“ mit Jahr und Namen. |
| F12 | behoben | Rollen werden ab vier Leuten vergeben. |
| F13 | **nicht behoben** | Das Profil anderer zeigt weiter genaue Werte, zum Beispiel Hugh Griffiths Fels 5, Eis 3. Gleich wie K2 F6. |
| F14 | behoben | Frage „Climb up again / Cut the rope“, kommt nach dem Laden wieder. |
| F15 | behoben | Frage nach der Schneehöhle (Lage künstlich hergestellt). |
| F16 | behoben | Umkehrzeit beim Ziel und beim Planen, Leiter wird am Gipfeltag gefragt. |
| F17 | behoben | „Your oxygen: half, full.“ |
| F18 | behoben | Vierergruppe, einem Führung 10 gegeben, am ersten Tag steht „takes the lead“ und darunter Weg, Wetter, Packen. |
| F19 | behoben | „No cornice seen.“ |
| F20 | behoben | Zeile „Why rounds?“ vor der ersten Expedition. |
| F21 | behoben | Mentor warnt beim Packen vor Lawine, Eis und Stein. |
| F22 | behoben | Seile reißen im Tagesablauf auch ohne Leute daran. |
| F23 | **teilweise, neu kaputt** | Allein über Spalten bergauf wird mit Grund abgelehnt. Bergab geht es noch (N3). Die Korrektur hat N1 verursacht. |
| F24 | behoben, ein Teil offen | Eigener Gipfel steht im Rekordbuch, die Wiederholung zählt weniger. Dass fremde Teams eingetragen werden, ließ sich nicht nachstellen, weil in meinen Läufen kein fremdes Team oben war. |
| F25 | behoben | Mit dem Zug geht niemand frei allein, ohne ihn schon. |
| F26 | behoben | Zweite Meinung macht die Spanne enger. |
| F27 | behoben | Nach Neuschnee ist das alte Wissen verfallen. |
| F28 | **teilweise** | Wort gehalten, Wetter, Recht behalten und alle in Gefahr zählen auf der Expedition. Es fehlen weiter eigene Fehler, Unglück verhindert, Aufgabe verpatzt, Leiter redet rein, Hochträger entdeckt. Auf Einzeltouren kommt keiner der neuen Anlässe. |
| F29 | behoben | Ohne Seil, gleichzeitig oder gesichert als Knöpfe. |
| F30 | behoben | Funk je nach Jahr, im Sturm schlechter. |
| F31 | **nicht behoben** | So gewollt laut Bericht FIX15_D. |
| V3 | behoben, ein Rest | Zelte flach legen kostet Arbeit. Das gibt es nur vor einem Sturm, nicht bei längerer Abwesenheit. |
| V4 | behoben | Weitere Teams starten 0 und 1 Tag versetzt. |
| V5 | behoben | Anpassungsfähiger Leiter sucht eine andere Route, der andere nicht. |
| V6 | behoben | Ausbessern kostet Zeit. |
| V7 | behoben | Verschwiegene Beschwerden stehen nicht auf der Seite. |
| V8 | behoben | Frage mit „Ruhen“ und „auf eigene Faust“. |
| V9 | behoben | „Do you ask to use them?“ mit drei Antworten und Zusage. |
| V10 | behoben | Beim Sturz leiden auch Helm und Sicherungen. |
| V11 | behoben | Eigene Einschätzung zum Rückweg vor dem Gipfel. |

## Liste Prüfer K2

| Nr | Ergebnis | So nachgestellt |
|---|---|---|
| F1 | **teilweise** | Umkehrzeit beim Ziel, Lager selbst setzbar („Set camps“). Die Planung nennt weiter keinen Grund für ihre Vorschläge. |
| F2 | behoben | Gegenvorschlag als Antwort, annehmbar, auch nach dem Laden. |
| F3 | behoben | Aufgaben stehen am ersten Tag da und geben die Rollen. |
| F4 | behoben | Wie K1 F18. |
| F5 | behoben | Nach dem Umkehren auf der Tour stehen die Vorschläge in der richtigen Reihenfolge am Bericht, jeder führt zur passenden Seite. Expedition siehe Reste. |
| F6 | **nicht behoben** | Wie K1 F13. |
| F7 | behoben | „Stufe fest“ angeklickt, gewürfelte Leute haben diese Stufe. |
| F8 | behoben | Nach bedeckter Nacht bleibt der Firn weich (gerechnet). |
| F9 | behoben | Vorräte in den Lagern verderben und verwehen. |
| F10 | behoben | 1.500 Szenen über die Knöpfe, keine länger als vier Sätze. „Turn back“ zeigte in 507 Fällen neben anderen Zeiten immer eine Zeit. |
| F11 | behoben | Wie K1 F12. |
| F12 | behoben | Ferne Teams finden Verschollene (gerechnet). |
| F13 | behoben | Mitglied kann sich nicht selbst zum Gipfel einteilen. |
| F14 | behoben | Materialchef mit Vertrauen plant die Lasten. |
| F15 | behoben | „Acclimatise“ wird angeboten, sobald das nächste Lager steht. |
| F16 | behoben | Ausbessern kostet Zeit und Kraft. |
| F17 | behoben | Ohne Funk nur der letzte bekannte Stand. |
| F18 | behoben | Andere kann man nicht mehr zum Reden einteilen. |
| F19 | behoben | Haken für ruhige Tage füllt die Liste, auch nach dem Laden. |
| F20 | behoben | Die eigene Figur redet nicht mehr von selbst. |
| F21 | behoben | Frage vor dem Gipfeltag, „call them down“ lässt sich umstellen. |
| F22 | behoben | Früher oder später losgehen bei derselben Frage. |
| F24 | behoben | Zweites Team auf die eigene Route gelegt. Es erscheint „… wants to use your ropes and tents“ mit Knopf „Decide“. |
| F25 | behoben | „First round“ auf dem Nachbarberg wählbar und wirkt. |
| F26 | behoben | Wer vorsteigt ist wählbar, der Gewählte steigt vor. |
| F27 | behoben | „Overtake them / Stay behind them“ kam im Spiel. |
| F28 | behoben | Schwache Teams klettern in der Wand ein kurzes Stück und seilen ab (gerechnet). |
| F29 | behoben | Auf vier Gipfeln steht bei jedem Weg die Gefahr und einer ist als sicherster markiert, auch nach dem Laden. |
| F30 | behoben | Nur wer es weiß merkt sich die Stelle, und nicht ewig. |
| F31 | behoben | Ehrgeizige und Sture sichern knapper (gerechnet). |
| F32 | behoben | Beim beschädigten Seil gibt es die vier Wahlen. |

## Reste aus FIX15_D

| Rest | Ergebnis | So nachgestellt |
|---|---|---|
| Bitte um das fremde feste Seil auf der Tourseite | behoben | Wie K1 V9. |
| Umkehrzeit um eine Stunde verschieben | behoben | 12 Uhr auf 11 Uhr, bleibt nach dem Laden. |
| Umplanen nach gescheiterter Expedition, „erst die Route ansehen“ | **nicht behoben** | Neun gescheiterte Expeditionen bis zum Abschlussbericht gespielt (Everest und Nose), nirgends ein Vorschlag für einen neuen Versuch. Das Verlieren an Verfassung wirkt. |
| Wetteraussicht mit den Werten der Person | behoben | Prüfung zum Rest grün. |
| Kindheitskletterer in Einzeltouren | behoben | Er bleibt im Team. |

## Für den, der behebt

Rote Prüfungen beim Nachsehen.

1. `ZwillingTests.Nach_dem_Laden_geht_die_Expedition_gleich_weiter` ist ein echter Fehler (N2).
2. `Fix15LeiterTests.Am_Gipfeltag_wird_der_Leiter_gefragt` ist veraltet, der dritte Knopf heißt jetzt anders. Das Spiel ist richtig.
3. `Fix15LeiterTests.Beim_beschaedigten_Seil_hat_man_die_Wahl` vergleicht eine alte Seite. Das Spiel ist richtig.
4. `AnzeigeFix15Tests.Beim_Abstieg_steht_die_Gefahr_und_der_sicherste_Weg` kommt nie zur Frage. Im Spiel selbst ist die Anzeige da.

## Ganz durchgespielt

Alles im laufenden Spiel im Browser. „Geladen“ heißt gespeichert, das Spiel ganz geschlossen, neu geöffnet, geladen und den Bildschirmtext verglichen. Die Bergbilder wurden dabei nicht gemalt, hier gibt es keine Grafikkarte.

| Was | Umfang | Ergebnis |
|---|---|---|
| Einzeltouren und gemischte Touren | 41 Touren mit zufälligen Klicks, davon 34 bis zum Bericht, darunter 15 Expeditionen, 16 Mal geladen | Nach dem Laden immer gleich, keine Sackgasse. |
| Expedition als Leiter | Everest South Col, 6 Leute, bis zum Bericht, 2 Mal geladen | Gleich. Ende durch eigenen Sturz. |
| Expedition als Teilnehmer | Everest South Col, 6 Leute, ein anderer leitet, 1 Mal geladen | Gleich. Ende durch Heimgehen. |
| Abenteuer | 30 Abenteuer bis zum Bericht, 14 Mal geladen | Gleich, keine Sackgasse. |
| Kindheit | Alter 4 bis zum Beginn der Karriere, 7 Mal geladen, auch am Berg | Gleich. Dabei N6 gefunden. |

Nicht vom Spiel kamen drei Abbrüche beim Klickprogramm. Bei mehreren Spielständen wählte es den falschen, bei „erst ansehen“ erwartete es gleich die Packliste, und ohne Grafikkarte dauert das Malen des Bergs zu lang.

## Gilt es auch für die anderen

Wo der Spieler jetzt selbst wählt (Vorsteigen, Engstelle, Sicherung, Seile verleihen), entscheidet bei den anderen weiter das Spiel. Die Regeln zu weichem Firn, zum Finden von Verschollenen und zu kurzen Wandrouten wirken bei den fremden Teams.
