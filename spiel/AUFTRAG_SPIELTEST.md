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

## Teil B, Rest (31.12.2026, freigegeben, Chat S4e)

Abnahme: Was im Bericht als gebaut steht, ist in Ordnung. Der Auftrag ist aber nicht fertig, vor allem zwei Punkte, die dem Auftraggeber am wichtigsten sind (14 und 7). Fragen 1 bis 3 wie vorgeschlagen. Reihenfolge:

1. **14 fertig.** Fehlt noch: warum es hinuntergeht, was morgen kommt, Abendbericht (heute gemacht, jetzt fertig, noch zu tun), im Lager oder am Ende der Seile die Möglichkeiten, die dort Sinn haben (Last ablegen, Zelt aufbauen, hier schlafen, weiter Seile legen, hinunter). Alle Buchstaben a bis f der Merkliste einzeln abhaken.
2. **34.** Nach getaner Arbeit den Tag nutzen, Knopf „Weiterarbeiten“ vor dem Abstieg. Beim Vorspulen macht es die Figur von selbst, wenn Licht, Kraft und Wetter reichen, ebenso die anderen Teams.
3. **7 fertig.** Lager auf der Karte setzen, verschieben, weglassen (die Karte in 3D hat S6 gebaut, Wegpunkte sind da). Anpassungsrunden sehen, ändern, weglassen, und „What now?“ schlägt sie Tag für Tag vor. Gilt genauso für Alpinstil und allein.
4. **E8 richtig.** Gipfel, Route und Beides wirken gleich, das ist falsch. Die Regel steht schon im Konzept, P183, „Gipfel und Route sind zwei Ziele“, samt Tabelle, wann einer die Route wechselt. Keine neue Regel nötig. Zeile dazu in `ZAHLEN_OFFEN.md` streichen.
5. **Wer leitet.** Im Team wählbar. Vorgabe bleibt der Spieler. Ist es ein anderer, gelten Auftrag ablehnen, heimgehen, für den Gipfel melden und Krankheit verschweigen wirklich im Spiel, einmal über die Knöpfe durchgespielt.
6. **4 fertig.** Nach Gipfel oder Abbruch immer zurück ins Basislager und fragen, auch ohne Lager und bei Eintagestouren: noch ein Ziel in der Gegend, andere Route, noch einmal mit anderen, nach Hause. Der Bericht zählt alle Ziele.
7. **8 fertig.** Am Gipfel den Weg hinunter noch ändern, und die Wahl auch bei Expeditionen.
8. **Notruf.** Rufe fremder Gruppen erreichen eine Expedition und halten das Vorspulen an, wenn Funk da ist oder man sie hört.
9. **E11.** Gruppe ohne Chef plant gemeinsam (P179, P182, `Leiten/Gruppenplan.cs` gibt es schon).
10. **Festsitzen in hohen Lagern (P61).** Zuerst schickt der Leiter die Leute zum Ausruhen hinunter, dann die Regel einschalten, wie in `BERICHT_FIX12.md` beschrieben. Vorher und nachher messen. Ist der Everest danach noch deutlich schlechter, ausgeschaltet lassen und in den Bericht.
11. **Eiger zu zweit:** Der Bericht nennt eine eigene Linie statt der Route von 1938. Ursache finden.
12. **10, ohne festen Berg losziehen, zuletzt.** Die Seite „Wo und wann“ gehört bis zur Abgabe S6 (Teil C). Ist S6 noch dran, nur den Kern bauen und die Seite danach.

35 Nachzug und Hängematte: nur nachsehen, ob beides in der Wand wirklich benutzt wird. Wenn nicht, in den Bericht.

**Fertig heißt:** Keine Tabelle „noch offen“ mehr. Bericht `spiel/BERICHT_SPIELTEST2_B.md` ergänzen, je Punkt, wo der Spieler es sieht, und ein Bild.

## Teil D, Alter und Anzeige der Lawinen (Chat S6, 31.12.2026)

Teil C ist geprüft und angenommen, die Fragen 1, 3, 4 und 5 wie vorgeschlagen. Frage 2 ist anders entschieden:

1. **Alter bis 80.** Entscheidung des Auftraggebers: 40 als Grenze ist falsch, es gibt genug erfolgreiche Alpinisten darüber. Bei einer einzelnen Tour und Expedition im Prototyp geht das Alter der eigenen Figur, der selbst erstellten Leute und der Leute aus Vorlagen bis 80. Dort enden auch die Tabellen in `daten/koerper.json` (`alter`, `alter_hoechstens`).
   - Die Mindestalter bleiben. Punkte über 40 wie in der Spalte „ab 27“. Keine neuen Zahlen.
   - Der Körper lässt nach den vorhandenen Tabellen nach (Erholung, Höchstwerte für Kraft, Ausdauer, steile Wand, Frontzacken). Prüfen, dass das auf der Tour wirklich zählt, mit derselben Figur mit 30, 60 und 80.
   - Senkt das Alter einen Höchstwert, sieht der Spieler das beim Anlegen am Wert selbst.
   - Gewürfelte Teams und die Zufallswahl der eigenen Figur bleiben bei höchstens 40, damit nicht plötzlich lauter Alte dastehen. Wählen kann man alles.
   - Karriere bleibt bei 18 bis 23. Hochträger bleiben, wie sie sind. Das Gesicht passt zum Alter (gibt es schon), mit 45, 60 und 80 ansehen.
2. **Anzeige der Lawinen und Beben (L7).** `spiel/AUFTRAG_LAWINEN.md`, Abschnitt L7, mit L5 Punkt 8. Übernimmt S6 statt S4e. Was der Kern liefert, steht in `spiel/BERICHT_LAWINEN.md` und `spiel/BRUECKE.md`.

S4e arbeitet noch an Teil B, Punkt 11 und 12. Die Seite „Wo und wann“ gehört ab jetzt S4e.

**Fertig heißt:** Beide Punkte über die echten Knöpfe durchgespielt, je ein Bild, Bericht `spiel/BERICHT_SPIELTEST2_D.md`.
