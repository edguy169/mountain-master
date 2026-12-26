# Auftrag S3: Klettern und Körper

Stand 24.12.2026. Grundlage sind der Coding-Plan (`konzept/Codingplan_Prototyp_v10.md`) und das Konzept (`konzept/Konzept_v455.txt`, per Suche nach der P-Nummer). Bei Widerspruch gilt `konzept/`.

S3 läuft in zwei Chats gleichzeitig. Welcher Teil dran ist, steht im Prompt.

| Teil | Pakete | Ordner |
|---|---|---|
| S3a Bewegen und Gefahren | S3.1, S3.2, S3.5 | `spiel/kern/Bewegung/`, `spiel/kern/Gefahren/`, Tests `spiel/kern.tests/Bewegung/`, `spiel/kern.tests/Gefahren/` |
| S3b Körper und Lager | S3.3, S3.4, S3.6 | `spiel/kern/Koerper/`, `spiel/kern/Lager/`, Tests `spiel/kern.tests/Koerper/`, `spiel/kern.tests/Lager/` |

## Regeln für beide Chats

- Zuerst `CLAUDE.md`, `REGELN.md`, `STAND.md` lesen, dann diesen Auftrag, den Coding-Plan mit den Abschnitten „Tests und Abnahme“ und „Tempo und Speicher von Anfang an“, `spiel/BERICHT_S1.md`, `spiel/BERICHT_S2.md` und den vorhandenen Code in `spiel/kern/`.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.
- Gemacht werden nur die eigenen Pakete. Darin nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: dann Zwischenstand in den Bericht und weiterarbeiten.
- Paket für Paket: bauen, prüfen, hochladen, nächstes Paket.
- Keine Regeln und keine Zahlen erfinden. Zu jedem Paket erst die Stellen im Konzept lesen, auch die, auf die dort verwiesen wird. Ist etwas nicht geregelt, kommt es als Frage mit Vorschlag in den Bericht, und es geht mit einer markierten Annahme weiter.
- Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo. Kein Test über 20 Minuten. Nur die eigenen Proben laufen lassen, höchstens ein Gesamtlauf am Ende.
- Die Python-Vorlagen in `verfahren/spiel/` bleiben unverändert. Weichen sie vom Konzept ab, gilt das Konzept, und es kommt in den Bericht.
- Kein Text für den Spieler im Code, alles über `spiel/texte/en.json` und `de.json`. Texte beginnen mit `bewegung.`, `gefahr.`, `koerper.` oder `lager.`.
- Fremde Ordner nur lesen. Gemeinsame Dateien (`Spielkern.cs`, `Program.cs` der Tests, `texte/*.json`, `daten_pflicht.json`) nur mit kleinen Einfügungen ändern. Vor jedem Hochladen `git pull --rebase`, danach bauen und die eigenen Tests laufen lassen. Bei einem Konflikt beide Seiten erhalten.

## Was die beiden Teile voneinander brauchen

Beide legen ihren Teil davon als Allererstes an und laden ihn hoch, noch ohne Rechnung dahinter. So kann der andere damit arbeiten.

| Wer | Was | Inhalt |
|---|---|---|
| S3b | `Koerper` je Kletterer | Energie, Verfassung, Hunger, Durst, Kälte, Höhe und Anpassung, Krankheit, Verletzungen. Dazu eine Abfrage, wie viel schlechter jemand gerade bei einer Fähigkeit ist und wie viel langsamer |
| S3a | `Stueck`, das Ergebnis einer Bewegung | Stunden, Höhe von und bis, Art (gehen, spuren, klettern, sichern, abseilen, warten), Last, Zahl der Fehlversuche, Sturz mit Höhe. S3b macht daraus Energie, Kälte und Verletzung |

