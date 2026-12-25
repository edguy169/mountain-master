# Auftrag Daten für den World Mode

Stand 24.12.2026, freigegeben. Zwei Chats mit Sonnet, unabhängig voneinander und vom Bau. Es gibt keine Karten zu bauen und keinen Code zu ändern.

**Für beide**

- Quellen lesen, nicht raten. Jeder Eintrag bekommt `herkunft` (belegt, abgeleitet, geschätzt) und bei belegt die Quelle als Adresse. Findet sich nichts, schätzen und so kennzeichnen, nicht anhalten.
- Berühmtes und Wichtiges zuerst. Alle 50 Einträge hochladen.
- Namen echter Menschen nur, wo sie in den vorhandenen Dateien auch stehen. Nichts über lebende Privatleute.
- Vorhandene Dateien erst ändern, wenn das unten steht. Sonst neue Datei anlegen, Form wie die Nachbardateien in `daten/`, danach mit Python laden und auf Lücken und doppelte Kennungen prüfen.

## D1 Berge

1. **Bergwerte (A28).** Jedes Ziel aus `daten/massivliste.json` (ohne die 20 Abenteuer) bekommt eine der Zeilen aus der Tabelle „Berg“ in P127 (`konzept/Konzept_v452.txt`, suche „Weltberühmt, etwa Eiger“): Wert für den Ruhm und Wert fürs Ansehen. Anhaltspunkt sind die Mengen dort (35 weltberühmt, 110 berühmt, 250 bekannt, 300 regional, Rest kaum bekannt). Mindestwerte für 7.000er und Achttausender beachten. Die Werte in `startansehen_1963.json` gelten als Vorschlag und dürfen begründet abweichen. Was berühmt heißt, meint die Zeit um 1963 bis heute, nicht nur heute. Neue Datei `daten/bergwerte.json`, je Ziel eine kurze Begründung. Kein neues Startansehen rechnen, das macht später ein Programm.
2. **Erstbesteigungen (A29).** Für jedes Ziel Jahr und Seilschaft der ersten Besteigung, dazu, ob es Ende 1962 noch frei war. Vergleichen mit dem, was bisher als frei gilt (211 Ziele, die Recherche in `recherche/massiv_*` hilft). Neue Datei `daten/erstbesteigungen.json`, dazu eine Liste der Abweichungen.
3. **Tote bis 1962 (A50, P257).** Für die bekannten Berge und Wände, wie viele Leute dort bis Ende 1962 gestorben sind. Neue Datei `daten/tote_bis_1962.json`.

Bericht `recherche/BERICHT_D1.md`.

## D2 Orte und Wege

1. **Orte (A40).** Längen- und Breitengrad, Land und nächster größerer Ort für alle Gebirge aus `daten/massivliste.json`, alle Wohnorte aus P81 und P82 und rund 15 Häfen und Flugplätze der Expeditionen (Genua, Bombay, Skardu und so weiter) mit Jahr der Eröffnung. Kongur nach China, Thar nach Indien. Neue Datei `daten/orte.json`.
2. **Anmärsche (A39, P74, P171).** Für die übrigen Gebirge mit Anmarsch über einen Tag: Startort, Gehtage mit Trägern und die Jahre neuer Straßen und Flugplätze. In derselben Form wie die vorhandenen Einträge in `daten/anmarsch.json`, dort ergänzen, vorhandene belegte Einträge nicht ändern.
3. **Erstes Dorf (A47, P192).** Für jedes Basislager in `daten/anmarsch.json`, wie viele Gehtage es bis zum ersten bewohnten Dorf sind, mit Name und Höhe. Als Feld `erstes_dorf` im selben Eintrag.

Bericht `recherche/BERICHT_D2.md`.
