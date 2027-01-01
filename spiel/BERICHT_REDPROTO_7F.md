# Bericht Prüfer 7 (RED5-F), echter Lauf am Prototyp

Zwischenstand. Die Datei heißt 7F, weil auf `BERICHT_REDPROTO_7.md` schon ein anderer Chat schreibt. Dessen Bericht habe ich nicht gelesen.

## Funde

Die Kindheit ist nur erreichbar, wenn „New career“ eingeschaltet ist (`MM_KARRIERE=1`). Funde 1 und 2 treffen so jeden, der sie spielt.

### 1. Speichern beim Anlegen der Kindheitsfigur zerstört den Spielstand (Schwere A, Art 3)

- **Was der Spieler erlebt:** Er beginnt die Kindheit, drückt auf einer der vier Seiten zum Anlegen der Figur im Menü „Save“. Das Spiel meldet, es sei gespeichert. Beim Laden heißt es „The saved game is broken (teams).“ Ein vorher gespeicherter guter Stand der Kindheit ist dabei ersetzt worden und weg, ohne Rückfrage.
- **Nachstellen:** Start, Karriere, Kindheit, Menü, Speichern, Spiel neu starten, Laden. Geht auf allen vier Seiten. `Werkzeug nach anlegen` und `Werkzeug nach alter_stand`.
- **Erwartet:** Der Stand lädt auf derselben Seite, oder Speichern ist dort nicht möglich. **Bekommen:** kaputter Stand.
- **Ursache:** `kern/Seiten/Spiel/Spielwerte.cs` 114. Beim Anlegen gibt es schon ein Team, aber noch ohne Person. Das Laden lehnt jedes leere Team ab.
- **Wo noch:** Beim neuen Bergsteiger in der Einzeltour nicht (dort steht das Team schon, nachgestellt).
- **Vorschlag:** Beim Laden ein leeres Team erlauben, solange eine Figur gerade angelegt wird.

### 2. Eine Einzeltour löscht die gespeicherte Kindheit ohne Rückfrage (Schwere A, Art 3)

- **Was der Spieler erlebt:** Er speichert seine Kindheit, beginnt später eine Einzeltour und geht los. Die Tour speichert von selbst und überschreibt die Kindheit. Sie ist weg, niemand hat gefragt.
- **Nachstellen:** Start, Karriere, Kindheit, viermal Weiter, Speichern. Neu starten, neue Tour, Weiter, Weiter, Los. `Werkzeug nach kindheit_dann_tour`: vorher Datei „Helmut Resch, Berchtesgaden“, nachher nur „Adolf Koller, El Capitan“.
- **Erwartet:** Frage wie bei einer angefangenen Tour, oder eine eigene Datei. **Bekommen:** stilles Ersetzen.
- **Ursache:** `kern/Seiten/SpielkernSeiten.cs` 110 und 136 merken sich nur eine laufende Tour. Eine Kindheit zwischen zwei Touren zählt nicht.
- **Wo noch:** Auch „Save“ von Hand auf den Seiten vor der Tour (gleiche Prüfung). Fund 1 ist derselbe Verlust auf anderem Weg.
- **Vorschlag:** Jede neue Tour und jede neue Laufbahn bekommt eine eigene Datei. Die Funktion dafür gibt es schon (`NeuerSpielstand`), die Startseite benutzt sie nicht.
