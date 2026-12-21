# Stand der Massive

Gearbeitet wird Schritt für Schritt. Nur der freigegebene Schritt ist dran. Den nächsten gibt der Auftraggeber frei.

| Schritt | Inhalt | Stand |
|---|---|---|
| 1 | Recherche nur für El Capitan, alle Routen in `daten/routen.json` (25) nach `recherche/FORMAT_RECHERCHE.md` | fertig am 17.12.2026, geprüft und Höhen berichtigt. Beim Start von Schritt 2 noch `haken` je Abschnitt nachtragen (siehe `recherche/FORMAT_RECHERCHE.md`) |
| 2 | Yosemite-Tal in 3D (Nr. 9), Verfahren und gemeinsame Ansicht nach `verfahren/BAUPLAN.md`. Echte Routen nur für El Capitan, die übrigen Wände bekommen geschätzte Werte | Verfahren und Ansicht fertig am 17.12.2026 mit allen drei Nacharbeiten. Das Massiv selbst ist erst mit Schritt 3 fertig. `pruefen.py 9` meldet `FERTIG: ja`, `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja` |
| 3 | Yosemite-Tal fertig machen. Die übrigen 37 Einträge in `daten/routen.json` recherchieren (Half Dome 15, Middle Cathedral Rock 6, Washington Column 4, Lost Arrow Spire 3, Mount Watkins 3, Sentinel Rock 3, Leaning Tower 3), dazu was 1963 im Tal stand, dann neu bauen. Auftrag in `recherche/AUFTRAG_YOSEMITE.md` | fertig am 17.12.2026. Alle 62 Einträge sind im Modell, dazu 9 leichteste Wege und Abstiege und 26 Orte von 1963. `pruefen.py 9` meldet `FERTIG: ja`, `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja`. Einzelheiten unten und in `massive/massiv_09_yosemite/offen.md` |
| 4 | Gegend um Eiger, Mönch und Jungfrau mit 23 Bergen (Stück 3.2, Teil von Nr. 6, Höhendaten 2 m). Erst die 56 Routen an Eiger (38), Mönch (9) und Jungfrau (9) recherchieren, dann die ganze Gegend bauen. Danach zwei Proben (P136). Erstens an Eiger, Mönch und Jungfrau neue Linien suchen lassen, die nicht in unseren Daten stehen, und prüfen, ob sie realistisch sind. Zweitens die Blindprobe, an den anderen 20 Bergen sucht das Programm selbst Linien und speichert sie ab, bevor jemand die echten Routen dort nachliest. Erst dann die übrigen 84 Routen recherchieren, vergleichen und neu bauen. Bis dahin sind die 20 nur ein vorläufiger Stand und nicht fertig. Die 20 sind Trugberg, Gletscherhorn, Ebnefluh, Lauterbrunner Breithorn, Gross und Hinteres Fiescherhorn, Grünhorn, Aletschhorn, Schreckhorn, Agassizhorn, Lauteraarhorn, Finsteraarhorn, Gross Wannenhorn, Gspaltenhorn, Wetterhorn, Mittelhorn, Rosenhorn, Bietschhorn, Oberaarhorn und Nesthorn | **Freigegeben am 20.12.2026**, Auftrag in `verfahren/AUFTRAG_STUECK_3_2.md`. Recherche an Eiger, Mönch und Jungfrau ist fertig und geprüft |
| R | Routenrecherche für die ganze Welle 1 außer Stück 3.2 (18 Stücke, 241 Ziele, 1.089 Einträge). Auftrag in `recherche/AUFTRAG_WELLE1.md`, Liste in `recherche/LISTE_WELLE1.md`. Macht ein eigener Chat mit Sonnet, unabhängig vom Bau | Der erste Durchgang (Stücke 1.1 bis 2.2) ist zu ungenau und wird neu gemacht. Stück 1.1 Khumbu ist fertig und geprüft (21.12.2026). Freigegeben sind jetzt die Blöcke A, B und C, je ein Chat. **Reihenfolge der Blöcke (21.12.2026):** A Himalaya (1.2, 7.1, 8.1, 9.1), B Karakorum (2.1, 2.2), C Dolomiten (4.1, 4.2), D1 und D2 Mont Blanc (3.1), E Wallis und Berner Oberland (3.3, 3.4, 3.5), F Patagonien (6.1, 13.1), G Alaska (10.1, 11.1, 12.1), dann der Rest des Grundspiels aus `recherche/LISTE_GRUNDSPIEL.md`: H Achttausender, I Ostalpen, J West- und Südalpen, K Klettergärten und USA. Dazu L, die 21 Abenteuer (P331), unabhängig von allem, wann ein Platz frei ist. Danach der Rest der Welt in drei Phasen, Blöcke M1 bis M27 aus `recherche/LISTE_WELT.md`. Vor D kommt die Nacharbeit 3.2 (`recherche/LISTE_NACHARBEIT_32.md`), D ist in D1 und D2 geteilt, L hat seine Liste in `recherche/LISTE_ABENTEUER.md`. Rote Prüfung der Listen in `recherche/PRUEFUNG_LISTEN_v1.md`, behoben am 21.12.2026. Höchstens drei Blöcke gleichzeitig |
| 4b | Zweiter Test am El Capitan (P319). Das Spiel sucht dort selbst Linien und speichert sie, danach werden die rund 85 fehlenden großen Routen recherchiert, verglichen und eingebaut. Nur große Wände ab rund 300 m mit bekanntem Verlauf | wartet, bis Schritt 4c fertig ist |
| 4c | Karten kleiner machen, Auftrag in `verfahren/AUFTRAG_SPEICHER.md`: Gelände in Stufen, Felder gepackt, Vergleich der Wandnetze 2 m und 4 m, Lawinen eichen, Yosemite und Eiger neu bauen | Freigegeben 21.12.2026, macht ein Opus-Chat. Dazu Lawinen eichen (A18) |
| 5 | Khumbu-Gegend (Nr. 1). Erst alle 79 Routen der 17 Berge recherchieren, nicht nur den Everest, dann bauen | Recherche läuft in Schritt R. Der Bau ist freigegeben, sobald Schritt 4c fertig und die Recherche geprüft ist |
| S0 | Programmieren, Grundgerüst für den Prototyp (Coding-Plan `konzept/Codingplan_Prototyp_v5.md`). Auftrag in `spiel/AUFTRAG_S0.md`. Macht ein eigener Chat, unabhängig vom Kartenbau | freigegeben am 21.12.2026. Geschrieben und unter Linux geprüft am 21.12.2026 (alle sechs Pakete, mit Sprachdateien nach P330), Bericht in `spiel/BERICHT_S0.md`. Offen ist nur der Lauf des Fensters unter Windows (`spiel/start.bat`, Ergebnis `spiel/windows_lauf.txt`) und die Fragen im Bericht. Der nächste Schritt ist noch nicht freigegeben Beim Prüfen nach Codingplan v5 gefunden (21.12.2026): Das Fensterprotokoll (`spiel/fenster/Protokoll.cs`) schreibt bei jedem Klick eine Zeile in eine Datei. Im nächsten Paket im Speicher sammeln und einmal beim Schließen schreiben. Sonst liest und schreibt S0 nur beim Start, beim Laden einer Gegend und beim Speichern, so wie es sein soll |
| 6 | Danach immer ein Massiv auf einmal, erst alle Routen recherchieren, dann bauen. Fertig ist ein Massiv erst mit allen Routen | wartet auf Freigabe |

