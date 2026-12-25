# Verteilung für die Nacht vom 24.12.2026, alle offenen Karten

Freigegeben vom Auftraggeber. Zwölf Chats. **Welcher Chat welche Liste macht, ist egal**, alte wie neue. Jeder reserviert sich selbst eine freie. Asien (M, N, O) machen eigene Chats mit NASA-Schlüssel, den Rakaposhi (134.1) baut der Betreuer.

| Liste | Alte Karten zum Berichtigen (Regel 9) | Deine Gegend | Karten | ungefähr Stunden |
|---|---|---|---|---|
| **A** | Cotopaxi, dann Alaska (G9) | Vulkane in Süd- und Mittelamerika | 20 | 7,5 |
| **B** | Südpol und die Abenteuerkarten | Vulkane in der übrigen Welt | 19 | 5,2 |
| **C** | Matterhorn und Weissmies (G2) | Hohe Anden, Kaukasus, Altai, Krim | 21 | 7,8 |
| **D** | Patagonien und Torres del Paine (G7) | Patagonien, Feuerland, Antarktis | 19 | 5,8 |
| **E** | Écrins, Blüemlisalp, Rax (G3) | Neuseeland, Australien, Neuguinea | 15 | 4,8 |
| **F** | Mont Blanc und Bauprogramm (G1) | Yukon, Baffin, Grönland, Ellesmere | 16 | 5,2 |
| **G** | Mount Whitney, Tuolumne (G6) | Kanada und USA | 22 | 7,2 |
| **H** | Wadi Rum | Wüste, Türme, Afrika, Tepuis, Mexiko | 24 | 6,5 |
| **I** | Bernina, Ortler (G5) | Alpen, Tatra, Balkan | 16 | 5,3 |
| **J** | Großglockner, Wildspitze (G4) | Pyrenäen, Spanien, Korsika, Provence, Atlas, Großbritannien, Skandinavien | 27 | 8,5 |
| **K** | Fränkische Schweiz, Eldorado, Front Range (G8) | Klettergärten weltweit | 21 | 7,3 |
| **L** | Dolomiten, Drei Zinnen | Marmolada, Kalkalpen, Japan, Huangshan | 16 | 7,2 |
| **M** | keine | Karakorum, Kaschmir, Kongur (braucht den NASA-Schlüssel) | 12 | 7,7 |
| **N** | keine | Himalaya und China (braucht den NASA-Schlüssel) | 16 | 8,0 |
| **O** | keine | Tian Shan, Pamir, Hindukusch (braucht den NASA-Schlüssel) | 13 | 6,2 |

> **Keine Webseiten öffnen und nicht im Netz suchen (gilt ab sofort, 24.12.2026, 23:20 Uhr).** WebFetch, WebSearch und der Browser sind beim Kartenbau verboten, auch für Agenten. Jede Seite muss der Auftraggeber von Hand erlauben, und nachts sitzt niemand da. Erlaubt ist nur, was das Bauprogramm selbst lädt (Höhen, Bilder, OpenStreetMap). Unklare Lagen klärt man mit Recherche, Namen und Höhen aus OpenStreetMap und dem Gelände. Bleibt es unklar, die beste Lage nehmen, in der Konfig als geschätzt kennzeichnen und in den Bericht unter „Später nachsehen“ schreiben. Nicht nachfragen, nicht warten.

## Zuerst eine Liste reservieren

1. Frisch holen. In `verfahren/nacht/` nachsehen, welche Buchstaben schon eine Datei haben, die sind vergeben.
2. Hast du die alten Karten einer freien Zeile selbst gebaut, nimm diese. Sonst irgendeine freie.
3. Datei `verfahren/nacht/<Buchstabe>.txt` anlegen (eine Zeile mit Uhrzeit), nur sie einchecken und sofort hochladen.
4. Meldet das Holen einen Konflikt bei dieser Datei oder liegt sie nach dem Holen schon da, war ein anderer schneller. Eigenen Eintrag zurücknehmen und die nächste freie nehmen. Gebaut wird erst, wenn die eigene Datei oben ist.
5. **M, N und O sind nur für die Asien-Chats**, deren Auftrag das ausdrücklich sagt. Die anderen nehmen A bis L.
6. Ist keine passende Liste mehr frei, kurz melden und nichts bauen.

