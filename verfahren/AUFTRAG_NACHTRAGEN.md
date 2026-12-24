# Auftrag Schritt 4d: Routen nachtragen ohne Neubau

Stand 24.12.2026. Freigegeben vom Auftraggeber. Kommt nur eine Route dazu, fällt weg oder wird berichtigt, soll die Karte nicht mehr neu gebaut werden.

## Was zu tun ist

1. **Programm `verfahren/routen_nachtragen.py NN`.** Es liest die fertige Karte und die Recherche, findet selbst, welche Routen neu, geändert oder weggefallen sind, und ändert nur diese.
   - Der Verlauf geht über die vorhandenen Felder. Werte ändern sich nur dort, wo die Route läuft und die Recherche es verlangt.
   - Ein Feld wird nur geteilt, wenn es sein muss (ein Abschnitt mit anderem Wert beginnt, oder zwei Routen liegen mindestens einen Punkt auseinander). Neue Felder bekommen neue Nummern am Ende, **alle alten Nummern bleiben**, denn Spielstände und Linien hängen daran.
   - Nachbarn, Bilder von vorn und Netze nur an den geänderten Stellen anpassen.
   - Danach nur die betroffenen Wände prüfen (keine Wand zu leicht, Formregeln, P336). Einmal am Ende laufen beide Prüfungen ganz.
   - Zweimal hintereinander gestartet ändert es beim zweiten Mal nichts.
2. **Erste Anwendung El Capitan.** Die Recherche hat dort jetzt 80 Einträge, 53 neue mit Verlauf. Vor dem Einbauen den zweiten Test nach P319 machen (Schritt 4b): Linien suchen lassen, speichern und hochladen, dann vergleichen. Die Karte darf bis dahin keine der neuen Routen kennen. Danach alle mit Verlauf einbauen, die nur mit Namen bleiben im Datensatz ohne Linie. Fehlen bei einem Eintrag `LEICHTESTER_WEG` und `ABSTIEG`, bleiben die vorhandenen Verweise der Karte.
3. **Zwei Fehler gleich mit beheben.** Eiger-Nordwand, schwerste Stelle im Eis ist 6 (Konzept, Tabelle der Vergleichsrouten), in der Karte steht 5. Mittellegigrat Eis 2 statt 3. The Nose hat an einer Stelle „kaum Risse“, bei A2 sind es höchstens dünne Risse (`spiel/EICHEN.md`, L2), das an allen Routen am El Capitan prüfen. Die übrigen Vergleichsrouten der Tabelle, die in den beiden Karten liegen, ebenso vergleichen.
4. **Harlin-Direttissima.** Sie weicht 189 m von der Senkrechten unter dem Gipfel ab, erlaubt sind 171 m. Mit der Recherche vergleichen und nur berichtigen, wenn die Quellen eine geradere Linie zeigen.
5. **Heller, zackiger Streifen am Fuß der rechten Wand am El Capitan** in der 3D-Ansicht (`beispielbilder/schritt_4c/Steiles_Gelaende_ElCapitan_vorher_nachher_v1.jpg`). Nachsehen, ob das Netz dort neben dem Gelände liegt, und beheben, wenn es nur die Ansicht betrifft.

6. **Wechten am Eiger, Nord und Süd vertauscht (Nachtrag 14:10 Uhr).** Beim Everest fiel auf, dass `gefahren.py` den Abbruch einer Wechte auf der falschen Seite des Grats suchte. Im Programm ist es seit 14:10 Uhr berichtigt. In den fertigen Karten nur die Werte neu rechnen, die daran hängen (was unter einer Wechte liegt), und je Feld nachtragen, ohne die Karte neu zu bauen. Im Bericht steht, wie viele Felder und Routen sich dadurch ändern.

## Regeln

Wie in `verfahren/AUFTRAG_SPEICHER.md`. Nicht von sich aus anhalten, Fragen mit Vorschlag in den Bericht. Wandnetze bleiben bei 4 m. Fertig heißt, beide Prüfungen sagen bei Yosemite und Eiger ja, die Prüfungen im Spiel sind grün, `STAND.md` ist gepflegt und alles ist oben. Im Bericht stehen Zeit je Nachtrag, neue Felder, geänderte Felder und das Ergebnis des zweiten Tests.
