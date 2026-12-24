# Format der Routenrecherche

Je Ziel (Berg oder Wand) eine Datei `recherche/massiv_NN/ZIEL_ID.json`. Nur Fakten, keine abgeschriebenen Texte oder Topos. Jede Angabe, die aus einer Quelle stammt, hat die Adresse der Quelle.

```
{"ziel":"OBJ_...","name":"Mount Everest","hoehe":8849,"lat":27.98806,"lon":86.925,
 "gestein":[{"was":"Gipfelaufbau über 8600 m","gestein":"Kalk","fest":"normal","quelle":"https://..."}],
 "orte":[{"art":"scharte|lager|huette|markant|gipfel|ort","name":"Südsattel","lat":27.9733,"lon":86.9297,"z":7906,
          "genau":"belegt|geschätzt","baujahr":null,"lager":3,"quelle":"https://..."}],
 "routen":[{
   "id":"Kennung aus daten/routen.json, sonst MM_NEU_ZIEL_KURZNAME",
   "name":"Südostgrat über den Südsattel","art":"ROUTE|ATTEMPT","wichtig":"A|B|C",
   "jahr":1953,"erstbegeher":"Hillary, Tenzing",
   "rang_bis_1962":1,"frei_bis_1962":null,
   "grad_original":"wie in der Quelle, mit Skala","grad_uiaa":"II","wert_fels":2,"wert_eis":3,"mixed":null,
   "linie_art":"grat|rinne|wand|gletscher|pfeiler|flanke",
   "wegpunkte":[{"name":"Basislager","lat":28.0043,"lon":86.8573,"z":5364,"genau":"belegt"},
                {"name":"Lager 1 über dem Eisbruch","lat":27.988,"lon":86.877,"z":6065,"genau":"geschätzt"}],
   "abschnitte":[{"name":"Khumbu-Eisbruch","von_z":5400,"bis_z":6000,"baustein":"Gletscherbruch",
                  "fels":0,"eis":4,"steil_grad":40,"griffe":0,"haken":0,"fest":null,"markant":true,
                  "gefahr":"serac|stein|lawine|spalten|wechte|null","alle_tage":30,"quelle":"https://..."}],
   "stufe":"A|B|C","quellen":["https://..."],"offen":"was unsicher ist"}]}
```

## Regeln

