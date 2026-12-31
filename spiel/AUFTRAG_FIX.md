# Auftrag FIX: Funde der beiden Prüfungen beheben

Stand 24.12.2026. Freigegeben vom Auftraggeber. Die Funde stehen mit Stelle, Eingabe und Soll in `spiel/BERICHT_RED_C.md` (A1 bis C12) und `spiel/BERICHT_RED_K.md` (Nummern 1 bis 30, hier K1 bis K30). Der Betreuer hat sie durchgesehen.

Drei Chats arbeiten gleichzeitig, S4a und S4b bauen daneben weiter.

| Teil | Ordner | Funde |
|---|---|---|
| FIX-1 Bewegen, Gefahren, Schnee | `kern/Bewegung/`, `kern/Gefahren/`, `kern/Welt/` | A1, B1, B3, B6, B7, B9, B11, B12, C1, C2, C3, C4, C9, C10, C11, C12, K2, K7 mit B8, K8, K9, K10, K12, K13, K17, K18, K19, K21, K25 |
| FIX-2 Körper, Lager, Leute | `kern/Koerper/`, `kern/Lager/`, `kern/Kletterer/` | A3 mit K1, B2, B10, K3, K4, K11, K15, K20, K22, K23, K24, K26 |
| FIX-3 Spielstand, Seiten, Oberfläche | `kern/Spielkern.cs`, `kern/Spielstand/`, `kern/Seiten/`, `kern/Daten/`, `kern/Texte.cs`, `oberflaeche/`, `fenster/` | A2, A4 mit K6, B4, B5, C5, C6, C7, C8, K5, K14 |

Kein Fehler oder später: K16 und K30 (Entscheidung in `spiel/AUFTRAG_RED.md`), K27 (das Konzept wird angepasst), K28 (kommt mit dem Nachtragen von Routen, Schritt 4d), K29 (kommt mit S4.6 und der Everest-Karte).

## Regeln

- Zuerst `CLAUDE.md`, `STAND.md`, diesen Auftrag, die eigenen Funde in beiden Berichten und die genannten Stellen im Konzept lesen.
- Geprüft wurde der Stand `b8935ad`. Erst nachsehen, ob der Fund am neuen Stand noch da ist.
- **Zuerst eine Prüfung schreiben, die wegen des Fehlers rot ist, dann beheben.** Fehlt eine ganze Regel, kommt die Lage aus dem Konzept als feste Prüfung dazu.
- Die im RED-C-Bericht unter Punkt 9 mit „nein“ markierten Stellen bekommen eine Prüfung, die sie bemerkt. Jeder in seinen Ordnern.
- Die Ursache beheben, nicht nur den einen Fall. Danach nachsehen, ob derselbe Fehler anderswo auch vorkommt.
- Stellt sich ein Fund als falsch heraus, nicht umbauen, sondern im Bericht begründen.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.
- Nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher. Keine Unteragenten, keine GitHub Actions, kein Test über 20 Minuten. Nur die eigenen Prüfungen, höchstens ein Gesamtlauf am Ende.
- Fremde Ordner nur lesen. Gemeinsame Dateien nur mit kleinen Einfügungen ändern. Nach jedem Fund `git pull --rebase`, bauen, eigene Prüfungen, hochladen. S4a benutzt `Unterwegs`, `Koerper` und `Lagerbuch`. Namen und Aufrufe dort nicht ändern, nur ergänzen.
- Tempo und Spielstand wie immer: keine Datei während der Rechnung, alte Stände lassen sich weiter laden.

## Zahlen, die im Konzept fehlen (Startwerte, in den Daten markieren)

| Fund | Startwert |
|---|---|
| K13 | Eisschrauben halten in weichem Eis nur 0,6-mal so oft, wie Haken in brüchigem Fels. Blankeis, wo sonst Firn liegt, kostet 1 Punkt |
| K20 | Essen und Gas reichen mit Überleben 5 um 10 %, mit 8 um 20 % länger, mit 2 gar nicht länger |

## Hinweise zu einzelnen Funden

