# Bauprogramm für Abenteuerkarten

Baut die grobe Reliefkarte eines Abenteuers (P331). Zuerst für den Südpol, gedacht für alle 21.

    pip install rasterio pyproj scipy matplotlib opencv-python-headless requests
    python3 abenteuer.py suedpol          # rund 6 Minuten, 1,5 GB Speicher
    python3 pruefen_karte.py suedpol --selbst
    python3 pruefen_karte.py suedpol
    python3 bilder.py suedpol

Die fertige Karte landet in `mountain-master-maps/abenteuer_KURZ/`, wenn dieses Projekt neben `mountain-master` liegt, sonst in `massive/`. Ein anderer Ordner geht mit `MM_KARTEN=/pfad`.

## Was es macht

| Schritt | Was passiert |
|---|---|
| hoehen | Legt das Netz so, dass Norden oben ist. Wählt einen Streifen von 100 km links und rechts der Route und 15 km um jede Station. Holt Copernicus 90 m (ganze Erde, auch die Pole) und mittelt auf 500 m |
| boden | Antarktis: Fels, Moränen und Schelfeis aus der Karte des SCAR. Sonst: ESA WorldCover |
| spalten | Rechnet aus der gemessenen Fließgeschwindigkeit der NASA, wo Eis auseinandergezogen wird, mit denselben Grenzen wie `werkzeug/spalten.py`. Ungenaue Messungen zählen nicht. Ohne Messung zählt die Steilheit |
| route | Verbindet die Wegpunkte so, dass die Linie Spalten, Fels und Steilem ausweicht. Verteilt die Kilometer der Recherche darauf. Setzt Spalten, wo die Recherche sie nennt und die Messung keine zeigt |
| ausgabe | Schreibt die Karte nach `FORMAT.md`, Abschnitt Abenteuer, und trägt sie in `index.json` ein |

## Dateien

- `abenteuer.py` und `route.py` bauen, `format.py` packt und liest, `pruefen_karte.py` prüft, `bilder.py` zeichnet die drei Bilder.
- `arten.json` ordnet die Gefahren aller 21 Recherchedateien (368 Angaben) 28 festen Arten zu. Kommt ein neues Wort dazu, das nicht passt, hält der Bau an und nennt es.
- `konfig/KURZ.json` hat alles, was nur für ein Abenteuer gilt.

## Ein neues Abenteuer

Eine Datei `konfig/KURZ.json` anlegen. Pflicht sind `nr`, `welle`, `kurz`, `ziel`, `route`, `name` und `erste`. Der Rest ist freiwillig:

| Angabe | Wofür |
|---|---|
| `res`, `breite_km` | Punktabstand in m (500) und Streifen je Seite (100) |
| `boden_quelle` | `antarktis`, sonst weglassen |
| `kahl` | Was kahler Boden ist: `Sand`, `Fels` oder `Geröll` |
| `gletscher_region` | Nummer der Gletscherregion für die Spalten (1 Alaska, 5 Grönland, 17 Patagonien, 19 Antarktis) |
| `wegpunkte` | Berichtigungen an der Recherche mit `grund`, dazu Depots mit `ab_jahr` |
| `spur` | Lagerplätze einer echten Tour, als Stützpunkte (`in_linie`) oder nur zum Vergleich |
| `stellen` | Einzelne belegte Stellen mit eigener Gefahr |
| `stationen` | Baujahr und Ende, wenn sie in der Recherche fehlen |
| `landmarken` | Namen auf der Karte |
| `offen`, `bild_raum` | Text für `offen.md`, Ausschnitt für das räumliche Bild |

Ausprobiert, aber nicht gespeichert: Ténéré (Wüste, besteht die Prüfung, 0,9 MB), Nordpol (Packeis, besteht sie, 0,3 MB) und Südgeorgien mit 100 m statt 500 m (läuft durch, die Prüfung findet dort fünf Fehler, siehe `BERICHT.md`).
