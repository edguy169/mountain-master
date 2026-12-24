# Auftrag Karten für das Grundspiel

Stand 24.12.2026. Freigegeben vom Auftraggeber. Von den 47 Karten des Grundspiels (P329) fehlen noch 41. Welche ein Chat baut, steht im Prompt.

| Auftrag | Karten | Muster |
|---|---|---|
| G1 | 3.1 Mont Blanc | Eiger |
| G2 | 3.4 Matterhorn, 3.5 Weissmies | Eiger |
| G3 | 27.1 Écrins, 3.3 Blüemlisalp, 30.1 Gran Paradiso | Eiger |
| G4 | 18.2 Großglockner und Zillertal, 18.1 Wildspitze und Stubai | Eiger |
| G5 | 25.1 Bernina und Bergell, 24.1 Ortler, Adamello, Brenta | Eiger. Die Brenta ist Kalk, siehe unten |
| G6 | 5.2 Tuolumne und Incredible Hulk, 33.1 Temple Crag, 34.1 Mount Whitney | Yosemite |
| G7 | Absätze an den Türmen von 6.1 berichtigen, dann 13.1 Torres del Paine. Macht der Patagonien-Chat | Patagonien |
| G8 | Ränder der Felsen in 39.1 berichtigen, dann 183.1 Eldorado und Flatirons, 187.1 Joshua Tree, 166.1 Tahquitz, 77.1 Front Range. Macht der Fränkische-Chat | Fränkische Schweiz, Front Range wie Yosemite |
| G9 | 10.1 Denali, 11.1 Mount Deborah, 12.1 Mount Russell. Macht der Cotopaxi-Chat | Everest-Gegend (`verfahren/landschaft/khumbu/`) |
| später | Kalkalpen und Marmolada, wenn die Dolomiten fertig sind. Himalaya und Karakorum baut der Betreuer | |

## Zuerst lesen

`CLAUDE.md`, `REGELN.md`, `STAND.md` (Abschnitt Schritt 4c), `FORMAT.md`, `verfahren/BAUPLAN.md`, dann in `verfahren/AUFTRAG_MUSTERKARTEN.md` die Abschnitte „Eigenes Bauprogramm“, „Bauen“, „Regeln“ und „Fertig heißt“. Sie gelten hier genauso. Danach nur die Recherche der eigenen Karten.

## Was hier anders ist

1. **Karten kommen in das eigene Projekt `edguy169/mountain-master-maps`.** Das gleich am Anfang mit dazuholen (mit Schreibrecht). Gebaut wird wie immer nach `massive/`, die fertige Karte wird dann in das Kartenprojekt kopiert und dort hochgeladen, samt ihrem Eintrag in `index.json`. In `mountain-master` wird **nichts unter `massive/`** hochgeladen, nur Konfig, eigenes Bauprogramm, Bilder, Bericht und `STAND.md`.
2. **Eine Karte nach der anderen.** Ist eine fertig und oben, sofort mit der nächsten weiter.
3. **Das Bauprogramm soll reichen.** Es ist an Eiger und Yosemite erprobt. Muss trotzdem etwas geändert werden, dann nur in der eigenen Kopie `verfahren/landschaft/<auftrag>/` mit `AENDERUNGEN.md`. Ohne Änderung keine Kopie anlegen.
4. **Höhendaten.** In `REGELN.md` Abschnitt Daten stehen die Landesämter. Nimm für jede Seite der Grenze die besten freien Daten, gleiche sie an der Grenze aneinander an und prüf, dass dort keine Stufe entsteht.
5. **Nummern.** Die Nummer der Karte (`massiv_NN`) kommt aus `massivliste` in `daten/karten.json`. Teilen sich mehrere Stücke eine alte Nummer, bekommt jedes seine eigene Konfig mit Stücknummer im Ordnernamen, zum Beispiel `massiv_07_matterhorn`. Vor dem Bau in `massive/index.json` und im Kartenprojekt nachsehen, dass nichts doppelt ist.
6. **Nachbarn.** Grenzt die Karte an eine fertige, müssen Rand und Höhen genau zusammenpassen (P312). 3.3 grenzt an den Eiger (3.2).
7. **Brenta (24.1).** Kalkwände mit Bändern gibt es als Muster erst mit den Dolomiten. Diese Karte deshalb als letzte bauen und vorher nachsehen, ob `verfahren/landschaft/dolomiten/` schon etwas Brauchbares hat.
8. **Vergleichsrouten.** Die Tabelle im Konzept („Vergleich mit echten Routen“, suche nach „Walkerpfeiler“) nennt Sollwerte für viele berühmte Routen. Liegt eine in der Karte, muss ihre schwerste Stelle stimmen.
9. **Gefahr gegen die Wirklichkeit.** Berühmte gefährliche Stellen wie das Couloir du Goûter müssen gefährlich sein, beliebte Normalwege und sonnige Granitwände meist nicht.

## G7, Türme (24.12.2026)

