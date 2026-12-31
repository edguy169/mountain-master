# Bericht Prüfer 5 (Verstand)

## Für den Auftraggeber

Ich habe geprüft, ob das Spiel sich so verhält, wie ein Bergsteiger es erwarten würde. Geändert habe ich am Spiel nichts.

**Die drei schwersten Fehler**
1. Kurze Wege, die weit unter dem Gipfel enden, zählen als Besteigung des ganzen Berges. Ein Klettersteig bringt den Eiger. (E1)
2. Umgekehrt: Wer auf vielen Felsen ganz oben steht, bekommt keinen Gipfel und oft gar kein Ansehen. (E5)
3. Retter finden einen lebend, und dann kommt niemand. Man stirbt ein, zwei Tage später. (E14)

**Was sich falsch anfühlt**
* Am Eiger sterben Waghalsige seltener als gewöhnliche Leute. (E6)
* Am Denali sterben die Besseren häufiger. (E7)
* Seilschaften liegen tagelang wenige Meter über dem Start, statt heimzugehen. (E8)
* Andere Seilschaften legen sich am Vormittag bis zum nächsten Morgen hin. (E11)
* In der Sahara stehen fast immer Flüsse im Weg. (E12)
* Wer einen Berg überschreitet, läuft danach zur Starthütte zurück, auch 1.000 m wieder hinauf. (E13)

**Kleineres**
Falsches Wetter auf manchen Nachbarbergen (E2), Hütten zu früh da (E3), einzelne falsche Zahlen (E4), unpassende Essensmenge (E9), zwei verschiedene Höhen (E10), "angekommen" schon beim Losgehen (E15), Sätze zur falschen Uhrzeit (E16).

**Was in Ordnung ist**
Mehr Können (außer Denali), bessere Ausrüstung, spätere Jahre, gutes Einschätzen, Seil und Helm wirken in die richtige Richtung. Jahreswechsel und lange Wartezeiten werden richtig gezählt.

**Zwei Entscheidungen für dich, mit Vorschlag**
1. Hütten ohne Baujahr stehen seit 1963. Vorschlag: Baujahre auf den Karten nachtragen, zuerst bei den klar jüngeren.
2. Wo endet eine Überschreitung? Heute erst zurück am Start. Vorschlag: Sie endet unten im Tal, an Bahn oder Straße, die Heimfahrt ist nur ein Satz.

**Grenzen der Prüfung**
An der echten Oberfläche habe ich nur am Matterhorn gespielt. Alles andere lief über ein Prüfprogramm, das dieselbe Spielrechnung und dieselben Texte benutzt, aber ohne deine eigene Planung. Die Bergtexte gibt es noch fast nur auf Englisch.

## Je Art eine Antwort

| Art | Funde | Versucht |
|---|---|---|
| 27 Eingangsdaten | E1, E2, E3, E4, E5, E9 | 320 Karten ganz, Datendateien nach Tabelle unten |
| 30 Richtungstests | E6, E7 | 12 Änderungen an bis zu fünf Messbergen, je 800 bis 6.000 Teams |
| 10 Falscher Ersatzwert | E1, E2, E3, E5, E9, E10, E12, ein Verdacht | 9 Größen, Tabelle unten |
| 11 Falscher Zeitraum | keiner, ein Verdacht | 6 Fälle |
| 13 Einzelne Verläufe | E8, E11, E13 | je 600 Touren an 6 Messbergen, je 100 an Denali und Everest |
| 12 Unsinn | E10, E12, E14, E15, E16 | 63 ganze Touren gelesen, dazu Abenteuerberichte |
| Klarer Menschenverstand | E8, E11, E13 | siehe unten |

Prüfprogramm: `spiel/red5/e/Lauf` (ändert nichts am Spiel). Einmal bauen:
`export MM_KARTEN=<Karten>; dotnet build -c Release spiel/red5/e/Lauf`, danach
`L=spiel/red5/e/Lauf/bin/Release/net10.0/Lauf.dll`.

## Funde Schwere A

### E1. Wer weit unter dem Gipfel aufhört, hat den Berg trotzdem bestiegen
- Art 27 und 12. Schwere A.
- **Was der Spieler erlebt:** Er wählt eine kurze Route, die weit unter dem Gipfel endet. Oben heißt es „Du warst oben“, und Ansehen und Ruhm zählen für den ganzen Berg.
- **Nachstellen:**
  - `dotnet $L tour --karte massiv_06_eiger_moench_jungfrau --route MM_NEU_EIGER_ROTSTOCK_KLETTERSTEIG --wer FelsBigWall --stufe 6 --jahr 2005 --saat 2`
    Ein Klettersteig, Ende bei 2680 m. Wertung: **Eiger 3967 m**, Ansehen 43.
  - `dotnet $L kurz --karte massiv_14_denali --route ROUTE_DENALI_RIDGE_OF_NO_RETURN --wer Hoehe --stufe 8 --jahr 2000 --zahl 12 --wertung`
    Ende 1599 m unter dem Gipfel. Wertung: **Denali 6190 m**, Ansehen 44, bei Saat 1 und 12 Ruhm 20.
  - `dotnet $L kurz --karte massiv_12_dhaulagiri --route ROUTE_DHAULAGIRI_I_SOUTHEAST_RIDGE_AMERICAN_1973_OBJECTIVE --wer Hoehe --stufe 8 --jahr 2000 --monat 5 --zahl 16 --wertung`
    Saat 15: Ende 1619 m unter dem Gipfel, in der Wand. Wertung: **Dhaulagiri I 8167 m**, Ansehen 250.
  - Ebenso Eiger `ROUTE_EIGER_NORTH_FACE_KNEZ_ROUTE` und `..._YETI` (enden in der Wand, Wertung Eiger 3967 m).
