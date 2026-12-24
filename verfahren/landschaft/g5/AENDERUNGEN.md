# Was gegenüber dem gemeinsamen Bauprogramm geändert ist (G5, Bernina und Ortler)

Ausgangspunkt ist die Kopie von Patagonien (24.12.2026, 14:03 Uhr), weil dort viele allgemeine Verbesserungen schon drin sind (Ausschnitt zum Ausprobieren, Verweise für Abstiege, eigene Linie bei vielen Routen nebeneinander, Werte nach Steilheit, kein Wald über der Baumgrenze). Alles zu den Türmen (`tuerme.py`, `grenze_punkte`) ist weggelassen. Die beiden Prüfungen sind die gemeinsamen in `verfahren/`. Die Konfig liegt in `verfahren/konfig/`.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| `hoehen.py` (neu), `laden.py` | Höhen aus mehreren Landesquellen nacheinander (`hoehen_quellen` in der Konfig): Schweiz 2 m, Lombardei 5 m, Südtirol 2,5 m, Trentino 1 und 2 m, Rest 10 m. An der Grenze wird die nächste Quelle an die vorige angeglichen, der Unterschied läuft über 150 m aus | Die Karten gehen über Landesgrenzen, das gemeinsame Programm kennt nur die Schweiz | ja |
| `laden.py`, `stueck.py`, `bau.py` | Recherche aus mehreren Ordnern (`recherche: [29,30]`) | Ein Stück enthält mehrere alte Nummern | ja |
| `laden.py` | Rand der groben Höhen in der Konfig (`grob_rand`) | Das tiefe Tal außen herum lag außerhalb des Ausschnitts | ja |
| `stueck.py`, `einheiten` | Zusammen bleiben nur Berge, die die Konfig nennt (`einheit_zusammen`) | Sonst wäre die Einheit mit allen Zielen zu groß für den Speicher. Routen über Einheiten verbindet das Programm seit Schritt 4c | ja |
| `stueck.py`, `alle` | Kleine Einheiten laufen zu zweit nebeneinander, große allein | Bauzeit | ja |
| `bau.py`, `nordgestein`, `stueck.py` | Mehrere Gesteine als Umrisse in der Konfig (`gestein.gebiete`) | Bisher nur eine Linie Nord und Süd. Hier Granit, Serpentin, Gneis und beim Ortler Dolomit, Phyllit, Tonalit | ja |
| `bau.py` | Auch „Abstieg ...“ wird ein Verweis, wenn er einer Route folgt | In dieser Recherche heißen die Abstiege so | ja |
| `gefahren.py` | Nord und Süd beim Abbruch der Wechten richtig herum | Fehler aus dem gemeinsamen Programm, dort seit 24.12.2026, 14:10 Uhr behoben. Die Gefahren beider Karten sind danach gerechnet | ja, schon drin |
| `grenze.py`, `stueck_punkte` | Grenze aus Punkten in Tälern und auf Pässen (`grenze_punkte`), dazwischen der tiefste Weg (aus Patagonien) | Beim Ortler gäbe das Verfahren mit selbständigen Bergen 2.800 km² und schnitte durch die Brenta | ja |
| `stueck.py`, `einheiten` | Größe der Einheiten in der Konfig (`einheit_prom`, `einheit_gross`) | Einheiten über 200 km² brauchen mehr als 7 GB Speicher | ja |
| `wegpunkte.py` (neu, aus G2), `bau.py` | Wegpunkte liegen auf dem wirklichen Grat, in der Rinne oder in der Wand, Hütten und Scharten nach OpenStreetMap, dazwischen Zwischenpunkte. Neu gegenüber G2: Punkte an einem Gratabschnitt rasten auf der Gratschneide ein, Wandrouten bleiben auf 40 m bei der Linie der Recherche (sonst laufen 20 Routen am Badile in einer Spur), gleiche Namen an verschiedenen Bergen werden nicht verwechselt | Die Nordkante am Badile lief sonst durch die Nordostwand | ja |
| `bau.py`, `punkt` | Liegt der Punkt einer Route genau auf dem Gelände, gilt das Gelände und nicht die Wand daneben (aus G4) | Routen sprangen in Rinnen zwischen den Wänden hin und her | ja |
| `hoehen.py`, `loecher` | Einzelne Fehlpunkte in den Rohdaten (bis 250 m zu tief) werden aus der Umgebung gefüllt | In der Lombardei fünf Stellen, eine davon gab drei Felder mit 250 m Höhe | ja |
| `dolomit.py` (aus Dolomiten), `bau.py` | Waagerechte Bankung für Griffe und Kamine, nur in Gesteinsgebieten mit `bankung` | Brenta und Ortler sind Kalk und Dolomit | ja |
| `bau.py`, `gelaende` | Heller Granit in der Sonne gilt nicht mehr als Firn (Schnee ist weiß oder bläulich) | Der Gipfel des Badile lag unter Firn | ja |
| `bau.py`, `routen_felder` | Ein Eisabschnitt macht aus Wanderweg oder flachem Geröll im Zustieg kein Kletterfeld | sonst schmale Kletterfelder ohne Form auf der Moräne | ja |
| `lagepruefung.py` (neu) | Himmelsrichtung im Namen gegen die Seite der Linie, Hütten gegen die Landkarte, Lage der Recherche und Lage jetzt nebeneinander | Nachtrag vom 24.12.2026, Punkt 1 | ja |
| `wegpunkte.py` | Einstieg einer Wandroute bleibt auf der Bergseite der Recherche. Wahre Lagen von Hütten und Scharten stehen in der Konfig (`wegpunkte_korrektur`) | Die Westwandrouten am Crozzon liefen durch die Nordostwand, Hütten lagen bis 1,9 km daneben | ja |
| `bau.py` | Steinschlag aus der Recherche nur bei brüchigem Fels, in Rinnen oder wo der Abschnitt ihn nennt | Nachtrag vom 24.12.2026, Punkt 2 | ja |
| `bau.py` | Keine Wanderwege auf Gletschern | Nachtrag vom 24.12.2026, Punkt 3 | ja |
| `wegpunkte.py`, `bau.py` | Zusätzliche Punkte für einzelne Routen (`wegpunkte_einfuegen` in der Konfig, mit Grund), auf Wunsch mit geteiltem Abschnitt | Zustiege liefen über die falsche Seite (Cassin über den Gletscher, Westwände am Crozzon durch den Nordsporn) | ja |
| `bau.py` | Beginnt die Beschreibung erst am Wandfuß, bekommt der Weg von der Hütte einen eigenen leichten Abschnitt | Sonst galt schon auf dem Weg von der Hütte der Grad der Wand | ja |
| `bau.py` | Liegt in einer Einheit nur der Zustieg oder ein leichtes Stück, fällt die Route nicht mehr aus der Karte | Zehn Routen über den Tschiervagletscher waren verschwunden | ja |
| `bau.py` | Eine Überschreitung darf zu ihrem Ausgangspunkt zurückkehren | Der ganze Berg galt als Umweg und wurde weggeschnitten | ja |
| `bau.py` | Kurze Abseilstellen liegen in der Wand, aufeinander folgende bleiben getrennt | Abstieg vom Campanile Basso | ja |
| `bau.py` | Landreste bis 12 Punkte zwischen Wasser und Grenze werden Wasser. Einzelne kleine Wände lassen sich in der Konfig weglassen (`waende_weglassen`) | Drei Felder ohne brauchbare Form | ja |
| `bilder.py`, `strahl.c`, `veroeffentlichen.py` | Unverändert aus G3 übernommen | Bilder und Ablage im Kartenprojekt | steht in G3 |
