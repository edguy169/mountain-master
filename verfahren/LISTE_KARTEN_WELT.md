# Karten für den Rest der Welt (dritte Kartenwelle)

Erzeugt am 24.12.2026 aus `daten/karten.json`. 270 Karten in 17 Paketen. Es gelten die Regeln in `verfahren/AUFTRAG_GRUNDSPIEL_KARTEN.md`. Ein Paket startet erst, wenn der Auftraggeber den Prompt abschickt und das Muster fertig ist. **Wer** ist ein Vorschlag, frei ist jeder Karten-Chat, dessen voriger Auftrag angenommen ist.

- W17 machen seit dem 24.12.2026, 22:25 Uhr, eigene Chats (Listen M, N, O in `VERTEILUNG_NACHT.md`), weil die Höhen einen NASA-Schlüssel brauchen. Den Rakaposhi baut der Betreuer.
- Entschieden am 24.12.2026: Gebaut wird erst mit dem gemeinsamen Bauprogramm. Wer schon mit der eigenen Kopie angefangen hat, macht die laufende Karte fertig. Fertige Karten werden deswegen nicht neu gebaut.
- Reihenfolge im Paket: zuerst die Karten mit den bekanntesten Bergen.
- Karten mit derselben Massivnummer werden nach dem Ordnernamen geführt.

**Das muss jede Kopie können, bevor gebaut wird.** Nachsehen und übernehmen, wenn es fehlt:

1. Wechten brechen auf der richtigen Seite ab, Nord und Süd waren vertauscht (`verfahren/gefahren.py`, 24.12.2026, 14:10 Uhr).
2. Eisbrüche sind auf ganzer Breite schwer (`landschaft/khumbu`).
3. Karten und Konfig werden nach Ordnername und Stücknummer geführt, nicht nach der alten Massivnummer (`landschaft/g6`). Vor dem Hochladen prüfen, dass in `index.json` keine fremde Karte verschwindet.
4. Der ganze Weg zum Gipfel darf nicht leichter sein als die leichteste echte Route (`landschaft/patagonien`).
5. Steile Wände aus groben Höhen nachformen (`landschaft/wadi_rum/wandform.py`), freistehende Türme ohne schwebende Absätze (`landschaft/patagonien`).
6. Gratrouten laufen oben auf dem Grat, kurze markante Stellen bekommen ein eigenes Feld (`landschaft/khumbu`).
7. „Sand“ ist der zehnte Boden.
8. Bessere freie Höhen suchen, aber nur ohne Anmeldung und mit Erlaubnis zum Verkauf.

**Arbeitsweise.** Eine Karte nach der anderen, jede mit `FERTIG: ja` und `WIDERSPRUCHSFREI: ja`, ein Übersichtsbild und ein Bild der bekanntesten Wand, beide selbst ansehen. Fertige Karte sofort ins Kartenprojekt, erst wenn sie endgültig ist. In der Liste unten abhaken. Fehlt in der Recherche etwas, schätzen und in `offen.md` vermerken, nicht anhalten. Bericht `verfahren/berichte/<PAKET>.md` mit einer Zeile je Karte.