- **Welche Routen (P319).** Im Himalaya, Karakorum, in Patagonien und anderen großen Gebirgen alle echten Routen des Ziels, auch die, die nicht in `daten/routen.json` stehen. In den Alpen, Dolomiten, im Yosemite-Tal und ähnlichen Gebieten alle Einträge aus `daten/routen.json` und dazu nur Routen, die eine große Wand ab rund 300 m ganz durchsteigen und deren Verlauf bekannt ist. Kurze Klettereien am Wandfuß nicht. Wichtige (A und B) zuerst und am genauesten. Einträge mit ATTEMPT bleiben Versuche.
- **Umrechnung** in den Feldwert nach dem Konzept. Fels UIAA I=1, II=2, III=3, IV=4, V=5, VI=6, VII=7, VIII bis X=8, XI=9. Französisch, YDS, sächsisch und andere erst in UIAA umrechnen, beides speichern. Eis nach Steilheit, bis 30 Grad 1, bis 40 Grad 2, bis 50 Grad 3, bis 60 Grad oder WI2 4, 60 bis 75 Grad oder WI3 5, um 80 Grad oder WI4 6, 85 bis 90 Grad oder WI5 7, lange senkrecht oder WI6 8. Mixed bis M3 Fels 3 und Eis 4, M4 4 und 5, M5 5 und 5, M6 5 und 6, M7 6 und 7, M8 7 und 7, M9 bis M10 7 und 8. Technisches Klettern (A1 bis A5) zusätzlich in `grad_original` lassen, als Feldwert zählt der freie Grad, wenn bekannt, sonst A1=6, A2=7, A3 und mehr=8, und `offen` sagt das.
- `wert_fels` und `wert_eis` der Route sind die Werte der schwersten Stelle. Die Abschnitte sind meist leichter. 9 nur mit Beleg für genau diese Stelle, 10 nie.
- **Wegpunkte** vom Einstieg (oder Basislager) bis zum Gipfel in der Reihenfolge des Aufstiegs, mindestens 3, besser 5 bis 12, je mit Breite, Länge und Höhe. Die Höhe ist das Wichtigste, weil das Programm den Punkt in der Nähe sucht, dessen Höhe passt. Scharten, Lager, Pfeilerköpfe, Einstieg und Ausstieg von Rinnen, Bänder. Koordinaten bekannter Punkte aus Karten, Wikipedia, OpenStreetMap, Peakbagger, Geländebeschreibungen. Wo nur die Lage beschrieben ist („am Südostgrat auf 8.400 m“), die Koordinate aus Gipfel, Richtung und Höhe schätzen und als geschätzt markieren.
- **Abschnitte** decken die Route von unten nach oben lückenlos nach Höhe. `baustein` ist einer von: Weg und Geröll, Flacher Gletscher, Gletscherbruch, Randkluft, Firnhang, Firngrat, Eiswand, Rinne, Steiles und dünnes Eis, Raueis und Eispilz, Leichter Fels, Felsgrat, Platte, Riss, Kamin, Verschneidung, Steile Wand, Dach und Überhang, Quergang, Fels mit Schnee und Eis. `griffe` 1 Henkel bis 5 spiegelglatt, 0 im Eis. `fest` fest, normal, brüchig oder sehr brüchig.
- **Haken.** Je Felsabschnitt ab Wert 6 angeben, wie man technisch hochkommt. 1 gute Risse (A1, C1, leichtes A2), 2 dünne Risse (A2 bis A3), 3 kaum Risse (A4, A5, Cliffs und Nähte), 4 glatt, nur über Bohrhaken und Nieten. 0, wenn keine nötig sind. Bei gemischten Abschnitten zählt, was überwiegt.
- **Rang und frei bis Ende 1962 (P126).** `rang_bis_1962` ist die höchste Art der Expedition, mit der die Route bis Ende 1962 gelungen ist. 1 Belagerung, 2 unterstützt, 3 selbstständig, 4 Alpinstil, 5 allein, 6 allein ohne Seil, null wenn sie noch niemand geschafft hat. `frei_bis_1962` ist true, wenn bis dahin jemand ohne Hochziehen an Haken durchkam, sonst false. null, wenn unbekannt oder noch nicht begangen.
- **Höhen in steilen Wänden.** Auf dem Höhengitter springt die Höhe in einer senkrechten Wand von einer Zelle zur nächsten um bis zu 190 m. Eingetragen wird immer die gewollte Höhe des Punkts, nie die der Zelle. Danach prüfen, dass kein Wegpunkt ohne Grund tiefer liegt als der vorige.
- **Stufe.** A, wenn Verlauf und Grad aus Quellen belegt sind. B, wenn eines von beiden geschätzt ist. C, wenn fast alles geschätzt ist.
- **Quellen.** American Alpine Journal (publications.americanalpineclub.org), Alpine Journal, Himalayan Journal, Himalayan Database, SummitPost, Alpenvereine, camptocamp, Mountain Project, Wikipedia. Sperrt eine Seite, eine andere nehmen. `daten/routen.json` und `daten/lager_und_huetten.json` sind der Ausgangspunkt (dort stehen schon Quellen und Abschnitte), die alten Werte fels und eis darin sind unzuverlässig und werden neu bestimmt.
- Am Ende je Ziel prüfen: gültiges JSON, jede Route hat Wegpunkte mit Höhen, die nach oben führen, und Abschnitte ohne Lücke.

## Ergänzungen seit dem Yosemite-Tal (17.12.2026)

