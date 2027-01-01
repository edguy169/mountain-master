# Bericht Prüfer 8: Worte und Zahlen

## Auf einer Seite

Geprüft wurden einzelne Tour, Expedition, Abenteuer und Kindheit. Am Spiel wurde nichts geändert.

**Deine drei Beobachtungen**

- **Fremder Satz beim Versorgen:** Das gibt es öfter. Auf Karten zur Rettung stehen Sätze vom Gipfel, vom Gehen und vom guten Wetter, auch neben einem Verschütteten (Fund 1).
- **„I feel fine about this.“:** In 288 von 575 Karten mit Meinungen steht unter jeder Antwort dasselbe „fine“, auch bei „Don't go“ (47 von 47). Vorschlag: Die Unterzeile nur zeigen, wenn sich die Antworten unterscheiden (Fund 2).
- **Lager am Everest:** Auf deinem Bild liegen die Lager 4 und 5 rund 260 m auseinander, nicht 60 m. Das Problem gibt es trotzdem: Bei anderen Expeditionen liegen Lager nur 32 bis 95 m auseinander (Fund 8).

**Das Wichtigste sonst**

- Bei schwerer Panik heißt es, er reißt sich los und rennt den Hang hinunter. In Wahrheit bleibt er stehen (Fund 20).
- Sätze zum Wetter widersprechen dem Wetter oben im Bild (Funde 3 und 4).
- In der Kindheit und in einigen Sätzen bleiben Meter stehen, auch wenn Fuß eingestellt ist (Fund 6).
- Auf einer Karte steht zweimal „Wait for better weather“, einmal 72 Stunden und einmal 1 Stunde (Fund 7).

**Was gut ist**

- Zahlen: Dieselben Spiele in Meter und Fuß ergeben passende Werte (23.751 Paare).
- Laden mit Rückfrage: „Zurück“ lässt alles stehen, „Ja“ stellt den gespeicherten Stand her (8 Spiele).
- Mehrere Ziele: Der Bericht zeigt sie sauber getrennt.
- Kaputte Dateien werden gemeldet, mit Namen der Datei.

**Wie tief geprüft wurde**

- **Konzept:** Jede Zeile hat jetzt ein Ergebnis, auch die Kindheit, die in meiner Liste zuerst ganz gefehlt hat. „Stimmt“ heißt hier: gelesen und mit den Spieldaten oder dem Programm verglichen. Es heißt **nicht**, dass jede Regel im laufenden Spiel ausgelöst wurde.
- **Ersatzwerte im Programm:** 1.276 Stellen habe ich nicht einzeln ausgelöst. Von den 79 Stellen, die Fehler auffangen, habe ich nur wenige nachweislich ausgelöst (13 kaputte Dateien und Spielstände, alle gemeldet), die anderen nur gelesen.
- **Meldungen:** 129 von 404 kamen in meinen Spielen nie vor.
- **Kommentare:** 363 gelesen, nur 3 nachgerechnet.

## Funde

Schwere: B = Regel fehlt oder wirkt nicht, C = klein. Ein Fund mit A (Absturz, kaputter Spielstand) ist mir nicht begegnet.
`helfen` meint `dotnet spiel/redproto/p8/helfen/bin/Release/net10.0/helfen.dll . en <von> <bis> voraus` (Eiger Westflanke, Juli 1966).

### B

**1. Rettungskarten mit Sätzen aus anderen Lagen** (Art 29)
- Erlebt: „Only that one rise“ oder „Up there the mountain comes to an end“ beim Behandeln, rund 460 m unter dem Gipfel. „Alone you find your own speed“, „Good weather at last … You had been looking forward to that“, „Everybody has to go behind a rock once more“ während ein Freund verschüttet ist, auf der Trage „The rock leans back. You could almost walk it“.
- Nachspielen: `helfen` 11, 15, 52 (Gipfelsatz), 31, 51. Dieselbe Zeile mit `verschuettet` statt `voraus` Saat 71, mit `ich` 71 bis 74, mit `fest` 71 bis 76.
- Erwartet: Nur Sätze zur Not. Bekommen: Sätze vom Gehen und Rasten. 11 Gipfelsätze in 339 Rettungskarten.
- Ursache: `spiel/kern/Szenen/Szenenfolge.cs` 227 bis 251, die wartenden Sätze wandern auf die Rettungskarte.
- Wo noch: Warten auf Hilfe, Trage, nach Ankunft der Retter, Verschüttung.
- Vorschlag: Beim Öffnen einer Rettungskarte wartende Sätze verwerfen, die nicht zur Not gehören.

