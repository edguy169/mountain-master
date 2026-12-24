# Änderungen am Bauprogramm für G6 (Sierra Nevada)

Kopie des Programms aus `verfahren/` vom 24.12.2026. Aufruf `sh verfahren/landschaft/g6/bau.sh SCHLUESSEL`, der Schlüssel ist der Name der Konfig ohne `massiv_`, zum Beispiel `38_mount_whitney`.

| Datei | Was | Warum | Allgemein gut |
|---|---|---|---|
| alle | Der Name der Konfig ist der Schlüssel, nicht mehr nur die Zahl. `index.json` wird nach dem Ordner geführt | Zwei Karten haben die alte Nummer 38 | ja |
| `laden.py` | `ziele`, `recherche`: nur Recherchedateien der eigenen Ziele, mehrere Ordner möglich (`recherche` in der Konfig) | In `recherche/massiv_38` liegen Ziele von drei Stücken | ja |
| `laden.py` | Große Stücke holen die Höhen aus der Quelle der Konfig (`hoehen`), nicht fest aus der Schweiz | USA | ja |
| `grenze.py` | `grenze.prom`, `grenze.vorland_z`, `grenze.vorland_grad` in der Konfig. Drin ist, was im Kasten der Kartenliste liegt, die Grenze läuft durch Täler und über Scharten, flaches Vorland gehört nicht dazu | Die Sierra ist ein langer Kamm fast ohne selbständige Berge ab 600 m, sonst wäre das Stück 937 km² groß und stieße an den Rand | ja |
| `gefahren.py` | Spalten und Wechten rechnen mit der wirklichen Zellgröße (bei einem Gitter von 4 m sind es 8 m, nicht 10 m) | sonst liegt alles verschoben | ja |
| `gefahren.py` | Abbruch der Wechten fällt zur Leeseite, Nord und Süd waren vertauscht (Nachtrag vom 24.12.2026, 14:10 Uhr) | Fehler | schon im gemeinsamen Programm |
| `stueck.py` | Einheiten mit Routen werden nur verbunden, wenn sie aneinandergrenzen und zusammen höchstens 110 km² haben | In Tuolumne liegen die Ziele weit auseinander | ja |
| `stueck.py` | Zwei Einheiten werden gleichzeitig gebaut | Zeit | ja, wenn der Speicher reicht |
| `stueck.py` | Quellenangabe der Höhen aus der Konfig (`hoehen_hinweis`) | USA | ja |
| `grenzbild.py` | neu, Bild der Grenze zum Ansehen | | ja |

`pruefen.py` und `widerspruch.py` suchen die Karte nur anders (nach dem Schlüssel). Keine Regel ist geändert.
