# Bericht Prüfer 5 (Verstand)

Zwischenstand. Die Seite für den Auftraggeber kommt ganz nach oben, wenn alle Arten durch sind.

Prüfprogramm: `spiel/red5/e/Lauf` (ändert nichts am Spiel). Einmal bauen:
`export MM_KARTEN=<Karten>; dotnet build -c Release spiel/red5/e/Lauf`, danach
`L=spiel/red5/e/Lauf/bin/Release/net10.0/Lauf.dll`.

## Funde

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
