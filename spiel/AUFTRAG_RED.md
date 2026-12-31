# Auftrag RED: Zwei unabhängige Prüfungen

**Neue Prüfungen laufen ab dem 31.12.2026 nach `spiel/RED_PROTOKOLL_v1.md`.** Das hier bleibt als Verlauf stehen.

Stand 24.12.2026. Freigegeben vom Auftraggeber. Runde 1 prüft S0, S1, S2, S3 und S6.0 bis S6.2. Runde 2 kommt nach S4 und S5.

Zwei Chats prüfen gleichzeitig und getrennt. Keiner liest den Bericht des anderen.

| Teil | Frage | Weg |
|---|---|---|
| RED-C Code | Ist das, was da ist, richtig programmiert? | Vom Code aus, Fehler suchen und auslösen |
| RED-K Konzept | Ist alles umgesetzt, was im Konzept steht, und richtig? | Vom Konzept aus, jede Regel nehmen und im Code suchen. Nie umgekehrt |

## Regeln für beide

- Geprüft wird genau der Stand `b8935ad`, in einer eigenen Kopie (`git worktree add /tmp/red b8935ad`). S4 baut währenddessen am Hauptstand weiter.
- **Nur prüfen, nichts ändern.** Kein Code, keine Daten, kein Konzept. Hochgeladen wird nur der eigene Bericht und die eigene Zeile in `STAND.md`. Behoben wird danach in eigenen Aufträgen.
- Die Berichte `BERICHT_S*.md` und grüne Prüfungen sind kein Beweis. Beides stammt von denen, die gebaut haben. Selbst nachsehen und selbst rechnen.
- Jeder Fund braucht einen Beleg, den man nachmachen kann: die Stelle im Konzept (P-Nummer und Satz) oder die Datei mit Zeile, die Eingabe, was herauskam und was herauskommen müsste. Vermutungen stehen getrennt und heißen so.
- Vor dem Eintragen jeden Fund noch einmal gegen sich selbst prüfen: Steht es an anderer Stelle doch? Ist es schon entschieden (`spiel/AUFTRAG_S1.md` bis `S4.md`, dort Nachträge und Abnahme) oder als Zahl zum Einstellen bekannt (`spiel/EICHEN.md`)? Dann ist es kein Fund.
- Schwere: **A** Spiel stürzt ab, Spielstand kaputt oder Ergebnis klar falsch. **B** Regel fehlt oder rechnet anders. **C** Kleinigkeit. Kein Fund wird erfunden, damit der Bericht voller aussieht.
- Nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: Zwischenstand in den Bericht hochladen und weiterarbeiten. Fertig heißt, die ganze Liste ist durch.
- Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo. Eigene Prüfprogramme liegen außerhalb des Projekts, das Wichtige daraus steht im Bericht. Kein Lauf über 20 Minuten.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.

## RED-C Code

Jede Datei in `spiel/kern/`, `spiel/fenster/` und `spiel/oberflaeche/` einmal ganz lesen und abhaken. Dazu gezielt auslösen:

