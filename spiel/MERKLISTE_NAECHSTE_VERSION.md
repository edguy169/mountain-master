# Merkliste für die nächste Version

Hier sammelt der Betreuer, was dem Auftraggeber beim Spielen auffällt. **Nur sammeln, nichts davon bauen, bis er sagt, dass die nächste Version gemacht wird.**

| Nr. | Datum | Punkt | Wo |
|---|---|---|---|
| 1 | 26.12.2026 | Bei Auswahlen mit vielen Möglichkeiten auch eine Liste zum Aufklappen, nicht nur Pfeile zum Durchklicken. Genannt hat er die Nationalität. Bisher gibt es das nur bei der Gegend (mit Suche), das ist die Vorlage. Kandidaten sind Land, Wohnort, Berg, Route, Jahr und Alter. Die Pfeile bleiben | Neue Figur (`SpielwerteNeu.cs`), Wo und wann (`SpielwerteZiel.cs`), weitere Teams (`SpielwerteTeam.cs`) |
| 2 | 26.12.2026 | Ein selbst gemachter Kletterer lässt sich für eine einzelne Tour nur 18 bis 23 Jahre alt machen. Die Grenze stammt aus P186 und ist für den Start einer Karriere gedacht, mit dem Startjahr hat sie nichts zu tun. Bei „Single climb“ soll man auch ältere machen können, mit dem Können, das im Konzept für Ältere steht. Die Karriere bleibt bei 18 bis 23 | Neue Figur (`SpielwerteNeu.cs`, Zeile Alter), Konzept P186 |
| 3 | 26.12.2026 | Eine eigene Linie malen, wenn man schon im Camp steht (gesehen am El Capitan): Die Linie hängt immer am Camp fest. An einer Wand geht man aber erst zum Wandfuß und steigt dort ein. Soll: Man setzt den ersten Punkt frei an den Fuß der Wand, dort beginnt die Route. Den Fußweg vom Camp dorthin ergänzt das Spiel selbst, außen herum und ohne Klettern, er zählt nicht zur Route (Länge, schwerste Stelle, Name). Den Weg außen herum gibt es bei den Vorschlägen der Figur schon (`Linienplaner.MitZustieg`) | `BergansichtLinien.cs` (beim Umplanen ist das erste Feld am Camp fest, `_fest`) |