## Sparsam bauen (gilt ab der jeweils nächsten Karte, 24.12.2026, 23:40 Uhr)

Vom Auftraggeber verlangt, weil das Limit sonst nicht für alle Karten reicht. Teuer war, dass Agenten zu viel lesen und fast jede Linie von Hand neu legen.

1. **Lesen.** Der Agent liest nur `verfahren/programm/ANLEITUNG.md` und die Konfig seiner Karte. Nicht `REGELN.md`, `STAND.md`, Berichte, Listen oder Beispielkarten. Der Chat gibt ihm Nummer, Name und den Hinweis aus der Liste mit.
2. **Lagen rückt zuerst das Programm:** `lagen.py KARTE rechnen`. Von Hand angefasst wird danach nur, was die Prüfung als **FALSCH** meldet, dazu ein Gipfel am falschen Berg und ein Lager an einer unmöglichen Stelle. Ein paar hundert Meter daneben ist kein Fehler. Es bleibt als geschätzt stehen.
3. **Genau gelegt** werden nur Routen mit Bekanntheit A, höchstens fünf je Karte.
4. **Bilder.** Je Karte höchstens Übersicht und Hauptwand, beides am Ende. Keine Bilder einzelner Routen, außer eine ist als FALSCH gemeldet.
5. **Agenten weiterverwenden** (vom Auftraggeber, 23:38 Uhr). Der Chat startet keine neuen Agenten, sondern gibt seinen drei die nächste Karte weiter. Sie haben die Anleitung schon gelesen. Erst wenn einer nicht mehr antwortet oder nach etwa fünf Karten sehr langsam wird, kommt ein frischer.
6. **Kein Warten in kleinen Schritten.** Lange Läufe mit einem einzigen Befehl abwarten, nicht alle paar Sekunden nachsehen.
7. **Rückmeldung** an den Chat höchstens fünf Zeilen, Bericht eine Zeile je Karte.
8. **Reihenfolge.** Zuerst Karten des Grundspiels, dann berühmte Berge, unbekannte zuletzt.

## So wird gearbeitet

1. **Nur mit `verfahren/programm/`** und seiner Anleitung, nicht mit der eigenen alten Kopie. Vorher beide Projekte frisch holen. Zwischendurch oft holen, Verbesserungen am Programm gelten für alle.
2. **Der Chat baut keine Karte selbst.** Er hat drei Agenten (stärkstes Modell, je eigener Klon). Ist einer mit seiner Karte fertig, bekommt derselbe Agent die nächste. Der Agent bekommt nur, was er braucht: Kartennummer, Anleitung, die Hinweise unten. Er meldet höchstens zehn Zeilen zurück. So läuft der Chat nicht voll.
3. **Vor dem Hochladen** sieht der Chat Übersicht und Hauptwand an. `pruefen.py` und `widerspruch.py` sagen ja, die Prüfung der Lagen meldet nichts Falsches oder es ist einzeln angesehen. Danach sofort ins Kartenprojekt, Haken in dieser Datei und in `LISTE_KARTEN_WELT.md`.
4. **Reihenfolge:** wie in der Liste, Berühmtes zuerst. Große Karten (über 800 km²) nie zwei zugleich.
5. **Hängt eine Karte** nach drei ernsthaften Versuchen, kommt sie mit Grund auf die Liste „Hängt“ im Bericht, und die nächste ist dran. Antwortet ein Dienst nicht, warten und eine andere Karte vorziehen.
6. **Fehler im Programm:** kleine behebt der Chat (nicht der Agent), prüft mit einem Ausschnitt und lädt sofort hoch, damit alle ihn haben. Vorher holen, nur die eigene Stelle ändern. Größeres in `verfahren/berichte/PROGRAMM_FUNDE.md` schreiben und drumherum bauen.
7. **Lagen aus der Recherche** sind geschätzt und oft falsch. Prüfen lässt man das Programm, von Hand nur, was es als FALSCH meldet (siehe „Sparsam bauen“). „Gipfel weit weg“ in der Liste heißt, Kartenliste und Recherche nennen verschiedene Stellen. Dann zuerst mit OpenStreetMap und den Höhen klären, welche stimmt, danach die Grenze der Karte passend setzen und `daten/massivliste.json` berichtigen. „Ohne Lage“ heißt, die Recherche hat dafür keine Datei mit Koordinaten unter dieser Kennung. In OpenStreetMap suchen und als geschätzt kennzeichnen.
   **Keine Webseiten öffnen und nicht im Netz suchen (gilt ab sofort, 24.12.2026, 23:20 Uhr).** WebFetch, WebSearch und der Browser sind beim Kartenbau verboten, auch für Agenten. Jede Seite muss der Auftraggeber von Hand erlauben, und nachts sitzt niemand da. Erlaubt ist nur, was das Bauprogramm selbst lädt (Höhen, Bilder, OpenStreetMap). Unklare Lagen klärt man mit Recherche, Namen und Höhen aus OpenStreetMap und dem Gelände. Bleibt es unklar, die beste Lage nehmen, in der Konfig als geschätzt kennzeichnen und in den Bericht unter „Später nachsehen“ schreiben. Nicht nachfragen, nicht warten.
