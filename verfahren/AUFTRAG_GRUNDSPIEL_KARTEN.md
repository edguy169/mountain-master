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

# Bauprogramm freigegeben, Kalkalpen warten (24.12.2026, 18:55 Uhr)

Die Dolomiten sind fertig. Jetzt entsteht das gemeinsame Bauprogramm (BP), es ist freigegeben. Die Kalkalpen (G10, G11) und der Rest der Welt beginnen erst, wenn es fertig und vom Betreuer geprüft ist.

| Auftrag | Was | Chat |
|---|---|---|
| G10 | Kalkalpen Ost: 15.1 Kaisergebirge, 14.1 Wetterstein und Karwendel, 16.1 Berchtesgadener Alpen, 20.1 Dachstein, 21.1 Gesäuse mit Planspitze, 23.1 Rax | G3 |
| G11 | Kalkalpen West und Süd: 26.1 Alpstein, 32.1 Grigna und Resegone, 28.1 Grand Veymont, 29.1 Dent de Crolles | G6 |
| BP | Gemeinsames Bauprogramm | G1 |

4.1 Marmolada baut der Dolomiten-Chat nach 4.2, wegen des gemeinsamen Randes.

## G10 und G11, Kalkalpen

- Gebaut wird mit dem gemeinsamen Programm in `verfahren/programm/`. Vorher die acht Punkte aus `verfahren/LISTE_KARTEN_WELT.md` („Das muss jede Kopie können“) nachsehen.
- Zuerst die kleinste Karte mit einer berühmten Wand als Probe, beide Prüfungen, Bild ansehen, dann die anderen.
- Kalk ist nicht überall Dolomit. Gelbe Wände und waagrechte Bänder nur, wo es sie gibt. Wetterstein, Kaiser und Alpstein haben oft geneigte Schichten und glatte Platten. Festigkeit je Gebirge, Belege oder Annahme in die Konfig.
- Bessere Höhen: für Österreich, Bayern, die Schweiz, die Lombardei und Frankreich gibt es freie Laserdaten. Die französischen liest das Programm aus `landschaft/g1/`.
- Die beiden Nachträge oben (Bergseiten, Hütten, Steinschlag) gelten von Anfang an.

## BP, gemeinsames Bauprogramm

**Ziel.** Ein einziges Programm in `verfahren/programm/`, das jede Landschaft bauen kann. Die Kopien in `verfahren/landschaft/` bleiben unverändert, denn andere Chats bauen noch damit.

- Ausgangspunkt ist das Programm von Eiger (`verfahren/`). Aus jeder Kopie kommt, was in ihrer `AENDERUNGEN.md` für alle taugt. Besonderheiten einer Landschaft (Dolomit, Vulkan, Wüstenturm, Klettergarten, Khumbu mit Eisbruch, Patagonien mit Raureif, Granit) werden Schalter in der Konfig, keine eigenen Dateien mit doppeltem Inhalt.
- Reihenfolge: zuerst die fertigen (`khumbu`, `patagonien`, `g1`, `g3`, `g6`, `cotopaxi`, `wadi_rum`, `fraenkische`), danach die, an denen noch gearbeitet wird (`dolomiten`, `g2`, `g4`, `g5`, `g8`, `g9`), jeweils mit dem neuesten Stand. Was sich dort bis zum Schluss noch ändert, zuletzt nachziehen.
- Die acht Punkte aus `verfahren/LISTE_KARTEN_WELT.md` sind Pflicht, dazu: Karten nach Ordner statt nach Nummer suchen, Wanderwege nicht auf Gletschern, Gesteinsgrenze auch nach Höhe, Steinschlag aus der Recherche nur bei brüchigem Fels, in Rinnen oder mit eigener Beschreibung.
- Dazu die Korrektur aus `g9`: Routen über mehrere Bauteile hatten ihre Wegpunkte doppelt und durcheinander (Khumbu 9 Routen, Mont Blanc 4). Vorlagen für die Prüfung der Lagen gibt es in `dolomiten/seiten.py` und `g4/lagepruefung.py`.
- **Neue Prüfregel.** Die Himmelsrichtung im Namen einer Route muss zur Seite passen, auf der sie liegt, und Hütten müssen an ihrem Platz auf der Landkarte stehen. Ohne Netz oder ohne Treffer nur ein Hinweis, kein Fehler. Danach alle fertigen Karten im Kartenprojekt damit prüfen, Liste der Funde in den Bericht. Berichtigen erst, wenn der Betreuer es freigibt.
- **Werkzeug für Lagen.** Aus `g1`, `dolomiten` (`lage.py`, `wegsuche.py`, `wandblick.py`) und den anderen wird ein gemeinsames Werkzeug, mit dem ein Chat geschätzte Lagen auf das Gelände setzt.
- **Höhenquellen** an einer Stelle: Schweiz, Frankreich, Aostatal, Südtirol, Venetien, Österreich, USA, weltweit. Neue Quellen lassen sich als eigene Datei ergänzen. Nur frei, ohne Anmeldung, mit Erlaubnis zum Verkauf. Die NASA-Quelle nur als Anschluss, ohne Schlüssel.
- **Tauglich für viele Karten in einer Nacht.** Drei Karten zugleich auf einem Rechner mit zwei Kernen und 8 GB (Sperre für schwere Schritte eingebaut), Abbruch wegen Speicher wird erkannt und wiederholt, ein Befehl je Karte von Laden bis Prüfen.
- **Probe.** Von jeder Landschaft ein kleiner Ausschnitt mit bekannter Wand, neu gebaut und mit der fertigen Karte verglichen: beide Prüfungen ja, Vergleichsrouten gleich schwer, Felder und Flächen ähnlich, Bild nebeneinander angesehen. Danach eine kleine ganze Karte. Fertige Karten werden nicht ersetzt.
- Anleitung `verfahren/programm/ANLEITUNG.md`: so kurz, dass ein neuer Chat damit eine Karte bauen kann, mit allen Schaltern und einem Beispiel.
- Bericht `verfahren/berichte/BP.md`, darin auch Bauzeit je 100 km².

