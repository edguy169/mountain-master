# Auftrag World Mode

Stand 24.12.2026. Freigegeben ist nur das Gerüst (WM-G). Die acht Themen folgen, wenn das Gerüst geprüft ist und die Fehler aus RED 2 behoben sind. Plan: `konzept/Codingplan_World_Mode_v4.md`.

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
