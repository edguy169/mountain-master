# Eine Karte bauen

> **Keine Webseiten öffnen und nicht im Netz suchen (gilt ab sofort, 24.12.2026, 23:20 Uhr).** WebFetch, WebSearch und der Browser sind beim Kartenbau verboten, auch für Agenten. Jede Seite muss der Auftraggeber von Hand erlauben, und nachts sitzt niemand da. Erlaubt ist nur, was das Bauprogramm selbst lädt (Höhen, Bilder, OpenStreetMap). Unklare Lagen klärt man mit Recherche, Namen und Höhen aus OpenStreetMap und dem Gelände. Bleibt es unklar, die beste Lage nehmen, in der Konfig als geschätzt kennzeichnen und in den Bericht unter „Später nachsehen“ schreiben. Nicht nachfragen, nicht warten.

Ein Programm für alle Landschaften. Alle Befehle laufen im Ordner `verfahren/programm/`. KARTE ist die Stücknummer (3.1), der Ordner (massiv_05_mont_blanc) oder der Schlüssel der Konfig (05).

## Einrichten (einmal je Rechner)

`pip install --break-system-packages numpy scipy opencv-python-headless rasterio geopandas pyproj scikit-image shapely requests netCDF4 matplotlib`, dazu `gcc`. Für `punktwolke` auch `laspy lazrs`. `mountain-master-maps` liegt neben `mountain-master`. Rohdaten landen in `~/mm_daten`, Zwischenstände in `~/mm_arbeit`. Beides nie hochladen.

## Beispiel, neue Karte

```
python3 neu.py 125.1 gestein=Andesit fest=2 schneegrenze=2700    # legt konfig/massiv_125_1.json an, Höhenquellen wählt es selbst
python3 karte.py 125.1 bis laden                                 # Höhen, Bild, Gletscher, Wege holen
python3 lagen.py 125.1 gipfel                                    # liegen die Gipfel richtig? mit "setzen" rücken
python3 lagen.py 125.1 rechnen                                   # Routen auf Grate, Rinnen und Wege legen
python3 lagen.py 125.1 karte "Mount Rainier"                     # Bild ansehen, falsche Punkte mit "setzen DATEI" berichtigen
python3 karte.py 125.1                                           # alles bauen und prüfen
python3 lagen.py 125.1 karte "Mount Rainier" fertig              # gebaute Linien ansehen
python3 bilder.py 125.1 uebersicht /tmp/u.jpg                   # Übersicht und Hauptwand ansehen, beides vor dem Hochladen Pflicht
python3 bilder.py 125.1 wand /tmp/w.jpg "Mount Rainier" 0        # 0 ist die Himmelsrichtung, in die die Wand schaut
python3 fertig.py 125.1                                          # offen.md schreiben, ins Kartenprojekt legen (nur bei zweimal ja)
```

`neu.py` meldet `ACHTUNG`, wenn der Gipfel in der Kartenliste und in der Recherche mehr als 300 m auseinanderliegen (132 von 978 Bergen). Dann gilt die Lage der Recherche, am Bild prüfen. Bei Bergen aus Vulkangestein setzt es `vulkan` selbst dazu. Einzelne Berge bekommen `grenze_ring`, bei Hochflächen und breiten Massiven den Schalter löschen, wenn der Ring über den Berg läuft.

Danach im Kartenprojekt `git pull --rebase`, nur den eigenen Ordner und `index.json` hinzufügen, hochladen. Was `neu.py` unter `zu_pruefen` nennt, aus Recherche, OpenStreetMap und Gelände schätzen, nicht im Netz suchen. Eine bestehende Karte baut `karte.py` ohne `neu.py`.

## Drei Karten zugleich

Den Befehl `karte.py` einfach dreimal starten. `sperre.py` teilt Kerne und Speicher, wer länger wartet, kommt zuerst dran. Wird der Speicher knapp, hält es einen Schritt an und wiederholt ihn später. Selbst nichts sperren. `python3 sperre.py` zeigt, was gerade läuft.