Die Schritte 3 bis 5 sind die drei Gebiete für den Prototyp (P135).

**Prüfläufe am Konzept (abgeschlossen am 20.12.2026).** Die drei Berichte liegen in `pruefung/` und sind mit Konzept v391 eingearbeitet. **Zweite Runde (freigegeben am 20.12.2026)** an Konzept v428, drei Läufe nebeneinander. A prüft alles, was der Prototyp für eine Tour braucht, B Ansicht und Technik (Themen 6 und 10), C alles Übrige mit den Entscheidungen ab P303. Berichte als `pruefung/PRUEFUNG_*_v2.md`. Geändert wird dabei nichts.

Ab Schritt 4 gilt die Regel für Nebengipfel (P215, `REGELN.md` Abschnitt 3). Im Yosemite-Tal fehlen sie noch, sie werden beim nächsten freigegebenen Schritt mit nachgetragen. Das ist keine neue Freigabe.

**Kartenliste (20.12.2026, P312).** Gebaut wird ab jetzt nach `daten/karten.json` in Stücken ohne Naht, siehe `REGELN.md` Abschnitt 1. Schritt 4 ist Stück 3.2, Schritt 5 ist Stück 1.1. Bei Stück 3.2 kommen gegenüber den 20 Bergen drei dazu (Bietschhorn, Oberaarhorn, Nesthorn). Das ist keine neue Freigabe.

