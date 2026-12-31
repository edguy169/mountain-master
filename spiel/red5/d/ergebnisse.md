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