8. **Platz auf dem Rechner:** Rohdaten und Zwischenstände einer Karte löschen, sobald sie oben ist. Sparsame Klone wie in der Anleitung.
9. **Am Ende,** wenn die Liste durch ist: die Funde in den alten Karten deiner Zeile berichtigen, egal wer sie gebaut hat (Tabelle in `verfahren/berichte/BP.md`) und dort nachsehen, ob Höhenkacheln fehlten (`PROBE.md`, Frage 1). Den Eiger macht Liste E.
10. **Bericht** `verfahren/berichte/NACHT_<Liste>.md`, eine Zeile je Karte, laufend ergänzt: Felder, Routen, MB, beide Prüfungen, falsche Lagen, Annahmen. Fragen mit Vorschlag am Ende.

## Liste A, Vulkane in Süd- und Mittelamerika

- [x] 109.1 Ecuadorian Andes, Chimborazo, 219 km²
- [x] 111.1 Ecuadorian Andes, Antisana, 113 km²
- [x] 112.1 Ecuadorian Andes, Cayambe, 113 km²
- [x] 113.1 Ecuadorian Andes, El Altar - El Obispo, 113 km², Gipfel weit weg: El Altar - El Obispo 2,6 km
- [x] 114.1 Ecuadorian Andes, Sangay, 113 km²
- [x] 115.1 Ecuadorian Andes, Illiniza Sur, 133 km²
- [x] 116.1 Ecuadorian Andes, Rucu Pichincha, 113 km²
- [x] 128.1 Colombian Andes, Nevado del Huila, 113 km²
- [x] 129.1 Colombian Andes, Nevado del Ruiz, 385 km²
- [x] 223.1 Central Volcanic Zone, Ojos del Salado, 983 km²
- [x] 224.1 Central Volcanic Zone, Llullaillaco, 113 km²
- [x] 225.1 Central Volcanic Zone, Monte Pissis, 448 km²
- [x] 246.1 Cordillera Occidental, 493 km²
- [x] 228.1 Central Mexican Volcanoes, Popocatépetl, 287 km²
- [x] 229.1 Central Mexican Volcanoes, Pico de Orizaba, 113 km²
- [x] 230.1 Central Mexican Volcanoes, Nevado de Toluca, 113 km²
- [x] 231.1 Central Mexican Volcanoes, La Malinche, 113 km²
- [x] 279.1 Colima Volcanic Complex, 113 km²
- [x] 280.1 Costa Rica, 113 km²
- [x] 283.1 Guatemalan Highlands, 113 km²

## Liste B, Vulkane in der übrigen Welt

- [x] 76.1 North Cascades, Mount Baker, 506 km²
- [x] 125.1 Southern Washington Cascades, Mount Rainier, 113 km²
- [x] 142.1 Oregon Cascades, Mount Hood, 113 km²
- [x] 143.1 Oregon Cascades, Mount Jefferson, 113 km²
- [x] 260.1 California Cascades, 113 km²
- [x] 54.1 Vulkane der Nordinsel, Ruapehu, 113 km²
- [x] 55.1 Vulkane der Nordinsel, Taranaki, 113 km²
- [x] 44.1 Fuji, 113 km²
- [x] 45.1 Übrige Berge in Japan, Daisen, 113 km²
- [x] 46.1 Übrige Berge in Japan, Rishiri, 113 km²
- [x] 210.1 Kilimanjaro, 226 km²
- [x] 289.1 Meru Massif, 113 km²
- [x] 290.1 Mount Cameroon, 113 km²
- [x] 303.1 Virunga, 113 km²
- [x] 295.1 Tibesti, Emi Koussi, 113 km²
- [x] 296.1 Tibesti, Toussidé, 113 km²
- [x] 274.1 Ross Island, Mount Erebus, 113 km²
- [x] 275.1 Ross Island, Mount Terror, 113 km²
- [x] 277.1 Vatnajökull / Öræfi, 113 km²