**Aufteilung beim Kartenbau (21.12.2026, vom Auftraggeber angenommen).** Gilt, sobald Schritt 4c von Opus sauber fertig ist, das ist die Probe dafür. Fable entwickelt das Bauverfahren, die 3D-Ansicht und die Eichung weiter und baut die erste Karte jeder neuen Landschaft als Muster. Opus baut alle weiteren Karten einer Landschaft, deren Muster steht, mit den fertigen Werkzeugen, beide Prüfungen müssen ja sagen. Sonnet macht die Recherche und je Karte eine kurze rote Prüfung gegen das Muster. Muster gibt es schon für Alpen mit Gletschern (Eiger) und Granitwände im Tal (Yosemite). Neu als Muster von Fable: Himalaya mit großen Gletschern und Seracs (Khumbu, Schritt 5), Kalktürme mit Bändern (Dolomiten), Inlandeis und Granittürme (Patagonien), Klettergarten (Fränkische Schweiz), Vulkan (Ecuador oder Mexiko), Wüstentürme (Wadi Rum oder Devils Tower), Abenteuer mit grober Reliefkarte (Südpol).

## Was schon da ist

- Festgelegt sind `REGELN.md`, `FORMAT.md` (Datenformat), `verfahren/BAUPLAN.md` (Verfahren) und `recherche/FORMAT_RECHERCHE.md` (Recherche und Umrechnung der Grade).
- Fertige Werkzeuge für Höhen (`werkzeug/laender.py`), Gletscher und Bilder (`daten.py`), Spalten (`spalten.py`), Wind und Wechten (`wind.py`).
- Angefangen und unfertig sind `verfahren/erkundung/quellen.py` (Höhendaten je Gebiet, Yosemite 1 m), `ansicht/test/mach_testmassiv.py` (Testdaten für die Ansicht) und die Umstellung des Gletscherarchivs in `werkzeug/daten.py` auf einen erreichbaren Spiegel.
- Routenrecherche El Capitan liegt in `recherche/massiv_09/` (25 Routen, 7 belegt, 17 teilweise belegt, 1 geschätzt, dazu 29 Orte wie Bänder und Biwakplätze und das Gestein). Das kleine Programm `el_capitan_wegpunkte.py` daneben zeigt, wie die Wegpunkte auf das Höhenmodell gesetzt wurden (Säule entlang des Wandfußes ab der Nose plus Höhe).

## Verfahren und Ansicht (seit Schritt 2)

- `sh verfahren/bau.sh NN` baut ein Massiv von vorn bis zu beiden Prüfungen (`pruefen.py` und `widerspruch.py`). Yosemite dauert rund 4 Minuten und braucht 37 MB. Je Massiv gibt es nur `verfahren/konfig/massiv_NN.json` und die Recherche.
- Gelände ist ein Netz von oben. Jede Wand ab rund 70 Grad und 80 m Höhe bekommt zusätzlich ein Wandnetz von vorn. Das Verfahren findet diese Wände selbst, eine Fußlinie von Hand in der Konfig brauchen nur Wände mit recherchierten Routen. Felder, Routen und die Wand von vorn in der Ansicht benutzen dasselbe Wandnetz.
- `ansicht/` ist die gemeinsame Ansicht (siehe `ansicht/LIESMICH.md`). Sie kann Anschauen, Route malen (am Berg und in der Wand von vorn), Routenliste, Farbe nach Schwierigkeit oder Gefahr, frei oder mit Haken, Wissen, Tageszeit, Neuschnee, zweite Farbreihe.
- Das private Artifact mit der Ansicht hat die Kennung `bfb36060-3187-4733-95f1-e59002ab7020`. Für ein neues Massiv `python3 ansicht/packen.py` laufen lassen und dasselbe Artifact um die neuen Dateien ergänzen, dann bleibt es bei einem Link.
- Bauliste der Ansicht für den Prototyp (Konzept v431, P325): Muster für Spalten und Wechten (kommen mit dem Everest), eigener Punkt durchgezogen und gestrichelt, Kamera geht mit, Sicht bei Nebel und Nacht, andere Leute, verirrt mit Fragezeichen, Schnee nur wo es geschneit hat, Ring um die nächsten Felder beim Malen, Planen erst ab oben, Tageszeit rund um die Uhr (heute nur 6 bis 19 Uhr), Lager und Depots als Schild, Fixseil dünn gelb, Spur dünn grau, Werte beim Klick nur in Worten, Texte auf Englisch, three.js mitliefern, Werte je Feld vom Kern statt eigener Rechnung (Funktion spanne in ansicht/app.js fällt weg).

