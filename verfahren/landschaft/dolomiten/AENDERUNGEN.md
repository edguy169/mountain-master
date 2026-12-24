# Was gegenüber dem gemeinsamen Bauprogramm geändert ist

Ausgangspunkt ist `verfahren/` vom 24.12.2026 (Stand nach Schritt 4c). „Allgemein“ heißt, die Änderung wäre in der gemeinsamen Fassung sinnvoll. Die beiden Prüfungen (`pruefen.py`, `widerspruch.py`) sind nicht kopiert, benutzt werden die in `verfahren/`. Die Konfig liegt wie bei allen Karten in `verfahren/konfig/massiv_08.json`. Unverändert sind `form.py`, `kern.c`, `nebengipfel.py`, `kontrollbild.py`.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| alle | Pfade eine Ebene tiefer, `bau.sh` ersetzt durch `alles_laden.sh`, `alles_bauen.sh` (zwei Einheiten zugleich) und `alles_pruefen.sh` | eigene Kopie, zwei Rechenkerne | zwei zugleich ja |
| `quellen.py` (neu) | Höhen aus drei Quellen: Südtirol 2,5 m, Venetien Laser 5 m, Italien 5 m für Lücken. Messfehler (Löcher und Spitzen) raus, weiche Nähte | Die Wände stehen zu zwei Dritteln in Venetien, dort gab es bisher keine feinen Höhen im Programm | ja, für alle Dolomitenkarten |
| `geduld.py` (neu), `laden.py` | Sagt der Kartenserver von OpenStreetMap „später“, wird gewartet, jede Antwort wird aufgehoben | Vorher fehlten diese Kacheln ohne Fehlermeldung | ja, wichtig |
| `lage.py`, `lage.json` (neu) | Setzt Gipfel, Orte, Wandfüße und Routen auf das genaue Gelände. Die Recherche bleibt unverändert | Viele geschätzte Lagen lagen 100 bis 1.000 m daneben, oft auf dem falschen Turm | ja, für alle Karten mit geschätzten Lagen |
| `wandblick.py`, `bild_vorn.py` (neu) | Wand von vorn aus dem Gelände mit Metern entlang der Wand, dasselbe aus der fertigen Karte mit Schwierigkeit und Routen | Damit lassen sich Linien in eine Wand setzen und danach ansehen | ja |
| `wegsuche.py` (neu) | Normalwege und Klettersteige folgen den Wegen aus OpenStreetMap, dazwischen dem günstigsten Gelände. Wegpunkte kommen dorthin, wo der Weg ihre Höhe erreicht | Die Höhen der Recherche treffen den Weg dann meist auf wenige Meter | ja, wichtig |
| `dolomit.py` (neu), in `bau.py` eingehängt | Waagrechte Schichtung für die Griffe, gelbe glatte Zonen als eigenes Gestein, Kamine in tiefen Einschnitten, Überhänge und Dächer aus der Konfig (`zonen`) | neu in dieser Landschaft. Höhendaten zeigen keinen Überhang | ja, für Kalk und Dolomit |
| `laden.py`, `recherche` | Nur Dateien der eigenen Ziele | Stück 4.1 und 4.2 haben denselben Rechercheordner | ja |
| `laden.py` | Gletscher auch für ein Stück ohne eigenen Umriss | kleiner Ausschnitt | ja |
| `gefahren.py` | Abbruch der Wechten: Nord und Süd waren vertauscht (`30*(-np.cos(na))*-1` heißt jetzt `30*(-np.cos(na))`). Gefahren danach neu gerechnet | Fehler im gemeinsamen Programm, dort seit 24.12.2026, 14:10 Uhr behoben | ja, schon übernommen |
| `grenze.py` | Stück und richtige Gipfellagen aus der Konfig | Mehrere Gipfel stehen in der Liste bis 260 m daneben | ja |
| `stueck.py`, `einheiten` | Einheiten mit Routen nur verbinden, wenn sie aneinandergrenzen und zusammen höchstens 110 km² haben (aus G6) | Elf Ziele über 1.100 km² verteilt | ja |
| `stueck.py`, `wandwerte` | Wand ohne Route, durch die ein gemessenes Band oder eine Rampe läuft, bekommt deren Wert als Vergleich, mit Grund in der Konfig | Bänder gehören zu den Dolomiten. Sie wegzurechnen wäre falsches Gelände | ja |
| `bau.py`, `waende_sperren` | Geht die Sperre für einen Wert nicht, wird der nächstkleinere versucht und vermerkt | wie eben | ja |
| `bau.py`, `gipfel_sperren` | Kein Weg vom Fuß zu einem Zielgipfel ist leichter als seine leichteste echte Route (aus Patagonien) | Türme wie die Torre Trieste | ja |
| `bau.py`, Fuß und Kante der Wand | Ein steiles Wandfeld gehört zum schweren Abschnitt, nicht zum Zustieg | Sonst stand am Fuß jeder Nordwand ein Band mit Wert 1 | ja |
| `bau.py`, Werte auf der Route | Flacher Absatz nicht so schwer wie der Abschnitt, steiles Feld in leichtem Abschnitt mit Mindestwert, schwerste Stelle auf steilem Feld, `folgt` breiter, gezeichnete Linie ohne Umwege (aus Patagonien) | siehe dort | ja |
| `bau.py`, `neben` | Mehr Versuche für eine eigene Linie, bis zu 60 Runden (aus Patagonien) | viele Routen dicht nebeneinander in den Nordwänden der Zinnen | ja |
| `bau.py`, `punkt` und Form | Leichter Abschnitt in einer Schlucht springt nicht auf die Wand daneben. Formregeln bis zu 10 Runden und mit derselben Fläche wie in der Prüfung (aus Wadi Rum) | siehe dort | ja |
| `bau.py` | Kein Wald über der Baumgrenze (aus Patagonien) | dunkle Felsschatten galten als Wald | ja |
| `packung.py` | Stufen nie kleiner als 0 (aus Patagonien) | kleiner Ausschnitt | ja |
| `ausgabe.py`, `stueck.py` | Lizenzhinweise der Höhen aus der Konfig | drei neue Quellen | ja |
| `seiten.py` (neu) | Prüft die Himmelsrichtung im Namen gegen die Bergseite und jede Hütte gegen die Landkarte | Nachtrag vom 24.12.2026, die beiden Prüfungen merken das nicht | ja, wichtig |
| `laden.py`, Steinschlag | Angabe der Recherche nur bei brüchigem Fels, in Rinnen oder wo beschrieben | Nachtrag vom 24.12.2026 | ja |
| `wegsuche.py zustiege`, `lage.py` | Zustiege der Wandrouten auf Wegen. Ein Abschnitt endet genau an seinem Wegpunkt (`ende_wp`) | Sonst begann der schwere Teil schon im Zustieg, wenn der Weg vorher auf derselben Höhe war | ja, wichtig |
| `bau.py`, Teilstücke | Liegt in einer Einheit nur der Zustieg einer Route, dürfen mehrere Routen denselben Weg nehmen | Sonst fielen drei Routen am Pelmo aus der Karte | ja, wichtig |
| `bau.py`, Wanderweg im schweren Abschnitt | gehört zum nächsten leichten Abschnitt | Als Kletterfeld hatte er keine Form | ja |
| `bau.py`, `wandstueck` | Einzelne Randpunkte eines Wandnetzes rücken auf das Gelände (höchstens 12 m) | ein Punkt lag daneben | ja |
| `bau.py`, Reste im Wasser | Neben Wasser zählt auch ein Wandnetz als Rand | Zwei winzige Felder in einer Klamm | ja |
| `grenze.py` | Randlinie auch dann geschlossen, wenn das Stück den Rand der Höhenkarte berührt | Norden bei Toblach | ja |
