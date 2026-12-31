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