- **Absätze.** Am Fuß und an den Scharten der Türme stehen waagrechte, gezackte Schneebretter, die in der Luft enden (Bild `Fitz_Roy_Ostseite_3D_v1.jpg`). Der Übergang vom Turm zum Gelände soll schräg und unregelmäßig sein, mit Schnee nur, wo er liegen bleibt. Das kommt in das Programm für Türme, damit es auch für Torres del Paine und spätere Nadeln stimmt. Fitz Roy und Cerro Torre damit neu ausgeben, beide Prüfungen und neue Bilder.
- **Entschieden.** Torre Egger bleibt bei 2.685 m, bis eine zweite Quelle etwas anderes sagt. Die Höhen mit 2 m werden nicht benutzt. Größe des Stücks bleibt. Mermoz, Piergiorgio und Guillaumet bleiben wie gebaut.
- **Danach 13.1 Torres del Paine** mit demselben Programm.

## G8, Klettergärten (24.12.2026)

- **Ränder.** An den Felsen von 39.1 stehen grobe, spitze Dreiecke des Geländes neben und vor der feinen Wand (Krottenseer Turm, Waldkopf, Weißenstein, Bild `felsen_3d.jpg`), dazu gezackte Lücken am Wandfuß. Wo ein Wandnetz steht, darf das grobe Gelände nicht herausschauen, und Netz und Gelände schließen ohne Lücke an. Lösen in der Ausgabe der Karte. Geht es nur in der Ansicht, dann in `ansicht/app.js` mit S6 abstimmen (kleine Änderung, sofort hochladen).
- **Entschieden.** Die Wege zwischen den Felsen bleiben. Zuerst wird nach einem Laserscan mit 1 m gesucht, nur ohne ihn wird nachgebaut (kommt in `REGELN.md`). Zehn Routen je Fels genügen. Die feine Höhenstufe im Spiel macht S4b.
- **Danach** die vier Karten in den USA, dort zuerst nach Laserhöhen des Landesamts USGS mit 1 m suchen.

## Himalaya und Karakorum (24.12.2026, baut der Betreuer)

Reihenfolge 1.2 Rolwaling und Cho Oyu, 2.2 K2, 2.1 Broad Peak, 9.1 Nanga Parbat, 7.1 Annapurna, 8.1 Dhaulagiri, 127.1 Manaslu, 108.1 Kangchenjunga, 137.1 Shishapangma. Programm `verfahren/landschaft/khumbu/`. Entschieden nach der Everest-Karte: Eisbrüche sind überall auf ganzer Breite schwer, am Eiger wird das nachgesehen. Der Everest-Südostgrat gilt mit Fels 3 und Eis 4. Lawinen zählen in trockenen Klettermonaten in der Anzeige halb, bis geeicht ist. Lager am Rand der Karte sind Anmarsch.

## G9, Alaska (24.12.2026)

Als Erstes das Programm aus `verfahren/landschaft/khumbu/` nach `verfahren/landschaft/g9/` kopieren. Höhen vom Landesamt USGS (IfSAR 5 m), dazu nichts mit Anmeldung. Gewaltige Gletscher, lange Zustiege, Wechten, Kälte. Reihenfolge 10.1, 11.1, 12.1.

## Bericht

`verfahren/berichte/<auftrag>.md`, je Karte Felder, Routen, MB, Bauzeit, Ergebnis beider Prüfungen, Annahmen, Fragen mit Vorschlag, dazu drei Bilder in `beispielbilder/<auftrag>/`.

# Nachtrag vom 24.12.2026, gilt für alle Karten

1. **Lagen aus der Recherche sind geschätzt und oft falsch.** Am Mont Blanc lagen ganze Nordwände auf der Südseite und Hütten 1 bis 3 km daneben, in den Écrins war es ähnlich. Die beiden Prüfungen merken das nicht. Deshalb bei jeder Karte nachsehen, ob jede Route auf der Bergseite liegt, die ihr Name oder ihre Beschreibung nennt, und ob jede Hütte an ihrem Platz steht (Landkarte). Falsche Lagen in der Wegdatei der Karte berichtigen, die Recherche bleibt. Im Bericht steht, wie viele falsch waren.
2. **Steinschlag.** Die Angabe hoch aus der Recherche gilt nur, wo der Fels brüchig heißt, die Stelle eine Rinne ist oder die Gefahr dort eigens beschrieben ist. Sonst zählt die Rechnung aus dem Gelände.
3. **Gemeinsames Bauprogramm.** Es bekommt dafür eine Prüfregel (Himmelsrichtung im Namen gegen die Seite, Hütten gegen die Landkarte), sucht Karten nach dem Ordner statt nach der Nummer und lässt Wanderwege auf Gletschern weg. Damit werden alle fertigen Karten einmal nachgeprüft. Für die französischen Alpen und das Aostatal gelten die Laserhöhen aus G1.

# Abnahme G1, G3, G6 und Ränder der Fränkischen Schweiz

24.12.2026. Mont Blanc, Écrins, Tuolumne und die berichtigte Fränkische Schweiz sind angesehen. Alle Fragen in den Berichten g1, G3 und g6 gelten wie vorgeschlagen.
