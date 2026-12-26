# Auftrag S4: Entscheiden und Leiten, dazu S5.2 Texte

Stand 24.12.2026. Grundlage sind der Coding-Plan (`konzept/Codingplan_Prototyp_v11.md`) und das Konzept (`konzept/Konzept_v455.txt`, per Suche nach der P-Nummer). Bei Widerspruch gilt `konzept/`, außer bei den Entscheidungen vom 24.12.2026 in `spiel/AUFTRAG_S3.md` (Haken, Nässe, Schneehöhle), die kommen erst mit der nächsten Version hinein.

Drei Chats laufen gleichzeitig. Welcher Teil dran ist, steht im Prompt.

| Teil | Pakete | Ordner |
|---|---|---|
| S4a Entscheiden und Leiten | S4.1, S4.2 | `spiel/kern/Entscheiden/`, `spiel/kern/Leiten/`, dazu Nachtrag in `spiel/kern/Bewegung/`, Tests in den gleichnamigen Ordnern unter `spiel/kern.tests/` |
| S4b Linien und Wert der Tour | S4.3, S4.5 | `spiel/kern/Linien/`, `spiel/kern/Wert/`, Tests in den gleichnamigen Ordnern unter `spiel/kern.tests/` |
| S5T Texte am Berg | S5.2 | `spiel/texte/berg.en.json`, `daten/ereignisliste.json`, Prüfung in `spiel/kern.tests/Texte/` |

S4.4 (Notfall) und S4.6 (Andere Teams) sind noch nicht freigegeben. Sie kommen, wenn S4a fertig ist.

## Regeln für alle drei Chats

- Zuerst `CLAUDE.md`, `REGELN.md`, `STAND.md` lesen, dann diesen Auftrag, den Coding-Plan mit den Abschnitten „Tests und Abnahme“ und „Tempo und Speicher von Anfang an“, `spiel/BERICHT_S1.md`, `BERICHT_S2.md`, `BERICHT_S3a.md`, `BERICHT_S3b.md` und den vorhandenen Code in `spiel/kern/`.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.
- Gemacht werden nur die eigenen Pakete. Darin nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: dann Zwischenstand in den Bericht und weiterarbeiten.
- Paket für Paket: bauen, prüfen, hochladen, nächstes Paket.
- Keine Regeln und keine Zahlen erfinden. Zu jedem Paket erst die Stellen im Konzept lesen, auch die, auf die dort verwiesen wird. Steht die Antwort dort, ist es keine Frage. Ist etwas wirklich nicht geregelt, kommt es als Frage mit Vorschlag in den Bericht, und es geht mit einer markierten Annahme weiter.
- Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo. Kein Test über 20 Minuten. Nur die eigenen Proben laufen lassen, höchstens ein Gesamtlauf am Ende.
- Die Python-Vorlagen in `verfahren/spiel/` bleiben unverändert. Weichen sie vom Konzept ab, gilt das Konzept, und es kommt in den Bericht.
- Kein Text für den Spieler im Code. Texte beginnen mit `entscheiden.`, `leiten.`, `linie.` oder `wert.`, die Ereignisse am Berg mit `berg.`.
- Fremde Ordner nur lesen. Gemeinsame Dateien (`Spielkern.cs`, `Program.cs` der Tests, `texte/en.json`, `de.json`, `daten_pflicht.json`) nur mit kleinen Einfügungen ändern. Vor jedem Hochladen `git pull --rebase`, danach bauen und die eigenen Tests laufen lassen. Bei einem Konflikt beide Seiten erhalten.
- Tempo wie in S3: Dateien nur beim Start und beim Betreten einer Gegend lesen, geschrieben wird nur beim Speichern. Nachschlagen statt in Schleifen suchen. Ein Zähler prüft, dass während der Rechnung keine Datei gelesen oder geschrieben wird. Die Zeit darf nur mit der Zahl der Leute wachsen. Im Spielstand steht nur der aktuelle Stand. Rot wird sofort umgebaut.
- Unrealistische Zahlen kommen in `spiel/EICHEN.md`. Gedreht wird später.

## Was die Teile voneinander brauchen

Beides als Allererstes anlegen und hochladen, noch ohne Rechnung dahinter.