- **K2, allein mit Seil.** Wer allein geht, sichert sich selbst, braucht dafür Seil und Felssicherung (P140) und darf auch mit Haken klettern (P126). Nennt das Konzept keine zusätzliche Zeit, gilt sie wie zu zweit, und beide Arbeiten macht einer allein. „Allein ohne Seil“ bleibt ohne Sicherung.
- **K3, Anpassung.** Am Ausgangspunkt angepasst wie nach einem normalen Anmarsch (P323, P64). Der Ausgangspunkt der Tour wird mitgegeben.
- **K4, Hochträger.** Eigenes Stück Arbeit. Sie werden Leute wie alle anderen, nach den vier Stufen in `daten/hochtraeger.json` gewürfelt (P163, P165), mit Tragen, Fixseilen und Trupp nach ihren Werten, nie zum Gipfel. Ihre Ausrüstung kommt auf die Packliste (P140). Was sie wollen und wer sie führt, kommt aus S4a.
- **K7 und B8.** Lawine, Eisschlag und Wechte zerstören auch Lager und Fixseile ohne Leute. Gerechnet wird nur für Hänge mit Lager oder Fixseil, nicht für die ganze Karte. FIX-1 löst aus, `Lagerbuch.Zerstoere` gibt es schon.
- **K5, zwei Modi.** Vor der Tour wählt man, ob der Tod endgültig ist (P22). Mit endgültigem Tod speichert das Spiel nach jeder Entscheidung, jedem Tag und beim Beenden von selbst, freies Laden gibt es nicht. Im anderen Modus darf man jederzeit speichern und laden. Es bleibt bei einem Spielstand im Prototyp. S4a und S5.1 rufen das Speichern nach einer Entscheidung auf, dafür eine Stelle bereitlegen.
- **K14.** Seil, Tempo und Frei kommen auf die Seite mit Route und Stil (P126). Jede Seite wieder an Bildschirmfotos prüfen, auf Englisch und Deutsch.

## Bericht

`spiel/BERICHT_FIX1.md`, `BERICHT_FIX2.md`, `BERICHT_FIX3.md`: je Fund behoben oder nicht, wie, und welche Prüfung ihn jetzt bemerkt. Dazu die eigene Zeile in `STAND.md`. Nach FIX-1 die 1.000 Touren aus S3a noch einmal rechnen und mit vorher vergleichen. Danach warten.

## Abnahme

FIX-2 und FIX-3 sind am 24.12.2026 angenommen. Der leichte Schlaf (K23) wirkt ab dem Notfall (S4.4). Das Gepäck mit Zustand, Kaufjahr und letztem Einsatztag kommt mit S4a in den Spielstand. FIX-1 ist am 24.12.2026 angenommen, die acht Annahmen im Bericht gelten als Startwerte.

## FIX-4 Prüfungen für unbemerkte Fehler (24.12.2026)

RED-C hat 60 Stellen im Code absichtlich verdreht, 27 davon bemerkte keine Prüfung. Die Liste mit Stelle und Verdrehung steht in `spiel/BERICHT_RED_C.md`, Punkt 9, alle Zeilen mit **nein**. Das Spiel rechnet dort richtig, soweit bekannt, es würde nur niemand merken, wenn später jemand etwas kaputtmacht.

- Je Zeile eine Prüfung, die gegen das Konzept rechnet und nicht gegen den heutigen Code. Stimmt der Code dabei nicht mit dem Konzept überein, ist das ein Fund, dann den Code berichtigen und im Bericht nennen.
- Jede neue Prüfung einmal beweisen: Stelle verdrehen, Prüfung wird rot, Stelle zurücksetzen, Prüfung wird grün. Die Zeilennummern haben sich durch FIX-1 bis FIX-3 verschoben. Was seither schon geprüft wird, nur nachweisen.
- Dazu aus den Vermutungen im Bericht: Fehlt in einem neuen Spielstand ein ganzer Teil, etwa Welt oder Lager, gibt es eine klare Meldung. Alte Stände laden weiter wie bisher.
- Nur `spiel/kern.tests/` und wo nötig die betroffene Stelle im Kern. Nicht anfassen: `kern/Entscheiden/`, `kern/Leiten/` (S4a), `kern/Seiten/` (S6).
- Rote Prüfungen zu Zahlen von Yosemite gehören zu Schritt 4d, die Pflichtliste mit `expedition` zu S4a. Beide nicht anfassen.
- Jede Prüfung kurz, nur die eigenen laufen lassen, ein Gesamtlauf am Ende. Bericht `spiel/BERICHT_FIX4.md`, Zeile in `STAND.md`.
- **Sand (entschieden 24.12.2026).** Der Boden „Sand“ kommt als zehnter Eintrag hinten an die Liste (`FORMAT.md`, `verfahren/bau.py`, Kern). Im Kern kostet er 6 Energie je Stunde und dauert 1,5-mal so lang wie ein guter Weg, wie Bruchharsch. Dazu eine Prüfung, und Karten ohne Sand müssen unverändert laden. Dafür darf `kern/Bewegung/` geändert werden.

# FIX-W Wetter in kalten und stürmischen Gegenden (freigegeben am 24.12.2026)

Gefunden bei S8.1 (`spiel/EICHEN.md`, U1, U2, U4). Der Fehler liegt in der Wetterrechnung und ihren Daten, nicht in den Karten: `daten/wetter.json`, `werkzeug/wetterwerte.py`, `verfahren/spiel/wetter.py`, `spiel/kern/Welt/Wetter.cs`.

