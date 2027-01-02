# Auftrag KARTEN-S, Bänder, Eisabbrüche und berühmte Stellen (31.12.2026, freigegeben, Chat G1)

Anlass: Am K2 fehlt der Eisabbruch über dem Flaschenhals, begehbare Bänder gibt es als Eigenschaft nicht, und berühmte Stellen stehen höchstens als Name an der Route. Vorher lesen: `verfahren/programm/ANLEITUNG.md`, `spiel/BERICHT_EICHEN_J.md` (Breite, Engstellen), in `spiel/MERKLISTE_NAECHSTE_VERSION.md` die beiden Punkte „Berühmte Stellen“ und „Bänder“.

1. **Liste aller berühmten Stellen** aller Routen, `verfahren/BERUEHMTE_STELLEN.md`: Berg, Route, Name, Höhe, was sie ist, was sie für die Route bedeutet, Stand (fehlt, nur Name, fertig). Aus Routen, Recherche und Wissen, unsichere Lagen kennzeichnen.
2. **Eigenschaft Band.** Felder bekommen die Angabe, ob man darauf stehen und entlanglaufen kann, auf allen Wänden, aus dem Gelände und aus den Routen. Sie ist etwas anderes als Griffe. Ein schmales Band unter der Feldgröße wird als Markierung am Feld eingetragen. Alte Karten ohne die Angabe müssen weiter laden (`spiel/kern/Daten/Massiv.cs`).
3. **Berühmte Stellen als Markierung mit Namen** auf dem richtigen Feld. Die Eigenschaften dort müssen stimmen, auch Lagerplatz, Schwierigkeit und Gefahr.
4. **Bekannte Eisabbrüche** je Karte in der Konfig angeben können, wenn das Programm sie nicht selbst findet.
5. **Drei Probekarten neu bauen:** K2, Annapurna, Yosemite, mit 2 bis 4 und den breiteren Lawinen und Eisschlägen aus EICHEN-J. Am K2 muss das Eis über dem Flaschenhals hängen und auf die Route fallen können. An der Half Dome muss die Thank God Ledge ein begehbares Band sein.
6. **Bericht** `verfahren/berichte/KARTEN_STELLEN.md`: vorher und nachher mit Bildern, Größe der Karten, Bauzeit je Karte und Hochrechnung für alle übrigen, welche davon Schlüssel oder Rohdaten brauchen. Die übrigen Karten **nicht** bauen, das gibt der Auftraggeber frei.

Etappenblätter der drei Karten neu schreiben (`spiel/WM_ANFRAGEN.md`, Zeile 15). Der NASA-Schlüssel liegt nur in `~/.nasa.hdr`, nie ins Projekt. Fehlt er im Chat, mit allem weitermachen, was ohne geht (1 bis 4, Yosemite), und es als Erstes melden.
Geschätzte Werte (zum Beispiel ab welcher Breite ein Band begehbar ist) in den Bericht und nach `spiel/ZAHLEN_OFFEN.md`.

# KARTEN-S 2, Nacharbeit und alle Karten nachtragen (31.12.2026, Chat G1)

Abnahme durch den Betreuer an den Karten selbst: Bänder, Markierungen, Eisbalkon und Neubau ohne Schlüssel sind in Ordnung. Fragen 1 und 2 des Berichts: Weg A für alle, Weg B erst nach dem Eichen, C nur bei Bedarf. Frage 3 (10 Hektar) bleibt als Startwert, geeicht wird am K2.

## Teil 1, Nacharbeit an K2 und Annapurna

