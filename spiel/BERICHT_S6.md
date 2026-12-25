# Bericht S6, Oberfläche

Stand 25.12.2026. Alle fünf Pakete und die Nachträge sind fertig und hochgeladen. Die Nachträge stehen gleich hier, die älteren Abschnitte darunter. Alles lief unter Linux mit Chrome und dem echten Kern. Das Fenster selbst ist nur übersetzt und lief noch nie unter Windows.

## Die Pakete

| Paket | Stand | Geprüft |
|---|---|---|
| S6.0 Protokoll | fertig | Sammelt im Speicher, schreibt einmal beim Schließen. Ein echter Absturz in einem eigenen Prozess wird noch geschrieben. Wird das Spiel im Taskmanager abgeschossen, geht das Protokoll verloren |
| S6.1 Vor der Tour | fertig | Start, Ziel, Team, vier Schritte für einen neuen Kletterer, Packliste, Profil, Menü, Einstellungen |
| S6.2 Auf Tour | fertig | Expedition, Wer macht morgen was, Planung, Frage, Am Berg, Notfall, Rucksäcke, ganze Tour und Vorräte zum Nachlesen, Bericht |
| S6.3 3D-Ansicht | fertig | Alle sieben Punkte, siehe Abschnitt S6.3 |
| S6.4 Seiten am Spiel | fertig | Eine ganze Tour vom Start bis zum Bericht, siehe Abschnitt S6.4 |
| S6 Nachträge | fertig | Rollen, Sturm, Abstieg, Pendeln, allein weiter, alle Karten, Nächte. Siehe Abschnitt S6 Nachträge |

# S6 Nachträge (25.12.2026)

Alles aus dem Auftrag ab „Nachtrag aus FIX-5b“ ist gebaut. Vor der Tour stehen jetzt alle Karten zur Wahl.

| Punkt | Was jetzt geht |
|---|---|
| Rollen im Team | In der Planung steht eine Zeile Rollen. Wer leitet, gibt sie dort mit Pfeilen weiter oder lässt sie jedem Besten geben |
| Frage im Sturm | Kommt als Blatt mit zwei Antworten, hinausgehen oder abwarten |
| Nachrichten über andere | Der Filter ist weg, sie kommen alle an |
| Abstieg nach dem Abbrechen | Im Kopf steht „The way down“. Es gibt nur noch einen Knopf, „Keep going down“. Er läuft bis unten durch und hält nur, wenn jemandem etwas passiert |
| Pendeln | An der Stelle heißt der Knopf „Swing across“ statt „Go on“. Text, Linie und Meinung zur Route kamen schon richtig an. Nur der Satz, dass die anderen nachkommen, fehlte in `daten/szenen.json` und kam nie |
| Allein weiter | Die Frage kommt als eigenes Blatt und steht danach auf der Expeditionsseite, bis man antwortet |
| Alle Karten | Ein Klick auf den Namen der Gegend öffnet ein Blatt: links elf Teile der Welt, rechts die Gegenden, oben eine Suche nach Gegend oder Berg. Kennt man dort im gewählten Jahr noch keine Route, steht das Jahr dabei („from 1978“), und beim Wählen springt das Jahr dorthin |
| Nächte (Z1) | „about 18 hours, a night to the top“ statt einer Zahl, die von 5 auf 14 springt |

Neue Karten erscheinen von selbst, sobald sie im Kartenprojekt liegen. Ihr Name und ihr Teil der Welt stehen in `kern/Seiten/Spiel/gegenden.json` und `texte/gegenden.*.json`. Fehlen sie dort, nimmt das Spiel den Namen aus der Liste des Kartenprojekts, und eine Prüfung wird rot.

## Dabei gefunden und behoben

- Auf den neuen Karten standen im englischen Spiel deutsche Routennamen. Jetzt übersetzt eine Wortliste (`titel.json`) alles, was kein Eigenname ist, rund 3.500 der 5.600 Namen. Eigennamen wie Schusterweg bleiben.
- Wer nacheinander zwei Gegenden in 3D ansah, bekam auf der zweiten die Satellitenbilder der ersten. So lag am Everest grüne Alpenwiese, auch auf dem alten Foto. Jetzt stimmen die Bilder.
- Die 3D-Ansicht schaute auf Berge ohne steile Wand fast senkrecht von oben. Jetzt sieht man K2, Fuji und Mount Vinson schräg von vorn.
- Über Schnee und Gletscher liefen dünne dunkle Striche, die Ränder der Kacheln. Sie sind weg.
- Beim Ändern der Route unterwegs zeigt die Ansicht jetzt den eigenen Weg aus der Nähe statt den ganzen Berg.
- Das Schild des eigenen Bergs verschwand manchmal hinter dem eines Nachbarn, jetzt geht es vor.
- Wer nach dem Hinüberpendeln an der Nose umkehrte, sah statt der 3D-Ansicht eine Fehlermeldung.
- Wer einen Kletterer aus einem anderen Team bearbeitete, brachte das Spiel durcheinander.
- Nach dem Laden mitten am Berg fehlten Stunden und Nächte bei den Möglichkeiten.
- Fehlte einer Karte das Gelände, brach die Packliste ab.