| Wer | Was | Inhalt |
|---|---|---|
| S4a | `Tourverlauf` | Was auf einer Tour passiert ist, je Stück: wer, wann, welche Felder, frei oder mit Haken, Flasche, Fixseile und Hochträger benutzt, Bohrhaken gesetzt, höchster Punkt, Gipfel, Verletzte und Tote. S4.5 rechnet daraus den Wert |
| S4a | `Bergereignis` | Eine feste Liste der Ereignisse mit Kennung (`berg.` und Name), wer beteiligt ist und welche Werte im Text stehen. S5T schreibt die Texte dazu und meldet, was fehlt |
| S4b | `Linie` | Eine Kette von Feldern mit unbekannten und ergänzten Stücken, egal ob bekannte Route, gezeichnet oder selbst gefunden. S4a lässt darauf klettern |

## S4a Entscheiden und Leiten

| Nr. | Paket | Konzept | Vorlage | Fertig heißt |
|---|---|---|---|---|
| S4.1 | Entscheiden am Berg | P170, P177, P334, P54, P129, P150, P126, „Verfassung“ | `entscheiden.py`, `entscheiden_probe.py` | Was gerade möglich ist, wie gefährlich es jeder findet, wie viel er in Kauf nimmt, was er will, wie die Gruppe sich einigt, wer mitmacht, Umkehr und Umkehrzeit. Dazu Verfassung, Schreck, Schock, Panik und Trauer. Das gewürfelte Team richtet sich danach nach der ganzen Route statt nur nach der schwersten Stelle (P334), die Übergangsregel aus S2.6 fällt weg |
| S4.2 | Leiten | P67, P68, P175 bis P181, P225 | `leiten.py`, `gruppe_probe.py`, `umplanen_probe.py` | Plan des Leiters, Gruppen, Seilschaften einteilen, Lagerkette und Tage der Expedition, wie sich eine Gruppe ohne Chef auf einen Plan einigt, umplanen |

**Zuerst, noch vor S4.1, zwei Reste aus S3:**

1. **Haken beim Sichern.** Auch wo man frei klettert und zum Sichern Haken schlägt, bleibt etwas stecken, nach denselben Zahlen (10, 6 und 4 % der selbst geschlagenen, P139). Plätze gibt es dort nur so viele, wie eine Seilschaft beim Sichern braucht. Was schon steckt, wird eingehängt. Danach stecken in der Eiger-Nordwand 1966 Haken, vorher keine.
2. **Im Seil übernachten.** Wer in einer langen Stelle mit Haken nicht fertig wird, darf dort im Seil, in der Hängematte oder im Portaledge schlafen (P98, Schlafplatz in der Wand). Der Fortschritt bleibt.

**Der Spieler.** Sein Kletterer entscheidet nichts selbst, das Spiel sagt ihm nur dieselbe Einschätzung. Ausnahmen stehen im Konzept (Panik, Weigern der anderen).

**Realistisch oder nicht.** Danach noch einmal je 1.000 Touren wie in S3a, jetzt mit Umkehren: The Nose 1963 und 1975, Eiger-Nordwand 1966, Eiger-Westflanke 1966, jeweils mit passendem und mit zu schwachem Team. In den Bericht kommen Stunden, Umkehrer, Stürze und Tote. Zu schwache Teams sollen meistens umkehren und nicht sterben.

## S4b Linien und Wert der Tour

| Nr. | Paket | Konzept | Vorlage | Fertig heißt |
|---|---|---|---|---|
| S4.3 | Neue Linien | P136, P333, P168, P179 | `route_waehlen_probe.py`, `karte.py` | Aus einem gezogenen Strich eine Kette von Feldern machen, Lücken mit dem füllen, was der Kletterer weiß, und markieren. Die schwersten und gefährlichsten Stellen zeigen, je Stelle bis zu zwei Umwege mit Meinung. Zwei oder drei eigene Linien vorschlagen. Erkunden. Alle Kletterer benutzen dieselbe Suche mit ihrem eigenen Wissen |
| S4.5 | Wert der Tour | P127, P316 bis P318, P189, P191 | `ueberschreitung.py`, `ansehen_probe.py`, `ruhm_probe.py` | Aus dem `Tourverlauf` Stufe, Art der Expedition, frei oder mit Haken, Rekorde, Überschreitung, Ansehen und Ruhm für den Bericht am Ende |