- **`"verlauf":"gelaende"`** an einer Route heißt, dass sie nicht durch die Wand läuft, sondern über das Gelände (Abstieg, Wanderweg, Plattenroute auf dem Rücken eines Doms). Das Programm sucht dann keine Wandpunkte.
- **Leichteste Route und üblicher Abstieg** braucht jedes Ziel. Fehlen sie in `daten/routen.json`, bekommen sie eine Kennung `MM_NEU_ZIEL_NAME`.
- **Orte ohne Berg.** Was in einem Tal stand (Straßen, Wege, Zeltplätze, Unterkünfte, Rettung, Läden), kommt in eine eigene Datei ohne Routen. Jeder Ort bekommt zusätzlich `"dienst"`, einer von `strasse`, `weg`, `zeltplatz`, `unterkunft`, `rettung`, `einkauf`, und das Baujahr.
- **Linien aus dem Modell.** Gibt es kein Topo, wird die Linie auf eine Säule des Wandnetzes gelegt (`recherche/massiv_09/yosemite_routen.py`). Dann stimmen die Höhen der Wegpunkte von selbst, und `genau` ist `geschätzt`.
- **Kein Gehgelände in schweren Abschnitten.** Ein Abschnitt ab Fels 3 muss dort liegen, wo das Gelände auch steil ist. Für Zustieg, Ausstieg und Gipfelplatten eigene Abschnitte mit Fels 0 bis 2 anlegen. Bänder und Lagerplätze als Ort eintragen.
- **Abseilstellen.** Wo auf einem Abstieg abgeseilt wird, kommt ein eigener Abschnitt mit `"abseilen": true` und `"hoehe_m"` hin, `fels` und `eis` sind dort 0. Nie einen kleinen Klettergrad eintragen, nur weil man dort abseilt. `wert_fels` der Route ist die schwerste Stelle ohne die Abseilabschnitte. Auf Wegen über das Gelände erkennt das Programm steile Stufen (über 60 Grad) auch selbst als Abseilstelle.

## Ergänzungen nach dem Vergleichstest mit Sonnet (20.12.2026)

Sonnet hat Sentinel Rock und Washington Column noch einmal recherchiert (`recherche/test_sonnet/`). Jahr und Erstbegeher stimmten bei 7 von 7 Routen mit dem vorhandenen Stand überein, stichprobenweise geöffnete Quellen auch. Sonnet darf deshalb die Routenrecherche machen. Vier Punkte sind dabei genauer zu beachten.

- **Rang bis 1962 richtig einordnen.** Ein kleines Team, das in einem Zug von unten nach oben klettert, alles selbst trägt und keine Fixseile hängen lässt, zählt als Alpinstil (4), auch wenn es Tage dauert und Haken schlägt. Selbstständig (3) ist es nur mit Fixseilen, die stehen bleiben oder zum Auf- und Absteigen dienen.
- **Gipfelhöhe aus dem Gelände.** Die Höhe kommt aus `daten/massivliste.json` und wird am Höhenraster geprüft. Nennt eine Quelle etwas anderes, steht das unter `offen`. Beispiel Washington Column, dort liegt der Kopf der Säule auf rund 1.800 m, Wikipedia nennt 1.935 m.
- **Einstieg nicht aus der Länge rechnen.** Wo keine Quelle die Höhe des Einstiegs nennt, den Wandfuß am Höhenraster ablesen (`werkzeug/karten/hoehe.py`), nicht Gipfel minus Routenlänge nehmen.
- **Namen.** In `daten/routen.json` stehen teils Spielnamen. Im Feld `erstbegeher` der Recherche stehen die echten Namen aus den Quellen. Abweichungen müssen nicht gemeldet werden.

## Ergänzungen für die Welle 1 (20.12.2026)

Eiger, Mönch und Jungfrau sind geprüft und brauchbar. Aufgefallen ist, dass an Mönch und Jungfrau bei den meisten alten Routen das Jahr leer blieb. Deshalb gilt ab jetzt zusätzlich:

- **`vor_1963`** steht an jeder Route, `true`, `false` oder `null`, wenn es wirklich offen ist. Das Spiel beginnt im Januar 1963 und muss wissen, was es da schon gibt. Auch ohne genaues Jahr lässt sich das oft sagen, zum Beispiel aus alten Führern oder weil ein Artikel von vor 1963 die Route nennt.
- **Jahr nicht gleich leer lassen.** Für jede Route mindestens drei verschiedene Suchen nach Jahr und Erstbegehern, auch in der Landessprache des Bergs und auf der eigenen Seite des Erstbegehers. Ist die Erstbesteigung des Bergs belegt und lief sie nach allem, was man weiß, über diese Route, kommt ihr Jahr hinein. Dann steht `"jahr_genau":"wahrscheinlich"` dabei, sonst `"belegt"`. Erfinden bleibt verboten.
- **`"gleich_wie":"ID"`** steht am leichtesten Weg oder Abstieg, wenn er genau dieselbe Linie wie eine andere Route ist. Dann müssen die Wegpunkte und Abschnitte beider Einträge gleich sein.
- **Nur ein Name.** Gibt eine Route außer dem Namen nichts her, bekommt sie trotzdem einen Eintrag mit Stufe C, und `offen` beginnt mit „Nur der Name ist belegt.“
- **Prüfen.** Vor jedem Hochladen `python3 recherche/pruefen_recherche.py DATEI` laufen lassen. Erst hochladen, wenn am Ende `ok` steht.

## Nachgeschärft nach dem ersten Durchgang der Welle 1 (20.12.2026, abends)

Die Stücke 1.1 bis 2.2 waren in rund 25 Minuten fertig und sind so nicht brauchbar. Bei 331 von 357 Einträgen steht nur eine einzige Quelle, meist die Wikipedia-Seite des Bergs. Die Abschnitte sind aus einem Schema erzeugt („Gletscherbruch (Abschnitt 2)“), und die Namen der Wegpunkte sind verrutscht (der Nordsattel am Everest steht auf 6.400 statt rund 7.020 m, der Gipfel auf 8.700). Deshalb gilt:

- **Jede Route einzeln recherchieren.** Nie ein Programm Routen, Abschnitte oder Wegpunkte aus `daten/routen.json` erzeugen lassen. Ein Programm darf nur Höhen ablesen, speichern und prüfen.
- **`gesucht`** steht an jeder Route, eine Liste der wirklich benutzten Suchanfragen. Mindestens 3, und mindestens 5, wenn am Ende nur eine Internetseite etwas hergab. Die Wikipedia-Seite des Bergs allein reicht nie.
- **Quellen für den Himalaya und den Karakorum.** American Alpine Journal, Himalayan Journal, Alpine Journal, Himalayan Database, alpinist.com, explorersweb.com, planetmountain.com, SummitPost, Wikipedia in anderen Sprachen. Ist eine Seite gesperrt, nach dem Titel oder den Namen suchen, oft steht derselbe Bericht woanders.
- **Wegpunkte haben den Namen des Orts, an dem sie liegen, und dessen echte Höhe.** Der Gipfel ist immer der letzte. Endet eine Route vorher, steht `"endet_unter_gipfel":true` dabei. Dieselbe Stelle hat an allen Routen des Bergs dieselbe Höhe.
- **Abschnitte beschreiben diese eine Route** mit echten Namen oder in Worten, was dort ist („Couloir unter dem Felsband“). Durchnummerierte Abschnitte sind verboten.
- **Am Ende jedes Bergs** drei Angaben selbst noch einmal gegen die Quelle halten und das Ergebnis ins Commit schreiben.

## Jedes Ziel bekommt Routen (21.12.2026, P319)

