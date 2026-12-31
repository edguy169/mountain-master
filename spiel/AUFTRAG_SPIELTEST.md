# Auftrag SPIELTEST-1, Funde aus dem ersten Spielen (26.12.2026, freigegeben, Chat S6)

Der Auftraggeber hat die Vorabversion unter Windows gespielt, The Nose 1968, allein, Stil „On our own“. Vorher lesen: P323 (eine Tour im Prototyp), P171 (erkunden), P325 (Seiten), P346 (Pendel) im Konzept, `spiel/BRUECKE.md`.

**Schon erledigt vom Betreuer, nicht noch einmal machen:** eigener Dateiserver für das Fenster (`spiel/kern/Daten/Dateiserver.cs`), „New career“ ausgeblendet (`MM_KARRIERE=1` zeigt es), allein mit Lagern zählt die Arbeit am Weg wieder und wird vorgeschlagen.

1. **Zeichnung für große Wände.** The Nose sieht auf der Seite Expedition aus wie ein Schneeberg mit schrägem Hang. Bei einer steilen Wand zeigt das Bild stattdessen die Wand von vorn: die Linie senkrecht hinauf, die Bänder und Schlafplätze mit Namen und Höhe, was fertig ist und was fehlt, Fixseile, wo man selbst und die anderen gerade sind. Ab wann eine Wand steil genug ist, kommt aus der Karte (Neigung der Linie), nicht aus einer Liste von Bergen. Schneeberge bleiben, wie sie sind. In einer Wand heißen die Lager wie ihr Band, wenn es einen Namen hat (zum Beispiel El Cap Tower), sonst wie bisher, und es stehen dort keine Zelte als Zeichen.
2. **Was ist heute zu tun, und warum.** Er wusste nicht, dass er Material ins Lager 1 tragen muss.
   - „What now?“ nennt neben der Aufgabe den Grund mit Zahlen, zum Beispiel was im nächsten Lager noch fehlt (Kilo Material, Tage Essen) und wie viele Gänge das etwa sind.
   - Ist nichts zu tun, steht dort, warum (Sturm, Pause, warten auf gutes Wetter und bis wann ungefähr), nie nur „Nothing needs you right now“.
   - Beim Plan steht der ganze Ablauf kurz: Weg vorbereiten, Lager füllen, hinaufziehen, Gipfel, und wo man gerade steht.
   - Alles kommt aus dem Planer (`Vorschlag`, `Fehlt`), die Seite rechnet nichts selbst.
3. **Packliste erklärt sich.** Gepackt wird schon nach dem Vorschlag des Planers, aber das steht nirgends.
   - Oben steht, dass die eigene Figur für diese Route gepackt hat. Nimmt man etwas Nötiges heraus, wird es als fehlend gezeigt, mit einem Satz, wofür man es braucht.
   - Zeigt man auf ein Teil, steht dort, wofür es auf dieser Route gut ist.
   - Mit Lagern sieht man auch, was für die Lager bereitliegt (Material, Essen, Fixseile) und wie viel davon wohin soll.
   - Kein kleiner Zusatztext unter jedem Teil.
4. **Ohne Route anfangen.** Bei „Route“ kommt eine Wahl dazu, „erst ansehen“. Dann beginnt die Tour am Ausgangspunkt des Bergs, ohne Linie. Dort geht alles, was P323 sagt: warten, mit dem Fernglas schauen, erkunden, in 3D ansehen, eine Linie malen, sich eine vorschlagen lassen oder eine bekannte Route nehmen. Erst mit der Linie wird fertig gepackt und das Lager geplant, dann geht es los. Was man vorher gesehen hat, bleibt.
5. **Route am Ausgangspunkt wechseln.** Auf der Seite Planung lässt sich die Route nur unterwegs ändern. Nach P323 geht es auch vorher am Ausgangspunkt und im Basislager, solange noch nichts am Berg steht. Steht schon etwas, gilt der Umbau aus P171.
6. **The Nose frei.** Wer „Free climbing“ wählt, pendelt trotzdem, und danach ist die Tour nicht mehr frei (`Hinuebergependelt`). Frei ging sie 1993 über eine Umgehung der Pendel. Regel: Wer frei klettern will, nimmt an einem Pendel zuerst eine Umgehung, wenn die Karte eine Route oder ein kletterbares Stück daneben hat. Gibt es keine, sagt es schon die Routenwahl deutlich, bevor man losgeht („geht frei nicht, hier muss man pendeln“), nicht erst hinterher. Die Umgehung an der Nose trägt G1 in die Karte ein, bis dahin an einer erfundenen kleinen Wand prüfen.
7. **3D-Ansicht beim Laden.** Während die Karte lädt, sieht man, dass etwas vorangeht (Anteil), und die Linie der Route ist schon da, bevor alle Feinheiten geladen sind. Dauert es länger als 20 Sekunden oder klappt es nicht, steht dort der Grund.