1. **Eis am Abruzzi-Sporn an der falschen Stelle.** Summe der Treffer je Monat auf den Routenfeldern: 5.400 bis 7.100 m früher 0,31, jetzt 0,91, davon 0,40 zwischen 6.700 und 7.100 m (früher 0,07). Flaschenhals und Quergang (8.100 bis 8.450 m) 0,20. Der Sporn ist eine Rippe, Eis fällt dort links und rechts vorbei, die Hauptgefahr ist oben. Ursache suchen (breite Bahn läuft über die Rippe, falscher Abbruch, oder Weg liegt neben der Rippe) und an der Ursache beheben. Kein Wert von Hand. Dasselbe für die Lawinen: Stufe 2 und mehr auf 81 von 125 Feldern der Route, früher 43 von 146.
2. **Steinschlag auf den Wegen von 1938, 1939 und 1953.** Zwischen 5.400 und 5.900 m Summe 10,75 je Monat, größter Wert 2,22 auf einem Feld. Auf dem normalen Weg daneben ist der größte Wert 0,10. Die Linien laufen seit dem Neubau durch eine Steinrinne. Linie berichtigen.
3. **Lagerplätze ohne Lagerplatz.** Als „fertig“ markiert, das Feld hat aber Güte 0: am K2 Negrotto-Sattel, Schulter am Südgrat, Schneeband am Turm, Fantasy Island, an der Annapurna Roc Noir. Güte eintragen. Eine Prüfung dafür ins Programm, damit es bei den übrigen Karten auffällt.
4. Danach beide Prüfungen für die Karten und die Etappenblätter neu. Vorher und nachher als Tabelle in den Bericht, je Route und Höhe.

Die Ursache aus Punkt 1 gilt auch für Weg B später, deshalb gleich im gemeinsamen Programm beheben.

## Teil 2, Weg A für die übrigen 317 Karten

- Nur nachtragen: Bänder, berühmte Stellen mit Namen, Güte der Lager auf den zehn betroffenen Karten. Felder, Feldnummern, Routen und Gefahren bleiben unverändert, das wird je Karte geprüft.
- Zuerst fünf verschiedene Karten (Everest, Eiger, Dolomiten, Patagonien, ein Klettergarten), ansehen, dann alle.
- Die 232 Stellen „nur Name“ markieren. Die 49 fehlenden eintragen, wo Route und Höhe klar sind, sonst mit Grund offen lassen. Unsichere Lagen im Bericht nennen, nicht im Spiel.
- Nach je rund 40 Karten hochladen.
- Am Ende: Tabelle je Karte (Bänder, Stellen, Lager), alle Karten laden, Liste `verfahren/BERUEHMTE_STELLEN.md` neu.

Bericht als Abschnitt in `verfahren/berichte/KARTEN_STELLEN.md`.

# KARTEN-S 3, Routen mit gerader Linie berichtigen (31.12.2026, freigegeben, Chat G1, nach KARTEN-S 2)

292 von 2.328 Wandrouten ab 200 m sind auf der Karte fast schnurgerade, obwohl sie in echt queren, pendeln oder ausweichen (Liste `verfahren/GERADE_LINIEN.md`, gezählt mit `verfahren/gerade_linien.py`). Dadurch klettert man über falsche Felder, und schwere Stellen, Bänder und Gefahren stimmen nicht.