| Paket | Gebiet | Karten | Ziele | km² laut Liste | Muster `verfahren/landschaft/` | Wer |
|---|---|---|---|---|---|---|
| W1 | Vulkane in Süd- und Mittelamerika | 20 | 31 | 4417 | `cotopaxi` | Cotopaxi-Chat |
| W2 | Vulkane in der übrigen Welt | 20 | 23 | 2766 | `cotopaxi` | Südpol-Chat |
| W3 | Hohe Anden | 14 | 40 | 3517 | `khumbu` | G2-Chat |
| W4 | Patagonien und Feuerland | 10 | 12 | 1524 | `patagonien` | Patagonien-Chat |
| W5 | Kanada | 11 | 27 | 2420 | `g3` | G3-Chat |
| W6 | Yukon, Baffin, Grönland, Ellesmere | 16 | 29 | 3216 | `g9` | Cotopaxi-Chat nach W1 |
| W7 | Antarktis | 9 | 19 | 1805 | `g9` | Südpol-Chat nach W2 |
| W8 | USA, Granit und Hochgebirge | 11 | 21 | 1935 | `g6` | G6-Chat |
| W9 | Wüste, Türme und Sandstein | 14 | 19 | 1406 | `wadi_rum` | Wadi-Rum-Chat |
| W10 | Alpen, Tatra und Balkan | 16 | 42 | 3761 | `dolomiten` | Dolomiten-Chat |
| W11 | Pyrenäen, Spanien, Korsika, Provence, Atlas | 14 | 24 | 2174 | `g5` | G5-Chat |
| W12 | Großbritannien und Skandinavien | 13 | 23 | 2509 | `g4` | G4-Chat |
| W13 | Klettergärten weltweit | 21 | 34 | 21 | `fraenkische` | Fränkische-Chat |
| W14 | Neuseeland, Australien, Neuguinea | 15 | 27 | 2685 | `g1` | G1-Chat |
| W15 | Kaukasus, Altai, Japan, Krim, Huangshan | 14 | 30 | 3470 | `khumbu` | G2-Chat nach W3 |
| W16 | Afrika, Tepuis, Mexiko | 10 | 20 | 1590 | `wadi_rum` | Wadi-Rum-Chat nach W9 |
| W17 | Himalaya, Karakorum, Hindukusch, Pamir, Tian Shan, China | 42 | 155 | 16998 | `khumbu` | Betreuer |

## W1 Vulkane in Süd- und Mittelamerika

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 109.1 Ecuadorian Andes, Chimborazo | 2 | 219 | Copernicus 30 m |
| [x] | 111.1 Ecuadorian Andes, Antisana | 1 | 113 | Copernicus 30 m |
| [x] | 112.1 Ecuadorian Andes, Cayambe | 1 | 113 | Copernicus 30 m |
| [x] | 113.1 Ecuadorian Andes, El Altar - El Obispo | 1 | 113 | Copernicus 30 m |
| [x] | 114.1 Ecuadorian Andes, Sangay | 1 | 113 | Copernicus 30 m |
| [x] | 115.1 Ecuadorian Andes, Illiniza Sur | 2 | 133 | Copernicus 30 m |
| [x] | 116.1 Ecuadorian Andes, Rucu Pichincha | 1 | 113 | Copernicus 30 m |
| [x] | 128.1 Colombian Andes, Nevado del Huila | 1 | 113 | Copernicus 30 m |
| [x] | 129.1 Colombian Andes, Nevado del Ruiz | 2 | 385 | Copernicus 30 m |
| [x] | 223.1 Central Volcanic Zone, Ojos del Salado | 5 | 983 | Copernicus 30 m |
| [x] | 224.1 Central Volcanic Zone, Llullaillaco | 1 | 113 | Copernicus 30 m |
| [x] | 225.1 Central Volcanic Zone, Monte Pissis | 2 | 448 | Copernicus 30 m |
| [x] | 246.1 Cordillera Occidental | 3 | 493 | Copernicus 30 m |
| [x] | 228.1 Central Mexican Volcanoes, Popocatépetl | 2 | 287 | Copernicus 30 m |
| [x] | 229.1 Central Mexican Volcanoes, Pico de Orizaba | 1 | 113 | Copernicus 30 m |
| [x] | 230.1 Central Mexican Volcanoes, Nevado de Toluca | 1 | 113 | Copernicus 30 m |
| [x] | 231.1 Central Mexican Volcanoes, La Malinche | 1 | 113 | Copernicus 30 m |
| [x] | 279.1 Colima Volcanic Complex | 1 | 113 | Copernicus 30 m |
| [x] | 280.1 Costa Rica | 1 | 113 | Copernicus 30 m |
| [x] | 283.1 Guatemalan Highlands | 1 | 113 | Copernicus 30 m |