## Geprüft

| Prüfung | Ergebnis |
|---|---|
| Auf jeder wählbaren Karte eine ganze Tour, ohne Fenster | 308 Karten, keine Fehler, längste Szene 1,7 s |
| Zehn Karten im Browser: Großglockner (die größte), Fuji, Mount Vinson, Falkenstein, K2, Fitz Roy, Mount Kenya, Cordillera Blanca, Ben Nevis, Denali | Alle öffnen in 3D und die Tour geht los, die Karte ist nach 1,3 bis 4,5 s da (Grenze 5) |
| 100 ganze Touren im Browser, jede zweite irgendwo auf der Welt | grün, 2.126 Schritte, 39 mal zugemacht und wieder geladen |
| 150 weitere ganze Touren ohne Fenster | grün |
| Neue Seiten und Texte in beiden Größen, Englisch und Deutsch | nichts abgeschnitten, nichts übereinander |
| Gesamtlauf aller Prüfungen am Ende | 691 grün, 4 rot. Eine davon war von hier und ist behoben (die Rollen wurden erst beim Ansehen vergeben), danach nur sie und ihre Nachbarn wiederholt. Drei kommen von den Karten, siehe Punkt 7 |

**Nicht im Spiel vorgekommen:** Die Frage „allein weiter“ trat bei der Suche in über 500 Touren nie von selbst auf. Für die Prüfung habe ich sie in einem Spielstand von Hand ausgelöst, Blatt und Antwort gehen. Dass der Kern sie richtig stellt, prüft `EichenTests`.

Zum Nachstellen: `probe_oberflaeche.py --nur fotos_nachtraege`, `--nur zehn_karten,karten_fotos`, und für alle Karten `ganze-karten`.

## Fehler an den Karten (für den Betreuer)

1. **Zwölf Karten stehen nicht zur Wahl**, weil keine Route ein Jahr hat oder keine begehbar ist.

| Karte | Warum |
|---|---|
| 58 Taranaki, 96 Rucu Pichincha, 113 Moldoveanu, 124 Chibinen, 155 Nideggen, 229 Abuna Yosef | Bei keiner Route steht, seit wann es sie gibt. Die Berge sind längst bestiegen, da fehlt nur die Angabe |
| 219 Commonwealth Mountain, 239 Mount Elizabeth | Ebenfalls kein Jahr, die Routen von 239 sind als unbestiegen gekennzeichnet |
| 211 Meili, 220 Kailash | Nur Versuche, unbestiegen. Das stimmt so |
| 245 Humboldt Mountains | Routen von 2023, das Spiel endet 2020 |
| 149 Fontainebleau | Jede Route hat nur ein Feld, damit kann man nicht klettern |

2. **Rund 1.000 von 6.859 Routen haben kein Jahr** und sind deshalb nie zu sehen (ausgenommen der leichteste Weg auf einen schon bestiegenen Berg). Ganz ohne Jahr sind auch einzelne Berge auf wählbaren Karten, zum Beispiel Galdhøpiggen, Musala, Birkkarspitze, Avalanche Peak, Illiniza Norte, Thabana Ntlenyana und drei Gipfel am Siguniang.
3. **54 Fuji:** Auf dem Satellitenbild liegen Wolken über dem halben Berg.
4. **47 Sächsische Schweiz:** Rings um den Falkenstein fehlen Stücke vom Gelände, in der Ferne schweben Inseln am Himmel. Bei Klettergärten ist das wohl überall so.
5. **14 Denali:** Von weitem sieht man rechts den gezackten Rand der Karte.
6. **Bemerkungen im Routennamen:** Bei neun Routen steht ein Vermerk im Namen, den der Spieler liest, zum Beispiel „Nordgrat, Verlauf nicht belegt“ (vier auf 08 Drei Zinnen, drei auf 01 Everest, eine auf 03 Broad Peak, eine auf 68 Hohe Tatra). In Klammern gesetzt, wäre er unsichtbar.
7. **Drei Prüfungen sind seit der Schlussprüfung der Routen rot** (Yosemite und Eiger in `massive/`, 25.12.2026, 12:28 und 12:49 Uhr): `LagerTests.Packliste_fuer_echte_Wege…`, `LinieTests.RouteUndGezeichnetGehenGleich`, `TeamTests.Die_genannten_Routen` (Japaner Direttissima, Mittellegigrat). Mit den Karten von vorher sind alle drei grün. Die Nose hat jetzt 40 Felder statt mehr. Im Kartenprojekt hat dieselbe Nose 42, die beiden Fassungen von Yosemite sind also verschieden, und das Spiel nimmt die aus `massive/`.

