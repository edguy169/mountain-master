# Bericht Himalaya und Karakorum, Teil 1

Stand 24.12.2026. Cho Oyu, K2, Broad Peak und Nanga Parbat. Annapurna und Dhaulagiri stehen in `HIMALAYA_B.md`, Manaslu, Kangchenjunga und Shishapangma in `HIMALAYA_C.md`. Programm `verfahren/landschaft/khumbu/`, alle Änderungen mit Grund in `AENDERUNGEN.md`, alles Geschätzte je Karte in `offen.md`. Die fertigen Karten liegen in `edguy169/mountain-master-maps`.

| Karte | km² | Felder | Routen | MB | Bauzeit | Beide Prüfungen |
|---|---|---|---|---|---|---|
| 1.2 Rolwaling und Cho Oyu | 1.367 | 563.799 | 38, dazu 13 Verweise | 89,4 | 23 min | ja und ja |
| 2.2 Baltoro, K2 | 1.370 | 647.551 | 81, dazu 22 Verweise | 105,8 | 30 min | ja und ja |
| 2.1 Baltoro, Broad Peak und Gasherbrum | 1.066 | 424.081 | 60, dazu 24 Verweise | 70,1 | 27 min | ja und ja |
| 9.1 Nanga Parbat | 716 | 334.166 | 11, dazu 2 Verweise | 41,8 | 15 min | ja und ja |

Die Bauzeit ist die reine Rechenzeit der Einheiten, ohne Laden, Gefahren, Prüfungen und Warten. Keine Route fiel weg, keine zwei haben dieselben Felder. Bilder in `beispielbilder/himalaya/`, drei je Karte. Alle vier Karten sind in der Ansicht angesehen und laden im Spielkern ohne Meldung (1 bis 4 Sekunden).

## Die wichtigen Stellen

| Stelle | So kam sie heraus |
|---|---|
| K2, Flaschenhals | rund 40 Grad, schwerste Stelle Eis 4, sonst 3, höchste Stufe Eisschlag auf ganzer Länge. Den Eisüberhang selbst zeigt das Gelände nicht, die Gefahr kommt aus der Recherche |
| K2, House-Kamin | eigenes Feld mit Fels 5 |
| K2, Südseite | Pyramide, Schulter und Abruzzi-Sporn sind gut zu erkennen. Die Mitte der Südwand ist zu glatt, dort misst die NASA nicht |
| Nanga Parbat, Rupalwand | 4.500 m hoch, Eis 7 auf der Merkl-Rinne, viel Lawinen, Eisschlag und Steinschlag |
| Broad Peak | drei Gipfel, Scharte auf 7.800 m, Normalweg Fels 4 und Eis 4 |
| Trango | Nameless Tower, Great Trango, Uli Biaho und Trango Monk sind nachgeformt, in den Höhen fehlten bis zu 844 m |
| Cho Oyu, Normalweg | Fels 3 und Eis 4 |

## Vergleich mit dem Konzept

In der Vergleichstabelle steht aus diesen vier Karten nur der Abruzzi-Sporn, mit Fels 5 und Eis 4. So ist er jetzt. Die Recherche hatte 4 und 3.

## Falsche Lagen

| Karte | Was falsch war |
|---|---|
| 1.2 | Der Gaurishankar stand auf seinem Südgipfel, der Melungtse 680 m daneben, dazu drei weitere Gipfel. 50 Wegpunkte neu gesetzt. Der Nordgrat am Cho Oyu begann neben dem Grat |
| 2.2 | Great Trango und Nameless Tower hatten dieselbe Lage und waren in der Recherche vertauscht. Acht weitere Gipfel lagen daneben. Am K2 standen fast alle Lager neben ihrem Grat |
| 2.1 | Vier Routen lagen auf der falschen Seite oder neben ihrem Grat. Fast alle Gipfel bis 500 m daneben. Der Mitre Peak gehört zu 2.2 und ist dorthin gewandert (`daten/karten.json`) |
| 9.1 | Die Mummery-Rippe und der Alleingang von 1978 standen zu weit nördlich |

Danach liegt jede Route auf der Seite, die Name oder Beschreibung nennt. Geprüft mit `seiten.py` und am Bild. Ausnahme mit unbekanntem Verlauf ist die Nordwestwand am Gasherbrum VI, dort ist nur der Name belegt.

## Nachbarn

1.2 schließt genau an 1.1 an, 2.1 an 2.2. Die Höhen des fertigen Nachbarn gelten, jedes Randfeld kennt das Feld auf der anderen Seite, beide Seiten sind eingetragen. Nachgemessen stimmen die gespeicherten Höhen an der Grenze zum Everest auf 1 m und zu K2 auf 2,3 m überein, mehr lässt das Speichern in Stufen im flachen Gelände nicht zu.

## Annahmen

- **Höhen.** Im Karakorum misst die NASA viel weniger als am Everest. In der K2-Karte fehlt fast die Hälfte der Fläche, bei Broad Peak ein Drittel, am Nanga Parbat ein Viertel, am Cho Oyu 8 Prozent. Dort gilt Copernicus mit 30 m. Einzelne NASA-Aufnahmen als Ersatz sind probiert, sie brachten nur 1 Prozent.
- **Lawinen in der Anzeige.** Halb gezählt wie am Everest, am Nanga Parbat ganz, weil dort in der Kletterzeit Schnee fällt.
- **Gestein.** Als Kreise geschätzt, am Nanga Parbat nennt die Recherche keins.
- **Broad Peak.** Karten und Höhen widersprechen sich, welche Spitze der Hauptgipfel ist. Gebaut ist die Lage aus der Kartenliste.
- **Größe.** Die Stücke gehen bis ins tiefe Tal und sind teils größer als in der Liste, am Nanga Parbat 716 statt 113 km².

## Fragen mit Vorschlag

1. **Everest-Karte.** Die neue Seitenprüfung meldet dort zwei Routen auf der falschen Seite, die Nordostwand am Cholatse (liegt im Westen) und die Nordwand am Lingtren (liegt im Nordwesten, nur der Name ist belegt). Vorschlag: berichtigen, wenn die Karten mit dem gemeinsamen Programm nachgeprüft werden.
2. **Glatte Wände am K2.** Vorschlag: so lassen und nur nachformen, wenn es im Spiel stört.
3. **Lawinen am Nanga Parbat ganz zählen?** Vorschlag: ja, bis die Zahlen an echten Unfällen geeicht sind.
4. **Seitenprüfung ins gemeinsame Programm?** Vorschlag: ja, `seiten.py` übernehmen und dazu `formtest.py`, das schmale Felder in einer Minute findet.