0. **Vorweg, zehn berühmte Stellen mit falschem Untergrund** (Bericht KARTEN-S 2, erste zwei Zeilen der Tabelle): Erste Stufe am Everest, Felsband am Cho Oyu, Headwall am Cerro Torre, Erstes Felsband, Denali Pass und Windy Corner am Denali, Gipfelturm des Ogers, Summit Rocks am Aoraki, Travesía am Aconcagua, Schneefleck in den Bugaboos. Je Stelle zuerst ansehen, was in echt dort ist (am Denali Pass und an der Windy Corner etwa gehört wohl Schnee oder Eis hin, dann ist die Erwartung falsch und nicht die Karte), dann das Feld berichtigen. Die 25 offenen Stellen bleiben offen.
1. **Reihenfolge.** Zuerst Yosemite, dann die übrigen wichtigen (A), zusammen 125. Danach die anderen 167, soweit es klare Angaben gibt.
2. **Woher der Verlauf kommt,** in dieser Reihenfolge: Abschnitte und Wegpunkte der Route selbst (links, rechts, Quergang, Pendel, Verschneidung, Kamin), berühmte Stellen mit ihrer Lage, Nachbarrouten mit gemeinsamen Stücken, Recherche im Projekt, eigenes Wissen. Dazu das Gelände: Kamine, Risse und Bänder auf der Karte.
3. **Keine erfundenen Zacken.** Gibt es keinen Hinweis auf eine Querung, bleibt die Linie gerade und bekommt den Vermerk „gerade geprüft“ mit Grund. Direttissimas dürfen gerade sein.
4. **Was sich ändert.** Nur Wegpunkte, Linie und Felderfolge der Route, kein Neubau, Feldnummern bleiben. Abschnitte, Schwierigkeit, Haken, Pendel, Lagerplätze und berühmte Stellen wandern auf die richtigen Felder mit. Aufeinander folgende Felder sind Nachbarn. Die schwerste Stelle bleibt so schwer wie in der Route angegeben. Alte Spielstände laden weiter.
5. **Muster, Regular Northwest Face am Half Dome.** Einstieg links im gegliederten Wandteil, rund neun Seillängen dort hinauf. Robbins Traverse nach rechts, Bohrhaken und Pendel. Kamine hinauf, auf dem großen Band nach rechts, Riss zur Big Sandy Ledge. Zig-Zags. Thank God Ledge rund 25 m nach links unter den Dächern des Visor, dann enger Kamin und Platten zum Gipfel. In der Liste der Stellen steht für das Band noch 12 m, auf rund 25 m berichtigen, die Karte braucht dort ein Band über die ganze Länge.
6. **Prüfen.** Je Karte die Kartenprüfungen und `lagepruefung`, dazu Bilder der Wand vorher und nachher für jede wichtige Route in Yosemite und fünf weitere Karten. Etappenblätter der geänderten Karten neu. `gerade_linien.py` am Ende noch einmal, übrig bleiben darf nur, was als gerade geprüft vermerkt ist oder im Bericht mit Grund steht.
7. **Unsicher** steht im Bericht, nicht im Spiel. Eine Tabelle: Route, vorher und nachher seitliche Abweichung, Grundlage, sicher oder geschätzt.

8. **Direttissima.** Das Spiel misst an der Linie, ob eine Wand schon eine Direttissima hat (`kern/Linien/Direttissima.cs`), falsche Linien vergeben sie also falsch. Heute gilt an der Großen Zinne die Comici-Route von 1933 als Direttissima, Hasse-Brandler von 1958 aber nicht. In Yosemite gelten Half Dome Direct Northwest Face, zwei am Lost Arrow, Steck-Salathé und West Face am Sentinel. Nach dem Berichtigen für alle Karten auflisten, welche Route gilt, und an jeder Wand mit Namen „Direttissima“ oder „Direct“ prüfen, ob es stimmt.
9. `LagerTests.Packliste_fuer_echte_Wege` ist seit der neuen Yosemite-Karte rot (4283 statt 4287). Danach in Ordnung bringen.

Yosemite wird erst danach geeicht. Bericht als Abschnitt in `verfahren/berichte/KARTEN_STELLEN.md`.

# KARTEN-S 4, die nachgeschlagenen Verläufe einbauen (31.12.2026, freigegeben, Chat G1)

Grundlage `verfahren/VERLAUF_RECHERCHE.md`, geprüft vom Betreuer. Werkzeug ist da (`linien_verlauf.py`, `verfahren/verlauf/`).

1. **Sicher (20) und unsicher (10):** einbauen, was dort mit Richtung steht. Höhe aus der Seillänge schätzen (Länge der Route geteilt durch Zahl der Seillängen), fehlende Meter aus der Geländeart: Quergang oder Pendel ohne Maß eine halbe Seillänge, „weit“ oder „lang“ eine ganze, „wenige m“ und „Schritt“ gar nicht (unter Feldbreite). Steht ein Teil als widersprüchlich da, nur den belegten Teil.
2. **Matterhorn, Schmid-Route:** Eisfeld gerade hinauf, rund in Wandmitte nach rechts, Rampe schräg nach rechts, oben zurück nach links zum Gipfel. Danach darf sie nicht mehr als Direttissima gelten.
3. **Gerade (11):** Vermerk „gerade geprüft“ mit der Quelle.
4. **Offen (66) und die 197 ohne Angabe:** Der Vermerk heißt ab jetzt „Verlauf unbekannt“ statt „gerade geprüft“, damit niemand glaubt, das sei nachgesehen. Sie bleiben, wie sie sind.
5. `DIRETTISSIMA.md` neu. Eine Route mit „Verlauf unbekannt“ darf keine Wand als vergeben sperren: Liste dieser Fälle in den Bericht, dazu ein Vorschlag, wie die Karte es dem Spiel sagt.
6. Kartenprüfungen, Etappenblätter der geänderten Karten, Bilder für Yosemite, Matterhorn und Fitz Roy.