- Abgebrochen? Denselben Befehl noch einmal, Fertiges bleibt. `karte.py KARTE stand` sagt, wie weit sie ist. Protokolle: `~/mm_arbeit/SCHLUESSEL/SCHRITT.log`.
- Nur Routen oder Lagen geändert: `karte.py KARTE ab routen` (Sekunden bis wenige Minuten). Gelände oder Gestein geändert: `ab bau`. Höhen geändert: `~/mm_arbeit/SCHLUESSEL/z.npy` und `gestein.npz` löschen, dann `ab laden`. Kam eine Höhenquelle nur zum Teil an, auch `roh_QUELLE.npy` löschen. Grenze geändert: den ganzen Ordner `~/mm_arbeit/SCHLUESSEL/` löschen.
- Zeilen mit `!` im Protokoll von `karte.py` sind Warnungen, bei denen das Programm weiterläuft (fehlende Höhenkachel, Grenze am Rand der groben Höhen, Gipfel stark gehoben, Stück viel zu klein). Jede ansehen, bevor es weitergeht.
- In einem Chat mit begrenzter Laufzeit je Befehl im Hintergrund starten: `setsid nohup python3 karte.py 125.1 > /tmp/k.txt 2>&1 &`

## Prüfen

`karte.py` ruft am Ende die unveränderten `pruefen.py` und `widerspruch.py` auf, beide müssen ja sagen. Dazu `lagepruefung.py`: Himmelsrichtung im Namen gegen die Seite des Bergs, Hütten und Pässe gegen die Landkarte. FALSCH ansehen und berichtigen, PRÜFEN nur ansehen. Ohne Netz oder Treffer bleibt es ein Hinweis. Der Selbsttest meldet bei Karten fast ohne Wände „Leichter Weg durch die Wand nicht gefunden“, das ist kein Fehler der Karte.

Probe an einem Ausschnitt, ohne die Karte anzufassen: `ausschnitt.py KARTE p1 SÜD WEST NORD OST`, dann `vergleich.py ../../massive/probe_SCHLUESSEL_p1 ORDNER_DER_FERTIGEN_KARTE bild.png`.

## Kurze schwere Stellen und Steine (seit 26.12.2026)
Nennt ein Abschnitt der Recherche eine kurze Stelle („eine Stelle V“, „zwei Seillängen Grad V“, „kurzer Überhang“, „Eis bis 60 Grad“), sind nur so viele Felder so schwer, der Rest ist leichter (`stelle.py`). Von Hand im Abschnitt: `stelle_m` (Länge der Stelle, 0 heißt der ganze Abschnitt), `stelle_zahl`, `sonst_fels`, `sonst_eis`, `neigung`, `stein_hoechstens` (Prozent je Stunde), `fixseile`.
Steine bleiben auf flachem Gletscher liegen, außer direkt am Fuß einer Felswand. Eine fertige Karte berichtigt `python3 ../karten_eichen.py richte ORDNER`, auch nach `routen_nachtragen.py`.

## Linie zu steil (seit 26.12.2026)
Am Ende des Baus steht „ZU STEIL“, wo eine Linie mindestens 25 Grad steiler läuft als in der Recherche. Meist hat ein geschätzter Punkt sie in eine Wand gezogen. Dann `python3 ../linien_steil.py suche ORDNER --merken` und `python3 ../karten_eichen.py richte ORDNER`. Belegte Punkte bleiben. Die neue Lage steht in `verfahren/karten_eichen_wege.json` und gilt auch beim nächsten Neubau. Bleibt eine Stelle, mit Grund in den Bericht.

## Bänder, berühmte Stellen, bekannte Eisabbrüche (seit 31.12.2026)
`karte.py` ruft am Ende `../stellen.py`. Es trägt die Spalte `band` ein und markiert die Stellen aus `../stellen/beruehmt_*.txt`. Auf eine fertige Karte ohne Neubau: `python3 ../stellen.py richte ORDNER` (erst mit `--probe`). Neue Stelle: eine Zeile in `beruehmt_*.txt`, dann `python3 ../stellen_lesen.py liste`. Fehlt ein bekannter Eisabbruch, `eisbrueche` in die Konfig (Schreibweise in `FORMAT.md`), dann `karte.py KARTE ab gefahren`.

