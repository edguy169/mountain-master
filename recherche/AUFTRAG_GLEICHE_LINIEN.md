# Auftrag Nacharbeit gleiche Linien

Stand 24.12.2026. In älteren Recherchen haben 125 Mal zwei oder mehr Routen am selben Berg genau dieselbe Linie (80 Dateien). Die Prüfung war damals noch nicht so streng. P336 verlangt eigene Linien.

- **Finden:** `python3 recherche/pruefen_recherche.py --streng DATEI` für jede Datei in `recherche/massiv_*/`, Meldung „genau dieselbe Linie“.
- **Nicht anfassen,** weil dort gerade Karten gebaut werden: `massiv_01`, `massiv_06`, `massiv_08`, `massiv_10`, `massiv_33`, `massiv_35`, `massiv_38`, `massiv_39`, `massiv_48`, `massiv_128` und alles andere, was in `verfahren/AUFTRAG_GRUNDSPIEL_KARTEN.md` steht. Die kommen danach.
- **Je Fall:** Steht der Verlauf in einer Quelle, ihn eintragen. Sonst eine eigene geschätzte Linie an derselben Wand, Kante oder Rinne, passend zu Länge und Grad, Stufe C mit Vermerk in `offen`. Jahr, Grad und Erstbegeher nie schätzen.
- **Doppelte Einträge** derselben echten Route (gleicher Name, gleiches Jahr) zu einem zusammenlegen, den anderen Namen unter `andere_namen` behalten.
- Seiten öffnen geht vor Suchen. Regeln in `recherche/FORMAT_RECHERCHE.md`.
- Alles in einem Durchgang, nach jedem Massiv hochladen. Am Ende eine Zeile in `STAND.md`.
