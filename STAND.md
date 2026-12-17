# Stand der Massive

Gearbeitet wird Schritt für Schritt. Nur der freigegebene Schritt ist dran. Den nächsten gibt der Auftraggeber frei.

| Schritt | Inhalt | Stand |
|---|---|---|
| 1 | Recherche nur für El Capitan, alle Routen in `daten/routen.json` (25) nach `recherche/FORMAT_RECHERCHE.md` | fertig am 17.12.2026, geprüft und Höhen berichtigt. Beim Start von Schritt 2 noch `haken` je Abschnitt nachtragen (siehe `recherche/FORMAT_RECHERCHE.md`) |
| 2 | Yosemite-Tal in 3D (Nr. 9), Verfahren und gemeinsame Ansicht nach `verfahren/BAUPLAN.md`. Echte Routen nur für El Capitan, die übrigen Wände bekommen geschätzte Werte | Verfahren und Ansicht fertig am 17.12.2026 mit allen drei Nacharbeiten. Das Massiv selbst ist erst mit Schritt 3 fertig. `pruefen.py 9` meldet `FERTIG: ja`, `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja` |
| 3 | Yosemite-Tal fertig machen. Die übrigen 37 Einträge in `daten/routen.json` recherchieren (Half Dome 15, Middle Cathedral Rock 6, Washington Column 4, Lost Arrow Spire 3, Mount Watkins 3, Sentinel Rock 3, Leaning Tower 3), dazu was 1963 im Tal stand, dann neu bauen. Auftrag in `recherche/AUFTRAG_YOSEMITE.md` | **freigegeben am 17.12.2026**, nach den zwei Kleinigkeiten |
| 4 | Gegend um Eiger, Mönch und Jungfrau mit 20 Bergen (Teil von Nr. 6, Höhendaten 2 m). Erst die 56 Routen an Eiger (38), Mönch (9) und Jungfrau (9) recherchieren, dann die ganze Gegend bauen. Danach zwei Proben (P136). Erstens an Eiger, Mönch und Jungfrau neue Linien suchen lassen, die nicht in unseren Daten stehen, und prüfen, ob sie realistisch sind. Zweitens die Blindprobe, an den anderen 17 Bergen sucht das Programm selbst Linien und speichert sie ab, bevor jemand die echten Routen dort nachliest. Erst dann die übrigen 68 Routen recherchieren, vergleichen und neu bauen. Bis dahin sind die 17 nur ein vorläufiger Stand und nicht fertig. Die 17 sind Trugberg, Gletscherhorn, Ebnefluh, Lauterbrunner Breithorn, Gross und Hinteres Fiescherhorn, Grünhorn, Aletschhorn, Schreckhorn, Agassizhorn, Lauteraarhorn, Finsteraarhorn, Gross Wannenhorn, Gspaltenhorn, Wetterhorn, Mittelhorn und Rosenhorn | wartet auf Freigabe |
| 5 | Khumbu-Gegend (Nr. 1). Erst alle 79 Routen der 17 Berge recherchieren, nicht nur den Everest, dann bauen | wartet auf Freigabe |
| 6 | Danach immer ein Massiv auf einmal, erst alle Routen recherchieren, dann bauen. Fertig ist ein Massiv erst mit allen Routen | wartet auf Freigabe |

Die Schritte 3 bis 5 sind die drei Gebiete für den Prototyp (P135).

## Was schon da ist

- Festgelegt sind `REGELN.md`, `FORMAT.md` (Datenformat), `verfahren/BAUPLAN.md` (Verfahren) und `recherche/FORMAT_RECHERCHE.md` (Recherche und Umrechnung der Grade).
- Fertige Werkzeuge für Höhen (`werkzeug/laender.py`), Gletscher und Bilder (`daten.py`), Spalten (`spalten.py`), Wind und Wechten (`wind.py`).
- Angefangen und unfertig sind `verfahren/erkundung/quellen.py` (Höhendaten je Gebiet, Yosemite 1 m), `ansicht/test/mach_testmassiv.py` (Testdaten für die Ansicht) und die Umstellung des Gletscherarchivs in `werkzeug/daten.py` auf einen erreichbaren Spiegel.
- Routenrecherche El Capitan liegt in `recherche/massiv_09/` (25 Routen, 7 belegt, 17 teilweise belegt, 1 geschätzt, dazu 29 Orte wie Bänder und Biwakplätze und das Gestein). Das kleine Programm `el_capitan_wegpunkte.py` daneben zeigt, wie die Wegpunkte auf das Höhenmodell gesetzt wurden (Säule entlang des Wandfußes ab der Nose plus Höhe).

