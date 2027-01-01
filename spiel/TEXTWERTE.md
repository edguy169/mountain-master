# Welche Werte die Texte am Berg benutzen dürfen

Aus dem Programm erzeugt mit `dotnet run -- textwerte`, nicht von Hand ändern. Gezählt in 1.000 Touren (Nose, Eiger Nordwand, Eiger Westflanke, Jebel Rum, eine bis vier Personen) und 12 Expeditionen am Everest.

**So benutzt man sie**

- Im Satz in geschweiften Klammern: `{meter}`, `{helfer}`, `{wo}`. Ein Wort (Art Wort) steht nie im Satz, es sucht nur die Fassung aus.
- Als Bedingung: `"wenn": {"grund": "wetter", "meter_ab": 10}`. Die Regeln dazu stehen in `daten/ereignisliste.json` unter bedingungen.
- Fehlt ein Wert, kommt die Fassung einfach nicht. Es bleibt nie eine Lücke leer. Zu jedem Ereignis muss es deshalb Fassungen geben, die ohne Werte auskommen, außer er ist immer da.
- `{er}`, `{ihn}`, `{sein}` und so weiter richten sich nach Mann oder Frau. `{er_helfer}` meint den Helfer.
- Orte: `{wo}`, `{wohin}`, `{von_wo}`, `{darueber}`, `{darunter}`, dazu `{naechster_…}`, `{letzter_…}`, `{ziel_…}`, `{gegenueber_…}`, `{wohin_ort_…}`, `{von_ort_…}` mit name, den, wo, wohin, von_wo, darueber, darunter.

## Was die Werte heißen

| Wert | Art | Bedeutung | Bei jedem Ereignis |
|---|---|---|---|
| `alle_gesund` | Wort | Alle leben und keinem fehlt etwas Ernstes |  |
| `andere_oben` | Wort | Waren die anderen oben |  |
| `anderer` | Person | Der Anführer der anderen Gruppe |  |
| `antwort` | Wort | Was er geantwortet hat |  |
| `arbeit` | Wort | Was heute zu tun ist oder war |  |
| `art` | Wort | Was für eine Gruppe es ist |  |
| `auf_dem_weg` | Wort | Kommt es auf ihrem Weg herunter |  |
| `aufgebrochen` | Wort | Waren sie schon aufgebrochen |  |
| `ausgeloest` | Wort | Haben sie die Lawine selbst losgetreten oder kam sie von oben |  |
| `besser` | Wort | Ist es besser oder schlechter als vorhergesagt |  |
| `bis_uhr` | Uhr | Bis zu dieser Uhrzeit |  |
| `bis_umkehrzeit` | Zahl | Volle Stunden bis zur ausgemachten Umkehrzeit | ja, soweit es ihn dort gibt |
| `boden` | Wort | Worauf sie stehen | ja, soweit es ihn dort gibt |
| `brille` | Wort | Hat er seine Brille noch | ja, soweit es ihn dort gibt |
| `deine_last` | Kilo | So viel trägt der Spieler | ja, soweit es ihn dort gibt |
| `ding` | Teil | Um welches Teil der Ausrüstung es geht |  |
| `dunkel_abstieg` | Wort | Wird es im Abstieg dunkel |  |
| `ersatz` | Wort | Hat er noch eine volle Flasche |  |
| `erzaehlt` | Wort | Wie viel die anderen vom Weg erzählt haben |  |
| `essen_tage` | Zahl | Für so viele Tage reicht das Essen noch | ja, soweit es ihn dort gibt |
| `fehlen` | Wort | tot oder vermisst |  |
| `fehlt_kilo` | Kilo | So viel fehlt im Lager noch |  |
| `flaschen` | Zahl | Volle Flaschen Sauerstoff | ja, soweit es ihn dort gibt |
| `folge` | Wort | Was daraus wurde |  |
| `fuer` | Person | Für wen es ist |  |
| `funk` | Wort | Haben sie ein Funkgerät | ja, soweit es ihn dort gibt |
| `geflickt` | Wort | Ließ es sich flicken |  |
| `gegen` | Wort | Was sie dafür geben |  |
| `gegenueber` | Ort | Der Gipfel gegenüber | ja, soweit es ihn dort gibt |
| `gegenueber_richtung` | Wort | In welcher Himmelsrichtung er steht | ja, soweit es ihn dort gibt |
| `gehalten` | Wort | Hat das Seil gehalten |  |
| `gerufen` | Wort | Ist schon Hilfe gerufen |  |
| `gipfeltag` | Wort | Ist es der Gipfeltag |  |
| `groesse` | Wort | Wie groß die Lawine war |  |
| `grund` | Wort | Warum |  |
| `halt` | Wort | Was den Sturz gehalten hat |  |
| `handschuhe` | Wort | Hat er seine Handschuhe noch | ja, soweit es ihn dort gibt |
| `helfer` | Person | Wer geholfen hat |  |
| `helm` | Wort | Hat er einen Helm | ja, soweit es ihn dort gibt |
| `hilft` | Wort | Hat es geholfen |  |
| `hochtraeger` | Wort | Ist er Hochträger | ja, soweit es ihn dort gibt |
| `hoehe` | Meter | Wie hoch sie sind | ja, soweit es ihn dort gibt |
| `hoehe_lager` | Meter | Wie hoch das Lager steht |  |
| `hoffnung` | Wort | Lebt er vielleicht noch |  |
| `jahr` | Zahl | In welchem Jahr sie zuerst begangen wurde |  |
| `jahre` | Zahl | Vor so vielen Jahren |  |
| `jemand_dabei` | Wort | War jemand bei ihm |  |
| `kann` | Wort | Was er noch kann: normal gehen, langsam, gestützt, gar nicht | ja, soweit es ihn dort gibt |
| `kilo` | Kilo | So schwer |  |
| `klettern` | Wort | Mussten sie dort klettern |  |
| `konkurrenten` | Wort | Sind die anderen Konkurrenten |  |
| `laengen` | Zahl | So viele Seillängen |  |
| `lage` | Wort | Wo er liegt oder hängt |  |
| `lager` | Zahl | Nummer des Lagers, 0 ist das Basislager | ja, soweit es ihn dort gibt |
| `lager_zahl` | Zahl | So viele Lager stehen |  |
| `last` | Kilo | So viel trägt er | ja, soweit es ihn dort gibt |
| `lebt` | Wort | Lebt der, um den es geht | ja, soweit es ihn dort gibt |
| `letzter_ort` | Ort | Der letzte Ort mit Namen hinter ihnen, im Lager das Lager darunter | ja, soweit es ihn dort gibt |
| `letztes` | Wort | Ist es das oberste Lager |  |
| `leute` | Zahl | So viele sind beisammen, der Spieler mitgezählt | ja, soweit es ihn dort gibt |
| `los_uhr` | Uhr | Um wie viel Uhr es losgeht |  |
| `losgetreten` | Wort | Hat ihn jemand losgetreten |  |
| `meter` | Meter | So viele Meter |  |
| `meter_hinunter` | Meter | Höhenmeter bis zum Ende des Abstiegs | ja, soweit es ihn dort gibt |
| `meter_ueber_dir` | Meter | So weit ist der andere über ihnen | ja, soweit es ihn dort gibt |
| `meter_unter_dir` | Meter | So weit ist der andere unter ihnen | ja, soweit es ihn dort gibt |
| `meter_weiter` | Meter | Höhenmeter bis zum höchsten Punkt | ja, soweit es ihn dort gibt |
| `minuten` | Zahl | So viele Minuten |  |
| `mit` | Person | Wer mitgeht |  |
| `muede` | Wort | frisch, muede oder erschoepft | ja, soweit es ihn dort gibt |
| `naechster_ort` | Ort | Der nächste Ort mit Namen auf ihrem Weg, im Lager das nächste Lager | ja, soweit es ihn dort gibt |
| `naechstes_gelaende` | Wort | Die Geländeart des nächsten Abschnitts | ja, soweit es ihn dort gibt |
| `naechte` | Zahl | So viele Nächte |  |
| `nah` | Wort | Wie nah sie sich standen |  |
| `nass` | Wort | Ist er durchnässt | ja, soweit es ihn dort gibt |
| `neu` | Wort | Der neue Plan |  |
| `neu_wer` | Person | Wer es jetzt macht |  |
| `noch` | Wort | Ist davon noch etwas da |  |
| `oben` | Wort | Waren sie schon oben |  |
| `ort_hier` | Ort | Der Ort, an dem oder bei dem sie sind | ja, soweit es ihn dort gibt |
| `ort_lage` | Wort | da, darueber oder darunter, von ort_hier aus | ja, soweit es ihn dort gibt |
| `ort_stufe` | Wort | Wie gut der Ort bekannt ist: name, gelaende oder gemessen | ja, soweit es ihn dort gibt |
| `plaetze` | Zahl | So viele können dort schlafen |  |
| `platz_meter` | Meter | Höhenmeter bis dorthin | ja, soweit es ihn dort gibt |
| `platz_ort` | Ort | Der nächste Platz zum Schlafen auf ihrem Weg | ja, soweit es ihn dort gibt |
| `platz_richtung` | Wort | auf oder ab | ja, soweit es ihn dort gibt |
| `platz_weg` | Meter | So viele Meter Weg sind es bis dorthin | ja, soweit es ihn dort gibt |
| `posten` | Wort | Um welche Aufgabe es geht |  |
| `prozent` | Zahl | So viel vom Weg ist fertig |  |
| `reserve` | Wort | War er als Ersatz dabei |  |
| `richtung` | Wort | auf oder ab |  |
| `richtung_andere` | Wort | Wohin die anderen gehen |  |
| `sauerstoff` | Wort | Atmet er gerade aus der Flasche | ja, soweit es ihn dort gibt |
| `schnee_cm` | Zentimeter | So hoch liegt der neue Schnee |  |
| `seil` | Wort | Wie sie gesichert waren |  |
| `seite` | Wort | links oder rechts, wohin es weitergeht | ja, soweit es ihn dort gibt |
| `sieht` | Wort | Hat er es bemerkt |  |
| `sofort` | Wort | War er sofort tot |  |
| `sommer` | Wort | Ist Sommer |  |
| `statt` | Person | Für wen er geht |  |
| `steil` | Wort | Wie steil es ist |  |
| `stelle_am_koerper` | Wort | finger oder zehen |  |
| `stufe` | Wort | Wie schlimm |  |
| `stunden` | Zahl | So viele Stunden |  |
| `sturm` | Wort | Kommt Sturm |  |
| `sucher` | Zahl | So viele suchen |  |
| `tag` | Zahl | Der wievielte Tag der Tour oder Expedition | ja, soweit es ihn dort gibt |
| `tage` | Zahl | So viele Tage |  |
| `tage_weg` | Zahl | So viele Tage ist es noch bis ins Tal |  |
| `tot_geglaubt` | Wort | Hielt man ihn für tot |  |
| `um_wen` | Person | Um wen es geht |  |
| `unfall` | Wort | Was für ein Unfall |  |
| `unterwegs` | Zahl | Stunden seit dem Aufbruch dieser Gruppe | ja, soweit es ihn dort gibt |
| `ursache` | Wort | Woran jemand gestorben ist |  |
| `verletzt` | Wort | Wie schlimm seine schlimmste Verletzung oder Krankheit ist | ja, soweit es ihn dort gibt |
| `verletzung` | Zustand | Welche Verletzung oder Krankheit |  |
| `verschuettete` | Zahl | So viele sind verschüttet |  |
| `versuch` | Zahl | Der wievielte Versuch |  |
| `von` | Person | Von wem es kam |  |
| `von_lager` | Zahl | Nummer des Lagers, von dem sie kommen |  |
| `von_ort` | Ort | Der Ort, von dem sie kommen |  |
| `vorn` | Person | Wer vorsteigt |  |
| `was` | Wort | Was |  |
| `was_anders` | Wort | Was der andere will |  |
| `weg` | Name | Die Route, um die es geht |  |
| `wem` | Person | Wem es gehört oder gilt |  |
| `wer_kommt` | Wort | Wer als Hilfe kommt |  |
| `wert` | Zahl | Wie schwer die Stelle ist |  |
| `wert_gedacht` | Zahl | Für wie schwer sie sie hielten |  |
| `wessen` | Wort | Wessen Spur |  |
| `wieder` | Wort | War es schon einmal so |  |
| `wochenende` | Wort | Ist Wochenende |  |
| `wofuer` | Wort | Wofür |  |
| `wohin_ort` | Ort | Wohin es geht |  |
| `womit` | Wort | Womit oder wodurch |  |
| `worauf` | Wort | Worauf |  |
| `wovor` | Wort | Wovor sie gewarnt haben |  |
| `zahl` | Zahl | So viele |  |
| `zahl_haken` | Zahl | So viele Haken |  |
| `zelt` | Wort | Haben sie ein Zelt | ja, soweit es ihn dort gibt |
| `zelt_mitgenommen` | Wort | Haben sie ein Zelt mitgenommen |  |
| `ziel_ort` | Ort | Der höchste Punkt ihrer Tour, wenn er einen Namen hat | ja, soweit es ihn dort gibt |
| `zu_lager` | Zahl | Nummer des Lagers, in das sie gehen |  |
| `zu_spaet` | Wort | Wird es für die Umkehrzeit zu spät |  |
| `zuletzt` | Person | Wer es vorher gemacht hat |  |