Jedes Ziel auf einer Liste bekommt echte Routen, auch wenn in `daten/routen.json` dafür 0 steht. Hat ein Gebiet keine Wand ab rund 300 m, gilt dort die Regel der Klettergärten. Dann kommen die bekanntesten Routen je Wand hinein, höchstens zehn, jede mit Verlauf, Grad, Jahr und Erstbegehern.

## Dateinamen (21.12.2026)

Der Dateiname ist die Kennung des Ziels, darin wird jedes der Zeichen `< > : " / \ | ? *` durch `_` ersetzt, weil Windows sie in Dateinamen nicht erlaubt. Aus `NEU|Mont Blanc|Pointe Whymper` wird also `NEU_Mont Blanc_Pointe Whymper.json`. Im Feld `ziel` der Datei bleibt die Kennung unverändert. Die Pfade in allen Listen sind schon so geschrieben, das Prüfprogramm kennt die Regel.

## Nebengipfel und Grenzen (21.12.2026, P215, P319)

Nebengipfel (Ziel mit `NEU` und `nebengipfel_von`) bekommen eine oder zwei echte Routen, wenn sie bekannt sind, sonst keine. Für sie wird nicht lange gesucht. Die Obergrenze von zehn Routen je Fels oder Wand gilt nur für neu gesuchte Routen. Was schon in `daten/routen.json` steht, bleibt immer drin. Einträge der Art `ATTEMPT` sind Versuche, keine fertigen Routen.

## Abenteuer (21.12.2026, P46, P331)

Eine Datei je Abenteuer in `recherche/abenteuer/`, Name wie in `recherche/LISTE_ABENTEUER.md`. Jedes Abenteuer hat genau eine Route. Prüfen mit `python3 recherche/pruefen_abenteuer.py <datei>`.

```
{
  "ziel": "ADV_...", "name": "...",
  "start": {"name": "...", "lat": 0, "lon": 0}, "ende": {"name": "...", "lat": 0, "lon": 0},
  "laenge_km": 0,
  "wegpunkte": [{"name": "...", "lat": 0, "lon": 0, "z": 0, "km": 0, "genau": "belegt oder geschätzt"}],
  "abschnitte": [{"name": "...", "von_km": 0, "bis_km": 0, "boden": "Inlandeis, Sastrugi, Sand, Dünen, Fels, Geröll, Dschungel, Packeis, Gletscher oder Schnee", "hoehe_von": 0, "hoehe_bis": 0, "gefahren": ["Spalten", "offene Rinnen", "Sandsturm", "Hitze", "Flüsse", "..."]}],
  "jahreszeit": {"monate": "...", "temperatur": "...", "wind": "..."},
  "rekorde": [{"art": "erster, schnellster, winter oder allein", "jahr": 0, "wer": "...", "quelle": "..."}],
  "stand_1963": "Was bis Ende 1962 schon gemacht war",
  "anreise": {"wie": "...", "ab_jahr": 0, "erlaubnis": "..."},
  "stationen": [{"name": "...", "baujahr": 0, "lat": 0, "lon": 0}],
  "varianten": "Andere Strecken oder Stile aus daten/routen.json, die nicht die Route sind",
  "quellen": ["..."], "bemerkung_fehlend": "..."
}
```

Die Abschnitte schließen lückenlos aneinander an, vom km 0 bis `laenge_km`. Der Boden entscheidet das Tempo (P96), die Gefahren die Ereignisse.

## Jede Route einzeln suchen (24.12.2026)

Beim Prüfen fiel auf, dass manche Chats nur vier oder fünf Sammelsuchen je Berg machen und dieselbe Suchliste in alle Routen kopieren. Jahr und Erstbegeher stimmen dann meist, aber der Verlauf bleibt grob, und die schwerste Stelle liegt auf der Karte am falschen Ort. Deshalb gilt:

