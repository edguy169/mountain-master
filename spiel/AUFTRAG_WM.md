# Auftrag World Mode

Stand 24.12.2026. Freigegeben ist nur das Gerüst (WM-G). Die acht Themen folgen, wenn das Gerüst geprüft ist und die Fehler aus RED 2 behoben sind. Plan: `konzept/Codingplan_World_Mode_v5.md`.

## Regeln für alle

- Es gelten `REGELN.md` und der Abschnitt „Tempo und Speicher von Anfang an“ im Coding-Plan des Prototyps. Gerechnet wird nur, wer am Berg ist oder gerade etwas entscheidet (P117). Jahresdinge haben ihren eigenen Anlass, nicht alle am 1. Januar (P343).
- Jeder ändert nur seinen Ordner. Was man von anderen braucht, geht über die Anschlüsse des Gerüsts. Fehlt dort etwas, kommt es in `spiel/WM_ANFRAGEN.md` (wer braucht was von wem), und man baut mit einem Platzhalter weiter. Nach jedem Paket: Stand holen, Anfragen lesen, eigene beantworten, Platzhalter tauschen.
- Fehlt eine Regel im Konzept, wird sie sinnvoll ergänzt, im Code als ANNAHME markiert und im Bericht als Frage mit Vorschlag vorgelegt. Nicht anhalten.
- Vorlagen in `verfahren/spiel/` sind die Probe. Gleiche Würfel, gleiches Ergebnis.
- Zahlen kommen aus `daten/`, neue Texte auf Englisch in `spiel/texte/`, unter dem eigenen Wortanfang.
- Der Prototyp bleibt immer spielbar, so wie er ist.

## WM-G Gerüst (samt WM0.1 Kalender)

Ziel: Acht Chats können danach gleichzeitig bauen, ohne aufeinander zu warten.

1. **Überblick zuerst.** Coding-Plan World Mode und die Abschnitte im Konzept lesen, auf die er verweist, so weit es für die Anschlüsse nötig ist. Dann in `spiel/WM_GERUEST.md` festlegen: Welches Thema besitzt welche Angaben, was fragt es andere, was meldet es.
2. **Kalender (WM0.1)** nach P77, P78, P11, P246: Tage, Wochenplan, Jahreszeiten, Übergang zwischen Zuhause, Reise und Berg. Am Berg übernimmt der vorhandene Kern (S4d, S4e) und gibt danach zurück.
3. **Vormerkliste.** Jeder kann etwas auf einen Tag legen (Geburtstag, Frist, Reise, Kursende). Ein Tag kostet nur, was an ihm fällig ist.
4. **Welt und Leute.** Ein gemeinsamer Bestand mit bis zu 2.000 Leuten, aufgebaut auf dem vorhandenen Kletterer. Jedes Thema hängt seine eigenen Angaben je Person an, ohne die der anderen zu ändern.
5. **Anschlüsse** für alle acht Themen in `spiel/kern/Karriere/Anschluss/`, jeder mit einem einfachen Platzhalter, der glaubwürdige feste Werte liefert (zum Beispiel Lohn je Land, Vertrauen 50, Ansehen aus `startansehen_1963.json`).
6. **Meldungen.** Ein Weg, auf dem jedes Thema sagt, was passiert ist (Gipfel, Tod, Hochzeit, Vertrag), und andere darauf reagieren. Daraus werden später Chronik, News und Post.
7. **Spielstand** mit einem eigenen, einzeln versionierten Teil je Thema. Neue Teile dürfen alte Stände nicht kaputt machen.
8. **Welt ohne Spieler.** Ein Lauf 1963 bis 1965 mit Platzhaltern, dazu die Tempoprüfung mit 1.000 Leuten (ruhige Woche und Hochsommer, zusammen unter 2 Sekunden) und die Prüfung, dass der Spielstand nicht mit der Zeit wächst. Diese Prüfungen benutzen später alle.
9. **Seiten.** Die Entwürfe in `oberflaeche/` für Zuhause, Planung, Welt und Archiv an leere, aber richtige Schnittstellen anschließen, soweit S6 das nicht berührt. `kern/Seiten` und `spiel/oberflaeche/` gehören noch S6, dort nur neue Dateien anlegen.

Am Prototyp nichts ändern außer kleinen Anschlüssen. RED prüft gerade einen festen Stand, S8 baut Abenteuer, S6 die Seiten.

**Fertig heißt:** `WM_GERUEST.md` erklärt auf höchstens vier Seiten, wie ein Thema gebaut und angeschlossen wird, mit einem kleinen Beispiel im Code. Der Lauf bis 1965 geht durch, speichert und lädt gleich, und das Tempo stimmt. Bericht `spiel/BERICHT_WM_G.md`.

## WM-E Etappenblätter und ferne Touren (freigegeben am 24.12.2026)

Entschieden vom Auftraggeber (P345). Konzept: P93, P116, P117, P122, P167, P219, P222, P95, Zustandsblatt (P2). Vorlage: `verfahren/spiel/etappen_probe.py`.

**Worum es geht.** Heute rechnet das Spiel auch ferne Touren auf der vollen Karte. Das ist für 1.000 Leute viel zu langsam und würde ständig Karten laden. Künftig brauchen ferne Touren die Karte nie.

