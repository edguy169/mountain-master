# RED World Mode, Prüfer 2 (Schalter): ZWISCHENSTAND

Noch nicht fertig. Die Seite in einfachen Worten kommt zum Schluss.

Bauen: `cd spiel/redwm/b && ./bauen.sh`, ausführen aus dem Wurzelordner mit `MM_KARTEN` auf die Karten.

## Funde bisher

### 2.1 (B) Am Kilimandscharo greift die Sonderregel nie
- Art 26. Konzept, Tabelle „Einzelne Berge mit eigenen Regeln“ (P185): ab 1977 Eintritt 100 M je Person.
- Nachstellen: `dotnet Wm.dll kili 150 1 1995`.
- Erwartet: 2 Leute zahlen 200 M. Bekommen: 0 M (zum Vergleich Aconcagua 200 M).
- Ursache: `daten/genehmigungen.json` sagt „Kilimandscharo“, die Bergliste „Kilimanjaro“. `Karriere/Expeditionen/Genehmigungsregeln.cs` vergleicht den Namen.
- Wo noch: 18 Namen unter `einzelne_berge` fehlen in `daten/massivliste.json` als Hauptziel. Nachgestellt sind davon zusätzlich die zwei aus 2.2. Die übrigen sind vermutlich noch nicht auf den Karten (P215). Auch 2005 greift die Regel nicht (0 M).
- Vorschlag: Namen angleichen oder über die Kennung vergleichen, dazu eine Probe, die jeden Namen sucht.

### 2.2 (B) Langshisa Ri und Yala Peak kosten ab 2002 weiter wie große Berge
- Art 26. Konzept, dieselbe Tabelle: Trekkingberge ab 2002 auch die neuen, 100 M fürs ganze Team, Erlaubnis in 3 Tagen.
- Nachstellen: `dotnet Wm.dll kili 150 1 2005`.
- Erwartet: wie Imja Tse (keine Genehmigung, 100 M). Bekommen: Langshisa Ri Genehmigung nötig, 1.000 M, 2 Monate Vorlauf. Yala Peak nötig, 500 M, 2 Monate.
- Ursache: `daten/genehmigungen.json` schreibt „Langsisa Ri“ und „Yala“, die Bergliste „Langshisa Ri“ und „Yala Peak“.
- Wo noch: derselbe Fehler wie 2.1. Alle Namen in den Genehmigungsregeln gegen die Bergliste verglichen, sonst keine Schreibfehler gefunden (die übrigen fehlenden Namen haben keinen ähnlichen Berg in der Liste).

### 2.3 (B) „Ab 1991 nur mit Bergführer“ ist nicht gebaut
- Art 26 und 19. Dieselbe Tabelle im Konzept.
- Nachstellen: `dotnet Wm.dll kili 150 1 1995` (letzte Zeile).
- Erwartet: ohne Führer keine Tour. Bekommen: 03/1992 plant die Figur allein an den Kilimanjaro, 1 Person, „darf los“.
- Ursache: `fuehrer_pflicht_ab` steht in `daten/genehmigungen.json`, kein Programmteil liest es. Steht nicht unter „noch nicht gebaut“ (Abschnitt 11) und nicht in WM_ANFRAGEN.md.
- Wo noch: weitere Werte in den Daten, die nie gelesen werden, werden noch einzeln geprüft.

### 2.4 (B) Lawinenfolgen sind gebaut und bei fernen Touren nie angeschlossen
- Art 26. Beschrieben und nachgestellt als 4.6 im Bericht von Prüfer 4.

## Arten
| Art | Stand |
|---|---|
| 5 stilles Ausweichen | in Arbeit, Zählläufe laufen |
| 18 harte Sperre | offen |
| 19 Annahmen und Schalter | in Arbeit, 161 Stellen „ANNAHME“ in Karriere |
| 26 nie angeschlossen | in Arbeit, 4 Funde |
| 32 zwei Regeln widersprechen sich | offen |
