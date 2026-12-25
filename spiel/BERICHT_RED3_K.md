# Bericht RED3 K: Konzept gegen Code (World Mode)

Stand geprüft: Commit 6753f0c3, Konzept v451. Regelliste: spiel/RED_K_LISTE_WM.md (331 Regeln). Ergänzt am 25.12.2026 um den Nachtrag „nachrechnen“ (R25, neue Zahlen, drei Welten).

## Anzahl

A: 1 · B: 13 · C: 11

Von 331 Regeln: 226 stimmen, 6 sind falsch, 16 halb, 5 fehlen, 12 sind vergessen, 41 kommen noch, 25 sind nicht geprüft. Widersprüche im Konzept habe ich keine gefunden.

## Das Wichtigste zuerst

1. **A** (R1) Wer in der Kindheit die Schule bis zum Abitur wählt, bekommt am 1. Januar 1963 einen ausgewürfelten Beruf und kann dabei das Abitur verlieren.
2. **B** (R2) Essen und Wohnen haben keine Wirkung.
3. **B** (R3) Bei der Arbeit lernt niemand etwas.
4. **B** (R4) Wochenendtouren und der feste Partner im Wochenplan fehlen und stehen in keinem Paket.
5. **B** (R5) Die Regeln für Bergsteiger im Ostblock fehlen größtenteils und stehen in keinem Paket.
6. **B** (R25) Im Yosemite schickt das Spiel die Leute im Hochsommer los statt im Frühjahr und Herbst.
7. **B** (R20) Das Ersparte beim Start hängt weder am Alter noch am Land.
8. **B** (R21) Die Japaner am Baltoro Kangri müssen ihre Expedition selbst noch bezahlen.
9. **B** (R23) Das Comeback aus der Halbrente steht in keinem Paket.
10. **B** (R6) In großer Höhe mit Sauerstoff gibt es bis 8.000 m zu viele Punkte.

Nicht in einem Paket des Codingplans (bitte dort ergänzen): R3 (Lernen im Beruf), R4, R5, R23, R24.

## Nachgerechnet (Nachtrag)

Eigenes Programm außerhalb des Projekts gegen den Kern, Stand 6753f0c3. Bis auf R25, R6 und die unten genannten offenen Posten kam überall das heraus, was im Konzept steht.

| Bereich | Was gerechnet wurde |
|---|---|
| Reisen | Dauer und Preis je Verkehrsmittel und Jahr, Flugpreise, Suezkanal, Fracht, Gepäck, Fahrzeuge, Flüge ins Basislager, Anmärsche |
| Lernen | Punkte, Talent, Bremse, Höchstwerte, Höhe je Tag, Nacht und Notlage, Ausdauer und Kraft |
| Kindheit | Fels und Punkte mit 18, alle 15 Felder |
| Gesundheit | Lebenserwartung, Herzinfarkt, Schlaganfall je Höhe |
| Geld | Urlaub, Lohn und Leben je Land, Führerlohn und Führertage, Miete, Kauf, Umzug, Zinsen und Kredite, Medien, Stiftungen, Versicherung, Preise je Jahr, Aufteilung der Kosten im Team |
| Weltstart | Frauenanteil 5,7 % (6 Welten), Alter, Talent (weniger „niedrig“ wegen der im Konzept genannten Ausnahmen), Eigenschaften, 134 Paare, keiner ohne Bekannte, keine doppelten Namen |
| Führungen | 1 bis 3 Kunden, 2 Tage, Kunden 1 bis 2 Stufen schwächer, im Winter halb Skikurs |
| Ablauf | Längste Woche 1,2 s (erlaubt 2 s), niemand auf zwei Fahrten gleichzeitig |
| Vorlagen | Die Probeprogramme in verfahren/spiel/ laufen durch, außer karten_probe (schon bekannt, Anfrage 25). partner_gefahr_probe.py, die der Plan nennt, gibt es nicht. Mit dem Kern verglichen sind Altern, Schlaganfall, Stiftung, Umziehen, Anmarsch, Reisezeit (bis auf R25) und Jugend, die übrigen nur laufen gelassen |

## Welten: was vorkam und was nie

Drei Welten mit 1.000 Leuten von 1963 bis Ende 1985, die dritte mit Spieler.

