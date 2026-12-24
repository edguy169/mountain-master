# Auftrag Musterkarten

Stand 24.12.2026. Freigegeben vom Auftraggeber. Schritt 4c ist geprüft und angenommen. Jede neue Landschaft bekommt jetzt eine erste Karte, je Karte ein eigener Chat. Welche dran ist, steht im Prompt.

| Kurzname | Karte | Stück | Recherche | Neu an der Landschaft |
|---|---|---|---|---|
| khumbu | Everest-Gegend | 1.1 (Nr. 1) | `recherche/massiv_01/` | Himalaya, große Gletscher, Spalten, Seracs, Wechten, 8.000 m. Gehört zum Prototyp |
| dolomiten | Tre Cime | 4.2 (Nr. 8) | `recherche/massiv_08/` | Kalkwände und Türme mit Bändern, Kamine, gelbe Überhänge |
| patagonien | Fitz Roy und Cerro Torre | 6.1 (Nr. 10) | laut `recherche/LISTE_WELLE1.md` | Granitnadeln, Raueis und Eispilze, Inlandeis, Dauersturm |
| cotopaxi | Cotopaxi | 110.1 (Nr. 96) | `recherche/massiv_96/` | Vulkankegel, Krater, Gletscher am Äquator |
| wadi_rum | Wadi Rum | 162.1 (Nr. 128) | laut `recherche/LISTE_WELT.md` | Sandsteintürme, Wüste, kein Wasser, kein Schnee |
| fraenkische | Fränkische Schweiz | 39.1 (Nr. 48) | `recherche/massiv_48/` | Klettergarten, Felsen von 10 bis 60 m im Wald (`REGELN.md`, Abschnitt Klettergärten) |
| suedpol | Südpol | Abenteuer | `recherche/abenteuer/` | Keine Bergkarte, sondern grobe Reliefkarte mit Route (P331) |

## Zuerst lesen

`CLAUDE.md`, `REGELN.md`, `STAND.md` (Abschnitt Schritt 4c), `FORMAT.md`, `verfahren/BAUPLAN.md`, diesen Auftrag und nur die Recherche der eigenen Karte.

## Eigenes Bauprogramm

- Vor der ersten Änderung das ganze Bauprogramm aus `verfahren/` (ohne `spiel/` und `landschaft/`) nach `verfahren/landschaft/<kurzname>/` kopieren und nur dort umbauen. Das gemeinsame Programm in `verfahren/` bleibt unberührt.
- `AENDERUNGEN.md` in diesem Ordner führt jede Änderung mit Grund, dazu ob sie allgemein gut wäre oder nur für diese Landschaft gilt. Daraus wird später eine gemeinsame Fassung.
- Was nur eine Zahl ist, kommt in die Konfig der Karte und nicht ins Programm.
- **`FORMAT.md` und die beiden Prüfungen gelten für alle Karten gleich.** `pruefen.py` und `widerspruch.py` werden nicht gelockert. Reicht das Format nicht, eine Ergänzung vorschlagen, die alte Karten weiter lesbar lässt, und in den Bericht schreiben.

## Bauen