## Wie man eine neue Art Tour in die Auswahl hängt (für S8.2)

1. Die Art der Tour als neue Zeile ganz oben auf „Ort und Zeit“: in `SpielwerteZiel.cs` in `Ziel()` eine `Zeile("art", …)` und in `ZielAendern` ein `case "art"`. Die Oberfläche zeigt die Zeile von selbst.
2. Den Wert im `Zustand` von `Spielwerte.cs` merken, dann wird er mitgespeichert.
3. Die Gegenden dazu in `Reiseziele.cs`. Bisher liest es nur Ordner mit `massiv_`, die mit `abenteuer_` kämen als zweite Liste daneben. Namen und Teil der Welt in `gegenden.json` und `texte/gegenden.*.json`. Das Blatt zum Wählen nimmt jede Liste.
4. Je nach Art in `Ziel()` andere Zeilen zeigen, zum Beispiel Etappen statt Route und Stil.
5. Beim Losgehen in `SpielwerteTour.cs` in `TourStarten` verzweigen. Braucht die Tour eine eigene Seite: Name in `SeitenHilfe.cs`, Klasse in `AufTour.cs`, Eintrag in `Seitenliste.cs`, Zeichnung in `seiten_tour.js` als `B.seiten.NAME`. Danach die Liste in `BRUECKE.md` neu schreiben lassen (`bruecke-liste`).

## Annahmen, als Fragen mit Vorschlag

1. **Routen ohne Jahr.** Sollen sie sichtbar sein, sobald ihr Berg bestiegen ist? Vorschlag: ja, sonst fehlt jede siebte Route, bis die Karten ergänzt sind. Eingebaut ist es nicht, die Regel gehört zum Kern.
2. **Rollen.** Hochträger bekommen keine, der Leiter darf jede haben außer der des Stellvertreters, und einer darf mehrere haben. Der Vorschlag des Spiels gibt oft alles demselben, weil er überall der Beste ist. Vorschlag: so lassen.
3. **Frage im Sturm wegklicken.** Dann entscheidet die Figur selbst. Vorschlag: so lassen.
4. **Halt beim Abstieg.** Gutes Wetter, eine Gruppe ist zurück, wenig Essen und zu wenig Zeit halten nicht mehr an, Unfall, Krankheit und Tod schon. Vorschlag: so lassen.
5. **Erste Bergwahl.** Zuerst steht der Berg da, nach dem die Karte heißt, sonst der mit den wichtigsten Routen. Vorschlag: so lassen.

Aufgefallen, nicht meins: Auf großen Karten braucht „Let … suggest“ 0,2 bis 1 Sekunde, weil die Suche den ganzen Berg absucht. Und: Bei 14 Grad und klarem Himmel sagt jemand am El Capitan mittags „I'm not going on in this. Let's dig in.“

# S6.4, die Seiten hängen am Spiel

Man spielt jetzt eine ganze Tour vom Start bis zum Bericht. Beispielwerte gibt es keine mehr, der Ordner `kern/Seiten/Beispiel/` ist gelöscht. Die echten Werte liefert `kern/Seiten/Spiel/`.