## Die Werte, die es überall gibt

Wie oft sie da waren, über alle Ereignisse zusammen.

| Wert | Da in | Wörter oder Zahlen |
|---|---|---|
| `leute` | 100 % | 0 bis 36 |
| `unterwegs` | 93 % | 1 bis 188 |
| `tag` | 100 % | 1 bis 76 |
| `hoehe` | 100 % | 1099 bis 8291 |
| `meter_weiter` | 57 % | 0 bis 3523 |
| `meter_hinunter` | 45 % | 0 bis 1625 |
| `boden` | 93 % | fels, geroell, eis, schnee |
| `essen_tage` | 98 % | 0 bis 433 |
| `funk` | 100 % | nein, ja |
| `zelt` | 93 % | nein |
| `bis_umkehrzeit` | 9 % | 0 bis 12 |
| `lebt` | 34 % | ja, nein |
| `kann` | 34 % | selbst, geht_nicht, nur_gestuetzt |
| `helm` | 34 % | ja |
| `handschuhe` | 34 % | ja, nein |
| `brille` | 34 % | ja, nein |
| `nass` | 34 % | nein, ja |
| `muede` | 34 % | frisch, erschoepft, muede |
| `verletzt` | 34 % | keine, leicht, schwer, mittel, sehr_schwer |
| `sauerstoff` | 34 % | nein, ja |
| `last` | 34 % | 3,8 bis 16 |
| `deine_last` | 93 % | 3,8 bis 16 |
| `hochtraeger` | 3 % | nein, ja |
| `meter_ueber_dir` | 0 % | 10 bis 1030 |
| `meter_unter_dir` | 0 % | 20 bis 121 |
| `ort_hier` | 14 % | Ort |
| `ort_lage` | 14 % | da, darueber, darunter |
| `ort_stufe` | 93 % | gelaende, name |
| `naechster_ort` | 15 % | Ort |
| `letzter_ort` | 17 % | Ort |
| `ziel_ort` | 93 % | Ort |
| `platz_ort` | 51 % | Ort |
| `platz_meter` | 50 % | 1,5 bis 1643 |
| `platz_richtung` | 51 % | auf, ab |
| `platz_weg` | 51 % | 30 bis 3684 |
| `seite` | 28 % | rechts, links |
| `naechstes_gelaende` | 76 % | Leichter Fels, Steile Wand, Quergang, Weg und Geröll, Kamin, Fels mit Schnee und Eis, Firnhang, Felsgrat, Steiles und dünnes Eis, Firngrat, Verschneidung, Dach und Überhang, Platte, Riss |
| `gegenueber` | 44 % | Ort |
| `gegenueber_richtung` | 44 % | sued, suedwest, ost, suedost |
| `lager` | 7 % | 0 bis 4 |
| `flaschen` | 3 % | 1 bis 82 |

## Die Ereignisse

Hier stehen nur die Werte, die dieses Ereignis zusätzlich hat. Je 1.000 Touren heißt, in so vielen von 1.000 Touren kam es mindestens einmal. Ein Strich heißt, in den Probetouren kam es nicht vor, die Werte stehen dann aus dem Programm da, ohne Wörter.