1. **Grenzen.** Null, eins, negativ, sehr groß, leere Listen, alle tot, einer allein, 100 Leute, Fähigkeit 1 und 10, Jahr 1963 und das letzte Jahr, 29. Februar, Jahreswechsel mitten in der Tour, Südhalbkugel, Polartag.
2. **Speichern und Laden.** Mitten in jeder Lage speichern, laden, weiterrechnen, gegen den ungespeicherten Lauf vergleichen. Muss gleich sein. Dazu alte Spielstände, halb geschriebene und kaputte Dateien.
3. **Gleicher Würfel, gleiches Ergebnis.** Zweimal rechnen, in anderer Reihenfolge der Leute, mit und ohne Nachfragen der Chance. Eine Abfrage darf nichts verändern.
4. **Andere Rechner.** Deutsches und englisches Windows (Komma und Punkt), Umlaute und Leerzeichen im Pfad, fehlende Schreibrechte, langsame Platte. Was sich hier nicht laufen lässt, am Code prüfen und so kennzeichnen.
5. **Zusammenspiel.** Ergebnis einer Bewegung wird zu Energie, Kälte und Verletzung. Geht dabei etwas verloren oder zählt doppelt? Einheiten (Minuten und Stunden, Prozent und Anteil, Grad und Neigung) an jeder Übergabe prüfen.
6. **Zufall gegen Chance.** Für jede Chance, die man abfragen kann, oft würfeln und vergleichen.
7. **Jede Route.** Alle Routen in allen drei Karten von unten bis oben einmal rechnen. Nichts darf abbrechen, hängen oder unendlich dauern.
8. **Tempo und Speicher.** Dateizugriffe während der Rechnung, Zeit und Arbeitsspeicher nach 1, 10 und 30 Jahren, Größe des Spielstands.
9. **Prüfungen, die nichts prüfen.** An mindestens 30 wichtigen Stellen in der Kopie eine Zahl oder ein Vorzeichen verdrehen und nachsehen, ob eine Prüfung rot wird. Bleibt alles grün, ist das ein Fund.

Bericht: `spiel/BERICHT_RED_C.md`.

## RED-K Konzept

**Reihenfolge, die einzuhalten ist:**

1. **Erst nur das Konzept lesen, noch kein Code.** `konzept/Konzept_v455.txt` von vorn bis hinten durchgehen, dazu die Entscheidungen vom 24.12.2026 in `spiel/AUFTRAG_S3.md`. Jede einzelne Regel, jede Tabelle und jede Ausnahme, die im Prototyp gilt, kommt in eine nummerierte Liste mit P-Nummer, Zeile im Konzept und dem Wert, der herauskommen muss. Auch halbe Sätze wie „außer bei“ oder „nur wenn“ zählen als eigene Regel. Was zum Prototyp gehört, steht unter P323 und im Coding-Plan.
2. **Liste hochladen,** bevor die erste Datei im Code geöffnet wird. Übersprungene Kapitel stehen mit Grund dabei.
3. **Dann Regel für Regel im Code suchen.** Nicht nur, ob es das gibt, sondern ob es stimmt: Lage aus dem Konzept nachstellen, rechnen lassen, mit dem Wert aus der Liste vergleichen. Bei Tabellen jede Zeile, dazu die Werte zwischen den Zeilen und an den Rändern.
4. **Wirkt es auch?** Eine Regel, die nur in `daten/` steht oder nie aufgerufen wird, zählt als fehlend.

| Ergebnis je Regel | Bedeutung |
|---|---|
| Stimmt | Nachgerechnet, mit Beleg |
| Falsch | Da, aber anders als im Konzept |
| Halb | Ausnahme, Zeile oder Sonderfall fehlt |
| Fehlt | Gehört zu S0 bis S3 und ist nicht da |
| Kommt noch | Gehört zu einem späteren Paket. Mit Paketnummer |
| **Vergessen** | Gilt im Prototyp, steht aber in keinem Paket des Coding-Plans |
| Widerspruch | Das Konzept sagt an zwei Stellen Verschiedenes. Beide Stellen nennen |

Bericht: `spiel/BERICHT_RED_K.md` mit der Zusammenfassung und allen Funden, die ganze Liste in `spiel/RED_K_LISTE.md`.

## Am Ende

Bericht hochladen, oben die Zahl der Funde je Schwere und die wichtigsten zuerst. Dazu, was nicht geprüft werden konnte. Dann kurz berichten und warten.

## Entscheidungen zu den Funden

- **RED-K 16 und 30, Routennamen (Auftraggeber, 24.12.2026).** Im Prototyp heißen die Routen wie in echt, das ist so gewollt und kein Fehler. Es bleibt dort bei drei Einstellungen. Im ganzen Spiel stellt man für die Karriere ein, ob man echte oder erfundene Namen will (P211). Die erfundenen Namen und die Einstellung kommen erst mit der Karriere.