1. **Temperatur an den Polen und auf Inlandeis.** Gerechnet wird aus der Luft in 5.500 m und 6,5 Grad je 1.000 m. Über Eis stimmt das nicht, dort liegt die kälteste Luft am Boden. Nordpol März und April sind im Spiel plus 4,5 Grad statt rund minus 25, Südpol im November und Dezember minus 15 statt minus 28 bis 38, Grönlands Mitte tagsüber plus 1. Monatswerte am Boden aus Messdaten (Stationen Südpol, Wostok, Summit, Alert und ähnliche oder NOAA) für alle Zonen mit Inlandeis, Meereis oder arktischem Winter. Übergang zur üblichen Rechnung an Bergen, die darüber hinausragen (Vinson, Denali, Gunnbjørn).
2. **Stürme.** In Patagonien (Inlandeis, Fitz Roy, Paine, Darwin) ist an 12 bis 19 % der Tage Sturm. In echt sind es dort viel mehr, mit kurzen Fenstern dazwischen. Sturmhäufigkeit, Länge der guten und schlechten Phasen und Wind für alle bekannt stürmischen Gegenden an Messdaten und Expeditionsberichten prüfen: Patagonien, Neuseeland, Schottland, Alaska, Aleuten, Südgeorgien, Antarktische Halbinsel, Mount Washington, K2 und Karakorum (E2), Eiger (B4).
3. **Alle 184 Zonen** einmal gegen Messwerte halten: Temperatur im wärmsten und kältesten Monat auf einer bekannten Höhe, Sturmtage, Niederschlagstage. Tabelle in den Bericht, größte Abweichungen zuerst, falsche Werte berichtigen.
4. **Danach nachrechnen,** nicht an anderen Zahlen drehen: je 1.000 Touren Eiger, The Nose, Westflanke wie in `BERICHT_S4c.md`, 30 Expeditionen Everest wie in `BERICHT_S4e.md`, 50 Durchläufe je Abenteuer, je 200 Touren an Fitz Roy und Cerro Torre. Vorher und nachher nebeneinander.
5. Vorlage in Python und Rechnung im Spiel bleiben gleich, die Probe zeigt das.

Quellen je Zone in die Datei. Nur frei nutzbare Messdaten. Bericht `spiel/BERICHT_FIX_W.md`.

# FIX-5, Funde aus RED-K Runde 2 (freigegeben am 24.12.2026)

Alle Funde in `spiel/BERICHT_RED2_K.md` sind angenommen, dort stehen Stelle, Beispiel und Sollwert. Zwei gehören in den World Mode und werden hier nicht gebaut: C13 (weit entfernte Teams finden Tote, WM-E) und C28 (Können anderer als Spanne, WM2.2). Drei Chats gleichzeitig, jeder nur in seinen Ordnern. Funde aus RED-C kommen danach als eigener Nachtrag.

| Teil | Chat | Funde | Ordner |
|---|---|---|---|
| FIX-5a Am Berg | S4c | B1, B2, B3, B4, B6 (auf Touren), B7, B8, C6 bis C12, C14 | `kern/Entscheiden`, `kern/Notfall`, `kern/Bewegung`, `kern/Koerper` |
| FIX-5b Team und Expedition | S4e | B5, B6 (in der Expedition), C15 bis C27 | `kern/Leiten`, `kern/Lager` |
| FIX-5c Rekorde und Szenen | S4d | A1, A2, C1 bis C5 | `kern/Wert`, `kern/Szenen`, `spiel/texte/berg.en.json`, `daten/namen_am_berg.json` |

Dazu, schon früher entschieden:

- **FIX-5a:** Auf Touren ohne Expedition hat jede Gruppe eine Einheit Medizin je Kopf dabei. Ziehen und Sauerstoff teilen zählen in der Beziehung wie geholfen (P130).
- **FIX-5b, Rollen (P171, P120):** Kletterchef, Seilchef, Materialchef, Verbindung, Stellvertreter und Arzt vergeben, wechseln, nachrücken lassen. Das Gewicht der passenden Rolle in der Abstimmung braucht `BergtourEntscheiden.cs` Zeile 249, das ist ein kleiner Anschluss.
- **FIX-5c, Erstbesteigungen:** Seit heute gibt es `daten/erstbesteigungen.json` (frei Ende 1962 und Jahr je Ziel) und `daten/bergwerte.json` (Berühmtheit je Ziel, 4.118 Ziele). Beide werden jetzt die Grundlage in `kern/Wert`, statt aus Kennung und Routenjahr zu raten. Eine Route ohne Jahr macht einen freien Gipfel nicht bestiegen. Prüfung: Anfang 1963 sind Lhotse Shar, Lhotse Middle, Cholatse und Taboche frei, Everest, Lhotse und Ama Dablam nicht.
- **FIX-5c, Expedition erzählen:** Was der eigene Kletterer nicht erlebt, steht höchstens als Nachricht da, und nur, wenn sie ihn erreicht hat (Funk, Erzählung, Sicht), mit eigenem Satz in der dritten Person.

