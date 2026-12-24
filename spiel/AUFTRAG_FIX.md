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
