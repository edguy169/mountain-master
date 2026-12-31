# Nachprüfung RED5-D, laufende Notizen

| Alt | Urteil | Befehl | Fälle |
|---|---|---|---|
| P1-41 | bestätigt | cd spiel/red5/a; python3 umkehr.py 7000 90 0 (allein: ... 90 1) | zu mehreren 24 von 59 danach höher, allein 0 von 67 |
| P1-42 | bestätigt | python3 spiel/red5/a/retter.py | Eiger nach 5 Wartetagen 2 von 6, 0 bis 4 Tage 0, Snowdonia 0 |
| P1-1 | bestätigt | python3 spiel/red5/d/abstieg_hinauf.py 122 30 Snowdon Snowdon "Crib Goch" 2 (und 110 12 ... 3) | 2 von rund 9 mit Umplanen gingen erst hinauf |
| P1-2 | bestätigt | D.dll solotext/solo --karte massiv_09_yosemite --route ROUTE_EL_CAPITAN_THE_NOSE | Satz in 10 von 10; Stücke ohne Seil: Nose 40 von 40, Steck-Salathé 30 von 40 |
| P3-F1 | bestätigt | pruef teilen --ab 1 --zahl 40; --alles --ab 100 --zahl 3000 | erzwungen 10 von 10 am falschen Ort; im Spiel 4 Trennungen in 379 Etappen, 8 Leute falsch |
| P3-F9 | bestätigt | pruef umbau --ab 54 --zahl 1; --ab 1 --zahl 180 | 41 Wechsel, 26 mit Verlust, 95 von 395 ohne Weg versetzt |
| P4-F8 | bestätigt | Gleich.dll teamzahl 10 Mittellegi 7; teammenue | 3 Teams 10 von 30 oben statt 30 |
| P4-F2 | bestätigt | Gleich.dll brille 30 | als Spieler 0 von 120 schneeblind, als anderer 25 |
| P4-F1 | bestätigt | Gleich.dll tour 200 "Nose 1963" 2; "Nose 1975" 2 | 6er zu dritt 1963: 107 gegen 34 oben; 1975: 173 gegen 72 |
| P4-F5 | bestätigt | Gleich.dll abent 10 4; abspur antarktis_quer 5 0 4 | 400 Paare: Tote 30 ohne, 6 mit; gerettet 16 gegen 68 |
| P5-E1 | bestätigt | Lauf.dll tour ... Rotstock-Klettersteig; kurz Dhaulagiri | Eiger-Wertung bei Ende 2683 m; Dhaulagiri Saat 15 |
| P5-E5 | bestätigt | Lauf.dll tour Teufelsturm; knapp_am_gipfel.py | Ansehen 0, kein Gipfel; 1344 Routen enden knapp daneben |
| P5-E14 | bestätigt | Lauf.dll tour ... Mana Peak Saat 32; finden --zahl 40 | 4 von 40 gefunden, alle 4 gestorben |
| P1-44 | bestätigt | d/Hoch: Hoch.dll --ab 1 --zahl 30 | Anzeige höher als je jemand war in 17 von 30, niedriger in 15 |
| P1-45 | bestätigt | texte/en.json 451/452 gegen Drueber.cs 112 | Texte vertauscht |
| P4-F3 | bestätigt | s2/Gleich.dll exp 80 2 0 (JAHR=1980, auch AUS=90) | Spieler Mitglied 29 Tote und 10 mal selbst tot gegen 17 und 2 |

Schwere A: 16 von 16 bestätigt.

## Wo noch (A)

- P3-F1: d/Lauf D.dll spalte: abgespaltene Gruppe verliert Umkehrzeit, halbe Rationen, NurHin, NurHinunter, Gipfeltag, SchautOben.
- P1-41: nur Berg (BergtourEntscheiden.cs 329). Abenteuer nicht betroffen: d/Abkehr --zahl 100, 53 mal Umkehren, 0 übergangen.
- P1-44: d/Hoch --ab 1 --zahl 100: 64 von 100 zu hoch, 53 zu niedrig. Gleiche Rechnung SpielwerteExpedition.cs 164, SpielwerteWand.cs 64.
- P1-42 (nur gelesen): g.Beginn auch in BergtourZeit.cs 27 (wach seit), Bergtour.cs 142 (Höchstdauer), BergtourSchlafen.cs 20 und 90.

## Schwere B, Prüfer 1