- **Erwartet:** Konzept beim Absatz „Routen, die in der Wand enden“ (P340): Sie zählen als Route, bringen aber keinen Gipfel.
- **Bekommen:** Gipfel in der Wertung, am Berg „You are up“, im Bericht „Du warst oben und bist wieder unten“.
- **Ursache:** `kern/Wert/Tourwertung.cs` (Ankunft aus dem Routenende: `An(...)` und `Geplant(...)` setzen immer den Gipfel des Routenziels ein, auch wenn die Route in der Wand endet). `kern/Entscheiden/Bergtour.cs` `Angekommen` setzt „oben“ für jedes Routenende. Die Angabe `endet_unter_gipfel` aus den Karten liest das Spiel nirgends (`kern/Daten/Massiv.cs`).
- **Wo noch:** 6718 wählbare Routen mit Linie. 386 enden mehr als 250 m unter dem Gipfel ihres Berges (852 mehr als 100 m, 106 mehr als 500 m, 24 mehr als 1000 m). Liste: `spiel/red5/e/routen_unter_gipfel.txt`. Das Spiel selbst hält von den 386 nur 57 für „in der Wand“, 313 für ein normales Ende oben, 16 für einen Gipfel. Die Karten markieren 342 der wählbaren Routen mit mehr als 250 m Abstand als „endet unter dem Gipfel“. Ein kleiner Teil der Liste kann richtig sein (Vorgipfel, Überschreitung).
- **Vorschlag:** Endet eine Route deutlich unter dem Gipfel, gilt dieselbe Regel wie bei Routen in der Wand: Route ja, Gipfel nein, Text „Ende der Route“. Ob sie das tut, steht schon in den Karten.
- Nicht geprüft: Karriere.

### E5. Oben gewesen, aber kein Gipfel und oft gar kein Ansehen
Art 27, auch Art 10. Schwere A.

**Was der Spieler erlebt.** Er klettert die Route bis zum Ende, liest "Du warst oben", im Bericht steht aber nur "Ende der Linie: eine Stelle auf 380 m". Kein Gipfel. Bei vielen Felsen gibt es dafür 0 Ansehen und 0 Ruhm.

**Nachstellen.** `L=spiel/red5/e/Lauf/bin/Release/net10.0/Lauf.dll`
- Teufelsturm: `dotnet $L tour --karte massiv_47_saechsische_schweiz --route ROUTE_TEUFELSTURM_ALTER_WEG --jahr 1995 --stufe 8 --saat 1` (Ansehen 0).
- Pillar Rock, Ostgipfel des Elbrus u. a.: `dotnet $L kurz --karte <Karte> --route <Route> --jahr 2005 --stufe 8 --zahl 1 --wertung`.
- Matterhorn: `dotnet $L tour --karte massiv_07_matterhorn --route ROUTE_MATTERHORN_ZMUTT_RIDGE --jahr 2005 --stufe 8 --saat 1` (Ansehen 14, aber kein Gipfel im Bericht).

**Erwartet.** Wer die Route ganz klettert, steht auf dem Gipfel.

**Bekommen.** Stichprobe: 30 Gipfel, deren Höhe in der Gipfelliste nicht zur Karte passt, je eine Tour, alle oben: **20 ohne jede Wertung**. Darunter Teufelsturm, Pillar Rock, Presten, Mallos de Riglos, Meteora, Escalès (Verdon), Elbrus Ostgipfel.

**Ursache.** (1) `kern/Entscheiden/Bergtour.cs` trägt einen Gipfel nur ein, wenn das letzte Feld der Route genau das Gipfelfeld ist. Liegt das Ende wenige Meter daneben, fehlt der Gipfel. (2) Die Ersatzrechnung in `kern/Wert/Tourwertung.cs` sucht den Berg über die Kennung aus der Gipfelliste. Die wird nur gefunden, wenn die Listenhöhe auf 40 m zur Karte passt. Bei vielen Klettergebieten steht in der Liste die Höhe 0 (Teufelsturm) oder eine andere Höhe (Pillar Rock 892, Karte 780).

**Wo noch.** 1.344 von 6.890 Routen enden höchstens 60 m neben und 25 m unter oder über dem Gipfelfeld (289 Gipfel, `python3 spiel/red5/e/knapp_am_gipfel.py`). Bei 283 davon (90 Gipfel) passt die Liste nicht, dort ist 0 Ansehen zu erwarten. Bei den übrigen fehlt der Gipfel im Bericht und in den Rekorden für den Berg.

**Nebenbefund.** Weil die Listenhöhe nicht passt, zählen Teufelsturm, Barbarine, Schrammsteine, The Trapps, Escalès, En-Vau, Asselstein, Pillar Rock und Tahquitz auch bei sonst richtiger Wertung nur 10 statt 40 Ansehen (`printf 'massiv_47_saechsische_schweiz|Barbarine\n' | dotnet $L wert`).

**Vorschlag.** Den Gipfel auch dann eintragen, wenn die Route ihn als Ziel hat und unmittelbar daneben endet. Den Wert über die Kennung des Ziels suchen statt über die Höhe, oder die Höhen in der Liste nachtragen.

### E14 (Art 12 und 13, Schwere A): Die Retter finden einen lebend, und dann kommt niemand

**Was der Spieler erlebt.** Er sitzt am Berg fest und liest "Die Retter haben dich lebend gefunden. Die Retter suchen nach dir." Danach geschieht nichts. Kein Helfer, kein Hubschrauber, keine weitere Suche. Ein bis zwei Tage später sterben er und sein Partner. (Die beiden Sätze stehen außerdem in verkehrter Reihenfolge.)