| Kam vor | Zahlen je Welt |
|---|---|
| Kündigungen | 13, 9, 1 |
| Verträge mit Förderern | 468, 471, 455 |
| Verträge mit Firmen | 131, 131, 136 |
| Verlagsverträge, Kredite, Kader, Unfälle und Tote | in allen drei |
| Herzinfarkt | 4, 4, 5 |
| Raub | 3, 2, 2 |
| Entführung | 1, 2, 1 |
| Stiftungen 1 bis 6 | in allen drei, Stiftung 7 nur einmal |

| Kam nie vor | Grund |
|---|---|
| Umzug an einen neuen Ort | Niemand entscheidet ihn, offene Anfrage 33 |
| Kinder | Beziehungen sind noch Platzhalter |
| Verträge mit Verein, Staat, Sender | Offene Anfrage 40, Sender hängt am Film |
| Film | Braucht Ruhm ab 2.000, der Ruhm ist noch Platzhalter |
| Ehrungen, Karrierewechsel | Ruhm ist noch Platzhalter |
| Stiftung 8 (Fondazione Grandi Pareti) | Sie zahlt nur für eine große Wand mit Route. Die Planung ist noch Platzhalter und gibt anderen Leuten nie eine Route mit |

Diese Lücken hängen alle an Teilen, die noch nicht gebaut sind. Deshalb zählen sie nicht als eigene Funde.

## Was nicht geprüft werden konnte

- Regeln am Berg (auch gleich viele Verletzte und Tote bei den fernen Touren), Seiten und Paketbau. Das sind die 25 offenen Zeilen der Liste.
- Die Platzhalterthemen laut Auftrag.
- Große Tabellen der Daten (Berge, Orte, Ausrüstung) sind teils nur in Stichproben verglichen.
- Die Karten selbst: geprüft ist nur, wie die Karriere sie anbindet.

## Funde

### R1 (A) Kindheit mit Abitur ergibt Zufallsberuf
- Konzept K148, Zeile 2828 (P188, P300). Wer zur Schule geht, hat mit 18 Abitur. Nur wer mit 15 die Lehre wählt, hat einen Beruf und kein Studium.
- Code: Leute/Kindheit/KindheitSzenen.cs setzt bei "Schule" Beruf = "". Leute/LeuteKindheit.cs (NimmAusDerKindheit) schreibt diesen leeren Text in die Figur. Geld/GeldBeruf.cs:38 nimmt nur einen nicht leeren Beruf an, sonst läuft der Berufswürfel. Zeile 67 setzt bei Büro oder Handwerk Abitur = false.
- Eingabe: Kindheit, Frage "beruf", Antwort 1 (Schule). Ergebnis: Hilfsarbeit, Handwerk, Büro, Bergführer usw. nach Würfel. Erwartet: Student oder ohne Beruf, mit Abitur.

### R2 (B) Essen und Wohnen wirken nicht
- Konzept Zeile 1738 bis 1778 (K65, K67, P137).
- Code: Geld/GeldHaushalt.cs:66 Haushalt() liefert Erholung und Verfassung, niemand ruft es auf. Leute/LeuteGesundheit.cs:229 erholt jeden gleich (ErholtAmTag), Leute/LeuteLernen.cs:79 Erholt rechnet nur 3 je Tag.
- Eingabe: Haus und gutes Essen gegen Zelt und sparsam. Ergebnis: gleiche Verfassung. Erwartet: die Unterschiede aus der Tabelle.

### R3 (B) Kein Lernen bei der Arbeit
- Konzept Zeile 375 bis 404 (K19, P56), dazu passende Arbeit hält die Form (Zeile 1488) und Lehrer lernen halb Führung (Zeile 1734).
- Code: Leute/LeuteLernen.cs:87 HoleNach zählt nur Training und Bergtage, nichts nach Beruf. Beim Spieler bucht der Arbeitstag nur Geld. Der Kommentar in Zeile 8 ("nach Beruf") stimmt nicht.
- Eingabe: ein Jahr Bergführer, Waldarbeit oder Lehrer ohne Touren. Ergebnis: keine Punkte aus der Arbeit. Erwartet: Punkte nach der Tabelle.
- Der Codingplan nennt bei WM1.3 nur "Touren und Training".

### R4 (B) Wochenendtouren und fester Partner fehlen (in keinem Paket)
- Konzept Zeile 1689 bis 1716 (K59, K60, P85): Freitag und Sonntagabend je ein halber Reisetag, Reichweite je nach Fahrzeug und Jahr, fester Partner im Wochenplan.
- Code: nichts davon. P85 kommt im Codingplan v7 nicht vor, keine offene Anfrage.

