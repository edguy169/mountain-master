# Stand der Massive

Gearbeitet wird Schritt für Schritt. Nur der freigegebene Schritt ist dran. Den nächsten gibt der Auftraggeber frei.

| Schritt | Inhalt | Stand |
|---|---|---|
| 1 | Recherche nur für El Capitan, alle Routen in `daten/routen.json` (25) nach `recherche/FORMAT_RECHERCHE.md` | fertig am 17.12.2026, geprüft und Höhen berichtigt. Beim Start von Schritt 2 noch `haken` je Abschnitt nachtragen (siehe `recherche/FORMAT_RECHERCHE.md`) |
| 2 | Yosemite-Tal in 3D (Nr. 9), Verfahren und gemeinsame Ansicht nach `verfahren/BAUPLAN.md`. Echte Routen nur für El Capitan, die übrigen Wände bekommen geschätzte Werte | fertig am 17.12.2026 |
| 3 | Recherche für den Mount Everest (17 Routen) und Bau der Khumbu-Gegend (Nr. 1) | wartet auf Freigabe |
| 4 | Danach immer ein Massiv auf einmal, erst Recherche, dann Bau | wartet auf Freigabe |

## Was schon da ist

- Festgelegt sind `REGELN.md`, `FORMAT.md` (Datenformat), `verfahren/BAUPLAN.md` (Verfahren) und `recherche/FORMAT_RECHERCHE.md` (Recherche und Umrechnung der Grade).
- Fertige Werkzeuge für Höhen (`werkzeug/laender.py`), Gletscher und Bilder (`daten.py`), Spalten (`spalten.py`), Wind und Wechten (`wind.py`).
- Angefangen und unfertig sind `verfahren/erkundung/quellen.py` (Höhendaten je Gebiet, Yosemite 1 m), `ansicht/test/mach_testmassiv.py` (Testdaten für die Ansicht) und die Umstellung des Gletscherarchivs in `werkzeug/daten.py` auf einen erreichbaren Spiegel.
- Routenrecherche El Capitan liegt in `recherche/massiv_09/` (25 Routen, 7 belegt, 17 teilweise belegt, 1 geschätzt, dazu 29 Orte wie Bänder und Biwakplätze und das Gestein). Das kleine Programm `el_capitan_wegpunkte.py` daneben zeigt, wie die Wegpunkte auf das Höhenmodell gesetzt wurden (Säule entlang des Wandfußes ab der Nose plus Höhe).

## Verfahren und Ansicht (seit Schritt 2)

- `sh verfahren/bau.sh NN` baut ein Massiv von vorn bis zur Prüfung (Yosemite in rund einer Minute). Je Massiv gibt es nur `verfahren/konfig/massiv_NN.json` und die Recherche.
- Gelände ist ein Netz von oben. Steile Wände bekommen zusätzlich ein Wandnetz von vorn, wenn in der Konfig ihre Fußlinie steht. Felder, Routen und die Wand von vorn in der Ansicht benutzen dasselbe Wandnetz.
- `ansicht/` ist die gemeinsame Ansicht (siehe `ansicht/LIESMICH.md`). Sie kann Anschauen, Route malen (am Berg und in der Wand von vorn), Routenliste, Farbe nach Schwierigkeit oder Gefahr, frei oder mit Haken, Wissen, Tageszeit, Neuschnee, zweite Farbreihe.
- Das private Artifact mit der Ansicht hat die Kennung `bfb36060-3187-4733-95f1-e59002ab7020`. Für ein neues Massiv `python3 ansicht/packen.py` laufen lassen und dasselbe Artifact um die neuen Dateien ergänzen, dann bleibt es bei einem Link.
- Noch offen in der Ansicht: Muster für Spalten und Wechten (kommen mit dem Everest).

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
| 3 | Baltoro mit K2 | offen | | | |
| 4 | Trango | offen | | | |
| 5 | Mont Blanc | offen | | | |
| 6 | Berner Alpen | offen | | | |
| 7 | Walliser Alpen | offen | | | |
| 8 | Dolomiten | offen | | | |
| 9 | Yosemite-Tal | fertig (Prüfung bestanden) | 104.905 | 7, 17, 1 (nur El Capitan) | Wandnetze für Half Dome und die übrigen Wände, siehe `massive/massiv_09_yosemite/offen.md` |
| 10 | Chaltén mit Fitz Roy und Cerro Torre | offen | | | |
| 11 | Annapurna | offen | | | |
| 12 | Dhaulagiri | offen | | | |
| 13 | Nanga Parbat | offen | | | |
| 14 | Alaska Range | offen | | | |
| 15 | Torres del Paine | offen | | | |