| Alt | Urteil | Befehl / Beleg | Fälle, Ursache, wo noch |
|---|---|---|---|
| P1-3 | bestätigt | d/Lauf D.dll wand --karte <jede massiv_*>; Lauf.dll tour Nose | 2085 Kletterrouten (1591 ab Wert 5) mit leichtem Weg zum Gipfel gehen trotzdem die eigene Route hinunter, 208 Karten; Snowdon Great Slab dabei. Teams/SpielkernTeams.cs Abstieg |
| P1-4 | bestätigt | red5/a/wege.py <Kartenordner> spiel/massive | 217 Routen Weg-Abschnitt mit Feld ab 4, 16 ab 6, 7 reine Wege; Reintal 29 von 180 Weg-Feldern, bis 7 |
| P1-5 | bestätigt (Code) | Entscheiden/Entscheidung.cs Aufloesen 233-258 | keine Rückfrage vor Teilen oder Umkehren; gilt Berg und, ähnlich, Abenteuer |
| P1-15 | bestätigt | d: vielspiel 3016/2061/4005 | 11 von 91 Klicks. Ursache: Entscheiden/Bergtour.cs 149 (Zusammenbruch: bis 6 mal 8 Stunden Ruhe ohne Halt) |
| P1-16 | bestätigt | d/route_zurueck.py 106 107 108 | 3 von 3, Nächte 7 auf 1. Ursache: Seiten/Spiel/SpielwertePacken.cs 36 (Packseite schreibt Naechte/Packliste schon beim Ansehen) |
| P1-17 | bestätigt, Entscheidung | Seeds 105, 301-305 | 6 von 6 Start 0 oder 1 Uhr |
| P1-27 | bestätigt (Code) | Leiten/ExpeditionLager.cs 266-285 | Gipfel ist kein Haltegrund; im eigenen Lauf kein Gipfelerfolg erreicht |
| P1-28 | bestätigt | d/exped.py 3 Annapurna (STIL=porters WUERFELN=1) | "Someone has died." ohne Namen, 2 mal. Seiten/Spiel/SpielwerteExpedition.cs 114, en.json 1299 |
| P1-29 | bestätigt, Ursache gefunden | red5/a/nanga.py; D.dll oben | Lagerfeld = Gipfelfeld 144963. Leiten/Expeditionskarte.cs 273: Zelt neben die Linie darf auch auf das Gipfelfeld. Wo noch: jede Route, bei der ein Nachbar der letzten Felder der Gipfel ist |
| P1-30 | bestätigt | d/exped.py 4 Everest tag 150 April (STIL=Siege WUERFELN=1) | nach "I go on alone" 62 Tage "The summit team is on its way", dann Out of time. Leiten/ExpeditionMorgen.cs 180 und ExpeditionTag (GipfelAuftraege); genaue Stelle offen |
| P1-31 | bestätigt | d/exped.py 111 Annapurna | 114, 106, 489, 243, 478 Tage. ExpeditionLager.cs 14 |
| P1-46 | bestätigt (Code) | Szenen/Szenenfolge.cs 217 | |
| P1-47 | bestätigt (Code) | Seiten/Spiel/SpielwerteExpedition.cs 108 | "Everything is packed" ohne jede Prüfung |
| P1-51 | bestätigt (Code) | Szenen/Tourende.cs 44-47, Leiten/Tourverlauf.cs 131 | |
| P1-52 | bestätigt, eher C | d/abent_pack.py 122 "Ténéré" -8; "Amazon" -30 | keine Warnung beim Packen, aber beide Zahlen stehen nebeneinander. Nordpol: 54 Tage Essen für 51, trotzdem ab Tag 4 halbe Rationen |
| P1-53 | nicht nachstellbar | d/abent_pack.py, 40 Läufe mit 66 bis 130 Tagen | Regel steht so im Code (Abenteuer/AbenteuerGefahren.cs 131-133: nur bis zum nächsten Ausweg) |
| P1-54 | bestätigt (Code) | oberflaeche/seiten_abenteuer.js 35, SpielwerteAbenteuer.cs 298, 331 | |

## Schwere B, Prüfer 2 bis 5