| Punkt | Was jetzt geht |
|---|---|
| 1 Vor der Tour | Drei Gebiete mit allen Bergen und den Routen, die es im gewählten Jahr gab. Eigene Linie, Team, Vorlagen, gewürfelte Teams passend zur Route, neuer Kletterer, bis zu fünf weitere Teams, Packliste vom Planer, zwei Modi. Start climb beginnt die echte Tour |
| 2 Ende in der Wand (P340) | Der Knopf sperrt nicht mehr. Darüber steht, dass die Route in der Wand endet, dass es keinen Gipfel gibt und man abseilt. Gesperrt ist nur, wo man nicht abseilen kann, und das steht auf dem Knopf. Die neue Route mit 354 m am El Capitan zählt etwa 298 statt 630 |
| 3 Am Berg | Szenen, Gespräche und Entscheidungen aus S5a, mit Zeit und Meinung des eigenen Kletterers. Only danger, Skip to the end, Route ändern |
| 4 Expedition und Basislager | Lager und Leute, wer heute was tut, Etappen selbst gehen, Gipfelteam schicken oder zurückrufen, ein Tag, eine Woche oder bis etwas passiert. Am Ausgangspunkt warten, Fernglas, zuschauen, was herunterkommt, zu zweit erkunden |
| 5 Notfall, andere Teams | Notfälle kommen als Szene mit rotem Streifen und eigenen Knöpfen. Andere Gruppen stehen auf der 3D-Karte, die eigenen weiteren Teams auch in der Liste |
| 6 Bericht | Was wirklich war. Auch für Expeditionen, mit Gipfeln, Verletzten, Toten und wer allein hinauslief |
| 7 Everest | Echte Karte `massiv_01_everest`, das Standbild ist weg |
| 8 Laden | siehe Zeiten |
| 9 Probe | siehe Geprüft |

**An den Betreuer: `massive/` kann aus diesem Projekt verschwinden.** Das Spiel nimmt eine Karte aus `massive/`, und wenn sie dort fehlt, aus `mountain-master-maps` daneben. Der Everest läuft schon so. Einige Prüfungen anderer Pakete suchen Yosemite und Eiger noch fest in `massive/`, für sie muss vorher `werkzeug/karten_holen.sh` laufen. Fehlt eine Karte ganz, steht das Gebiet nicht zur Wahl.

## Geprüft

| Prüfung | Ergebnis |
|---|---|
| 200 ganze Touren über die Oberfläche mit zufälligen Entscheidungen, in Chrome, vier Läufe zu je 50 | alle vier grün auf dem fertigen Stand, 4.029 Schritte, 73 mal zugemacht und wieder geladen, je rund 7 Minuten, kein Abbruch, keine Sackgasse |
| Weitere 840 ganze Touren ohne Fenster, nur über die Seiten | Die ersten 580 fanden vier echte Fehler, alle behoben (siehe unten). Die letzten 260 ohne Fehler, 158 mal geladen |
| Gesamtlauf aller Prüfungen und Proben | 493 in Ordnung, 0 rot, rund 13 Minuten. Danach noch Fehler behoben, dafür Seiten, Szenen, Notfall, Teams und Texte einzeln noch einmal, 107 grün und 2 rot aus anderen Paketen (siehe Offen) |
| Jede Seite in beiden Größen, Englisch und Deutsch, mit echten Werten | nichts abgeschnitten, nichts übereinander |
| Speichern und Laden, Rückfragen, Speichern geht schief | grün |
| Kein Beispielwert mehr | der Ordner ist weg, die Probe sucht nach fehlenden Texten und leeren Lücken |
| Nichts aus dem Internet | bestätigt |

## Zeiten

Rechner mit zwei Kernen, ohne Grafikkarte. Gemessen ist deshalb alles außer dem Malen des Bergs und der Köpfe.

| Was | Vorher | Jetzt | Grenze |
|---|---|---|---|
| Eiger als erste Gegend | 8,3 s | 4,7 s | 5 s |
| Everest als erste Gegend | neu | 3,8 s | 5 s |
| Yosemite als erste Gegend | | 2,1 s | 5 s |
| Nächste Szene am Berg | | Mitte 59 bis 69 ms, 98 von 100 unter 1 s, längste 4,2 s | 1 s |
| Seite wechseln | | Mitte 28 bis 30 ms, längster 132 ms | 0,2 s |
| Eine Woche warten in den Alpen | 4 s | unter 0,5 s | |

**Der Eiger liegt an der Grenze, nicht sicher darunter.** Am Nachmittag waren es 4,7 Sekunden. Beim Nachmessen in der Nacht lief der Rechner langsamer, da waren es 5,1 bis 6,6 (Everest 4,0 bis 5,8, Yosemite 2,1 bis 3,4). Der Stand vom Nachmittag brauchte in derselben Stunde 6,2 bis 7,9, langsamer geworden ist also nichts. Browser, Kern und die Grafik, die hier der Prozessor mitrechnet, teilen sich dabei zwei Kerne, der Kern allein braucht 1,8. Ob es auf einem normalen PC unter 5 bleibt, zeigt erst der Lauf unter Windows.