### R5 (B) Ostblock fehlt (in keinem Paket)
- Konzept Zeile 2204 bis 2380 (K115 bis K122, P83, P187): Chance auf einen Pass, Westgäste, Trainingsjahr und Sommer in der Sowjetunion, Expeditionen Chinas je Jahr, im Westen bleiben.
- Code: gebaut sind nur 900 M Gehalt, Umzugsverbot und dass man sich nicht über die Grenze kennt. P83 und P187 stehen im Codingplan nicht.

### R6 (B) Sauerstoff erst ab 8.000 m gezählt
- Konzept Zeile 279 bis 281 (K10): mit Flasche ab 7.000 m halbe Punkte und Schwere 0,5 weniger.
- Code: Fern/Fernregeln.cs:43 und Fern/Fernlauf.cs:112 beachten die Flasche erst ab 8.000 m.
- Eingabe: ein Tag auf 7.500 m mit Flasche. Ergebnis: 40 Punkte, Schwere 7. Erwartet: 20 Punkte, Schwere 6,5.

### R7 (B) Klettergarten lehrt Fels nur bis 6
- Konzept Zeile 1453 bis 1457 (K20, P56).
- Code: Anschluss/Platzhalter/ZeitPlatzhalter.cs:10 rechnet "klettergarten" wie Training zuhause, daten/leute.json daheim_hoechstens Fels 6.

### R8 (B) Monatsrückblick zeigt nur Training
- Konzept Zeile 1464 bis 1467 (K33): Geld, Arbeit, Training, Gesundheit, Reisen.
- Code: der einzige Aufruf von Rueckblick.Trage ist Leute/LeuteLernen.cs:57.

### R9 (B) Hilfe für ein anderes Team und Notlagen bringen nichts
- Konzept Zeile 231 (K7, P116): 60 Punkte Überleben für Hilfe aus einer Notlage.
- Code: Fern/Fernregeln.cs:77 AndereGerettet wird nirgends benutzt. Ferne Expeditionen (Fern/Fernlauf.cs ab Zeile 100) geben keine Punkte für Notlage oder ungeplantes Biwak.

### R10 (B) Hausberge kennt man nicht
- Konzept Zeile 2130 (P82) und 1857 (P205): zuhause kennt man 90 % der Felder bekannter Routen, am neuen Ort erst nach zwölf Monaten.
- Code: nirgends gefunden. daten/umziehen.json "hausberge_bekannt_nach_monaten" liest niemand.

### R20 (B) Erspartes beim Start ohne Alter und Land
- Konzept Zeile 10571 bis 10605 (K230, K231, P158): Erspartes je Beruf, mal 0,65 bis 20 Jahre, 0,8 bis 26, 1 bis 34, 1,2 bis 44, 1,4 bis 54, 1,55 darüber. In billigen Ländern entsprechend weniger.
- Code: Geld/Geldthema.cs:48 und 49 würfelt nur die Spanne aus daten/geld.json "erspartes". Kein Faktor, auch sonst nirgends.
- Eingabe: Büroangestellter, 18 Jahre. Ergebnis: 600 bis 3.200 M. Erwartet: 390 bis 2.080 M, in einem billigen Land noch weniger.

### R21 (B) Baltoro Kangri muss selbst bezahlt werden
- Konzept Zeile 15751 bis 15754 (K263, P230): Geld und Genehmigung sind bei allen 20 Startexpeditionen erledigt, die Ersparnisse bleiben. Nur der Antrag am Baltoro Kangri läuft noch.
- Code: Geld/GeldFahrt.cs:131 gilt nur für "am_berg", "bezahlt" und "erkundung". In daten/expeditionen_zum_start.json steht Baltoro Kangri auf "antrag_laeuft". Der Kommentar über der Funktion nennt das eine Annahme. Sie widerspricht dem Konzept.
- Ergebnis: Die Mitglieder zahlen aus dem Ersparten, wer es nicht hat, fällt heraus. Erwartet: bezahlt.

### R23 (B) Comeback aus der Halbrente (in keinem Paket)
- Konzept Zeile 18214 bis 18224 (K308, P296): aus der Halbrente zurück, wenn Feuer, Anlass und Körper reichen.
- Code: daten/ruhiger_werden.json "comeback" liest niemand. WM6.5 nennt P22, P280, P289 bis P292 und P295, aber nicht P296.

