# Schritt 4, Eiger, Mönch und Jungfrau bauen und zwei Proben

Freigegeben am 20.12.2026. Stück 3.2 aus `daten/karten.json`, alte Nummer 6, also `massiv_06`. Rund 1.193 km² mit 23 Zielen. Die Recherche für Eiger (43 Einträge), Mönch (12) und Jungfrau (12) liegt in `recherche/massiv_06/`.

## 0. Nicht nachlesen

An den anderen **20 Zielen** läuft eine Blindprobe. Trugberg, Gletscherhorn, Ebnefluh, Lauterbrunner Breithorn, Gross und Hinteres Fiescherhorn, Grünhorn, Aletschhorn, Schreckhorn, Agassizhorn, Lauteraarhorn, Finsteraarhorn, Gross Wannenhorn, Gspaltenhorn, Wetterhorn, Mittelhorn, Rosenhorn, Bietschhorn, Oberaarhorn und Nesthorn.

- Ihre Einträge in `daten/routen.json` weder öffnen noch vom Programm einlesen lassen. Auch sonst nichts über Routen an diesen Bergen nachlesen.
- Gipfel, Höhen, Hütten, Wege und Gletscher dieser Berge dürfen und müssen hinein, denn die sieht jeder auf der Landkarte.

## 1. Bauen

- Verfahren wie im Yosemite-Tal (`verfahren/BAUPLAN.md`, `sh verfahren/bau.sh 6`), eine Konfig `verfahren/konfig/massiv_06.json`.
- **Höhen** von swissALTI3D. Gerechnet wird auf rund 5 m, in den großen Wänden so fein, wie es `BAUPLAN.md` für steile Wände verlangt. Das Stück ist rund siebenmal so groß wie das Yosemite-Tal. Zuerst an einem Ausschnitt rund um den Eiger schätzen, wie lange der Bau dauert, wie viel Speicher er braucht und wie groß die Daten werden. Ist es zu viel, kachelweise rechnen. Keine Datei über 90 MB, Rohdaten bleiben draußen.
- **Grenzen nach P312** (`REGELN.md` Abschnitt 1), im Tal, 2 km Streifen der Nachbarn mitrechnen. Die Nachbarstücke 3.3, 3.5 und 3.6 gibt es noch nicht, also die Randlinie speichern. Das ist das erste Stück mit Nachbarn. `FORMAT.md` und `pruefen.py` um Rand und Nachbarfeld ergänzen.
- **Nebengipfel nach P215** (Abschnitt 3), sie müssen hier zum ersten Mal hinein.
- **Gletscher.** Das ist das erste Massiv mit viel Eis, also Spalten, Randkluft, Seracs, Wechten, Firngrate und Lawinen. Dazu gehören die Muster für Spalten und Wechten in der Ansicht, die bisher fehlen.
- **Gestein.** Kalk an der Eiger-Nordwand, Gneis und Granit weiter südlich.
- **Markante Stellen am Eiger**, etwa Weiße Spinne, Eisfelder und Ausstiegsrisse, mit Steinschlag.
- **Recherche lesen.** Neue Felder sind `gleich_wie` (dieselbe Linie wie eine andere Route, nur einmal bauen), `endet_unter_gipfel`, `vor_1963`, `jahr_genau` und `gesucht`. Beginnt `offen` mit „Nur der Name ist belegt“, oder ist die Linie nur geraten, bleibt die Route als Stufe C im Datensatz und darf keine Felder teilen oder Werte setzen.
- Passt ein Wegpunkt oder ein Grad nicht zum Gelände, das Gelände behalten, die Route berichtigen und in `offen.md` notieren.
- Fertig, wenn `pruefen.py 6` `FERTIG: ja` und `widerspruch.py 6` `WIDERSPRUCHSFREI: ja` meldet. Jede Route einmal auf einem Bild ansehen. Ansicht im selben Artifact ergänzen.

## 2. Probe für neue Linien (P136)

- Ein Programm `verfahren/linien_suchen.py`, das für einen Berg Linien aus den Feldern sucht. Es kennt Können in Fels und Eis, Wissen und Charakter (vorsichtig oder waghalsig) und schlägt verschiedenen Kletterern verschiedene Linien vor. Die Stellen im Konzept sind per Suche nach „P136“ zu finden.
- An Eiger, Mönch und Jungfrau laufen lassen. Neu ist eine Linie ab 30 % neuen Feldern.
- Prüfen, ob die Linien realistisch sind, nach den vier Punkten im Konzept. Dann im Netz nachsehen, ob es eine gefundene Linie in echt gibt und sie uns nur fehlte.

## 3. Blindprobe (P136)

- Dasselbe an den 20 Zielen aus Punkt 0. Je Berg 3 bis 8 Linien, darunter die leichteste.
- Ergebnis in `recherche/massiv_06/blindprobe.json`, je Linie Berg, Felder, Wegpunkte mit Höhe, Art (Grat, Rinne, Wand, Pfeiler), schwerste Stelle in Fels und Eis und die größte Gefahr. **Hochladen, bevor jemand die echten Routen nachliest.** Den Commit in `STAND.md` nennen.
- Nicht selbst vergleichen. Die 84 echten Routen recherchiert danach ein anderer Chat.

## 4. Nachtrag Yosemite-Tal

Nebengipfel (P215) und Randlinie (P312) nachtragen. Sonst nichts ändern.

## Fertig

`STAND.md` pflegen, alles hochladen, kurz berichten und anhalten. Im Bericht stehen Felder, Bauzeit, Datenmenge, wie viele Linien neu und realistisch waren, was nicht geklappt hat und zwei bis drei Bilder. Schritt 5 (Everest) kommt erst, wenn die Recherche dort geprüft ist.