**Ortsnamen (KARTEN-S 6).** Danach laufen `../doppelte_orte.py` (ein Ort, der doppelt steht, wird einer, Entscheidungen in `../lagernamen/doppelte.txt`), `../lagernamen.py` (Lagerplätze heißen nach dem Ort, von Hand gesetzte Namen in `../lagernamen/von_hand.txt`, Wörter in `woerter.txt`, `eigenschaften.txt` und `eigennamen.txt`) und die Prüfung `../ortsnamen_pruefen.py`. Meldet sie etwas, eine Zeile in `doppelte.txt` oder `von_hand.txt` schreiben und die drei Programme noch einmal laufen lassen. Alle neuen Namen einmal ansehen (`python3 ../lagernamen.py ORDNER --probe --liste DATEI`), dann `python3 ../lagernamen_liste.py` für die englischen Texte.

**Wanderwege (FIX-13 E).** `karte.py` ruft auch `../wanderwege.py`: Auf einem Abschnitt, der als Weg eingetragen ist, geht man. Die Linie wird auf den Weg verlegt, ist die Karte zu grob, bekommen die Felder den Wert des Abschnitts. Klettersteige und alles mit Drahtseil, Ketten oder Leitern bleiben. Prüfen: `python3 ../wanderwege.py pruefe`, eine fertige Karte richten: `python3 ../wanderwege.py richte ORDNER`.

**Gipfelnamen (FIX-13 E).** `../gipfelnamen.py` sorgt dafür, dass auf einer Karte kein Gipfelname und keine Kennung zweimal vorkommt (Himmelsrichtung dazu). Der erste behält Namen und Kennung, sonst finden alte Spielstände ihn nicht.

**Stellen, die nach Menschen heißen (KARTEN-S 7).** Danach läuft `../menschenstellen.py`. Neue Stelle: eine Zeile in `../stellen/menschen.txt`, dann `python3 ../menschenstellen.py richte ORDNER` und `python3 ../menschenstellen.py pruefe`. Auch nach `routen_nachtragen.py` noch einmal laufen lassen. Meldet die Prüfung einen Namen, der kein Mensch ist, kommt er in `../stellen/keine_menschen.txt`. Haben sich auf einer Karte nur Namen geändert, genügt für das Etappenblatt `etappen KARTE --stand`.

## Nur Lawinen und Eisschlag neu rechnen (seit 01.01.2027)
`python3 verfahren/gefahr_neu.py rechne ORDNER` rechnet auf einer fertigen Karte nur die Gefahr von oben neu, ohne Höhen zu laden. Felder, Nummern, Routen und Lager bleiben. `--probe` schreibt nichts. Fertige Karten (`gefahr_stand` in `massiv.json`) überspringt es. Ändert sich ein Eisabbruch in der Konfig (`eisbrueche`), reicht `rechne ORDNER --eis`, die Lawinen bleiben dabei unberührt. Wo die Recherche Eisschlag nennt, hält `verfahren/eis_belegt.json` die Mindeststufe fest (Feldnummern, gilt bis zum nächsten Neubau der Karte). Vorher `kern.so` neu übersetzen, wenn `kern.c` neuer ist: `gcc -O3 -march=native -fopenmp -shared -fPIC -o verfahren/programm/kern.so verfahren/programm/kern.c -lm`. `pruefe` prüft alle Karten. Große Karten einzeln, sonst reicht der Speicher nicht. Danach die Etappenblätter.

## Neu bauen ohne Schlüssel und ohne Höhenquellen (seit 31.12.2026)
Eine fertige Karte trägt ihre Höhen im vollen Raster bei sich. `MM_AUS_KARTE=1 python3 karte.py KARTE` baut sie daraus neu, mit demselben Gitter und derselben Grenze (`aus_karte.py`). Bei Karten mit NASA-Höhen geschieht das von selbst, wenn der Schlüssel fehlt. Nach einem Neubau noch einmal `routen_nachtragen.py`, `pendel_frei.py` und `karten_eichen.py richte`, wenn die Karte dort Einträge hat, danach `stellen.py`.

## Lagen setzen

**Zuerst immer `lagen.py KARTE rechnen` (seit 24.12.2026, 23:40 Uhr).** Das Programm legt alle Routen selbst. Von Hand (`setzen`) nur, was `lagepruefung.py` als FALSCH meldet, dazu höchstens fünf berühmte Routen (Bekanntheit A). Alles andere bleibt als geschätzt stehen. Die Erfahrung aus der Probe weiter unten, dass alles von Hand gelegt wurde, gilt nicht mehr.