1. **Werkzeug.** Ein Programm geht einmal über jede fertige Karte (Kartenprojekt und alle, die noch kommen) und schreibt je Karte ein Etappenblatt nach `daten/etappen/`. Es benutzt den Kern des Spiels selbst, damit Zeiten und Chancen dieselben sind. Fertige Karten werden nicht geändert. Neue Karten: ein Befehl je Karte, kurz genug für eine Nacht mit 300 Karten.
2. **Inhalt, fest.** Stücke von rund 100 m mit Länge, Höhenmetern, Höhe, Steilheit, Himmelsrichtung, Fels, Eis, Haken, Boden, Gefahren mit allem, was ihre Chance nach Wetter, Uhrzeit und Jahr bestimmt, Rissgröße oder was sonst für Sichern und Abseilen zählt, Schlafplatz. Dazu die Einteilung in Etappen nach P167. Routen sind Listen von Stücken. Teilen sich zwei Routen ein Stück der Wand, benutzen sie dasselbe Stück.
3. **Mögliche neue Linien** (P222): je Berg alle sinnvollen Linien vom Planer suchen, lieber zu viele als zu wenige, in vielen Schwierigkeiten, auch kurze, die in der Wand enden (P340), und Verbindungen. Sie gelten als unbekannt, bis jemand sie klettert. Dazu, was man von welcher Route aus sieht (P222).
4. **Zustand, veränderlich,** gehört in den Spielstand: welche Routen es gibt, wer sie kennt, Haken, Fixseile, Lager, Spur. Schnee und Wetter kommen vom Tag. Nur Abweichungen speichern.
5. **Neue Routen im Spiel.** Klettert der Spieler oder jemand in seiner Nähe eine neue Linie, entsteht ihr Blatt sofort aus der geladenen Karte und kommt in den Spielstand. Klettert jemand weit weg eine mögliche Linie, wird sie zur Route mit Name, Jahr und Erstbegeher.
6. **Ferne Tour rechnen.** Ein Wurf je Etappe mit der zusammengerechneten Chance. Körperwerte laufen mit. Passiert etwas, wird mit den 100-Meter-Stücken genau weitergerechnet, ohne Karte, mit denselben Tabellen für Unfall, Verletzung, Hilfe und Umkehr. Lernpunkte nach P95. Kommt der Spieler dazu, gilt, was bis dahin passiert ist, der Rest läuft auf der Karte weiter (P116).
7. **Auch Expeditionen** weit weg: Lager und Dauer beim Start geplant, danach Ergebnis je Etappe.
8. **Gleichheitstest** (P122). Dieselben Touren beide Arten, an Eiger, Yosemite, Everest, Mont Blanc und Wadi Rum: Gipfel, Dauer, Tote, schwere Verletzungen, schwere Erfrierungen. Abweichung höchstens 5 % bei genug Läufen, sonst wird die ferne Rechnung angepasst, nie die beim Spieler.
9. **Tempo.** 300 ferne Touren in einer Woche unter 0,5 Sekunden, keine Datei während der Rechnung, alle Blätter beim Start zusammen unter 1 Sekunde geladen, Größe je Blatt im Bericht.

Ordner `spiel/kern/Karriere/Fern/`, Prüfungen `spiel/kern.tests/Karriere/Fern/`. Das Gerüst (WM-G) entsteht gleichzeitig in `kern/Karriere/`, Anschlüsse dort benutzen und Wünsche in `spiel/WM_ANFRAGEN.md` eintragen. Bericht `spiel/BERICHT_WM_E.md`.

## Abnahme WM-G (24.12.2026)

Das Gerüst ist angenommen. Die sechs Fragen gelten wie vorgeschlagen. Getrennte Spielstände für Karriere und einzelne Touren baut Thema 8. Die acht Themen starten nach den Korrekturen aus RED 2.

## Berichtigung zu WM-G, getrennte Spielstände (24.12.2026, vom Auftraggeber)

Frage 6 im Bericht ist anders entschieden als vorgeschlagen. **Einzelne Touren (Expeditionsmodus) und Karriere haben nichts miteinander zu tun.** Jeder Spielstand ist entweder eine Tour oder eine Karriere, nie beides. Das gilt sofort und wird nicht auf Thema 8 verschoben.

- Eine neue Tour im Menü legt einen eigenen Spielstand an und berührt keine Karriere. Umgekehrt genauso. Beides darf beliebig oft nebeneinander liegen.
- Der Spielstand nennt seine Art. Laden öffnet den passenden Modus, die Liste zeigt die Art an. Speichern von selbst, Sicherung und Kopien laufen je Spielstand.
- Im Speicher ist immer nur einer geladen. Die Karriere läuft nicht im Hintergrund mit, wenn man eine Tour spielt. Wechselt man, wird der andere vorher gespeichert.
- Eine Tour innerhalb der Karriere läuft über denselben Kern am Berg, gehört aber zur Karriere und zu ihrem Spielstand.
- Alte Spielstände des Prototyps gelten als Tour und laden weiter.

**Aus FIX-5c (24.12.2026):** Die Prüfung der Textschlüssel ist seit `1affe45` rot, sie hält `felder.mmf` und `nachbarn.mmn` für Schlüssel ohne Text.