Zu jedem Fund der Schwere A und B eine Prüfung, die ohne die Korrektur rot ist. Danach vergleichen: je 1.000 Touren Eiger, The Nose, Westflanke, 30 Expeditionen Everest. Der Agent für das Wetter (FIX-W) ändert gleichzeitig die Wetterwerte, deshalb vorher und nachher auf demselben Stand rechnen. Je Fund eine Zeile im Bericht: behoben, wo, womit geprüft. Bericht `spiel/BERICHT_FIX5a.md`, `5b`, `5c`.

# FIX-6, Fehler im Code aus RED-C Runde 2 (S4c, freigegeben am 24.12.2026, 22:55 Uhr)

RED-C läuft noch. Seine sicheren Funde stehen in `spiel/BERICHT_RED2_C.md` und werden laufend ergänzt. Er prüft den festen Stand `b38cdf39`, manches ist also inzwischen behoben. Der Betreuer hat die ersten fünf im neuesten Code nachgesehen.

| Fund | Heute im Code | Zu tun |
|---|---|---|
| 1 Hilfe für ein anderes Team beendet die eigene Tour | Sieht behoben aus (S6.4, `Szenenfolge.Hilft`) | Mit einer Prüfung beweisen, auch mit Speichern mittendrin |
| 2 Ausweg „Weniger Lager“, danach falscher Gipfel | **Offen.** `ExpeditionMorgen.cs`, `Entscheide`: Das Lager wird entfernt, die Strecke dazwischen aber nicht neu eingeteilt | Etappen neu einteilen. Gipfel zählt nur auf dem Gipfel |
| 3 Spielstand lädt nach Hilfe nicht mehr | Sieht behoben aus (`BergtourNotfall.cs`, Führer wird gelöscht) | Mit einer Prüfung beweisen |
| 4 Tod beim Bauen des Nachtlagers ohne Eintrag | **Offen.** `BergtourGehen.cs`, `Ruhe`: Nach dem Bauen wird nicht nachgesehen, ob noch alle leben | Tod melden und wie jeden anderen behandeln |
| 5 Sauerstoff vermehrt sich | **Offen.** `ExpeditionTag.cs`, abgesagter Gipfelgang: Die Flaschen kommen ins Lager zurück und bleiben zugleich voll am Körper | Nur einmal zählen, angebrochene bleiben angebrochen |

**Spuren aus seinen Läufen, noch nicht einzeln geklärt.** Nachstellen und beheben, wenn es am neuesten Stand noch vorkommt:

- **Absturz in der Expedition** (leerer Verweis), 15 Mal in 45 Expeditionen mit zufälligen Teams und Entscheidungen.
- **Absturz in den Szenen,** „Die Tour hat keine Frage mehr“ (`Szenenfolge.Waehle`), bei Szenen mit Speichern und Laden mittendrin, an der Westflanke zu zweit.
- **Leute leben noch oben, aber die Expedition ist zu Ende,** oft beim Ende „Fertig“, „Zeit reicht nicht“ und „Zeit vorbei“, am Everest und am Guggi. Entweder kommen sie erst noch herunter oder sie gelten als vermisst, vergessen wird keiner.
- **Der Leiter ist nicht mehr da,** obwohl er lebt und heimgegangen ist. Dann muss jemand anderes leiten.
- **Mehrere Teams rechnen nach dem Laden minimal anders** (Eiger 2010, zwei Teams, Überspringen).

**Dazu aus den Fragen von FIX-5a:** Sauerstoff abgeben als Möglichkeit im Notfall, neben der Last, mit deutschem und englischem Text. Ein fester Partner zum Start gilt sofort als fester Seilpartner.

**Regeln.** Zu jedem Fund eine Prüfung, die ohne die Korrektur rot ist. Zum Suchen einen eigenen Lauf mit zufälligen Teams, Entscheidungen und Speicherpunkten schreiben, 200 Expeditionen und 200 Touren in Szenen ohne Absturz sind das Ziel. Ordner: `kern/Entscheiden`, `kern/Notfall`, `kern/Leiten`, `kern/Teams`. In `kern/Szenen` arbeiten S4d und S6, dort nur die einzelne Stelle ändern und vorher frisch holen. Nach jedem Fund hochladen und neu holen, dabei in `BERICHT_RED2_C.md` nachsehen, ob Neues dazugekommen ist, und es gleich mit beheben. Bericht `spiel/BERICHT_FIX6.md`, je Fund eine Zeile.

**Nachtrag zu FIX-6 (23:15 Uhr), aus FIX-5b:**