**Nachstellen.** `dotnet $L tour --karte massiv_94_garhwal_himalaya_meru_peak --route ROUTE_MANA_PEAK_WEST_FACE --jahr 2005 --monat 7 --tag 3 --stufe 8 --leute 2 --saat 32 --sprache de --notfall`. Gefunden am 20.7. gegen 13 Uhr auf 6.720 m, beide tot am 22.7. gegen 11 Uhr. Zählen: `dotnet $L finden --karte .. --route .. --zahl 40` (mit `--ab 41` die nächsten 40).

**Erwartet.** Wer lebend gefunden wird, wird geholt oder bekommt Hilfe, oder das Spiel sagt, warum das nicht geht.

**Bekommen.** Mana Peak, 80 Spielertouren: 7 mal lebend gefunden, 7 mal trotzdem gestorben, nie Hilfe. Vier andere hohe Routen (Huascarán, Gasherbrum II, Nanda Devi, K6, je 40): der Fall kam nicht vor.

**Ursache.** `spiel/kern/Notfall/BergtourSuche.cs`, `Vermissen`: Nach dem Finden passiert nur etwas, wenn schon ein Notfall besteht (`g.Suche.Gefunden && g.Not is ...`). Wer nur nicht mehr weiter kann, ist kein Notfall. Die Suche gilt als erledigt, also sucht auch keiner mehr. Der Notfall "Liegt" entsteht erst am 22.7. um 10:36, kurz vor dem Tod.

**Wo noch.** Dieselbe Stelle gilt für alle Berge und auch für die anderen Seilschaften. Gemessen nur am Mana Peak.

**Vorschlag.** Wer gefunden wird und nicht selbst hinunterkommt, gilt sofort als Notfall mit Rettung.

## Funde Schwere B

### E6. Waghalsigkeit läuft falsch herum
Art 30. Schwere B.

**Was der Spieler erlebt.** Waghalsige Leute sind an der Eiger Nordwand nicht gefährdeter, sondern sicherer als gewöhnliche. Am El Capitan kommen sie seltener hinauf als Vorsichtige.

**Nachstellen.** `dotnet $L art --berg nordwand7 --zahl 6000` und `dotnet $T tafel --nur nose --zahl 4000` (`T=spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll`).

**Erwartet** (Protokoll): mehr Waghalsigkeit, mehr Gipfel und mehr Tote.

**Bekommen.**

| Eiger Nordwand, 6.000 Teams | Los | Leute oben | Tote je 100 | Tote beim Rückweg nach unten |
|---|---|---|---|---|
| waghalsig | 5.993 | 10.174 von 11.986 | 3,19 | 52 |
| gewöhnlich | 5.526 | 7.098 von 11.052 | 3,85 | 130 |
| vorsichtig | 1.994 | 1.658 von 3.988 | 3,39 | 47 |

El Capitan, Nose (4.000 Teams je Art): waghalsig 91 % oben, 0,21 Tote je 100. Gewöhnlich 94 %, 0,19. Vorsichtig 95 %, 0,14. Matterhorn: Richtung stimmt (0,23 gegen 0,20).

**Ursache.** Gemessen: Die Gewöhnlichen sterben vor allem beim Zurückgehen (130 gegen 52) und durch Steine (261 gegen 213). Weitergehen ist damit sicherer als Umkehren. Welche Regel das macht: offen.

**Wo noch.** Eiger Nordwand und Nose. Denali: kein klarer Unterschied (0,54 gegen 0,49).

**Vorschlag.** Den Rückzug aus der Wand prüfen (Steine, Abseilen, Uhrzeit) und was die Waghalsigen beim Sturz mehr riskieren sollen.

### E7. Am Denali sterben die Besseren häufiger
Art 30. Schwere B.

**Was der Spieler erlebt.** Ein starkes Team startet den Gipfelgang aus einem viel tieferen Lager und stürzt dabei öfter tödlich als ein mittleres.

**Nachstellen.** `dotnet $L koennen --berg denali --stufen 6,7,8,10 --zahl 2400`. Eine Tour Tag für Tag: `SPURK=10 dotnet $T bergspur --nur denali --nr 1 --anzahl 1`.

**Erwartet** (Protokoll): mehr Können bringt nicht mehr Tote.

**Bekommen** (je 12.000 Leute).

| Können | Tote | davon Absturz | Absturz beim Gipfelgang ab |
|---|---|---|---|
| 6 | 39 | 25 | Lager 3 (13), Lager 2 (11) |
| 7 | 59 | 41 | Lager 2 (28), Lager 3 (13) |
| 8 | 54 | 43 | Lager 2 (32), Lager 1 (11) |
| 10 | 68 | 62 | Lager 1 (62) |

Bei Können 10 dauert die ganze Tour im Schnitt 5 statt 26 Tage. Im Beispiel: Tag 3 Gipfelgang von 4.329 m, ohne Eingewöhnung im Plan ("Anpassen 0"), niemand wird höhenkrank.

**Ursache.** Die Besseren trauen sich den langen Gipfelgang von weiter unten zu. Dass dabei das Sturzrisiko mitwächst, wird offenbar nicht gegengerechnet (`kern/Leiten`, genaue Stelle offen).

**Wo noch.** Am Everest nicht gesehen (Können 8: 0,59, Können 10: 0,49 je 100).

**Vorschlag.** Bei der Wahl des Gipfellagers die Sturzgefahr des längeren Tages mitrechnen.

### E8. Kurz über dem Start stecken geblieben und dort tagelang gewartet
Klarer Menschenverstand, Art 13. Schwere B.

**Was der Spieler erlebt.** Die Seilschaft kommt nach wenigen Metern nicht weiter, weil sie die Stelle nicht klettern kann. Statt heimzugehen, legt sie sich um zwei Uhr früh hin und liegt bei bestem Wetter vier bis fünf Tage sieben Meter über dem Start, bis das Essen halb ist oder das Wetter kippt.

