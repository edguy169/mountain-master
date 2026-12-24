# Was gegenüber dem gemeinsamen Bauprogramm geändert ist (G5, Bernina und Ortler)

Ausgangspunkt ist die Kopie von Patagonien (24.12.2026, 14:03 Uhr), weil dort viele allgemeine Verbesserungen schon drin sind (Ausschnitt zum Ausprobieren, Verweise für Abstiege, eigene Linie bei vielen Routen nebeneinander, Werte nach Steilheit, kein Wald über der Baumgrenze). Alles zu den Türmen (`tuerme.py`, `grenze_punkte`) ist weggelassen. Die beiden Prüfungen sind die gemeinsamen in `verfahren/`. Die Konfig liegt in `verfahren/konfig/`.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| `hoehen.py` (neu), `laden.py` | Höhen aus mehreren Landesquellen nacheinander (`hoehen_quellen` in der Konfig): Schweiz 2 m, Lombardei 5 m, Südtirol 2,5 m, Trentino 2 m, Rest 10 m. An der Grenze wird die nächste Quelle an die vorige angeglichen, der Unterschied läuft über 150 m aus | Die Karten gehen über Landesgrenzen, das gemeinsame Programm kennt nur die Schweiz | ja |
| `laden.py`, `stueck.py`, `bau.py` | Recherche aus mehreren Ordnern (`recherche: [29,30]`) | Ein Stück enthält mehrere alte Nummern | ja |
| `laden.py` | Rand der groben Höhen in der Konfig (`grob_rand`) | Das tiefe Tal außen herum lag außerhalb des Ausschnitts | ja |
| `stueck.py`, `einheiten` | Zusammen bleiben nur Berge, die die Konfig nennt (`einheit_zusammen`) | Sonst wäre die Einheit mit allen Zielen zu groß für den Speicher. Routen über Einheiten verbindet das Programm seit Schritt 4c | ja |
| `stueck.py`, `alle` | Kleine Einheiten laufen zu zweit nebeneinander, große allein | Bauzeit | ja |
| `bau.py`, `nordgestein`, `stueck.py` | Mehrere Gesteine als Umrisse in der Konfig (`gestein.gebiete`) | Bisher nur eine Linie Nord und Süd. Hier Granit, Serpentin, Gneis und beim Ortler Dolomit, Phyllit, Tonalit | ja |
| `bau.py` | Auch „Abstieg ...“ wird ein Verweis, wenn er einer Route folgt | In dieser Recherche heißen die Abstiege so | ja |
| `gefahren.py` | Nord und Süd beim Abbruch der Wechten richtig herum | Fehler aus dem gemeinsamen Programm, dort seit 24.12.2026, 14:10 Uhr behoben. Die Gefahren beider Karten sind danach gerechnet | ja, schon drin |