- `TeamsMiteinanderTests.Gespeichert_und_geladen_geht_es_genauso_weiter` ist rot, weil mit den neuen Werten in den Beispielen niemand mehr an ein gemeinsames Seil geht. Ein Beispiel suchen, in dem das vorkommt.
- Andere Teams mit Lagern (`LegeExpeditionAn` in `kern/Teams`) kennen Rivalen, Zuschauer und den Block im Kopf noch nicht. So anschließen wie die Expedition des Spielers.

# FIX-7, Reste aus RED-C und dem Wetter (S4c, freigegeben am 25.12.2026, 12:00 Uhr)

1. **Zwölf fehlende Prüfungen.** Liste „Noch unbemerkt“ in `spiel/BERICHT_RED2_C.md`. Je Stelle eine Prüfung, die rot wird, wenn man die Stelle so verdreht, wie es dort steht. Beweisen, danach die Verdrehung zurücknehmen. Bemerkt sie inzwischen schon eine Prüfung, reicht das als Eintrag.
2. **Zwei Vermutungen ansehen.** `BeginneRueckmarsch` fragt nicht, ob noch jemand oben ist. Beim Überspringen antwortet das Spiel auf Fragen anderer Teams immer mit Ja, es soll dieselbe Abwägung nehmen wie andere Leiter. Die übrigen sechs im Bericht nur lesen und kurz beantworten.
3. **Bhutan.** Für Bhutan steht nicht fest, woher Hochträger kommen, eine Expedition mit Hochträgern bricht dort ab (`Kletterer/Hochtraeger.cs`, Liste `Herkunft`). Besten Vorschlag einbauen und als Frage vorlegen.
4. **Monsun (W2).** In Nepal gibt es im Juli an 63 statt 96 % der Tage Niederschlag. Mehr Tage mit Niederschlag, dafür weniger je Tag, die Menge im Monat bleibt.
5. **Kurze Schauer (B5).** Im Sommer dauert ein Teil des Regens nur zwei bis drei Stunden statt acht. Zahl der Regentage und Menge bleiben.
6. **Harter Firn.** `Bewegung/Verhaeltnisse.cs` rechnet die Schneegrenze noch mit der alten Temperatur, auf die neue umstellen.

Bei 4 bis 6 je 1.000 Touren Eiger-Nordwand, Westflanke und The Nose vorher und nachher auf demselben Stand. S4e ändert gleichzeitig `kern/Leiten`, `kern/Koerper` und den Wind in Tälern, dort nichts anfassen außer für die Prüfungen aus Punkt 1. Bericht `spiel/BERICHT_FIX7.md`.

# FIX-8, letzte Reste vor dem Eichen (S4c, freigegeben am 25.12.2026, 15:10 Uhr)

1. **Eingraben bei gutem Wetter.** Bei 14 Grad und klarem Himmel sagt jemand mittags am El Capitan „I'm not going on in this. Let's dig in.“ Nachstellen, Ursache beheben (Entscheidung oder nur der Satz), und alle Sätze der Entscheidungen durchsehen, ob Wetter, Boden und Tageszeit dazu passen.
2. **Linien vorschlagen.** „Let … suggest“ braucht auf großen Karten bis zu einer Sekunde, erlaubt sind 0,2. Dieselben Vorschläge wie vorher, nur schneller. Zwei Prüfungen sind deshalb rot (`BergansichtTests`, `SeitenTests`).
3. **Monsun in Bhutan** wie in Nepal (Frage 4 aus FIX-7).
4. **Rollen im Spielstand.** `SpielstaendeTests.Tour_und_Karriere…`: Nach dem Laden stehen die Rollen im Spielstand, vorher nicht. Nachsehen, ob S6 es schon behoben hat, sonst beheben.
5. **Ein Gesamtlauf** auf dem neuesten Stand. Was rot ist, wird behoben oder im Bericht mit Ursache genannt. Prüfungen, die nur wegen der neuen Karten rot sind, macht der Betreuer gerade (`TeamTests.Die_genannten_Routen`, `Packliste_fuer_echte_Wege`, `RouteUndGezeichnet`, `Eine_Gegend_vom_Blatt`).

S4b arbeitet gleichzeitig an den Seiten für die Abenteuer (`kern/Seiten`, `spiel/oberflaeche`, `kern/Abenteuer`). Bericht `spiel/BERICHT_FIX8.md`.

# FIX-8, Nachtrag (S4c, freigegeben am 25.12.2026, 16:10 Uhr)

1. **Dauer im Bericht und Uhrzeit am Morgen.** `ganze-karten --nur fontainebleau`, `peak_district`, `pfaelzer`: Für einen 5 m hohen Block stehen 11 Tage 21 Stunden im Bericht, oben sind sie am 13. Mai um 4 Uhr früh. Auf allen Karten kommen 12 bis 15 Tage ab dem 1. Mai heraus. Nachsehen, ob nur die Probe so lange unten wartet (`WarteUnten`, `Warten`) und ob danach die Uhr auf Mitternacht statt auf die Zeit zum Aufbrechen steht (spätestens 7 Uhr, P-Regel Aufbruch). Die Dauer im Bericht soll die Tour zählen, Warten und Erkunden unten getrennt nennen.