Schnee, Lawinenstufe je Hang, weich oder hart und Spuren sind fertig (S1.5, `Welt.Schnee`, `Welt.Spuren`, siehe `spiel/BERICHT_S1.md`). Es fehlt nur fester Schnee: Je Höhenstufe und Monat gibt es eine Schneegrenze, darüber gilt der Boden als harter Firn. Das baut S3a mit S3.1 als markierte Annahme.

Gerechnet wird für jeden am Berg gleich, ob Spieler oder nicht. Entscheiden, ob jemand weitergeht oder umkehrt, kommt erst in S4. S3 liefert dafür nur Ergebnisse: was passiert, wenn jemand etwas tut, und wie hoch die Chance darauf ist. Beides muss abfragbar sein, die Chance auch ohne zu würfeln.

## S3a Bewegen und Gefahren

| Nr. | Paket | Konzept | Vorlage | Fertig heißt |
|---|---|---|---|---|
| S3.1 | Gehen und Klettern | P44, P58, P71, P96, „Klettern mit Haken“ | `entscheiden.py`, `etappen_probe.py` | Aus den Feldern einer Linie werden Stellen und Etappen. Gehzeit, Spuren, Chance an einer Stelle, Abklettern, Haken, Lasten. Müdigkeit und Verletzung wirken über `Koerper` |
| S3.2 | Seil und Sicherung | P99, P124, P125, P309 | `nicht_allein.py` | Sichern, gehaltener Sturz und Sturz ohne Seil, Fixseile, Abseilen, Seilschaften einteilen, wer allein losdarf |
| S3.5 | Gefahren | P101 bis P104, P114 | `entscheiden.py` | Lawine, Serac, Steinschlag, Spalte, Wechte, altes Seil. Was wirklich dort ist und was jemand davon sieht. Die Gefahr je Feld kommt aus der Karte. Schritt 4c eicht die Lawinen gerade neu, die Werte also nie fest eintragen |

**Realistisch oder nicht.** Rechne am Ende von S3.1 und S3.5 je 1.000 Touren ohne Umkehren und vergleiche mit den Zeiten und Beispielen im Konzept: The Nose 1975 zu zweit, Eiger-Nordwand 1966 zu zweit, Eiger-Westflanke. In den Bericht kommen Stunden, Fehlversuche, Stürze und Tote. Nichts an den Zahlen drehen, Abweichungen nur melden.

## S3b Körper und Lager

| Nr. | Paket | Konzept | Vorlage | Fertig heißt |
|---|---|---|---|---|
| S3.3 | Körper | P63, P64, P65, „Energie, Schlaf und Höhe“ | `akklimatisieren_probe.py` | Energie, Schlaf, Erholung, Hunger, Durst, Kälte und Erfrierung, Höhe und Anpassung, Höhenkrankheit, Sauerstoff aus der Flasche |
| S3.4 | Verletzt und versorgt | P121, P322, P326 | `daten/versorgen_am_berg.json` | Verletzungen aus Sturz und Treffern, was man damit noch kann, Versorgen mit und ohne Material, Höhenmedizin nach Jahr, wann jemand stirbt |
| S3.6 | Lager und Vorräte | P66, P69, P98, P140, P182 | `packliste.py`, `planen_probe.py` | Zelt, Biwak, Hängematte, Lager bauen und im Sturm verlieren, was wo liegt, Planer für Vorräte und Packliste |

**Realistisch oder nicht.** Rechne am Ende von S3.3 die Tabelle im Konzept nach, wie viele den Everest mit und ohne Flasche vom Südsattel schaffen (Ausdauer und Höhe 5 bis 10), ohne die Karte. Weicht etwas mehr als 10 Punkte ab, kommt es in den Bericht.

## Feste Szenarien

Ab S3 bekommt jede Regel mindestens eine feste Lage mit festen Leuten, z. B. Sturm auf 8.300 m mit einem Verletzten. Geprüft wird, ob herauskommt, was im Konzept steht, nicht der Zufall.

## Tempo, bei jedem Paket

