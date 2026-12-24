# Funde im gemeinsamen Programm

- **Copernicus um bis zu 15 m verschoben (Chat K, 24.12.2026).** `quellen/copernicus.py`, `roh()`: `merge` mit Grenzen, die nicht auf den Zellen liegen, rückt das Bild um bis zu eine halbe Zelle, je Ausschnitt anders. Behoben ist es nur für Klettergärten (`genau`). Für die übrigen Karten nicht geändert, weil heute Nacht viele Karten zugleich gebaut werden. Vorschlag: später für alle auf `genau=True` stellen.
