# RED World Mode, Prüfer 4 (Gleichheit): ZWISCHENSTAND

Noch nicht fertig. Die Seite in einfachen Worten kommt zum Schluss.

## Funde bisher

### 4.1 (A) Wer Schulden hat, isst trotzdem „normal“ und kommt nicht heraus (nur die eigene Figur)
- Art 1 und 9. Konzept § „Wenn das Geld ausgeht“: Solange man Schulden offen hat, lebt man sparsam.
- Nachstellen: Saat 1, 150 Leute, Figur GERMAN, 20, Student (Lohn 300). `WM_LAND=GERMAN dotnet Wm.dll geld 150 1 3 Spieler` und `... Anderer`.
- Erwartet: sparsam (100 M Essen), Konto erholt sich. Das Spiel zeigt auch „Sparsam, 100 M, +140 im Monat“.
- Bekommen: jeden Monat Lohn +300, Wohnen -60, Essen -280 (normal). Nach drei Jahren Konto -157, dieselbe Figur als anderer Kletterer +3119.
- Ursache: `Karriere/Geld/GeldHaushalt.cs` SpielerKosten bucht Einnahmen vor dem Essen. Jede Buchung ruft `Schulden` (GeldKonto.cs), der Lohn löscht `SchuldenSeit`, danach fragt `WieErLebt` und findet keine Schulden.
- Wo noch: alles, was `SchuldenSeit` liest. Die 12 Monate bis zur kleineren Wohnung beginnen jeden Monat neu (jeden Monat eine neue Vormerkung `geld/schulden`). Partnerlohn, Fixum und Raten laufen in derselben Reihenfolge vor dem Essen.
- Vorschlag: Lebensart einmal vor allen Buchungen des Monats bestimmen.

### 4.2 (B) Ohne Seiten plant die eigene Figur wie alle, beim Geld aber nicht
- Art 1. `PlanungSpieler.cs` und `Planungsthema.cs` behandeln den Spieler ohne Seiten wie jeden anderen. `Geldthema.IstSpieler` fragt nicht nach den Seiten. Darum gibt es für die eigene Figur weder den Wechsel auf sparsam noch das Flicken nach fernen Touren (`GeldAusruestung.cs:237`), und sie kann beides auch nicht selbst wählen, solange die Seiten fehlen.
- Noch einzeln nachzustellen: Flicken, Versicherung, Kredit (bis dahin Verdacht).

## Messung: dieselbe Figur, dieselbe Saat, zehn Jahre
150 Leute, je Saat einmal als Spieler und einmal als anderer (`Wm.dll viele 150 1 4 10` und `150 5 8 10`, Rohwerte in `redwm/b/erg`).
Touren je gelebtem Monat: Spieler im Mittel 0,43, als anderer 0,54. Bei 6 von 8 Figuren hat der andere mehr. Acht Figuren sind wenig, nach dem ersten Unterschied laufen die Würfel auseinander.

## Arten
| Art | Stand |
|---|---|
| 1 Sonderweg Spieler | in Arbeit, 2 Funde |
| 2 nur an einer Stelle behoben | offen |
| 9 angezeigt gegen gerechnet | in Arbeit, 1 Fund |
| 17 Reihenfolge | offen |
