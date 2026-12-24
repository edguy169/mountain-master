# Funde im gemeinsamen Programm

- **Copernicus um bis zu 15 m verschoben (Chat K, 24.12.2026).** `quellen/copernicus.py`, `roh()`: `merge` mit Grenzen, die nicht auf den Zellen liegen, rückt das Bild um bis zu eine halbe Zelle, je Ausschnitt anders. Behoben ist es nur für Klettergärten (`genau`). Für die übrigen Karten nicht geändert, weil heute Nacht viele Karten zugleich gebaut werden. Vorschlag: später für alle auf `genau=True` stellen.

- **Gletschergegend im Pamir und am Kongur war falsch (Liste O, 24.12.2026, behoben).** `neu.py` nahm für den Pamir, den Muztagh Ata und den Kongur die Gegend 14, dort sind es aber 13. Die Karten bekamen still 0 km² Gletscher. Betrifft 245.1, 259.1, 266.1, 268.1, 199.1 und aus Liste M **250.1 und 251.1**. Wer diese Karten schon angelegt hat: in der Konfig `"rgi": 13` setzen, `eis.npy` im Arbeitsordner löschen, `ab laden`. Jetzt warnt das Programm bei 0 km², und `rgi_dazu` lädt eine zweite Gegend (nötig am Wakhan, 219.1).

- **Fels auf Firn wird aufgezehrt (Liste O, 24.12.2026, nicht geändert).** `bau.py` um Zeile 754, Regel „Fuß und Oberkante einer Wand im Gletscher“. Ein Felsabschnitt auf Firn unter 50 Grad verliert Feld für Feld an den leichteren Nachbarabschnitt. Vorschlag: höchstens drei Felder je Seite. Umgehung: `abschnitt_korrektur`.

- **Leichter Abschnitt in steiler Wand geht verloren (Liste G, 24.12.2026, nicht geändert).** `bau.py` um Zeile 754, dieselbe Regel wie beim Fund darüber, andere Richtung: ein Abschnitt mit Fels unter 3 mitten in einer Wand ab 60 Grad gibt alle Felder an den Nachbarabschnitt ab. Vorschlag: mindestens ein Feld je Abschnitt behalten. Umgehung: `abschnitt_korrektur`.

- **Landschaft nach der Quelle gewählt, auch wenn sie dort nichts deckt (Liste G, 24.12.2026, nicht geändert).** `neu.py` nimmt für ganz Kanada feine Höhen an, am Mount Robson decken sie 0 %. Vorschlag: nach dem Laden warnen, wenn die erste Quelle unter 20 % deckt. Umgehung: `"landschaft":"grob"`.

- **Seen aus mehreren Uferstücken (Liste G, 24.12.2026, behoben).** `werkzeug/daten.py`: ein Teil solcher Seen wurde Wiese. Wer eine Karte schon geladen hat und einen halben See sieht: `~/mm_daten/osm_<Karte>.json` löschen und `ab laden_eis_osm` neu rechnen.

- **Wind fiel auf 270 Grad zurück (Liste O, 24.12.2026, behoben).** Lud eine Karte die Winddatei, las eine zweite die halbe Datei und nahm 270 Grad an. Steht in einer Konfig von heute Nacht genau 270, einmal nachrechnen.
- **Kyrillische Gipfelnamen (Liste O, 24.12.2026, nicht geändert).** `stueck.py`, `lateinisch` kennt keine Umschrift, solche Gipfel bleiben namenlos. Umgehung: `namen_umschrift` in der Konfig.