## W2 Vulkane in der übrigen Welt

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 76.1 North Cascades, Mount Baker | 3 | 506 | USGS 3DEP 10 m, oft 1 m |
| [x] | 125.1 Southern Washington Cascades, Mount Rainier | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [ ] | 126.1 Southern Washington Cascades, Mount Adams | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 142.1 Oregon Cascades, Mount Hood | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 143.1 Oregon Cascades, Mount Jefferson | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 260.1 California Cascades | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 54.1 Vulkane der Nordinsel, Ruapehu | 1 | 113 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 55.1 Vulkane der Nordinsel, Taranaki | 1 | 113 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 44.1 Fuji | 1 | 113 | Copernicus 30 m |
| [x] | 45.1 Übrige Berge in Japan, Daisen | 1 | 113 | Copernicus 30 m |
| [x] | 46.1 Übrige Berge in Japan, Rishiri | 1 | 113 | Copernicus 30 m |
| [x] | 210.1 Kilimanjaro | 2 | 226 | Copernicus 30 m |
| [x] | 289.1 Meru Massif | 1 | 113 | Copernicus 30 m |
| [x] | 290.1 Mount Cameroon | 1 | 113 | Copernicus 30 m |
| [x] | 303.1 Virunga | 1 | 113 | Copernicus 30 m |
| [x] | 295.1 Tibesti, Emi Koussi | 1 | 113 | Copernicus 30 m |
| [x] | 296.1 Tibesti, Toussidé | 1 | 113 | Copernicus 30 m |
| [x] | 274.1 Ross Island, Mount Erebus | 1 | 113 | REMA 2 m |
| [x] | 275.1 Ross Island, Mount Terror | 1 | 113 | REMA 2 m |
| [x] | 277.1 Vatnajökull / Öræfi | 1 | 113 | Copernicus 30 m |

## W3 Hohe Anden

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 95.1 Cordillera Blanca, Huascarán Sur | 10 | 732 | Copernicus 30 m |
| [x] | 96.1 Cordillera Blanca, Ranrapalca | 4 | 245 | Copernicus 30 m |
| [x] | 197.1 Cordillera Huayhuash | 3 | 172 | Copernicus 30 m |
| [ ] | 117.1 Cordillera Real, Illimani | 1 | 113 | Copernicus 30 m |
| [x] | 118.1 Cordillera Real, Huayna Potosí | 3 | 280 | Copernicus 30 m |
| [x] | 119.1 Cordillera Real, Illampu | 2 | 162 | Copernicus 30 m |
| [x] | 120.1 Principal Cordillera, Aconcagua | 1 | 113 | Copernicus 30 m |
| [x] | 121.1 Principal Cordillera, Cerro Tupungato | 1 | 113 | Copernicus 30 m |
| [x] | 122.1 Principal Cordillera, Cerro Mercedario | 3 | 328 | Copernicus 30 m |
| [x] | 123.1 Principal Cordillera, Cerro Juncal | 2 | 369 | Copernicus 30 m |
| [x] | 93.1 Cordón del Plata | 2 | 160 | Copernicus 30 m |
| [x] | 94.1 Cajón del Maipo | 3 | 397 | Copernicus 30 m |
| [x] | 130.1 Colombian Andes, Ritacuba Blanco | 3 | 220 | Copernicus 30 m |
| [x] | 131.1 Colombian Andes, Pico Simón Bolívar | 2 | 113 | Copernicus 30 m |

## W4 Patagonien und Feuerland

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 232.1 Southern Patagonian Icefield, Cerro Murallón | 3 | 507 | Copernicus 30 m |
| [x] | 233.1 Southern Patagonian Icefield, Lautaro | 1 | 113 | Copernicus 30 m |
| [x] | 234.1 Southern Patagonian Icefield, Cerro Mayo | 1 | 113 | Copernicus 30 m |
| [x] | 252.1 Northern Patagonian Icefield, Monte San Lorenzo | 1 | 113 | Copernicus 30 m |
| [x] | 253.1 Northern Patagonian Icefield, Monte San Valentín | 1 | 113 | Copernicus 30 m |
| [x] | 211.1 Cordillera Darwin, Monte Sarmiento | 1 | 113 | Copernicus 30 m |
| [x] | 212.1 Cordillera Darwin, Monte Darwin | 1 | 113 | Copernicus 30 m |
| [x] | 213.1 Cordillera Darwin, Monte Italia | 1 | 113 | Copernicus 30 m |
| [x] | 91.1 Bariloche mit Frey, Cerro Catedral | 1 | 113 | Copernicus 30 m |
| [x] | 92.1 Bariloche mit Frey, Tronador | 1 | 113 | Copernicus 30 m |

