# Nacht, Liste H: Wüste, Türme, Afrika, Tepuis, Mexiko

Beginn 24.12.2026, 22:20 Uhr. Eine Zeile je fertige Karte, laufend ergänzt. Drei Agenten zugleich (Opus 5.6, wie beim Kartenbau festgelegt), jede Karte vor dem Hochladen angesehen (Übersicht und Hauptwand).

| Karte | km² | Felder | Routen, dazu Verweise | MB | `pruefen.py`, `widerspruch.py` | Falsche Lagen, berichtigt | Annahmen |
|---|---|---|---|---|---|---|---|
| 172.1 Navajo Volcanic Field | 116,4 | 5.384 | 4, 2 | 2,5 | ja, ja | Alle vier Routen neu gelegt (Recherche lag bis rund 100 m daneben, Black Bowl, Colorado Col, Rappel Gully, Scharte am Horn und Biwak berichtigt), Gipfel um 45 m nach Westen gerückt, Moby Dike beginnt jetzt am Wandfuß im Westen. | Genaue Seillängen geschätzt nach Laserscan und Beschreibungen, Sturzstelle von 1937 geschätzt, Ebene überall Tonschiefer mit Geröll ohne eigene Sandflächen, Festigkeit geschätzt, kein Schnee und keine Lawinen, Karte ist ein Rechteck um alle Gesteinsmauern. |
| 278.1 Zion Canyon | 70,2 | 61.437 | 20, 3 | 24,3 | ja, ja | Südseite des Great White Throne lag rund 600 m zu weit nördlich auf der Gipfelfläche. Days of No Future und South of Heaven von der Südwand in die Nordwand unter Scout Lookout, Dancin' With The Devil in die Ostwand (Wert 7 statt 5). Civil Disobedience jetzt rechts der Lowe Route, Lucifer's Ladder links von Angel Hair, Apollyon, Nordostpfeiler, Südwestpfeiler und Walter's Wiggles an ihren Platz gerückt. | Abstände der Linien in der Nordwand, Platz von Empty Pages und Angel Hair, Verlauf in der Nordwestwand des Great White Throne, Festigkeit des Sandsteins und Baumgrenze 3300 m. Fünf Wandrouten enden oben am Kettenweg statt am Gipfel. |
| 161.1 Devils Tower | 20,7 | 6.118 | 26, 1 | 2,8 | ja, ja | Alle 26 Linien neu auf den Laserscan gelegt, Adventurous Daze von der Ostwand an die Westwand, Casper College an den Pfeiler Belle Fourche Buttress, McCarthy North Face in die Verschneidung der Nordwand, Meadows auf 1503 statt 1525 m, Teachers Lounge auf 1454 statt 1500 m, Gipfel 30 m nach Norden | Einzelne Risse um einige Meter auseinandergerückt und Standhöhen geschätzt, Abstieg durch die Bowling Alley, Gesteinsschichten nach Höhe eingeteilt, Festigkeit geschätzt, kein Schnee und keine Lawinen, Karte 21 statt 113 km² bis ins nächste Tal |
| 173.2 Fisher Towers, The Titan | 86,0 | 23.509 | 3, 2 | 12,3 | ja, ja | Finger of Fate begann laut Recherche auf 1.640 m, der Einstieg liegt in der Nische am Nordende auf rund 1.695 m, alle Punkte am Grat neu gesetzt. Startpunkt am Titan Trail lag auf dem Rücken statt auf dem Weg. Sundevil Chimney und World’s End an der Südwand neu gesetzt, World’s End 15 m weiter rechts. | Genauer Verlauf der drei Routen in der Wand und die Spur des Zustiegs unter der Ostseite sind geschätzt. Fels überall brüchiger Sandstein. Sand und fester Boden nach der Farbe im Satellitenbild. Die Nachbartürme haben noch keine Routen. |
| 173.1 Castleton Tower | 0,1 | 317 | 12, 1 | 0,8 | ja, ja | Gipfelpunkt lag am Südrand des Turms, 18 m neben dem höchsten Punkt, in der Massivliste berichtigt. Die Einstiege lagen im Süden rund 10 m vor der Wand und im Norden rund 10 m im Fels, alle 12 Routen am Laserscan neu gesetzt. Der Punkt für den Grat zur Rectory lag 20 m zu weit westlich. | Verlauf in der Wand überall geschätzt. North Chimney im tiefen Einschnitt der Nordwand und West Face im großen Spalt der Westwand sind angenommen, The Ivory Tower an der Nordostkante ist geraten. The Rectory, The Priest und The Nuns fehlen, weil es keine Recherche gibt. |
| 256.1 Black Canyon of the Gunnison | 54,3 | 36.699 | 21, 2 | 12,0 | ja, ja | North Chasm View Wall lag in der Kartenliste rund 1,7 km daneben an der Painted Wall, jetzt am Schluchtrand über der Nase (38,58262 / -107,70925); alle 19 Kletterrouten auf Wandfuß und Rand gesetzt, Air Voyage links statt rechts der Diagonal, Zeltplatz, Cruise Gully und Schlucht SOB gerückt, Wege am Rand auf Chasm View Trail und North Vista Trail gelegt | Abstand der Linien in beiden Wänden, Umriss des Quarzmonzonits und Sandstein ab 2.450 m geschätzt; Grenze von Hand mit 54 statt 113 km², Routen beginnen am Wandfuß und nicht am Fluss, kein Schnee und keine Lawinen |

## Hängt

Bisher keine.

## Alte Karte Wadi Rum

Kommt nach der Liste.

## Fragen mit Vorschlag

1. Great White Throne (Zion): neben der Südseite (5.7) bleibt ein Weg mit Fels 4 offen, das Programm sperrt neben Routen erst ab 50 Grad Steilheit. Beide Prüfungen sagen trotzdem ja. Vorschlag: so lassen und erst ändern, wenn die Sperre im gemeinsamen Programm einmal überarbeitet wird.
2. Black Canyon: In der Kartenliste (`daten/massivliste.json`) stehen die Höhen falsch, North Chasm View Wall 2.216 m (Laserscan am Rand 2.358 m) und Painted Wall 0 m (Laserscan 2.402 m). Die Karte selbst hat die richtigen. Vorschlag: beide Werte in der Liste durch die des Laserscans ersetzen, sobald niemand mehr gleichzeitig daran arbeitet.
3. Castleton Tower: The Rectory, The Priest und The Nuns stehen daneben, haben aber keine Recherche und fehlen. Vorschlag: so lassen, bei Bedarf später nachforschen.
