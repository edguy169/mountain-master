# Zwei Kleinigkeiten zum Yosemite-Tal

Grundlage ist der Stand 8c4e908. Der dritte Teil ist nachgeprüft und erledigt. Danach geht es mit den Routen weiter.

## 1. Wände sehen in der Ansicht schlecht aus, zum Beispiel Half Dome von hinten
Die Form stimmt und bleibt, wie sie ist. Auch die Rückseite (Südostseite) ist in echt fast so steil wie die Vorderseite und nur oben rund. Schlecht ist nur die Bemalung.
- Wandnetze sind dunkelgrau und senkrecht verschmiert, das Gelände daneben ist hell und braun. Beide müssen im Farbton und in der Helligkeit zusammenpassen. Die Grundfarbe der Wand aus dem hellen Fels im Satellitenbild rund um die Wand nehmen, nicht aus den Bildpunkten direkt in der steilen Wand.
- Statt des verzogenen Satellitenbilds bekommt steiler Fels eine eigene Felsstruktur, fein genug für die Nähe, für Granit mit senkrechten Wasserstreifen und Rissen.
- Der Rand zwischen Netz und Gelände ist eine harte Zackenlinie. Dort Farbe und Helligkeit über rund 20 bis 30 m ineinander übergehen lassen. Wo am Rand einzelne Zellen als Zähne herausstehen, auch die Form glätten (Half Dome von Nordosten).
- Das gilt für alle Wandnetze und alle Massive, also im gemeinsamen Programm lösen.
- Prüfen mit Bildern von Half Dome aus Südosten, Osten, Süden und Nordosten und vom El Capitan, immer ohne Feldfarben.

## 2. Weitab große Felder
Neue Regel in `REGELN.md` (Abschnitt 2, „Weitab große Felder“). Im Yosemite-Tal liegen rund 18.500 von 82.421 Feldern als Gehgelände mehr als 300 m von allem entfernt, was jemand klettert oder begeht, zum Beispiel auf der Hochfläche zwischen El Capitan und Lost Arrow. Daraus sollen grob 1.000 bis 2.000 große werden.
- Fest in `bau.py` einbauen, damit es für jedes Massiv von selbst läuft.
- In der Ansicht dort keine Feldlinien zeigen, außer man zoomt nah heran.
- `pruefen.py` zählt, wie viele Felder weitab liegen und wie groß sie im Mittel sind.
- Formregeln gelten weiter (keine Felder in Feldern, höchstens rund 100 m hoch).

## Ende
`pruefen.py 9` meldet `FERTIG: ja` und `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja`. Ansicht im selben Artifact aktualisieren, `STAND.md` pflegen (neue Felderzahl, Bauzeit, Datenmenge), hochladen. Danach gleich weiter mit Schritt 3 (`recherche/AUFTRAG_YOSEMITE.md`), der ist freigegeben.