# KARTEN-S 5, Direttissima und Baujahre (31.12.2026, freigegeben, Chat G1)

KARTEN-S 4 ist geprüft und angenommen. Frage 1: ja, beides macht G1. Frage 2: nein, die übrigen zählen weiter.

1. **Unbekannter Verlauf sperrt keine Wand.** Angabe `"verlauf": "unbekannt"` an die 208 Routen, die Abfrage in `spiel/kern/Linien/Direttissima.cs` (`SchonGemacht`) gleich mit. Klettern kann man sie wie bisher.
2. **Grate zählen nicht als Direttissima** (Merkliste 52, Konzept P193: „durch eine Wand“). Läuft die Route vor allem auf Gratfeldern, ist sie keine. Eine Regel in `Direttissima.Miss`, für bekannte und neue Routen gleich. Prüfen an Stüdlgrat, Ulvetanna Südgrat, Mittellegigrat (nein) und Hasse-Brandler, Japaner-Direttissima (ja).
3. **Baujahre jüngerer Hütten** (Merkliste 51). Nur klar jüngere: Der Name nennt ein späteres Jahr, oder die Lagerliste sagt „nicht 1963“. Das Jahr aus Lagerliste oder Name, sonst 1964 als „nach 1963“ mit Vermerk im Bericht. Alte Hütten bleiben, wie sie sind.
4. `DIRETTISSIMA.md` neu, betroffene Prüfungen.

# KARTEN-S 6, Namen der Lagerplätze und doppelte Orte (31.12.2026, freigegeben, Chat G1)

KARTEN-S 5 ist geprüft und angenommen, die Norwegian Route bleibt wie vorgeschlagen keine Wand.

**Warum:** Die neuen Texte nennen Ort und Höhe aus der Karte. Steht ein Ort zweimal mit verschiedener Höhe da, widersprechen sie sich. Gezählt vom Betreuer in `orte.json` auf allen 320 Karten: 46 Namen auf 25 Karten mehrfach mit über 30 m Unterschied, 81 weitere fast gleich hoch. Am Eiger zum Beispiel Rampe (3400 und 3620 m), Schwieriger Riss (2720 und 2900 m), Todesbiwak (3340 und 3500 m), Ausstiegsrisse (3750 und 3880 m), am Everest das Gelbe Band.

1. **Liste** aller mehrfachen Namen je Karte, auch wenn sie nur leicht verschieden geschrieben sind (Rampe und Ramp, mit und ohne Artikel). Je Eintrag: dasselbe, zwei verschiedene Orte mit gleichem Namen, oder ein Fehler.
2. **Dasselbe:** ein Eintrag bleibt, am richtigen Feld auf der Linie der Route. Welche Höhe stimmt, sagen Recherche, `BERUEHMTE_STELLEN.md` und die Wegpunkte in `routen.json`. Widersprechen die sich, gilt, was im Gelände passt. Wegpunkte und Abschnitte angleichen.
3. **Verschiedene Orte mit gleichem Namen:** beide bleiben, der Name wird eindeutig, bei Lagerplätzen nach Teil B, sonst mit der Route oder der Lage.
4. **Fehler,** etwa ein Gipfel weit unter seiner Höhe (Breithorn 3175 m, Wetterhorn 3233 m, Gletscherhorn 3220 m): nachsehen, was es ist, und berichtigen.
5. **Fast gleich hohe:** nur zusammenlegen, wenn es derselbe Ort ist. Hängt ein Lager am einen und die berühmte Stelle am anderen, müssen beide Eigenschaften am bleibenden Eintrag stehen.
6. **Eine Prüfung,** die alle Karten durchgeht und einen Namen mit zwei Höhen auf einer Karte meldet, damit es bei neuen Karten nicht wiederkommt. Der Bau der Karte soll es gleich richtig machen.

Kein Neubau, wo es ohne geht. Nummern der Orte dürfen sich für gespeicherte Spiele und Etappenblätter nicht verschieben, sonst Etappenblätter nachziehen und alte Spielstände prüfen. Lagerplätze dürfen nicht verloren gehen: vorher und nachher zählen.