**Nachstellen.** `dotnet $T bergspur --nur matterhorn --nr 154 --anzahl 1` (ebenso Nr 111). Zählen: 600 Touren mit `bergspur --nr 0 --anzahl 600` in eine Datei, dann `python3 spiel/red5/e/schlafen.py <Datei>`.

**Erwartet.** Wer an einer Stelle nicht klettern kann, lernt das nicht durch Warten. Umkehren noch am selben Tag.

**Bekommen.** Matterhorn Hörnli: in 9 von 600 Touren zwei oder mehr Tage gutes Wetter an derselben Stelle, in 8 davon drei oder mehr, fast immer auf 3271 m (Start 3264 m). Ende: "Können geht so nicht" nach bis zu 121 Stunden. An fünf anderen Messbergen (je 600) kommen zwei Tage selten vor (1 bis 4 Touren).

**Ursache.** `spiel/kern/Entscheiden/BergtourEntscheiden.cs`: Biwak wird auch angeboten, wenn von der Stelle aus kein Weg weiterführt, und zählt dabei als "will zum Ziel". Umkehren direkt am Start bekommt einen sehr kleinen Wunschwert (8 gegen 50) und verliert, solange weder Wetter noch Essen drängen.

**Wo noch.** Trifft die anderen Seilschaften und den Spieler, der seine Tour überspringen lässt oder nur bei Gefahr gefragt werden will. An jeder Route, deren zweite Stelle zu schwer ist.

**Vorschlag.** Wenn an einer Stelle niemand weiterkommt und der Grund das Können ist, kein Biwak anbieten, sondern umkehren.

### E11. Die anderen Seilschaften legen sich schon am Vormittag bis zum nächsten Tag hin
Klarer Menschenverstand, Art 13. Schwere B.

**Was der Spieler erlebt.** Am Matterhorn brauchen die anderen oft zwei Tage. Sie kommen um 8 bis 11 Uhr an der Solvayhütte an (eine Nothütte) und bleiben dort bis zum nächsten Morgen, obwohl der Gipfel nur drei Stunden entfernt ist. Am nächsten Tag stehen sie um 9 Uhr oben.

**Nachstellen.** `dotnet $T bergspur --nur matterhorn --nr 4 --anzahl 1` (auch Nr 5). Zählen: `bergspur --nr 0 --anzahl 600` in eine Datei `spur_matterhorn.txt`, dann `python3 spiel/red5/e/schlafen.py <Datei>`.

**Erwartet** (Protokoll). Kein Tag endet ohne Grund vor dem Nachmittag.

**Bekommen.** Nachtlager zwischen 7 und 13 Uhr auf dem Hinweg: Matterhorn 213 von 600 Touren (208 davon auf 4.002 m), Mont Blanc 219, Nordwand 102, Mittellegi 5, Nose 5, Westflanke 0 (je 600). An Mont Blanc und Nordwand kann ein Teil davon sinnvoll sein (Hütte, Kraft am Ende), am Matterhorn nicht. Von den Matterhorn Seilschaften mit Bergführer, die oben waren, brauchten 148 von 205 mehr als 24 Stunden.

**Ursache.** `Entscheiden/BergtourSchlafen.cs`: Vor dem Aufbruch wird ein Nachtlager eingeplant. `SchlaeftHoch` hält es ein, egal wie früh sie dort sind.

**Wo noch.** Alle anderen Seilschaften an langen Routen. Die Gruppe des Spielers nicht (`PlaneNaechte` lässt sie aus).

**Vorschlag.** Kommen sie so früh an, dass Gipfel und Rückweg noch vor der Dunkelheit passen, das geplante Lager auslassen.

### E12 (Art 10 und 12, Schwere B): In der Sahara stehen fast auf jeder Durchquerung Flüsse im Weg

**Was der Spieler erlebt.** Mitten in der Sahara, im Oktober, ohne dass es geregnet haben muss: "Ein Fluss liegt quer im Weg", braunes schnelles Wasser, Waten bis zum Gürtel, danach ein kleiner Fisch im Stiefel. Meist an mehreren Tagen hintereinander. In der Gobi noch viel öfter (im Mittel an 9,5 Tagen je Reise).

**Nachgestellt.** `dotnet <Tests.dll> abenteuer --nur sahara_nord_sued --koennen 8 --zahl 1 --saat N --text` für N = 1 bis 60, dann `python3 spiel/red5/e/wueste.py <Ordner>`. 48 von 60 Reisen mit Fluss, im Mittel 2,3 Tage je Reise. Gobi (`--nur gobi`, N = 1 bis 20): 20 von 20, im Mittel 9,5 Tage.

**Erwartet.** Eine Sturzflut gibt es nach starkem Regen, sonst ist das Bett trocken.
**Bekommen.** Der Fluss ist immer da, mit derselben Häufigkeit wie ein dauernd fließender.

**Ursache.** Die Karte nennt die Gefahr an den Schluchten von Arak "Sturzflut", führt sie aber als `fluesse` Stufe 2 (mountain-master-maps, abenteuer_sahara_nord_sued/route.json). `AbenteuerGefahren.cs` würfelt Gewässer nur nach Kilometern, ohne Blick auf Regen oder Jahreszeit.

**Wo noch.** Gobi "Am Altai entlang" (720 km, Stufe 2). Weitere Ziele mit `fluesse` in Trockengebieten nicht gefunden (Ténéré, Taklamakan, Thar ohne).

**Vorschlag.** Eigene Art "Sturzflut", die nur an und kurz nach Regentagen auftritt. Für die Gobi die Häufigkeit senken oder an die Schmelze binden.

