# Bericht RED3 K: Konzept gegen Code (World Mode)

Stand geprüft: Commit 6753f0c3, Konzept v451. Regelliste: spiel/RED_K_LISTE_WM.md (331 Regeln).

**ZWISCHENSTAND.** Noch offen sind Welt 1963, Welt im Takt (ferne Touren), alle Karten, Nachwuchs, Partner und Bekannte.

## Anzahl bisher

A: 1 · B: 9 · C: 8

## Das Wichtigste zuerst

1. **A** Wer in der Kindheit die Schule bis zum Abitur wählt, bekommt am 1. Januar 1963 einen ausgewürfelten Beruf und kann dabei das Abitur verlieren.
2. **B** Essen und Wohnen haben keine Wirkung.
3. **B** Bei der Arbeit lernt niemand etwas.
4. **B** Wochenendtouren und der feste Partner im Wochenplan fehlen und stehen in keinem Paket.
5. **B** Die Regeln für Bergsteiger im Ostblock fehlen und stehen in keinem Paket.
6. **B** In großer Höhe mit Sauerstoff gibt es bis 8.000 m zu viele Punkte.

## Was nicht geprüft werden konnte

- Es wurde nichts ausgeführt, weil hier das passende Werkzeug zum Bauen (.NET 10) fehlt. Alle Funde sind aus dem Code gelesen.
- Bergregeln, Seiten und die fünf Platzhalterthemen (laut Auftrag).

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

## Schon bekannt, hier nur zur Erinnerung (keine Funde)
- Solange Anfrage 42 offen ist, ruft niemand FuerDieFirma. Beim Spieler endet deshalb jeder Firmenvertrag nach einem Jahr.
- Anfrage 37 offen: nach einer Rettung stellt niemand die Rechnung, das eigene Auto wird beim Reisen nie benutzt.
- Verspätung meldet niemand (WM ZEIT Frage 10, entschieden).

## Vermutung (nicht sicher)
- Halt "Unfall bei Freunden" kommt bei jedem Bekannten, nicht nur bei Freunden (Leute/LeuteGesundheit.cs, Verletze). Ob das falsch ist, hängt am noch fehlenden Thema Beziehungen.