## Schritt 3, Yosemite-Tal fertig (17.12.2026)

- **Recherche.** Sieben neue Dateien in `recherche/massiv_09/`, je Ziel eine, dazu `MM_TAL_YOSEMITE_1963.json` mit dem, was 1963 im Tal stand. Erzeugt werden sie von `recherche/massiv_09/yosemite_routen.py`, dort stehen alle Fakten mit Quelle in einer Tabelle. Jede Linie liegt auf einer Säule eines Wandnetzes oder auf dem Gelände, die Höhen der Wegpunkte kommen deshalb aus dem Modell selbst.
- **Verfahren.** Neu ist `routen_felder` in `bau.py` für Routen über selbst gefundene Wände und über das Gelände (siehe `verfahren/BAUPLAN.md`). Der Handwert für Half Dome in der Konfig ist weg. Der Gipfel des Mount Watkins stand in der Konfig rund 2 km zu weit südöstlich und ist berichtigt.
- **Zwei Klarstellungen an den Regeln, beide gemeldet.** Erstens zählt für den Vergleichswert einer Wand nur eine Route, die oben in der Wand ankommt, und kein Versuch (sonst hätte der Versuch von 1954 die Nordwestwand des Half Dome auf 6 gesetzt). Zweitens darf die Sperre in einer Wand um 65 Grad ein spiegelglattes Feld mit 8 setzen, wenn der Vergleichswert 8 ist (drei über dem Grundwert, wie im Konzept), sonst ließ sich die Wand am Mount Watkins nicht sperren.
- **Nachtrag Plattenrouten am Half Dome (17.12.2026).** Neue Regel in `widerspruch.py`: In einem Abschnitt ab Fels 3 darf kein Gehfeld liegen, außer dort ist ein Band oder Lager eingetragen. Snake Dike, Southwest Face, Autobahn und Blond Ike lagen zu weit oben auf dem flachen Rücken. Sie beginnen jetzt am Fuß der Südwestseite, klettern über die 50 bis 75 Grad steilen Platten und folgen dann dem Pfad zum Gipfel, wie er in OpenStreetMap steht (dort endet der Snake Dike auf 2.424 m). Der Weg mit den Stahlseilen liegt jetzt auf den Seilen aus OpenStreetMap. Bleibt irgendwo doch ein Gehfeld in einem schweren Abschnitt, macht `routen_felder` daraus ein Kletterfeld mit dem Wert des Abschnitts.
- **Nachtrag 2, Abseilen (17.12.2026).** Abseilen hat nichts mit der Kletterschwierigkeit zu tun. Eine Abseilstelle ist ein eigener Abschnitt der Route mit `abseilen` und der Höhe in Metern, das Feld darunter behält seine eigene Schwierigkeit und zählt im Wert der Route nicht mit. Auf Wegen über das Gelände wird jedes Feld über 60 Grad ohne belegten Klettergrad von selbst zur Abseilstelle. Neue Prüfung in `widerspruch.py`: Eine Abseilstelle braucht ein Feld ab 50 Grad, und Anfang und Ende liegen übereinander. Im Tal gibt es drei Abseilstellen (East Ledges 120 m, North Dome Gully 44 m, Rinne am Sentinel Rock 32 m).