### E13 (Menschenverstand, Schwere B): Nach der Überschreitung laufen sie bis zur Starthütte zurück, auch 1.000 m wieder hinauf

**Was der Spieler erlebt.** Er überschreitet den Eiger (Mittellegigrat hinauf, Westflanke hinunter) und ist unten bei 2.327 m, an der Bahn. Die Tour ist aber nicht zu Ende. Alle gehen wieder auf 3.329 m zur Mittellegihütte, oft mit einer Nacht dazwischen. Erst dort kommt der Bericht. Die Rückwegzeit steht auch in "Dauer".

**Nachgestellt.** `dotnet <Tests.dll> bergspur --nur mittellegi --nr 485 --anzahl 1`: 16.9. 16 Uhr am Fuß des Abstiegs, 17.9. 13 Uhr zurück. Über 589 beendete Abstiege (`bergspur --nur mittellegi --anzahl 600`): Zeit vom Fuß bis zurück im Mittel 30 h, in 581 Fällen über 12 h. Spielertour 1990, Können 7: Gipfel am 4. gegen 10 Uhr, unten am 5. gegen 10 Uhr.

**Erwartet.** Wer überschreitet, hört unten auf (Bahn, Straße, Tal).
**Bekommen.** Ein Fußmarsch zum Startpunkt, der länger und anstrengender sein kann als die Tour.

**Ursache.** `BergtourEreignisse.cs`, `GehenZurueck`: sucht immer einen Fußweg zum Ausgangspunkt. Das folgt P323 ("Die Tour endet, wenn alle wieder am Ausgangspunkt oder tot sind"), gegen den gesunden Menschenverstand.

**Wo noch.** `dotnet <Lauf.dll> rueckwege`: von 6.718 wählbaren Routen planen 909 mindestens 6 h Rückweg, 291 mindestens 12 h, 39 mindestens 24 h. Große Grandes-Jorasses-Nordwandrouten etwa 16 h, Weißhorn Westwand 17 h. (Gerechnet wie eine Bergtour, die Zahl enthält auch große Berge, die als Expedition gespielt werden.)

**Entscheidung für den Auftraggeber, mit Vorschlag.** Liegt das Ende des Abstiegs tiefer als der Start oder an Ort, Bahn oder Straße, endet die Tour dort. Die Fahrt zurück wird nur als Satz erzählt.

## Funde Schwere C

### E2. Berge auf gemeinsamen Karten bekommen das Wetter des Nachbargebiets
- Art 27 und 10. Schwere C.
- **Was der Spieler erlebt:** Am Cho Oyu fällt im Mai fast dreimal so viel Schnee wie in seinem eigenen Wettergebiet (2,7 statt 1,0 cm am Tag), gute Tage 39 statt 45 %.
- **Nachstellen:** `dotnet $L klima TIBET_HIMALAYA:8188 ROLWALING_HIMAL:8188 --monat 5` (30 Jahre gemittelt). Liste der betroffenen Karten: `python3 spiel/red5/e/zonen.py`.
- **Erwartet:** das Gebiet, das `daten/wetter.json` dem Berg zuordnet. **Bekommen:** das häufigste Gebiet der Karte.
- **Ursache:** `kern/Welt/Wetter.cs` `ZoneVon` (ein Wetter je Karte, mit Absicht so gebaut).
- **Wo noch:** 20 Karten, unter anderem Shishapangma (rechnet mit Langtang statt Tibet), Grand Combin (Mont-Blanc-Gebiet), Badile (Bernina). Außerhalb Himalaya und Karakorum waren die gemessenen Unterschiede klein.
- **Vorschlag:** Das Gebiet des Zielbergs nehmen, nicht das der Karte.

### E3. Hütten ohne Baujahr stehen seit 1963, auch wenn sie viel jünger sind
- Art 27. Schwere C.
- **Was der Spieler erlebt:** 1963 steht die „Unterkunft der Amerikaner 2015“ (Thugla) schon da, ebenso das Refuge de l’Envers des Aiguilles, das laut eigener Lagerliste erst nach 1963 gebaut wurde.
- **Nachstellen:** `dotnet $L steht --karte massiv_01_everest --name Thugla`, `dotnet $L steht --karte massiv_05_mont_blanc --name Envers`.
- **Ursache:** `kern/Daten/MassivTeile.cs` `StehtIm` („ohne Baujahr steht er schon immer“). `Weltjahr.UnterkunftOhneBaujahr` merkt sich die Zweifelsfälle, benutzt wird die Liste im Spiel nirgends.
- **Wo noch:** 389 von 520 Hütten auf den Karten haben kein Baujahr, 363 davon sind auch in der Lagerliste nicht für 1963 belegt. Viele davon sind sicher alt.
- **Entscheidung nötig:** Vorschlag: Baujahr auf den Karten nachtragen, zuerst wo die Lagerliste „nicht 1963“ sagt oder der Name ein späteres Jahr nennt.

### E4. Einzelne falsche Werte in den Daten
- Art 27. Schwere C.
- Cotopaxi: erste Besteigung steht als 1880 (Whymper), richtig ist nach meinem Wissen 1872 (Reiss). `daten/erstbesteigungen.json`. Ohne Quelle geprüft.
- 6 Routenkennungen gibt es zweimal für verschiedene Berge (Mitre Peak K2 und Fiordland, Mount Russell Alaska und Sierra, Mount Baker und Ruwenzori, je Aufstieg und Abstieg). Eine Folge im Spiel habe ich nicht nachgestellt (**Verdacht**).
- **Verdacht:** Auf den höchsten Gipfeln ist der Sommer kaum wärmer als der Mai (Everest August −27 °C, Mai −28 °C, Januar −34 °C). Üblich genannt werden für den Sommer rund −19 °C. Ohne Quelle, mit `dotnet $L klima KHUMBU_MAHALANGUR_HIMAL:8849 --monat 8` nachzumessen.

