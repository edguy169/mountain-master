# RED4-C: Fehler im Code von Beziehungen, Ruhm und Planung

**ZWISCHENBERICHT, die Prüfung läuft weiter.** Stand 26.12.2026. Geprüft wird e99533fd.

Schwere: A stürzt ab oder zerstört, B Regel falsch oder fehlt, C Kleinigkeit.

Bisher: 2 A, 2 B.

## Funde

### F1 (A) Weiterspielen stürzt immer ab

* Stelle: `spiel/kern/Karriere/Ruhm/RuhmRueckblick.cs`, `Weiterspielen.Uebergib`. Der Fehler wird in `Geld/Geldstand.cs` Zeile 112 ausgelöst.
* Nachstellen: Welt mit allen echten Themen, Spieler. Am ersten Tag `K.Ruhm.HoereAuf()`, dann `Weiterspielen.MitNeuem(kern, neu)`. Ebenso nach dem Tod und mit `MitKind`.
* Erwartet: Die neue Figur spielt weiter. Bekommen: `SpielstandException spielstand.kaputt` (System.Int64 kann nicht zu System.Int32 werden).
* Ursache: `Uebergib` gibt den Stand aus dem Speicher direkt an `Uebernehme`. Das Geld schreibt Zahlen als `long`, gelesen wird mit `GetValue<int>()`. Über eine Datei ginge es gut.
* Warum keine Prüfung rot wird: `KarriereendeTests` baut die Welt ohne das echte Geld (`Ruhmprobe.Neu` mit `geld: false`).
* Vorschlag: In `Uebergib` den Stand erst in Text schreiben und wieder lesen. Die Prüfung mit allen echten Themen laufen lassen.

### F2 (A) Die neue Figur kann eine erfundene Vergangenheit haben, dann stürzt die Monatsabrechnung ab

* Liegt hinter F1 und zeigt sich, sobald F1 behoben ist.
* Stelle: `Beziehungen/Familie.cs` `KommtFamilie` (Abbruch nur bei `IstSpieler`) und `Partnername`, Absturz in `Beziehungen/Privatleben.cs` Zeile 410 `SpielerPartnerarbeit`.
* Grund: Die neue Figur kommt mit `Bestand.Nimm` in die Welt, bevor sie der Spieler ist. Sie wird wie jeder andere ausgewürfelt und kann schon Partner und Kinder haben. Der Partner ist nur ein Name (Nummer 0). Für den Spieler wird `K.Bestand[0]` gelesen.
* Nachstellen: F1 umgehen (Stand über Text laden). Welt Saat 2, deutsche Spielerin, sie stirbt 1968, neue Figur. Beim nächsten Monatsende: `KeyNotFoundException Person 0 gehört nicht zur Welt`.
* Häufigkeit: Von 200 gewürfelten neuen Figuren (18 bis 23 Jahre) hatten 33 sofort einen Partner und 14 Kinder.
* Außerdem gegen P198 („beim Spieler steht nichts fest“).
* Vorschlag: Für die neue Spielfigur das Leben leer anlegen, wie beim ersten Spieler. Beim Weiterspielen mit dem Kind genauso.

### F3 (B) Nach dem Weiterspielen kommt kein Traum und kein erster Tourenvorschlag

* Liegt hinter F1. Wirkt, sobald die Seiten Fragen stellen (`FragtSpieler`).
* Stelle: `Planung/Planungsthema.cs` `Kommt`, `Planung/PlanungSpieler.cs` Zeile 10. „planung/spieler“ wird nur vorgemerkt, wenn jemand schon beim Dazukommen der Spieler ist. Beim Weiterspielen ist er da noch ein gewöhnlicher Kletterer.
* Nachstellen: Fragen einschalten, Figur stirbt oder hört auf, neue Figur, vier Jahre laufen. Im Spielstand steht nie „planung/spieler“, und `planung/traum` wird nicht gefragt. Vorschläge kommen erst, wenn sie vorher bei jemand anderem mitgefahren ist. Im Lauf Saat 2 (deutsche Spielerin, Tod 1968) hatte die neue Figur bis 1980 keine einzige Tour.
* Vorschlag: Beim Übernehmen dasselbe vormerken wie beim ersten Spieler.

### F4 (B) Nach dem Tod der alten Figur hat die neue keinen Alltag mehr

* Liegt hinter F1.
* Stelle: `Beziehungen/NachDerTour.cs` Zeile 26, 27 und 193. „beziehungen/tag“ wird nur bei `WeltSteht` angestoßen und hängt sich danach selbst an, aber nur solange der Spieler lebt.
* Folge: Nach einem Tod reißt die Kette. `TagDesSpielers` läuft nie mehr: kein Klettergarten aus dem Wochenplan, kein Privatleben (Kennenlernen, Partnerfragen, `TagPrivat`). Nach dem Aufhören (alte Figur lebt) läuft die Kette weiter.
* Nachstellen: Saat 3, Figur stirbt nach 30 Tagen, neue Figur. Im Spielstand kommt „beziehungen/tag“ null Mal vor. Beim Aufhören einmal.
* Vorschlag: Beim Übernehmen die Vormerkung neu setzen, wenn keine da ist.

## Was geprüft wurde

* Alle Dateien in `Beziehungen`, `Ruhm`, `Planung` und die drei Anschlüsse ganz gelesen.
* Sieben Punkte: Punkt 2 läuft, die übrigen folgen.

## Bekannt, kein Fund

* Ohne Seiten ist `FragtSpieler` immer falsch, heute erreicht den Spieler keine Frage (`WM_ANFRAGEN` 64). Für die Fragenprüfung wurde es in einer eigenen Kopie eingeschaltet.