| Zahl im Yosemite-Tal | Stand |
|---|---|
| Felder | 69.056, davon 2.002 große Felder weitab |
| Routen | 71 (25 El Capitan, 37 neue aus der Liste, 9 leichteste Wege und Abstiege), fehlerhaft 0 |
| Orte | 63, davon 26 aus dem Tal von 1963 (Zeltplätze, Unterkünfte, Läden, Rettung, Straßen, Wege) |
| Wände mit Vergleichswert aus einer echten Route | El Capitan 7, Half Dome Nordwest 8 und Süd 8, Middle Cathedral Rock 7, Washington Column 6, Lost Arrow 7, Mount Watkins 8, Sentinel Rock Nord 7 und West 8, Leaning Tower 8 |
| Wände gesperrt, Felder glatter, Durchschlupf | 114, 205, 12 |
| Widersprüche | 0 (37 Regeln, dazu die Prüfung der Wände und der Abseilstellen, Selbsttest 35 von 35) |
| Bauzeit und Datenmenge | rund 4 Minuten, 37 MB |

## Nacharbeit zu Schritt 2 (17.12.2026)

Vier Aufträge. Erstens Form der Felder, zweitens Grat, Wasser, Schlitz und die Angaben bis 1962, drittens Widersprüche, Wandnetze für alle hohen Wände, spiegelglatter Fels und die Feldkarte, viertens keine Wand zu leicht, spiegelglatt ab 70 Grad, schmale Arme und die Ansicht von vorn. Die Regeln stehen in `REGELN.md` (Abschnitt 2 und 8) und `verfahren/BAUPLAN.md`. Gerechnet wird in `verfahren/bau.py` und `form.py`, geprüft in `pruefen.py` (Punkt 7) und `widerspruch.py`.

| Zahl im Yosemite-Tal | Stand 8f4c1c4 | Stand 6eb51ea | jetzt |
|---|---|---|---|
| Felder mit mindestens einem Widerspruch | 6.364 von 75.854 | 0 | 0 von 82.421 |
| Wände ab 150 m, durch die ein zu leichter Weg führt | nicht geprüft | 119 von 263 | 0 |
| Wandnetze von vorn | 1 (El Capitan) | 481 | 460, 1,22 Millionen Punkte, rund 21.669 Felder |
| Felder höher als 110 m | 90 | 0 | 0 |
| Gratfelder im Wandnetz, Gratfelder über 110 m | 69 und 5 | 0 und 0 | 0 und 0 |
| Kleine Wasserflecken in einem anderen Feld | rund 100 | 0 | 0 |
| Felder in Feldern | 0 | 0 | 0 |
| Zu schmale oder zu lange Felder | 29 | 2 | 0 |
| Schlitze und Löcher in der Wand von vorn am El Capitan | 1 Schlitz | 0 | 0 |
| Bilder von vorn für selbst gefundene Wände, Löcher darin | keine | keine | 103, 0 Löcher |
| Bauzeit und Datenmenge | rund 5 Minuten, 29 MB | rund 9 Minuten, 36 MB | rund 4 Minuten, 39 MB |

- **Keine Wand zu leicht.** 115 Wände wurden gesperrt, dafür sind 191 Felder glatter geworden (bei rund 21.700 Feldern in Wandnetzen). In 12 Wänden blieb sonst kein freier Weg, dort hat ein Feld genau den Vergleichswert bekommen. Jetzt hat in 213 Wänden der leichteste freie Weg genau den Vergleichswert, in 27 ist er von Natur aus schwerer (die blieben unverändert), in keiner leichter. Half Dome Nordwestwand hat einen Weg mit 8.
- Die Sonderregel für spiegelglatt zwischen 70 und 75 Grad ist wieder heraus. Arme unter 5 Säulen Breite gehören nicht mehr ins Wandnetz.
- Die Ansicht von vorn zeigt bei selbst gefundenen Wänden jetzt auch die Nachbarnetze und das Gelände (`waende/ansichten.mmw`, siehe `FORMAT.md`). `pruefen.py` zählt Löcher in diesen Bildern.
- Aus der Stichprobe kam noch eine Regel in `widerspruch.py` dazu (ein Riss kann nicht spiegelglatt sein), es sind jetzt 36.
- Die Wandnetze stehen jetzt alle in einer Datei (`waende/netze.mmw`), siehe `FORMAT.md`.
- In `widerspruch.py` ist ein Rechenfehler behoben (bei Steilheit 0 lief die Zahl unter 0 durch und meldete einen falschen Fehler). Die Regel selbst ist unverändert. Dazu kam eine neue Regel aus der Stichprobe (zu viele Verschneidungen in Wandnetzen).
- Recherche El Capitan hat je Route `rang_bis_1962` und `frei_bis_1962` (`recherche/massiv_09/bis_1962_nachtragen.py`). Nose und Salathé Wall Rang 4, Dihedral Wall Rang 3, alle drei nicht frei. East Buttress bleibt leer, weil der Ablauf nirgends gelesen wurde. Alle anderen Routen sind erst nach 1962 begangen worden.
- Die Angabe `haken` in der Recherche ist für Risse und Verschneidungen auf höchstens 2 gesetzt.