### E9. Die Packliste gibt dem Spieler ein anderes Essen als die Rechnung der anderen Seilschaften
Art 10, Art 27. Schwere C.

**Was der Spieler erlebt.** Auf langen Wänden ist die vorgeschlagene Essensmenge mal viel zu klein, mal viel zu groß.

**Nachstellen.** `echo "<Karte> <Route> <Jahr> <Können>" | dotnet $L essen`.

**Erwartet.** Eine Rechnung für dieselbe Frage, nah an der wirklichen Dauer.

**Bekommen.**

| Route, Jahr, Können | Spieler packt (Tage) | Rechnung der Teams | wirklich gebraucht |
|---|---|---|---|
| Ridge of No Return 1995, 8 | 5 | 13 | 4,0 |
| Walker-Sporn 1975, 6 | 8 | 4 | 12,0 (umgekehrt) |
| Sea of Dreams 2000, 8 | 8 | 4 | 1,3 |
| Infinite Spur 1995, 8 | 8 | 8 | 13,2 (umgekehrt) |

**Ursache.** `Seiten/Spiel/SpielwertePacken.cs` nimmt die geschätzten Nächte plus eins. `Teams/SpielkernTeams.cs` nimmt das Größere aus diesem Wert und einer zweiten Rechnung (`Essenstage`). Die Schätzung der Nächte rechnet ohne das Tempo der Leute.

**Wo noch.** Jede mehrtägige Route.

**Vorschlag.** Beide Stellen dieselbe Rechnung benutzen lassen und das Tempo der Leute einrechnen.

### E10. Unterwegs steht eine größere Höhe als im Schlussbericht
Art 12 und 13. Schwere C.

**Was der Spieler erlebt.** Er sitzt tagelang "auf 4.880 m", und im Bericht steht "Höchster Punkt: 4.842 m".

**Nachstellen.** `dotnet $L tour --karte massiv_14_denali --route ROUTE_DENALI_CASSIN_RIDGE --jahr 1995 --monat 7 --tag 3 --stufe 7 --saat 1 --leute 2 --punkt 16`

**Erwartet.** Der höchste Punkt liegt nie unter einer Stelle, an der man war.

**Bekommen.** Szenen 21 bis 32 auf 4.883 m, höchstes begangenes Feld und Bericht 4.842 m. Ebenso Cassin Saat 2 (5.720 gegen 5.664) und Walker-Sporn 1975 Saat 3 (3.730 gegen 3.701), 3 von 16 gelesenen Touren mit deutlichem Unterschied nach oben.

**Ursache.** Offen. Die Szene nimmt das Feld, auf dem die Gruppe liegt (`Szenen/Szenenfolge.cs`), der Bericht nur die Felder der gegangenen Stücke (`Entscheiden/BergtourGehen.cs`, `Leiten/Tourverlauf.cs`). Der Absatz zum Liegen liegt offenbar höher als das Ende des Stücks.

**Wo noch.** Auch der Teilwert für "höher als alle davor" rechnet mit dem niedrigeren Wert.

**Vorschlag.** Beim Rasten die Höhe des Liegeplatzes mit in den höchsten Punkt nehmen oder in der Szene dieselbe Höhe zeigen.

### E15 (Art 12, Schwere C): Kurz nach dem Losgehen "kommt man" an der Hütte an, von der man gerade aufgebrochen ist

**Was der Spieler erlebt.** Er geht an der Diavolezza los und liest wenige Sätze später, er sei an der Diavolezza, der Weg sei weiter gewesen als gedacht. Oder am Start: Zum ersten Mal seit Stunden seien die Knöchel gerade.

**Nachstellen.** `dotnet $L tour --karte massiv_29_bernina_bergell --route ROUTE_PIZ_PALUE_CENTRAL_COULOIR --jahr 2005 --monat 7 --tag 3 --stufe 8 --leute 2 --saat 24 --sprache de`. Ebenso Aiguille du Fou, Civetta, Frêney-Pfeiler, Everest Basislager, Lhotse, Moose's Tooth, Ama Dablam. Liste der Läufe: `spiel/red5/e/lese_routen.txt`, Nummer der Zeile ist `--saat`, sonst alles wie oben.

**Erwartet.** Am Startplatz keine Meldung, dass man ihn erreicht hat.

**Bekommen.** Von 18 gelesenen Touren mit benanntem Startplatz 8 mit so einem Satz in den ersten drei Schritten.

**Ursache.** Offen. Die Meldung für "Platz erreicht" kommt offenbar auch für den Startplatz.

**Wo noch.** Jede Tour, die an Hütte oder Basislager beginnt.

**Vorschlag.** Den Startplatz bei dieser Meldung auslassen.

### E16 (Art 12, Schwere C): Sätze passen nicht zur Uhrzeit, die darüber steht

**Was der Spieler erlebt.** Um 22 Uhr ist "ein schöner Tag". Um 1 und um 3 Uhr früh geht die Sonne hinter den Bergen unter. Beim ersten Aufbruch um 7 Uhr schweigt eine Stelle, die "den ganzen Nachmittag" gerasselt hat.

**Nachstellen.** Gleiche Läufe wie bei E15: Zeile 2 (22 Uhr), 6 (4 Uhr, "beautiful day"), 3 (1 Uhr), 29 (3 Uhr), 42 (14 Uhr, Sonne weg), 10 (7 Uhr, "all afternoon").

**Erwartet.** Sätze über Tag, Sonne und Nachmittag nur zur passenden Zeit.