## W5 Kanada

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 79.1 Kanadische Rockies, Mount Robson | 1 | 113 | Kanada HRDEM, wo vorhanden |
| [x] | 80.1 Kanadische Rockies, Mount Assiniboine | 1 | 113 | Kanada HRDEM, wo vorhanden |
| [x] | 81.1 Banff und Bow Valley | 3 | 551 | Kanada HRDEM, wo vorhanden |
| [x] | 82.1 Kanadische Rockies, Mount Temple | 5 | 337 | Kanada HRDEM, wo vorhanden |
| [x] | 83.1 Kanadische Rockies, North Twin Peak | 6 | 528 | Kanada HRDEM, wo vorhanden |
| [x] | 84.1 Kanadische Rockies, Mount Edith Cavell | 1 | 113 | Kanada HRDEM, wo vorhanden |
| [x] | 198.1 Bugaboos | 3 | 148 | Kanada HRDEM, wo vorhanden |
| [x] | 215.1 Selkirk Mountains | 1 | 113 | Kanada HRDEM, wo vorhanden |
| [x] | 226.1 Waddington Range | 4 | 178 | Kanada HRDEM, wo vorhanden |
| [x] | 165.1 Squamish / Sea-to-Sky | 1 | 113 | Kanada HRDEM, wo vorhanden |
| [x] | 218.1 Mackenzie Mountains | 1 | 113 | ArcticDEM 2 m |

## W6 Yukon, Baffin, Grönland, Ellesmere

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 200.1 Saint Elias Mountains, Mount Logan | 2 | 250 | ArcticDEM 2 m |
| [x] | 201.1 Saint Elias Mountains, Mount Fairweather | 2 | 133 | ArcticDEM 2 m |
| [x] | 202.1 Saint Elias Mountains, Mount Saint Elias | 1 | 113 | ArcticDEM 2 m |
| [x] | 203.1 Saint Elias Mountains, Mount Blackburn | 1 | 113 | ArcticDEM 2 m |
| [x] | 204.1 Saint Elias Mountains, Mount Bona | 1 | 113 | ArcticDEM 2 m |
| [x] | 205.1 Saint Elias Mountains, Mount Lucania | 3 | 499 | ArcticDEM 2 m |
| [x] | 206.1 Saint Elias Mountains, Mount Vancouver | 1 | 113 | ArcticDEM 2 m |
| [x] | 267.1 Wrangell Mountains | 2 | 366 | ArcticDEM 2 m |
| [x] | 209.1 Baffin Island, Auyuittuq | 4 | 519 | ArcticDEM 2 m |
| [x] | 240.1 Baffin Island, Walker Citadel | 2 | 214 | ArcticDEM 2 m |
| [x] | 241.1 Baffin Island, Scott Island towers | 1 | 113 | ArcticDEM 2 m |
| [x] | 270.1 Ellesmere Island, Barbeau Peak | 1 | 113 | ArcticDEM 2 m |
| [x] | 271.1 Ellesmere Island, Commonwealth Mountain | 1 | 113 | ArcticDEM 2 m |
| [x] | 244.1 Südgrönland, Tasermiut | 5 | 218 | ArcticDEM 2 m |
| [x] | 302.1 Schweizerland | 1 | 113 | ArcticDEM 2 m |
| [x] | 304.1 Watkins Range | 1 | 113 | ArcticDEM 2 m |

## W7 Antarktis

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 208.1 Sentinel Range | 7 | 604 | REMA 2 m |
| [x] | 247.1 Fenriskjeften | 4 | 206 | REMA 2 m |
| [x] | 269.1 Antarctic Peninsula | 2 | 317 | REMA 2 m |
| [x] | 284.1 Heritage Range | 1 | 113 | REMA 2 m |
| [x] | 293.1 Queen Alexandra Range, Mount Kirkpatrick | 1 | 113 | REMA 2 m |
| [x] | 294.1 Queen Alexandra Range, Mount Elizabeth | 1 | 113 | REMA 2 m |
| [x] | 298.1 Admiralty Mountains | 1 | 113 | REMA 2 m |
| [x] | 300.1 Humboldt Mountains | 1 | 113 | Copernicus 30 m |
| [x] | 301.1 Royal Society Range | 1 | 113 | REMA 2 m |

