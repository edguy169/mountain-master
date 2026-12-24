# PROBE, drei Karten zugleich mit dem gemeinsamen Programm

Stand 24.12.2026. Rax, Mount Adams und Illimani sind fertig und im Kartenprojekt, bei allen drei sagen beide Prüfungen ja. **Programm und Anleitung reichen, mit den Berichtigungen unten.** Vom Start bis alles oben lag, vergingen 36 Minuten.

## Ergebnis je Karte

| | 23.1 Rax | 126.1 Mount Adams | 117.1 Illimani |
|---|---|---|---|
| Höhen | 1 m (Österreich) | USA | nur 30 m |
| Fläche, Liste | 105 km², 113 | 165 km², 113 | 218 km², 113 |
| Felder | 47.228 | 30.510 | 71.179 |
| Routen, dazu Verweise | 9, 1 | 4, 2 | 25, 2 |
| Datenmenge | 14,4 MB | 11,1 MB | 14,7 MB |
| `pruefen.py`, `widerspruch.py` | ja, ja | ja, ja | ja, ja |
| Selbsttest | 35 von 35 | 36 von 36 | 36 von 36 |
| Bergseiten falsch, Hütten falsch | 0, 0 von 10 | 0, keine Hütten | 0, keine Hütten |

Übersicht und Hauptwand sind vom leitenden Chat angesehen, Routen und Hütten liegen auf der richtigen Seite. Bilder in `beispielbilder/probe/`. Alle drei laden im Spielkern ohne Fehler. Geschätztes steht je Karte in `offen.md`.

## Zeit und Speicher

| | Rax | Mount Adams | Illimani |
|---|---|---|---|
| Agent, Anfang bis Ende | rund 28 min | rund 25 min | rund 25 min |
| Handarbeit (nachschlagen, Lagen setzen, Bilder) | rund 12 min | 8 min | 11,5 min |
| Rechnen samt Warten auf Platz | rund 16 min | 16 min | 13 min |
| reine Rechenzeit aller Schritte | 7 min | 10 min | 12 min |
| größter Schritt | 2,6 GB | 2,7 GB | 2,7 GB |
| Abbrüche | keiner | keiner, eine Höhenkachel fehlte | einer (Fehler im Programm, behoben) |

Hand und Rechnen sind bei der Rax nur ungefähr getrennt. Die Schritte von zwei Karten liefen zugleich, die dritte wartete. Wegen Speicher brach nichts ab, mindestens 2,2 GB blieben frei. Die drei Agenten verbrauchten 270.000 bis 375.000 Token je Karte.

## Was heißt das für heute Nacht

Nach dem Kartenprojekt fehlen noch 280 Stücke, davon 26 Klettergärten, die Umrisse der Felsen von Hand brauchen. Von den 254 Massiven sind 153 klein.

**Gemessen ist nur die erste Zeile, und nur mit drei Karten. Der Rest ist hochgerechnet** nach Fläche und Zahl der Routen. Gerechnet ist mit eigenem Rechner je Chat und drei Agenten.

| Größe laut Liste | Karten | Karten je Chat und Stunde | Stunden zusammen |
|---|---|---|---|
| bis 150 km² | 153 | 4 (gemessen 5) | 38 |
| 150 bis 400 km² | 64 | 3 | 21 |
| 400 bis 800 km² | 26 | 1,5 | 17 |
| über 800 km² | 11 | 0,6 | 18 |
| zusammen | 254 | | rund 95 |

- Für rund 240 Massive in einer Nacht von acht Stunden braucht es **10 bis 12 Chats** mit je drei Agenten.
- Ein Chat schafft in acht Stunden rund 30 kleine oder 12 große Karten (400 bis 800 km²).
- Unsicher sind drei Dinge: große Karten wurden hier nicht gemessen, viele Chats bremsen sich vielleicht an den Diensten für Höhen und Wege gegenseitig aus, und die Recherche ist unterschiedlich gut.
- Hochgerechnet sind es 70 bis 90 Millionen Token für 240 Karten.

## Was hakte und behoben ist

Alles in `verfahren/programm/`, geprüft mit einem Ausschnitt am Eiger (beide Prüfungen ja).

| Fund | Folge | Jetzt |
|---|---|---|
| Für Gletscher in den Tropen gibt es keine Datei zur Fließmessung | alle Karten der tropischen Anden brachen ab | die Spalten werden geschätzt |
| Kartenliste und Recherche nennen verschiedene Gipfel, am Illimani 2,5 km auseinander. Bei 132 von 978 Bergen sind es über 300 m | das Programm hob den falschen Gipfel an | `neu.py` nimmt die Recherche und warnt |
| Eine Kachel des Höhendienstes kam nicht an | still schlechte Höhen auf 15 % der Karte Mount Adams | wird wiederholt und geteilt, sonst Warnung oder Abbruch |
| Auf der Südhalbkugel galt die Nordseite als Schattenseite | Eis und Schnee auf der falschen Seite | richtig herum |
| Der leichteste Weg wurde an der Rax zum Verweis auf einen Klettersteig | falscher Normalweg | folgt keiner Route mehr, die zwei Stufen schwerer ist |
| Wegpunkte mit gleichem Namen bekamen dieselbe Lage | falsche Punkte in der Karte, keine Prüfung merkt es | jeder behält seine Lage |
| Vulkane in den USA wurden als Granit angelegt | falsches Gestein | wird aus der Recherche erkannt |
| Warnungen standen nur in Einzelprotokollen | leicht zu übersehen | stehen mit `!` im Hauptprotokoll |
| Satellitenbild fehlte beim Setzen der Lagen, Bilder nur um Gipfel | mehr Handarbeit | beides geht |

In der Anleitung ergänzt sind Beispiele für das Setzen von Lagen, für Korrekturen und die Grenze von Hand, das Löschen alter Höhen, sparsame Klone und die Erfahrungen der drei Agenten.

## Noch offen im Programm

- Abschnitte auf einem Felsgrat springen manchmal auf ein höheres Gratfeld daneben und machen Zacken. Umgehung steht in der Anleitung. Eine Änderung träfe alle Gratrouten und braucht eine eigene Probe.
- `lagen.py gipfel` prüft nur die Hauptziele, nicht Nebengipfel und Lager.
- Bei einzelnen Bergen läuft die Grenze manchmal quer über eine Hochfläche. Das Programm warnt jetzt, gesetzt wird sie von Hand.
- `lagen.py rechnen` hat keiner der drei benutzt, alle haben von Hand gesetzt. Wie gut es grobe Fehler auffängt, zeigt diese Probe nicht.

## Fragen mit Vorschlag

1. **Fertige Karten auf fehlende Höhenkacheln prüfen?** Vor der Berichtigung konnte beim Laden still eine Kachel fehlen, etwa bei Karten in den USA und Norwegen. Vorschlag: der Chat, der die Karte gebaut hat, sieht im Protokoll nach, ob die Höhen vollständig waren.
2. **Kartenliste berichtigen?** Bei 132 Bergen weicht die Lage um über 300 m ab, bei einigen in Afghanistan um bis zu 97 km. Vorschlag: vor dem Bau dieser Karten prüft ein Chat die Lagen, denn dort kann auch der Kasten der Karte falsch liegen.
3. **Rax ohne Preinerwand und Höllental?** Die Recherche hat dort keine Routen. Vorschlag: später nachtragen, dafür ist kein Neubau nötig.
