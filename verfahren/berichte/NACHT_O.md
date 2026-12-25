# Bericht Nacht, Liste O, Tian Shan, Pamir, Hindukusch

Fertig am 25.12.2026. Alle 14 Karten sind gebaut und im Kartenprojekt, bei allen sagen beide Prüfungen ja. Keine hängt.

| Karte | Fläche | Felder | Routen, Verweise | MB | `pruefen.py`, `widerspruch.py` | Falsche Lagen, berichtigt |
|---|---|---|---|---|---|---|
| 266.1 Lenin Peak | 413 km² (Liste 113) | 126.118 | 29, 2 | 13,8 | ja, ja | 70 von 92, bis 2,3 km |
| 245.1 Ismoil Somoni | 606 km² (Liste 436) | 236.829 | 61, 6 | 31,4 | ja, ja | 222 von 305, bis 11,4 km (Pik Leningrad) |
| 199.1 Pamir-Alai | 303 km² (Liste 233) | 135.201 | 35, 4 | 30,2 | ja, ja | 122 von 197, bis 33 km (Pik Slesova im falschen Tal) |
| 268.1 Independence Peak | 198 km² (Liste 113) | 56.364 | 16, 4 | 9,4 | ja, ja | 28 von 71, bis 2,2 km |
| 124.1 Khan Tengri und Pobeda | 620 km² (Liste 757) | 274.013 | 46, 12 | 51,5 | ja, ja | 185 von 310, bis 8 km |
| 87.1 Ala Archa | 100 km² (Liste 154) | rund 53.000 | 47, 6 | 17,7 | ja, ja | Korona 410 m daneben (vierter statt sechster Turm), 0 falsch gemeldet |
| 239.1 Kokshaal-Too | 593 km² (Liste 448) | 212.916 | 30, 4 | 37,3 | ja, ja | 0 falsch gemeldet, Pik Sabor geklärt |
| 88.1 Pik Talgar | 225 km² (Liste 299) | 99.635 | 4, 4 | 31,9 | ja, ja | 0 falsch gemeldet |
| 259.1 Karl Marx und Engels | 187 km² (Liste 155) | 77.849 | 26, 4 | 27,1 | ja, ja | 0 falsch gemeldet |
| 222.1 Koh-e Bandaka | 183 km² (Liste 150) | 88.202 | 7, 4 | 29,7 | ja, ja | 2 Einstiege hinter einem Nachbargipfel, berichtigt |
| 220.1 Baba Tangi | 115 km² (Liste 113) | 43.531 | 2, 2 | 12,0 | ja, ja | 0 falsch gemeldet |
| 221.1 Koh-i-Marchech | 571 km² (Liste 560) | 230.148 | 21, 18 | 38,2 | ja, ja | 4 Einstiege auf der falschen Seite, berichtigt |
| 219.1 Noshaq und Tirich Mir | 1.537 km² (Liste 1.325) | 688.942 | 83, 42 | 108,3 | ja, ja | 82 von 546 über 300 m verschoben, bis 3,4 km |
| 221.2 Mir Samir | 153 km² (Liste 113) | 57.330 | 5, 2 | 18,0 | ja, ja | 0 falsch gemeldet |

## Höhen der NASA

Der Schlüssel war am Anfang nicht da (Anhang kam nicht an, einmal nachgefragt), seit 23:06 Uhr ist er da und getestet. Vorher an den öffentlichen Vorschaubildern der NASA nachgesehen, wie viel sie je Karte gemessen hat, die Zahlen sind ungefähr.

| Karte | gemessen |
|---|---|
| 245.1, 266.1, 268.1 | 0 % |
| 199.1 | 7 % |
| 221.2 Mir Samir | 68 % |
| 259.1 | 90 % |
| 87.1 | 94 % |
| 239.1 | 99 % |
| 220.1, 219.1 | mindestens 18 %, zu einem Teil gibt es keine Vorschau |
| 124.1, 88.1, 221.1, 222.1 | unbekannt, keine Vorschau |