Nachgemessen am Huayna Potosí (118.1) mit 27 Routen: Ohne jede Handarbeit liegen die Linien von `rechnen` in der Mitte 96 m neben den von Hand gelegten, und 24 von 27 sind auf derselben Seite. Das reicht. Nennt der Name einer Route eine einzige Himmelsrichtung, rückt `rechnen` falsche Punkte seit 25.12.2026 selbst auf diese Seite (abschalten mit `"richtung_selbst": false`).

`lagen.py` ohne Angaben zeigt alle Befehle. Die Recherche wird nie geändert, alles steht in der Konfig oder in `konfig/lage_…json`, `konfig/wegpunkte_…json`. Reihenfolge: `liste` (was passt nicht?), `rechnen`, `karte` ansehen, einzelne Punkte mit `setzen`, für Wände `wand` und die Zeilen in `lage_…json` (siehe `lage.py`), Normalwege mit `wege`.

**So sieht es aus**

```
setzen.json   {"grund":"nach Führer und Landkarte",
               "punkte":{"Nasskamm":[47.7115,15.6643], "KENNUNG|Einstieg":[47.70,15.68,1500]},      ein Punkt für alle Routen oder für eine
               "orte":{"Waxriegelhaus":[47.69,15.71]},
               "routen":{"KENNUNG":{"punkte":[["Einstieg",47.70,15.68],["Gipfel",47.69,15.69]],"enden":[1]}}}      ganze Linie neu, enden: Nummer des Punkts am Ende jedes Abschnitts, der erste Punkt hat die Nummer 0
Konfig        "abschnitt_korrektur":[{"route":"KENNUNG","abschnitt":"Name des Abschnitts","setze":{"gefahr_stufe":1},"grund":"..."}]      setze auch: fels, eis, baustein, name, fest
              "folgt_route":{"KENNUNG":null}      Verweis aufheben, die Route behält ihre eigene Linie. Mit einer Kennung statt null folgt sie dieser
              "grenze_punkte":[{"name":"Preiner Gscheid","lat":47.676,"lon":15.724,"art":"pass"}, ...]      Grenze von Hand, rundherum, art pass oder tal
              "gipfel_dazu":[{"name":"Pico Norte","lat":-16.6375,"lon":-67.7889,"z":6403,"suche_m":100}]      Nebengipfel, der in groben Höhen zu niedrig ist
Bilder        bilder.py KARTE wand w.jpg "NAME" GRAD ENTFERNUNG BREITE      NAME ist Gipfel, Hütte oder Wegpunkt. Breite Wände brauchen rund 4300 und 4200
```

**Erfahrung aus der Probe (Rax, Mount Adams, Illimani)**

- Die Lagen der Recherche sind geschätzt und lagen bis 1,6 km daneben, auch auf der falschen Bergseite. Alle drei Karten wurden mit `setzen` oder `wege` von Hand gelegt, das dauerte 8 bis 12 Minuten je Karte. Wege und Steige: `wege`. Wände: `setzen` mit `routen` und `enden`.
- `rechnen` schreibt `konfig/wegpunkte_…json`, und die geht vor `setzen` mit `routen`. Wer von Hand setzt, lässt `rechnen` weg oder löscht diese Datei.
- Lager heißen an mehreren Bergen oft gleich („Lager 1 1983“). `setzen` nimmt dann nur den Berg, der dem Punkt am nächsten liegt, und sagt das. Sicher ist `"Berg|Name"` oder `"KENNUNG|Name"`, auch bei `orte`. Bei `zwischenpunkte` geht `"route":"KENNUNG"` oder `"berg":"Name"`.
- `lagen.py gipfel` prüft nur die Ziele der Karte. Nebengipfel, Lager und Pässe aus der Recherche selbst mit der Landkarte vergleichen (`karte … bild`).
- Zacken an einer Gratroute: Der Abschnitt mit dem Baustein Felsgrat springt auf ein Gratfeld daneben. Mit `abschnitt_korrektur` den Baustein auf „Leichter Fels“ stellen.
- Ein Grat, der als markant und mit Steinschlag beschrieben ist, bekommt überall Stufe 3. Abhilfe `gefahr_stufe`.
- `karte.py` ändert auch `massive/index.json` im eigenen Klon. Diese Datei nie hochladen.
- Mehrere Agenten: jeder ein eigener Klon. Vom Kartenprojekt reicht `git clone --depth 1 --filter=blob:none --no-checkout`, dann `git sparse-checkout set --no-cone '/*.json' '/*.md'` und fertige Nachbarn dazu, sonst sind es 5 GB je Klon.

