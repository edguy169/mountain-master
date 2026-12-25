# Karten verkleinern (Probe vom 25.12.2026, Betreuer, vom Auftraggeber gewünscht)

Stand vorher 8,04 GB (320 Berge, 21 Abenteuer). Ziel höchstens rund 6 GB, dann bleibt es ein Download (P329).

| Was | Jetzt | Danach (hochgerechnet aus 160 Kacheln und je rund 25 Dateien) |
|---|---|---|
| Gelände `.mmk` | 4,53 GB | rund 2,75 GB |
| Wände `.mmw` | 1,59 GB | 1,34 GB |
| Felder `.mmf` und Nachbarn `.mmn` | 1,24 GB | 1,15 GB |
| Bilder, Text, Rest | 0,69 GB | 0,6 GB |
| zusammen | 8,04 GB | rund 5,9 GB |

1. **Besser packen:** Brotli Stufe 11 statt gzip, der Inhalt bleibt gleich. .NET kann das von Haus aus, der Browser nur, wenn der Kern die Datei schon ausgepackt oder mit Content-Encoding br liefert.
2. **Höhen ab Stufe 1:** Abweichung zur Elternkachel durch 3 teilen und runden, dabei gegen die schon gerundete Elternkachel rechnen. Fehler höchstens rund 10 cm (Eiger 0,10, Everest 0,12 m), kein Unterschied zu sehen (`beispielbilder/Karten_verkleinern_Probe.png`). Wandnetze, Felder, Routen und Klettergärten mit 1 m bleiben unverändert.

Aufwand: ein Programm für alle Karten, das über Nacht auf dem Rechner läuft (rund 10 Stunden auf einem Kern), dazu Lesen im Kern (`Packung.cs`, `Massiv.cs`, Seiten), in der Ansicht und in `packung.py`. Kein Neubau, keine Bilder ansehen je Karte. Machen erst kurz vor S7.2 (Paket für itch), wenn an den Karten nichts mehr geändert wird, dann einmal für alle.