### R25 (B) Yosemite hat die falschen guten Monate
- Konzept Zeile 14003 bis 14046 (K325, P244), ausdrücklich Zeile 14045: im Yosemite klettert man eher im Frühjahr und Herbst. daten/reisezeit.json "von_hand" setzt dafür April, Mai, Juni, September, Oktober.
- Code: daten/wetter.json:4635 ordnet nur "OBJ_EL_CAPITAN" der Zone YOSEMITE_VALLEY zu. In der Karriere heißt der Berg "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN". Karriere/Zeit/Zielregeln.cs:64 bis 68 findet ihn nicht und nimmt CALIFORNIA_SIERRA_NEVADA.
- Eingabe: gute Monate für El Capitan und Half Dome. Ergebnis: Juni, Juli, August. Erwartet: April bis Juni, September, Oktober. Kein einziges Ziel der Karriere liegt in der Zone YOSEMITE_VALLEY.
- spiel/BERICHT_WM_ZEIT.md Zeile 114 sagt, es sei erledigt. Im Spiel stimmt das nicht.

### Kleinere Fehler (C)
- R11 Gescheiterte Seillänge bringt 0 statt etwa ein Viertel (Zeile 316, Fern/Fernregeln.cs:63).
- R12 Bei genau 6 h bzw. 10 h Ausdauer gilt die höhere Schwere (6 statt 4, 7,5 statt 6; Zeile 199 bis 248).
- R13 Tod im Alter, Herzinfarkt und Schlaganfall werden am Geburtstag gewürfelt statt am 1. Januar (Zeile 18157, Leute/Leutethema.cs:29).
- R14 Neue Lebensart gilt schon im laufenden Monat statt ab dem nächsten (Zeile 1764, Geld/GeldHaushalt.cs:182).
- R15 Nach zwölf Monaten Schulden geht es vom Haus mit Kredit gleich in die kleine Wohnung, zwei Stufen statt einer. Das Auto wird auch ohne offene Raten verkauft (Zeile 1944, Geld/GeldHaushalt.cs:288).
- R16 Alpenverein wird im Beitrittsjahr zweimal bezahlt (Zeile 9856, Geld/GeldKredit.cs:111 und Geld/GeldHaushalt.cs:92).
- R17 Ins Zelt darf ziehen, wessen Partner voll arbeitet (Zeile 1750, Geld/GeldHaushalt.cs:118). Die Arbeit des Partners ist noch Platzhalter.
- R18 Antrag bei einer Stiftung geht auch ohne Route durch (Zeile 16253, Geld/GeldStiftung.cs, Pruefe).
- R19 Kameramänner bekommen auf einer Filmreise keine 50 M am Tag (Zeile 1540). Die Einladung dazu kommt erst mit WM4.1.
- R22 Beim Weltstart hat, wer keinen festen Partner hat, einen Freund zu wenig in der Truppe (Zeile 11534, "der Partner zählt mit"; Leute/LeuteBekannte.cs:74 zieht bei allen eins ab). Bei Neuen ab 1964 stimmt es.
- R24 Mit dem eigenen Kind weiterspielen (Zeile 17987, P199) steht in keinem Paket des Codingplans und ist nicht gebaut.

## Schon bekannt, hier nur zur Erinnerung (keine Funde)
- Solange Anfrage 42 offen ist, ruft niemand FuerDieFirma. Beim Spieler endet deshalb jeder Firmenvertrag nach einem Jahr.
- Anfrage 37 offen: nach einer Rettung stellt niemand die Rechnung, das eigene Auto wird beim Reisen nie benutzt.
- Verspätung meldet niemand (WM ZEIT Frage 10, entschieden).
- Anfrage 25 offen: die Kartenliste passt nicht ganz zur Probe (drei Gebietspaare unter 30 km, drei Gebiete nicht zusammenhängend, 8 Ziele in Eldorado und Joshua Tree fehlen in der Liste).
- Große Expeditionen sind heute viel billiger als im Konzept. Belagerung am Everest 1963 mit 12 Leuten: rund 34.800 M statt 127.000 M. Vierergruppe an einem 7.000er: rund 11.500 M statt 13.500 M. Es fehlen die Genehmigung (WM4.2), Hochträger und Sauerstoff (Anfrage 40). Die Fracht ist fest mit 80 kg je Kopf angesetzt. Wenn Thema 5 gebaut wird, sollte jemand diese Beispiele aus Zeile 15557 bis 15600 nachrechnen.

## Vermutung (nicht sicher)
- Halt "Unfall bei Freunden" kommt bei jedem Bekannten, nicht nur bei Freunden (Leute/LeuteGesundheit.cs, Verletze). Ob das falsch ist, hängt am noch fehlenden Thema Beziehungen.