**2. „I feel fine about this.“ sagt nichts** (Art 29)
- Erlebt: Unter jeder Antwort dasselbe, auch „Don't go“ bei einem Hilferuf, und „Try to get down on your own“ direkt nach „You will not get down on your own any more“. Auch andere Unterzeilen stehen viermal gleich untereinander.
- Nachspielen: `helfen` 1 bis 60, Zeilen mit `meinung`.
- Zahl: 288 von 575 Karten mit Meinungen haben nur „fine“. „Don't go“ 47 von 47, „Leave and go down“ 48 von 49, „Go and help“ 19 von 24.
- Ursache: `Szenenfolge.cs` 273.
- Regel dazu: `daten/oberflaeche.json`, Karte am Berg, verlangt vom Partner „ein Satz mit Bild, nur wenn er etwas will“. Ein „fine“ unter jeder Antwort widerspricht dem.
- Vorschlag: Unterzeile nur, wenn sich mindestens zwei Antworten unterscheiden oder jemand Bedenken hat.

**3. Satz widerspricht dem Wetter** (Art 29)
- Erlebt: Sonne an der Wand bei Regen und Sturm, „Everything is frozen in“ bei 3 °C und Regen, Regensätze bei Schnee und Frost, in einer Szene „frozen“, „rain is washing the ledges“ und „clearing up“ zusammen.
- Nachspielen: `helfen` 7, 13, 16, 27, 48, 52.
- Ursache: `Szenen/Beobachter.cs` 60 (Firn hart braucht nur „gefroren“), 66 (Hitze nur nach Felsgrad).
- Wo noch: Expedition (Lauf `expedition_en_meter_40`, Schritt 690).

**4. „Der Wind ist weg“, während es weht** (Art 29)
- Erlebt: Nach Schnee oder Gewitter auf Wind: „The wind has gone“ oder „Blue from one end…“ im Windwetter, zweimal sogar im Sturm.
- Nachspielen: `laeufe.sh`, Läufe `alles_en_fuss_18` Schritt 554, `alles_en_meter_32` Schritt 763, `expedition_en_meter_28` Schritt 1157.
- Ursache: `Entscheiden/Bergtour.cs` 296 nimmt „Wetter besser“, sobald es nicht von „gut“ auf Wind geht. `Beobachter.cs` 120.

**5. Abenteuer: Sand auf dem Eis, Schlitten ohne Schlitten** (Art 29, alter Fund 102 nur teilweise)
- Erlebt: „neat row in the sand“ (44 mal) und „Rations in the sand“ (16) nahe dem Südpol bei −24 °C, „kiss the ground, but it is wet“ (52) bei −25 °C. Schlittensätze (11 und 47) auch dort, wo kein Schlitten dabei ist, etwa im Anmarsch bei 12 °C.
- Nachspielen: `laeufe.sh`, Art `abenteuer`, Saaten 11 bis 40.
- Vorschlag: Sandsätze nur auf Sand, Schlittensätze nur mit Schlitten.

**6. Meter trotz Fuß** (Art 20)
- Erlebt: „keep ten metres apart“, „two metres“, „one metre“, „Every metre counts“ bei Einstellung Fuß, deutsch ebenso.
- Nachspielen: Läufe `kindheit_en_fuss_22` Schritt 230, `kindheit_de_fuss_11` Schritt 36.
- Ursache: Die Zahlen stehen fest im Text von `texte/karriere_kindheit.*.json`.
- Wo noch: 12 Texte der Kindheit. Außerdem „a few metres at a time“ (`berg.schleppt_sich`), „two lovely metres“ und „about three metres“ im Abenteuer (nur gelesen). Alle in `listen/liste_saetze.tsv`.