| Alt | Urteil | Befehl / Beleg | Fälle, Ursache |
|---|---|---|---|
| P2-F1 | bestätigt | g/Gleich.dll lernen 25 | Felder daneben 0 % in 4 Touren. Welt/Lernen.cs Geklettert, Vorbeigehen nur aus der Karriere gerufen |
| P2-F2 | bestätigt (Code) | grep GehHeim MeldetSich LehntAb | kein Aufrufer. Doppelt mit P4-F4 |
| P2-F3 | bestätigt (Code) | grep "SelbstEinteilen =" | nur beim Laden |
| P2-F4 | bestätigt (Code) | grep Gruppenplan | nur Leiten/SpielkernLeiten.cs 27, liest niemand |
| P2-F5 | bestätigt | g/Gleich.dll aus 8 | Eiger: 8 von 8 Umkehr, Frage davor war eine andere. Bergtour.cs 164, BergtourSchlafen.cs 70 ohne Blick auf den Spieler |
| P2-F6 | bestätigt (Code) | SpielwerteExpedition.cs 228 | nur Mögliches wird gezeigt |
| P2-F8 | bestätigt (Code) | grep Flaschenplan | nur beim Laden gesetzt |
| P3-F2 | bestätigt | pruef summen --ab 8 --zahl 1 --alles | Depot 105 kg wird Zeltmaterial (45 auf 150) |
| P3-F3 | bestätigt | pruef zwilling --ab 18 --zahl 1 | anderer Text ab Klick 12 |
| P3-F5 | bestätigt | pruef stil --ab 1 --zahl 10 | 20 von 20 Gruppe weg und frei an |
| P3-F7 | bestätigt | pruef erbe --ab 1 --zahl 20 | 13 von 13 neue Gruppen erben |
| P3-F8 | bestätigt | pruef abent --ab 1 --zahl 400 | 3 natürliche Trennungen: alte Gruppe verirrt, neue nicht |
| P3-F10 | bestätigt | pruef klickwechsel --leer --ab 8 --zahl 1 | Tag 10 auf 0, 39 auf 49 Tage, Essen 107 auf 127 |
| P3-F12 | bestätigt | pruef tod --ab 1 --zahl 60 | Todeszeilen nur Name und Ursache |
| P4-F4 | bestätigt (Code) | ExpeditionMorgen.cs 59, 121 | Spieler ausgenommen |
| P4-F6 | bestätigt | s2/Gleich.dll abbrille 10; expbrille 15 | 400 Abenteuer und 60 Expeditionen, 0 Verluste |
| P4-F10 | bestätigt | s2/Gleich.dll weisen 200 (auch UMKEHR=1) | Westflanke 152 oben 7 tot gegen 117 und 2. BergtourEntscheiden.cs 280 |
| P5-E6 | bestätigt | Lauf.dll art nordwand7 6000; Tests tafel nose 4000 | waghalsig 3,19 gegen 3,85 Tote je 100; Nose 91 % gegen 94 % oben |
| P5-E7 | bestätigt | Lauf.dll koennen denali 2400 | Stufe 8: 54 Tote, Stufe 10: 68, davon 62 Absturz ab Lager 1 |
| P5-E8 | bestätigt | bergspur matterhorn 154; schlafen.py 600 | 121,7 h, 9 von 600 |
| P5-E11 | bestätigt | schlafen.py 600 | 213 von 600 Nachtlager am Vormittag |
| P5-E12 | bestätigt | abenteuer sahara_nord_sued Saat 1 bis 30; wueste.py | 22 von 30 mit Fluss |
| P5-E13 | bestätigt | bergspur mittellegi 485 | unten 2327 m, dann 20 h zurück auf 3329 m |

## Prüfer 8, Schwere A und B