## Liste C, Hohe Anden, Kaukasus, Altai, Krim

- [x] 95.1 Cordillera Blanca, Huascarán Sur, 732 km²
- [x] 96.1 Cordillera Blanca, Ranrapalca, 245 km²
- [x] 197.1 Cordillera Huayhuash, 172 km²
- [x] 118.1 Cordillera Real, Huayna Potosí, 280 km²
- [x] 119.1 Cordillera Real, Illampu, 162 km²
- [x] 120.1 Principal Cordillera, Aconcagua, 113 km²
- [x] 121.1 Principal Cordillera, Cerro Tupungato, 113 km²
- [x] 122.1 Principal Cordillera, Cerro Mercedario, 328 km²
- [x] 123.1 Principal Cordillera, Cerro Juncal, 369 km²
- [x] 93.1 Cordón del Plata, 160 km²
- [x] 94.1 Cajón del Maipo, 397 km², Gipfel weit weg: Marmolejo 2,3 km
- [x] 130.1 Colombian Andes, Ritacuba Blanco, 220 km², Gipfel weit weg: Cóncavo 3,5 km, Gipfel weit weg: Pan de Azúcar 4,9 km
- [x] 131.1 Colombian Andes, Pico Simón Bolívar, 113 km²
- [x] 70.1 Kaukasus, Ushba, 952 km²
- [x] 71.1 Kaukasus, Mount Elbrus, 113 km²
- [x] 72.1 Kaukasus, Mount Kazbek, 113 km²
- [x] 73.1 Kaukasus, Tebulosmta, 113 km²
- [x] 74.1 Kaukasus, Mount Bazardüzü, 113 km²
- [x] 254.1 Altai, Belukha, 113 km²
- [x] 255.1 Altai, Khüiten Peak, 113 km²
- [x] 158.1 Krimgebirge, 113 km²

## Liste D, Patagonien, Feuerland, Antarktis

- [x] 232.1 Southern Patagonian Icefield, Cerro Murallón, 507 km², Gipfel weit weg: Cerro Murallón 2,1 km
- [x] 233.1 Southern Patagonian Icefield, Lautaro, 113 km²
- [x] 234.1 Southern Patagonian Icefield, Cerro Mayo, 113 km²
- [x] 252.1 Northern Patagonian Icefield, Monte San Lorenzo, 113 km²
- [x] 253.1 Northern Patagonian Icefield, Monte San Valentín, 113 km²
- [x] 211.1 Cordillera Darwin, Monte Sarmiento, 113 km²
- [x] 212.1 Cordillera Darwin, Monte Darwin, 113 km², Gipfel weit weg: Monte Darwin 15,6 km
- [x] 213.1 Cordillera Darwin, Monte Italia, 113 km²
- [x] 91.1 Bariloche mit Frey, Cerro Catedral, 113 km²
- [x] 92.1 Bariloche mit Frey, Tronador, 113 km²
- [x] 208.1 Sentinel Range, 604 km², Gipfel weit weg: Mount Craddock 1,8 km
- [x] 247.1 Fenriskjeften, 206 km²
- [x] 269.1 Antarctic Peninsula, 317 km²
- [x] 284.1 Heritage Range, 113 km²
- [x] 293.1 Queen Alexandra Range, Mount Kirkpatrick, 113 km²
- [x] 294.1 Queen Alexandra Range, Mount Elizabeth, 113 km²
- [x] 298.1 Admiralty Mountains, 113 km²
- [x] 300.1 Humboldt Mountains, 113 km²
- [x] 301.1 Royal Society Range, 113 km²

## Liste E, Neuseeland, Australien, Neuguinea