Dateien nur beim Start und beim Betreten einer Gegend lesen, geschrieben wird nur beim Speichern. Nachschlagen statt in Schleifen suchen. Jede Probe schreibt ihre Zeit mit, und ein Zähler prüft, dass während der Rechnung keine Datei gelesen oder geschrieben wird. Dazu messen: ein Tag am Eiger für 2, 20 und 100 Leute. Die Zeit darf nur mit der Zahl der Leute wachsen. Im Spielstand steht je Kletterer nur der aktuelle Stand. Rot wird sofort umgebaut.

Fallen Zahlen auf, die nicht realistisch sind, kommen sie in `spiel/EICHEN.md`. Eingestellt wird später.

## Bericht

`spiel/BERICHT_S3a.md` und `spiel/BERICHT_S3b.md`: je Paket fertig oder nicht, was geprüft wurde, Zeiten, Abweichungen von der Vorlage, Annahmen, Fragen mit Vorschlag. Dazu in `STAND.md` die eigene Zeile pflegen. Danach auf die nächste Freigabe warten.

## Abnahme (24.12.2026)

S3a und S3b sind geprüft und angenommen, 190 Prüfungen und alle 13 Proben in Ordnung. Zu den Fragen in den Berichten gilt:

| Frage | Entscheidung | Grund |
|---|---|---|
| S3a 1 | Im Seil übernachten ja, der Fortschritt bleibt | Steht im Konzept (Schlafplätze in der Wand). Kommt mit S4 |
| S3a 2, 3, 6, 7 | Wie vorgeschlagen | Kleine Lücken |
| S3a 5 | Harter Firn wird in der Sonne erst Bruchharsch, dann weich | Steht im Konzept (Tagesgang) |
| S3b 1 | Das Glück der Tour ändert auch, wie schnell man sich anpasst. Den Rest beim Eichen | Steht im Konzept (P64) |
| S3b 2, 4, 5, 6 | Wie vorgeschlagen | Kleine Lücken |
| S3b 3 | Angst, Trauer und Schreck (P54, P129) kommen zu S4.1 | Gehört zu den Entscheidungen am Berg |
| S3a 8 | Wer über einem klettert, tritt Steine los. In brüchigem Fels doppelt so viel Steinschlag, solange jemand darüber ist | Auftraggeber, 24.12.2026 |
| S3b 7 | Schneehöhle klappt mit Überleben 2 zu 60 %, mit 5 zu 85 %, ab 8 immer | Auftraggeber, 24.12.2026 |
| S3a 4 und S3b 8 | Entschieden, siehe Nachtrag unten | Auftraggeber, 24.12.2026 |

## Nachtrag S3a (S3.7), 24.12.2026