## Landschaften (`landschaft` in der Konfig, Werte in `landschaften.json`)

| Name | Für |
|---|---|
| `alpen` | Hochgebirge mit genauen Höhen der Länder |
| `grob` | Hochgebirge weltweit, nur 30-m-Höhen |
| `sierra` | Granit mit wenig Eis, USA |
| `alaska` | sehr große Karten auf 10 m |
| `himalaya` | sehr große Karten, Lager, Eisbrüche. NASA-Höhen nur mit `~/.nasa.hdr`, sonst Copernicus |
| `dolomit` | gebankter Kalk mit gelben Wänden |
| `vulkan` | Asche, Lava, Krater. Vorgaben für die Tropen, außerhalb `schattenseite` (`Nord` oder `Süd`) und `spalten_geschaetzt` null setzen, `neu.py` macht das selbst |
| `granittuerme` | Nadeln, die in groben Höhen fehlen (Patagonien) |
| `wueste` | Sandsteinwände über Sand |
| `klettergarten` | einzelne Felsen aus dem Laserscan, braucht `felsen` von Hand, Vorlage `landschaft/g8/konfig/massiv_148.json` |

Was in der Konfig steht, geht vor. Zwei zugleich: `"landschaft": ["grob","vulkan"]`, die spätere geht vor.

## Schalter der Konfig

**Kopf.** `nr`, `nummer` (andere Nummer in der Kartenliste), `name`, `ordner`, `stueck`, `art`, `welle`, `version`, `epsg`, `res` (Rasterweite), `halbkugel`, `hauptwind_grad` (woher), `gipfel` (Liste: name, lat, lon, z, id, `suche_m`), `recherche` (Nummern oder Ordner), `recherche_dazu`, `hinweise_hoehen`, `quellen_dazu`, `offen_punkte`.