## W8 USA, Granit und Hochgebirge

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 75.1 North Cascades, Early Winters Spires | 5 | 509 | USGS 3DEP 10 m, oft 1 m |
| [x] | 132.1 Central Washington Cascades, Mount Stuart | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 133.1 Central Washington Cascades, Mount Index | 2 | 178 | USGS 3DEP 10 m, oft 1 m |
| [x] | 78.1 Teton Range | 3 | 226 | USGS 3DEP 10 m, oft 1 m |
| [x] | 235.1 Wind River Range, Wolf’s Head | 4 | 231 | USGS 3DEP 10 m, oft 1 m |
| [x] | 236.1 Wind River Range, Gannett Peak | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [ ] | 276.1 Sawatch Range | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [ ] | 273.1 Olympic Mountains | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 85.1 White Mountains und Maine, Mount Washington | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 86.1 White Mountains und Maine, Katahdin | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 185.1 Franconia Notch | 1 | 113 | USGS 3DEP 10 m, oft 1 m |

## W9 Wüste, Türme und Sandstein

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 278.1 Zion Canyon | 2 | 126 | USGS 3DEP 10 m, oft 1 m |
| [x] | 173.1 Castleton Tower | 1 | Felsen | USGS 3DEP 10 m, oft 1 m |
| [x] | 173.2 Fisher Towers, The Titan | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 172.1 Navajo Volcanic Field | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 161.1 Devils Tower | 1 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 256.1 Black Canyon of the Gunnison | 2 | 113 | USGS 3DEP 10 m, oft 1 m |
| [x] | 171.1 Smith Rock State Park | 2 | Felsen | USGS 3DEP 10 m, oft 1 m |
| [x] | 164.1 Damaraland / Spitzkoppe | 1 | 113 | Copernicus 30 m |
| [x] | 155.1 Warrumbungles | 2 | 123 | Copernicus 30 m |
| [x] | 299.1 Hoggar / Ahaggar | 1 | 113 | Copernicus 30 m |
| [x] | 103.1 Cederberg | 2 | 250 | Copernicus 30 m |
| [x] | 101.1 Tafelberg bei Kapstadt | 1 | 113 | Copernicus 30 m |
| [x] | 186.1 Hell’s Gate | 1 | Felsen | Copernicus 30 m |
| [x] | 257.1 Ndoto Mountains | 1 | 113 | Copernicus 30 m |

## W10 Alpen, Tatra und Balkan

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 17.1 Allgäuer und Lechtaler Alpen | 6 | 581 | Copernicus 30 m |
| [x] | 22.1 Hochschwab | 1 | 113 | Copernicus 30 m |
| [x] | 37.1 Totes Gebirge | 2 | 138 | Copernicus 30 m |
| [x] | 62.1 Julische Alpen | 3 | 299 | Copernicus 30 m |
| [x] | 63.1 Steiner Alpen | 3 | 183 | Copernicus 30 m |
| [x] | 19.1 Hohe Tauern, Hochalmspitze | 1 | 113 | Copernicus 30 m |
| [x] | 35.1 Rätikon | 2 | 145 | swissALTI3D 2 m, jenseits der Grenze Copernicus 30 m |
| [x] | 36.1 Silvretta | 1 | 113 | swissALTI3D 2 m, jenseits der Grenze Copernicus 30 m |
| [x] | 3.6 Urner Alpen, Wendenstöcke | 5 | 575 | swissALTI3D 2 m, jenseits der Grenze Copernicus 30 m |
| [x] | 31.1 Cottische Alpen | 2 | 342 | IGN Frankreich 1 bis 5 m |
| [x] | 61.1 Hohe Tatra | 9 | 342 | Copernicus 30 m |
| [x] | 146.1 Southern Carpathians, Coștila | 1 | 113 | Copernicus 30 m |
| [x] | 147.1 Southern Carpathians, Moldoveanu | 1 | 113 | Copernicus 30 m |
| [x] | 258.1 Pirin | 2 | 178 | Copernicus 30 m |
| [ ] | 265.1 Rila | 2 | 300 | Copernicus 30 m |
| [x] | 264.1 Olympus Massif | 1 | 113 | Copernicus 30 m |

