# Bericht REDWM, Prüfer 5 (Verstand), 02.01.2027

Stand: Zweig redwm, Spielstand 307b44a2. Am Spiel nichts geändert. Werkzeug: `spiel/redwm/p5/pruef/`.

## In einfachen Worten

Bei meinen Läufen ist nichts abgestürzt (Speichern und Laden habe ich nicht geprüft). Aber einiges, worüber man den Kopf schüttelt.

- An 68 Bergen bietet das Spiel Abstiegswege zum Hochklettern an, zum Teil als ersten Vorschlag.
- Wer mitten im Monat den Beruf wechselt, bekommt für die Tage davor kein Geld.
- Auf einer Tour kann dieselbe Figur fünfmal gerettet werden und zahlt jedes Mal 10.000, auch wenn sie sich vorher selbst erholt.
- An der Eiger Nordwand ist es besser, Haken und Klemmen zu Hause zu lassen. Man kommt eher oben an und stirbt eher seltener.
- Waghalsige sterben am Eiger seltener als gewöhnliche Kletterer. Am Everest kommen sie seltener oben an.
- Andere Kletterer versuchen am Matterhorn in Massen die schwersten Grate und scheitern fast immer.
- Manche fahren über zwanzigmal in wenigen Wochen an dieselbe Route.
- Wer in Teilzeit ins Minus gerät, sucht sich nie wieder eine volle Stelle.
- Bei 65 Bergen steht als Höhe "0 m".
- Man fährt mit der Bahn nach Patagonien und Alaska.
- Bekannte Kletterer werden ohne eine einzige Tour sehr reich.
- Der K2 ist im Winter viel ruhiger als der Everest (Verdacht).

Befehle: `MM_KARTEN=<Karten> dotnet spiel/redwm/p5/pruef/bin/Release/net10.0/pruef.dll <Befehl> --repo .` (vorher dort `dotnet build -c Release`).

## Funde, Schwere B

### F1. Abstiegswege als Kletterrouten (Art 27, 10)
- Man erlebt: Als Ziel steht "Abseilen vom Gipfel" (Teufelsturm) oder "Abstieg über die Meadows" (Devils Tower) zum Hochklettern da.
- Nachstellen: `abstieg`.
- Erwartet: Abseilstrecken und reine Abstiege stehen nicht zur Wahl.
- Bekommen: 68 von 767 Bergen haben eine solche Linie in der Auswahl, bei 18 ist sie der erste Vorschlag (auch Fitz Roy, Castleton Tower, Monkey Face). Andere Kletterer gehen sie auch: Saat 2 423 von 29.912 Touren, Saat 4 1.206 von 83.589, Saat 14 870 von 67.038, Saat 3 1.013 von 66.917.
- Ursache: Die Linien mit Kennung `_ABSTIEG` stehen in der Routenliste (`Fern.Routen`) als bekannt, ohne Merkmal "nur hinunter".
- Wo noch: gezählt über alle Berge. Manche sind auch echte Aufstiege (Eiger Westflanke), Abseilpisten nicht.
- Vorschlag: je Linie angeben, ob man sie hinaufklettert. Nur diese anbieten.

### F2. Jobwechsel mitten im Monat kostet den Lohn davor (Art 11)
- Man erlebt: Man wechselt Ende Juni die Stelle und bekommt für den Juni fast nichts.
- Nachstellen: `lohn --ab 3 --tag 30` (auch `--tag 2` und `--tag 16`). Figur mit Bürostelle, Wechsel in Teilzeit mit 11 Tagen.
- Erwartet: alter Lohn bis zum Wechsel, neuer danach.
- Bekommen: Lohn Juni ohne Wechsel 245, mit Wechsel am 2. Juni 102, am 16. Juni 52, am 30. Juni 4.
- Ursache: `GeldBeruf.cs` LohnFuer rechnet nur die neue Stelle ab `BerufSeit`. Die Tage der alten Stelle zählt niemand.
- Wo noch (aus dem Code gelesen, nicht einzeln nachgestellt): jeder Weg über SetzeBeruf, also auch Ende der Lehre oder des Studiums und der automatische Wechsel am Geburtstag. Bei Wechsel zu Profi oder Bergführer gibt LohnFuer für den ganzen Monat 0.
- Vorschlag: beim Wechsel den Lohn bis zum Vortag vormerken und am Monatsende mit auszahlen.

