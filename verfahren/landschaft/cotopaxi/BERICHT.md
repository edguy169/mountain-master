# Bericht Musterkarte Cotopaxi (Stück 110.1, Nr. 96)

Stand 24.12.2026, fertig. Neu bauen mit `sh verfahren/landschaft/cotopaxi/bau.sh 96`.

| | |
|---|---|
| Fläche | 140 km² (Liste: 113) |
| Felder | 15.372, davon 3 Wandnetze (Yanasacha, innere Kraterwand, eine Schlucht im Südwesten) |
| Routen | alle 7 der Recherche, dazu leichtester Weg und Abstieg als Verweis |
| Größe | 3,8 MB |
| Bauzeit | knapp 3 Minuten mit Prüfungen, das Laden der Daten beim ersten Mal rund 2 Minuten |
| Prüfungen | `FERTIG: ja`, `WIDERSPRUCHSFREI: ja` |
| Im Spiel | lädt in 0,6 s ohne Meldung, die Liniensuche findet von der Hütte Wege zum Gipfel. Die 13 vorhandenen Prüfungen für Karten und Daten sind grün |
| Bilder | `beispielbilder/muster_cotopaxi/` |

Zuerst wurde ein Ausschnitt um Gipfel und Yanasacha gebaut (6 Sekunden bis vor die Ausgabe), dann das Ganze. Der Speicherbedarf wurde nicht gemessen, die Maschine hat 7 GB und kam nie an die Grenze.

## Was neu ist
- Kegel mit Asche, Schlacke und Lava statt überall Fels
- Krater mit zwei Wänden, Yanasacha als echte Wand aus groben Höhen
- Gletscher am Äquator mit geschätzten Spalten und hängendem Eis über der Yanasacha
- Einzelheiten in `AENDERUNGEN.md`, Annahmen in `offen.md` der Karte

## Selbsttest der Widerspruchsprüfung
35 von 36 eingebauten Fehlern werden gefunden. Der fehlende ist „Leichter Weg durch die Wand“. Der Test macht dafür die größte Wand ohne echte Route zu leicht, die Prüfung schaut aber erst Wände ab 150 m an. Hier sind die beiden Wände ohne Route nur 120 und 128 m hoch. An der Prüfung wurde nichts geändert.

## Bessere Höhendaten
Gesucht, nichts Freies ohne Anmeldung gefunden. Ein Modell mit 2 m (Pléiades) darf nicht weitergegeben werden, das mit 3 m aus Ecuador ist nicht offen zum Laden, das Landesamt verlangt eine Anmeldung.

## Fragen mit Vorschlag
1. **Wie groß soll der Gletscher sein?** Gebaut ist der heutige (8,2 km²), weil Bilder, Lager und Routenbeschreibungen dazu passen. Um 1998 waren es 13,7 km², 1963 noch mehr. Vorschlag: so lassen und erst ändern, wenn das Spiel Gletscher überall nach Jahren zeigt.
2. **Selbsttest.** Vorschlag: Der gemeinsame Selbsttest nimmt nur Wände ab 150 m und überspringt den Punkt, wenn es keine gibt.
3. **Mehrere Karten mit derselben Nummer.** Zu Nr. 96 gehören zehn Vulkane in mehreren Stücken. Konfig, Arbeitsordner und Liste kennen nur die Nummer 96, die nächste Karte aus Ecuador würde den Cotopaxi überschreiben. Vorschlag: vor der zweiten Karte die Stücknummer als Kennung nehmen.
4. **Vulkanausbruch und Schlammströme.** Vorschlag: nicht in die Karte, sondern wenn gewünscht als Ereignis im Spiel.
5. **Rand.** Um den Kegel liegt eine Hochebene, kein tiefes Tal. Vorschlag: Das Rechteck aus der Kartenliste reicht für freistehende Vulkane ohne Nachbarstück.

Eine Ergänzung des Formats war nicht nötig. In `daten/massivliste.json` ist die Lage des Gipfels berichtigt (lag 1,4 km daneben) und der Nebengipfel Morurco dazugekommen.
