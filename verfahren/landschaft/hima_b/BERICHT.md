# Bericht Musterkarte Everest-Gegend (Khumbu, Stück 1.1)

Stand 24.12.2026. Fertig, beide Prüfungen sagen ja. Die Karte liegt in `edguy169/mountain-master-maps`, Ordner `massiv_01_everest`.

| | |
|---|---|
| Fläche | 1.344 km² (Liste 1.321) |
| Felder | 602.791, davon 142.801 in 4.386 Wandnetzen |
| Routen | alle 146 Einträge, 115 mit eigener Linie und 31 Verweise (leichtester Weg, Abstieg). Keine fiel weg |
| Gipfel | 17 Ziele und 126 Nebengipfel, 41 davon mit Namen |
| Lagerplätze | 282 bekannte, dazu neu die Lager 2 bis 9 von 1953 |
| Größe | 103,7 MB |
| Bauzeit | rund 21 Minuten in 10 Einheiten, dazu rund 6 Minuten für Höhen und Gefahren. Gut 2 GB Speicher |
| Prüfungen | `FERTIG: ja`, `WIDERSPRUCHSFREI: ja`, Selbsttest 36 von 36 |
| Im Spiel | lädt in 0,9 s ohne Meldung. Vom Basislager zum Gipfel schlägt der Linienplaner als Erstes den Normalweg über den Südsattel vor |

Die Ladeprobe lief in einem eigenen kleinen Programm. Die vorhandenen Prüfungen `DatenTests`, `KarteTests` und `GefahrenTests` sind grün, rechnen aber selbst mit Yosemite und Eiger, nicht mit dieser Karte.

## Die wichtigen Stellen

| Stelle | So kam sie heraus |
|---|---|
| Khumbu-Eisbruch | 26 Felder auf dem Normalweg, alle mit sehr vielen Spalten, Eis 3 bis 4, Eisschlag Stufe 2 bis 3. Schwer auf der ganzen Breite, nicht nur auf der Route |
| Lhotse-Flanke | Eis 3, im Mittel 32 bis 36 Grad, die Quellen sagen 20 bis 45. Oben das Gelbe Band mit Fels 2 |
| Südsattel | 7.903 m, rund 11 Hektar flach, guter Lagerplatz |
| Südostgrat | eigene Gratfelder mit Wechten |
| Hillary-Stufe | eigenes Feld auf 8.788 m, Fels 2 und Eis 2, große Wechte. Die 12 m sind in den Höhen nicht zu sehen und kommen aus der Recherche |
| Lager von 1953 | alle auf ihrer Höhe (höchstens 13 m daneben) und als Lagerplatz brauchbar |

## Vergleichsrouten

Aus der Tabelle im Konzept liegt nur eine Route in dieser Karte.

| Route | Soll im Konzept | In der Karte |
|---|---|---|
| Everest, Südostgrat | Offen („noch zu prüfen“) | Fels 3 und Eis 4 |

Fels 3 ist der Genfer Sporn, Eis 4 der Eisbruch. Zum Einordnen, ohne Sollwert im Konzept: Lhotse Normalweg 5 und 4, Everest Nordostgrat 6 und 5 (Zweite Stufe), Makalu Normalweg 4 und 3, Ama Dablam Südwestgrat 6 und 4.

## Was neu ist
- **Bessere Höhen im Himalaya.** Bisher wurden richtige NASA-Höhen verworfen, wenn die groben Daten daneben lagen. Am Makalu fehlte so der Gipfel. Das betrifft auch K2 und Nanga Parbat, wenn sie gebaut werden.
- **Grat, Spalten, Eisbruch.** Gratrouten laufen oben auf dem Grat, wo die Wechten sind. Eisbrüche sind auf der ganzen Breite schwer.
- **Punkte am Gelände berichtigt**, ohne die Recherche zu ändern.
- **Gefundener Fehler.** Was unter einer Wechte liegt, wurde bei Nord und Süd auf der falschen Seite gesucht. Im gemeinsamen Programm ist das inzwischen auch behoben.
- Alles mit Grund in `AENDERUNGEN.md`, alles Geschätzte in `offen.md` bei der Karte.

## Bilder
In `beispielbilder/muster_khumbu/`: `Uebersicht_Khumbu_Normalweg_v1.jpg`, `Lhotse_Suedwand_3D_v1.jpg`, `Lhotse_Suedwand_von_vorn_Route_v1.jpg`, dazu `Khumbu_Eisbruch_Felder_v1.jpg`. Alle Routen wurden auf Bildern angesehen, die meisten auf Karten von oben während des Baus. Everest, Lingtren, Imja Tse und Kangchungtse zuletzt noch einmal an der fertigen Karte.

## Fragen mit Vorschlag
1. **Sollwert für den Everest-Südostgrat.** Vorschlag: Fels 3 und Eis 4 ins Konzept eintragen.
2. **Eisbrüche überall schwer?** So ist es hier. Am Eiger könnte man neben einer Route noch durch einen Eisbruch spazieren, das ist nicht geprüft. Vorschlag: die Regel ins gemeinsame Programm übernehmen und den Eiger daraufhin ansehen.
3. **Lawinen im Khumbu halb so oft wie in den Alpen?** Vorschlag: so lassen und bei der Eichung mit den echten Unfallzahlen vergleichen.
4. **Nordseite.** Das Basislager im Rongbuk-Tal liegt außerhalb. Vorschlag: so lassen, der Weg dorthin gehört zum Anmarsch.
5. **Lager 9 von 1953.** Die Höhe ist nicht nachgelesen. Vorschlag: die Recherche prüft sie mit einer Quelle.