# FIX-9, Welt und Berg verbinden (26.12.2026, freigegeben, S4e)

EICHEN-C und FIX-10 sind fertig. Zeilen in `spiel/WM_ANFRAGEN.md`. Daneben bauen drei Chats in `Karriere/Beziehungen`, `Ruhm` und `Planung`, deren Ordner bleiben tabu. Wo Welt und Berg zusammenkommen, darf in `Karriere/Zeit`, `Leute`, `Geld` und `Fern` geändert werden. **Die Zahlen am Berg bleiben, wie sie nach EICHEN-C sind,** geeicht wird erst wieder mit EICHEN-D.

1. **Geschichte dieser Welt (3, 12, 18).** Auf der Karte des Spielers gelten in der Karriere die Routen, Namen und Rekorde dieser Welt, nicht die der echten Geschichte. Bei einer einzelnen Tour bleibt alles, wie es ist. Gilt auch nach dem Laden.
2. **Lernen auf Expeditionen (17).** Wer eine Expedition mit dem Spieler macht, lernt dabei dasselbe wie auf einer fernen. Das gilt auch für den Spieler selbst (Frage 8 in `spiel/BERICHT_FIX10.md`).
3. **Ferne Touren (24).** Eine laufende Fahrt abbrechen können, Lawinen holen auch fern Seile und Lager, und viele neue Berge in einer Woche rechnen schneller (heute rund 2 Sekunden bei 300 Fahrten, Ziel 0,5).
4. **Saison der anderen Teams.** `Teamregeln.Saison` nimmt die von Hand gesetzten Monate aus `daten/reisezeit.json` (`von_hand`) ebenfalls.
5. **Form am Berg (26).** Wer lange nichts getan hat, ist auch am Berg schwächer.
6. **Körper bei fernen Touren (27).** Ferne Touren beginnen mit dem Körper aus der Welt, mit Verletzungen, Eingeübtem und Schlaganfall. Danach fällt das Nachtragen weg.
7. **Was man von einer Bergseite sieht und welche Ausrüstung eine Route braucht (43),** aus der Karte statt geschätzt.
8. **Tragtiere (P349, Konzept v452).** Je Basislager in `daten/anmarsch.json` eintragen, welches Tier es gibt (Yak, Maultier, Pferd, Kamel oder keins), nie über Gletscher. Mieten beim Planen des Anmarschs, je Tier ein Träger dazu, Last, Kosten, Umweg bei kaputter Brücke, Verletzte tragen, auch auf dem Rückmarsch. Der Leiter schlägt selbst welche vor, wo sie passen. Bild und Name auf der Packseite. Auf Abenteuern den Kaufpreis der Kamele und das Geld zurück am Ende, sobald die Karriere läuft. Bei einer einzelnen Tour kostet nichts.
9. **Große Projekte (Frage 1 in `spiel/BERICHT_EICHEN.md`).** Hat jemand eine Route als Ziel oder Lebenstraum vorgemerkt, gilt sie auch auf der Tour als großes Projekt, auch bei fernen Touren. Sonst geht fast niemand an die Eiger-Nordwand.
10. **Festsitzen ohne Funk.** Auf Bergen mit Bergrettung hat ab 1998 jede Gruppe ein Telefon dabei. Vorher ruft man von jeder bewirtschafteten Hütte (Frage 1 in `spiel/BERICHT_EICHEN_C.md`, angenommen).

**Fertig heißt:** je Punkt eine Prüfung und ein Satz, wo der Spieler es merkt. Einzelne Touren rechnen bis auf Punkt 5, 9 und 10 genau wie vorher. Nah und fern gehen weiter gleich aus. Speichern und Laden mitten in einer Expedition ändert nichts. Bericht `spiel/BERICHT_FIX9.md`.

# FIX-10, Funde aus RED 3 und herrenlose Anfragen (25.12.2026, freigegeben)

Beide Prüfer haben abgegeben. Lesen: `spiel/WM_GERUEST.md`, `spiel/BERICHT_RED3_C.md`, `spiel/BERICHT_RED3_K.md`, die genannten Zeilen in `spiel/WM_ANFRAGEN.md`. Konzept v452, nur die Stellen der Funde.

**Grenzen.** Gebaut wird in `spiel/kern/Karriere/` (alle Ordner außer `Leute/Kindheit`), eigene Daten und Prüfungen. Die Regeln am Berg gehören EICHEN-B, die Kindheit und die Seiten WM-KIND. Jeden Fund zuerst nachstellen, dann beheben, dann eine Prüfung, die ohne die Behebung rot ist.