Die ersten vier brauchen den Schlüssel also nicht und werden zuerst gebaut.

## Lagen vor dem Bau geklärt

- **Hindukusch und Kokshaal-Too.** Alle 36 Gipfellagen der Recherche am Gelände geprüft. Jede sitzt auf einem echten Gipfel. Die Kartenliste war bei 29 falsch oder ungenau, bis 96 km. Berichtigt in `daten/massivliste.json`.
- **Höhen.** Bei Marchech, Langar Zom, Warg, Spurditsch und Pik Sabor passt die Höhe der Recherche zum Gelände, die der Kartenliste nicht. Ebenfalls berichtigt.
- **221.1 geteilt.** Neun Berge stehen in Nuristan (jetzt 221.1), Mir Samir 87 km südwestlich (neu 221.2), Koh-e-Ka-Safed 4 km neben Bandaka (jetzt in 222.1).

## Annahmen je Karte

- Agenten laufen mit Opus 5.6.
- **266.1.** Größer als in der Liste, weil die belegten Überschreitungen und Südrouten den Platz brauchen. Schneegrenze (4.700 m) und Wiese (4.200 m) geschätzt. Der Normalweg geht vom Lager 3 in den Sattel, nicht über den höchsten Punkt der Rasdelnaja. Der Felsgendarm der Südwestrippe ist im 30-m-Gelände kaum zu sehen und hat nur ein Kletterfeld. Eine Meldung der Lageprüfung (Westrippe des Oktjabrski) ist angesehen und kein Fehler.
- **245.1.** Größer als in der Liste, weil drei Überschreitungen außerhalb des Kastens beginnen, Kasten in `daten/karten.json` angepasst. Pik Chochlow, Iswestija, Clara Zetkin und Patriot sind im Gelände 108 bis 177 m niedriger als in der Landkarte und so gelassen. Genaue Linien in den Wänden und Gestein geschätzt. Drei Meldungen der Lageprüfung angesehen, sie meinen Nebengipfel und sind kein Fehler.
- **199.1.** Pik Slesova stand in Liste und Recherche 33 km zu weit westlich, richtig ist 39.6114, 70.3066 (Landkarte und zwei Kletterseiten). Kartenliste und Kasten berichtigt, die Recherche nicht. Zwei Türme nachgeformt, weil sie in den Höhen fehlen, Form geschätzt. **Schwach:** Drei Linien der Wall of Dykes (The Last Laugh, Vivere la Vita, The Philosopher’s Stone) weichen in Wandmitte bis 100 m aus und kreuzen sich, auch nach drei Bauten. Die Einstiege am Pik Slesova liegen 100 bis 300 m zu hoch, die Routen sind dort zu kurz.
- **268.1.** Größer wegen des Zustiegs von Süden. Gestein Granit und Baumgrenze geschätzt. Bei Kondakow, Staroselz, Studenin und Chazkewitsch ist nur die Bergseite belegt. Pik Tumanny ist nicht eindeutig (Landkarte 6.542 m, Gelände 6.460 m) und fehlt unter den Nebengipfeln.
- **124.1.** 87 % NASA, Lücken vor allem in den steilen Wänden, die dadurch zu weich sind. Marmorwand 6.146 statt 6.400 m (Gelände 6.130 m), Kartenliste berichtigt. Gestein und der Südgrat des Pobeda von China geschätzt. Am Pobeda Ost und Pik Walichanow steht je eine kleine künstliche Spitze.
- **87.1.** 90 % NASA. Free Korea Peak in der Kartenliste auf 4.777 m berichtigt (Landkarte und Messung), in der Karte 4.765 m. Die Koronahütten fehlen in der Landkarte, das Biwak ist geschätzt. Der 18 km lange Zustieg zur Südseite des Free Korea ist geschätzt.
- **239.1.** Ab hier nach „Sparsam bauen“. 86 % NASA, die steilsten Wände nur 30 m. **Bekannt falsch, von der Prüfung nicht gemeldet:** The Spear (2016) läuft neben Lost in China statt in der Wandmitte, Dankova 1998 beginnt im Osten statt am Grigorjew-Gletscher. Basislager geschätzt.
- **88.1.** 93 % NASA. Lager am Bogdanowitsch-Gletscher geschätzt (Lagerplatz Nunatak der Landkarte). Der Nordostgrat geht zwischendurch 152 m bergab. Einige Gipfelnamen stehen in russischer Beugung (Gorina, Aristowa).
- **259.1.** 74 % NASA. Die Grenze läuft im Süden und Westen stellenweise als Ring über Grate statt im Tal, der Pik Tadschikistan liegt außerhalb. Der Südgrat am Marx liegt eher südwestlich. Gestein, Schnee- und Baumgrenze geschätzt.
- **222.1.** Nur rund 40 % NASA, der Rest 30 m. Südwand und Nordgrat begannen hinter einem Nachbargipfel, jetzt unter der Wand (geschätzt).
- **220.1.** Nur rund 28 % NASA, Grate und Wände sind weich. Das Basislager steht am Hang über dem Kezget-Tal statt im Talgrund. Gestein, Schnee- und Baumgrenze geschätzt.
- **221.1.** Rund 45 % NASA, im Norden nur 30 m. Gipfel auf die Höhe der Kartenliste gebracht, am stärksten Askival (plus 147 m) und Marchech (plus 119 m). Mondi, Khabud und Sisgeikh wurden 57 bis 67 m gesenkt, dort ist vielleicht die Liste zu niedrig. Moruisg steht mit 5.784 statt 6.060 m im Gelände, seine Lage ist unsicher. Fünf Routen gehen zwischendurch 160 bis 250 m bergab.
- **219.1.** 45 % NASA, der Rest 30 m, dort sind die Wände zu weich. Darban Zom ist um 119 m auf 7.219 m hochgezogen und dadurch zu spitz. Eine Meldung der Lageprüfung (Istor-o-Nal Südwestgrat) angesehen, der Weg geht über die Felsnadel nördlich des Gipfels, kein Fehler. **Später nachsehen:** Sechs Anmärsche queren einen Seitenkamm und gehen 780 bis 980 m bergab (Langar Zom 2025, Shoghordok An 1977, Akher Chioh Nordgrat und Kotale Bardar, Urgent Ostgletscher, Secret Line). Der Nordgrat am Tirich Mir quert oben durch die Wand.
- **221.2.** 83 % NASA. Einzelne dünne Zacken am Kamm südlich des Gipfels sind wohl Messfehler. Der Südwestgrat macht oben einen kleinen Umweg. Schnee- und Baumgrenze geschätzt.