| Bereich | Schalter |
|---|---|
| Höhenquellen | `hoehen`: Name oder Liste, die beste zuerst, jede weitere füllt Lücken. Vorhanden: Dateien in `quellen/`. `hoehen_schieben` (Quellen, die um Meter daneben liegen), `quelle_ohne` (`{"arktis":[[Süd,West,Nord,Ost]]}`, dort ist die Quelle kaputt und die nächste füllt), `hoehen_name`, `hma_kacheln` |
| Höhen putzen | `ausreisser_m`, `ausreisser_klein_m`, `luecke_glatt`, `ersatz` (ASTER, Schlüssel nötig), `loecher`, `usgs_vorrang` |
| Höhen nachformen | `wandform` (senkrechte Wände aus 30 m, mit `nur`: `"routen"` oder Liste [Breite, Länge, m], `schonen`), `tuerme` und `turm_muster` (Nadeln mit `profil`), `grat_nachformen` (mit `rau`), `gipfel_heben`, `gipfel_dazu`, `gipfel_anheben`, `spitzen_kappe`, `formen` (Krater, Vulkanwände) |
| Grenze | ohne Angabe selbst gerechnet. `grenze_prom`, `selbstaendig_ab`, `selbstaendig_aussen`, `ziel_nah_m`, `hulle_spiel_m`, `rest_km2`, `grob_rand`, `kasten_rand_m`, `grenze_dazu`, `grenze_aussen` (Punkte), `grenze_linien` (Schnitte), `grenze_linie` (rundherum), `grenze_punkte`, `grenze_ring`, `grenze` (`umriss`, `kasten`, `prom`, `dazu`, `weg`, `vorland_z`, `glatt_m`), `grenzen` ohne `kachel_km` = genau dieser Kasten |
| Einheiten | `einheit_prom`, `einheit_klein_km2`, `einheit_gross_km2`, `einheiten_gruppen` (Berge nach Namen), `einheit_gruppe_km`, `einheit_nah_km`, `einheit_haupt`, `einheit_teilen_km2` (größere werden geteilt), `kachel_km`, `kachel_rand_km` |
| Bild | `bild_monate`, `bild_tage`, `bild_aufnahmen`, `bild_klar`, `bild_res`, `bild_teile`, `bild_anzahl`, `bild_hell`, `fels_im_bild`, `felsfarbe`, `osm_teile` |
| Boden | `baumgrenze`, `gras_bis` (sonst 400 m darüber), `schneegrenze`, `wueste` (true oder `fels_ab_m`, `fels_ab_grad`), `sand` (`rot`, `schutt_ab`, `steil_bis`), `vulkan` (`asche_bis`, `lava_ab`, `lava_hoch`, `gras_bis`, `eis_heute`), `eis_bild` (`weiter_m`, `hell`, `zunge`, `klein`, wenn das Archiv nur runde Scheiben hat: das Eis kommt dann aus dem Satellitenbild), `wege_bis_z` (darüber keine Wanderwege), `schattenseite` |
| Gestein | `gestein`: `standard`, `fest` (0 fest, 1 normal, 2 brüchig, 3 sehr brüchig, nach der Recherche, jede Stufe mehr heißt rund fünfmal so viel Steinschlag), `linie`, `flaechen`, `gebiete` (mit `z`: von, bis), `karte` (geologische Karte), `hand`. `dolomit`, `zonen` |
| Gefahren | `rgi` (Gletschergegend, 13 Tian Shan, Pamir und Kongur, 14 Hindukusch und Karakorum, 15 Himalaya), `rgi_dazu` (Liste, wenn die Karte in zwei Gegenden liegt), `schnee_ab`, `lawine_faktor`, `eisbruch_ab_grad`, `eisbruch_wert`, `serac_kante`, `spalten_geschaetzt`, `spalten_bild`, `spalten_flach`, `spalten_glatt`, `stein_regel`, `stein_nur_beschrieben`, `gefahr_streifen` |
| Wände | `waende_auto` (`steil`, `hoch`, `stueck` oder false), `waende` (von Hand), `waende_weglassen`, `wandnamen`, `leichteste_frei` (schreibt das Programm), `grat_steil`, `feldgroesse_m`, `markant` |
| Lagen | `wegpunkte_berichtigt` („Name“, „Berg\|Name“ oder „Kennung\|Name“), `wegpunkte_neu`, `wegpunkte_korrektur`, `wegpunkte_route`, `wegpunkte_richtung`, `wegpunkte_einfuegen`, `wegpunkte_genau`, `wegpunkte_strahl`, `zwischenpunkte`, `berichtigt`, `orte_korrektur`, `orte_zusatz`, `orte_dazu`, `gelaendelinie`, `wege_suchen` |
| Routen | `abschnitt_korrektur`, `routen_korrektur`, `route_wert`, `folgt_auch`, `folgt_route` (dieselbe Route zweimal), `lager_wert`, `lager_ohne_wert` |
| Namen | `namen`, `namen_dazu`, `namen_umschrift`, `namen_umkreis_m` |
| Nadeln aus dem Laserscan (USA) | `hoehen`: `["usa_1m","usa"]` mit `laserscan` (Namen der Kacheln, je 300 MB), `nadeln` (schmale Spitzen nicht wegmitteln), `waende` mit `art`: `nadel` (ein Netz rundherum). Vorlage `konfig/massiv_76.json` |
| Einzelfälle | `eis_dazu` (Eisrinne, die im Gletscherarchiv fehlt), `osm_ohne` (Weg der Landkarte, der in Wahrheit Kletterei ist), `spalten_hoechstens`, `wand_teile` (Teil einer großen Wand mit eigenem Wert), `ohne_waende` (Gebiet ohne eigene Wandnetze), `wand_osm_gipfel`, `route_korrektur`, `orte_ohne`, `eisgefahr_recherche` (false) |
| Klettergarten | `felsen`, `linien`, `laserscan` (USA), `scan_quellen` (Namen aus quellen/, für England, NRW und Polen `mapterhorn_1m`), `nachbau`, `punktwolke`, `scan_flicken`, `wege_zwischen`, `weg_breite_m`, `weg_stueck_m`, `weg_einheit_m`, `streifen_m`, `netz_m`, `feld_min_m`, `griffe_passend`, `gelaende_heben` (false, wenn an niedrigen Felsen Felder zu schmal werden), `orte_lage`, `maske_ansicht_teiler` |

Wie ein Schalter genau aussieht, steht am Anfang der Datei, die ihn liest: `grep -ln SCHALTER *.py`. Ein Beispiel findet `grep -l SCHALTER ../konfig/*.json`.

