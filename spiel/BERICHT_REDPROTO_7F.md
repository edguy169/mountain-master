# Bericht Prüfer 7 (RED5-F), echter Lauf am Prototyp

Zwischenstand. Die Datei heißt 7F, weil auf `BERICHT_REDPROTO_7.md` schon ein anderer Chat schreibt. Dessen Bericht habe ich nicht gelesen.

## Funde

### 1. Speichern beim Anlegen der Kindheitsfigur zerstört den Spielstand (Schwere A, Art 3)

- **Was der Spieler erlebt:** Er beginnt die Kindheit, drückt auf einer der vier Seiten zum Anlegen der Figur im Menü „Save“. Das Spiel meldet, es sei gespeichert. Beim Laden heißt es „The saved game is broken (teams).“ Ein vorher gespeicherter guter Stand der Kindheit ist dabei ersetzt worden und weg, ohne Rückfrage.
- **Nachstellen:** Start, Karriere, Kindheit, Menü, Speichern, Spiel neu starten, Laden. Geht auf allen vier Seiten. `Werkzeug nach anlegen` und `Werkzeug nach alter_stand`.
- **Erwartet:** Der Stand lädt auf derselben Seite, oder Speichern ist dort nicht möglich. **Bekommen:** kaputter Stand.
- **Ursache:** `kern/Seiten/Spiel/Spielwerte.cs` 114. Beim Anlegen gibt es schon ein Team, aber noch ohne Person. Das Laden lehnt jedes leere Team ab.
- **Wo noch:** Beim neuen Bergsteiger in der Einzeltour nicht (dort steht das Team schon, nachgestellt).
- **Vorschlag:** Beim Laden ein leeres Team erlauben, solange eine Figur gerade angelegt wird.
