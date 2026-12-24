# Vergabe der Rechercheblöcke

Ein Recherche-Chat mit dem Auftrag „nächster freier Block“ holt sich seinen Block hier selbst. Freigegeben ist ein Block, sobald der Auftraggeber einen Chat mit diesem Auftrag startet.

1. `git pull --rebase`, dann den obersten Block mit Stand `frei` nehmen, `frei` durch `belegt, Datum und Uhrzeit` ersetzen und sofort hochladen.
2. Wird das Hochladen abgelehnt, war ein anderer Chat schneller. Eigene Änderung verwerfen, neuen Stand holen, wieder bei 1 anfangen.
3. Erst wenn die eigene Zeile hochgeladen ist, mit der Recherche beginnen.
4. Ist der Block ganz abgehakt und geprüft, den Stand auf `fertig` setzen, mit Zahl der Einträge und der neu gefundenen Routen. Dann den nächsten freien Block nehmen.

Einen Block mit Stand `belegt` nimmt niemand sonst, außer der Auftraggeber sagt es.

| Block | Liste | Besonderheit | Stand |
|---|---|---|---|
| L Abenteuer | `recherche/LISTE_ABENTEUER.md` | ohne Südpol, den macht der Chat Muster. Format „Abenteuer (P331)“, prüfen mit `recherche/pruefen_abenteuer.py` | frei |
| M1 Europa | `recherche/LISTE_WELT.md` |  | frei |
| M2 Klettergärten weltweit | `recherche/LISTE_WELT.md` |  | frei |
| M3 Afrika und Nahost | `recherche/LISTE_WELT.md` | ohne 162.1 Wadi Rum, macht der Chat Muster | frei |
| M4 Asien 1 | `recherche/LISTE_WELT.md` |  | frei |
| M5 Asien 2 | `recherche/LISTE_WELT.md` |  | frei |
| M6 Asien 3 | `recherche/LISTE_WELT.md` |  | frei |
| M7 Europa 1 | `recherche/LISTE_WELT.md` |  | frei |
| M8 Europa 2 | `recherche/LISTE_WELT.md` |  | frei |
| M9 Europa 3 | `recherche/LISTE_WELT.md` |  | frei |
| M10 Japan | `recherche/LISTE_WELT.md` |  | frei |
| M11 Kaukasus | `recherche/LISTE_WELT.md` |  | frei |
| M12 Klettergärten weltweit 1 | `recherche/LISTE_WELT.md` |  | frei |
| M13 Klettergärten weltweit 2 | `recherche/LISTE_WELT.md` |  | frei |
| M14 Nordamerika und Arktis 1 | `recherche/LISTE_WELT.md` |  | frei |
| M15 Nordamerika und Arktis 2 | `recherche/LISTE_WELT.md` |  | frei |
| M16 Ozeanien | `recherche/LISTE_WELT.md` |  | frei |
| M17 Südamerika 1 | `recherche/LISTE_WELT.md` | ohne 110.1 Cotopaxi, macht der Chat Muster | frei |
| M18 Südamerika 2 | `recherche/LISTE_WELT.md` |  | frei |
| M19 Afrika und Nahost | `recherche/LISTE_WELT.md` |  | frei |
| M20 Antarktis | `recherche/LISTE_WELT.md` |  | frei |
| M21 Asien 1 | `recherche/LISTE_WELT.md` |  | frei |
| M22 Asien 2 | `recherche/LISTE_WELT.md` |  | frei |
| M23 Asien 3 | `recherche/LISTE_WELT.md` |  | frei |
| M24 Asien 4 und Europa | `recherche/LISTE_WELT.md` |  | frei |
| M25 Nordamerika und Arktis 1 | `recherche/LISTE_WELT.md` |  | frei |
| M26 Nordamerika und Arktis 2 und Ozeanien | `recherche/LISTE_WELT.md` |  | frei |
| M27 Südamerika | `recherche/LISTE_WELT.md` |  | frei |