## Klettergarten, der kurze Weg
`python3 neu.py STUECK; python3 kletter.py KARTE rechnen; python3 kletter.py KARTE wege auto; python3 karte.py KARTE`. Route ohne Verlauf in der Recherche: unter `linien` der Wert `"ohne"`. Alles Weitere nur, wo etwas falsch ist.

## Klettergarten Schritt für Schritt
Vorlagen mit Umrissen und Routen: `landschaft/g8/konfig/massiv_152.json` (Granit, einzeln stehende Türme) und `massiv_148.json` (Sandsteinwände). Erklärt sind alle Schalter in `klettergarten.py`.
1. `python3 neu.py STUECK` legt die Konfig an: je Recherchedatei ein Fels mit Nullpunkt, alle Routen unter `linien`, dazu die feinste freie Höhenquelle unter `scan_quellen`. Alle Koordinaten sind Meter vom Nullpunkt (Ost, Nord).
2. `python3 kletter.py KARTE karte FELS aus.jpg 150` zeigt den Laserscan von oben mit Meternetz, Landkarte und Wegpunkten. Liegt der Fels woanders, `nullpunkt` ändern (auch `gipfel` lat, lon). `kletter.py KARTE osm FELS 300` nennt Felsen und Kletterpunkte der Landkarte.
   **Schnell und als Regelfall:** `python3 kletter.py KARTE rechnen` rechnet Umriss, Oberkante, Gipfel und Lage aller Routen selbst. Schritt 2 bis 4 von Hand nur, wo das Ergebnis falsch ist.
3. `fuss` (Fußlinie, der Fels liegt LINKS der Laufrichtung) und `oben` (je Fußpunkt ein Punkt an der Oberkante) eintragen, bei freien Türmen `rund`. Hat ein Fels mehrere Wände: `teile`. Mit `karte` und `netz` ansehen, bis die Säulen sauber von unten nach oben laufen und sich nicht kreuzen.
4. Je Route `bei` (Meter vom Nullpunkt, ein Punkt genügt meist) unter `linien`.
5. `kletter.py KARTE wege NAME=LON,LAT|LON,LAT` und die Namen in `wege_zwischen` eintragen. Alle Felsen einer Karte müssen am Ende ein zusammenhängendes Stück sein.
6. `karte.py KARTE`, danach `kletter.py KARTE routen ORDNER`, `kletter.py KARTE foto ...`, `kletter.py KARTE stoert`.

**Kein Laserscan, oder er hat den Fels gelöscht:** Schalter `nachbau` (Umriss in lat, lon, Höhe, Steilheit, siehe `nachbauen()` in `klettergarten.py`). Umriss aus der Landkarte, Höhe und Form aus der Recherche. Dann wie oben weiter, die Karte nennt es unter `offen_punkte`.

## Neue Höhenquelle

Eine Datei in `quellen/` mit `NAME`, `LIZENZ` und `hoehen(B,epsg,ziel,form,res,da)`, Vorlage `spanien.py` (Kartendienst) oder `trentino.py` (Kacheln). Dazu ein Kasten in `GEBIETE` in `quellen/__init__.py`. Nur frei, ohne Anmeldung und mit Erlaubnis zum Weitergeben.

## Gut zu wissen

