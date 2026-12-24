# Bericht S1, Welt am Berg

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S1.md`, Coding-Plan `konzept/Codingplan_Prototyp_v5.md`, Konzept v444.

## Kurz gesagt

Alle vier Pakete sind fertig und unter Linux geprüft. Jede Probe ergibt in C# dasselbe wie in Python. Keine Rechnung liest oder schreibt dabei eine Datei, das zählt der Kern selbst und zusätzlich das Betriebssystem. Unter Windows ist noch nichts gelaufen.

| Paket | Stand | Geprüft mit |
|---|---|---|
| S1.1 Gelände | fertig | Yosemite und Eiger. Alle Felder, alle 4,7 Millionen Schritte zwischen Nachbarn, alle Wandnetze und Höhen gleich wie Python |
| S1.2 Jahr und Stand der Welt | fertig | Jedes Jahr von 1963 bis 2020, gegen eine zweite, unabhängige Rechnung in Python |
| S1.3 Wetter | fertig | Zwölf Jahre an sechs Bergen, alle 186 Zonen, Mai 2020, Tageslicht auf die Minute, alles gleich wie Python |
| S1.4 Eigene Karte | fertig | Alle sieben Lagen aus `karte_probe.py` und die ganze Rechnung aus `wissen_lernen.py`, alles gleich wie Python |

Der eine Gesamtlauf am Ende (mit den Prüfungen von S0 und S2) dauerte 77 Sekunden, 102 Prüfungen und 9 Proben, alles grün.

## Zeiten (Linux, hier gemessen)

| Was | Zeit | Grenze |
|---|---|---|
| Yosemite betreten | 0,1 bis 0,3 s | 5 s |
| Eiger betreten (748.514 Felder, 155 MB) | 0,5 bis 0,9 s | 5 s |
| Welt für eine Tour bauen (Jahr, Wetter, Wissen der Szene) | 0,02 s | 5 s |
| Eine Woche Wetter in 21 Höhen mit Vorhersage, 1963 und 2019 | je 6 ms | gleich schnell |
| Drei Linien auf den Eiger vorschlagen | 0,14 s | 1 s |
| Sechs Leute überlegen weiter, Umweg oder zurück | 0,18 s | 1 s |
| Sechs Leute lernen nebenbei nach einem Abschnitt | 0,08 s | 1 s |
| Einer schaut mit dem Fernglas | 0,02 s | 0,2 s |

Im Arbeitsspeicher braucht der Eiger rund 280 MB, Yosemite rund 70 MB. Im Spielstand kostet ein Kletterer, der sehr viel gesehen hat, in Yosemite rund 25 KB. Wer nur weiß, was alle wissen, kostet fast nichts.

## Was es gibt

- **Gelände.** `Spielkern.Starte()` liest `daten/` und die Liste der Gegenden. Geladen wird eine Gegend erst mit `Spielkern.Betrete(ordner)`, also nach Auswahl. Danach steht alles in `Spielkern.Gelaende`: Nachbarn, Routen nach Kennung, Berg und Feld, Abschnitte, Orte und Felder in der Nähe, Wandnetze.
- **Welt einer Tour.** `Spielkern.BaueWelt(jahr)` macht daraus `Spielkern.Welt` mit Jahr, Wetter, Vorhersage, Wegsuche und der eigenen Karte je Kletterer (`Welt.Karte(nummer)`). Sie wird mit dem Spielstand gespeichert und geladen.
- **Jahr.** Ausrüstung mit englischen und deutschen Namen, Hochträger, bekannte Routen, Höhenmedizin, Funk, Hubschrauber, Hütten nach Baujahr.
- **Wetter.** Wetter je Tag, Zone und Höhe, Umschwung, Vorhersage aus Himmel, Radio oder eigenem Dienst, Tageslicht.
- **Eigene Karte.** Wissen je Feld mit Spanne und Irrtum, Klettern, Vorbeigehen, Fernglas, Zuschauen, Bilder, Erzählen, letzter Stand von Lagern und Gruppen, Warnung nach einem Abgang, Linien suchen, Auswege, Vermisste suchen. `Karte.Anzeige` gibt der Oberfläche die Spanne wie „4 bis 7“ (P110).

**Neue Datei** `daten/werte_nach_jahr.json` mit den Zahlen aus P80, die eine Tour braucht (Vorhersage, Bilder, Funk, Hubschrauber, Sauerstoffflasche). Sie standen bisher nur im Konzept.

## Kartenformat

Schritt 4c war bis zum Ende dieses Strangs nicht hochgeladen. Eingelesen wird nur in `spiel/kern/Daten/Massiv.cs`, nur diese Datei muss danach angepasst werden. Die Proben zeigen dann sofort, ob alles noch gleich ist.

## Routen, bei denen Jahr und „vor 1963“ offen sind

Sie gelten in jedem Jahr als unbekannt, so wie im Auftrag.

| Gegend | Kennung | Name |
|---|---|---|
| Yosemite | MM_NEU_EL_CAPITAN_EAST_LEDGES | East Ledges (Abstieg) |
| Yosemite | MM_NEU_EL_CAPITAN_WANDERWEG | Wanderweg von Norden |
| Yosemite | MM_NEU_LEANING_TOWER_ABSTIEG | Abseilen durch die Rinne auf der Südseite |
| Yosemite | MM_NEU_MIDDLE_CATHEDRAL_KAT_WALK | Kat Walk und Rinne zum Higher Cathedral Rock |
| Yosemite | MM_NEU_MOUNT_WATKINS_NORDRUECKEN | Rücken von Norden |
| Yosemite | MM_NEU_SENTINEL_ROCK_ABSTIEGSRINNE | Rinne auf der Südostseite |
| Yosemite | MM_NEU_WASHINGTON_COLUMN_NORTH_DOME_GULLY | North Dome Gully |
| Eiger | ROUTE_JUNGFRAU_NORTHWEST_ROTBRAETTGRAT | Nordwestgrat (Rotbrättgrat) |
| Eiger | ROUTE_JUNGFRAU_EAST_FACE_RUBI_ROUTE | Ostwand, Route Rubi (nur Name) |
| Eiger | ROUTE_JUNGFRAU_NORTHWEST_FISCHER_RIB | Nordwestrippe, Fischer-Rippe (nur Name) |
| Eiger | ROUTE_MOENCH_NORTHEAST_RIDGE | Nordostgrat |
| Eiger | ROUTE_MOENCH_EAST_RIDGE_NORTHEAST_ARM | Nordostarm des Ostgrates (nur Name) |
| Eiger | ROUTE_MOENCH_MOENCHEXPRESS | Mönchexpress (sicher nach 1962, Jahr fehlt, nur Name) |

Dazu haben vier Hütten kein Baujahr und stehen deshalb in jedem Jahr: Ostegghütte, Rottalhütte, Silberhornhütte, Schmadrihütte.

## Fehler und Widersprüche in den Vorlagen und Daten

An `verfahren/spiel/` ist nichts geändert. Für den Vergleich rechnet C# dort wie Python, im Spiel gilt die rechte Spalte.

| Wo | Was | Im Spiel |
|---|---|---|
| `karte.py`, Stunden einer Linie | Rechnet jeden Schritt mit 60 m, das passt nur zum Testgelände. Am echten Berg sind Felder bis 300 m groß | Echte Länge |
| `karte.py`, Vermisste suchen | Sucht die nächste Stelle der Linie nach der Feldnummer statt nach der Entfernung | Kürzester Weg |
| `karte.py`, unterwegs | Meidet Stellen mit Lawine oder Steinschlag auch noch, wenn die Warnung abgelaufen ist | Nur solange sie gilt |
| `karte.py`, Können | Ein Wert für die ganze Linie, Fels oder Eis | Je Feld das passende |
| `karte.py`, Spanne | Feste 1,5 und 2, ohne das Können aus P221 | Nach Orientierung und Risikoeinschätzung |
| `wissen_lernen.py`, Spanne mit Fernglas | Hängt an der Orientierung, im Konzept sind es für alle 0,5 (P221, P224) | 0,5 für alle |
| `wissen_lernen.py` am Eiger | Bricht ab, weil 13 Routen dort nur einen Namen und keinen Verlauf haben. Laut P222 soll der Vergleich an jedem neuen Massiv mitlaufen | Solche Routen werden übergangen |
| Middle Cathedral Rock, East Buttress | Karte sagt 1954, `erfolge_bis_1962.json` sagt 1955 (dort als Korrektur vermerkt) | Ohne Folgen, beides vor 1963 |
| Prüfungen aus S0 | 10 waren rot, seit der Eiger als Erster in `massive/index.json` steht | Behoben, es zählt die Auswahl |

## Annahmen (im Code markiert)

1. Eine Route ist ab dem 1. Januar nach ihrem Jahr bekannt. Das Konzept sagt „nach einem halben Jahr“, die Karte kennt nur das Jahr.
2. Von einem Versuch kennt man die Felder bis zum Umkehrpunkt unsicher (Konzept, „nur grob“).
3. Die Trefferquote der Vorhersage und die Zahl der guten Hochträger ändern sich zwischen den Jahren gleichmäßig.
4. Als Wetter eines Tages gilt in der Vorhersage die Phase um 8 Uhr morgens. Liegt sie bei „schlecht“ falsch, kommt gleich oft „gut“ oder „Sturm“.
5. Den Umschwung merkt man zwischen Risikoeinschätzung 3, 5 und 8 gleitend früher.
6. Nach 14 Tagen Zuschauen hat man auch die Gefahren gesehen, die man vorher übersehen hatte.
7. Lawinen erkennt man als ganzen Hang oder gar nicht, Steinschlag und Seracs je Feld.

## Fragen mit Vorschlag

1. **Abstiege und leichte Wege in Yosemite.** Die sieben Wege aus der Liste oben sind einfache Wege und Abstiege. Ohne sie kennt auch 2020 niemand den üblichen Abstieg vom El Capitan. Vorschlag: In der Recherche alle sieben als „vor 1963“ eintragen, wenn nichts dagegen spricht. Am Code ändert sich nichts.
2. **Wanderwege.** Nach dem Konzept ist alles außer den Kletterrouten grau, also auch Wege und Straßen, die auf jeder Landkarte stehen. Dann zählt der Zustieg als unbekannt und schreckt Vorsichtige ab. Vorschlag: Wege aus der Landkarte kennt jeder.
3. **Schnee auf den Feldern.** Wie viel Schnee liegt, wann er weich ist und wie er sich setzt, steht im Konzept (P58), aber in keinem Paket des Coding-Plans. Gehzeit und Lawinen brauchen es. Vorschlag: Als eigenes kleines Paket S1.5 vor S3.1 und S3.5.
4. **Erzählen macht die Schätzung enger (P238).** Gebaut ist, was in der Vorlage steht, also eine Stufe schlechter als beim Erzähler. Dass aus „4 bis 7“ und „5 bis 8“ dann „5 bis 7“ wird, fehlt noch. Vorschlag: Mit S4.2 bauen, wenn die Leute am Berg miteinander reden.
5. **Nachbarkarten (P312).** Es wird immer nur ein Stück geladen, denn von den Nachbarstücken ist noch keins gebaut. Vorschlag: Einbauen, sobald es zwei Stücke gibt, die aneinanderstoßen. Der Prototyp braucht es nicht.
6. **Bergseiten für Bilder.** Eine Seite gehört zum nächsten Gipfel. Am Eiger zählen dabei auch die 246 Nebengipfel, die Seiten werden also sehr klein. Vorschlag: Nur Gipfel mit eigenen Routen. Der Prototyp verkauft keine Bilder, es eilt nicht.

## Wo was liegt

- `spiel/kern/Daten/` Einlesen, `spiel/kern/Welt/` alles aus diesem Strang.
- `spiel/kern.tests/Welt/` Prüfungen, Proben und ihre Python-Gegenstücke, `spiel/kern.tests/referenz/` die Python-Ergebnisse, falls auf dem Rechner kein Python mit numpy und scipy ist.
- Eigene Proben laufen lassen: `kern.tests proben --filter karte` (oder `gelaende`, `jahr`, `wetter`, `wissen`).