**Woran der Eiger lag.** Die Hälfte der Zeit im Kern ging dafür weg, auszurechnen, was man von welcher Route aus sieht, für die Bilder vom Berg. Das geht jetzt mit denselben Ergebnissen in weniger als der halben Zeit (300.000 Blicke und alle Bilder verglichen, kein Unterschied).

**Warten im Lager.** Eine Woche in den Alpen dauerte 4 Sekunden, weil jede Freizeitgruppe am Berg mitgerechnet wurde. Jetzt ist es weniger als eine halbe.

## Dabei gefunden und behoben

- Wer am Ausgangspunkt nur wartete, erfror im Winter am Everest, weil das Spiel ihn im Freien schlafen ließ. Jetzt schläft man dort wie im Basislager.
- Ging das Speichern schief, verschwand die Frage dazu gleich wieder hinter der nächsten Szene.
- Beim Klick auf Szenen wurde mitten in der Rechnung gespeichert, jetzt einmal danach.
- Köpfe blieben leer, wenn gleich danach ein Fenster aufging.
- Wer mitten in einer Frage auf „Only danger“ stellte, speicherte und lud, konnte nicht mehr antworten.
- „Go“ auf einer Expedition rechnete die Etappe bis zum Ende durch, statt sie Szene für Szene zu zeigen. Jetzt spielt man sie selbst, dafür gibt es eine eigene Prüfung. Wer einmal „Only danger“ wählt, behält das für die nächsten Etappen.
- Half die eigene zweite Seilschaft einem Verletzten, ließ sich der Spielstand danach nicht mehr laden (`Notfall/BergtourNotfall.cs`).
- Half man einem anderen Team, war die eigene Tour sofort zu Ende, und auf einer Expedition blieb das Spiel stehen. Jetzt geht man mit, bis die anderen unten sind, und gehört danach wieder zur eigenen Tour.
- Die Tagesmeldung im Basislager erzählte den Weg der anderen, als wäre man selbst dabei gewesen („You are at Camp 2“). Jetzt steht dort nur, was man selbst erlebt oder im eigenen Lager mitbekommen hat.
- „Who does what today?“ ragte bei vielen Leuten aus der Seite, und auf der Zeichnung vom Berg lagen Schilder und Knopf auf der Linie.
- Sagte jemand aus einer fremden Gruppe etwas und ging die Gruppe heim, fehlten danach sein Gesicht und sein Name. Jetzt bleibt er bis zum Ende der Tour bekannt.
- Jede Tagesmeldung stand manchmal zwei Tage lang da, und auf Etappen hieß es „to the top“, obwohl es nur bis zum nächsten Lager geht.
- Schilder in der 3D-Ansicht trugen im englischen Spiel deutsche Namen.
- Beim neuen Kletterer schoben die neuen Gruppen Likes, Never does und Favorite areas die Knöpfe aus dem Bild. Die Liste lässt sich jetzt blättern.
- Ein Kopf wurde jeden Tag neu gezeichnet. Jetzt nur, wenn man einen Unterschied sieht.

## Annahmen in S6.4 (so eingebaut)

- Eine Tour beginnt am 1. des Monats. Wie der Ausgangspunkt heißt, kommt vom nächsten Lagerplatz oder der nächsten Hütte.
- Allein heißt, nur man selbst. Kommt jemand dazu, wird daraus Alpinstil.
- Selbstständig, mit Hochträgern und Belagerung laufen als Expedition mit Lagern, der Spieler leitet sie. Gibt es auf der Linie keine Plätze für Lager, fragt das Spiel, ob sie in einem Zug gehen wollen.
- Eine Expedition dauert höchstens anderthalbmal so lang, wie der Leiter plant, zwischen 14 und 90 Tagen.
- Höchstens sechs Teams.
- Unter „Who does what today?“ sind bis sechs Leute alle ausgewählt, in größeren Gruppen erst einmal nur der erste.
- Wer die Tour überlebt, ist beim nächsten New climb noch im Team, ausgeruht und gesund.
- Alle im Team kennen die Bilder vom Berg, nicht nur der Spieler.
- Solange man unten wartet, zählen von Freizeitgruppen nur die Spuren, so wie bei denen vor der Tour.
- Ein Berg ohne Foto zeigt den Umriss der Route.
- Die Zeile Tempo ist weg. Das Spiel fragt am Berg danach und kennt es vorher nicht.

## Fragen zu S6.4 mit Vorschlag