# Runde 2, S4 und S5 (freigegeben am 24.12.2026)

Es gelten alle Regeln oben, mit diesen Änderungen:

- Geprüft wird der Stand `b38cdf39` (`git worktree add /tmp/red2 b38cdf39`). Daneben arbeiten S6 und S8 weiter, das geht euch nichts an.
- Geprüft werden S4.1 bis S4.8, S5.1, S5.2 und was FIX-1 bis FIX-4 geändert haben. Ordner `kern/Entscheiden`, `Leiten`, `Lager`, `Linien`, `Wert`, `Notfall`, `Teams`, `Szenen`, `Spielstand`, dazu die Änderungen in den alten Ordnern. Nicht geprüft werden die Oberfläche (S6.4 ist noch nicht abgegeben) und die Abenteuer (S8).
- Konzept ist v450. Schon entschieden ist, was in `spiel/AUFTRAG_S4.md`, `AUFTRAG_S4_2.md` und `AUFTRAG_FIX.md` unter Abnahme und Nachtrag steht. Das ist kein Fund.
- Schon bekannt und kein Fund: Gruppen ohne Expedition haben noch keine Medizin (kommt mit FIX-5, eine Einheit je Kopf), Ziehen und Sauerstoff teilen zählen noch nicht wie geholfen (FIX-5), alles in `spiel/EICHEN.md`, Sätze auf Deutsch (S7.3).
- Karten für die Prüfungen liegen in `mountain-master-maps`, geprüft wird an Eiger, Yosemite, Everest und Wadi Rum.

**RED-C, dazu besonders:** Speichern und Laden mitten im Notfall, mit mehreren Teams, in der Expedition und in einer offenen Frage. Gruppen, die sich teilen, verlieren, zusammengehen oder aussterben. Der Letzte im Team stirbt, der Leiter stirbt, der Spieler stirbt. 100 gewürfelte Expeditionen ganz durch. Tourende mit Verletzten, Vermissten und Toten. Kein Lauf hängt, bricht ab oder läuft unendlich. Wieder an mindestens 30 Stellen etwas verdrehen und nachsehen, ob eine Prüfung rot wird. Bericht: `spiel/BERICHT_RED2_C.md`.

**RED-K, dazu besonders:** die 41 offenen Regeln der ersten Runde und alle Zeilen „Kommt noch“ mit S4 oder S5. Alle Regeln, die seit v446 dazukamen oder geändert wurden (P337 bis P343). Ob die Entscheidungen aus den Abnahmen wirklich eingebaut sind. Texte: passt der Satz zur Lage, zum Ort und zur Zahl der Leute, an je 50 ganzen Touren je Karte. Liste in `spiel/RED_K_LISTE.md` weiterführen, Bericht: `spiel/BERICHT_RED2_K.md`.

# Runde 3, World Mode Schritt 1 (freigegeben am 25.12.2026)

Es gelten alle Regeln ganz oben, mit diesen Änderungen:

- Geprüft wird der Stand `6753f0c3` (`git worktree add /tmp/red3 6753f0c3`). Daneben eicht ein anderer Chat die Berge weiter, das geht euch nichts an.
- Geprüft wird `spiel/kern/Karriere/`: `Geruest`, `Anschluss`, `Fern`, `Zeit`, `Leute`, `Geld`, dazu die eigenen Zahlen in `daten/` und Texte `karriere_*`. Nicht geprüft werden die Regeln am Berg, die Seiten und die fünf Themen, die noch Platzhalter sind (Beziehungen, Planung, Expeditionen, Ruhm, Seiten).
- Konzept ist v451. Schon entschieden ist, was in den Berichten `BERICHT_WM_G`, `WM_E`, `WM_ZEIT`, `WM_LEUTE` und `WM_GELD` unter den Fragen steht, denn sie sind alle wie vorgeschlagen angenommen. Kein Fund ist auch, was als offene Zeile in `spiel/WM_ANFRAGEN.md`, in `spiel/EICHEN.md` oder unter FIX-9 in `spiel/AUFTRAG_FIX.md` steht. Die Berichte sagen nur, was entschieden ist. Ob etwas wirklich gebaut ist, prüft ihr selbst.
- Keine Webseiten. Vorhandene Karten reichen, geprüft wird an Eiger, Yosemite und Everest.