### Weg

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `aufbruch` | Die Gruppe geht vom Ausgangspunkt oder vom Lager los | 1000 | – | {ort}, {uhr} |  |
| `einstieg` | Sie stehen am Fuß der Kletterei | 620 | – | {linie}, `seil` (ja), `wert` (3 bis 8) | `jahr` (1938 bis 1958) |
| `wird_steiler` | Vom Gehen wird es zum Klettern | 428 | – |  |  |
| `wird_leichter` | Die Kletterei hört auf, es wird Gehgelände | 161 | – |  |  |
| `neue_stelle` | Es wird schwerer, und er ist weniger als drei Punkte besser (P170) | 194 | – | {wer} | `grund`, `meter` (34 bis 127), `seil` (ja), `vorn` (Name), `wert` (0 bis 8) |
| `stelle_geschafft` | Eine Stelle, die ihm schwerfiel, liegt hinter ihnen | 152 | – | {wer}, `minuten` (5 bis 435), `versuch` (1 bis 4), `wert` (3 bis 8) |  |
| `gescheitert` | Fehlversuch, er steht wieder am Anfang der Stelle | 285 | – | {wer}, `versuch` (1 bis 2), `wert` (3 bis 8) | `grund` (zu_schwer, kraft, dunkel, nass, bruechig, griff_bricht), `seil` (gesichert, zusammen) |
| `griff_bricht` | Ein Griff bricht aus, er hält sich | 31 | – | {wer}, `seil` (gesichert, zusammen) | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `fuss_rutscht` | Ein Fuß oder eine Hand rutscht ab, er hält sich oder hängt kurz im Seil (Merkliste 38, ausgeschaltet) | – | – | {wer} | `seil` |
| `haken_stecken` | Hier stecken Haken von früher | 370 | – |  | `grund`, `jahr` (1938 bis 1958) |
| `alte_haken` | Die Haken hier sind alt und verrostet | 9 | – |  | `grund`, `jahr` |
| `spuren` | Tiefer Schnee, sie müssen spuren | 3 | – | {wer}, `schnee_cm` (33 bis 48) | `zuletzt` |
| `fremde_spur` | Sie finden eine Spur von anderen | – | – |  |  |
| `schnee_weich` | Der Firn wird in der Sonne weich | 83 | – |  |  |
| `bruchharsch` | Der Harsch bricht bei jedem Schritt | 16 | – |  |  |
| `markante_stelle` | Eine Stelle, die in der Karte einen Namen hat | – | – | {ort} |  |
| `platz_erreicht` | Sattel, Biwakplatz oder Absatz erreicht | 266 | – | {ort}, {uhr} |  |
| `verirrt` | Er merkt, dass sie nicht mehr auf der Linie sind (P286) | 10 | – | {wer} |  |
| `weg_gefunden` | Der Weg ist wieder da | 23 | – | {wer}, `stunden` (1 bis 19) |  |
| `umweg` | Sie nehmen einen anderen Weg um die Stelle | 106 | – | {wer}, `grund` (gefaehrlich, zu_schwer, kraft) | `weg` |
| `gelaende_neu` | Das Gelände wird anders, ein neuer Geländebaustein beginnt | 1000 | – |  |  |
| `leicht_voran` | Ein leichtes Stück läuft von selbst und wird in einem Satz erzählt | 239 | – |  |  |
| `gescheitert_wieder` | Derselbe Versuch scheitert schon zum dritten Mal oder öfter | 15 | – | {wer}, `grund` (zu_schwer, kraft), `seil` (gesichert), `versuch` (3 bis 6), `wert` (6 bis 7) |  |
| `firn_gefangen` | Jemand rutscht im Schnee ab und fängt sich noch | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `neue_linie` | Man klettert dort, wo noch niemand war | – | – |  | `grund` |
| `ans_seil` | Man legt das Seil an | 478 | – |  |  |
| `ohne_seil` | Man klettert ohne Seil in Gelände, wo ein Sturz tödlich wäre | 9 | – | {wer}, `grund` (freiwillig), `wert` (3 bis 4) |  |
| `rast` | Man macht Pause | 230 | – | `grund` (muede) |  |
| `schnell` | Man geht absichtlich schnell | 114 | – | `grund` (gefahr, dunkelheit, lange_tour, wetter) |  |
| `weg_nicht_gefunden` | Man hat den Weg gesucht und nicht gefunden | 15 | – |  | `stunden`, `tage` |
| `heiterer_moment` | Jemand macht einen Witz oder sagt etwas Albernes, ändert nichts | 225 | – | {wer} |  |
| `zustieg` | Man geht vom Ausgangspunkt zum Fuß des Bergs | 155 | – |  |  |
| `verstiegen` | Man hat die leichteste Linie verfehlt und steht an einer schwereren Stelle | 94 | – | {wer}, `wert` (4 bis 9), `wert_gedacht` (3 bis 8) |  |
| `beide_in_der_spalte` | Der Partner wird beim Spaltensturz mit hineingerissen | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `kaum_sicherung` | Der Vorsteiger erkennt, dass er kaum etwas zum Sichern hineinbekommt | – | – | {wer} | `wert` |
| `last_zu_schwer` | Jemand trägt mehr, als ihm guttut | 4 | – | {wer} | `kilo` (7,5 bis 11) |
| `spuren_wechsel` | Beim Spuren wird gewechselt | 2 | – | {wer}, `zuletzt` (Name) |  |
| `firn_hart` | Der Firn ist hart gefroren und trägt | 20 | – |  |  |
| `blankeis` | Wo sonst Firn liegt, ist blankes Eis | – | – |  |  |
| `fels_nass` | Der Fels ist nass | 301 | – |  |  |
| `fels_vereist` | Der Fels ist mit Eis überzogen | – | – |  |  |
| `eis_weich` | Das Eis ist zu warm und hält schlecht | 100 | – |  |  |
| `fels_bruechig` | Der Fels ist brüchig | 313 | – |  |  |
| `eis_hart` | Das Eis ist sehr kalt und splittert | – | – |  |  |
| `stelle_schwerer_als_gedacht` | Vor Ort zeigt sich, dass die Stelle schwerer ist, als man dachte | – | – |  | `wert`, `wert_gedacht` |
| `stelle_leichter_als_gedacht` | Vor Ort zeigt sich, dass die Stelle leichter ist, als man dachte | 146 | – | `wert` (4 bis 5), `wert_gedacht` (5 bis 8) |  |
| `andere_steigt_vor` | Ein anderer übernimmt den Vorstieg | 99 | – | {wer}, `grund` (muede, gescheitert, abwechselnd, verletzt), `zuletzt` (Name) |  |
| `ziehen` | Einer zieht den anderen am Seil über eine Stelle | 2 | – | {wer}, {wen} | `grund` (zu_schwer) |
| `bohrhaken` | Man setzt einen Bohrhaken, weil sonst nichts hält | – | – |  | `grund`, `zahl_haken` |
| `kein_zurueck` | Hinter einem liegt ein Stück, über das man kaum wieder zurückkommt | 168 | – | `grund` (zu_gefaehrlich, pendel) |  |
| `sackgasse` | Die gedachte Linie geht hier nicht weiter | – | – |  | `grund`, `steil`, `wert` |
| `spur_weg` | Die Spur ist zugeschneit oder verweht | 2 | – |  | `grund` (verweht), `wessen` (eigene) |
| `ueberschreitung` | Man geht vom einen Gipfel weiter zum nächsten | – | – | {ort} | `von_ort` |
| `rueckweg` | Am Fuß des Abstiegs. Sie gehen unten herum dorthin zurück, wo sie losgingen (P323) | 31 | – | {ort} |  |

### Seil

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `sturz_gehalten` | Er stürzt, das Seil oder der Partner hält. wen ist, wer sichert | 10 | – | {wer}, {wen}, `folge` (heil), `gehalten` (ja), `grund` (zu_schwer, griff_bricht), `halt` (gehalten), `helfer` (Name), `klettern` (ja), `seil` (gesichert), `versuch` (1 bis 3) | `ausgeloest`, `groesse`, `lage`, `losgetreten`, `meter` (2,4 bis 24), `stufe`, `verletzung`, `von`, `vorn` |
| `sturz` | Er stürzt und ist verletzt | 3 | – | {wer} | `ausgeloest`, `folge` (leicht, schwer), `gehalten` (ja), `groesse`, `grund` (zu_schwer), `halt` (gehalten), `helfer` (Name), `klettern` (ja), `lage`, `losgetreten`, `meter` (20 bis 24), `seil` (gesichert), `stufe` (leicht, mittel, sehr_schwer), `verletzung` (beinbruch, hand, schulter), `versuch` (1 bis 2), `von`, `vorn` |
| `absturz` | Nichts hält, er stürzt ab | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `absturz_seilschaft` | Er reißt die ganze Seilschaft mit | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `altes_fixseil` | Er merkt, dass das Fixseil nicht mehr gut ist (P99) | – | 83 | {wer}, `zahl` (1 bis 25) |  |
| `fixseil_reisst` | Das Fixseil reißt | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `fixseil_liegt` | Ein Stück Fixseil ist gelegt | – | – |  | `meter` |
| `abseilen` | Sie seilen ab | 355 | – | `laengen` (1 bis 10) |  |
| `seil_klemmt` | Das Seil lässt sich nicht abziehen (P125) | 99 | – | `folge` (geholt, abgeschnitten), `meter` (64 bis 1625) | `helfer` (Name) |
| `teil_verloren` | Ihm fällt etwas hinunter (P125) | 14 | 83 | {wer}, {teil} |  |
| `teil_kaputt` | Ein Teil der Ausrüstung ist kaputt | – | – | {wer}, {teil} |  |
| `teil_geflickt` | Er hat es geflickt | – | – | {wer}, {teil} | `ding`, `wem`, `womit` |
| `abklettern` | Man klettert eine schwere Stelle hinunter | 117 | – | `grund` (ohne_abseilen), `wert` (3 bis 7) | `meter` (34 bis 123), `seil` (ja), `vorn` |
| `teil_alt` | Ein Teil ist angeschlagen, hält aber noch | – | – | {wer} | `ding` |
| `haken_reisst` | Beim Sturz reißen ein oder mehrere Haken aus, der nächste hält | 4 | – | {wer} | `ausgeloest`, `folge` (schwer, heil, leicht), `gehalten` (ja), `groesse`, `grund` (zu_schwer, griff_bricht), `halt` (gehalten), `helfer` (Name), `klettern` (ja), `lage`, `losgetreten`, `meter` (2,4 bis 21), `seil` (gesichert), `stufe` (mittel, schwer, sehr_schwer), `verletzung` (beinbruch, gesicht, innere_verletzung), `versuch` (1 bis 2), `von`, `vorn` |
| `seil_kuerzer` | Man musste das Seil abschneiden und hat nur noch einen Teil davon | 55 | – | `grund` (geklemmt), `meter` (25) |  |
| `flicken_misslingt` | Das Flicken klappt nicht | – | – | {wer} | `ding`, `wem`, `womit` |
| `pendel` | Die Linie führt nur mit einem Pendel weiter, drüben liegt tiefer ein Riss oder Absatz (P346) | 150 | – |  |  |
| `pendel_klappt` | Er pendelt hinüber und hält sich fest (P346) | 150 | – | {wer}, `versuch` (1 bis 3) |  |
| `king_swing` | Er schafft den King Swing an der Nose (P346) | 76 | – | {wer}, `versuch` (1 bis 3) |  |
| `pendel_daneben` | Er greift beim Pendeln daneben und schwingt zurück (P346) | 18 | – | {wer}, `versuch` (1 bis 2) |  |
| `pendel_angeschlagen` | Er verfehlt beim Pendeln das Ziel und schlägt an die Wand (P346) | 1 | – | {wer} | `ausgeloest`, `folge` (schwer), `gehalten` (ja), `groesse`, `grund` (pendel), `halt` (gehalten), `helfer` (Name), `klettern` (ja), `lage`, `losgetreten`, `meter` (21), `seil` (gesichert), `stufe` (sehr_schwer), `verletzung` (ruecken), `versuch` (3), `von`, `vorn` |
| `pendel_hinueber` | Einer ist drüben, die anderen lassen sich am Seil hinüber (P346) | 110 | – |  |  |

