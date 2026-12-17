# Stand der Massive

Gearbeitet wird Schritt für Schritt. Nur der freigegebene Schritt ist dran. Den nächsten gibt der Auftraggeber frei.

| Schritt | Inhalt | Stand |
|---|---|---|
| 1 | Recherche nur für El Capitan, alle Routen in `daten/routen.json` (25) nach `recherche/FORMAT_RECHERCHE.md` | freigegeben |
| 2 | Yosemite-Tal in 3D (Nr. 9), Verfahren und gemeinsame Ansicht nach `verfahren/BAUPLAN.md`. Echte Routen nur für El Capitan, die übrigen Wände bekommen geschätzte Werte | wartet auf Freigabe |
| 3 | Recherche für den Mount Everest (17 Routen) und Bau der Khumbu-Gegend (Nr. 1) | wartet auf Freigabe |
| 4 | Danach immer ein Massiv auf einmal, erst Recherche, dann Bau | wartet auf Freigabe |

## Was schon da ist

- Festgelegt sind `REGELN.md`, `FORMAT.md` (Datenformat), `verfahren/BAUPLAN.md` (Verfahren) und `recherche/FORMAT_RECHERCHE.md` (Recherche und Umrechnung der Grade).
- Fertige Werkzeuge für Höhen (`werkzeug/laender.py`), Gletscher und Bilder (`daten.py`), Spalten (`spalten.py`), Wind und Wechten (`wind.py`).
- Angefangen und unfertig sind `verfahren/erkundung/quellen.py` (Höhendaten je Gebiet, Yosemite 1 m), `ansicht/test/mach_testmassiv.py` (Testdaten für die Ansicht) und die Umstellung des Gletscherarchivs in `werkzeug/daten.py` auf einen erreichbaren Spiegel.
- Ergebnisse der Routenrecherche gibt es noch keine.

## Was noch fehlt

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
| 9 | Yosemite-Tal | offen | | | |
| 10 | Chaltén mit Fitz Roy und Cerro Torre | offen | | | |
| 11 | Annapurna | offen | | | |
| 12 | Dhaulagiri | offen | | | |
| 13 | Nanga Parbat | offen | | | |
| 14 | Alaska Range | offen | | | |
| 15 | Torres del Paine | offen | | | |