## W11 Pyrenäen, Spanien, Korsika, Provence, Atlas

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 64.1 Pyrenäen, Pic du Midi d'Ossau | 6 | 643 | IGN Frankreich 1 bis 5 m |
| [x] | 65.1 Pyrenäen, Aneto | 3 | 317 | IGN Frankreich 1 bis 5 m |
| [x] | 66.1 Pyrenäen, Mallos de Riglos | 1 | 113 | IGN Frankreich 1 bis 5 m |
| [x] | 67.1 Katalonische Berge, Pedraforca | 1 | 113 | Copernicus 30 m |
| [x] | 68.1 Katalonische Berge, Montserrat | 1 | 113 | Copernicus 30 m |
| [x] | 69.1 Picos de Europa | 2 | 147 | Copernicus 30 m |
| [x] | 153.1 Sierra Nevada | 1 | 113 | Copernicus 30 m |
| [x] | 154.1 Korsika | 1 | 113 | IGN Frankreich 1 bis 5 m |
| [x] | 150.1 Apennin | 1 | 113 | Copernicus 30 m |
| [x] | 169.1 Verdon Gorge | 1 | 113 | IGN Frankreich 1 bis 5 m |
| [x] | 179.1 Calanques | 2 | Felsen | IGN Frankreich 1 bis 5 m |
| [x] | 189.1 La Pedriza | 1 | Felsen | Copernicus 30 m |
| [x] | 248.1 High Atlas, Jebel Toubkal | 2 | 161 | Copernicus 30 m |
| [x] | 249.1 High Atlas, M'Goun | 1 | 113 | Copernicus 30 m |

## W12 Großbritannien und Skandinavien

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 56.1 Ben Nevis und Glencoe | 2 | 294 | Copernicus 30 m |
| [x] | 57.1 Central Cairngorms | 2 | 175 | Copernicus 30 m |
| [x] | 58.1 Black Cuillin | 3 | 177 | Copernicus 30 m |
| [ ] | 59.1 Lake District | 2 | 190 | Copernicus 30 m |
| [x] | 60.1 Snowdonia | 2 | 191 | Copernicus 30 m |
| [x] | 167.1 Orkney | 2 | 143 | Copernicus 30 m |
| [x] | 89.1 Jotunheimen | 2 | 449 | Copernicus 30 m |
| [x] | 90.1 Romsdal Alps | 2 | 155 | Copernicus 30 m |
| [x] | 141.1 Lofoten | 2 | 283 | Copernicus 30 m |
| [x] | 148.1 Lyngen Alps | 1 | 113 | Copernicus 30 m |
| [x] | 151.1 Kebnekaise Massif | 1 | 113 | Copernicus 30 m |
| [x] | 152.1 Nordland Mountains | 1 | 113 | Copernicus 30 m |
| [x] | 157.1 Chibinen | 1 | 113 | Copernicus 30 m |

## W13 Klettergärten weltweit

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 38.1 Sächsische Schweiz | 8 | Felsen | Copernicus 30 m |
| [x] | 181.1 Donautal und Battert, Battertfelsen | 1 | Felsen | Copernicus 30 m |
| [x] | 182.1 Donautal und Battert, Stuhlfels | 2 | Felsen | Copernicus 30 m |
| [x] | 184.1 Fontainebleau | 1 | Felsen | IGN Frankreich 1 bis 5 m |
| [x] | 188.1 Krakauer Jura | 1 | Felsen | Copernicus 30 m |
| [x] | 190.1 Nideggen in der Eifel | 1 | Felsen | Copernicus 30 m |
| [x] | 191.1 Peak District | 3 | Felsen | Copernicus 30 m |
| [x] | 192.1 Peilstein | 1 | Felsen | Copernicus 30 m |
| [x] | 193.1 Pfälzer Felsenland | 3 | Felsen | Copernicus 30 m |
| [x] | 175.1 Adersbach und Teplitz | 1 | Felsen | Copernicus 30 m |
| [x] | 178.1 Böhmisches Paradies | 1 | Felsen | Copernicus 30 m |
| [x] | 168.1 Meteora | 1 | Felsen | Copernicus 30 m |
| [x] | 180.1 Cornwall | 2 | Felsen | Copernicus 30 m |
| [x] | 195.1 Stolby bei Krasnojarsk | 1 | Felsen | Copernicus 30 m |
| [x] | 194.1 Shawangunks | 1 | Felsen | USGS 3DEP 10 m, oft 1 m |
| [x] | 196.1 Suesca | 1 | Felsen | Copernicus 30 m |
| [x] | 43.2 Ogawayama, Yaneiwa | 1 | Felsen | Copernicus 30 m |
| [x] | 170.1 Mount Piddington | 1 | Felsen | Copernicus 30 m |
| [x] | 176.1 Arapiles und Grampians, Mount Arapiles | 1 | Felsen | Copernicus 30 m |
| [x] | 177.1 Arapiles und Grampians, Taipan Wall | 1 | Felsen | Copernicus 30 m |
| [x] | 163.1 Tasman Peninsula | 1 | Felsen | Copernicus 30 m |