**Bekommen.** Die genannten Fälle in 45 gelesenen Touren.

**Ursache.** Zum Teil haben die Sätze in `spiel/texte/berg.en.json` keine Zeitbedingung (`berg.lawinenhang_voraus` 8, `berg.schnee_weich` 5, `berg.rinne_ruhig` 2). Zum Teil fasst eine Überschrift mit Uhrzeit mehrere Stunden zusammen, dann steht ein Satz vom Vorabend unter der neuen Zeit.

**Wo noch.** Alle Touren über Nacht.

**Vorschlag.** Zeitbedingung nachtragen. Bei langen Abschnitten die Uhrzeit des Satzes nehmen.

## Art 27 Eingangsdaten: was versucht wurde
| Gegenstand | Geprüft | Ergebnis |
|---|---|---|
| Karten (`spiel/red5/e/karten_pruefen.py`) | 320 Karten, 12.215 Gipfel, 9.079 Routen, 60.840 Wegpunkte | E1; 6 doppelte Kennungen; nur 1 Gipfelfeld mehr als 100 m falsch (Spiz d’Agner Sud) |
| Karten, nicht einzeln beurteilt | | 26 Gipfel mehr als 700 m neben der Lage in der Massivliste, 39 Routen älter als die erste Besteigung des Gipfels, 83 Routen mit großen Sprüngen zwischen zwei Feldern, 121 Wegpunkte mehr als 300 m neben der Linie |
| `wetter.json` | 27 bekannte Orte und Monate, Zuordnung aller Berge | jeder Berg hat ein Gebiet; E2, ein Verdacht |
| `erstbesteigungen.json` | 52 bekannte Jahre | 1 falsch (E4) |
| `tote_bis_1962.json`, `achttausender_zuschlag.json` | 30 Werte | passt |
| `bergwerte.json` | alle 4.114 mit Höhe gegen die Regeln im Konzept, Namensvettern | passt |
| `anmarsch.json` | alle 125 Lager und 196 Wege auf Entfernung und Gehtage, 17 einzeln | passt |
| `lager_und_huetten.json`, Hütten auf den Karten | rund 20 bekannte Hütten | Höhen passen; E3 |
| `ausruestung.json` | alle Modelljahre | passt |
| `genehmigungen.json` | Länder und Jahre gelesen | wirkt nur in der Karriere, nicht geprüft |

Nicht geprüft: die übrigen Dateien in `daten/` (vor allem Karriere und Kindheit) und `spiel/wetter/` (gibt es auf diesem Zweig nicht). Die Werte für Körper, Bewegung und Gefahren prüfe ich über die Richtungstests.

## Art 30 Richtungstests: was versucht wurde

Befehle: `python3 spiel/red5/e/richtung.py matterhorn nordwand7 nose denali everest` (je Zeile 3.000 Touren, Denali 800, Everest 300 Expeditionen), Nachrechnen mit `dotnet $L richt --zahl 20000`, Ausrüstung und Zustand mit `dotnet $L ohne --karte .. --route .. --teil ..`. Zahlen sind Tote je 100 Leute und Anteil oben.

| Änderung | Ergebnis |
|---|---|
| Mehr Können | E7 (Denali). Sonst in Ordnung (Matterhorn, Nordwand, Nose) |
| Waghalsig, vorsichtig | E6 |
| Spätere Jahre | in Ordnung. Nordwand 1965/75/90/2015: 3,84 / 2,27 / 1,83 / 1,30, oben 64 bis 94 %. Sonst Unterschiede im Zufall |
| Weniger Steinschlag | in Ordnung. Nordwand 3,84 auf 1,38. Andere Messberge haben auf der Linie kaum Steinschlag |
| Flachere Wand (höchstens 55 Grad) | in Ordnung. Nordwand 3,84 auf 3,11. Matterhorn 0,12 auf 0,18 und Nose 0,12 auf 0,14, aber dort kommen viel mehr hinauf (57 auf 78 %, 58 auf 84 %), je Gipfelgänger gleich |
| Doppelter Neuschnee | Denali 0,20 auf 0,50 (in Ordnung). Everest ändert sich nichts, Lawinen erst bei zehnfachem Schnee (siehe unten) |
| Doppelter Wind | in Ordnung. Weniger Gipfel (Matterhorn 59 auf 45 %, Nordwand 64 auf 49 %, Denali 59 auf 30 %) |
| Doppelte Nässe | in Ordnung. Denali 0,15 auf 0,40, Nordwand kaum Unterschied |
| Ohne Seil | in Ordnung. Eiger 2,00 auf 6,00 und 25 auf 8 Stunden; Mittellegi 0,06 auf 0,28; Matterhorn 0,15 auf 0,27, gleich schnell |
| Ohne Helm, Steigeisen, Pickel | in Ordnung. Matterhorn je 800 Touren: 0,25 auf 0,38 / 0,56 / 0,56 |
| Ortskenntnis | kein klarer Unterschied (Matterhorn 8 gegen 12 Tote je 4.800 Leute, Eiger 64 gegen 60 je 3.200) |
| Müde los (Kraft 45) | in Ordnung. Matterhorn 0,17 auf 0,35; Eiger 2,06 auf 3,44, oben 93 auf 66 % |
| Zu wenig Essen (1 Tag), steht für Fehler beim Planen | in Ordnung. Eiger oben 93 auf 85 % |
| Einschätzungsvermögen schwach, gewöhnlich, sehr gut | in Ordnung. Eiger Nordwand Tote 5,20 / 3,40 / 2,07, oben 62 / 64 / 69 % (je 3.000 Leute, `--teil urteil2,urteil10`). Matterhorn 0,30 / 0,20 / 0,20, alle oben |