- **Vor dem Abgeben.** `seen_pruefen.py` (Routen durch Wasser) und `routen_fehlen.py` (Routen der Recherche, die still aus der Karte gefallen sind) laufen an der fertigen Karte in Sekunden. Beide Prüfungen merken das nicht.
- **Seen und Meer.** `wasser.py` verbindet die Uferstücke aus OpenStreetMap zu ganzen Seen und nimmt ebene Flächen der Höhen dazu (vorher standen große Seen und Fjorde als grüne Wiese mit blauen Dreiecken in der Karte). Karten am See oder am Meer, die vor dem 24.12.2026, 23 Uhr gebaut sind, in der Übersicht ansehen, dann reicht `karte.py KARTE ab bau`. Abschalten mit `wasser_eben: false`. Bleibt am Meer ein Teil Wiese (unruhige Laserdaten), `"meer_unter": 0` in die Konfig: zusammenhängende Flächen bis zu dieser Höhe ab 2 ha sind dann Wasser. Trockentäler in der Wüste stehen in der Landkarte als Flüsse, dort `"wasser_linien": false` setzen.
- **Antarktis.** `neu.py` setzt südlich von 60 Grad `eis_antarktis`: Dort ist alles Eis, was kein Fels ist (Felsumrisse aus OpenStreetMap, dazu Bild und Steilheit), denn das Gletscherarchiv kennt das Festland nicht. Südlich von 82,5 Grad gibt es kein Satellitenbild, die Farben sind dann gemalt (`antarktis.py`), das gehört in `offen_punkte`. Bildmonate sind Dezember und Januar.
- `wandform` nur an wirklich senkrechten Wänden (Türme, Tafelberge). An Granitwänden macht es Stufen und Gruben, dort ist `tuerme` mit `profil` besser (Vorlage `konfig/massiv_199_1.json`). In gewöhnlichem Hochgebirge macht es die groben Höhen schlechter, das ist an vier Bergen nachgemessen.
- Bei `rechnen` werden Berge, an denen viele Routen eng nebeneinander liegen, besser von Hand gesetzt. Danach immer das Bild ansehen.
- **Niedrige Felsen:** Nach dem Bau eines Klettergartens `python3 anlauf.py ORDNER PROJEKTORDNER` laufen lassen, dann beide Prüfungen. Routen mit nur einem Feld bekommen das Feld vor dem Einstieg dazu, sonst kann man sie im Spiel nicht klettern.
- **Nur das Bild einer fertigen Karte neu** (Wolken, Winter, Kanten): `python3 bild_neu.py ORDNER MONATE`, erst ansehen, dann mit `schreiben`. Verdächtige Karten findet `bild_wolken_suchen.py`.
- **Immer bewölkte Berge** (Tropen, Neuguinea, Westküsten): `"bild_klar": 40` in der Konfig sucht selbst die 40 Aufnahmen, auf denen der Berg am freiesten ist, und nimmt je Bildpunkt nur klare Stellen. Am Gletscher gilt eine der dunkelsten, so macht Neuschnee ihn nicht größer. Dauert ein bis drei Minuten. Danach `bild.npy` und `eis.npy` löschen und `ab laden`.
- Vulkane der Tropen: `vulkan.eis_heute` schneidet das Gletscherarchiv auf das heutige Eis zu. Seit dem 24.12.2026 um 23 Uhr zählen auch graue, schmutzige Zungen (`{"hell": 0.42, "zunge": [0.145, 0.84]}`), vorher fehlten bis zu ein Viertel der Fläche. Das Ergebnis immer mit dem Satellitenbild vergleichen.
- Grönland am Inlandeis: Das Gletscherarchiv kennt dort fast kein Eis. `eis_antarktis: true` nimmt das Eis aus dem Satellitenbild.
- `grenze_ring` mit `weit_m` über 3500 wächst über das Höhengitter hinaus, dann fehlen Randfelder.
- Grenze einer schon gebauten Karte geändert: `~/mm_arbeit/SCHLUESSEL` und den alten Ordner unter `massive/` löschen, sonst übernimmt das Laden das alte Gitter und schneidet am alten Rand ab (Fund Rila).
- Fertige Nachbarn legen Grenze, Netz und Höhen am Rand fest. Das neue Stück passt sich an, der Nachbar bleibt unverändert.
- Wald endet 100 m über der Baumgrenze, Wiese bei `gras_bis` (sonst 400 m darüber). Im Himalaya und Karakorum reicht die Wiese höher, dort `gras_bis` rund 800 m über der Baumgrenze setzen.
- Flacher Gletscher (unter 18 Grad) mitten in einem Felsabschnitt ab Fels 3 bleibt Gehgelände, als eigener Abschnitt „Flacher Gletscher dazwischen“.
- Angehobene Nebengipfel (`gipfel_dazu`) behalten in der Karte ihren Namen aus der Konfig. Abschalten mit `gipfel_dazu_namen` false.
- „Formregeln“ offen wegen einzelner Felder, die zu schmal oder zu lang sind: `zusammen` legt sie jetzt selbst zum Nachbarfeld. Hilft das nicht, ist es meist eine dünne Zunge am Rand des Stücks (`zipfel_m` größer als 25 hilft nur neben Wasser). `MM_DUMP=datei.npz` vor `pruefen_karte.py KARTE pruefen` nennt die Felder.
- Steht in OpenStreetMap ein Gipfel falsch, der schon als Ziel in der Karte ist: `"namen_umschrift":{"Name":""}` lässt den zweiten Namen weg.
