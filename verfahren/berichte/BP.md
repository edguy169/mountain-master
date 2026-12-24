# BP, gemeinsames Bauprogramm (Bericht, 24.12.2026)

Fertig. Das Programm liegt in `verfahren/programm/`, die Anleitung in `verfahren/programm/ANLEITUNG.md`. Die Kopien in `verfahren/landschaft/` und die fertigen Karten sind unverändert. Die Abenteuerkarten (Südpol, Wüsten, Flüsse) haben ihr eigenes Programm und gehören nicht dazu.

## Was es kann

| Teil | Stand |
|---|---|
| Alle Landschaften | Ein Programm, zehn Landschaften als Vorgaben, alles Besondere sind Schalter in der Konfig. Der letzte Stand von G2, G5, G8 (auch Front Range) und den Himalaya-Kopien (auch Annapurna) ist drin |
| Neue Karte | `neu.py` legt die Konfig an und sucht die Höhenquellen aus, `karte.py` baut und prüft mit einem Befehl, `fertig.py` legt sie ins Kartenprojekt |
| Lagen | `lagen.py`: ansehen, setzen, auf Grate und Wege legen, prüfen |
| Bilder | `bilder.py`: Übersicht, Wand von vorn, Berg als Landschaft |
| Höhenquellen | `quellen/`, je Quelle eine Datei. Spanien neu mit 5 m statt 25 m |
| Drei Karten zugleich | `sperre.py` teilt Kerne und Speicher, wiederholt nach Speichermangel, wer länger wartet, kommt zuerst dran |
| Neue Prüfregel | `lagepruefung.py`, läuft bei jeder Karte mit |

## Die acht Punkte

| Punkt | Stand |
|---|---|
| 1 Wechten | auf der richtigen Seite |
| 2 Eisbrüche | auf ganzer Breite schwer. Neu auch auf der Spur der Route, dort war es im gemeinsamen Programm zuerst leichter als daneben |
| 3 Ordner und Stück | überall, `index.json` ändert nur den eigenen Eintrag |
| 4 Weg zum Gipfel | nicht leichter als die leichteste echte Route |
| 5 Steile Wände, Türme | Türme wie in Patagonien. Das Nachformen steiler Wände ist ein Schalter und gilt nur für senkrechte Wände, siehe Frage 1 |
| 6 Gratrouten | oben auf dem Grat, kurze markante Stellen mit eigenem Feld |
| 7 Sand | zehnter Boden |
| 8 Freie Höhen | Spanien und Kanaren 5 m gefunden. England (1 m) gibt es frei, der Dienst wies uns nach wenigen Anfragen ab, deshalb nicht eingebaut. Die Dienste von Polen und der Slowakei (Hohe Tatra) waren von hier nicht erreichbar |

## Proben

Beide Prüfungen sagen bei allen ja, die Bilder sind nebeneinander angesehen (Longs Peak nur in Zahlen). Bei Ausschnitten zählt oft nur das Stück einer Route, das darin liegt.

| Ausschnitt | Routen gleich schwer |
|---|---|
| Eiger | 32 von 39 |
| Grandes Jorasses | 41 von 42 |
| Matterhorn | 24 von 26 |
| Drei Zinnen | 35 von 35 |
| Meije | 29 von 31 |
| Großglockner | 11 von 11 |
| Wildspitze | 3 von 5 |
| Blüemlisalp | 5 von 5 |
| Gran Paradiso | 13 von 14 |
| Half Dome | 16 von 16 |
| North Palisade | 23 von 25 |
| Cerro Torre | 41 von 56 |
| Jebel Rum | 6 von 6 |
| Everest, Gipfel | 14 von 16 |
| Everest, Eisbruch | 11 von 11 |
| Ortler | nur gebaut, die fertige Karte gab es da noch nicht |
| Petit Grepon (Front Range) | 5 von 5 |
| Longs Peak (Front Range) | 12 von 13 |

Die Unterschiede liegen meist im Eis und betragen ein bis drei Stufen. Am Longs Peak streift die Keyhole Route ein kleines Stück Wand mit Fels 3 statt 2. Am stärksten weicht der Cerro Torre ab. Everest ist mit den Höhen der fertigen Karte gebaut, weil hier kein Schlüssel der NASA liegt.

