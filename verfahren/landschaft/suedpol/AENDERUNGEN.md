# Änderungen gegenüber dem gemeinsamen Bauprogramm

Das Bergprogramm wurde hier nicht kopiert, denn eine Abenteuerkarte hat keine Felder, Wände und Griffe. Der Auftrag für diese Karte verlangt dafür ein eigenes Programm. Für die spätere gemeinsame Fassung heißt das: Dieser Ordner bleibt ein eigenes Programm neben dem für Berge, es gibt nichts zusammenzuführen.

| Was | Grund | Allgemein gut? |
|---|---|---|
| Höhen aus Copernicus 90 m statt der feinsten Quelle | Für 500 m reicht das, die Quelle gilt überall und liegt schon auf Meereshöhe | nur Abenteuer |
| Kartennetz vom Pol aus oder um die Mitte der Route statt UTM | UTM hört bei 80 Grad Süd auf und passt nicht zu langen Strecken | nur Abenteuer |
| Spalten aus der neueren Fassung 2.1 der NASA-Daten | Deutlich mehr Messungen (bei 82 Grad 8.500 statt 3.300 je Punkt) | **ja**, `werkzeug/spalten.py` benutzt noch Fassung 2 |
| Messungen mit einem Fehler ab 4 m im Jahr oder unter 500 Bildpaaren zählen nicht | Sonst entstehen Spalten nur aus Messfehlern | **ja**, für langsames Eis |
| Spalten aus der Recherche, wo die Messung keine zeigt | Bekannte gefährliche Stellen müssen gefährlich sein (A18) | der Gedanke ja |
| Namen aus dem Verzeichnis des SCAR | Frei und vollständig für die Antarktis | für Berge in der Antarktis |
| Lagerplätze einer echten Tour als Vergleich | Zeigt, ob die Linie stimmt | ja, wo es Tagesberichte mit Lage gibt |