## W14 Neuseeland, Australien, Neuguinea

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 48.1 Neuseeländische Alpen, Aoraki / Mount Cook | 8 | 585 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 49.1 Neuseeländische Alpen, Mount Aspiring | 1 | 113 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 50.1 Fiordland | 3 | 507 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 51.1 Neuseeländische Alpen, Mount Whitcombe | 2 | 155 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 52.1 Neuseeländische Alpen, Mount Earnslaw | 1 | 113 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 53.1 Arthur’s Pass | 2 | 160 | LINZ Neuseeland 1 m, wo vorhanden |
| [x] | 104.1 Snowy Mountains | 1 | 113 | Copernicus 30 m |
| [x] | 149.1 Victorian Alps | 1 | 113 | Copernicus 30 m |
| [x] | 156.1 Eastern Arthur Range | 1 | 113 | Copernicus 30 m |
| [x] | 159.1 Tasmanien, Cradle Mountain | 1 | 113 | Copernicus 30 m |
| [x] | 160.1 Tasmanien, Frenchmans Cap | 1 | 113 | Copernicus 30 m |
| [x] | 217.1 Lord Howe Island | 1 | 113 | Copernicus 30 m |
| [x] | 216.1 Sudirman Range | 2 | 148 | Copernicus 30 m |
| [x] | 286.1 Jayawijaya Mountains, Puncak Mandala | 1 | 113 | Copernicus 30 m |
| [x] | 287.1 Jayawijaya Mountains, Puncak Trikora | 1 | 113 | Copernicus 30 m |

## W15 Kaukasus, Altai, Japan, Krim, Huangshan

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 70.1 Kaukasus, Ushba | 7 | 952 | Copernicus 30 m |
| [x] | 71.1 Kaukasus, Mount Elbrus | 1 | 113 | Copernicus 30 m |
| [x] | 72.1 Kaukasus, Mount Kazbek | 1 | 113 | Copernicus 30 m |
| [x] | 73.1 Kaukasus, Tebulosmta | 1 | 113 | Copernicus 30 m |
| [x] | 74.1 Kaukasus, Mount Bazardüzü | 1 | 113 | Copernicus 30 m |
| [x] | 254.1 Altai, Belukha | 1 | 113 | Copernicus 30 m |
| [x] | 255.1 Altai, Khüiten Peak | 1 | 113 | Copernicus 30 m |
| [x] | 40.1 Hida-Gebirge, Hotaka-dake | 4 | 204 | Copernicus 30 m |
| [x] | 41.1 Hida-Gebirge, Norden | 4 | 440 | Copernicus 30 m |
| [x] | 42.1 Tanigawa-Gebirge | 2 | 127 | Copernicus 30 m |
| [x] | 43.1 Akaishi-Gebirge, Aka-dake | 4 | 730 | Copernicus 30 m |
| [x] | 47.1 Übrige Berge in Japan, Myōgi | 1 | 113 | Copernicus 30 m |
| [x] | 158.1 Krimgebirge | 1 | 113 | Copernicus 30 m |
| [x] | 285.1 Huangshan Massif | 1 | 113 | Copernicus 30 m |