- [x] 48.1 Neuseeländische Alpen, Aoraki / Mount Cook, 585 km²
- [x] 49.1 Neuseeländische Alpen, Mount Aspiring, 113 km²
- [x] 50.1 Fiordland, 507 km², Gipfel weit weg: Sabre Peak 2,2 km
- [x] 51.1 Neuseeländische Alpen, Mount Whitcombe, 155 km²
- [x] 52.1 Neuseeländische Alpen, Mount Earnslaw, 113 km²
- [x] 53.1 Arthur’s Pass, 160 km²
- [x] 104.1 Snowy Mountains, 113 km²
- [x] 149.1 Victorian Alps, 113 km²
- [x] 156.1 Eastern Arthur Range, 113 km²
- [x] 159.1 Tasmanien, Cradle Mountain, 113 km²
- [x] 160.1 Tasmanien, Frenchmans Cap, 113 km²
- [x] 217.1 Lord Howe Island, 113 km²
- [x] 216.1 Sudirman Range, 148 km², Gipfel weit weg: Puncak Jaya 2,7 km
- [x] 286.1 Jayawijaya Mountains, Puncak Mandala, 113 km²
- [x] 287.1 Jayawijaya Mountains, Puncak Trikora, 113 km²

## Liste F, Yukon, Baffin, Grönland, Ellesmere

- [x] 200.1 Saint Elias Mountains, Mount Logan, 250 km²
- [x] 201.1 Saint Elias Mountains, Mount Fairweather, 133 km², Gipfel weit weg: Mount Quincy Adams 4,4 km
- [x] 202.1 Saint Elias Mountains, Mount Saint Elias, 113 km²
- [x] 203.1 Saint Elias Mountains, Mount Blackburn, 113 km²
- [x] 204.1 Saint Elias Mountains, Mount Bona, 113 km²
- [x] 205.1 Saint Elias Mountains, Mount Lucania, 499 km²
- [x] 206.1 Saint Elias Mountains, Mount Vancouver, 113 km², Gipfel weit weg: Mount Vancouver 2,7 km
- [x] 267.1 Wrangell Mountains, 366 km²
- [x] 209.1 Baffin Island, Auyuittuq, 519 km²
- [x] 240.1 Baffin Island, Walker Citadel, 214 km², Gipfel weit weg: Walker Citadel 20,8 km, Gipfel weit weg: Polar Sun Spire 15,4 km
- [x] 241.1 Baffin Island, Scott Island towers, 113 km², Gipfel weit weg: Scott Island towers 1,6 km
- [x] 270.1 Ellesmere Island, Barbeau Peak, 113 km²
- [x] 271.1 Ellesmere Island, Commonwealth Mountain, 113 km²
- [x] 244.1 Südgrönland, Tasermiut, 218 km², Gipfel weit weg: Hermelnbjerg 4,0 km, Gipfel weit weg: Agdlerussakasit 23,8 km
- [x] 302.1 Schweizerland, 113 km²
- [x] 304.1 Watkins Range, 113 km²

## Liste G, Kanada und USA

- [x] 79.1 Kanadische Rockies, Mount Robson, 113 km²
- [x] 80.1 Kanadische Rockies, Mount Assiniboine, 113 km²
- [x] 81.1 Banff und Bow Valley, 551 km²
- [x] 82.1 Kanadische Rockies, Mount Temple, 337 km²
- [x] 83.1 Kanadische Rockies, North Twin Peak, 528 km²
- [x] 84.1 Kanadische Rockies, Mount Edith Cavell, 113 km²
- [x] 198.1 Bugaboos, 148 km²
- [x] 215.1 Selkirk Mountains, 113 km²
- [x] 226.1 Waddington Range, 178 km²
- [x] 165.1 Squamish / Sea-to-Sky, 113 km²
- [x] 218.1 Mackenzie Mountains, 113 km²
- [x] 75.1 North Cascades, Early Winters Spires, 509 km²
- [x] 132.1 Central Washington Cascades, Mount Stuart, 113 km²
- [x] 133.1 Central Washington Cascades, Mount Index, 178 km²
- [x] 78.1 Teton Range, 226 km²
- [x] 235.1 Wind River Range, Wolf’s Head, 231 km², Gipfel weit weg: Monolith Peak 5,1 km
- [x] 236.1 Wind River Range, Gannett Peak, 113 km²
- [ ] 276.1 Sawatch Range, 113 km²
- [ ] 273.1 Olympic Mountains, 113 km²
- [x] 85.1 White Mountains und Maine, Mount Washington, 113 km²
- [x] 86.1 White Mountains und Maine, Katahdin, 113 km²
- [x] 185.1 Franconia Notch, 113 km²