# Drei Agenten je Chat (24.12.2026, vom Auftraggeber erlaubt)

Gilt für alle Karten, die noch fehlen, im Grundspiel und im Rest der Welt. Limit zu sparen ist dabei kein Ziel.

1. Höchstens drei Agenten zugleich, jeder mit dem stärksten Modell und einer eigenen Karte von Anfang bis Ende. Nachbarkarten mit gemeinsamem Rand baut derselbe Agent.
2. Jeder arbeitet in einem eigenen Klon des Projekts, damit sich keiner etwas überschreibt.
3. **Nur zwei schwere Berechnungen zugleich** (Bau, Gefahren, Prüfungen), bei Karten über 600 km² nur eine. Dafür jeden schweren Schritt über eine Sperre starten, zum Beispiel `flock /tmp/schwer1.lock`. Bricht etwas wegen Speicher ab, den Schritt wiederholen und die Teile prüfen.
4. Leichte Arbeit läuft gleichzeitig: Daten laden, Lagen setzen, Bilder ansehen.
5. Der Chat selbst sieht vor dem Hochladen jeder Karte Übersicht und Hauptwand an und achtet auf beide Prüfungen. `index.json` und `massivliste.json` immer erst frisch holen, dann den eigenen Eintrag ändern.
6. Will eine Karte nach drei ernsthaften Versuchen nicht, kommt sie auf eine Liste im Bericht und die nächste ist dran.

# Abnahme Dolomiten, G4, G9 (24.12.2026)

Drei Zinnen, Großglockner und Zillertal, Wildspitze und Stubai, Denali, Deborah und Russell sind angesehen. Alle Fragen in den Berichten gelten wie vorgeschlagen.

# Abnahme BP und Probe mit drei Karten (24.12.2026)

Das gemeinsame Bauprogramm `verfahren/programm/` ist angenommen. Fragen 1, 2, 4 und 5 gelten wie vorgeschlagen. Funde der Prüfregel in fertigen Karten berichtigt später der Chat, der die Karte gebaut hat.

**Frage 3, Lizenzen.** Das Spiel wird nicht verkauft, es ist kostenlos mit freiwilliger Spende (Auftraggeber, 24.12.2026). Höhen der Lombardei und des Piemont dürfen benutzt werden. Freie Quellen ohne Einschränkung bleiben die erste Wahl. Quellen nur für nicht gewerbliche Nutzung sind erlaubt, wenn es nichts Gleichwertiges gibt, und stehen dann eigens in `offen.md`. Verbietet eine Quelle das Weitergeben, wird sie nicht benutzt. Der Hinweis auf die Quelle bleibt Pflicht.

## PROBE, drei Karten zugleich (freigegeben)

Bevor alle Karten starten, zeigt ein Chat, dass Programm und Anleitung reichen: **23.1 Rax** (Kalkalpen, genaue Höhen), **126.1 Mount Adams** (Vulkan, USA), **117.1 Illimani** (nur 30-m-Höhen). Drei Agenten gleichzeitig, jeder eine Karte, nur mit `verfahren/programm/` und der Anleitung. Es sind echte Karten, sie kommen ins Kartenprojekt.

- Geht etwas im Programm nicht oder steht es nicht in der Anleitung: aufschreiben. Kleine Fehler im Programm behebt der Chat selbst (nicht die Agenten), mit Probe am Eiger, und lädt sie sofort hoch.
- Messen: Zeit je Karte von Anfang bis hochgeladen, Handarbeit und Rechenzeit getrennt, Speicher, Abbrüche.
- Bericht `verfahren/berichte/PROBE.md`: Ergebnis je Karte, was hakte, was in der Anleitung fehlt, wie viele Karten ein Chat in einer Nacht schafft.

# Abnahme Himalaya, erster Teil (24.12.2026)

Rolwaling und Cho Oyu, K2, Broad Peak und Gasherbrum, Nanga Parbat, Annapurna und Dhaulagiri sind angesehen, beide Prüfungen ja. Fragen wie vorgeschlagen. Für das gemeinsame Programm nachziehen: Feldformen an Kachelgrenzen im Bau so messen wie in der Prüfung, `formtest.py` (zu schmale Felder), beides in `landschaft/khumbu/`.

# Abnahme PROBE, alle Karten freigegeben (24.12.2026, 22:15 Uhr)

Rax, Mount Adams und Illimani sind angesehen und angenommen, Programm und Anleitung reichen. Alle offenen Karten starten nach `verfahren/VERTEILUNG_NACHT.md`. Damit sind G10 und G11 erledigt, ihre Karten stehen in Liste L.