**7. Zwei gleiche Knöpfe** (Art 20, dieselbe Art wie alter Fund 78)
- Erlebt: „Wait for better weather“ zweimal auf einer Karte (etwa 72 Stunden und etwa 1 Stunde).
- Nachspielen: `helfen` 6, erste Karte.
- Wo noch: Weitere Fälle in anderen Saaten, deutsch allein 4.
- Vorschlag: „kurz warten“ und „besseres Wetter abwarten“.

**8. Lager dicht aufeinander** (Art 12)
- Erlebt: Am Everest Lager mit nur 32, 35, 45, 48 oder 95 m Abstand in der Höhe, dazu 9 bis 11 Lager.
- Nachspielen: `P8_STIL=Siege dotnet spiel/redproto/p8/lager/bin/Release/net10.0/lager.dll . "Mount Everest" 2005 April <saat> <saat>` mit Saat 3, 5, 16, 23, 24, 25.
- Ursache: `Lager/Lagerplaner.cs`: Die 250 m Mindestabstand gelten nur für gute Plätze. Gibt es keinen, nimmt er den nächsten engen.
- Vorschlag: Den Mindestabstand auch für enge Plätze verlangen. Wenn dann gar kein Plan bleibt, ist das deine Entscheidung.

**9. Todeskarte, wenn man allein war** (Art 29)
- Erlebt: „None of them is coming back. There were so many boots outside the tent this morning.“ bei einer Tagestour allein. Im Bericht zwei Zeilen namens „Deaths“, Ort „near Rotstock and West Flank“.
- Nachspielen: `helfen` 7.

**20. Bei schwerer Panik rennt niemand** (Art 9 und 29, Regel P129 fehlt)
- Erlebt: „… jumps up, tears loose and runs. Down the slope, without a rope, without looking.“ Danach steht er am selben Fleck. Die Meldung kommt auch in steiler Wand, wo er sich festklammern soll.
- Nachspielen: `cd spiel && dotnet redproto/p8/panik/bin/Release/net10.0/panik.dll`, 20 von 20 Fällen bleiben an Stelle 17.
- Erwartet laut Konzept: Im Steilen klammert er sich fest, auf Gehgelände rennt er ungesichert los.
- Ursache: `Entscheiden/Bergtour.cs` 169 lässt den Panischen nur festhalten, `BergtourGehen.cs` 222 wählt den Rennen-Text allein nach der Stärke der Panik, ohne Blick aufs Gelände.
- Wo noch: Alle 6 Sätze `berg.panik_rennt`, der Ereignisname in `Bergereignis.cs` 248.
- Vorschlag: Das Losrennen auf Gehgelände wirklich bauen (mit Sturzgefahr). Bis dahin den Text „klammert sich fest“ nehmen.

### C