| Alt | Urteil | Beleg |
|---|---|---|
| P8-F21 (A) | bestätigt | Tests --filter Fixseil: Fixseile_altern_und_reissen ist ROT (0,34 erwartet, 0,08). Bewegung/Fixseile.cs 94 teilt durch 30 |
| P8-F30 (A) | bestätigt (Code) | Abenteuer/Abenteuerkarte.cs Liste liest ohne Auffangen. Keine kaputte Kopie gebaut |
| P8-F1 | bestätigt (Code) | SpielwerteTour.cs 100, Koerper/Verletzungen.cs 232: Krankheit zählt nicht, Anzeige "rested" |
| P8-F2 | bestätigt | wie P1-44 |
| P8-F3 | bestätigt (Code) | BergtourEntscheiden.cs 289, Bergtour.cs 177 geben Uhr(g) |
| P8-F4 | bestätigt (Text) | texte/abenteuer.en.json "{km} km" |
| P8-F7 | bestätigt | massen expedition 0 30: eigene Figur Flasche leer 0 von 12, krank 0 von 25 mit Satz. Leiten/Expedition.cs 59 Meldungen liest niemand |
| P8-F12 | bestätigt | massen absage 1 20: 17 von 17 KriseOhneAusweg. ExpeditionMorgen.cs 233. Doppelt mit P1-34, P3-F11 |
| P8-F18 | bestätigt (Code) | SpielwerteZiel.cs 41: Alpin (0,0) |
| P8-F19 | bestätigt (Code) | BergtourEntscheiden.cs 140: nur frei, keine Not |
| P8-F20 | bestätigt | BessereAus, Bemerkt ohne Aufrufer. Fixseile.cs 127-138 |
| P8-F23 | bestätigt | wie P2-F1 |
| P8-F25 | bestätigt | red5/g/werte: Lawine 1 zu 100000 statt 20000, Wechte 1 zu 100 statt 10. daten/gefahren.json |
| P8-F26 | bestätigt | massen mit G_KG: 6,00 kg in allen Jahren 1963 bis 1996. Weltjahr.SauerstoffflascheKg ohne Leser |
| P8-F28 | bestätigt (Code) | Koerper/Koerperregeln.cs 211: ohne Schalter |
| P8-F31 | bestätigt (Code) | so festgelegt, Entscheidung für den Auftraggeber |
| P8-F32 | bestätigt (Code) | Seiten/Spiel/Reiseziele.cs 57 wirft den Ladebericht weg |

## Prüfer 1, Schwere C

| Alt | Urteil | Beleg |
|---|---|---|
| 9 | bestätigt (Code) | BergtourEntscheiden.cs 212: zwei Wahlen Bleiben mit verschiedener Dauer |
| 10 | bestätigt (Code) | BergtourEntscheiden.cs 164: Biwak bis zum nächsten Morgen auch früh am Tag |
| 11, 20 | bestätigt (Text) | Tageszeit "nacht" gilt auch nach Mitternacht (Erzaehler.cs 154) |
| 14, 48 | nicht nachgestellt | |
| 18 | bestätigt (Code) | BergSeiten.cs 90 ohne Meldung, Spielwerte.cs 122 neue Tour ohne die Linien |
| 21 | bestätigt (Code) | SpielwertePacken.cs 111 zeigt nur Stücke und Essen |
| 22 | bestätigt (Code) | BergansichtLinien.cs 355 macht aus dem Umweg eine eigene Linie |
| 24 | bestätigt (Code) | seiten_vorher.js 260, Drueber.cs 25 ohne Rückfrage |
| 25 | bestätigt (Text) | seite.frei_aussen "a {wert}", "about {zahl}" mit 0 |
| 26 | bestätigt (Code) | NeuerKletterer.cs 362 würfelt den Geburtstag bei jedem Fertig neu |
| 32 | bestätigt (Text) | expedition.halt_lager_weg nennt kein Lager |
| 33 | bestätigt (Code) | SpielwerteExpedition.cs 129: Woche = 10 Tage |
| 34 | bestätigt | wie P8-F12 |
| 35 | bestätigt | red5/a/nanga.py mit mitglieder=0: 3 von 3 Routen "no place for camps" |
| 37 | bestätigt | exped.py 2 Kangch, porters: Sturmfrage an drei Tagen in Folge |
| 38 | bestätigt (Text, Bedingung) | lager_erreicht 6, pause_nach_tod 3 ohne Bedingung; ExpeditionGrund.cs 53 "Lower down" auch im Basislager |
| 39 | bestätigt (Text) | halt_jemand_krank, halt_gruppe_zurueck ohne Namen |
| 40 | bestätigt (Code) | seiten_vorher.js 112 |
| 43 | bestätigt (Code) | SpielwerteGrund.cs 30 prüft nur heute und morgen |
| 49 | bestätigt (Code) | Berghöhe und Kartenhöhe gemischt, SpielwertePacken.cs 58 |
| 55, 56 | bestätigt (Text, Bedingung) | durchnaesst 3, dorf 12, vorrat_knapp 3 ohne Bedingung |
| 57 | bestätigt | vielspiel 2000 ff., seilsatz.py: 8 Spiele ohne Seil mit Seilsätzen |
| 58 | bestätigt | red5/a/ueber.py 2017: danach geht Turn back denselben Weg hinunter |
| 6, 7, 8, 12, 13, 19, 23, 36, 50 | nicht nachgestellt | |

## Prüfer 2 bis 5, Schwere C

