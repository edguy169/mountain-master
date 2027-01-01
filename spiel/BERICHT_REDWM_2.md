# RED World Mode, Prüfer 2 (Schalter)

## Für den Auftraggeber, in einfachen Worten

Ich habe geprüft, ob im World Mode etwas gebaut und nie angeschlossen ist, still etwas anderes tut oder ohne Entscheidung läuft. Am Spiel habe ich nichts geändert.

**Das Wichtigste**

1. Am Kilimandscharo kostet der Eintritt nichts, obwohl er Geld kosten soll. Der Berg ist an zwei Stellen verschieden geschrieben.
2. Zwei Wanderberge in Nepal kosten aus demselben Grund weiter so viel wie große Berge.
3. Die Regel „ab 1991 nur mit Bergführer“ gibt es in den Daten, aber das Spiel hält sich nicht daran.
4. Stirbt jemand auf einer Tour in der Ferne durch eine Lawine, reagiert niemand darauf. Keine Schuld, kein Vorwurf, kein Gerede.
5. Die Programmierer haben an 161 Stellen selbst etwas angenommen. Das läuft alles, und die Liste der offenen Punkte nennt davon nur einen Teil.

**Außerdem, weniger schlimm.** Ist ein Mitfahrer im Land gesperrt, sagt das Spiel, es sei zu spät. Das stimmt nicht.

**Deine Entscheidung**
Soll es eine gemeinsame Liste aller Annahmen geben, in der du je Zeile Ja oder Nein sagst? Mein Vorschlag ist ja, sortiert nach dem, was man im Spiel merkt.

**Was ich nicht prüfen konnte**
Die Seiten des World Mode gibt es noch nicht. Alles, was man erst dort anklickt, habe ich nur zum Teil erreicht.

---

Bauen: `cd spiel/redwm/b && ./bauen.sh`, ausführen aus dem Wurzelordner mit `MM_KARTEN` auf die Karten: `dotnet <Ziel>/bin/Wm.dll <Probe> ...`.

## Funde nach Schwere

Schwere A: keiner. Schwere B: 2.1 bis 2.5. Schwere C: 2.6.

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
- Wo noch: `gueltig_wochen` in derselben Datei wird auch nie gelesen (siehe Verdacht V2).
- Vorschlag: beim Planen prüfen, ob ab diesem Jahr ein Bergführer dabei ist, sonst die Tour nicht anlegen und den Grund nennen.

### 2.4 (B) Lawinenfolgen sind gebaut und bei fernen Touren nie angeschlossen
- Art 26. Beschrieben und nachgestellt als 4.6 im Bericht von Prüfer 4, dort mit Schritten, Ursache, „wo noch“ und Vorschlag.

### 2.5 (B) Viele selbst getroffene Annahmen sind eingeschaltet und stehen in keiner Liste offener Punkte
- Art 19. In `spiel/kern/Karriere` stehen 161 Stellen „ANNAHME“. Alle sind fest eingebaut, also an. Die vollständige Liste liegt in `spiel/redwm/b/annahmen.txt`.
- Nachstellen: `grep -rn ANNAHME spiel/kern/Karriere` und `spiel/ZAHLEN_OFFEN.md` ansehen.
- Erwartet (Protokoll 19): jede mit Stand und Entscheidung. Bekommen: `ZAHLEN_OFFEN.md` führt aus dem World Mode nur Punkte aus Expeditionen und Ereignissen. Aus Geld (45 Annahmen), Planung, Ruhm, Leute, Fern und Zeit steht dort keine. Ob sie in den Berichten der Programmierer als Frage liegen, habe ich nicht geprüft.
- Drei davon behandeln die eigene Figur anders oder widersprechen dem Konzept:
  - Firmentage zählen nur beim Spieler, alle anderen „machen sie“, ohne Tage im Kalender (`Geld/GeldGeber.cs:341`). Das Konzept sagt: Die Tage legt man in den Kalender, wer sie nicht macht, verliert den Vertrag. (Gelesen, nicht nachgestellt.)
  - Wer im Hintergrund auf eine große Expedition in der Nähe des Spielers geht, lernt nichts (`Zeit/ZeitthemaBerg.cs:152`).
  - Flicken kostet nichts, ein Bild 10 M (`Geld/GeldAusruestung.cs:105` und `:269`), Preise ohne Entscheidung.
- Vorschlag (Entscheidung nötig): eine gemeinsame Liste aller Annahmen mit Ja oder Nein je Zeile.