- **Tempo bei der Suche.** Linien suchen darf auf der Eiger-Karte höchstens eine Sekunde dauern, ein Umweg höchstens 0,2 Sekunden.
- **Wie gut ist die Suche.** An El Capitan und an der Eiger-Nordwand ohne die echten Routen suchen lassen und vergleichen, wie viele echte sie findet (Konzept „Blindprobe“). Nur berichten, nichts drehen.
- Die Karte des Eigers wird gerade neu gebaut (Schritt 4c). Nichts fest auf Feldnummern bauen.

## S5T Texte am Berg

| Nr. | Paket | Konzept | Fertig heißt |
|---|---|---|---|
| S5.2 | Texte | P303, P325, P39, P258, A49, A13, dazu alle Regeln, die am Berg etwas auslösen | Jedes Ereignis am Berg im Prototyp hat englische Texte, dazu ist es in `daten/ereignisliste.json` eingetragen |

- **Nur der Prototyp.** Anmarsch, Klettern, Lager, Wetter, Gefahren, Verletzung, Krankheit, Entscheidungen, Streit, Notfall, Rettung, Tod, Gipfel, Abstieg. Kein Alltag, kein Beruf, keine Familie.
- **Zuerst die Liste, dann die Texte.** Erst alle Ereignisse am Berg aus dem Konzept sammeln und eintragen, dann schreiben.
- **Genug Abwechslung.** Je häufiges Ereignis mindestens acht Fassungen, je seltenes drei. Sie passen zum Gelände (die 20 Bausteine), zum Wetter, zur Tageszeit und zum Charakter dessen, der spricht. Kurze Sätze, wie Bergsteiger reden, keine Werbesprache, keine Gedankenstriche. Nichts verraten, was der Kletterer nicht wissen kann. Keine Zahlen aus der Rechnung im Text.
- **Nur eigene Sätze.** Nichts aus Büchern oder Berichten übernehmen.
- **Technik.** Eigene Datei `spiel/texte/berg.en.json`, `Texte.cs` liest sie beim Start mit. Platzhalter für Namen, Orte, Zeiten. Eine Prüfung findet fehlende Texte, unbekannte Platzhalter und doppelte Sätze. Deutsch kommt erst mit S7.3, bis dahin zeigt das deutsche Spiel hier den englischen Satz.
- Die Kennungen kommen aus `Bergereignis` von S4a. Fehlt dort etwas, in den Bericht und mit eigener Kennung weiterarbeiten.

## Bericht

`spiel/BERICHT_S4a.md`, `spiel/BERICHT_S4b.md` und `spiel/BERICHT_S5T.md`: je Paket fertig oder nicht, was geprüft wurde, Zeiten, Abweichungen von der Vorlage, Annahmen, Fragen mit Vorschlag. Dazu in `STAND.md` die eigene Zeile pflegen. Danach auf die nächste Freigabe warten.

## Abnahme (24.12.2026)

**S4a** angenommen (376 Prüfungen in Ordnung, eine misst nur die Ladezeit und war unter Last rot). Zu den Fragen in `BERICHT_S4a.md`: 2 und 3 so lassen. 1 und 4 wie vorgeschlagen, vom Auftraggeber entschieden (P341, P342). Frage 1 ist eingeschaltet, Frage 4 baut S4e.

**S5T** angenommen, beide Fragen wie vorgeschlagen. **S4b** angenommen (256 Prüfungen in Ordnung). Zu den Fragen in `BERICHT_S4b.md`:

| Frage | Entscheidung |
|---|---|
| 1 Rekorde nach 1962 | Im Prototyp so lassen. Die drei Jahre (erste allein, im Winter, frei) kommen nur für die bekanntesten Routen, als eigene kleine Recherche nach den Blöcken M1 bis M27 |
| 2 Direttissima am Eiger | An der neuen Eiger-Karte aus 4c noch einmal messen. Erst wenn es dann nicht passt, 12 % |
| 3, 4 | So lassen |
| 5 Suche trifft echte Routen nicht genau | An den neuen Karten noch einmal messen, danach Risse, Rinnen und Grate etwas bevorzugen (L4) |