- Grenzen und Ziele aus `daten/karten.json`, dazu Nebengipfel (P215) und Randlinie (P312).
- **Beste freie Höhendaten suchen.** In `daten/massivliste.json` steht, was bekannt ist. Vor dem Bau nachsehen, ob es für die großen Wände feinere freie Daten gibt. Kostenlos und ohne Anmeldung, die Lizenz in die Ansicht. Rohdaten nie hochladen.
- **Grobe Höhendaten machen Wände zu flach.** Dann gelten Wandhöhe, Steilheit und Form aus der Recherche, so wie `BAUPLAN.md` es für steile Wände beschreibt. Was geschätzt ist, wird als geschätzt gekennzeichnet.
- Erst an einem kleinen Ausschnitt mit der wichtigsten Wand bauen, ansehen und messen (Zeit, Speicher, MB), dann das ganze Stück. Kein Schritt darf an der Zeitgrenze eines Befehls hängen bleiben, also in Einheiten bauen und Zwischenstände behalten.
- **Alle Routen der Recherche kommen hinein.** Keine zwei haben genau dieselben Felder (P336). Leichtester Weg und Abstieg sind Verweise (`folgt`).
- **Gefahren gegen die echten Routen halten (A18).** Lawinen, Steinschlag nach P103, Spalten, Seracs, Wechten. Bekannte gefährliche Stellen müssen gefährlich sein, übliche Normalwege meist nicht.
- **Klein halten.** Gelände in Stufen und gepackt wie in 4c. Wandnetze 4 m.
- Passt ein Wegpunkt oder Grad nicht zum Gelände, das Gelände behalten, die Route berichtigen und in `offen.md` notieren.

## Regeln

- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.
- Nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher. Zwischenstände von Programm, Konfig und Bericht regelmäßig hochladen, die fertige Karte erst, wenn beide Prüfungen ja sagen.
- Fragen mit Vorschlag in den Bericht, dann mit dem Vorschlag weiterarbeiten. Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo.
- Gemeinsame Dateien (`massive/index.json`, `STAND.md`, `daten/karten.json`) nur mit kleinen Einfügungen ändern, vor jedem Hochladen `git pull --rebase`.

## Wohin mit der fertigen Karte

Seit 24.12.2026, 14 Uhr kommen fertige Karten in das eigene Projekt `edguy169/mountain-master-maps` (mit Schreibrecht dazuholen). Ordner der Karte dorthin kopieren und in `index.json` eintragen. In `mountain-master` nichts Neues unter `massive/` hochladen.

## Fertig heißt

1. `pruefen.py NN` meldet `FERTIG: ja` und `widerspruch.py NN` meldet `WIDERSPRUCHSFREI: ja`.
2. Jede Route einmal auf einem Bild angesehen, dazu drei Bilder in `beispielbilder/muster_<kurzname>/`: Übersicht, die wichtigste Wand in 3D, die Wand von vorn mit Routen.
3. Die Karte lädt im Spiel (`spiel/kern.tests`, vorhandene Prüfungen für Karten).
4. `verfahren/landschaft/<kurzname>/BERICHT.md` mit Feldern, Bauzeit, MB, was neu ist, Annahmen, Fragen mit Vorschlag. Zeile in `STAND.md`, alles oben, mit `git ls-remote` geprüft.

## Hinweise je Karte

- **khumbu.** Baut der Betreuer, weil die feinen Höhen der NASA einen Schlüssel brauchen. Kachel 677, Nullhöhe angleichen (`REGELN.md`). Khumbu-Eisbruch, Lhotse-Flanke, Südsattel, Hillary-Stufe und die Lager von 1963 müssen stimmen. Muster für Spalten und Wechten in der Ansicht.
- **dolomiten.** Bänder sind wichtig, dort wird gequert und biwakiert. Wände oft gelb und überhängend, daneben grau und gut gestuft. Südtirol hat feine Höhen, für die venezianische Seite nach freien Daten suchen.
- **patagonien.** Nur 30 m Höhendaten, die Nadeln wären darin runde Hügel. Hier zählt die Form aus der Recherche am meisten. Eispilze am Cerro Torre.
- **cotopaxi, wadi_rum.** Klein, gut zum schnellen Fertigmachen. Bei Wadi Rum keine Lawinen, kein Eis, Hitze und Sand.
- **fraenkische.** Felsen nach Höhe, Breite, Form und Gestein nachbauen, die Umgebung nur in einem kleinen Stück.
- **suedpol.** Etwa ein Punkt je 500 m, Route als Linie mit Abschnitten. `FORMAT.md` hat dafür noch nichts, also einen eigenen kleinen Abschnitt „Abenteuer“ vorschlagen und anlegen.