## Was noch fehlt

- Yosemite, wichtig für Schritt 2. `werkzeug/laender.py` hebt die genauen USGS-Höhen dort um 10,9 m an, weil es sie an die groben Copernicus-Daten angleicht. Das ist an der steilen Wand falsch (Gipfel El Capitan 2.317,5 statt 2.307 m). Beim Bau die Angleichung für Yosemite abschalten oder abziehen.
- El Capitan. Die Berichte im American Alpine Journal waren gesperrt, die Seite zur Reticent Wall war wegen einer Zugriffsgrenze nicht lesbar. Bei der Prüfung am 17.12.2026 lagen 57 von 130 Wegpunkten 16 bis 188 m zu tief, weil das Programm die Höhe der unteren Gitterzelle übernahm. Daten und Programm sind berichtigt. Koordinaten aller Wegpunkte sind geschätzt (Lage in der Wand und Zahl der Seillängen), die Höhen passen zum Höhenmodell. Nicht recherchiert sind die rund 45 weiteren Routen der Wand, die nicht im alten Stand stehen.

- Gesteinskarten. Die freie Schnittstelle macrostrat.org antwortet, ist aber grob.
- Genaue Höhen für Österreich und Teile Kanadas.

## Stücke der Welle 1

Nummer und Name aus `daten/karten.json` (304 Gebiete, 320 Stücke, P312). In Klammern die Nummer aus der alten Massivliste, so heißen auch die Ordner und Konfigs (`massiv_09`).