| Nr. | Art | Was | Nachspielen oder Stelle |
|---|---|---|---|
| 10 | 9 | „Bis ganz hinauf sind es ungefähr 0 Stunden.“ (alter Fund 89) | `alles_de_meter_21` Schritt 1109, `SpielwerteGrund.cs` 23 rundet |
| 11 | 29 | „You wish yourself good morning“ um 14 Uhr (alter Fund 80) | `alles_de_meter_33` Schritt 817 |
| 12 | 21 | Halb deutsche Schilder: „Sattel on the Ende des Southwest Ridge“, „Scharte below the Gipfelaufbau“ (alter Fund 119) | `expedition_en_meter_12` Schritt 769, `_16` Schritt 37 |
| 13 | 9 | Dieselbe Lagerhöhe steht auf einem Bild als 7.283, 7.289 und 7.300 | Bild `fix13b_everest.jpg` |
| 14 | 20 | „a thousand feet of air“ auch bei Meter | `berg.en.json`, `berg.king_swing` |
| 15 | 29 | „Climb to the divide“ wird wie ein Ortsname in einen Satz gesetzt: „… You had imagined it bigger.“ | `daten/namen_am_berg.json` |
| 16 | 9 | Verletzungsliste liest sich als vier Einträge: „back, slight, fingers, slight“ | Anzeige der Leute am Berg |
| 17 | 26 | 27 Texte zum Anmarsch (`marsch`, `wahl`) zeigt keine Seite, sie stehen noch da (alter Fund 123) | `listen/liste_texte_ohne_direkten_abruf.tsv` |
| 19 | 29 | Regensatz für Nachmittag und Abend sagt „By noon it has got through to your skin“ (nur gelesen) | `abenteuer.en.json`, `abenteuer.berg_regen` |
| 18 | 29 | Zu wenige Sätze für zwei Lagen, eine Prüfung ist rot (schon gemeldet) | `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei` |

### Verdacht (nur gelesen, nicht nachgespielt)

- Kleine Lawine: „Nothing hurts“ kann erscheinen, obwohl sie leicht verletzt hat (`BergtourGehen.cs` um 160, Wurf in `UnterwegsWurf.cs` 162).
- Erdbeben: „fall to your knees“ auch in der Wand.
- Abschied: „You pile up stones over …“ auch wenn die Leiche fort ist.
- Rast: Essenssatz auch bei leerem Vorrat.
- Sätze ohne Bedingung: Richtung („on the way down“), „not on the side that fell“, „Two of them“ bei jeder Gruppengröße, „your brother“, feste Uhrzeit „three in the afternoon“, „Outside it goes on howling“, „no shade on this glacier“, Sonne ohne klares Wetter, „all that white“.
- Kindheit, geschenktes Seil: „Nach der Tour mit 14 schenkt er einem sein altes Seil und ein paar Haken.“ Das Programm merkt sich das nur (`SeilGeschenkt`), liest es aber nirgends. Im Prototyp merkt man davon nichts, weil bis 18 ohnehin alles geliehen ist.
- Kindheit, Rat des Mentors: Laut Konzept schätzt er eine eigene Tour ein wie am Berg (P170). Das Programm kennt nur vier feste Gründe (zu schwer, zu hoch, Winter, allein), `SpielwerteEigene.cs`, `Rat()`. Vor Lawinenlage oder schlechtem Zustand warnt er so nie.
- `SeitenHilfe.cs` 82 fängt jeden Fehler ohne Eintrag ins Protokoll.

## Nicht behoben (alte Nummern)

| Alt | Stand |
|---|---|
| 31 | Teilweise. Keine Begegnung mehr neben dem Notfall, aber fröhliche Sätze auf Rettungskarten (Fund 1) |
| 78 | Die alte Stelle ist behoben, dieselbe Art an neuer Stelle (Fund 7) |
| 80 | Teilweise (Fund 11) |
| 89 | Nicht behoben an der Stundenzahl (Fund 10) |
| 102 | Teilweise (Funde 3 bis 5) |
| 119 | Nicht behoben bei Schildern. Laut Bericht kommen englische Namen erst mit neuen Karten (Fund 12) |
| 123 | Teilweise (Fund 17) |

Behoben:

- Mit ihren Prüfungen nachgelaufen, alle grün: 5, 20, 32, 34, 35, 62, 63, 65, 66, 67, 68, 69, 71, 73, 74, 77, 82, 98, 120, 121, 124, 125, 126, 127, 129, 130, 131, 132.
- 64 (Meilen statt km) in den Läufen gesehen.
- 128 (alte Notizen): beim Lesen aller Notizen im Programm nichts Veraltetes mehr gesehen.
- 70 (Lawine, Spalte, Wechte seltener): Wechten stimmen. Lawine und Spalte sind beim Eichen so festgelegt und im Bericht dazu vermerkt, siehe „Zur Entscheidung“ 1.

