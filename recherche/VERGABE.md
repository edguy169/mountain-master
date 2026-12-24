# Vergabe der Rechercheblöcke

Jeder Block bekommt einen eigenen Chat mit eigenem Prompt vom Auftraggeber. Ein Chat macht nur den Block, der in seinem Prompt steht. Ist er ganz abgehakt und geprüft, setzt der Chat den Stand auf `fertig`, mit Zahl der Einträge und der neu gefundenen Routen. `frei` heißt noch nicht freigegeben.

| Block | Liste | Besonderheit | Stand |
|---|---|---|---|
| L Abenteuer | `recherche/LISTE_ABENTEUER.md` | ohne Südpol, den macht der Chat Muster. Format „Abenteuer (P331)“, prüfen mit `recherche/pruefen_abenteuer.py` | fertig am 24.12.2026, 20 Ziele mit 20 Einträgen, 0 neu gefundene Routen |
| M1 Europa | `recherche/LISTE_WELT.md` |  | fertig am 24.12.2026, 20 Ziele mit 196 Einträgen, 142 neu gefundene Routen (darin 40 Einträge für leichtesten Weg und Abstieg) |
| M2 Klettergärten weltweit | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026, Nacharbeit erledigt, 4 Routen ohne Linie |
| M3 Afrika und Nahost | `recherche/LISTE_WELT.md` | ohne 162.1 Wadi Rum, macht der Chat Muster | fertig 24.12.2026 ohne Wadi Rum: 12 Ziele, 112 Einträge, 51 neu gefundene Routen |
| M4 Asien 1 | `recherche/LISTE_WELT.md` |  | fertig am 24.12.2026: 24 Ziele, 187 Einträge, 46 neu gefundene Routen (ohne die Zeilen leichtester Weg und Abstieg) |
| M5 Asien 2 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 29 Ziele, 219 Einträge, 98 neu gefundene Routen |
| M6 Asien 3 | `recherche/LISTE_WELT.md` |  | fertig am 24.12.2026 mit Nacharbeit Verlauf, 13 Ziele mit 96 Einträgen, 48 neu gefundene Routen (dazu je Ziel leichtester Weg und Abstieg) |
| M7 Europa 1 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 18 Ziele, 187 Einträge, 11 neu gefundene Routen (dazu je Ziel leichtester Weg und Abstieg), 19 ohne genauen Verlauf, alle Kartenlinien geschätzt |
| M8 Europa 2 | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 23 Ziele, 145 Routen, 64 neu |
| M9 Europa 3 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 18 Ziele, 79 Routen, 36 neu |
| M10 Japan | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 18 Ziele, 146 Routen, 124 neu, Namen in lateinischer Schrift |
| M11 Kaukasus | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 11 Ziele, 134 Routen, 84 neu |
| M12 Klettergärten weltweit 1 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 16 Ziele, 157 Routen, 149 neu. Geprüft, nur die Stichprobe im Netz fehlt noch |
| M13 Klettergärten weltweit 2 | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 17 Ziele, 158 Routen, 139 neu |
| M14 Nordamerika und Arktis 1 | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 25 Ziele, 173 Routen, 50 neu |
| M15 Nordamerika und Arktis 2 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 18 Ziele, 242 Einträge, 138 neue Routen, 197 ohne genauen Verlauf |
| M16 Ozeanien | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026, Nacharbeit Neuseeland: 30 von 34 Routen mit beschriebenem Verlauf, 4 Stufe C |
| M17 Südamerika 1 | `recherche/LISTE_WELT.md` | ohne 110.1 Cotopaxi, ist fertig | fertig und geprüft 24.12.2026: 30 Ziele, 277 Routen, 186 neu. Kolumbien dünn, dort gibt es wenig Quellen |
| M18 Südamerika 2 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 22 Ziele, 299 Einträge, 210 neue Routen (dazu 44 Zeilen leichtester Weg und Abstieg), 128 nur grob (Stufe C) |
| M19 Afrika und Nahost | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 22 Ziele, 130 Routen, 71 neu (dazu 44 Zeilen leichtester Weg und Abstieg), 60 mit nur grobem Verlauf (Stufe C) |
| M20 Antarktis | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 21 Ziele, 96 Routen, 62 neu (dazu je Ziel leichtester Weg und Abstieg), 20 ohne Linie |
| M21 Asien 1 | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 28 Ziele, 192 Einträge, davon 58 neu gefundene Routen und 56 für leichtesten Weg und Abstieg, 6 ohne Linie, 66 auf Stufe C |
| M22 Asien 2 | `recherche/LISTE_WELT.md` |  | fertig 24.12.2026: 10 Ziele, 84 Einträge, davon 28 neu gefundene Routen und 20 für leichtesten Weg und Abstieg |
| M23 Asien 3 | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 32 Ziele, 300 Einträge, davon 173 neu gefundene Routen und 64 für leichtesten Weg und Abstieg, 2 ohne Linie, 98 auf Stufe C |
| M24 Asien 4 und Europa | `recherche/LISTE_WELT.md` |  | fertig am 24.12.2026: 27 Ziele, 187 Einträge, 74 neu gefundene Routen |
| M25 Nordamerika und Arktis 1 | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 30 Ziele, 354 Einträge, davon 190 neu gefundene Routen und 60 für leichtesten Weg und Abstieg, 52 auf Stufe C |
| M26 Nordamerika und Arktis 2 und Ozeanien | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 34 Ziele, 266 Einträge, davon 124 neu gefundene Routen und 68 für leichtesten Weg und Abstieg, 72 auf Stufe C |
| M27 Südamerika | `recherche/LISTE_WELT.md` |  | fertig und geprüft 24.12.2026: 25 Ziele, 249 Einträge, 117 neu gefundene Routen |