## Nachtrag S4b (S4.5b), 24.12.2026: Länge zählt mit, Routen dürfen in der Wand enden (P340)

Vom Auftraggeber entschieden, Regeln stehen im Konzept v449 (P340). Ordner `spiel/kern/Wert/` und `spiel/kern/Linien/`.

1. **Länge.** Wert = Berg mal Stufe mal Länge mal Rekorde mal Rang. Länge = Höhenmeter vom Einstieg bis zum Ende, geteilt durch 500, höchstens 1. Die 500 steht in `daten/tourwert.json`. Der erste Mensch auf einem Gipfel bekommt immer den vollen Wert. Gilt für Ansehen und Ruhm, große Preise bleiben unverändert. Bei Überschreitungen zählt die Länge nur für den ersten Gipfel des Zugs, danach gilt 1.
2. **Ende in der Wand.** Eine eigene Linie darf in der Wand enden, wenn das vor dem Losgehen so geplant ist und man dort abseilen kann. Sie zählt am Ende als neue Route ohne Gipfel. Umkehren ist ein Versuch, es zählt der höchste Punkt (P190).
3. **Verlängern.** Endet auch die Verlängerung in der Wand, zählen nur die neuen Meter. Geht sie bis oben, ist es eine eigene neue Route mit vollem Wert.
4. **Eine Route steckt in einer längeren.** Es zählt nur die lange. Das rechnet `WandZuEnde` schon so, dafür eine feste Lage.
5. **Linien malen und vorschlagen.** Die gemalte Linie darf in der Wand enden. Die Suche schlägt solche Linien vor, wenn dem Kletterer die ganze Wand zu schwer ist oder die Zeit nur für einen Tag reicht. Der Kletterer sagt dazu, dass es keinen Gipfel gibt und dass man abseilt.
6. **Karte mit solchen Routen** zum Prüfen: `mountain-master-maps/massiv_128_wadi_rum` (Goldfinger, Inferno, Towering Inferno). Beispielwerte aus dem Konzept: 16, 42 und 116 als neue Route, Eiger-Nordwand bleibt 630. Die Stufe kann durch die Gefahr anders ausfallen, dann im Bericht nennen und nichts hinbiegen.
7. Beispielwerte in vorhandenen Prüfungen anpassen, wo die Länge sie ändert, und jede Änderung im Bericht nennen.

Eigene Prüfungen je Regel, Bericht `spiel/BERICHT_S4b.md` ergänzen, `STAND.md` pflegen, hochladen.

Abgenommen am 24.12.2026 (390 Prüfungen ohne Fehler). Die drei Fragen gelten wie vorgeschlagen: 1 die Zahlen im Konzept sind geändert (26, 67, 186), 2 wer verlängert, bekommt mindestens die Wiederholung der kurzen Route, 3 der große Preis für den schwersten Grad gilt nur für Routen bis oben.

## Zweiter Nachtrag S4b (S4.5c), 24.12.2026: Anschluss an die Touren

`kern/Entscheiden/` darf dafür geändert werden, S4a ist fertig. S4c, S4d, S4e und S5a arbeiten daneben, deshalb kleine Änderungen und sofort hochladen.

1. Fragen 2 und 3 einbauen.
2. `Tourverlauf.Ziellinie` beim Losgehen setzen, die Linie ins `Linienbuch`. Umplanen am Berg ändert sie nicht.
3. Am Ende einer Route in der Wand abseilen, bis alle unten sind, auch bei echten kurzen Routen (Goldfinger, Central Pillar of Frenzy). Eine ganze Tour zu zweit am Goldfinger muss durchlaufen.
4. Andere Kletterer bekommen kurze Routen als Vorschlag, S4d ruft das nur auf.
5. **Höhen in feinen Karten.** Das Spiel liest das Gelände immer aus der dritten Stufe, in der Fränkischen Schweiz sind das 16 m je Punkt. Es soll die gröbste Stufe nehmen, die 20 m oder feiner ist, bei Klettergärten die feinste.