## Zur Entscheidung

1. **Konzept nachziehen?** Lawinen bei wenig Schnee löst man 4 bis 5 mal seltener aus als im Konzept, Steinschlag ist mal 0,8. Das ist beim Eichen so festgelegt (`BERICHT_EICHEN.md`, „Im Konzept nachziehen“), steht im Konzept aber noch alt. Vorschlag: nachziehen. Kein Fund.
2. **Unterzeilen bei Antworten:** siehe Fund 2. Vorschlag: nur bei Unterschied.
3. **Anmarschtexte:** zeigen oder streichen? Vorschlag: streichen, bis es den Anmarsch als Seite gibt.
4. **Kleine Abweichungen vom Konzept, kein Fund:** Ruhetage über 6.800 m (Konzept zwei nach jeder Last, Spiel einer nach drei Lasten, offene Frage in `BERICHT_EICHEN_EVEREST.md`). Anmarschliste jetzt 125 Einträge in 96 Gebirgen statt 108 in 80. Kindheit: neun ersetzte Tourenziele (abgenommen) und der Freund lässt sich noch nicht in den Wochenplan eintragen (vorgemerkt). Vorschlag: Konzept nachziehen.

## Je Fehlerart

| Art | Gefunden | Versucht | Zahl der Fälle |
|---|---|---|---|
| 5 Stilles Ausweichen | 1 Verdacht | 79 Fangstellen gelesen, 13 kaputte Dateien und Spielstände. 1.276 Ersatzstellen nur gesiebt | 13 |
| 7 Keine Rückmeldung | 0 | Laden, Speichern, kaputte Dateien über die Brücke | 8 Spiele, 6 kaputte Spielstände, 7 kaputte Dateien |
| 9 Anzeige passt nicht | 10, 13, 16, 20 | Suche in 13,5 Mio. Zeilen, Paarvergleich Meter und Fuß. Chancen gegen 1.000 Würfe NICHT geprüft | 23.751 Paare |
| 11 Falscher Zeitraum | 0 | Nur Tageszahlen bei mehreren Zielen angesehen, sonst nicht geprüft | 1 |
| 19 Versteckt eingeschaltet | 0 | Nicht geprüft. Im Programm stehen 255 „ANNAHME“, in den Daten 146, ich habe sie nicht gegen Entscheidungen gehalten | 0 |
| 20 Beschriftung | 6, 7, 14 | Einheiten in beiden Sprachen, Knöpfe der Rettungskarten, Schalter Tod | siehe Läufe |
| 21 Meldung ohne Zusammenhang | 12 | 404 Meldungen auf Text und Auslöser, 275 im Spiel gesehen | 404 |
| 29 Text passt nicht | 1 bis 5, 9, 11, 15, 18, 19, 20 | 3.565 Sätze gelesen, Rettungskarten, lange Läufe | 3.565 |

Nebenbei: 8 (Art 12), 17 (Art 26). Die anderen Arten gehören nicht zu Prüfer 8.

## Listen

Alle unter `spiel/redproto/p8/listen/`, jede Zeile mit Ergebnis.

| Liste | Zeilen | Davon wirklich geprüft |
|---|---|---|
| Sätze | 3.565 | alle gelesen |
| Meldungen | 404 | 404 auf Text und Auslöser, 275 im Spiel gesehen |
| Texte ohne direkten Abruf | 58 | 58 |
| Fehlerwege | 79 | 5 nachweislich ausgelöst, 74 gelesen |
| Kommentare | 363 | gelesen, 3 nachgerechnet |
| Konzept | 2.567 | alle mit Ergebnis: rund 1.830 gelesen und verglichen, rund 740 nicht Teil, Messwert oder Kartenbau |

Anzeigen haben keine eigene Datei: 11.946 verschiedene Zeilen mit Zahlen aus den Läufen durchsucht (Einheit, Einzahl, leere Lücken) und 23.751 Zahlenpaare verglichen.