### F3. Rettung mehrfach auf derselben Tour, auch bezahlt nach Selbsterholung (Art 12)
- Man erlebt: Nach einer Woche am Matterhorn ist das Konto bei minus 43.000.
- Nachstellen: `leben --ab 14 --zahl 1 --bis 1964 --spur 1017`.
- Erwartet: ein laufender Einsatz je Notlage. Wer sich selbst erholt, sagt ab.
- Bekommen: Aldo Ricci, Konto 370 auf -43.349 am 21.08.1963, Monatslohn 375. Fünf Einsätze vom 16. bis 21.08. zu je 10.000. Drei davon endeten nach 2,0 Stunden damit, dass es ihm besser ging. In 26 Rechnungen dieser Welt bis 1968 waren 5 von dieser Art.
- Ursache: Jede neue Notlage ruft neu (`BergtourNotfall.cs`, Erholt).
- Wo noch: nur in dieser Welt gezählt.
- Vorschlag und Frage: Das Konzept sagt in Zeile 9872 "Auch ein vergeblicher Einsatz kostet". Gemeint ist vermutlich ein Einsatz, nicht fünf in sechs Tagen. Nach dem zweiten Ruf auf derselben Tour absteigen und weitere Rufe nur mit neuer Verletzung.

### F4. Am Eiger ist Felssicherung ein Nachteil (Art 30)
- Man erlebt: Wer Haken und Klemmen mitnimmt, braucht länger, kommt seltener oben an und ist nicht sicherer.
- Nachstellen: `ausr --gegend massiv_06_eiger_moench_jungfrau --auf ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE --ab MM_NEU_EIGER_ABSTIEG --zahl 1000 --stufe 7 --monat 7 --varianten "bau=1975;ohne=felssicherung"`.
- Erwartet: Mit Sicherung weniger Tote.
- Bekommen (1.000 Seilschaften je Zeile): mit 25,7 % oben, 61 Tote von 2.000, 44,5 Stunden. Ohne 30,3 % oben, 56 Tote, 31,9 Stunden. Bei starken Leuten (Stufe 8, 500 Seilschaften): 59,8 % und 33 Tote gegen 62,8 % und 36 Tote.
- Ursache: Mit Sicherung sterben weniger durch Sturz, dafür mehr durch Steinschlag (Stufe 8: Sturz 2 gegen 24, Steinschlag 24 gegen 11). Die zusätzlichen Stunden in der Wand heben den Schutz auf.
- Wo noch: Am Matterhorn (Hörnli) und an der Nose wirkt die Sicherung richtig (Tote 1 gegen 9, oben 39 gegen 6,5 %).
- Vorschlag: messen, ob am Eiger Sichern zu viel Zeit kostet oder der Steinschlag je Stunde zu hoch ist.

### F5. Waghalsig am Eiger sicherer und erfolgreicher (Art 30)
- Nachstellen: `jahre --art --nur nordwand7 --zahl 20000 --ab 100000`.
- Erwartet: Wagemut mehr Gipfel und mehr Tote.
- Bekommen: waghalsig 85,2 % oben, 3,42 % tot (1.366 von 39.918). Gewöhnlich 65,4 % oben, 4,28 % tot (1.610 von 37.614).
- Ursache offen. Verwandt mit Fund 49 in BERICHT_FIX13_A.md, dort ist der Unterschied beschrieben.
- Wo noch: Everest (F6). Matterhorn und Nose bei 12.000 Touren nichts Deutliches.
- Vorschlag: den Weg über den Gipfel bei Waghalsigen und Gewöhnlichen getrennt zählen.

### F6. Waghalsig am Everest seltener oben (Art 30)
- Nachstellen: `jahre --art --nur everest --arten waghalsig,gewoehnlich,vorsichtig --zahl 400 --ab 100000`.
- Erwartet: Wagemut mehr Gipfel und mehr Tote.
- Bekommen: waghalsig 17,3 % der Leute oben, 0,56 % tot (99 von 17.580). Gewöhnlich 21,8 % und 0,71 % (125), vorsichtig 22,6 % und 0,70 % (123). `tafel --nur everest --zahl 500` des Prüfprogramms zeigt dasselbe (Teams oben 36 gegen 47 %).
- Ursache offen. In `tafel` kehren Waghalsige öfter wegen Wetter um (55 gegen 41 %).
- Vorschlag: messen, wo der Wagemut die Wahl zwischen Warten und Umkehren ändert.