**Prüfen.** Den Spielstand des Auftraggebers nachspielen: The Nose, November 1968, einer allein, „On our own“, frei. Er muss ohne fremde Hilfe von Tag 1 bis oben oder bis zum Abbruch kommen, und auf jeder Seite muss klar sein, was als Nächstes dran ist. Dasselbe zu zweit und am Everest, dazu ein Bild je geänderter Seite nach `spiel/fotos/`.

**Fertig heißt:** Bericht `spiel/BERICHT_SPIELTEST1.md`, je Punkt ein Satz, wo der Spieler es sieht, und das Bild dazu. Betroffene Prüfungen und Proben grün, `durchklicken` grün.


# Auftrag SPIELTEST-2, nächste Version des Prototyps (31.12.2026, freigegeben)

Der Auftraggeber hat die nächste Version freigegeben. Die Punkte stehen mit allen Einzelheiten in `spiel/MERKLISTE_NAECHSTE_VERSION.md`, die Nummern unten sind die dortigen. Vorher die Zeilen dort ganz lesen, dazu die genannten Stellen im Konzept.

| Teil | Chat | Punkte | Eigene Dateien |
|---|---|---|---|
| A Malen und 3D-Ansicht | S6 | 12, 5, 6, 17, 3, 13, 15 | `ansicht/`, `Bergansicht*.cs`, `berg3d.js`, `Linienplaner` |
| B Expedition und Ablauf | S4e | 4, 14, 7, 18a und 18c, Auswahl von Funk und Wetterbericht, 10, 8 | `kern/Leiten`, `SpielwerteExpedition`, `SpielwerteTour`, `SpielwerteWand`, Seiten Planung, Expedition, Am Berg |
| C Kleinere Seiten | S6, nach A | 1, 2, 11, 16, 19, 18b (Tour auf Zeit, S7.4) | Neue Figur, Wo und wann, Bericht. 16 erst nach FIX-11 |

Reihenfolge innerhalb eines Teils wie in der Tabelle.

**Grenze zwischen A und B.** Verlegte Seile, Lager und Lasten in der 3D-Karte zeichnet A, im Bild der Wand B. Braucht einer etwas vom anderen, eine Zeile an das Ende von `spiel/BRUECKE.md`.

**Keine neuen Zahlen (Auftraggeber, 31.12.2026).** Vorhandene Werte aus Konzept und `daten/` nehmen. Fehlt einer, mit dem nächstliegenden vorhandenen weiterbauen und in `spiel/ZAHLEN_OFFEN.md` eintragen (wo, was im Spiel damit passiert, Vorschlag). Entschieden wird am Schluss für alles zusammen. An Gipfelzahlen und Toten darf sich nichts verschieben.

**Nicht in diesem Auftrag:** Bilder aller Berge (9), berühmte Stellen und Bänder. Sie hängen am Neurechnen der Karten.

**Prüfen.** Jeder Punkt wird über die echten Knöpfe durchgespielt, an El Capitan, Eiger-Nordwand und Everest, nicht nur im Code gelesen. Regeln, die keine Seite je einschaltet, gelten als nicht gebaut. Berichte `spiel/BERICHT_SPIELTEST2_A.md`, `_B.md`, `_C.md`.

