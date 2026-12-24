# Bericht Musterkarte Dolomiten (Drei Zinnen, Stück 4.2)

Stand 24.12.2026. Fertig, beide Prüfungen sagen ja. Die Karte liegt in `edguy169/mountain-master-maps`, Ordner `massiv_08_tre_cime`.

| | |
|---|---|
| Fläche | 1.099 km² (geschätzt waren 992) |
| Felder | 612.230, davon 162.061 in Wänden |
| Routen | alle 126 Einträge der Recherche, 108 mit eigener Linie und 18 Verweise. Keine fiel weg |
| Gipfel | 11 Ziele und 395 Nebengipfel, 376 davon mit Namen. Zielgipfel höchstens 3 m neben der echten Höhe, nur die Torre Trieste ist 14 m zu niedrig |
| Größe | 163 MB |
| Bauzeit | rund 35 Minuten Bau in 16 Teilgebieten (zwei zugleich), 5 Minuten Zusammensetzen, bis 3,1 GB Speicher je Teilgebiet. Prüfen rund 14 Minuten |

## Was neu ist
- **Feine freie Höhen für die venezianische Seite.** Venetien hat Laserhöhen alle 5 m (Lizenz IODL 2.0), Südtirol alle 2,5 m, Lücken füllt eine italienische Karte mit 5 m. Civetta, Pelmo, Antelao und Tofanen haben damit ihre echte Form.
- **Dolomitfels.** Waagrechte Bänder, Kamine in tiefen Einschnitten, gelbe glatte Zonen und Überhänge an den Drei Zinnen, Civetta, Tofana di Rozes, Scotoni, Trieste und Pelmo.
- **Bänder bleiben Bänder.** Läuft durch eine Wand ein gemessenes Band, darf man darüber gehen, auch wenn die Wand sonst schwerer ist.
- **Normalwege, Klettersteige und Zustiege folgen den echten Wegen** aus OpenStreetMap.
- Jede Änderung mit Grund in `AENDERUNGEN.md`.

## Lagen (Nachtrag vom 24.12.2026)
- **22 Routen lagen in der Recherche auf der falschen Bergseite** (gemessen an der Himmelsrichtung im Namen), 15 davon in den Nordwänden der Großen und Westlichen Zinne. 105 der 126 Einträge sind um mehr als 100 m berichtigt.
- **23 Orte lagen mehr als 100 m daneben**, darunter die Coldaihütte (1,7 km), die Drei-Zinnen-Hütte (1,7 km) und die Lavaredohütte (450 m). Alle Hütten, die die Landkarte kennt, stehen jetzt höchstens 10 m neben ihrem Platz.
- Drei Fehler steckten auch in der ersten Fassung meiner Karte und sind behoben: Dülfer an der Großen Zinne, Südwestwand am Pelmo, Normalweg am Cristallo.
- Beim Normalweg der Tofana di Rozes meldet die Prüfung der Seiten noch „Nordwest statt Nordost“. Das stimmt so, der Weg geht durch die Nordostflanke auf den Nordgrat und erst von dort zum Gipfel.
- Alles steht in `lage.json`, geprüft wird mit `seiten.py`. Die Recherche ist unverändert.

## Steinschlag (Nachtrag vom 24.12.2026)
Die Angabe der Recherche gilt nur bei brüchigem Fels, in Rinnen oder wo die Gefahr beschrieben ist. „Hoch“ fiel dadurch an einer Stelle weg (Einstiegsriss der Solleder-Lettenbauer), dort zählt jetzt das Gelände. Gegen echte Routen gehalten: Westschlucht der Torre Trieste und das Amphitheater der Dimai an der Tofana di Rozes sind steinschlägig, die überhängenden Nordwände der Zinnen nicht.

## Geprüft
- `pruefen.py 8` FERTIG: ja. `widerspruch.py 8` WIDERSPRUCHSFREI: ja, Selbsttest 35 von 35. Die gemeinsamen Prüfungen sind unverändert.
- Alle 108 Routen auf Bildern angesehen, die großen Wände zusätzlich von vorn. Drei Bilder in `beispielbilder/muster_dolomiten/`.
- **Spiel.** Die Karte lädt in unter 3 Sekunden ohne Meldung. Die Welt lässt sich für 1965, 1985 und 2010 darauf bauen, alle 126 Einträge lassen sich als Weg anlegen (eigene Ladeprobe mit dem Spielkern, außerhalb des Projekts). Von den vorhandenen Prüfungen sind Daten, Karte, Gefahren und Gelände grün, zusammen 46. Sie rechnen aber selbst mit anderen Karten. Eine ganze Tour ist hier nicht gespielt.

## Annahmen
- Der Verlauf in den Wänden ist geschätzt. Belegt sind 2 Routen, teilweise belegt 55, geschätzt 51.
- Überhänge zeigt keine Höhenkarte. Lage und Größe der gelben Zonen sind aus Beschreibungen geschätzt.
- Im Norden endet das Stück bei Toblach gerade am Rand der Höhenkarte, dort ist das Pustertal.

## Fragen mit Vorschlag
1. **Gipfel in der Massivliste.** Große Zinne, Sorapiss, Pelmo und Cinque Torri stehen dort 120 bis 290 m daneben. Vorschlag: in der Liste berichtigen, wenn das gemeinsame Programm kommt. In der Karte stimmen sie schon.
2. **Vier Wände haben einen leichteren Weg über ein Band** als die Route oder die Steilheit sagt, drei davon an den Drei Zinnen. Vorschlag: so lassen, die Bänder sind gemessen.
3. **Größe.** 163 MB, weil fast das ganze Gebiet steiler Fels ist. Vorschlag: so lassen, der Eiger hat 181 MB.
4. **Nummer 8 gilt für zwei Stücke** (4.1 Marmolada und 4.2 Drei Zinnen). Vorschlag: Karten nach dem Ordner suchen statt nach der Nummer, so wie im Nachtrag schon geplant.