**RED3-C, Code.** Jede Datei in den Ordnern oben einmal ganz lesen. Besonders auslösen:

1. **Ganze Welten.** Mindestens zehn Welten mit verschiedener Saat bis 2020, ohne Spieler. Nichts bricht ab, hängt oder wird langsamer. Niemand ist doppelt da, negativ alt, auf zwei Fahrten, tot und unterwegs, mit zwei Berufen oder zwei Wohnungen.
2. **Speichern und Laden** an zufälligen Tagen, auch in der Kindheit, auf der Reise, am Berg, mit offener Frage, während einer Entführung, mit laufendem Kredit und Vertrag. Danach muss alles genau gleich weitergehen.
3. **Geld.** Nichts entsteht oder verschwindet. Über ein Jahr je Person Einnahmen minus Ausgaben gegen das Konto rechnen, für den Spieler und für andere, dazu Tod, Umzug, Kündigung, abgesagte Fahrt, Rückzahlung und Vertragsende mittendrin.
4. **Zusammenspiel.** Wo zwei Themen dasselbe tun, zählt es doppelt oder gar nicht? Reise bezahlt, Verletzung, Lernen, Umzug, Tod, Urlaub, Ausrüstung.
5. **Fragen ändert nichts.** Jede Frage in den Anschlüssen tausendmal stellen, danach läuft die Welt gleich weiter wie ohne.
6. **Besondere Leute und Tage.** Spieler tot, letzter seines Landes, China, Ostblock vor und nach 1989, Kind mit 4 und mit 18, Geburtstag am 29. Februar, Silvester, Südhalbkugel.
7. **Prüfungen, die nichts prüfen.** An mindestens 30 Stellen etwas verdrehen und nachsehen, ob eine Prüfung rot wird.

Bericht: `spiel/BERICHT_RED3_C.md`.

**RED3-K, Konzept.** Erst die Regeln aus dem Konzept sammeln, dann im Code suchen, nie umgekehrt. Es geht um alle P-Nummern der Pakete WM0.1 bis WM0.4, WM1.1 bis WM1.5 und WM5.1 bis WM5.4 im Plan `konzept/Codingplan_World_Mode_v16.md`, dazu alles, worauf diese Stellen verweisen. Jede Tabelle Zeile für Zeile nachrechnen, auch zwischen den Zeilen und an den Rändern. Zeiten beachten: Vieles gilt nur in bestimmten Jahren oder Ländern. Regeln, die ein späteres Thema betreffen, bekommen „Kommt noch“ mit Paketnummer. Steht eine Regel in keinem Paket, heißt sie „Vergessen“, das ist besonders wichtig. Liste in `spiel/RED_K_LISTE_WM.md`, Bericht: `spiel/BERICHT_RED3_K.md`.

## Nachtrag zu RED3-K, nachrechnen (25.12.2026, 20:55 Uhr)

Der Bericht ist geprüft, die Funde R1 bis R24 stimmen, soweit nachgesehen. Es fehlt aber alles, wofür man das Spiel laufen lassen muss. Weiter gilt der Stand `6753f0c3` und nur prüfen, nichts ändern.