| Stück | Name | Stand | Felder | Routen belegt, teilweise, geschätzt | Offen |
|---|---|---|---|---|---|
| 1.1 (1) | Khumbu mit Everest | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 17 Ziele | A 13, B 95, C 38 (146 Einträge, davon 112 Routen mit A 9, B 70, C 33 und 34 leichteste Wege und Abstiege) | Lagen der Lager nur aus dem Höhengitter geschätzt, einige Berichte gesperrt oder nicht gefunden (zum Beispiel AAJ 1992 zum Westpfeiler der Lobuche East), je Datei unter `bemerkung_fehlend`. Am Kangchungtse kam der Nordwestgrat 1976 dazu (steht nicht in `daten/routen.json`) |
| 1.2 (2, 190) | Rolwaling Himal, Cho Oyu | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 7 Ziele | A 0, B 36, C 15 (51 Einträge, davon 16 neue Routen, 7 leichteste Wege und 7 Abstiege) | Lagen der Lager nur aus dem Höhengitter geschätzt. Mehrere AAJ-Berichte nur als Suchtreffer gelesen, weil die Seiten weiterleiteten. Beim Gyachung Kang steht unter der Kennung Südostgrat die belegte Linie von 1964 (Südwestwand und Nordwestgrat), beim Cho Oyu sind zwei Kennungen der Liste auf die belegten Linien von 1988 und 1990 gelegt. Je Datei unter `bemerkung_fehlend` |
| 2.1 (3, 167) | Baltoro mit K2, Broad Peak | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 13 Ziele | A 8, B 43, C 37 (88 Einträge, davon 62 Routen, 14 davon neu gefunden und nicht in `daten/routen.json`, und 26 leichteste Wege und Abstiege) | Lagen der Lager nur aus dem Höhengitter geschätzt. Beim Gasherbrum VI, Pioneer Peak und Mitre Peak sind die Listenjahre nicht belegbar, die Einträge liegen auf den belegten Versuchen oder tragen nur den Namen. Der Gasherbrum VI ist unbestiegen, leichtester Weg und Abstieg liegen dort auf dem höchsten belegten Versuch. Einzelheiten je Datei unter `bemerkung_fehlend` |
| 2.2 (3, 4, 167) | Baltoro mit K2, K2 | erster Durchgang vom 20.12.2026 nicht brauchbar, wird neu gemacht | 10 Ziele | A 0, B 64, C 24 | Wikipedia und AAJ Suchtreffer, viele Altrouten nur mit Namen, Jahre oft widersprüchlich |
| 3.1 (5, 7) | Mont Blanc | offen | | | |
| 3.2 (6) | Eiger, Mönch und Jungfrau | offen | | | |
| 3.3 (6) | Berner Alpen, Blüemlisalphorn | offen | | | |
| 3.4 (7) | Walliser Alpen, Matterhorn | offen | | | |
| 3.5 (7) | Walliser Alpen, Weissmies | offen | | | |
| 4.1 (8) | Dolomiten, Marmolada | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 13 Ziele | A 7, B 35, C 50 (118 Einträge, davon 92 Routen mit 30 neuen, die nicht in `daten/routen.json` stehen, und je 13 leichteste Wege und Abstiege) | Lagen der Hütten und Zwischenpunkte nur geschätzt, die Höhen an den Wänden aus den Quellenlängen gewählt. Namen und Jahre der Liste (meist 1910 und ähnlich) weichen von den echten Erstbegehern ab, das steht je Route unter `offen`, unbelegte Jahre bleiben leer. Mehrere Kletterführer und Routenseiten (zum Beispiel thecrag, bibliothek.alpenverein.de, planetmountain) waren nicht lesbar und sind nur Suchtreffer. Kesselkogel und Cima della Vezzana haben keine belegte Wandroute, bei der Ferrata Piazzetta am Piz Boè ist das Baujahr unbekannt, an der Rosengartenspitze fehlen Verläufe vieler Ostwandrouten. Je Datei unter `bemerkung_fehlend` |
| 4.2 (8) | Dolomiten, Tre Cime di Lavaredo | offen | | | |
| 5.1 (9) | Yosemite-Tal | fertig am 17.12.2026, `FERTIG: ja` und `WIDERSPRUCHSFREI: ja` | 69.056 | 12, 44, 15 (71 Einträge, davon 62 aus der Liste und 9 leichteste Wege und Abstiege) | Die Lage der neuen Linien ist geschätzt, siehe `offen.md`. Nebengipfel und Nachbarfelder am Rand fehlen noch |
| 6.1 (10) | Chaltén mit Fitz Roy und Cerro Torre | offen | | | |
| 7.1 (11) | Annapurna | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 8 Ziele | A 0, B 24, C 36 (60 Einträge, davon 15 neue Routen, 8 leichteste Wege und 8 Abstiege) | Lagen der Lager nur aus dem Höhengitter geschätzt. Mehrere AAJ-Berichte nur als Suchtreffer gelesen, weil die Seiten weiterleiteten. Einige Kennungen der Liste sind nur dem Namen nach belegt (Annapurna IV Südwestgrat, Lamjung Himal Südwand) oder auf die nächste belegte Linie gelegt (Gangapurna Nordwand auf 1983, Hiunchuli Nordwestwand auf die Nordwand der Koreaner 2009, Annapurna IV Westgrat auf die Linie der Ukrainer). Je Datei unter `bemerkung_fehlend` und `offen` |
| 8.1 (12) | Dhaulagiri | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 7 Ziele | A 0, B 39, C 31 (70 Einträge, davon 34 neue Routen, 7 leichteste Wege und 7 Abstiege) | Lagen der Lager nur aus dem Höhengitter geschätzt. Mehrere AAJ-Berichte nur als Suchtreffer gelesen, weil die Seiten weiterleiteten. Mehrere Kennungen der Liste sind nur dem Namen nach belegt (zum Beispiel Dhaulagiri III Südwand, Dhaulagiri VI Nordwand) oder auf die nächste belegte Linie gelegt (Dhaulagiri III Nordostgrat auf die Erstbesteigung 1973, Dhaulagiri V Westwand auf den Versuch 1971, Dhaulagiri VI Südwestgrat auf den Seitengrat der Erstbesteigung 1970, Gurja Himal Nordostgrat auf die Erstbesteigung 1969 über Westgrat und Nordwestflanke, Gurja Himal Südwand auf den Südwandversuch der Rumänen 1985 bis rund 6000 m). Je Datei unter `bemerkung_fehlend` und `offen` |
| 9.1 (13) | Nanga Parbat | neu recherchiert und fertig (21.12.2026), Prüfung durch den Auftraggeber offen | 1 Ziel | A 0, B 8, C 5 (13 Einträge, davon 7 neue Routen, 1 leichtester Weg und 1 Abstieg) | Lagen der Lager nur aus dem Höhengitter geschätzt, das Gitter liest am Gipfel zu niedrig. Alle AAJ-Berichte nur als Suchtreffer gelesen, weil die Seiten weiterleiteten, die übrigen Seiten (himalaya-info, Himalayan Journal, explorersweb) nur als Zusammenfassung. Die vier Kennungen der Liste sind auf Buhl 1953, Kinshofer 1962, Messner 1970 und Schell 1976 gelegt. Für die Schell-Route gibt es keine Geländebeschreibung, die Quellen widersprechen sich bei der Zählung (Rupalroute oder Kinshofer-Route). Neu: Versuche 1895, 1932, 1934 und 1961, Messner Alleingang 1978, Südostpfeiler 1985 und Mazeno-Grat 2012. Nicht als Einträge geführt: 1937, 1938, 1950, House und Anderson 2005 und weitere Rupalversuche. Je Datei unter `bemerkung_fehlend` und `offen` |
| 10.1 (14) | Alaska Range, Denali | offen | | | |
| 11.1 (14) | Alaska Range, Mount Deborah | offen | | | |
| 12.1 (14) | Alaska Range, Mount Russell | offen | | | |
| 13.1 (15) | Torres del Paine | offen | | | |