### Wetter

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `wetter_kippt` | Er merkt, dass das Wetter umschlägt | 54 | – | {wer} |  |
| `schneefall` | Es beginnt zu schneien | 11 | – |  |  |
| `regen` | Es beginnt zu regnen | 61 | – |  |  |
| `wind` | Der Wind frischt auf | – | – |  |  |
| `nebel` | Nebel zieht auf, man sieht nicht mehr weit | 22 | – |  |  |
| `sturm` | Der Sturm ist da | – | – |  |  |
| `gewitter` | Gewitter | 17 | – |  |  |
| `wetter_besser` | Es klart auf | 71 | – |  |  |
| `wird_dunkel` | Es wird dunkel, bevor sie am Platz sind | 204 | – | {uhr} |  |
| `wird_hell` | Es wird hell | 264 | – | {uhr} |  |
| `ruhiger_moment` | Ein schöner oder stiller Moment, ändert nichts | 345 | – | {ort} |  |
| `sicht_frei` | Der Nebel reißt auf, und man sieht wieder | – | – |  |  |
| `sturm_vorbei` | Der Sturm lässt nach | – | – |  | `stunden`, `tage` |
| `grosse_kaelte` | Es wird sehr kalt | – | – |  |  |
| `hitze` | Es ist sehr heiß | 32 | – |  |  |
| `sonne_auf_schnee` | Die Sonne steht auf dem Schnee, und man hat keine Brille | – | – |  | `grund` |
| `dunkel_weiter` | Man geht oder klettert im Dunkeln weiter | 188 | – | `klettern` (ja, nein) |  |
| `vorhersage_falsch` | Das Wetter ist anders, als es vorhergesagt war | – | – |  | `besser`, `sturm` |
| `vorhersage_schlecht` | Die Vorhersage kündigt schlechtes Wetter an | – | – |  | `sturm`, `tage`, `womit` |
| `blitz_nah` | Auf dem Grat oder Gipfel schlägt der Blitz ganz in der Nähe ein | – | – |  |  |

### Gefahr

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `steinschlag_voraus` | Er erkennt Steinschlag auf dem Weg vor ihnen | 348 | – | {wer} |  |
| `steinschlag` | Steine kommen herunter und treffen niemanden | – | – |  | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `stein_trifft` | Ein Stein trifft ihn | 21 | – | {wer}, `folge` (tot, leicht, schwer), `klettern` (ja), `losgetreten` (nein), `seil` (gesichert) | `ausgeloest`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `lage`, `meter`, `stufe` (leicht, mittel, schwer, sehr_schwer), `verletzung` (rippen, hand, handgelenk, innere_verletzung, offene_wunde), `versuch`, `von`, `vorn` |
| `lawinenhang_voraus` | Er traut dem Hang nicht | 19 | – | {wer} |  |
| `kleine_lawine_trifft` | Eine kleine Lawine geht über ihn hinweg und begräbt ihn nicht (P101) | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `kleine_lawine_gesehen` | In Sichtweite rutscht eine kleine Lawine den Hang hinunter (P101) | – | – |  |  |
| `kleine_lawine_gehoert` | Ganz in der Nähe rutscht eine kleine Lawine ab, zu hören und nicht zu sehen (P101) | 17 | – |  |  |
| `beben` | Ein mittleres Erdbeben, alle am Berg spüren es | – | – |  |  |
| `beben_stark` | Ein starkes Erdbeben, alle am Berg spüren es | – | – |  |  |
| `beben_ringsum` | Das Erdbeben löst ringsum Lawinen aus | – | – |  |  |
| `lawine` | Eine Lawine geht nahe bei ihnen ab | – | – |  | `auf_dem_weg` |
| `lawine_trifft` | Die Lawine erfasst ihn | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `verschuettete`, `versuch`, `von`, `vorn` |
| `verschuettet` | Er liegt unter dem Schnee | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `ausgegraben` | wer gräbt wen lebend aus | – | – | {wer}, {wen} | `folge`, `minuten`, `verletzung` |
| `serac_voraus` | Er sieht einen Eisabbruch über dem Weg | – | – | {wer} |  |
| `eisschlag` | Eis bricht ab und trifft niemanden | – | – |  | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `eis_trifft` | Eis trifft ihn | 2 | – | {wer} | `ausgeloest`, `folge` (tot, schwer), `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern` (ja), `lage`, `losgetreten`, `meter`, `seil` (gesichert), `stufe` (schwer), `verletzung` (innere_verletzung), `versuch`, `von`, `vorn` |
| `spalten_voraus` | Er erkennt Spalten auf dem Weg | – | – | {wer} |  |
| `in_der_spalte` | Er ist in eine Spalte gefallen | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `aus_der_spalte` | Er ist wieder draußen | – | – | {wer} | `folge`, `helfer`, `meter`, `minuten`, `stunden`, `womit` |
| `wechte_voraus` | Er erkennt eine Wechte | 62 | – | {wer} |  |
| `wechte_bricht` | Die Wechte bricht unter ihm, das Seil hält | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `blitz` | Der Blitz schlägt bei ihnen ein und trifft ihn | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `beinahe` | Etwas ging gerade noch gut (P170) | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `spalte_gehalten` | Jemand bricht in eine Spalte ein, und die anderen halten ihn | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `spalte_fest` | Ein Versuch, aus der Spalte zu kommen, scheitert | – | – | {wer} | `grund`, `meter`, `womit` |
| `randkluft` | Man geht über die Randkluft | – | – |  |  |
| `schneebruecke` | Man geht über eine Schneebrücke | – | – |  | `seil` |
| `rinne_ruhig` | Es ist gefroren, und wo sonst Steine fallen, ist es still | 54 | – |  |  |
| `warnung_funk` | Beobachter sieht eine Gefahr (P243) | – | – | {wer} | `wovor` |
| `fixseile_weg` | Fixseile sind weg oder begraben (P99, P69, P102) | – | – |  |  |
| `warnung_rufen` | Leute aus einem anderen Team warnen vor etwas weiter oben | – | – | {wer} | `stunden`, `wovor` |
| `lawine_obenauf` | Die Lawine steht, und derjenige liegt obenauf oder schaut noch heraus | – | – | {wer} | `ausgeloest`, `folge`, `gehalten`, `groesse`, `grund`, `halt`, `helfer`, `klettern`, `lage`, `losgetreten`, `meter`, `seil`, `stufe`, `verletzung`, `versuch`, `von`, `vorn` |
| `graben` | Man sucht und gräbt nach einem Verschütteten | – | – |  | `verschuettete` |