## W16 Afrika, Tepuis, Mexiko

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 97.1 Mount Kenya | 4 | 134 | Copernicus 30 m |
| [x] | 98.1 Drakensberg, Mont-aux-Sources | 1 | 113 | Copernicus 30 m |
| [x] | 99.1 Drakensberg, Giant's Castle | 2 | 382 | Copernicus 30 m |
| [x] | 100.1 Drakensberg, Champagne Castle | 1 | 113 | Copernicus 30 m |
| [x] | 237.1 Rwenzori | 7 | 283 | Copernicus 30 m |
| [x] | 227.1 Mulanje Massif | 1 | 113 | Copernicus 30 m |
| [x] | 281.1 Ethiopian Highlands, Abuna Yosef | 1 | 113 | Copernicus 30 m |
| [x] | 282.1 Ethiopian Highlands, Ras Dashen | 1 | 113 | Copernicus 30 m |
| [x] | 214.1 Guiana Highlands | 1 | 113 | Copernicus 30 m |
| [x] | 174.1 Sierra Madre Oriental | 1 | 113 | Copernicus 30 m |

## W17 Himalaya, Karakorum, Hindukusch, Pamir, Tian Shan, China

| | Karte | Ziele | km² | Höhen |
|---|---|---|---|---|
| [x] | 2.3 Masherbrum Mountains, K7 | 2 | 209 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [ ] | 2.4 Siachen Muztagh, Saltoro Kangri | 7 | 1466 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 2.5 Siachen Muztagh, Rimo I | 1 | 357 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 87.1 Ala Archa / Kyrgyz Ala-Too | 3 | 154 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 88.1 Transili-Alatau | 2 | 299 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 105.1 Garhwal Himalaya, Meru Peak | 12 | 1208 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [ ] | 106.1 Nanda Devi und Kumaon | 8 | 1126 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 107.1 Garhwal Himalaya, Panchachuli II | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 124.1 Central Tien Shan | 6 | 757 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 134.1 Rakaposhi-Haramosh Mountains, Rakaposhi | 5 | 1117 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [ ] | 134.2 Hispar Muztagh, Kunyang Chhish | 6 | 962 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 135.1 Daxue Mountains | 7 | 723 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 136.1 Qionglai Mountains | 6 | 352 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 138.1 Batura Muztagh | 4 | 361 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 139.1 Himachal Himalaya, Indrasan | 2 | 141 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 140.1 Himachal Himalaya, Hanuman Tibba | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 144.1 Kashmir Himalaya, Nun | 2 | 170 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [ ] | 145.1 Kishtwar | 7 | 1355 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 199.1 Pamir-Alai | 2 | 233 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 207.1 Panmah Muztagh | 4 | 219 | HMA 8 m, Kachel 370 (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 219.1 High Hindu Kush, Noshaq | 21 | 1325 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 220.1 High Hindu Kush, Baba Tangi | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 221.1 Central Hindu Kush, Koh-i-Marchech | 9 | 560 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 221.2 Central Hindu Kush, Mir Samir | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 222.1 Central Hindu Kush, Koh-e Bandaka | 2 | 150 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 238.1 Ganesh und Sringi | 6 | 668 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 239.1 Western Kokshaal-Too | 3 | 448 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 242.1 Bhutan Himalaya, Gangkhar Puensum | 2 | 390 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 243.1 Bhutan Himalaya, Jomolhari | 2 | 188 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 245.1 Academy of Sciences Range | 3 | 436 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 250.1 Kongur Tagh | 2 | 221 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 251.1 Kongur Shan, Muztagh Ata | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 259.1 Shakhdara Range | 2 | 155 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 261.1 Gurans Himal, Api | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 262.1 Gurans Himal, Saipal | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 263.1 Meili Snow Mountains | 3 | 263 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 266.1 Trans-Alay Range | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 268.1 Yazgulem Range | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 272.1 Gangdise / Kailash Range | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 288.1 Labuche / Lapche Kang Group | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 291.1 Nalakankar Himal | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 292.1 Namcha Barwa Himal | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
| [x] | 297.1 Yulong Snow Mountains | 1 | 113 | HMA 8 m (NASA-Schlüssel), sonst Copernicus 30 m |