| Ganze Karte, zur Probe | Ergebnis |
|---|---|
| Cotopaxi | 7 von 7 Routen gleich. 11.923 statt 15.372 Felder, weil das Programm grobe Höhen stärker glättet, siehe unten |
| Mount Russell | 3 von 5 gleich. Bei zweien steht jetzt Fels 0 wie in der Recherche statt 4 |
| Eldorado | 32 von 32 |
| Fränkische Schweiz | 43 von 43 |
| Joshua Tree | 25 von 25, gleich viele Felder |
| Lyngen, Rainier, Aconcagua | ganz neu, ohne Handarbeit an den Lagen, beide Prüfungen ja. Nur Test, nicht im Kartenprojekt. Wer sie baut, legt sie neu an |

## Bauzeit und Speicher

| Karte | km² | Raster | Minuten je 100 km², alles zusammen |
|---|---|---|---|
| Mount Russell | 205 | 10 m | 1,9 |
| Cotopaxi | 140 | 5 m | 2,8 |
| Lyngen | 202 | 5 m | 5,9 |
| Rainier | 352 | 4 m | 6,5 |

Reine Rechenzeit, gemessen während andere Karten mitliefen, ohne Warten und ohne die Handarbeit an den Lagen.

- Die Shell eines Chats darf hier nur 6 GB benutzen, nicht 8. Das Programm liest die Grenze jetzt selbst. Vorher brachen dreimal Schritte ab und wurden von selbst wiederholt, seither kam kein Abbruch mehr vor, auch nicht mit drei Karten zugleich.
- Sehr große Einheiten teilt das Programm. Einzelne Berge bekommen ihre Grenze in einem Ring um Gipfel, Routen und Hütten. Sonst wären der Rainier 655 und der Aconcagua 723 km² groß geworden, jetzt sind es 352 und 165.

## Fragen mit Vorschlag

1. **Steile Wände nachformen nur, wo sie senkrecht sind?** An Eiger, Jorasses, Meije und Ortler habe ich grobe Höhen nachgeformt und mit den genauen verglichen. Es wurde jedes Mal schlechter, mittelsteile Hänge verschwanden. Vorschlag: nur bei Türmen und Tafelbergen einschalten.
2. **Funde der neuen Prüfregel berichtigen?** Liste unten. Vorschlag: ja, aber je Karte ansehen. An den Türmen in Patagonien und am Campanile Basso liegen die Punkte so eng, dass die Messung unsicher ist. Beim Eiger lohnt es sich am meisten, dort stehen viele Hütten falsch.
3. **Dürfen wir die Höhen der Lombardei und des Piemont verkaufen?** Das Portal der Lombardei vergibt je Datensatz entweder eine Lizenz, die Verkauf erlaubt, oder eine, die ihn verbietet. Für diesen Datensatz konnte ich es nicht nachlesen, beim Piemont ebenso wenig. Die Lombardei steckt in 24.1 und 25.1, das Piemont in 3.4, 3.5 und 30.1. Vorschlag: der Betreuer klärt das vor einer Veröffentlichung, bis dahin keine neuen Karten damit.
4. **Eisbrüche überall schwer?** Neue Alpenkarten bekommen die Regel vom Everest auch. Die fertigen Alpenkarten haben sie nicht. Vorschlag: so lassen, bis eine davon ohnehin neu gebaut wird.
5. **Klettergärten** brauchen weiter Umrisse der Felsen von Hand. Vorschlag: so lassen.

## Was anders ist als in den fertigen Karten

- **Grobe Höhen werden stärker geglättet.** An Orten, für die es auch genaue Höhen gibt (Jorasses, Eiger, Meije), lag die Steilheit damit im Mittel etwas näher an der Wirklichkeit, nur sehr steile Stellen fallen etwas flacher aus. Karten aus 30-m-Höhen bekommen dadurch weniger und größere Felder. Am Cotopaxi sind jetzt 2,4 statt 3,8 km² ab 40 Grad steil. Wo es auf steile Wände ankommt, helfen die Schalter für Wände und Türme.

## Bekannte Schwächen