## Liste H, Wüste, Türme, Afrika, Tepuis, Mexiko

- [x] 278.1 Zion Canyon, 126 km²
- [x] 173.1 Castleton Tower, Felsen
- [x] 173.2 Fisher Towers, The Titan, 113 km²
- [x] 172.1 Navajo Volcanic Field, 113 km²
- [x] 161.1 Devils Tower, 113 km²
- [x] 256.1 Black Canyon of the Gunnison, 113 km², Gipfel weit weg: North Chasm View Wall 1,7 km
- [x] 171.1 Smith Rock State Park, Felsen
- [x] 164.1 Damaraland / Spitzkoppe, 113 km²
- [x] 155.1 Warrumbungles, 123 km²
- [x] 299.1 Hoggar / Ahaggar, 113 km²
- [x] 103.1 Cederberg, 250 km²
- [x] 101.1 Tafelberg bei Kapstadt, 113 km²
- [x] 186.1 Hell’s Gate, Felsen
- [x] 257.1 Ndoto Mountains, 113 km²
- [x] 97.1 Mount Kenya, 134 km²
- [x] 98.1 Drakensberg, Mont-aux-Sources, 113 km², Gipfel weit weg: Mont-aux-Sources 1,9 km
- [x] 99.1 Drakensberg, Giant's Castle, 382 km²
- [x] 100.1 Drakensberg, Champagne Castle, 113 km²
- [x] 237.1 Rwenzori, 283 km², Gipfel weit weg: Mount Baker 2,7 km
- [x] 227.1 Mulanje Massif, 113 km²
- [x] 281.1 Ethiopian Highlands, Abuna Yosef, 113 km²
- [x] 282.1 Ethiopian Highlands, Ras Dashen, 113 km²
- [x] 214.1 Guiana Highlands, 113 km², Gipfel weit weg: Mount Roraima 7,5 km
- [x] 174.1 Sierra Madre Oriental, 113 km²

## Liste I, Alpen, Tatra, Balkan

- [x] 17.1 Allgäuer und Lechtaler Alpen, 581 km²
- [x] 22.1 Hochschwab, 113 km²
- [x] 37.1 Totes Gebirge, 138 km²
- [x] 62.1 Julische Alpen, 299 km²
- [x] 63.1 Steiner Alpen, 183 km²
- [x] 19.1 Hohe Tauern, Hochalmspitze, 113 km²
- [x] 35.1 Rätikon, 145 km²
- [x] 36.1 Silvretta, 113 km²
- [x] 3.6 Urner Alpen, Wendenstöcke, 575 km²
- [x] 31.1 Cottische Alpen, 342 km²
- [x] 61.1 Hohe Tatra, 342 km²
- [x] 146.1 Southern Carpathians, Coștila, 113 km²
- [x] 147.1 Southern Carpathians, Moldoveanu, 113 km²
- [x] 258.1 Pirin, 178 km²
- [x] 265.1 Rila, 300 km²
- [x] 264.1 Olympus Massif, 113 km²

## Liste J, Pyrenäen, Spanien, Korsika, Provence, Atlas, Großbritannien, Skandinavien

- [x] 64.1 Pyrenäen, Pic du Midi d'Ossau, 643 km²
- [x] 65.1 Pyrenäen, Aneto, 317 km²
- [x] 66.1 Pyrenäen, Mallos de Riglos, 113 km²
- [x] 67.1 Katalonische Berge, Pedraforca, 113 km²
- [x] 68.1 Katalonische Berge, Montserrat, 113 km²
- [x] 69.1 Picos de Europa, 147 km²
- [x] 153.1 Sierra Nevada, 113 km²
- [x] 154.1 Korsika, 113 km²
- [x] 150.1 Apennin, 113 km²
- [x] 169.1 Verdon Gorge, 113 km², Gipfel weit weg: Escalès Wall 2,7 km
- [x] 179.1 Calanques, Felsen, Grande Candelle ohne Lage, En-Vau ohne Lage
- [x] 189.1 La Pedriza, Felsen, El Yelmo ohne Lage
- [x] 248.1 High Atlas, Jebel Toubkal, 161 km²
- [x] 249.1 High Atlas, M'Goun, 113 km²
- [x] 56.1 Ben Nevis und Glencoe, 294 km²
- [x] 57.1 Central Cairngorms, 175 km²
- [x] 58.1 Black Cuillin, 177 km²
- [ ] 59.1 Lake District, 190 km²
- [x] 60.1 Snowdonia, 191 km², Gipfel weit weg: Snowdon 1,9 km
- [x] 167.1 Orkney, 143 km²
- [x] 89.1 Jotunheimen, 449 km²
- [x] 90.1 Romsdal Alps, 155 km²
- [x] 141.1 Lofoten, 283 km²
- [x] 148.1 Lyngen Alps, 113 km²
- [x] 151.1 Kebnekaise Massif, 113 km²
- [x] 152.1 Nordland Mountains, 113 km²
- [x] 157.1 Chibinen, 113 km², Gipfel weit weg: Juditschwumtschorr 1,8 km

