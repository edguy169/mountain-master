# Kartenliste (P312)

Teilt alle Ziele der Massivliste in Gebiete und Stücke. In einem leeren Ordner ausführen, Zwischenstände landen dort.

1. `teilen.py` fasst Ziele bis 30 km Luftlinie zu Gebieten zusammen und teilt sie in Stücke bis 1.600 km². Die Höhen kommen aus Copernicus 30 m.
2. `liste.py` schreibt `daten/karten.json`.
3. `tab.py` schreibt die Excel-Liste, `bild.py` zwei Beispielkarten.

`hoehe.py` sucht den höchsten Punkt um eine Lage herum, damit lässt sich jede Lage nachprüfen. In Aserbaidschan fehlen die Copernicus-Höhen.