## Teil B, Namen der Lagerplätze (Entscheidung des Auftraggebers, 31.12.2026)

**Nummern gehören zur Expedition, nicht auf die Karte.** Von 1.711 Lagerplätzen haben rund 700 eine Nummer oder ein Jahr im Namen, viele auch eine Nation. Das Spiel beginnt 1963, „Lager 1 der Russen 2000“ darf es dort nicht geben.

Der Platz heißt nach dem, was dort ist. Die erste Stufe, die passt, gilt:

| Stufe | Wann | Beispiel |
|---|---|---|
| 1 | Der Ort hat einen eigenen Namen | Südsattel, Todesbiwak |
| 2 | Ein benannter Ort liegt daneben | Unter dem House-Kamin, Über dem Eisbruch |
| 3 | Sonst Gelände und Route, Grat, Wand oder Gletscher | Terrasse am Südostgrat |

- Keine Nummer, keine Nation, kein Jahr, keine Quelle, keine Höhe in Klammern. Wer wann dort war, kommt in ein eigenes Feld der Karte (`geschichte`) und wird nirgends gezeigt.
- Heißen zwei auf einer Karte gleich, kommt die Höhe dazu, auf 50 m gerundet, und wenn das nicht reicht genau: „Terrasse am Südostgrat, 6.700 m“.
- Basislager genauso: „Basislager am Savoia-Gletscher“ statt „Basislager der Russen 2012“. Hütten, Zeltplätze und Biwakschachteln behalten ihren richtigen Namen.
- Der Name behauptet nur, was die Karte an der Stelle wirklich hat. Sagt der alte Name „Schneesattel“ und dort ist Fels, gilt das Gelände.
- Namen, die es 1963 noch nicht gab, nicht für Stufe 1 und 2 verwenden, wenn die Karte das Jahr kennt.
- **Zwei Sprachen.** Zu jedem Platz deutscher und englischer Name und dazu die Wendung hinter „Lager 2“, etwa „unter dem House-Kamin“ und „below House's Chimney“, „auf der Terrasse am Südostgrat“ und „on the terrace on the southeast ridge“.
- Wo sich aus dem alten Namen etwas machen lässt, die Beschreibung daraus nehmen. Sonst baut ein Programm den Namen aus Gelände und Umgebung. Danach alle ansehen, nicht nur Stichproben.
- `daten/namen_am_berg.json`, Etappenblätter, Prüfungen und Skripte, die alte Namen benutzen, mitziehen. Auch der Bau neuer Karten vergibt Namen so.
- **Nicht hier:** Die Anzeige im Spiel („Lager 2, unter dem House-Kamin“, Nummer von der Expedition, von unten nach oben) macht danach ein Programmierchat, Merkliste 53.

Die Prüfung aus Punkt 6 meldet auch Lagernamen mit Nummer, Jahr oder Nation.

# KARTEN-S 7, Stellen, die nach Menschen heißen (01.01.2027, freigegeben, Chat G1, nach FIX-13 Teil E)

Entscheidung des Auftraggebers, `spiel/MERKLISTE_NAECHSTE_VERSION.md` Punkt 54. Es geht um **Stellen am Berg** (Rinne, Riss, Quergang, Stufe, Pfeiler, Band, Ausstieg), nicht um Routen. Im World Mode gibt es vor der ersten Begehung keinen Messner-Ausstieg.