## Liste K, Klettergärten weltweit

- [x] 38.1 Sächsische Schweiz, Felsen
- [x] 181.1 Donautal und Battert, Battertfelsen, Felsen
- [x] 182.1 Donautal und Battert, Stuhlfels, Felsen, Stuhlfels ohne Lage, Schaufelsen ohne Lage
- [x] 184.1 Fontainebleau, Felsen, Cuvier und Trois Pignons ohne Lage
- [x] 188.1 Krakauer Jura, Felsen, Gipfel weit weg: Mirów und Podlesice 2,9 km
- [x] 190.1 Nideggen in der Eifel, Felsen
- [x] 191.1 Peak District, Felsen, Stanage Edge ohne Lage, Curbar Edge ohne Lage, Froggatt Edge ohne Lage
- [x] 192.1 Peilstein, Felsen
- [x] 193.1 Pfälzer Felsenland, Felsen
- [x] 175.1 Adersbach und Teplitz, Felsen
- [x] 178.1 Böhmisches Paradies, Felsen
- [x] 168.1 Meteora, Felsen
- [x] 180.1 Cornwall, Felsen, Land’s End ohne Lage, Bosigran ohne Lage
- [x] 195.1 Stolby bei Krasnojarsk, Felsen
- [x] 194.1 Shawangunks, Felsen, The Trapps ohne Lage
- [x] 196.1 Suesca, Felsen, Rocas de Suesca ohne Lage
- [x] 43.2 Ogawayama, Yaneiwa, Felsen
- [x] 170.1 Mount Piddington, Felsen, Gipfel weit weg: Mount Piddington climbing area 2,8 km
- [x] 176.1 Arapiles und Grampians, Mount Arapiles, Felsen
- [x] 177.1 Arapiles und Grampians, Taipan Wall, Felsen
- [x] 163.1 Tasman Peninsula, Felsen

## Liste L, Marmolada, Kalkalpen, Japan, Huangshan

- [x] 4.1 Dolomiten, Marmolada, 1141 km²
- [x] 14.1 Wetterstein und Karwendel, 742 km²
- [x] 15.1 Kaisergebirge, 146 km²
- [x] 16.1 Berchtesgadener Alpen, 372 km²
- [x] 20.1 Dachstein, 238 km²
- [x] 21.1 Gesäuse und Hochschwab, Planspitze, 130 km²
- [x] 26.1 Alpstein, 189 km²
- [x] 28.1 Vercors und Chartreuse, Grand Veymont, 157 km²
- [x] 29.1 Vercors und Chartreuse, Dent de Crolles, 113 km²
- [ ] 32.1 Grigna und Resegone, 255 km²

Japan und Huangshan macht seit 00:45 Uhr Liste P (E-Chat), diese Karten hier nicht mehr bauen.

## Liste P, Japan und Huangshan (E-Chat, seit 00:45 Uhr)

- [x] 40.1 Hida-Gebirge, Hotaka-dake, 204 km², Kita-Hotaka-dake mit Takidani ohne Lage, Byōbu-iwa am Hotaka ohne Lage
- [x] 41.1 Hida-Gebirge, Norden, 440 km²
- [x] 42.1 Tanigawa-Gebirge, 127 km²
- [x] 43.1 Akaishi-Gebirge, Aka-dake, 730 km²
- [x] 47.1 Übrige Berge in Japan, Myōgi, 113 km²
- [x] 285.1 Huangshan Massif, 113 km²

## Nur für M, N und O, der NASA-Schlüssel