### 2.6 (C) Ist ein Begleiter gesperrt, sagt das Spiel „es ist zu spät“
- Art 18. Nachstellen: `dotnet Wm.dll grund 150 1` (März 1963, Everest, Abreise April 1964, 2 Leute, Sperre für Nepal beim Begleiter, in der Probe von Hand gesetzt).
- Erwartet: der Grund ist die Sperre des Begleiters. Bekommen: `leer_spaet` („Für … ist es zu spät“). Zum Vergleich: ohne Sperre kommt 13 Monate vorher die gewöhnliche Antragsfrage, bei gesperrtem Leiter richtig `leer_strafe`.
- Ursache: `Karriere/Expeditionen/Genehmigungen.cs` (`FrageLeer`) prüft nur die Sperre des Leiters, `KeineChance` die aller Mitfahrer. Was übrig bleibt, heißt „zu spät“.
- Wo noch: derselbe Rest fängt „mehr als drei Jahre im Voraus“ (gelesen, nicht nachgestellt). Auch nur gelesen: Bei einem Land mit Einladung steht „ohne Einladung“, selbst wenn man eingeladen und nur zu spät ist.
- Vorschlag: den Grund in derselben Reihenfolge und mit denselben Fragen bestimmen wie in `KeineChance`, mit eigenem Text für den Begleiter.

## Verdacht (nur gelesen, nicht nachgestellt)
- **V1 (C, Art 5)** Das Angebot, als Bergführer für eine Firma ein Team zu leiten: Sagt man ja und die Fahrt lässt sich nicht anlegen (verletzt, noch unterwegs), passiert nichts und niemand sagt es. `Expeditionen/Firmen.cs`, der Rückgabewert von `FuehrtFirma` wird verworfen.
- **V2 (C, Art 26)** `gueltig_wochen` (wie lange eine Genehmigung gilt) wird nie gelesen. Ob je eine Expedition länger dauert, habe ich nicht gemessen.
- **V3 (C, Art 5)** `daten/kindheit.json` nennt unter `neue_route` die Route `ROUTE_ROSENGARTENSPITZE_EAST_FACE_DIMAI_ROUTE`, die in `daten/routen.json` fehlt. Das Programm nimmt dann still die nächste. Ob die Karte sie kennt, ist nicht geprüft.

## Arten
| Art | Gefunden | Versucht und Zahl der Fälle |
|---|---|---|
| 5 stilles Ausweichen | 0 Funde, 2 Verdacht (V1, V3). Die Namensfehler 2.1 und 2.2 sind auch stilles Ausweichen | 9 Zählläufe (`lang 250 1 1990`, `lang 150 9 2000`, `zufall` mit den Saaten 2 bis 8). 5 Auffangstellen für Fehler, keine sprang an. 1.192 Stellen mit Ersatzwert gezählt, 590 davon griffen. Die meisten sind Zwischenspeicher oder Leerwerte, nicht jede ist einzeln bewertet. Alle Berg- und Routenkennungen in `daten/` gegen die Stammliste: nur V3 und Zusatzeinträge ohne Wirkung (841 Berge mit Routen, alle haben eine Wettergegend) |
| 18 harte Sperre | 1 Fund (2.6) | 50 Ablehnungsgründe aus acht Listen haben alle einen deutschen Text. Gerade davor und danach nur bei der Genehmigung verglichen (`grund 150 1`, 3 Fälle) |
| 19 Annahmen und Schalter | 1 Fund (2.5) | 161 Stellen gelistet (`redwm/b/annahmen.txt`), alle an. Im echten Spiel ist kein Platzhalter eingeschaltet (`Themenwahl.Echt`, gelesen) |
| 26 nie angeschlossen | 4 Funde (2.1 bis 2.4), 1 Verdacht (V2) | 9 Zählläufe, 984 Programmblöcke nie durchlaufen. Davon angesehen: Genehmigungen, Firmen, Kinder, Lawine, Einladungen, Tricks. Der Rest ist nicht einzeln bewertet. Frage ohne Behandlung der Antwort: 0 (gesucht im Text) |
| 32 zwei Regeln widersprechen sich | Keine eigene Nummer. Widersprüche im Programm stehen in 2.6, 4.5 und 4.8 | Konzept gegen Daten: 90 Genehmigungspreise und 4 Kreditlaufzeiten mit Zinsen gleich |

## Was nicht geprüft werden konnte
- Die Seiten des World Mode und das Spielen der eigenen Expedition auf der Karte (noch nicht gebaut).
- Ob jede Antwort auf jede Frage den Spielstand wirklich ändert. Geprüft ist nur, dass jede Frage eine Behandlung hat.
- Das Konzept wurde nicht Seite für Seite gegen sich selbst gelesen.
- Ob die Annahmen aus 2.5 in den Berichten der Programmierer als Frage liegen.
