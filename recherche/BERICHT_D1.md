# Bericht D1, Daten Berge für den World Mode (24.12.2026)

## Was da ist

| Datei | Inhalt | belegt | abgeleitet | geschätzt |
|---|---|---|---|---|
| `daten/bergwerte.json` | Wie berühmt, alle 4118 Ziele | 0 | 3273 | 845 |
| `daten/erstbesteigungen.json` | Erstbesteigung und frei Ende 1962, alle 4118 Ziele | 319 | 3646 | 153 |
| `daten/tote_bis_1962.json` | Tote bis Ende 1962, 184 Einträge an 179 Zielen | 2 | 3 | 179 |

Berühmte Berge stehen oben. Die 20 Abenteuer fehlen mit Absicht.

## So verlässlich ist es

- **Ruhm.** Die festen Regeln aus dem Konzept sind angewendet. Sonst ist die Einordnung mein Urteil, nicht nachgelesen. Von den 947 Hauptgipfeln sind 844 geschätzt.
- **Erstbesteigungen.** "belegt" heißt hier, die Routenrecherche nennt die Erstbesteigung mit Quelle oder ich habe sie einzeln nachgesehen. Die Quellen aus der Routenrecherche habe ich nicht noch einmal gelesen. Namen stehen nur, wo sie in den vorhandenen Dateien vorkommen. Bei 101 Hauptgipfeln fehlt das Jahr.
- **Nebengipfel** (3171) sind nicht einzeln nachgesehen. Nach der Konzeptregel gelten sie in erschlossenen Gebirgen als bestiegen, in abgelegenen als frei.
- **Tote.** Fast alles Schätzungen ohne Quelle. Brauchbar ist vor allem die Frage, ob es mindestens 10 sind (83 Ziele). Nachgesehen sind Everest, Tanigawa, Nanga Parbat, Mount Washington und die Eiger Nordwand. Ziele ohne Eintrag haben keine Angabe, das heißt nicht null Tote.

## Abweichungen von der bisherigen Freiliste

Ende 1962 frei sind jetzt 189 Hauptgipfel, mit Nebengipfeln 701. Gegenüber der alten Routenliste ändern sich 41 Ziele.

**Bisher frei, jetzt nicht mehr (27):** Meteora Towers, Mount Watkins, Mount Foraker (1934), St John's Head, Escalès Wall, Mount Asgard (1953), Angels Landing, Great White Throne (1927), Waldkopf, Cerro Pollone (1949), Bhagirathi II (1938), Index Town Wall, Presten, Klettergebiet Mount Piddington, The Dihedrals, Monte Italia (1937), Mount Combatant (1933), Chambe Peak, Cerro Don Bosco (1957), Mount Odin (1953), Mount Tête Blanche (1953), Khüiten Peak (1956), North Chasm View Wall, Mount Poi, Mount William (1955), Dome Kang (1930), Mount Lister (1962).

**Bisher nicht frei, jetzt frei (14):** Cuerno Principal (1968), El Altar - El Obispo (1963), Baltoro Kangri (1963), Lobuche East (1984), Aguja Mermoz (1974), Aguja de l'S (1968), Cerro Fortaleza (1968), Kabru South (1994), Kabru (1994), Pandim, Cerro Murallón (1984), Lautaro (1964), Hermelnbjerg (1971), Mount Kirkpatrick (1991).

Die Liste steht auch in `daten/erstbesteigungen.json` unter `abweichungen`.

## Offen

- Vier Punktnummern haben je zwei Gipfel mit derselben Kennung (Punkt 5.625, 5.700, 2.002, 2.813). In den neuen Dateien unterscheidet sie die Lage. Die Massivliste habe ich nicht geändert.
- Beim Kartenbau kommen noch Nebengipfel dazu (während dieser Arbeit 45 an der Annapurna, sie sind enthalten). Kommen später weitere, müssen Ruhm und Erstbesteigung für sie nachgetragen werden.
- Unsicher sind vor allem Mount Crosson, El Cóncavo, die Nevados in Kolumbien und die Gipfel am Siguniang.