### Not

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `schleppt_sich` | Er kann noch auf die Beine, und niemand kommt. Er schleppt sich allein hinunter. | – | – | {wer} | `gerufen`, `lage`, `stunden`, `verletzung` |
| `sitzt_fest` | Es geht weder hinauf noch zurück, ohne dass sie fast sicher stürzen | – | – |  | `grund`, `seil` |
| `haelt_kaum_noch` | Ohne Seil in der Wand geht die Kraft zu Ende | – | – | {wer} | `minuten` |
| `rufen_gehoert` | Auf ihr Rufen kommen andere Seilschaften aus der Nähe | – | – |  | `minuten` |
| `rufen_ohne_antwort` | Sie rufen um Hilfe, und niemand ist in Rufweite | – | – |  | `minuten` |
| `laesst_ihn` | wer bringt sich in Sicherheit und hilft wen nicht | – | – | {wer}, {wen} |  |
| `bei_ihm` | wer ist zu dem Abgestürzten hinuntergestiegen | – | – | {wer}, {wen} | `meter`, `minuten` |
| `einsatz_beginnt` | Sie lassen ihren Plan sein und gehen zu wen | – | – | {wer}, {wen} |  |
| `einsatz_vorbei` | Sie werden dort nicht mehr gebraucht | – | – |  |  |
| `einsatz_abgebrochen` | wer hilft wen nicht weiter | – | – | {wer}, {wen} |  |
| `kein_weg_hin` | Von hier kommen sie nicht zu ihnen | 1 | – |  |  |
| `hoert_not` | wen aus der eigenen Tour braucht Hilfe | 1 | – | {wen} |  |
| `braucht_hilfe` | Er kommt nicht mehr allein hinunter | 36 | – | {wer} | `gerufen`, `lage` (haengt, liegt), `meter`, `stunden`, `verletzung` (lungenentzuendung, beinbruch, innere_verletzung, handgelenk, ruecken) |
| `fremder_in_not` | Jemand aus einer anderen Gruppe braucht Hilfe | – | – |  | `minuten`, `um_wen`, `womit` |
| `wird_begleitet` | wer bringt wen hinunter | – | 42 | {wer}, {wen}, `grund` (krank, unfall), `zu_lager` (0) | `verletzung` |
| `wird_getragen` | Sie tragen ihn | 3 | – | {wen} | `verletzung`, `zu_lager` |
| `ruft_an` | Sie rufen die Bergrettung an, mit dem Telefon oder von einer Hütte | – | – | {wer} | `fuer`, `wer_kommt`, `womit` |
| `hilfe_gerufen` | Hilfe ist gerufen | – | – | {wer} | `fuer`, `tage`, `wer_kommt`, `womit` |
| `rettung_da` | Die Rettung ist da | 3 | – |  | `stunden` (9 bis 19), `womit` (zu_fuss) |
| `rettung_gescheitert` | Sie konnten ihm nicht mehr helfen | – | – | {wen} | `grund`, `stunden`, `ursache` |
| `gerettet` | Er ist in Sicherheit | 3 | – | {wen} | `gerufen` (ja), `lage` (liegt), `stunden` (10 bis 27), `verletzung` (beinbruch, ruecken), `womit` (bergrettung), `zu_lager` |
| `vermisst` | Er ist überfällig | 1 | – | {wen} | `tage` (1), `zahl` |
| `suche` | Sie suchen ihn | – | – | {wer}, {wen} | `sucher`, `tage`, `von_lager` |
| `gefunden_lebend` | Sie finden ihn lebend | – | – | {wer}, {wen} | `tage`, `ursache`, `verletzung`, `womit` |
| `gefunden_tot` | Sie finden ihn tot | – | – | {wer}, {wen} | `tage`, `ursache`, `verletzung`, `womit` |
| `zurueckgelassen` | wer lässt wen zurück (P130) | – | – | {wer}, {wen} | `hoffnung`, `verletzung` |
| `bleibt_bei_ihm` | wer bleibt bei wen, bis er stirbt | – | – | {wer}, {wen} | `nah`, `verletzung` |
| `tot` | Er ist tot | 13 | 42 | {wer}, {ursache}, `sofort` (ja) | `grund`, `halt`, `jemand_dabei` (ja), `meter`, `seil` (gesichert), `ursache` |
| `seilschaft_tot` | Eine ganze Seilschaft kommt nicht zurück oder stirbt zusammen | – | – |  | `ursache`, `zahl` |
| `abschied` | Man nimmt Abschied von einem Toten | 7 | – | {wer}, {wen}, `nah` (team), `ursache` (steinschlag, eisschlag) |  |
| `notruf_gehoert` | Man hört Rufe oder sieht ein Notsignal | – | – |  | `minuten`, `um_wen`, `womit` |
| `hilfe_angeboten` | Jemand meldet sich, um einen Verletzten hinunterzubringen oder zu suchen | – | – | {wer} |  |
| `hilfe_verweigert` | Jemand traut sich nicht zu helfen | – | – | {wer} |  |
| `keine_hilfe` | Von außen kann oder wird niemand kommen | – | – |  | `grund`, `um_wen` |
| `hubschrauber_wartet` | Der Hubschrauber kann bei diesem Wetter oder bei Nacht nicht fliegen | – | – |  | `bis_uhr`, `grund` |
| `hubschrauber_da` | Der Hubschrauber kommt | – | – |  | `stunden` |
| `suche_nichts` | Die Suche hat nichts gebracht | – | – | {wen} | `sucher`, `tage`, `wieder` |
| `suche_aufgegeben` | Die Suche wird aufgegeben, der Gesuchte gilt als verschwunden | – | – | {wen} | `tage` |
| `haelt_durch` | Ein Verletzter oder Kranker hält noch durch | 1 | – | {wer} | `gerufen` (ja), `lage` (liegt), `stunden` (15), `verletzung` (beinbruch) |
| `leeres_lager` | Man kommt allein zurück, und die anderen sind schon fort | – | – | {wer} | `tage` |
| `noch_jemand_da` | Man kommt nach langem Fehlen zurück, und die anderen sind noch da | – | – | {wer} | `tage` |
| `todgeglaubter_zurueck` | Jemand, den alle für tot hielten, kommt zurück | – | – | {wer} | `tage`, `womit` |
| `unfall_gehoert` | Man erfährt über Funk oder von anderen, dass am Berg etwas passiert ist | – | – |  | `um_wen`, `wohin_ort`, `womit` |
| `kommt_wieder_allein` | Ein Vermisster schafft es selbst zurück | – | 50 | {wer}, {ort}, {uhr}, `tage` (1) | `tot_geglaubt`, `verletzung` (lungenentzuendung, hoehenhusten, erfrorene_zehen) |