| Alt | Urteil | Beleg |
|---|---|---|
| P2-F7 | bestätigt (Code) | LandDerSeite wird nur beim Laden gesetzt (SpielkernNotfall.cs 76) |
| P2-F9 | bestätigt | 210 Zeilen ANNAHME außerhalb Karriere |
| P3-F4 | bestätigt (Code) | Zusammenhalt.cs 45 speichert die Woche nur mit Einträgen |
| P3-F6 | bestätigt | 21 doppelte Kennungen in daten/massivliste.json |
| P3-F11 | bestätigt | wie P8-F12 |
| P4-F7 | bestätigt | Gleich expdauer 8: 25 von 59 Ansagen mehr als doppelt so lang |
| P4-F9 | bestätigt | Gleich tourreihe 12: 8 Meldungen mit früherer Uhrzeit, 7 Touren |
| P5-E2 | bestätigt | Lauf klima: Cho Oyu 2,7 statt 1,0 cm Schnee |
| P5-E3 | bestätigt | Lauf steht: Thugla 2015 und Envers stehen 1963 |
| P5-E4 | Cotopaxi bestätigt (1880 in den Daten, richtig 1872), Rest Verdacht | |
| P5-E9 | bestätigt (Code) | zwei verschiedene Rechnungen fürs Essen |
| P5-E10 | bestätigt | Lauf tour Cassin: 4.880 m angezeigt, Bericht 4.842 m |
| P5-E15 | bestätigt | Lauf tour Palü: "You are at Berghaus Diavolezza" im dritten Schritt |
| P5-E16 | bestätigt (Text) | die drei Sätze haben keine Zeitbedingung |

## Prüfer 8, Schwere C

| Alt | Urteil | Beleg |
|---|---|---|
| F5 | bestätigt (Code) | red5/g/namen_englisch.tsv, Erzaehler.cs 44 |
| F6 | bestätigt (Text) | keine Einzahl bei grund_gipfeltag, teil_fixseil, ablauf_von_lagern, rationen |
| F8 | bestätigt (Code) | Szenenfolge.cs 215 streicht Sätze zum Weg am Tourende |
| F9 | bestätigt | "berg.depot" wird nirgends gemeldet |
| F10 | bestätigt | liste2_ohne_abruf.py: Liste der Schlüssel ohne Abruf |
| F11 | bestätigt (Code) | Tragtiere liest nur die Packseite |
| F13, F14, F16, F17 | bestätigt (Text) | Sätze ohne Bedingung zu Leutezahl, Schlitten, Vorabend |
| F15 | bestätigt (Text) | wetter_besser 8 "You wake up" für morgens, auch wenn man wach klettert |
| F22 | bestätigt | massen expedition 0 30: 42 von 58 Tagen mit "ausgebessert" ohne altes oder fehlendes Seil |
| F27, F29 | bestätigt (Code) | |
| F36 | bestätigt (Code) | Drueber.cs 95 beachtet Speichere() nicht |
| F24 | nicht nachgestellt | |
| F33, F34, F35 | nicht nachgestellt | hätte kaputte Kopien gebraucht |

## Art 31: Prüfungen, die wenig prüfen (nur gelesen, red5/d/art31.py)

672 Prüfungen (ohne Karriere und Kindheit). Jede hat eine Behauptung, selbst oder über eine Hilfe.

1. Ausgedachter Berg statt echter Karte: Leiten/ExpeditionTests.cs (Testberg), Leiten/SpaehenTests.cs (Unbekannterberg).
2. Gefahren abgeschaltet: Bewegung/SicherungTests.cs, Bewegung/FixTests.cs 131, 357, 454 (Probetouren.OhneGefahren).
3. Helfer am Berg durch Platzhalter ersetzt: Notfall/EreignisTests.cs, Notfall/NotfalltourTests.cs (Station, Team, Niemand).
4. Ohne Karte still übersprungen, weder grün noch rot: PruefungFaelltAus an 13 Stellen.
5. Sehr weite Grenzen: EreignisTests.cs 43 (1.000 bis 9.000 m), 47 (0,4 bis 30 Stunden), GefahrenTests.cs 113 (neue Wechte nach 1 bis 399 Tagen), LinienplanerTests.cs 173 (30 bis 90 Stunden), SpaehenTests.cs 62 (3 bis 14 Tage).
6. Elf Prüfungen mit nur einer Behauptung der Art "mehr als nichts" (Ausgabe des Skripts).
7. Eine vorhandene Prüfung ist rot: Fixseile_altern_und_reissen (P8-F21).
Die 40 verdrehten Stellen aus dem Protokoll sind laut Auftrag nicht gemacht.