1. **Liste** aller Stellen in `orte.json` auf allen Karten, die nach einem Menschen heißen, je mit: seit wann sie so heißt (Jahr der ersten Route durch die Stelle, aus der Recherche), auf welcher Route sie liegt. Hinterstoisser und Hillary Step sind vor 1963, Messner-Ausstieg und Casarotto-Schulter danach. Hornbein-Couloir: Mai 1963, also danach.
2. **Felder je Stelle:** `name_ab` (Jahr), `name_lage` und `name_lage_en` (Name nach der Lage, wie bei den Lagerplätzen in KARTEN-S 6, für die Zeit davor) und `name_art` mit dem Muster für einen neuen Namen, Deutsch und Englisch: „{Name}-Couloir“, „{Name} Couloir“.
3. **Benennbare Stellen ohne Menschennamen:** markante Stellen, die nur beschrieben sind („Schmale Rinne unter dem Gipfelfeld“) und nach ihrer Art gut einen Namen tragen könnten, bekommen ebenfalls `name_art`. Nicht dabei sind Gipfel, Pässe, Hütten, Gletscher, Lagerplätze und alles mit einem eigenen echten Namen (Götterquergang, Great Roof). Auch nicht auf Klettergärten.
4. **Lagerplätze und Abschnitte, die so eine Stelle im Namen haben** („Im Hornbein-Couloir“), verweisen auf die Stelle (`an_stelle` mit ihrer Nummer und der Wendung), damit sie ihren Namen mitwechseln. Der feste Name bleibt für die einzelne Tour.
5. **Vor 1963 benannt:** nur `name_ab` eintragen. Die Namen aus dem Spiel (Hilliard Step) kommen nicht von hier. **Keine Liste echter Name zu Spielname ins Projekt schreiben.**
6. `BERUEHMTE_STELLEN.md` um die Spalte „heißt so seit“ ergänzen, die Prüfung über alle Karten erweitern: Jede Stelle mit Menschennamen hat `name_ab`, und ab 1963 auch Namen nach der Lage.

Am Aussehen und an den Regeln ändert sich nichts, das Programm dazu baut ein anderer Chat.

# KARTEN-S 8, die richtige Breite der Lawinen, dann alle Karten (freigegeben, Auftraggeber, 01.01.2027, Chat G1)

Reihenfolge vom Auftraggeber: erst die richtige Breite herausfinden, dann alle Karten umbauen, dann wird geeicht. **Die Breite kommt aus echten Lawinen, nie aus der Zahl der Toten im Spiel.**

**Heute** (`verfahren/programm/gefahren.py`, `BREITE`, ANNAHME): rund 25, 75, 125 und 225 m je Stufe, Eisschlag mindestens 75 m. Nur Annapurna, K2 und Yosemite haben das schon.

**Echte Werte, vom Betreuer nachgeschlagen (01.01.2027):**

| Was | Länge | Breite | Quelle |
|---|---|---|---|
| Von Menschen ausgelöst, Mitte aller | 150 m | 50 m | Schweizer und Lütschg 2001, zitiert in The Cryosphere, tc-2019-218 |
| Tödliche Lawinen, Mitte aller | 310 m | 80 m | dieselbe |
| Mittlere Lawine, Schneebrett | 50 bis 200 m | rund 50 bis 80 m | SLF, Lawinengrößen |
| Große, sehr große, extrem große | mehrere hundert m, 1 bis 2 km, über 2 km | nicht genannt | SLF, Lawinengrößen |
| Manaslu, 23.09.2012, 11 Tote, von einem Serac ausgelöst | 1 bis 2 km | Angaben zwischen 300 und 700 m | Alan Arnette, Alpine Journal 2013 |
| Versuchslawine Vallée de la Sionne, Februar 1999 | | Anriss über 1.000 m | Cambridge, Annals of Glaciology |

Im Konzept (P101) ist ein Hang rund 280 mal 280 m groß und geht als Ganzes ab.

1. **Breite festlegen.** Je Stufe eine Breite des Anrisses und der Bahn, im engen und im offenen Gelände, aus der Tabelle und dem Gelände begründet. Beachte: Die Breite des Anrisses ist nicht die Breite, in der es jemanden trifft, in einer Rinne wird sie schmaler, auf offenem Hang breiter. Eine sehr große Lawine darf mehrere Hänge mitnehmen. Für Eisschlag dasselbe, Breite nach der Gletscherfläche dahinter. Was keine Quelle hat, bleibt als ANNAHME markiert.
2. **Nachprüfen an bekannten Fällen,** ohne zu drehen: Manaslu 2012 (Lager 3 auf 6.800 m, Abbruch um 7.400 m, Lager 2 nur vom Luftdruck), Broad Peak 2026 (Abschnitt in `spiel/AUFTRAG_EICHEN.md`), Everest Eisbruch 2014. Liegt das echte Lager in der Bahn?
3. **Werkzeug für Weg B:** nur Gefahren neu rechnen, Felder, Nummern, Routen und Lager bleiben. Das Spiel sucht die Bahn genauso breit (`spiel/kern/Gefahren/Lawinenhaenge.cs`).
4. **Alle Karten** mit Lawinen oder Eis, auch Annapurna, K2 und Yosemite mit der endgültigen Breite und die 18 Landschaftskarten mit eigenem Programm. Danach die Etappenblätter neu.
5. **Bekannte Eisabbrüche** eintragen, wo die Rechnung sie nicht findet und die Recherche sie nennt.
6. **Everest Lager 1, 2 und 4:** Namen nach dem Ort (Anfrage von S4e in `BRUECKE.md`).
7. **Tabelle** vorher und nachher je wichtiger Route: wie viele Hänge und Abbrüche ein Feld treffen.