- Für jede Route mit Stufe A oder B in `wichtig` mindestens eine eigene Suche mit ihrem Namen, die nach dem Verlauf fragt (Seillängen, Topo, Beschreibung, Tourenbericht).
- `gesucht` enthält nur Suchen, die dieser Route gegolten haben. Sammelsuchen zum ganzen Berg höchstens zusätzlich.
- Steht der Verlauf in einer Quelle, kommen ihre Abschnitte mit Längen und Graden hinein, nicht nur unterer, mittlerer und oberer Wandteil.
- Endet eine Route nicht am Gipfel, sondern an einem Turm, Grat oder Band, steht das dabei (`endet_unter_gipfel`).
- Zwei Routen am selben Berg haben nie genau dieselbe Linie (P336). Ist nur bekannt, an welcher Wand, Kante oder Rinne eine Route liegt und wie schwer sie ist, bekommt sie dort eine eigene geschätzte Linie, die zu Länge und Grad passt, Stufe C, mit Vermerk in `offen`. Jahr, Grad und Erstbegeher werden nie geschätzt.
- `ohne_linie` nur, wenn nicht einmal die Wandseite bekannt ist.
- Liegt ein Berg in `daten/massivliste.json` erkennbar am falschen Ort (mehr als 2 km), die richtige Lage nehmen und im Abschlussbericht nennen.
- Geprüft wird ab Block M7 mit `python3 recherche/pruefen_recherche.py --streng <datei>`. Dann zählen kopierte Suchlisten, fehlende eigene Suchen und gleiche Linien als Fehler.
- **Durcharbeiten bis zum letzten Ziel.** Der Auftrag ist der ganze Block. Nach einem fertigen Ziel hochladen und sofort mit dem nächsten weitermachen, ohne Zwischenbericht und ohne auf ein „weiter“ zu warten. Der Auftraggeber gibt für den ganzen Block so viele Suchen frei, wie er braucht. „Fertig“ heißt, dass alle Ziele des Blocks abgehakt sind.
- **Seiten öffnen geht vor Suchen.** Alle Chats teilen sich eine Grenze für die Websuche. Sind zu viele gleichzeitig dran, ist die Suche für alle eine Zeit lang gesperrt (Meldung 429). Seiten öffnen geht dann weiter. Deshalb zuerst die Übersichtsseite des Bergs oder Gebiets öffnen (SummitPost, Mountain Project, theCrag, Wikipedia, Tourenportale) und von dort den Links zu den einzelnen Routen folgen. Gesucht wird nur, was dort fehlt.
- Eine geöffnete Seite, die den Verlauf dieser Route beschreibt, zählt wie eine eigene Suche. In `gesucht` steht dann „Seite geöffnet“ mit Adresse und Name der Route. Nur eintragen, was wirklich geöffnet und gelesen wurde.
- Ist die Suche gesperrt, mit geöffneten Seiten, Schreiben, Prüfen und Hochladen weitermachen. Die Suche frühestens nach zehn Minuten wieder probieren, nicht ständig, und nicht auf anderem Weg umgehen. Auch eine einzelne Seite, die gesperrt ist, wird nicht umgangen, dann eine andere Quelle nehmen.
- Ein Ziel wird erst abgehakt, wenn alle Regeln erfüllt sind. Schneller werden darf es nicht dadurch, dass Routen fehlen oder Suchlisten kopiert werden.
- **Auch das Öffnen von Seiten hat eine Grenze je Stunde.** Kommt die Meldung, dass sie aufgebraucht ist, geht es zur nächsten vollen Stunde weiter. Bis dahin schreiben, prüfen und hochladen, dann weitermachen, ohne auf eine Nachricht zu warten.
- **Namen in lateinischer Schrift.** Erstbegeher und Routennamen stehen immer in lateinischer Schrift, Vorname zuerst (Togio Ogawa). Die Originalschrift kann beim Routennamen in Klammern dahinter stehen, bei Personen in `offen`. Ist die Lesung eines Namens nicht belegt, steht das in `offen`.