1. **Werkzeug.** `apt-get update && apt-get install -y dotnet-sdk-10.0`, danach in der Kopie `dotnet build -c Release spiel/kern.tests`. Karten mit `MM_KARTEN=<Ordner mit mountain-master-maps>`. Geht das nicht, `https://dot.net/v1/dotnet-install.sh` mit `--channel 10.0`.
2. **Nachrechnen.** Alle Regeln, die in der Liste „Stimmt“ heißen und eine Zahl, Formel oder Tabelle haben, in einem eigenen kleinen Programm außerhalb des Projekts gegen den Kern rechnen. Jede Zeile der Tabelle, dazu Werte dazwischen und an den Rändern.
3. **Die 36 nicht oder nur zum Teil geprüften Regeln,** soweit sie zur Karriere gehören. Kapitel 5 bis 7 und die Regeln am Berg bleiben draußen.
4. **Gegen die Vorlagen.** Die Probeprogramme in `verfahren/spiel/`, die der Plan bei den Paketen nennt, laufen lassen und mit dem Kern vergleichen.
5. **Wirkt es auch?** Drei Welten von 1963 bis 1985 laufen lassen und zählen, ob das, was es laut Konzept geben muss, wirklich vorkommt: Umzüge, Kündigungen, Kredite, Verträge mit Förderern und Firmen, Kader, Kinder, Unfälle, Herzinfarkt, Raub und Entführung, Führungen, jede Stiftung. Was nie vorkommt, ist ein Fund.

Neue Funde ab R25 in denselben Bericht, die Liste ergänzen. Oben im Bericht die neue Anzahl.


# Runde 4, World Mode, Beziehungen, Ruhm und Planung (freigegeben am 26.12.2026)

Es gelten alle Regeln ganz oben, mit diesen Änderungen:

- Geprüft wird der Stand `e99533fd` (`git worktree add /tmp/red4 e99533fd`). Daneben arbeiten andere weiter, das geht euch nichts an. Gebaut und gerechnet wird mit .NET 10 (`apt-get update && apt-get install -y dotnet-sdk-10.0`), Karten mit `MM_KARTEN=<Ordner mit mountain-master-maps>`.
- Geprüft wird `spiel/kern/Karriere/`: `Beziehungen`, `Ruhm`, `Planung`, ihre Anschlüsse und Zahlen in `daten/`, ihre Texte, und **wie sie mit Zeit, Leute, Geld und den fernen Touren zusammenspielen**. Nicht geprüft werden die Regeln am Berg, Expeditionen und Seiten.
- Konzept ist v452. Entschieden ist, was in `BERICHT_WM_BEZIEHUNGEN`, `BERICHT_WM_RUHM` und `BERICHT_WM_PLANUNG` unter den Fragen steht. Kein Fund ist, was offen in `spiel/WM_ANFRAGEN.md`, in `spiel/EICHEN.md` oder unter FIX-11 in `spiel/AUFTRAG_FIX.md` steht. Ob etwas wirklich gebaut ist, prüft ihr selbst.
- Dass Seiten fehlen, ist bekannt. Ein Fund ist es aber, wenn der Kern der Seite nicht alles geben kann, was sie laut Konzept zeigen muss, oder wenn eine Frage den Spieler nie erreicht.
- Nur prüfen, nichts ändern. Jeder Fund mit Schwere (A stürzt ab oder zerstört, B Regel falsch oder fehlt, C Kleinigkeit), Stelle, Weg zum Nachstellen und Vorschlag.

**RED4-C, Code.** Jede Datei in den drei Ordnern einmal ganz lesen. Besonders auslösen:

1. **Ganze Welten.** Zehn Welten mit verschiedener Saat bis 2020, ohne Spieler. Nichts bricht ab, hängt oder wird langsamer. Niemand ist mit zweien verheiratet, mit Toten befreundet wie mit Lebenden, sein eigener Mentor, Kind älterer Eltern als möglich, in Rente und auf Tour.
2. **Der Spieler wird gefragt.** Eine Welt mit Spieler, in der jede Frage wirklich gestellt und jede Antwort einmal gewählt wird, auch keine Antwort. Jede Frage, die nie kommt, ist ein Fund.
3. **Speichern und Laden** an zufälligen Tagen, mit offener Frage, Schwangerschaft, laufendem Buch, Trennung, angefangenem Rennen, versprochenem Urlaub, gebrochener Absprache. Danach genau gleich weiter.
4. **Doppelt oder gar nicht.** Ansehen, Ruhm, Vertrauen, Geld aus Büchern, Trauer, Lernen und Kosten einer Fahrt je einmal von Hand nachrechnen und mit der Welt vergleichen.
5. **Fragen ändert nichts.** Jede Frage in den drei Anschlüssen tausendmal stellen, danach läuft die Welt gleich weiter.
6. **Besondere Leute.** Ostblock, China, Frauen 1963, Kind berühmter Eltern, Spieler tot, Spieler aufgehört, weiter mit dem eigenen Kind, der beste Freund stirbt, der Leiter stirbt unterwegs, der Partner ist selbst Kletterer.
7. **Prüfungen, die nichts prüfen.** An mindestens 30 Stellen etwas verdrehen und nachsehen, ob eine Prüfung rot wird.

Bericht: `spiel/BERICHT_RED4_C.md`.

**RED4-K, Konzept.** Erst die Regeln aus dem Konzept sammeln, dann im Code suchen, nie umgekehrt. Es geht um alle P-Nummern der Pakete WM2.1, WM2.2, WM3.1 bis WM3.4, WM4.5, WM5.5, WM5.6 und WM6.1 bis WM6.5 im Plan `konzept/Codingplan_World_Mode_v16.md`, dazu alles, worauf diese Stellen verweisen.

1. Jede Regel mit Zahl, Formel oder Tabelle in einem eigenen kleinen Programm gegen den Kern nachrechnen, jede Zeile, dazwischen und an den Rändern. Lesen allein reicht nicht.
2. Die Vorlagen in `verfahren/spiel/`, die der Auftrag bei den Themen nennt, laufen lassen und vergleichen.
3. Wirkt es auch? Drei Welten von 1963 bis 1985 laufen lassen und zählen, was es laut Konzept geben muss: Rivalen, Entschuldigungen, Mentoren, Tricks und Lügen, die auffliegen, Trennungen, Träume aufgegeben und erfüllt, weitergezogen, besseres Angebot, erkundet, Halbrente, Comeback, Ehrungen, Bücher, Filme, Überschreitungen, erste Frau. Was nie oder viel zu oft vorkommt, ist ein Fund.
4. Regeln für ein späteres Thema bekommen „Kommt noch“ mit Paketnummer. Steht eine Regel in keinem Paket, heißt sie „Vergessen“, das ist besonders wichtig.
5. Bei jeder Regel, die der Spieler merken soll: Sagt der Bericht des Themas wahr, wo er sie merkt?

Liste in `spiel/RED_K_LISTE_WM.md` ergänzen, Bericht: `spiel/BERICHT_RED4_K.md`.

## Einschaltprüfung RED-E (28.12.2026)

Anlass: Expeditionen haben im Spiel nie Funk und nie Wetterbericht. RED-K führt die Funkregeln als "Stimmt" (zum Beispiel K740, nur gelesen).

Frage: Welche Regeln sind programmiert, wirken aber im laufenden Spiel nie?

1. Viele Spiele durchlaufen lassen (Touren, Expeditionen, Abenteuer, Karriere) und messen, welcher Code nie läuft.
2. Alle Schalter und Werte suchen, die gelesen, aber nirgends gesetzt werden.
3. Jede Wahl, die das Konzept dem Spieler gibt: Gibt es sie, und ändert sie etwas?
4. Bericht `spiel/BERICHT_RED_E.md`: je Fund, was der Spieler nicht bekommt, Schwere, Aufwand. Nichts reparieren.