Bericht in `verfahren/berichte/KARTEN_STELLEN.md`, Abschnitt 8. Karten in Portionen hochladen.

# KARTEN-S 9, kleine und große Eisabbrüche (Betreuer, 01.01.2027, Chat G1)

KARTEN-S 8 ist angenommen, die Lawinen bleiben, wie sie sind. Nachgemessen hat der Betreuer mit den neuen Karten, je 40 Expeditionen (wenige, aber der Sprung ist deutlich):

| | Anteil Eis an den Toten vorher (EICHEN-M) | jetzt | echt |
|---|---|---|---|
| Everest Südsattel | 13 % (nur Mitglieder) | 74 % (17 von 23, alle) | Im ganzen Eisbruch zusammen 25 % der Toten der Nepalseite 1953 bis 2016 (44 von 176), darin auch Spalten und Lawinen (Himalayan Database, ausgewertet von Alan Arnette) |
| Annapurna | 24 % (nur Mitglieder) | 64 % (28 von 44, alle) | |

**Vermutete Ursache, zuerst nachprüfen:** Jeder Abbruch gilt als groß. Bei viel Gletscher bricht es oft (100 Hektar alle 2 Tage, P102) und jeder dieser Abbrüche trifft zugleich auf voller Breite und läuft gleich weit. In echt sind die häufigen klein. Am Vaughan Lewis Icefall in Alaska nimmt die Häufigkeit mit der Größe zur Potenz minus 1,5 ab (Journal of Glaciology). Stimmt die Vermutung nicht, die echte Ursache suchen und in den Bericht schreiben, bevor gerechnet wird.

1. **Größe je Abbruch.** Die Häufigkeit aus P102 bleibt und meint alle Abbrüche zusammen. Jeder bekommt eine Größe, viele kleine, wenige große, nach der Verteilung oben. Die Obergrenze kommt aus der Gletscherfläche dahinter.
2. **Breite und Reichweite nach der Größe.** Kleine Abbrüche sind schmal und bleiben bald liegen, große sind breit und laufen weit. Die Breite aus KARTEN-S 8 gilt für die größten. Was keine Quelle hat, ist ANNAHME.
3. **Nie am Ergebnis drehen.** Die Zahl der Toten ist nur die Gegenprobe, sie legt keinen Wert fest.
4. **Gegenprobe an der Karte:** Annapurna 4.800 m (jetzt 50 % je Tag), Dhaulagiri 5.150 m (25 %), Kangchendzönga (18 %), Everest Eisbruch (10 %), Broad Peak 5.600 m (2,8 %), K2 Flaschenhals. Manaslu, Broad Peak und Everest 2014 müssen weiter in der Bahn einer großen Lawine liegen.
5. **Die 44 eingetragenen Abbrüche** mit derselben Regel. Wo die Recherche sagt, dass die Route neben dem Eis verläuft (zum Beispiel „Links am Eisabbruch vorbei“, „Pfeiler rechts der Eisabbrüche“), nachsehen, ob der Abbruch im Gelände wirklich darüber liegt, sonst herausnehmen.
6. **Alle Karten mit Eis neu,** auf den Lawinen von KARTEN-S 8. Werte dürfen hier auch sinken. Etappenblätter neu. Alte Spielstände laden weiter.
7. **Gegenprobe im Spiel:** Everest und Annapurna je 200 Expeditionen, Anteil von Eis an den Toten vorher und nachher, nur berichten.

Die zwei roten Prüfungen am Eiger bleiben für S4e. Bericht in `verfahren/berichte/KARTEN_STELLEN.md`, Abschnitt 9. Karten in Portionen hochladen.