## Schritt 4, Stück 3.2 um Eiger, Mönch und Jungfrau (21.12.2026)

| Teil | Stand |
|---|---|
| 1 Bauen | fertig. `massive/massiv_06_eiger_moench_jungfrau/`, 1.481 km², 748.514 Felder, 5.835 Wandnetze, 246 Nebengipfel, Randlinie mit 4.208 Randfeldern. Bauzeit 50 Minuten in 18 Einheiten, 318 MB. `pruefen.py 6` meldet `FERTIG: ja`, `widerspruch.py 6` meldet `WIDERSPRUCHSFREI: ja` |
| 2 Probe für neue Linien | fertig mit Stand 3a17d00. 59 Linien an Eiger, Mönch und Jungfrau, 2 echte Routen wiedergefunden, 57 neu, davon 42 realistisch. Zwei der neuen gibt es in echt (früherer direkter Normalweg der Jungfrau, Eiger über den Westgrat). Bericht in `recherche/massiv_06/neue_linien.md` |
| 3 Blindprobe | fertig und hochgeladen mit Stand 4f51f45, bevor jemand die echten Routen der 20 Berge nachgelesen hat. 151 Linien an 20 Bergen in `recherche/massiv_06/blindprobe.json`, je Berg 4 bis 8, die leichteste zuerst. Der Vergleich mit den 84 echten Routen steht aus und ist Sache der Recherche |
| 4 Nachtrag Yosemite-Tal | fertig mit Stand a76e02a. 15 Nebengipfel, Randlinie ist der Rand des gebauten Rechtecks, beide Prüfungen ja |

- **Neu im Verfahren.** Große Stücke werden in Einheiten entlang der Täler gebaut und zusammengesetzt (`stueck.py`), Gefahren einmal für das ganze Stück (`gefahren.py`), Grenze im Tal (`grenze.py`), Nebengipfel (`nebengipfel.py`), Nachtrag ohne Neubau (`nachtrag.py`). Beschrieben in `verfahren/BAUPLAN.md` und `FORMAT.md` (jeweils am Ende).
- **Zu entscheiden** (Einzelheiten in `massive/massiv_06_eiger_moench_jungfrau/offen.md`): Größe des Stücks, Eichung der Lawinen, drei Routen mit unpassenden Wegpunkten, Felsrouten über Eis. Im Yosemite-Tal die Frage, ob das Rechteck bleibt.
- **Ansicht.** Das private Artifact ist um das Stück ergänzt (Stand 1797825073-bf27). Dort liegt das Gelände des großen Stücks auf 10 m statt 5 m, sonst wären es zu viele Dateien. Felder, Wandnetze und Routen sind vollständig. Dateien über 20 MB sind in Teile zerlegt (`teile.json`).
- **Neu bauen.** `sh verfahren/bau.sh 6`. Eine einzelne Einheit: `python3 verfahren/stueck.py 6 bau 1`, danach `python3 verfahren/stueck.py 6 zusammen`.