1. **Kleine Expedition, der Zweite will nicht mit.** Zu zweit endet eine Expedition manchmal am ersten Tag mit „Nobody left who can go for the summit“, weil der andere zu schwach ist oder nicht will. Vorschlag: Leitet der Spieler, fragt das Spiel erst, ob er allein weitergeht oder abbricht (S4e).
2. **Ansehen nach einer Expedition.** Im Bericht einer Expedition fehlt, was sie wert war, denn dafür gibt es noch keinen gemeinsamen Verlauf aller Etappen. Vorschlag: S4b und S4e liefern ihn, die Zeile kommt dann von selbst.
3. **Anderen helfen.** Die Zeit mit der fremden Gruppe wird gerechnet, aber nicht erzählt. Man sagt ja, und die nächste Szene kommt, wenn alle unten sind. Vorschlag: S5a erzählt sie in zwei oder drei Szenen, entscheiden darf dabei die fremde Gruppe.
4. **Wie lange eine Etappe dauert.** Beim Einteilen steht „Prepare the route, Camp 1, about 9 hours“, unterwegs schätzt der Kletterer für dasselbe Stück 3 bis 7 Tage, weil er im Eisbruch jeden Fehlversuch mitrechnet. Oft kehrt die Gruppe dann um, und selbst geht es schlechter als gerechnet. Vorschlag: S4e nimmt für beides dieselbe Schätzung.
5. **Namen von Routen.** Einige Routen in den Karten tragen noch Notizen im Namen („Briten und Italiener 1958: Weg nur dem Namen nach belegt“), und viele haben keinen englischen Namen. Vorschlag: Der Kartenbau trennt die Notiz ab und liefert englische Namen mit.

### Abnahme S6.4 durch den Betreuer (25.12.2026)

Angenommen, Fragen wie vorgeschlagen. 1 und 4 macht S4e (`AUFTRAG_EICHEN_EVEREST.md`), 2 und 3 nach der Pause, 5 nach dem Kartenbau der Nacht. Der Nachtrag (Rollen, Frage im Sturm, Nachrichten) kommt nach der Pause.

## Offen aus S6.4

- Der Lauf des Fensters unter Windows, dabei auch die Ladezeit am Eiger messen.
- Einzelne Szenen dauern länger als 1 Sekunde, etwa 1 bis 2 von 100. Die Zeit geht in die Rechnung der anderen Gruppen und in lange Etappen, die man überspringt (S4a, S4d).
- „Let X suggest“ für eine eigene Linie braucht in großen Wänden bis 5 Sekunden (S2).
- Die schweren Tage der anderen Teams (S4d) sind noch nicht dabei, die Seiten brauchen dafür nichts Neues.
- Zwei Prüfungen anderer Pakete sind auf dem neuesten Stand rot. `TeamsMiteinanderTests.Gespeichert_und_geladen_geht_es_genauso_weiter` will mindestens einmal speichern, während zwei Teams an einem Seil gehen, und seit FIX-5 kommt das in ihren Zufallszahlen nicht mehr vor. Das Laden selbst stimmt dort. `AbenteuertexteTests.Jedes_Ereignis_bekommt_einen_Satz` fehlt ein Satz zu `berg.zelt_freunde` (S8).
- Der Nachtrag aus FIX-5b (Rollen im Team vergeben, Frage im Sturm) ist laut Auftrag nach S6.4 dran.

# Ältere Abschnitte (S6.0 bis S6.3)

Die Beispielwerte, von denen hier die Rede ist, gibt es seit S6.4 nicht mehr.

## Geprüft

| Prüfung | Ergebnis |
|---|---|
| Jede Seite in 1920 mal 1080 und 1280 mal 720, Englisch und Deutsch | nichts abgeschnitten, nichts übereinander |
| Vergleich mit den Vorlagen am Bildschirmfoto | gemacht, Abweichungen stehen unten |
| 20.000 zufällige Klicks über alle Seiten | kein Abbruch, jede Seite erreichbar, keine Datei gelesen oder geschrieben |
| Speichern und Laden, beim neuen Kletterer und mitten auf beiden Touren | gleiche Seite, gleiche Werte |
| Nichts aus dem Internet | bestätigt |
| Gesamtlauf aller Prüfungen und Proben nach S6.3, mit dem neuesten Stand der anderen Chats | 406 Prüfungen und alle Proben grün |

## Zeiten

| Was | Gemessen | Grenze |
|---|---|---|
| Seitenwechsel auf Tour, 99 gemessen | Mitte 0,06 s, längster 0,197 s (Am Berg) | 0,2 s |
| Seitenwechsel vor der Tour | Mitte 0,04 s, längster 0,16 s | 0,2 s |
| Kopf zeichnen | hier 6 bis 14 s, **über der Grenze** | 0,5 s |
| Gesamtlauf | 5 min 16 s | 20 min |