### F7. Matterhorn: die schwersten Grate als Massenziel (Art 12)
- Nachstellen: `leben --ab 3 --zahl 1 --bis 1966 --berg Matterhorn` (Liste in /tmp/p5log/berg_3.txt), Bewertungen mit `fern --werte ja`.
- Erwartet: Die meisten gehen den Hörnligrat.
- Bekommen: 182 Fahrten anderer, 9 mit Gipfel. Furggengrat 59 (4 oben), Zmuttgrat 56 (1), Nordwand 40 (4), Hörnligrat 24 (0). Bei 43 von 59 am Furggengrat und 48 von 56 am Zmuttgrat hatte der Beste Fels 5 oder weniger. 86 von 182 kamen nie vom Boden weg. Hörnli in anderen Welten: oben 2 von 61, 2 von 33, 6 von 141.
- Ursache (Werte gemessen, Wirkung aus dem Code gelesen): Beim Aussuchen gilt Hörnli als Fels 3, Furggen als Fels 5. `passt_nach_luft` gibt "einen Punkt über dem Können" das höchste Gewicht, bei Fels 4 gewinnt also der Furggengrat.
- Wo noch: nur das Matterhorn gezählt.
- Vorschlag: Bewertungen prüfen und bei ähnlicher Passung den bekannten Normalweg vorziehen.

### F8. Dieselbe Tour immer wieder (Art 12)
- Nachstellen: `leben --ab 3 --zahl 1 --bis 1967`.
- Bekommen: 181 Serien von 5 oder mehr Fahrten derselben Person an dieselbe Route binnen 90 Tagen (bis 1976: 546). 23 mal Great White Throne in drei Monaten, nie oben, Umkehr immer bei 1.805 m. 22 mal Mount Whitney Normalweg, nie oben. 24 mal der Boulder La Marie Rose, 21 mal geschafft und weiter.
- Erwartet: Nach wenigen Fehlschlägen oder nach dem Erfolg ein anderes Ziel.
- Ursache offen. Eine Regel für die Wiederholung ganzer Fahrten habe ich im Konzept nicht gefunden.
- Wo noch: alle Welten, in denen ich Lebensläufe gelesen habe.
- Vorschlag: Pause für ein Ziel nach dem Erfolg und nach zwei Fehlschlägen an derselben Stelle.