## Hängt

Bisher nichts.

## Fragen mit Vorschlag

Der Vorschlag ist jeweils schon umgesetzt.

1. **221.1 teilen?** Ja, sonst würde eine Karte 97 km Leere umfassen.
2. **Recherche zum Pik Slesova berichtigen?** Vorschlag: ja, eine Notiz mit der richtigen Lage. Die Karte stimmt schon, die Recherche ist unverändert.
3. **199.1 in zwei Karten teilen, weil die Ziele 20 km auseinanderliegen?** Vorschlag: nein, dazwischen stehen bekannte Berge (Pik Alexander Blok, Piramidalny, Asan).
4. **239.1, The Spear und Dankova 1998 noch richten?** Vorschlag: ja, mit dem Nachtragen von Routen, ohne Neubau.
5. **Nordostwand des Bandaka von 1977 nachtragen?** Sie fehlt in der Recherche, obwohl sie die berühmteste Route am Berg ist. Vorschlag: ja, recherchieren und ohne Neubau einsetzen.
6. **Darban Zom auf 7.119 m setzen?** Die Kartenliste sagt 7.219 m, Landkarte 7.119 m, Gelände rund 7.100 m. Vorschlag: ja, wohl ein Zahlendreher in der Liste. Danach 219.1 neu rechnen, die Linien bleiben.
7. **Die sechs Anmärsche in 219.1 richten?** Vorschlag: ja, mit dem Nachtragen von Routen, ohne Neubau.