- **Köpfe.** Dieser Rechner hat keine Grafikkarte, deshalb sagt die Zeit nichts über einen normalen PC. Ob 0,5 s eingehalten werden, zeigt erst der Lauf unter Windows. Das Protokoll schreibt jede Zeit mit. Allein der Teil ohne Grafikkarte brauchte hier meist 0,3 bis 0,9 s, die Grenze kann also auch auf einem normalen PC knapp werden. Ein gezeichneter Kopf wird behalten.
- **Am Berg.** Der längste Wechsel liegt nur knapp unter der Grenze.

## Abweichungen von den Vorlagen

| Seite | Abweichung | Grund |
|---|---|---|
| Alle | Zeichen fürs Menü auf jeder Seite, auch wo die Vorlage keins hat | so in der Vorlage vom Menü |
| Expedition, Planung, Am Berg | World, Climbers und Geld fehlen | gibt es im Prototyp nicht (P323) |
| Planung | Genehmigung, Anreise, Träger, Geld, Urlaub und Kosten fehlen, rechts stehen die Termine | ebenso |
| Expedition | Everest statt Noshaq | der Noshaq ist nicht im Prototyp |
| Expedition an einer Wand | Seite ohne Vorlage, El Capitan von der Seite mit Camp 4 und den Schlafplätzen | im Konzept steht die Seite für jede Tour über einen Tag |
| Everest | gezeichneter Berg als Standbild | Karte fehlt noch |
| Team | Seite für weitere Teams (P328) selbst gestaltet | keine Vorlage |
| Packliste | zu schwerer Rucksack mit Zeichen und Wort | nie nur Farbe |
| Bericht | Haken beim Ausgang | nie nur Farbe |

## Annahmen (im Spiel so eingebaut)

- Laden ist grau, solange es keinen Spielstand gibt.
- Beenden speichert nur, wenn eine Tour läuft.
- Im Profil öffnet „Edit“ dieselben vier Schritte wie beim neuen Kletterer, aber nur vor der Tour.
- Ein Rucksack gilt im Beispiel ab 18 kg als zu schwer. Die echte Grenze hängt an der Kraft und steht im Konzept.
- Solange die eigene Seilschaft am Berg ist, lässt sich auf der Seite Expedition keine Zeit vorspulen. Es geht mit der Szene weiter.
- Wer eine Frage mit dem Kreuz schließt, hat nichts geantwortet.

## Fragen mit Vorschlag

1. **Wie viele Spielstände?** Heute gibt es einen, Speichern überschreibt ihn. Vorschlag: im Prototyp bei einem bleiben.
2. **Gesichter zur Auswahl.** Die Liste `daten/gesichter_auswahl.json` wurde ausgesucht, bevor sich der Würfel für die Gesichter geändert hat. Zu denselben Nummern gehören jetzt andere Gesichter. Vorschlag: die Auswahl einmal neu machen.
3. **Deutschland.** Die Kletterer aus S2 kommen aus „Germany“, die Vorlage nennt „West Germany“. Vorschlag: bis 1990 „West Germany“ und „East Germany“ zeigen.

## S6.3, 3D-Ansicht im Spiel

| Punkt | Was jetzt geht |
|---|---|
| 1 Einhängen | Berg in 3D beim Aussuchen der Route, beim Ziehen einer Linie, auf Am Berg und im Bericht. Ein Programm (`ansicht/berg.js`) für das Spiel und die eigenständige Seite, im Spiel spricht es über die Brücke |
| 2 Werte vom Kern | Farben, Klick und Schilder kommen vom Kern, mit dem, was der eigene Kletterer weiß. Unsicheres ist blass, nie Gesehenes grau. Häufigkeit nur in Worten |
| 3 Bauliste | Eigener Punkt mit Weg, Kamera geht mit, Nebel, Nacht mit Lampe, andere Leute, verirrt mit Fragezeichen und Irrweg, Neuschnee, Sonne rund um die Uhr, Lager, Seile, Spuren |
| 4 Linie ziehen | Linke Taste zieht, rechte dreht, auch in der Wand von vorn. Zurücknehmen, löschen, fertig machen lassen, merken, bis zu drei Vorschläge, Umwege per Klick auf ein Warndreieck, „3 fields never seen“ |
| 5 Wert der Tour | Beim Planen als Schätzung, im Bericht mit dem, was wirklich geklettert wurde |
| 6 Tempo | siehe unten |
| 7 Fotos | Beide Größen, Englisch und Deutsch, El Capitan und Eiger, in `spiel/fotos/` |