Er steht im Auftrag des Auftraggebers. Als eine Zeile `Authorization: Bearer <Schlüssel>` in `~/.nasa.hdr` ablegen, Rechte 600. Nur an Server der NASA senden, nie ausgeben, nie in Dateien des Projekts, Berichte oder Antworten schreiben. Agenten bekommen nur den Hinweis, dass die Datei da ist, nie den Schlüssel. Fehlt er im Auftrag, einmal danach fragen und bis dahin die Lagen der ersten Karten prüfen. Landschaft ist `himalaya`, Hinweise in `verfahren/berichte/HIMALAYA_B.md`.

## Liste M, Karakorum, Kaschmir, Kongur

- [x] 207.1 Panmah Muztagh, 219 km²
- [ ] 134.2 Hispar Muztagh, Kunyang Chhish, 962 km²
- [x] 138.1 Batura Muztagh, 361 km²
- [x] 2.3 Masherbrum Mountains, K7, 209 km²
- [ ] 2.4 Siachen Muztagh, Saltoro Kangri, 1466 km²
- [x] 2.5 Siachen Muztagh, Rimo I, 357 km²
- [ ] 145.1 Kishtwar, 1355 km²
- [x] 144.1 Kashmir Himalaya, Nun, 170 km²
- [x] 251.1 Kongur Shan, Muztagh Ata, 113 km²
- [x] 250.1 Kongur Tagh, 221 km²
- [x] 139.1 Himachal Himalaya, Indrasan, 141 km²
- [x] 140.1 Himachal Himalaya, Hanuman Tibba, 113 km²

## Liste N, Himalaya und China

- [x] 105.1 Garhwal Himalaya, Meru Peak, 1208 km², Gipfel weit weg: Kedar Dome 1,8 km
- [ ] 106.1 Nanda Devi und Kumaon, 1126 km²
- [x] 107.1 Garhwal Himalaya, Panchachuli II, 113 km²
- [x] 242.1 Bhutan Himalaya, Gangkhar Puensum, 390 km²
- [x] 243.1 Bhutan Himalaya, Jomolhari, 188 km²
- [x] 292.1 Namcha Barwa Himal, 113 km²
- [x] 272.1 Gangdise / Kailash Range, 113 km²
- [x] 135.1 Daxue Mountains, 723 km²
- [x] 136.1 Qionglai Mountains, 352 km²
- [x] 263.1 Meili Snow Mountains, 263 km², Gipfel weit weg: Cogar Lakpa 17,7 km
- [x] 238.1 Ganesh und Sringi, 668 km²
- [x] 261.1 Gurans Himal, Api, 113 km²
- [x] 262.1 Gurans Himal, Saipal, 113 km²
- [x] 288.1 Labuche / Lapche Kang Group, 113 km²
- [x] 291.1 Nalakankar Himal, 113 km²
- [x] 297.1 Yulong Snow Mountains, 113 km²

## Liste O, Tian Shan, Pamir, Hindukusch

- [x] 199.1 Pamir-Alai, 233 km², Gipfel weit weg: Rocky Ak-Su 2,9 km
- [x] 124.1 Central Tien Shan, 757 km²
- [x] 239.1 Western Kokshaal-Too, 448 km² (Lage Pik Sabor berichtigt)
- [x] 87.1 Ala Archa / Kyrgyz Ala-Too, 154 km²
- [x] 88.1 Transili-Alatau, 299 km²
- [x] 245.1 Academy of Sciences Range, 436 km²
- [x] 259.1 Shakhdara Range, 155 km²
- [x] 266.1 Trans-Alay Range, 113 km²
- [x] 268.1 Yazgulem Range, 113 km²
- [x] 220.1 High Hindu Kush, Baba Tangi, 113 km²
- [x] 219.1 High Hindu Kush, Noshaq, 1325 km² (Lagen berichtigt)
- [x] 221.1 Central Hindu Kush, Koh-i-Marchech, 560 km² (9 Berge in Nuristan, Lagen berichtigt)
- [x] 221.2 Central Hindu Kush, Mir Samir, 113 km² (am 24.12.2026 von 221.1 getrennt, liegt 87 km weiter südwestlich)
- [x] 222.1 Central Hindu Kush, Koh-e Bandaka, 150 km² (jetzt mit Koh-e-Ka-Safed, 4 km südlich)

