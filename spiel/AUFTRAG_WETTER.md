# Auftrag WETTER, Wind am Körper, Schnee und Regen (freigegeben, Auftraggeber, 02.01.2027, 0:50, Chat G1)

Vor den Achttausendern fertig, weil es die Messung ändert. Was geändert ist, sofort in `BRUECKE.md` an S4e melden.

## 1. Wind auf den Kletterer (Auftraggeber, 02.01.2027)

Heute wirkt nur Sturm auf schwere Stellen (1,5 Punkte), kräftiger Wind macht nur kalt, auf leichtem Gelände bremst nicht einmal Sturm, Orkan ist beim Klettern wie Sturm. Keine neue Mechanik, nur die vorhandenen Windstufen ausbauen.

| Stufe | Klettern | Gehen | Dazu |
|---|---|---|---|
| Kräftig, 30 bis 59 km/h | 0,5 Punkte schwerer (ANNAHME) | 1,15-mal so lang (ANNAHME) | |
| Sturm, ab 60 | 1,5 Punkte wie heute | 1,5-mal so lang (so steht es im Konzept für das Anlegen des Wegs) | |
| Orkan, ab 100 | 3 Punkte (ANNAHME) | 2-mal so lang (ANNAHME) | Auf Graten und ausgesetzten Stellen kann er einen umwerfen. Dafür den vorhandenen Ausrutscher nehmen, keine eigene Unfallart |

- Gerechnet wird mit dem Wind, der an der Stelle ankommt, also mit Windschutz im Tal und auf der geschützten Seite. Hinauf, hinunter, mit Seil, am Fixseil, auf Touren, Expeditionen, Abenteuern und fernen Touren gleich.
- Gewitter bleibt, wie es ist.
- Die Leute wissen es: Zeit, Umkehr und Vorausschau rechnen mit dem Wind, den sie erwarten. Der Spieler sieht den Grund, wenn es langsamer geht.
- Werte in `daten/`, als Annahme in `ZAHLEN_OFFEN.md`. Nicht nach der Zahl der Toten einstellen.

## 2. Schnee oder Regen unter 5.000 m

Dein Fund aus KARTEN-S 10: Auf 4.435 m an der Annapurna 2.133 mm Schnee und 506 mm Regen im Spiel, gemessen 1.408 und 2.089 (Putkonen 2004). Ursache suchen (Schneegrenze bei 1 Grad, Tagesgang, Temperatur im Monsun, Menge je Höhe) und beheben, für alle Gegenden gleich. Danach prüfen: die 23 Mittelpunkte und Messwerte in `WETTERWERTE_v4.md`, Schneemengen oben dürfen sich nicht ungewollt ändern.

## 3. Richtung der Lawinen

An Annapurna, Dhaulagiri und Cho Oyu verteilt das Spiel die Richtung gleichmäßig, in der Karte liegt mehr im Norden. Das Spiel nimmt die Richtung der Karte.

## 4. Zwei Werte beim Wind (`ZAHLEN_OFFEN.md`, 02.01.2027)

K2 im Januar am Gipfel 73 km/h im Spiel, 97 echt, im Juli 46 gegen 54. Patagonien rund 20 % über den eigenen Messwerten. Ursache suchen und nur beheben, wenn sie allgemein ist (Zunahme mit der Höhe, Rechnung der Phasen), nicht einzeln je Berg drehen.

## 5. Kleines

`bergspur` bricht ab (`Bergmessung.cs` ruft `Kraft` mit einer Angabe zu wenig auf), wenn S4e es nicht schon behoben hat. Platzhalter „Prüfungen“ in `KARTEN_STELLEN.md` Abschnitt 10 füllen.

Bericht `spiel/BERICHT_WETTER.md`, mit einer kurzen Messung vorher und nachher an Everest, Manaslu, Matterhorn und Denali, nur berichten.