1. **Schwer.** A1 (altes Blatt, Laden und Nachfragen ändern die Welt) und A2 (am Rückkehrtag gleich wieder los). Danach 20 Welten mit häufigem Speichern, Laden und Nachfragen, keine einzige Abweichung.
2. **Aus RED3-C:** B1 bis B6, C1 bis C3 und die beiden Vermutungen (prüfen und beheben, wenn sie stimmen).
3. **Aus RED3-K:** R2 (Wohnen und Essen wirken auf Erholung und Verfassung), R3 (bei der Arbeit lernen und Form halten), R6 bis R12, R13 bis R22, R25. B6 und R7 sind dasselbe.
   - **R25, gute Monate:** Die Ziele im Yosemite liegen in der falschen Wetterzone. Prüfen, dass El Capitan und Half Dome in der Karriere April bis Juni, September und Oktober haben. Dasselbe für alle Zonen unter `von_hand` in `daten/reisezeit.json`: Jede muss mindestens ein Ziel der Karriere haben.
   - **R13:** Es bleibt beim Geburtstag, das ist so entschieden (P343). Nichts ändern.
   - R1 macht WM-KIND. R4, R5, R23 und R24 stehen in späteren Paketen.
4. **Herrenlose Anfragen:** 25, 30, 35, 36 (Teil im Kern) und 37.
5. **Die zehn Stellen, die keine Prüfung merkt** (`BERICHT_RED3_C.md`), bekommen je eine Prüfung, dazu die zwei, die nur zufällig auffielen.
6. **Expeditionen ab 4.850 m** für Berge ohne Hütten auch in Planung und Geld statt 6.500 m (Frage 3 in `spiel/BERICHT_EICHEN.md`), damit Denali, Logan und Vinson mit Lagern geplant werden.

**Fertig heißt:** je Fund eine Zeile im Bericht `spiel/BERICHT_FIX10.md` (nachgestellt, behoben, Prüfung), Anfragen auf erledigt, drei Welten bis 1985 neu gezählt wie in RED3-K, `WeltTests` grün und nicht langsamer. Höchstens ein Gesamtlauf ganz am Ende.


# FIX-11, Funde aus RED 4 und offene Anfragen (31.12.2026, freigegeben, der World Mode geht weiter)

Keine neuen Zahlen (Auftraggeber, 31.12.2026): Fehlt ein Wert, mit dem nächstliegenden vorhandenen weiterbauen und in `spiel/ZAHLEN_OFFEN.md` eintragen (wo, was im Spiel damit passiert, Vorschlag). Bei F6 nur messen und die Zahlen in den Bericht, wenn die Toten der Welt steigen. Zeile 57 (Anlässe vom Berg) mit S4e abstimmen, der arbeitet an `kern/Leiten` und den Seiten der Expedition.

1. Den Ruf „guter Leiter“ zählen nur Touren, auf denen mindestens zwei andere dabei waren (`spiel/BERICHT_WM_BEZIEHUNGEN.md`, Frage 14).
2. `daten/kennenlernen.json`: Ab Ruhm 300 weiß der Partner alles schon, wie im Konzept.
3. Im Urlaub zu zweit hilft es Geselligen extra gegen Trauer (Frage 10).
4. **Tempo.** Die Prüfung über 50 Jahre dauerte 66 statt höchstens 20 Minuten. Die Hochsommerwoche braucht 1,3 statt 0,4 Sekunden, fast alles davon ferne Touren. Zuerst neu messen, wenn der Nachtrag zu FIX-9 fertig ist.
5. Anfrage 51 (wer schreibt, trainiert nicht).


Dazu aus den Anfragen, ebenfalls FIX-11: 54 (freie Tage im Basislager), 57 (einzelne Anlässe vom Berg, nach EICHEN-D), 65 (dort bleiben ohne Rückreise), 67 Punkt 1 (ohne Seil, frei und auf Zeit bei fernen Touren). 66 gehört zu Expeditionen, 70 und 71 macht S4e gerade.

**Funde aus RED4-K** (`spiel/BERICHT_RED4_K.md`, alle 23 Vorschläge angenommen, mit diesen Zusätzen):

- Zuerst F1 bis F3 (Weiterspielen nach Tod oder Aufhören). Das sind dieselben Stellen wie F1 bis F4 in `spiel/BERICHT_RED4_C.md`, einmal beheben.
- F6 (Touren schwerer als das eigene Können): Vor und nach der Änderung die Toten der Welt messen, sonst sterben zu viele.
- F12 (Verhandeln, P234) gehört zum Thema Expeditionen und wird dort gebaut, nicht hier.
- F21 (Altersrekorde) gehört in die Chronik und wird gebaut, nicht gestrichen.
- Dazu die Vermutung aus dem Bericht nachsehen, warum so viele Tote als verschwunden gelten (bis zu 175 von 424, das Konzept nennt rund 5 %).

