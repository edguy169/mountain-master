# Auftrag Karten der übrigen 20 Abenteuer (S8.3)

Stand 24.12.2026, freigegeben vom Auftraggeber. Macht der Chat, der den Südpol gebaut hat, mit dem Programm in `verfahren/landschaft/suedpol/`.

## Was fertig werden soll
Für jedes Ziel in `recherche/LISTE_ABENTEUER.md` außer dem Südpol eine Karte in `mountain-master-maps/abenteuer_KURZ/`, Format wie in `FORMAT.md` (Abschnitt Abenteuer), mit Eintrag in `index.json` und `FERTIG: ja` in der Prüfung.

## Reihenfolge
1. Pole und Eis: Nordpol, Grönland (2), Antarktis von Küste zu Küste
2. Gletscher und Wildnis: Patagonien (3), Jostedalsbreen, Südgeorgien, Alaska bis Yukon, Neuseeland
3. Wüsten (6), Grand Canyon
4. Amazonas (2)

## Entschieden
- **Der Erste** (`erste`) ist, wer das Abenteuer zuerst geschafft hat, egal auf welcher Linie. Fahrten mit Motorfahrzeugen zählen vorerst nicht. Ist niemand belegt, bleibt es leer, und alte Karawanenwege bekommen den Vermerk, dass niemand mehr der Erste sein kann.
- **Punktabstand** 500 m, bei Abenteuern unter 150 km 100 m.
- **Nachschub** nur mit Jahr. Ist keins belegt, das Jahr der ältesten passenden Station annehmen und so vermerken.
- **Sehr lange Wege** (Sahara West nach Ost, Amazonas, Antarktis): Der Streifen neben der Route darf schmaler werden, wenn die Karte sonst über 5 MB kommt.
- **Nordpol:** Das Meereis hat keine feste Höhe. Fläche auf 0 m, offenes Wasser und Pressrücken stehen als Gefahr im Abschnitt.

## Vorher berichtigen
- **Südgeorgien:** vier Wegpunkthöhen passen nicht zum Gelände (Trident-Grat 750 gegen 264 m, Fortuna-Gletscher 500 gegen 119 m), das letzte Stück bis Stromness ist rund 1 km zu lang.
- Passt bei einem anderen Ziel ein Wegpunkt nicht zum Gelände, zuerst die Lage prüfen, dann berichtigen und mit Grund in der Karte vermerken. Nicht deswegen anhalten.

## Arbeitsweise
- Alle 20 hintereinander, nicht nach jeder Karte anhalten und nicht auf ein „weiter“ warten. Nach jeder Karte hochladen und `STAND.md` pflegen.
- Gibt es für ein Ziel ein echtes Hindernis, es aufschreiben und mit dem nächsten weitermachen.
- Rohdaten nicht hochladen. Keine GitHub Actions. Keine Unteragenten.
- Am Ende eine Übersicht aller 20 Karten mit einem Bild je Karte und ein Bericht `verfahren/landschaft/suedpol/BERICHT_ABENTEUERKARTEN.md`. Fragen dort mit Vorschlag sammeln.

## Nachtrag, Südliches Eisfeld quer (24.12.2026)

Die drei Fragen aus `BERICHT_ABENTEUERKARTEN.md`: 1 die Querung ist neu recherchiert (Fiordo Calvo bis Lago Argentino, 48 km), 2 längs bleiben 1999 und 1973 als Erste, 3 ein festes Tempo für Boote kommt mit den Regeln für Abenteuer ins Konzept. Zu tun: `abenteuer_patagonien_sued` mit der neuen Recherche neu bauen (unter 150 km, also ein Punkt je 100 m), Wegpunkte am Gelände berichtigen, prüfen, Bild erneuern, hochladen.