- Am Diamond (Longs Peak) meldete die Probe „geht nicht zu sperren“. Mehrere echte Routen liegen dort so eng, dass über ihre Felder ein Weg mit 5 statt 7 durch die Wand führt. In der fertigen Karte ist das nicht so. Wer die Front Range je neu baut, muss dort hinsehen.
- Was Geröll und was Fels ist, hängt etwas davon ab, wie hell das Bild der jeweiligen Einheit im Ganzen ist. An der Wildspitze zeigte der kleine Ausschnitt deshalb mehr Geröll als die fertige Karte.
- Der Selbsttest meldet bei Karten mit wenig Wand „Leichter Weg durch die Wand nicht gefunden“. Das kommt auch bei der fertigen Cotopaxi-Karte vor und sagt nichts über die Karte.
- Baumgrenze, Schneegrenze und Gestein neuer Karten sind geschätzt und stehen unter `zu_pruefen`.

## Funde der Prüfregel in den 34 fertigen Karten

22 Routen und 32 Hütten oder Pässe. Nichts davon ist berichtigt. Eine Hütte oder ein Pass zählt ab 300 oder 400 m, eine Route ab 90 Grad.

| Karte | Fund | Gemessen |
|---|---|---|
| 01_everest | Route Nordostwand (Amerikanische Route 1984) (Cholatse) | 126 Grad neben der Richtung im Namen |
| 01_everest | Route Nordwand (nur der Name ist belegt, Verlauf geschätzt) (Lingtren) | 98 Grad neben der Richtung im Namen |
| 01_everest | Route Nordsporn (Nordgrat), Versuch von Griffith und Houseman 2016 (Chamlang) | 97 Grad neben der Richtung im Namen |
| 01_everest | Sherpani Col | 982 m neben der Landkarte, dort 27.85587, 87.00422 |
| 01_everest | Mera La | 460 m neben der Landkarte, dort 27.73400, 86.89320 |
| 02_rolwaling_cho_oyu | Nangpa La | 7328 m neben der Landkarte, dort 28.10722, 86.58778 |
| 03_k2 | Route Versuch 1902 am Nordostgrat (Eckenstein), bis rund 6600 m (Karakoram Baltoro Muztagh K2) | 113 Grad neben der Richtung im Namen |
| 03_k2 | Negrotto-Sattel (6300 m) | 693 m neben der Landkarte, dort 35.86173, 76.50345 |
| 05_mont_blanc | Route Normalweg über den Südgrat (nur Name mit Angaben) (Aiguille Du Peigne) | 130 Grad neben der Richtung im Namen |
| 05_mont_blanc | Col d’Amiante | 623 m neben der Landkarte, dort 45.91758, 7.30092 |
| 06_bluemlisalp | Route Von der Geltenhütte über den Col du Brochet und den Südgrat (Alps Bernese Alps Wildhorn) | 161 Grad neben der Richtung im Namen |
| 06_bluemlisalp | Col des Eaux Froides | 858 m neben der Landkarte, dort 46.35164, 7.38851 |
| 06_bluemlisalp | Balmhornhütte SAC | 354 m neben der Landkarte, dort 46.45121, 7.68961 |
| 06_bluemlisalp | Rindersattel | 523 m neben der Landkarte, dort 46.42408, 7.64750 |
| 06_bluemlisalp | Wisshorelücke | 531 m neben der Landkarte, dort 46.38042, 7.47155 |
| 06_bluemlisalp | Blüemlisalphütte SAC | 977 m neben der Landkarte, dort 46.51016, 7.77164 |
| 06_eiger_moench_jungfrau | Route Rottalsattel und Südostgrat (Normalweg) (Alps Bernese Alps Jungfrau) | 107 Grad neben der Richtung im Namen |
| 06_eiger_moench_jungfrau | Rottalhütte (SAC) | 885 m neben der Landkarte, dort 46.52612, 7.94474 |
| 06_eiger_moench_jungfrau | Berglihütte SAC | 871 m neben der Landkarte, dort 46.56679, 8.02053 |
| 06_eiger_moench_jungfrau | Mönchsjochhütte | 692 m neben der Landkarte, dort 46.55469, 8.00568 |
| 06_eiger_moench_jungfrau | Schmadrihütte SAC | 2872 m neben der Landkarte, dort 46.49916, 7.89231 |
| 06_eiger_moench_jungfrau | Dossenhütte (SAC) | 558 m neben der Landkarte, dort 46.65507, 8.16944 |
| 06_eiger_moench_jungfrau | Gaulihütte (SAC) | 495 m neben der Landkarte, dort 46.62382, 8.21667 |
| 06_eiger_moench_jungfrau | Wellhornsattel | 1246 m neben der Landkarte, dort 46.64123, 8.13629 |
| 06_eiger_moench_jungfrau | Bietschhornhütte (Akademischer Alpenclub Bern) | 1418 m neben der Landkarte, dort 46.39501, 7.81703 |
| 06_eiger_moench_jungfrau | Schmadrijoch | 467 m neben der Landkarte, dort 46.48223, 7.89570 |
| 06_eiger_moench_jungfrau | Baltschiederklause (SAC) | 784 m neben der Landkarte, dort 46.39498, 7.88980 |
| 06_eiger_moench_jungfrau | Baltschiederlicka | 1508 m neben der Landkarte, dort 46.40505, 7.91131 |
| 06_eiger_moench_jungfrau | Oberaletschhütte (SAC Chasseral) | 504 m neben der Landkarte, dort 46.42494, 7.97381 |
| 06_eiger_moench_jungfrau | Gemschlicke | 638 m neben der Landkarte, dort 46.52034, 8.14371 |
| 06_eiger_moench_jungfrau | Obers Studerjoch | 1124 m neben der Landkarte, dort 46.53472, 8.13852 |
| 06_eiger_moench_jungfrau | Gspaltenhornhütte (SAC) | 305 m neben der Landkarte, dort 46.51269, 7.81026 |
| 06_eiger_moench_jungfrau | Nässijoch | 1002 m neben der Landkarte, dort 46.59403, 8.11353 |
| 06_eiger_moench_jungfrau | Stockhornbiwak (SAC) | 2003 m neben der Landkarte, dort 46.37742, 7.88101 |
| 07_matterhorn | Route Leichtester Weg: Südflanke und Grat von der Bergstation Klein Matterhorn (ser Alpen/Breithorn Mittelgipfel) | 101 Grad neben der Richtung im Namen |
| 09_yosemite | Route Northwest Face (lera Sierra Nevada Mount Watkins) | 173 Grad neben der Richtung im Namen |
| 101_manaslu | Naike-Col (Lager 2) | 586 m neben der Landkarte, dort 28.58897, 84.57007 |
| 10_fitz_roy_cerro_torre | Route Travesía Cresta Sur (Guillaumet bis zur Scharte zur Mermoz) (Aguja Guillaumet) | 171 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Otra Vez (Westwand) (Aguja Standhardt) | 153 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Cumbre Sur (Südgrat) (Aguja Guillaumet) | 141 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Versuch Galgo und Gratton (Südwestwand) (Aguja Saint Exupery) | 115 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Anglo-argentinischer Versuch 1968 am Südostgrat (Cerro Torre) | 107 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Cristalli nel Vento 1994 (Nordgrat, umstrittene Neutour) (Cerro Torre) | 98 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Nordwand Linien (alter Eintrag) (El Mocho) | 98 Grad neben der Richtung im Namen |
| 10_fitz_roy_cerro_torre | Route Puerta Blanca (Ostseite) (Aguja Desmochada) | 93 Grad neben der Richtung im Namen |
| 14_denali | Silverthrone Col | 1038 m neben der Landkarte, dort 63.13800, -150.70536 |
| 27_ortler_adamello_brenta | Route Spigolo Graffer (Nordostkante) (Brenta Dolomites Campanile Basso) | 174 Grad neben der Richtung im Namen |
| 27_ortler_adamello_brenta | Route Via Armani, Nordwand (Brenta Dolomites Campanile Basso) | 122 Grad neben der Richtung im Namen |
| 27_ortler_adamello_brenta | Route Spigolo Fox (Südostkante) (Brenta Dolomites Campanile Basso) | 90 Grad neben der Richtung im Namen |
| 29_bernina_bergell | Route Südwestgrat (ps Bernina Range Piz Morteratsch) | 96 Grad neben der Richtung im Namen |
| 29_bernina_bergell | Chamanna Coaz | 1296 m neben der Landkarte, dort 46.38370, 9.83544 |
| 33_ecrins | Route Nordgrat (Normalweg) (Neu/Écrins/Aiguille Dibona) | 113 Grad neben der Richtung im Namen |
| 38_mount_whitney | Whitney Russell Col | 429 m neben der Landkarte, dort 36.58322, -118.28938 |
| 38_temple_crag | Winchell Col | 476 m neben der Landkarte, dort 37.10130, -118.52431 |