# KARTEN-S 10, warum am Manaslu so viele durch Lawinen sterben (Betreuer, 01.01.2027, 23:08, Chat G1)

KARTEN-S 9 ist angenommen. Messung danach, je 150 Expeditionen (`berge --nur <Berg> --zahl 1 --expeditionen 150 --gemischt --wem Auftraggeber`), tote Mitglieder von 100 und häufigste Ursache: Annapurna 4,8 (echt 4, Lawine 93 %), **Manaslu 9,4 (echt 2,9, Lawine 87 %)**, oben nur 8 von 100 Leuten (echt 24). Mit denselben Regeln passt der eine Berg fast, der andere nicht.

**Nur Ursache suchen und berichten. Nicht an der Häufigkeit drehen, nicht nach der Zahl der Toten einstellen.**

1. **Wo und wann** sterben sie? Je Feld und Etappe, Tag, Schneelage, beim Lastentragen, im Lager oder am Gipfeltag, wie viele je Abgang.
2. **Stimmt die Route?** Verlauf des Normalwegs (Japaner 1956) und der Lager gegen `recherche/`: Geht der echte Weg diesen Hängen aus dem Weg, stehen die Lager in echt woanders?
3. **Stimmen die Hänge?** Größe, Steilheit, Breite und wie viele ein Feld treffen, Vergleich mit Annapurna, Cho Oyu und Dhaulagiri. Zählt ein Hang doppelt, oder kommt eine Lawine aus einer Richtung, aus der sie nicht kann?
4. **Stimmt der Schnee?** Menge und Tage seit dem Schneefall für Monat und Gegend (`spiel/wetter/`, `WETTERWERTE_v2.md`).
5. **Warten die Leute?** Sieht der Leiter die Gefahr und geht trotzdem, oder sieht er sie nicht? Das ist Sache von S4e, hier nur feststellen und mit Beispielen aufschreiben.
6. **Danach dieselbe kurze Messung** für Dhaulagiri, Kangchendzönga, Nanga Parbat, Broad Peak, K2, Cho Oyu, Lhotse. Auffällige Berge mit denselben Fragen kurz ansehen.
7. **Fehler in Karte oder Route gleich beheben,** wenn sie belegt sind. Alles andere als Vorschlag an S4e.

Eigene Recherche im Netz ist nicht erlaubt, was die Quellen im Projekt nicht hergeben, kommt unter „Später nachsehen“. Bericht Abschnitt 10 in `verfahren/berichte/KARTEN_STELLEN.md`.

# KARTEN-S 11, fünf Wünsche aus dem Eichen (Betreuer, 02.01.2027, 10:45, Chat G1)

Wortlaut in `spiel/BRUECKE.md`, „S4e an G1 (02.01.2027, EICHEN-Q)“, Wünsche 1 bis 5. Reihenfolge nach Wirkung:

1. **Mindestwerte beim Eisschlag.** 1,75 % je Tag gelten für den Abbruch an der markanten Stelle, nicht für jedes Feld. Auf die Felder verteilen, sodass der ganze Weg durch die Stelle stimmt. Everest, Dhaulagiri, Cho Oyu, Kangchendzönga, Manaslu als Gegenprobe.
2. **Wechten fallen zu weit.** Reichweite nach der Größe wie beim Eis (KARTEN-S 9), für alle Karten.
3. **Steinbahnen** auf zu große Breite prüfen, wie vorher Lawinen und Eis. Gegenprobe Goûter, Eiger, Broad Peak. S4e hat die Häufigkeit deswegen auf 0,002 gesenkt (Konzept 0,01), nach der Karte stellt er sie neu ein.
4. **Hörnligrat** hat oben zu wenig Kletterstellen (Grad II bis III). Ursache allgemein suchen, auch andere Felsgrate ansehen (Mittellegi, Weisshorn, Dent Blanche).
5. **Schnee am Manaslu** im April und Mai, 40 bis 78 cm an einem schlechten Tag. Stimmen Menge je Tag und Zahl der schlechten Tage?

Nichts nach der Zahl der Toten einstellen. Ist alles fertig, in der Brücke melden. Das Eichen startet erst danach. Bericht Abschnitt 11.