**Hinweis Everest.** In 300 Expeditionen (rund 13.000 Leute) stirbt niemand an einer Lawine, auch nicht bei doppeltem Neuschnee. Bei zehnfachem sind es 21. In der Saison fällt dort so wenig, dass die Schwelle für Lawinen nie erreicht wird. Kein Fund, aber beim Eichen ansehen (Startwerte).

## Art 10 Falscher Ersatzwert: was versucht wurde

| Wofür | Womit gerechnet wird | Gegenprobe | Ergebnis |
|---|---|---|---|
| Gipfel in der Wertung | Ende der Route | 3 Routen weit unter dem Gipfel | E1 |
| Berg zum Routenziel | Höhe aus der Gipfelliste, 40 m Spiel | 30 Gipfel | E5 |
| Wetter am Berg | häufigstes Gebiet der Karte | 20 Karten | E2 |
| Alter einer Hütte | ohne Baujahr "immer da" | 2 Hütten, Zählung aller | E3 |
| Essen beim Packen | Nächte plus eins | 4 lange Wände | E9 |
| Gefahr eines Flusses | Kilometer, nicht Regen | 60 Sahara, 20 Gobi | E12 |
| Höchster Punkt | gegangene Stücke | 16 Touren | E10 |
| Gefahr einer Route für das Ansehen | immer Juli (als Annahme vermerkt) | 9 hohe Routen in 4 Monaten | nur Nanga Parbat weicht leicht ab, kein Fund |
| Wert eines Gipfels | Suche über den Namen | Breithorn, Mallos | in Ordnung |

**Verdacht (nur gelesen, Schwere C).** Ob ein Teilerfolg als Winterleistung zählt, entscheidet der Tag des letzten gegangenen Stücks, also vielleicht der Abstieg (`spiel/kern/Wert/Tourwertung.cs`, Zeile 460). Bei Touren über den 1. März oder 1. Dezember könnte das falsch sein.

## Art 11 Falscher Zeitraum: was versucht wurde

| Fall | Ergebnis |
|---|---|
| Nose, Start 30.12.2020 (`dotnet $L tour .. --jahr 2020 --monat 12 --tag 30`) | endet am 31.12., Dauer und Wertung passen |
| Walker-Sporn, gleicher Befehl | Start 2.1., Gipfel 3.1., kein Absturz des Programms |
| Ridge of No Return, gleicher Befehl | Start 3.1., ebenso |
| Walker-Sporn über zwölf Tage | Dauer passt zu den Daten, 47 Stunden Warten eingehalten |
| Oberfläche: "3 Tage", Freitag 7 Uhr bis Montag 7 Uhr | richtig |
| Oberfläche: "13 Tage gewartet" | richtig |

Monats und Jahreswechsel bei Geld, Alter und Karriere gehören nicht zu meinem Teil.

## Art 13 Einzelne Verläufe: was versucht wurde

`dotnet $L verlaeufe --berg matterhorn,westflanke,mittellegi,nordwand7,nose,montblanc --zahl 600`, für Denali und Everest `--zahl 100`. Schnellste, langsamste, tödlichste und zufällige Verläufe Tag für Tag angesehen (`bergspur --nr`, `spiel/red5/e/kurzspur.py`). Funde E8, E11, E13. Todesfälle wirkten glaubhaft, ebenso sieben Tage Warten eines Verletzten auf Rettung (Westflanke Nr 557). Am Everest und Denali nur wenige Verläufe ganz gelesen.

## Art 12 Unsinn: was versucht wurde

* 45 Touren auf zufälligen Routen der ganzen Welt (`spiel/red5/e/lese_routen.txt`, Stufe 8, zwei Leute, Juli 2005), dazu 16 an Matterhorn, Eiger, Nose, Walker, Cassin und 2 an der Oberfläche. Zusammen 63. Entschieden wurde immer nach dem Rat des Spiels.
* Abenteuer: je 4 Berichte von 8 Zielen (Südpol, Nordpol, Antarktis, Grönland, Jostedalsbreen, Grand Canyon, Südgeorgien, Ténéré), Sahara und Gobi mit E12. Dauern je Ziel mit `dotnet $T abenteuer --zahl 200`. Sahara West nach Ost (347 Tage) und Ténéré (29 Tage) sind gegenüber der Wirklichkeit lang, das sind als Startwert gekennzeichnete Zahlen.
* 477 Fragen aus 16 Touren (`spiel/red5/e/angebote.py`): nichts Schweres. "Schnell durch" zeigt oft dieselbe Dauer wie der normale Weg (Rundung).
* Expeditionen nur im Schnelldurchlauf, nicht als gelesene Spielertour.

## Klarer Menschenverstand (Abschnitt 5)

| Regel | Ergebnis |
|---|---|
| Kein Tag endet ohne Grund vor dem Nachmittag | verletzt, E11 und E8 |
| Niemand geht ohne Grund einen schwereren Weg zurück | verletzt beim Rückweg zum Start, E13 |
| Niemand lässt zurück, was er zum Überleben braucht | in den gelesenen Touren nicht gesehen |
| Bewölkung hält keinen auf | in den gelesenen Touren nicht gesehen, nicht eigens gezählt |
| Eine Route über Wanderwege ist keine große Wand | in der Stufe in Ordnung (Olymp Stufe 2), aber ein Klettersteig bringt den Eiger, E1 |

## Was nicht geprüft werden konnte

* Oberfläche nur am Matterhorn. Expeditionen und Abenteuer dort nicht gespielt.
* Deutsche Bergtexte gibt es bis auf den Pendelquergang noch nicht (laut Programm folgen sie später, kein Fund). Gelesen wurde Englisch.
* Karriere und Kindheit (nicht mein Auftrag).