**Nachtrag zu Teil B (31.12.2026, S4e),** Funde aus `spiel/BERICHT_RED_E.md`: E9 gehört zu Punkt 7 (Lager und Reserve selbst bestimmen). Danach E8 (beim Planen wählen, worum es geht: Gipfel, Route, beides, egal, P183), E3 (Auftrag des Leiters ablehnen hat Folgen, P68), E6 (als Mitglied heimgehen), E7 (Spieler entscheidet selbst, ob er eine Krankheit verschweigt, P175), E11 (Gruppe ohne Chef plant gemeinsam, P179, P182) und `Expedition.Notruf` (Vorspulen hält bei einem Notruf an).

E10 (Anmarsch und Rückmarsch) wird bei der einzelnen Tour nicht angeschlossen, sie beginnt am Ausgangspunkt (P323). In der Karriere gehört es zum Thema Expeditionen.

**Ergänzt am 31.12.2026:** Punkte 20 bis 37 der Merkliste (zweites Spielen des Auftraggebers) gehören dazu, der Teil steht dort in der letzten Spalte. „Regeln“ macht FIX-12 mit, „Texte“ wird ein eigener Auftrag nach `spiel/TEXTREGELN.md`. Jeden Fehler zuerst nachspielen.

**Endgültige Reihenfolge (31.12.2026, ersetzt die Reihenfolge oben).**

- **Teil A, S6:** 33, 12, 5, 6, 17, 3, 13, 26, 29, 15. Dazu Fixseile, Lager und Lasten in der 3D-Karte.
- **Teil B, S4e:** erst die Fehler 22, 24, 31, 25, 27, 32 (Abseilgerät), dann 4, 14, 34, 36 (Anzeige), 39, 35, 7 mit E9, 18a, 18c, Funk und Wetterbericht, 28, 10, 8, danach E8, E3, E6, E7, E11 und `Expedition.Notruf`.
- **Teil C, S6, später:** 1, 2, 11, 16, 19, 18b, 37.

Punkt 28 (vorher mit Seil erkunden) und 39 (Namen und Auswahl der Stile) hängen zusammen, denn Free solo wird ein Schalter für den Versuch.

**Kein Paket (Auftraggeber, 31.12.2026).** Es reicht, wenn der Code auf `main` fertig und geprüft ist. Er spielt erst nach der nächsten Eichrunde, dann baut der Betreuer das Paket.

## Teil C, freigegeben am 31.12.2026 (Chat S6)

Zuerst drei Reste aus Teil A, gefunden bei der Abnahme an den Bildern:

- **Rand am Everest:** Oben links endet die Karte mit einer harten, eckigen Kante im Dunst (`spieltest2_rand_everest_2.jpg`). Er soll weich verschwinden, auch beim Malen.
- **Umweg um eine Zone:** „Around the right, 11,260 m more“ ist kein Vorschlag. Ist ein Weg unsinnig lang, sagt die Figur in einem Satz, dass es dort nicht sinnvoll geht. Grenze aus einer vorhandenen Regel für Umwege nehmen, sonst `ZAHLEN_OFFEN.md`.
- **Wand von vorn am Eiger:** Am oberen Ende der Linie ist über die Hälfte des Bilds leer (`spieltest2_eiger_wand_oben.jpg`). Der Berg soll das Bild füllen, das Ende der Linie bleibt sichtbar.

Danach die Punkte der Merkliste in dieser Reihenfolge: 1 (Listen zum Aufklappen), 2 (Alter der eigenen Figur bei einer einzelnen Tour), 11 (Geschlecht gleich sichtbar), 16 (eigene Route benennen, FIX-11 ist fertig), 37 (Spielstände mit lesbarem Namen, Knopf öffnet den Ordner), 19 (Firmengruppen am Berg und in 3D sehen), 18b (Tour auf Zeit).

S4e arbeitet noch an Planung, Expedition und Am Berg. Dort nichts ändern, was gebraucht wird, kommt ans Ende von `spiel/BRUECKE.md`. Bericht `spiel/BERICHT_SPIELTEST2_C.md`.