## Prüfer 7 (alle), Befehle mit red5/f/werkzeug

| Alt | Urteil | Beleg |
|---|---|---|
| P7-F1 (A) | bestätigt | route 8 4: mit Laden 4 von 4 Fehler, ohne 0 |
| P7-F4 (A) | bestätigt | abfrage 380 36 und 392 49: Frage weg, ein Tag vergangen |
| P7-F3 | bestätigt | rast: jede Stunde 7,94 |
| P7-F7 | bestätigt | fuehrung 3: 91 von 91 Ladungen ohne Anführer, 5 Entscheidungen anders |
| P7-F10 | bestätigt | lagerweg 0: 50 Essen, 5 Flaschen, 100 kg weg |
| P7-F11 | bestätigt | depot 0: aus Essen und Flaschen werden 60 kg Material |
| P7-F12 | bestätigt (Code) | FixseilLegen wird nirgends gesetzt |
| P7-F13 | bestätigt | BeginneAnmarsch nur in Prüfungen |
| P7-F14 | bestätigt | sturmseil 60: 37 Sturmtage, 0 Aufträge |
| P7-F15 | bestätigt | schreck2 80: 38 von 41 sofort, 0 wartend |
| P7-F16 | bestätigt | aussicht: 19 von 72 Lagen mit falscher Hoffnung |
| P7-F17, F18 | bestätigt | Gruppenplan, FuerDieFamilien ohne Aufrufer |
| P7-F2 | bestätigt | knopf 65: Frage keine_lager nach dem Laden zu |
| P7-F5 | bestätigt | gleich knopf 0 60 10: 4 von 7 Spielen weichen ab |
| P7-F6 | bestätigt (Code) | NeuerKletterer._liste nicht gespeichert |
| P7-F8 | bestätigt | bericht 88 209: "free" fehlt nach dem Laden |
| P7-F9 | bestätigt | ladebei 94 257: "A spot at 6,050 m" statt "Camp 1 above the Icefall" |

## Lücken, selbst geprüft

- Bewölkung hält keinen auf (red5/d/wolken.py): in K2 Saat 5 und 7 wartet die Expedition an 3 von 6 bewölkten Tagen mit "weather is too bad".
- Zeitfolge der Meldungen: Expedition 1031 von 4830, Abenteuer 30 von 3551 Meldungen mit früherer Zeit als die davor (massen expedition 0 30, abenteuer 0 40).

## Nachträge (nach den Berichten 7 und 8)

Diese Urteile gelten, wo die Tabellen oben noch „Code“ oder „nicht nachgestellt“ sagen.

| Alt | Urteil | Befehl (in spiel/red5/d) | Ergebnis |
|---|---|---|---|
| P1-27 | nachgespielt | python3 rest.py 27 tag; python3 rest.py 27 ereignis | tag zeigt den Funkspruch zum Gipfel, ereignis nie, Bericht nennt den Gipfel am 2. Juli |
| P1-46 | nur gelesen | python3 rest2.py 46 | Fall kam nicht |
| P1-47, P8-F18 | nachgespielt | python3 rest3.py | Essen 0 Tage bei "Everything is packed"; Alpinstil ohne Zeile Träger |
| P1-51 | nachgespielt | python3 rest.py 51 | "less than an hour", "waited 6 days" |
| P8-F1 | nachgespielt | python3 krank.py | 15 von 32 Beschwerden zeigen "rested" |
| P8-F3 | nachgespielt | lauf . en meter 2 578 alles aus.tsv | "12 am was only a number" um etwa 12 am |
| P8-F19 | nachgespielt | G_FREI=1 G_WAHL=1 massen tour 4 5 | Haken ohne Not; HakenErlaubt ohne Aufrufer |
| P8-F24, F33, F34, F35 | nachgestellt | Werkzeuge von Prüfer 8 (red5/g) | 9 von 173 Tagen; 31 anders geladen; 116 ohne Meldung; 310/117/158 von 585 |
| P8-F28 | nachgestellt | dotnet run -c Release --project Erschoepft (aus dem Hauptordner) | Kosten 10 werden 11 |
| P8-F30, F32 | nachgestellt | Kopie der Karten mit halber Datei | Start unmöglich; Gebiet fehlt ohne Meldung |