1. **Steckende Haken werden ausgerechnet (P337).** Nichts wird von Hand in die Karte geschrieben.
   - **Wer lässt etwas zurück.** Nur wer selbst Haken setzt, und nur dort, wo noch nichts steckt. Was schon steckt, wird eingehängt, daneben schlägt oder bohrt niemand etwas. Wer selbst schlägt, setzt rund alle 2 m einen und verliert davon je 100 m 5 Stück (Material von 1963), 3 (ab 1970) oder 2 (ab 1980), also 10, 6 oder 4 % (P139). Je 100 m sind höchstens 50 Plätze belegt.
   - **Bohrhaken** setzt nur die erste Seilschaft an glatten Stellen, sie bleiben stecken. Alle danach nutzen sie.
   - **Wo.** Reihenfolge auf der Route: glatte Stellen, Standplätze, schwerste Stellen, dann der Rest. Nur Strecken, die mit Haken geklettert werden, dazu die Standplätze dort. Fester Wurf je Ort, damit nach dem Laden dasselbe steckt.
   - **Wie viele Seilschaften waren schon da.** Vom Jahr der Erstbegehung bis zum gewählten Jahr, geschätzt aus Andrang der Region, Bekanntheit (`wichtig`) und Schwierigkeit. Die Zahlen sind eine markierte Annahme in `daten/`, vergleichen an The Nose (1958 bis 1975) und Eiger-Nordwand (1938 bis 1966). Nennt eine Quelle echte Zahlen zu einer Route, gelten die.
   - **Alter.** Haken altern wie die Felssicherung im Konzept (28 Jahre). Bis 28 Jahre gut, man hängt sie ein. Von 28 bis 56 Jahren angeschlagen. Wer Haken dabeihat, schlägt dort selbst einen neuen, dafür gelten Zeit und Verlust wie an einer leeren Stelle. Wer keine dabeihat, nutzt den alten, er hält 0,6-mal so oft. Über 56 Jahre zählt er nicht mehr, die Stelle ist leer.
   - **Bohrhaken altern genauso.** Auf beliebten Routen werden sie nach 28 Jahren von selbst ersetzt, der neue zählt mit seinem Jahr (P124). Auf den anderen bleibt der alte, bis eine Seilschaft mit Bohrzeug ihn ersetzt.
   - **Karriere.** Jede echte Tour im Spiel zählt nach derselben Regel mit, auch auf neuen Linien. Im Spielstand steht je Route nur, wie viele Haken seit Spielbeginn in welchem Jahrzehnt dazukamen, keine Liste einzelner Haken.
   - Danach The Nose 1975 noch einmal rechnen. Das Konzept nennt 5,5 Tage ohne und 4,5 Tage mit vielen steckenden Haken.
2. **Steine von oben.** In brüchigem Fels doppelt so viel Steinschlag, solange jemand darüber klettert.
3. **Bruchharsch.** Harter Firn wird in der Sonne erst Bruchharsch, dann weich (Konzept, Tagesgang).
4. **Randkluft** wie eine Stelle mit wenigen Spalten. **Wechsel der Sicherung** kostet 5 Minuten.
5. Im Seil übernachten kommt erst mit S4.

## Nachtrag S3b (S3.8), 24.12.2026

1. **Durchnässt (P338).** Nach zwei Stunden Regen im Freien, dazu wie bisher in Hängematte und Portaledge ohne Sturmzelt. Trocken wird man nach Stunden, zwischen den Werten wird gerade gerechnet, unter 2 und über 8 gelten 2 und 8:

   | Wo | Überleben 2 | 5 | 8 |
   |---|---|---|---|
   | Sonne, kein Frost | 5 | 4 | 3 |
   | Hütte oder Tal | 7,5 | 6 | 4,5 |
   | Zelt oder Schneehöhle | 15 | 12 | 9 |
   | Draußen bei Frost oder Regen | gar nicht | gar nicht | gar nicht |

2. **Schneehöhle.** Mit Überleben 2 klappt sie zu 60 %, mit 5 zu 85 %, ab 8 immer. Misslingt sie, ist die Zeit trotzdem weg.
3. **Anpassung.** Das Glück der Tour ändert auch, wie schnell man sich anpasst (P64). Danach die Tabelle der Höhenkrankheit neu vergleichen, Rest in `spiel/EICHEN.md`.
4. Angst, Trauer und Schreck (P54, P129) kommen erst mit S4.1.

Für beide Nachträge gelten die Regeln von oben: eigene Prüfungen, feste Lagen, Tempo, Bericht ergänzen, hochladen, dann warten.

S3.8 ist am 24.12.2026 geprüft und angenommen (195 Prüfungen, alle Proben in Ordnung). Frage 9 (Trocknen ohne Sonne wie im Zelt) gilt wie vorgeschlagen.

S3.7 ist am 24.12.2026 geprüft und angenommen (204 Prüfungen, alle Proben in Ordnung). Frage 9, Haken bleiben auch beim Sichern stecken, ja, baut S4a ein. Frage 10, The Nose 1975 so lassen, starke Teams brauchten schon 1963 nur dreieinhalb Tage. Frage 11, der eigene Vorsteiger zählt nicht.