## Verfahren und Ansicht (seit Schritt 2)

- `sh verfahren/bau.sh NN` baut ein Massiv von vorn bis zu beiden Prüfungen (`pruefen.py` und `widerspruch.py`). Yosemite dauert rund 4 Minuten und braucht 39 MB. Je Massiv gibt es nur `verfahren/konfig/massiv_NN.json` und die Recherche.
- Gelände ist ein Netz von oben. Jede Wand ab rund 70 Grad und 80 m Höhe bekommt zusätzlich ein Wandnetz von vorn. Das Verfahren findet diese Wände selbst, eine Fußlinie von Hand in der Konfig brauchen nur Wände mit recherchierten Routen. Felder, Routen und die Wand von vorn in der Ansicht benutzen dasselbe Wandnetz.
- `ansicht/` ist die gemeinsame Ansicht (siehe `ansicht/LIESMICH.md`). Sie kann Anschauen, Route malen (am Berg und in der Wand von vorn), Routenliste, Farbe nach Schwierigkeit oder Gefahr, frei oder mit Haken, Wissen, Tageszeit, Neuschnee, zweite Farbreihe.
- Das private Artifact mit der Ansicht hat die Kennung `bfb36060-3187-4733-95f1-e59002ab7020`. Für ein neues Massiv `python3 ansicht/packen.py` laufen lassen und dasselbe Artifact um die neuen Dateien ergänzen, dann bleibt es bei einem Link.
- Noch offen in der Ansicht: Muster für Spalten und Wechten (kommen mit dem Everest).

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

## Massive der Welle 1

Nr. ist die Nummer aus `daten/massivliste.json`.

| Nr. | Gebiet | Stand | Felder | Routen belegt, teilweise, geschätzt | Offen |
|---|---|---|---|---|---|
| 1 | Khumbu mit Everest | offen | | | |
| 2 | Cho Oyu und Gyachung Kang | offen | | | |
| 3 | Yosemite-Tal fertig machen. Die übrigen 37 Einträge in `daten/routen.json` recherchieren (Half Dome 15, Middle Cathedral Rock 6, Washington Column 4, Lost Arrow Spire 3, Mount Watkins 3, Sentinel Rock 3, Leaning Tower 3), dazu was 1963 im Tal stand, dann neu bauen | wartet auf Freigabe |
| 4 | Khumbu-Gegend (Nr. 1). Erst alle 79 Routen der 17 Berge recherchieren, nicht nur den Everest, dann bauen | wartet auf Freigabe |
| 5 | Danach immer ein Massiv auf einmal, erst alle Routen recherchieren, dann bauen. Fertig ist ein Massiv erst mit allen Routen | wartet auf Freigabe |
| 5 | Mont Blanc | offen | | | |
| 6 | Berner Alpen | offen | | | |
| 7 | Walliser Alpen | offen | | | |
| 8 | Dolomiten | offen | | | |
| 9 | Yosemite-Tal | Gelände gebaut, Routen erst am El Capitan, `FERTIG: ja` und `WIDERSPRUCHSFREI: ja` | 82.421 | 7, 17, 1 (nur El Capitan) | Vergleichswerte der Wände außer El Capitan und Half Dome sind aus der Steilheit geschätzt, siehe `offen.md` |
| 10 | Chaltén mit Fitz Roy und Cerro Torre | offen | | | |
| 11 | Annapurna | offen | | | |
| 12 | Dhaulagiri | offen | | | |
| 13 | Nanga Parbat | offen | | | |
| 14 | Alaska Range | offen | | | |
| 15 | Torres del Paine | offen | | | |