### F9. Teilzeit mit Schulden ohne Ausweg (Art 12)
- Nachstellen: `leben --ab 14 --zahl 1 --bis 1977 --spur 38` (Jahreszeilen in /tmp/p5log/leben_14.txt, John Gale#38).
- Erwartet: Wer Schulden macht, sucht sich wieder mehr Arbeit (Konzept: Teilzeit "solange das Leben bezahlt ist").
- Bekommen: John Gale, Lehrer (1.080 im Monat), wechselt am 16.02.1963 auf 5 Tage Teilzeit (180), zwei Kinder, Konto -32.653 im Jahr 1976, nie zurück.
- Ursache: `GeldJahresfrage.cs` Rat wechselt bei Lebensinhalt nur zu Berufen mit mehr freien Tagen.
- Wo noch: gilt für alle anderen Kletterer mit Klettern als Lebensinhalt (aus dem Code).
- Vorschlag: bei Schulden zuerst zurück in den gelernten Beruf.

### F10. "0 m" als Höhe (Art 27, 10)
- Man erlebt: "0 m, Sächsische Schweiz" in der Suche nach Teufelsturm.
- Nachstellen: Brücke, `!karriere heim`, Planung, Suche "Teufelsturm".
- Bekommen: 65 Ziele in daten/massivliste.json ohne Höhe (Meteora Towers, Flatirons und andere). Gerechnet wird mit 0 m (`Bergverzeichnis.cs`, `?? 0`).
- Wo noch: `WeltSeite.cs` 54 und 71 formatieren gleich.
- Vorschlag: Höhen nachtragen, ohne Höhe keine Zahl zeigen.

## Funde, Schwere C

### F11. Landweg nach Südamerika und Alaska (Art 27)
- Nachstellen: `reise --von Denver --ziele "Fitz Roy,Denali"`, `reise --alle ja`.
- Bekommen: 1963 ist die billigste bezahlte Art die Bahn (1.110 M und 16 Tage bis Patagonien, 413 M und 6 Tage zum Denali). Von 71.485 Paaren aus 85 Wohnorten gehen 786 mit der Bahn zwischen Nord- und Südamerika, 230 nach Alaska. Die Art wird nicht genannt, Preis und Reisetage stammen aber daraus.
- Erwartet: Schiff oder Flug.
- Vorschlag: zwischen diesen Landmassen nur Schiff und Flug, Alaska mit Fähre oder Flug.

### F12. Bekannte Kletterer werden ohne Tour reich (Art 12, 13)
- Nachstellen: `leben --ab 2 --zahl 1 --bis 1976` (Abschnitt "sehr erfolgreich").
- Bekommen: Tsering Norbu, 48, Bergführer mit 788 Lohn: Konto 696 (1963), 87.348 (1964), 168.313 (1965), 0 Fahrten, später 472.648. Maurice Hertaud 2.449 auf 510.984. In Saat 14 über 1.000.000.
- Ursache: Sponsorenverträge aus dem Ruhm von 1963 laufen weiter und kommen zum Einkommen aus dem Namen.
- Frage an den Autor: Gewollt? Vorschlag: Firmen zahlen ohne Touren nach zwei Jahren deutlich weniger.

### F13. Verdacht: K2 im Winter ruhiger als Everest (Art 27)
- Nachstellen: `wetter`.
- Bekommen: Januar am Gipfel Everest -32°, Wind 151, 1 % gute Tage. K2 -41°, Wind 66, 30 % gute Tage.
- Erwartet: K2 im Winter mindestens so stürmisch.
- Vorschlag: Wetterzone des Karakorum gegen Messungen prüfen.

## Je Fehlerart

| Art | Wie gesucht | Ergebnis | Nicht geprüft |
|---|---|---|---|
| 10 Falscher Ersatzwert | Fehlende Höhe, Heimatort, Lohnstufe eines Landes | Höhe: F10. Heimatort 900 Personen ohne Lücke. Lohnstufe 1.200 Personen ohne Lücke | Nicht jeder Ersatzwert im Programm. Fehlende Routenwerte und Entfernungen nur nebenbei |
| 11 Falsche Zeitspanne | Lohn bei Wechsel, Monatsbuchungen über Jahreswechsel und lange Reisen, Alpenverein, Kreditraten, Sponsorenjahr, Genehmigungsfristen | Lohn: F2. Monatsbuchungen stimmen mit dem Konto überein (Saat 14), Dezember wird vor dem Jahreswechsel gebucht | Vertragsende mitten im Monat, Fristen nur gelesen, Alterswechsel nur stichweise |
| 12 Läuft, aber Unsinn | Lebensläufe aus vier Welten (Saaten 2, 3, 4, 14): erfolgreich, arm, kurz, zufällig, verfolgte Personen | F3, F7, F8, F9, F12 | Leben der eigenen Figur wurde von selbst gespielt, nicht Klick für Klick |
| 13 Im Mittel richtig, einzeln falsch | Höchste und niedrigste Kontostände, Alter, Tourzahlen | F12. Einzelne Ausreißer (über 25 Touren im Jahr, 73 Jahre) hängen an F8 | Keine eigene Streuungsmessung |
| 27 Eingangsdaten | Wetterzonen (6.937), 20 Gipfelwerte, rund 60 Erstbesteigungen, 214 Leistungen bis 1962, Genehmigungstabelle, Löhne, Mieten, Essen, Fahrzeuge, Kredite, Reisepreise, Personennamen und Alter | F1, F10, F11, F13. Sonst in Ordnung (nur Mount Minto liegt mehr als 7° neben seiner Wetterzone) | Nicht jede Datei mit 10 Fällen. Ausrüstungsgewichte und Rettungspreise nicht nachgerechnet |
| 30 Falsche Richtung | Können, Wagemut, Urteil, spätere Jahre, Ausrüstung nach Baujahr und fehlende Teile, beschädigte Teile, ohne Seil, später Start, wenig Essen, ohne Biwak | F4, F5, F6. In Ordnung: Können (Matterhorn Stufe 4/10: 10/99 %, Nose 39/100, Eiger 1/99, Denali 14/100, Everest 0/100), Urteil, spätere Jahre, ohne Seil viel tödlicher (Freerider Fels 9: 47 gegen 0 Tote von 100), später Start, wenig Essen und fehlender Biwaksack nie ein Vorteil, neuere Ausrüstung nicht schlechter | Routenkenntnis, Tempo ohne Seil, Geld und Ruf (nur Code gelesen). Steilheit, Müdigkeit, Neuschnee, Wind, Nässe und loses Gestein nicht einzeln |

Hinweis zum Messen: Ein Vergleich nah gegen fern ohne Ausrüstung hatte am Mont Blanc scheinbar verkehrtes Können gezeigt. Mit Ausrüstung verschwindet das, es ist kein Fund. Richtungen deshalb nur mit `nahfern` und `ausr` messen.