Muster für Spalten und Wechten zeichnet der Kartenbau am Everest. Die Ansicht liest an den Karten nichts anders als vorher, an `FORMAT.md` war nichts zu ändern.

### Tempo

Gemessen auf einem Rechner mit zwei Kernen und ohne Grafikkarte. Das Malen des Bergs macht hier der Prozessor, auf einem normalen PC macht es die Grafikkarte. Deshalb stehen beide Zeiten da. Mit echter Grafikkarte und unter Windows ist nichts gemessen, das Protokoll schreibt die Zeit bei jeder Gegend mit.

| Was | ohne das Malen | mit Malen durch den Prozessor | Grenze |
|---|---|---|---|
| Yosemite betreten | 2,6 s | 5,7 s | 5 s |
| Eiger betreten | 4,7 s | 11,4 s, **über der Grenze** | 5 s |
| Eiger als allererste Gegend nach dem Start | 8,3 s, **über der Grenze** | nicht gemessen | 5 s |
| Klick auf ein Feld am Eiger (nur Kern) | Mitte 0,06 s, längster 0,15 s | | 0,2 s |
| Seitenwechsel auf Tour, 99 gemessen | Mitte 0,03 s, längster in sieben Läufen 0,10 bis 0,14 s, in einem achten 0,206 s (Am Berg, **knapp über der Grenze**) | längster 0,4 bis 1,3 s, **über der Grenze** | 0,2 s |

Ob das Drehen flüssig ist, lässt sich ohne Grafikkarte nicht sagen. Gespart wird mit gröberen Stufen in der Ferne, und gezeichnet wird nur, wenn sich etwas bewegt. Der nackte Berg steht schon da, während der Kern noch rechnet.

### Annahmen in S6.3 (so eingebaut)

- Eine Linie ist oben, wenn sie am Gipfel oder am Ende einer bekannten Route ankommt oder in flachem Gelände dicht daneben. Erst dann lässt sie sich planen.
- Vorschläge gehen durch die Wand der gewählten Route, vom Fuß bis oben. Sonst schlägt der Kletterer am El Capitan den Wanderweg von hinten vor.
- Die Worte für Häufigkeit sind none seen, rarely, now and then und often. Ist er unsicher, steht possible davor.
- Seile und Spuren anderer sieht man auf der eigenen Karte nur dort, wo man selbst war oder direkt daneben.
- Am Berg zeigt ein Klick nur Felder, die zur eigenen Linie gehören (P303).
- Neuschnee ab 25 cm ist ganz weiß, darunter schimmert der Boden durch.
- Eigene Linien heißen nach ihrer Höhe, zum Beispiel Your line, 701 m.

### Fragen zu S6.3 mit Vorschlag

1. **Was weiß die Figur über einen Berg, bevor sie dort war?** Im Prototyp kennt sie die Bilder, die es in dem Jahr zu kaufen gab, und das Wissen daraus gilt als unsicher. Vorschlag: so lassen.
2. **Routennamen am Eiger auf Englisch.** Einige stehen in der Karte nur auf Deutsch, zum Beispiel Südgrat. Vorschlag: die Kartenchats tragen den englischen Namen dazu ein.
3. **Erstbegeher.** Neben einer Route steht nur das Jahr, keine Namen von echten Menschen. Vorschlag: so lassen.
4. **Everest.** Solange die Karte fehlt, bleibt dort das Standbild, und die Knöpfe für 3D und eigene Linien fehlen. Vorschlag: so lassen, mit der Karte geht es von selbst.

## Offen

- `spiel/start.bat` einmal unter Windows laufen lassen und `spiel/windows_lauf.txt` zurückgeben.
- S5.1 gibt der 3D-Ansicht den echten Ort, die Zeit und die Leute am Berg (heute `Beispiel/BeispielBerg.cs`).

Fotos liegen in `spiel/fotos/`, je Seite eins, die anderen Größen und Sprachen in `spiel/fotos/pruefung/`. Was die Beispieltour nicht zeigt (Nebel, andere Leute, verirrt, Neuschnee, Abend), heißt `bauliste_*.jpg`. Dafür bekam die Ansicht von Hand gemachte Angaben.

## Abnahme der Nachträge durch den Betreuer (25.12.2026)

Angenommen. Frage 1: nein, die Jahre stehen inzwischen in den Karten (1.447 Routen ergänzt), 317 Karten haben jetzt wählbare Routen. Fragen 2 bis 5 wie vorgeschlagen. Die Funde an den Karten sind behoben (Jahre, Namen, Fuji, Fontainebleau).