### Koerper

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `muede` | Energie unter 45 | 375 | – | {wer} |  |
| `erschoepft` | Energie unter 25 | 326 | 50 | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `stunden` (8 bis 10), `verletzung` |
| `leer` | Er kann nicht mehr weiter | 66 | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `kalt` | Finger oder Zehen werden taub | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `erfroren` | Er hat Erfrierungen | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `unterkuehlt` | Er kühlt aus | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `durchnaesst` | Er ist völlig durchnässt | 53 | – | {wer}, `grund` (regen, nasser_fels) | `ersatz`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `hunger` | Ihm fehlt Essen | 20 | – | {wer}, `grund` (zu_wenig), `stufe` (leicht), `verletzung` (hunger) | `ersatz`, `meter`, `stelle_am_koerper` |
| `durst` | Es gibt nichts mehr zu trinken | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `kopfweh` | Leicht höhenkrank | – | 75 | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `hoehenkrank` | Mittel oder schwer höhenkrank | – | 33 | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `oedem` | Lungen- oder Hirnödem, er muss sofort hinunter | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `krank` | Durchfall, Husten oder eine andere Krankheit | 26 | – | {wer}, `stufe` (schwer), `verletzung` (lungenentzuendung) | `ersatz`, `grund`, `meter`, `stelle_am_koerper` |
| `schneeblind` | Er sieht nichts mehr | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `verletzt_leicht` | Leicht verletzt | 5 | – | {wer}, {verletzung}, `seil` (gesichert), `stufe` (leicht) | `grund` (zu_schwer), `meter` (24) |
| `verletzt_schwer` | Mittel, schwer oder sehr schwer verletzt | 13 | 17 | {wer}, {verletzung}, `stufe` (schwer, mittel, sehr_schwer) | `grund` (zu_schwer, griff_bricht, pendel), `meter` (7,3 bis 22), `seil` (gesichert), `unfall` (sturz) |
| `versorgt` | wer versorgt wen | 5 | 42 | {wer}, {wen}, `was` (gepflegt, geschient) | `minuten` (60 bis 180), `verletzung` (hoehenkrankheit, beinbruch, handgelenk, lungenentzuendung, ruecken) |
| `besser` | Es geht ihm wieder besser | 31 | – | {wer} | `ersatz`, `gerufen` (nein), `grund`, `lage` (haengt, liegt), `meter`, `stelle_am_koerper`, `stufe` (mittel), `stunden` (1 bis 12), `verletzung` (lungenentzuendung, panik, innere_verletzung) |
| `flasche_an` | Er nimmt die Flasche | – | – | {wer} |  |
| `flasche_leer` | Seine Flasche ist leer | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `flasche_kaputt` | Das Atemgerät geht nicht mehr | – | – | {wer} | `geflickt` |
| `verschweigt` | Dem Spieler geht es schlecht, und die anderen wissen es nicht (P175) | – | 17 | {wer} |  |
| `fliegt_auf` | wer merkt, dass wen etwas verschwiegen hat | – | 17 | {wer}, {wen} |  |
| `angepasst` | Jemand kommt mit der Höhe gut zurecht | – | 92 | {wer} |  |
| `hitze_krank` | Die Hitze macht jemandem zu schaffen | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `rippe_vom_husten` | Beim Husten bricht eine Rippe | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `wunde_entzuendet` | Eine offene Wunde hat sich entzündet | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `tiefer_besser` | Weiter unten lässt die Höhenkrankheit oder das Ödem nach | – | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe`, `verletzung` |
| `wird_schlimmer` | Eine Verletzung oder Krankheit wird schlimmer | 4 | – | {wer} | `ersatz`, `grund`, `meter`, `stelle_am_koerper`, `stufe` (mittel, schwer), `verletzung` (knie, prellung, rippen, schulter) |
| `tabletten` | Er nimmt eine Schmerztablette oder ein Aufputschmittel (P121) | 18 | 17 | {wer}, `noch` (0 bis 31), `was` (schmerz, aufputsch) | `stufe` |
| `tabletten_zu_viel` | Es war eine zu viel, sie vergiftet ihn | – | – | {wer} | `noch`, `stufe`, `was` |
| `medizin` | Jemand bekommt Medizin gegen ein Ödem | – | – | {wer} | `helfer`, `noch`, `verletzung` |
| `fuesse_waermen` | Einer wärmt dem anderen die Füße oder Hände | – | – | {wer}, {wen} | `hilft`, `stelle_am_koerper` |
| `alte_verletzung` | Eine alte Verletzung bricht wieder auf | 4 | – | {wer} | `stufe` (mittel, schwer), `verletzung` (knie, prellung, rippen, schulter) |

### Kopf

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `schreck` | Er erschrickt und muss sich sammeln (P129) | 17 | 25 | {wer} | `grund` (beinahe_abgestuerzt, selbst_verletzt), `um_wen` |
| `schock` | Er sitzt nur noch da (P129) | 2 | 25 | {wer} | `grund`, `um_wen` |
| `panik` | Er klammert sich fest (P129) | 2 | – | {wer} | `grund` (tod_daneben), `klettern` (ja), `um_wen` (Name) |
| `panik_rennt` | Er rennt ungesichert los (P129) | 1 | – | {wer} | `grund` (tod_daneben), `klettern` (ja), `um_wen` (Name) |
| `panik_vorbei` | Er hat sich gefangen | 1 | – | {wer} | `grund` (von_selbst), `helfer` |
| `beruhigt` | wer beruhigt wen | 1 | – | {wer}, {wen} | `grund` (tod_daneben) |
| `zoegert` | Verfassung unter 40 | 2 | – | {wer} | `grund` (muede, stelle), `wert` (3) |
| `will_nur_runter` | Verfassung unter 10 | 1 | – | {wer} | `grund` (stelle), `wert` (5) |
| `trauert` | wer trauert um wen | 9 | – | {wer}, {wen}, `nah` (team) |  |
| `mut_gemacht` | Jemand macht einem anderen Mut | – | 8 | {wer}, {wen}, `grund` (trauer) |  |
| `kopf_muede` | Die Verfassung ist schlecht, man klettert deshalb schlechter | – | – | {wer} | `grund`, `wert` |
| `allein` | Man ist länger allein am Berg | 147 | – | {wer}, `stunden` (6 bis 131) |  |

### Entscheidung

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `will_weiter` | Er will weiter | 175 | – | {wer}, `grund` (wetter_haelt, gefaehrlich, keine_wahl, kein_weg, kraft, geht_gut, zeit_reicht, nicht_mehr_weit) | `zahl` (1 bis 3) |
| `will_umkehren` | Er will umkehren | 62 | – | {wer}, `grund` (gefaehrlich, zu_schwer, geht_gut, kein_weg, kraft) | `zahl` (1 bis 3) |
| `will_warten` | Er will warten | 5 | – | {wer}, `grund` (gefaehrlich, geht_gut, kein_weg) | `zahl` (1 bis 2) |
| `will_biwakieren` | Er will biwakieren | 96 | – | {wer}, `grund` (kraft, gefaehrlich, geht_gut, zu_spaet, kein_weg, wetter, zu_schwer) | `zahl` (1 bis 3) |
| `will_umweg` | Er will außen herum | 53 | – | {wer}, `grund` (gefaehrlich, geht_gut, zu_schwer, kein_weg) | `zahl` (1 bis 3) |
| `will_haken` | Er will Haken nehmen | – | – | {wer} |  |
| `wird_zu_heiss` | Es wird ihm zu heiß, er geht aber noch mit (P170) | 276 | – | {wer}, `grund` (gefaehrlich, zu_schwer, geht_gut, kraft, vorrat), `was` (weiter, umweg, schnell, umkehren, pause, biwak) |  |
| `uneinig` | Sie sind sich nicht einig | 405 | – | {wer}, {wen}, `grund` (gefaehrlich, geht_gut, kraft, zu_schwer, zu_spaet, wetter, unfall), `was` (weiter, pause, umkehren, abstieg, umweg, biwak, schnell, warten, suchen), `was_anders` (umkehren, pause, weiter, biwak, schnell, abstieg, umweg, warten, suchen) |  |
| `murrt` | Er geht mit und murrt | 116 | – | {wer}, `grund` (gefaehrlich, kraft, zu_schwer, zu_spaet), `was` (weiter, abstieg, pause, umweg, biwak, schnell, warten) |  |
| `widerspricht` | Er widerspricht laut, geht aber mit | 78 | – | {wer}, `grund` (gefaehrlich, zu_schwer, kraft, zu_spaet), `was` (weiter, biwak, umweg, abstieg, schnell, pause, warten) | `was_anders` |
| `weigert_sich` | Er weigert sich | 178 | – | {wer}, `grund` (gefaehrlich, kraft, zu_schwer), `was` (weiter, umweg, abstieg, pause, biwak, schnell, warten) |  |
| `fuehrer_entscheidet` | Der Führer hat das letzte Wort | – | – | {wer} | `was` |
| `fuehrer_umgestimmt` | wen stimmt den Führer um | – | – | {wer}, {wen} | `was` |
| `umkehr` | Die Gruppe kehrt um | 875 | 8 | {ort}, `grund` (gefaehrlich, weigerung, umkehrzeit, zu_langsam, zu_schwer, kraft, unfall, krank, geht_gut, verirrt) | `aufgebrochen`, `gipfeltag` |
| `umkehrzeit` | Die ausgemachte Uhrzeit ist erreicht (P177) | 67 | – | {wer}, {uhr} | `stunden` |
| `umkehrzeit_gebrochen` | Er geht trotzdem weiter | 1 | – | {wer}, {uhr} | `minuten` (10), `stunden` (1) |
| `zu_langsam` | Sie sind viel langsamer als geplant, der Vorrat reicht so nicht mehr (EICHEN-L) | – | – | {wer} | `tage`, `tage_weg` |
| `wetter_angesagt` | Der Wetterbericht meldet schlechtes Wetter, bevor sie wieder unten wären (EICHEN-L) | 8 | – | {wer}, `tage` (1 bis 7), `tage_weg` (4 bis 14) |  |
| `umgestellt_auf_haken` | Es geht nicht mehr frei, er zieht sich hoch (P126) | – | – | {wer} | `grund`, `versuch`, `wert` |
| `teilt_sich` | Die Gruppe teilt sich, wer geht hinauf, wen geht hinunter | 145 | – | {wer}, {wen} |  |
| `allein_weiter` | Er geht allein weiter | 62 | – | {wer} |  |
| `vertragen` | Der Streit ist vorbei | – | 83 | {wer}, {wen}, `grund` (arbeit_und_lasten, alter_streit, verletzt_oder_tot, sturmtage, gipfelteam) |  |
| `streit` | Es kracht zwischen zweien | 19 | 92 | {wer}, {wen}, `grund` (arbeit_und_lasten, verletzt_oder_tot, weiter_oder_umkehren, gipfelteam, alter_streit, sturmtage) | `wieder` (ja) |
| `umkehrzeit_ausgemacht` | Man macht vor dem Gipfeltag eine Uhrzeit zum Umkehren aus | – | 25 | {uhr} | `los_uhr` (6,5 bis 22), `stunden` (5 bis 9) |
| `einig` | Nach verschiedenen Meinungen ist man sich einig | 134 | – | `was` (weiter, pause, abstieg, biwak, umweg, schnell, warten, suchen) |  |
| `will_seil` | Jemand will ans Seil | 6 | – | {wer} |  |
| `entschuldigung_abgelehnt` | Jemand entschuldigt sich, und der andere nimmt es nicht an (P119) | – | 42 | {wer}, {wen}, `grund` (arbeit_und_lasten, gipfelteam, verletzt_oder_tot, alter_streit) |  |
| `steine_losgetreten` | Jemand hat Steine losgetreten und gibt es zu (P49) | – | – | {wer} |  |
| `ausrede` | Jemand hat Steine losgetreten und redet sich heraus (P49) | – | – | {wer} |  |
| `dank` | Jemand bedankt sich, weil man ihm geholfen hat (P49) | – | 58 | {wer}, `helfer` (Name) |  |
| `last_abgenommen` | Er nimmt einem Erschöpften die halbe Last ab (P130) | 10 | – | {wer}, {wen}, `kilo` (3,8 bis 5,5) |  |
| `treffpunkt` | Man macht Treffpunkt und Uhrzeit aus (P170) | 145 | – |  |  |

### Lager

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `lager_steht` | Ein Lager ist aufgebaut | – | 100 | {ort}, `hoehe_lager` (6123 bis 8291), `letztes` (nein, ja), `plaetze` (2 bis 14) | `zelt_mitgenommen` |
| `lager_erreicht` | Sie kommen im Lager an | – | 100 | {ort}, {uhr}, `arbeit` (zum_lager, runde), `hoehe_lager` (6123 bis 8291), `richtung` (auf) |  |
| `biwak` | Sie biwakieren | 135 | – | {ort} | `grund` |
| `biwak_im_seil` | Sie schlafen im Seil oder in der Hängematte | 177 | – |  |  |
| `schneehoehle` | Die Schneehöhle ist fertig | – | – | {wer} | `stunden` |
| `schneehoehle_misslingt` | Die Schneehöhle ist eingefallen | – | – | {wer} | `stunden` |
| `sitzen_fest` | Der Sturm hält sie im Lager fest | – | – | {tage} |  |
| `zelt_kaputt` | Der Sturm hat ein Zelt zerstört | – | 67 | {ort}, `grund` (schnee, wind), `noch` (0 bis 5), `zahl` (1) | `ersatz` |
| `lager_weg` | Das Lager ist weg | – | 58 | {ort}, `grund` (schnee, wind) |  |
| `zelt_gesichert` | Er geht hinaus und sichert das Zelt | – | 75 | {wer} |  |
| `vorrat_knapp` | Essen oder Gas reicht keinen Tag mehr | – | – |  | `tage`, `was` |
| `halbe_rationen` | Ab jetzt gibt es halbe Rationen | 20 | 17 | `tage` (1 bis 12) | `was` (essen) |
| `depot` | Sie legen ihre Last ab | – | 25 | {ort} | `grund` (nicht_weiter), `kilo` (4,5 bis 14), `was` (flaschen, essen) |
| `ruhetag` | Ein ruhiger Tag im Basislager, in der Hütte oder auf dem Zeltplatz | – | – |  |  |
| `ausruestung_geflickt` | Im Lager wird Ausrüstung geflickt | – | 83 | `ding` (helm, steigklemmen, steigeisen, pickel, seil) |  |
| `nacht` | Eine Nacht am Berg vergeht | 262 | – |  |  |
| `morgen` | Der Morgen nach einer Nacht am Berg | 76 | – |  |  |
| `vorrat_leer` | Es ist nichts mehr zu essen da | – | – |  | `tage_weg`, `was` |
| `windmauer` | Man baut eine Mauer aus Schnee gegen den Wind | – | – |  |  |
| `winterraum` | Die Hütte ist zu, nur der Winterraum ist offen | – | – |  |  |
| `posten_frei` | Posten fällt aus (P243) | – | 50 | `grund` (alle_oben, heim, tot), `posten` (funker, seilchef, arzt, verbindung) | `neu_wer` (Name), `um_wen` (Name) |
| `erzaehlt_vom_berg` | Jemand erzählt, was er über einen Berg weiß (P238) | – | 42 | {wer} |  |
| `partner_faellt_aus` | Einer aus der Seilschaft fällt aus (P309) | – | – | {wer}, {wen} | `arbeit`, `grund` |
| `zelt_eng` | Zwei sitzen lange im selben Zelt und gehen sich auf die Nerven (P49, P54) | – | 17 | {wer} | `mit` (Name) |
| `zelt_freunde` | Zwei sitzen lange im selben Zelt und verstehen sich gut (P49, P54) | – | 25 | {wer} | `mit` (Name) |
| `zelt_beschaedigt` | Ein Zelt ist angeschlagen, steht aber noch (P118) | – | 75 | `grund` (schnee, wind), `zahl` (1 bis 3) |  |
| `lager_verschneit` | Das Lager liegt unter Schnee (P118) | – | – | {ort} | `schnee_cm`, `stunden` |
| `depot_gefunden` | Man findet das Depot wieder (P118) | – | 25 | `kilo` (0,8 bis 23), `was` (flaschen, essen) |  |
| `depot_weg` | Das Depot ist nicht zu finden oder weggeweht (P118) | – | – |  | `grund`, `kilo`, `schnee_cm` |
| `zelte_flachgelegt` | Man legt die Zelte flach, bevor man das Lager verlässt oder ein Sturm kommt (P118) | – | 75 | {ort}, `grund` (sturm_kommt) |  |
| `huette_voll` | Die Hütte ist voll, sie schlafen auf dem Boden (P169) | – | – |  | `sommer`, `wochenende` |
| `lager_verlassen` | Sie finden ein altes Lager von anderen (P118) | – | – |  |  |
| `zelt_versetzt` | Sie nehmen ihr Zelt mit in ein anderes Lager | – | – | {ort} | `richtung`, `zu_lager` |
| `flaschen_abgelegt` | Er lässt volle Flaschen im Lager | – | – | {wer}, {ort} |  |
| `wartet_auf_wetter` | Er hat heute nichts zu tun, und der Plan weiß warum | – | 100 | {wer}, `grund` (pause, nicht_angepasst, schlechtes_wetter, andere_arbeiten, sturm, gipfelwetter, muede, abstieg, krank, ruhetag) |  |

### Leiten

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `plan_steht` | Der Leiter sagt, wie es weitergeht | – | 100 | {wer}, `lager_zahl` (3 bis 4), `tage` (75) |  |
| `plan_geaendert` | Der Leiter ändert den Plan (P178) | – | 58 | {wer}, `grund` (lager_weg, neuer_leiter) | `neu` (reparieren, nur_ein_gipfelteam), `von_lager` (2 bis 4) |
| `auftrag` | Der Leiter gibt jemandem einen Auftrag (P67) | – | 100 | {wer}, {wen}, {ort}, `arbeit` (lasten_tragen, hinunter, zum_lager, seile_pruefen, runde, fernglas, weg_vorbereiten, gipfelgang, flicken), `zu_lager` (0 bis 4) | `mit` (Name) |
| `auftrag_abgelehnt` | wer lehnt ab, wen ist der Leiter | – | 25 | {wer}, {wen} | `arbeit` (fernglas, seile_pruefen, weg_vorbereiten), `grund` (keine_lust, gefaehrlich, geht_gut) |
| `gutes_wetter_kommt` | Es soll gut werden, sie gehen los | – | 42 | {wer} |  |
| `gipfelteam` | Das Gipfelteam wird bestimmt (P236) | – | 42 | {wer}, `mit` (Name), `tage` (3 bis 4) |  |
| `nicht_im_gipfelteam` | Er ist nicht dabei | – | 42 | {wer}, `grund` (andere_staerker, helfer, nicht_fit), `reserve` (nein, ja) |  |
| `auf_eigene_faust` | Er geht ohne Auftrag los (P178) | – | – | {wer} | `grund` |
| `hochtraeger_weigern_sich` | Die Hochträger gehen heute nicht (P176) | – | – |  | `arbeit`, `grund` |
| `freie_hand` | Der Leiter lässt sie oben selbst entscheiden | – | – | {wer} |  |
| `leiter_sagt_nein` | Über Funk kommt ein Nein | – | – | {wer} | `stunden`, `worauf` |
| `funk_stumm` | Der Funk bleibt stumm | – | – |  | `fuer`, `grund` |
| `abbruch` | Der Leiter bricht ab (P181) | – | 92 | {wer}, `grund` (zeit_reicht_nicht, fertig, keiner_mehr_fuer_den_gipfel), `oben` (nein, ja) |  |
| `abbau` | Ein Lager wird abgebaut | – | – | {ort} |  |
| `anderes_ziel` | Das Ziel geht nicht mehr, und jeder überlegt, was er jetzt macht | – | 8 | {ort} |  |
| `arzt_rat` | Der Arzt sagt, dass jemand hinunter muss | – | – | {wer} | `stufe`, `um_wen`, `verletzung` |
| `versprechen_gebrochen` | Versprechen auf den Gipfelplatz wird gebrochen (P234) | – | – | {wer} | `grund`, `um_wen` |
| `funk_meldung` | Die Funkmeldung zur festen Zeit klappt (P176, P167) | – | 100 | `was` (alles_gut, wetter, ankunft, krank) |  |
| `funk_nichts_von_ihnen` | Von einer anderen Gruppe kommt zum zweiten Mal keine Meldung (P176, P178) | – | – |  | `tage`, `von_lager` |
| `melden_ja` | Der Leiter sagt Ja, wenn man sich für eine Gruppe oder den Gipfel meldet (P78, P119, P181) | – | – | {wer} | `grund`, `statt`, `um_wen`, `wofuer` |
| `melden_nein` | Der Leiter lehnt ab, wenn man sich meldet, und sagt warum (P78, P119, P181) | – | – | {wer} | `grund`, `statt`, `um_wen`, `wofuer` |
| `hinterher` | Jemand steigt einem, der vorne geht, ohne Auftrag nach (P178) | – | – | {wer} | `grund` |
| `leiter_sagt_ja` | Man fragt über Funk, und der Leiter ist einverstanden (P177) | – | – | {wer} | `stunden`, `worauf` |
| `erkundung_zurueck` | Die Erkundungstour ist zurück und erzählt, was sie gesehen hat (P171) | – | – |  | `grund`, `tage`, `was` |
| `fernglas` | Man hat den Berg lange mit dem Fernglas angesehen | – | 100 | `sieht` (ja, nein) | `tage` |
| `lasten_oben` | Die Lasten sind im oberen Lager | – | 100 | {ort}, `fehlt_kilo` (0 bis 1276), `kilo` (0 bis 232) |  |
| `pause_nach_tod` | Nach einem Todesfall ist ein paar Tage Pause | – | 42 | `tage` (3 bis 13), `um_wen` (Name), `zahl` (1) |  |
| `wer_macht_weiter` | Nach einem Todesfall wird jeder gefragt, ob er weitermacht | – | 58 | {wer}, `antwort` (macht_weiter, hat_genug) | `um_wen` (Name) |
| `heimgehen` | Jemand verlässt die Tour und geht heim | – | 67 | {wer}, `grund` (krank, verletzt), `verletzung` (lungenentzuendung, hirnoedem, lungenoedem, rippen, schulter) |  |
| `ein_hochtraeger_bleibt` | Einer der Hochträger bleibt unten, die anderen gehen | – | – | {wer} | `arbeit`, `grund` |
| `fixseil_ausgebessert` | Ein schlechtes Stück Fixseil ist ausgebessert | – | 83 | `grund` (schadhaft), `von_lager` (0), `zahl` (1 bis 25) |  |
| `auftrag_erledigt` | Eine Aufgabe ist gut erledigt | – | 100 | {wer}, `arbeit` (weg_vorbereiten) |  |
| `arbeit_am_weg` | Ein Tag Arbeit am Weg zum nächsten Lager, fertig ist er noch nicht | – | 100 | {ort}, `klettern` (ja), `prozent` (22 bis 99), `tage` (1 bis 3) |  |
| `neuer_leiter` | Der Leiter ist ausgefallen, ab jetzt führt ein anderer | – | 8 | {wer} | `grund` (tot), `zuletzt` (Name) |
| `gipfelgang_abgesagt` | Der Gang zum Gipfel fällt aus, bevor jemand oben umkehren musste | – | 25 | {wer} | `aufgebrochen` (nein, ja), `grund` (kraft) |

### Andere

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `andere_gruppe` | Sie treffen eine andere Gruppe | – | – |  | `andere_oben`, `anderer`, `art`, `richtung_andere` |
| `andere_ueber_ihnen` | Über ihnen klettert jemand und tritt Steine los | – | – |  | `anderer`, `zahl` |
| `zusammengeschlossen` | Beide Gruppen gehen zusammen weiter | – | – |  | `andere_oben`, `anderer`, `art`, `richtung_andere` |
| `getrennt_weiter` | Jede geht für sich | – | – |  | `andere_oben`, `anderer`, `art`, `grund`, `richtung_andere` |
| `vorbeigelassen` | Sie lassen die Schnelleren vorbei | – | – |  | `andere_oben`, `anderer`, `art`, `richtung_andere` |
| `konkurrenten` | Eine andere Gruppe will auch als Erste hinauf (P285) | – | – |  | `andere_oben`, `anderer`, `art`, `richtung_andere` |
| `andere_gesehen` | Man sieht andere Leute am Berg | – | – |  | `andere_oben`, `anderer`, `art`, `meter`, `richtung_andere` |
| `andere_kommen_herunter` | Eine Gruppe kommt von oben und erzählt, wie es dort ist | – | – | {wer} | `andere_oben`, `anderer`, `art`, `erzaehlt`, `richtung_andere` |
| `andere_waren_zuerst` | Eine andere Gruppe war zuerst oben | – | – |  | `andere_oben`, `anderer`, `art`, `richtung_andere`, `was` |
| `engstelle` | An einer Engstelle muss man auf eine andere Gruppe warten | – | – |  | `minuten` |
| `teilen_abgelehnt` | Eine andere Gruppe erlaubt nicht, dass man ihre Seile oder ihr Lager benutzt | – | – |  | `anderer`, `gegen`, `konkurrenten` |
| `teilen_erlaubt` | Man darf Seile, Spur oder Lager einer anderen Gruppe benutzen | – | – |  | `anderer`, `gegen`, `konkurrenten` |
| `ueberholt` | Man geht an einer langsameren Gruppe vorbei | – | – |  | `andere_oben`, `anderer`, `art`, `richtung_andere` |
| `zusammen_frage` | Eine andere Gruppe fragt, ob man zusammen weitergeht | – | – | {wer} | `andere_oben`, `anderer`, `art`, `richtung_andere` |
| `toter_gefunden` | Man findet jemanden, der vor Jahren verschwunden ist | – | – |  | `jahre`, `um_wen` |

### Gipfel

| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |
|---|---|---|---|---|---|
| `gipfel_nah` | Es fehlt nicht mehr viel | 126 | – | {ort} | `grund`, `jahr`, `kilo`, `schnee_cm`, `seil` |
| `gipfel` | Sie stehen oben | 56 | 25 | {ort}, {uhr} | `bis_uhr` (13 bis 15), `dunkel_abstieg` (nein), `zu_spaet` (nein) |
| `route_zu_ende` | Die Route ist mitten in der Wand zu Ende, einen Gipfel gibt es nicht (P340) | – | – | {ort}, {uhr} |  |
| `route_fertig` | Die Route ist weit unter dem Gipfel zu Ende, von dort gehen sie zu Fuß hinunter (FIX-13) | 64 | – | {ort}, {uhr} | `bis_uhr`, `dunkel_abstieg`, `zu_spaet` |
| `erste_oben` | Vor ihnen war noch nie jemand hier | – | – | {ort} | `was` |
| `vorgipfel` | Es ist nur der Vorgipfel, oder die Kraft reicht nicht weiter | – | – | {ort} | `wohin_ort` |
| `abstieg_beginnt` | Sie gehen hinunter | 120 | – | {ort}, {uhr} |  |
| `falsch_abgestiegen` | Der Abstieg ist nicht der, den sie wollten | 14 | – | {wer} |  |
| `zurueck` | Alle sind wieder am Ausgangspunkt | 414 | – | {ort}, `alle_gesund` (ja, nein), `oben` (nein, ja), `tage` (1 bis 7) | `fehlen`, `um_wen`, `zahl` |
| `unten_im_tal` | Der Abstieg endet in einem anderen Tal, an Straße oder Bahn, die Heimfahrt ist ein Satz (P323, FIX-13) | 74 | – | `alle_gesund` (ja), `oben` (ja), `tage` (3 bis 6) |  |
| `tour_zu_ende` | Die Tour ist vorbei | 488 | – | `alle_gesund` (ja, nein), `oben` (nein, ja), `tage` (1 bis 7) |  |
| `arbeit_getan` | Am Ziel einer Etappe ist die Arbeit dorthin getan (SPIELTEST-2, Punkt 14) | – | – |  |  |
| `tag_zu_ende` | Nach der Arbeit sind sie wieder im Lager | – | – |  |  |
| `gipfel_worte` | Jemand sagt oben etwas | 47 | – | {wer} |  |
| `andere_waren_hier` | Oben findet man Zeichen, dass schon andere hier waren | 29 | – | `was` (bekannte_route) |  |
| `abstieg_lang` | Der Abstieg zieht sich | 713 | – |  | `stunden` (4 bis 101) |
| `zurueck_ohne` | Man kommt zurück, und nicht alle sind dabei | 5 | – | {ort}, `alle_gesund` (nein, ja), `fehlen` (tot, vermisst), `oben` (nein), `tage` (1 bis 5), `um_wen` (Name), `zahl` (1 bis 2) |  |
| `anderer_abstieg` | Man nimmt einen anderen Weg hinunter als geplant | – | – |  | `grund`, `weg` |