**Funde aus RED4-C** (`spiel/BERICHT_RED4_C.md`, alle 19 Vorschläge angenommen):

- F1 bis F4 zusammen mit F1 bis F3 aus RED4-K (Weiterspielen mit einer neuen Figur).
- F5 bis F15, F17 und F18 wie vorgeschlagen. F16 ist schon behoben. Der Nebenfund (Absturz beim Anrufen) ist auch schon behoben (Anfrage 72).
- F19, die Prüfungen: Zu jeder Antwort auf eine Frage und zu jeder Geldbuchung in Beziehungen, Ruhm und Planung eine Prüfung, die die Wirkung nachsieht. Danach die 32 unbemerkten verdrehten Stellen noch einmal einbauen, mindestens 28 müssen auffallen.


# FIX-12, Regeln am Berg einschalten (31.12.2026, freigegeben, Chat S4c)

Funde aus `spiel/BERICHT_RED_E.md`. Alles ist gebaut, aber niemand ruft es auf. Anschließen, nicht neu bauen.

1. E1 Festsitzen ganz oben im Zelt (P61). Vorher und nachher Gipfel und Tote an Everest, Annapurna und Eiger-Nordwand messen. Verschieben sie sich deutlich, die Zahlen in den Bericht und nach `spiel/ZAHLEN_OFFEN.md`, nicht an anderen Werten drehen.
2. E2 zurückgestellter Schreck oder Schock kommt später wirklich.
3. E4 im Vorbeigehen lernen (P221).
4. E5 einem anderen Last abnehmen, mit Knopf auf der Tour.
5. Die unsicheren Stellen klären und anschließen, wo das Konzept es verlangt: `Fixseile.Beschaedige` und `BessereAus`, `Leiterregeln.ZweitesZiel`, `Linienplaner.DurchDieWand`, `Umplanen.Aenderungen`, `Lagerbuch.LegeAb` und `BaueAb`, `Sauerstoff.LeereWeg`, die Schalter `BohrhakenAmStand` und `MitHochtraegern`. Was überflüssig ist, begründen. `DarfAuch` wartet auf die Karriere.
6. Der Testspieler (`ganze`) lernt die Seiten Route und Linie, damit lange Expeditionen zu Ende laufen. Danach die zwei Nebenfunde (Name der Route und Leute nach dem Laden) nachstellen und beheben.
7. In `spiel/RED_K_LISTE.md` K164, K335 und K873 berichtigen, wenn sie im ganzen Spiel laufen.

`kern/Leiten` und die Seiten der Expedition gehören S4e, `Linienplaner` und die 3D-Ansicht S6. Muss dort etwas hinein, eine Zeile ans Ende von `spiel/BRUECKE.md`. Nachweis je Punkt: Er läuft in einem ganzen Spiel über die Knöpfe. Bericht `spiel/BERICHT_FIX12.md`.

**Dazu aus der Merkliste (31.12.2026), Punkte 21, 30 und 38:**

8. **Punkt 30, Rekord für die Wand ohne Seil.** `Tourwertung.WandHoehe` zählt nur das Stück in der Wand, und die schwerste Stelle muss darin liegen. El Capitan über die East Ledges darf nicht zählen, Freerider schon. Alle anderen Preise für Wände genauso prüfen.
9. **Punkt 21, Angst vor Free Solo.** Die Warnung rechnet genauso wie die Stelle. Unterschiede kommen nur aus dem Einschätzungsvermögen. Nachstellen mit Fels 10, Nerven 8.
10. **Punkt 38, kleine Fehler.** Fuß oder Hand rutscht ab, mit und ohne Seil gleich oft. Mit Seil kostet es Zeit und Kraft. Ohne Seil muss er sich halten, nach Abstand zum eigenen Können, Gangart, Erschöpfung, Nässe, und Einüben hilft. Vorbild ist die Regel für den ausbrechenden Griff (`HaeltNicht`). Hält er sich, kommt ein Schreck als Ereignis, sonst der Absturz mit genannter Ursache. Nah und fern gleich. Die Häufigkeit ist eine neue Zahl: abschaltbar einbauen, ausgeschaltet lassen, und im Bericht zwei bis drei Vorschläge mit der Tabelle Freerider aus dem Konzept (P71) vorher und nachher. Entschieden wird danach.
11. **Ursache jedes Todes.** Bei jedem Absturz weiß das Spiel, was passiert ist (Griff, Haken, Seil, Sicherung, keine Sicherung) und gibt es weiter. Anzeigen macht S4e. Dazu klären, warum allein am Seil gestürzt und gestorben wird (Punkt 36, Einzelheiten dort).

