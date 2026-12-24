# Eine Karte bauen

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

Danach im Kartenprojekt `git pull --rebase`, nur den eigenen Ordner und `index.json` hinzufügen, hochladen. Was `neu.py` unter `zu_pruefen` nennt, vorher nachschlagen. Eine bestehende Karte baut `karte.py` ohne `neu.py`.

## Drei Karten zugleich

Den Befehl `karte.py` einfach dreimal starten. `sperre.py` teilt Kerne und Speicher, wer länger wartet, kommt zuerst dran. Wird der Speicher knapp, hält es einen Schritt an und wiederholt ihn später. Selbst nichts sperren. `python3 sperre.py` zeigt, was gerade läuft.

- Abgebrochen? Denselben Befehl noch einmal, Fertiges bleibt. `karte.py KARTE stand` sagt, wie weit sie ist. Protokolle: `~/mm_arbeit/SCHLUESSEL/SCHRITT.log`.
- Nur Routen oder Lagen geändert: `karte.py KARTE ab routen` (Sekunden bis wenige Minuten). Gelände oder Gestein geändert: `ab bau`. Höhen geändert: `~/mm_arbeit/SCHLUESSEL/z.npy` und `gestein.npz` löschen, dann `ab laden`. Kam eine Höhenquelle nur zum Teil an, auch `roh_QUELLE.npy` löschen. Grenze geändert: den ganzen Ordner `~/mm_arbeit/SCHLUESSEL/` löschen.
- Zeilen mit `!` im Protokoll von `karte.py` sind Warnungen, bei denen das Programm weiterläuft (fehlende Höhenkachel, Grenze am Rand der groben Höhen, Gipfel stark gehoben, Stück viel zu klein). Jede ansehen, bevor es weitergeht.
- In einem Chat mit begrenzter Laufzeit je Befehl im Hintergrund starten: `setsid nohup python3 karte.py 125.1 > /tmp/k.txt 2>&1 &`

## Prüfen

`karte.py` ruft am Ende die unveränderten `pruefen.py` und `widerspruch.py` auf, beide müssen ja sagen. Dazu `lagepruefung.py`: Himmelsrichtung im Namen gegen die Seite des Bergs, Hütten und Pässe gegen die Landkarte. FALSCH ansehen und berichtigen, PRÜFEN nur ansehen. Ohne Netz oder Treffer bleibt es ein Hinweis. Der Selbsttest meldet bei Karten fast ohne Wände „Leichter Weg durch die Wand nicht gefunden“, das ist kein Fehler der Karte.

Probe an einem Ausschnitt, ohne die Karte anzufassen: `ausschnitt.py KARTE p1 SÜD WEST NORD OST`, dann `vergleich.py ../../massive/probe_SCHLUESSEL_p1 ORDNER_DER_FERTIGEN_KARTE bild.png`.

## Lagen setzen

`lagen.py` ohne Angaben zeigt alle Befehle. Die Recherche wird nie geändert, alles steht in der Konfig oder in `konfig/lage_…json`, `konfig/wegpunkte_…json`. Reihenfolge: `liste` (was passt nicht?), `rechnen`, `karte` ansehen, einzelne Punkte mit `setzen`, für Wände `wand` und die Zeilen in `lage_…json` (siehe `lage.py`), Normalwege mit `wege`.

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
| Höhenquellen | `hoehen`: Name oder Liste, die beste zuerst, jede weitere füllt Lücken. Vorhanden: Dateien in `quellen/`. `hoehen_schieben` (Quellen, die um Meter daneben liegen), `hoehen_name`, `hma_kacheln` |
| Höhen putzen | `ausreisser_m`, `ausreisser_klein_m`, `luecke_glatt`, `ersatz` (ASTER, Schlüssel nötig), `loecher`, `usgs_vorrang` |
| Höhen nachformen | `wandform` (senkrechte Wände aus 30 m, mit `nur`: `"routen"` oder Liste [Breite, Länge, m], `schonen`), `tuerme` und `turm_muster` (Nadeln mit `profil`), `grat_nachformen` (mit `rau`), `gipfel_heben`, `gipfel_dazu`, `gipfel_anheben`, `spitzen_kappe`, `formen` (Krater, Vulkanwände) |
| Grenze | ohne Angabe selbst gerechnet. `grenze_prom`, `selbstaendig_ab`, `selbstaendig_aussen`, `ziel_nah_m`, `hulle_spiel_m`, `rest_km2`, `grob_rand`, `kasten_rand_m`, `grenze_dazu`, `grenze_aussen` (Punkte), `grenze_linien` (Schnitte), `grenze_linie` (rundherum), `grenze_punkte`, `grenze_ring`, `grenze` (`umriss`, `kasten`, `prom`, `dazu`, `weg`, `vorland_z`, `glatt_m`), `grenzen` ohne `kachel_km` = genau dieser Kasten |
| Einheiten | `einheit_prom`, `einheit_klein_km2`, `einheit_gross_km2`, `einheiten_gruppen` (Berge nach Namen), `einheit_gruppe_km`, `einheit_nah_km`, `einheit_haupt`, `einheit_teilen_km2` (größere werden geteilt), `kachel_km`, `kachel_rand_km` |
| Bild | `bild_monate`, `bild_tage`, `bild_aufnahmen`, `bild_res`, `bild_teile`, `bild_anzahl`, `bild_hell`, `fels_im_bild`, `felsfarbe`, `osm_teile` |
| Boden | `baumgrenze`, `gras_bis` (sonst 400 m darüber), `schneegrenze`, `wueste` (true oder `fels_ab_m`, `fels_ab_grad`), `sand` (`rot`, `schutt_ab`, `steil_bis`), `vulkan` (`asche_bis`, `lava_ab`, `lava_hoch`, `gras_bis`, `eis_heute`), `wege_bis_z` (darüber keine Wanderwege), `schattenseite` |
| Gestein | `gestein`: `standard`, `fest` 0 bis 3, `linie`, `flaechen`, `gebiete` (mit `z`: von, bis), `karte` (geologische Karte), `hand`. `dolomit`, `zonen` |
| Gefahren | `rgi` (Gletschergegend), `schnee_ab`, `lawine_faktor`, `eisbruch_ab_grad`, `eisbruch_wert`, `serac_kante`, `spalten_geschaetzt`, `spalten_bild`, `spalten_flach`, `spalten_glatt`, `stein_regel`, `stein_nur_beschrieben`, `gefahr_streifen` |
| Wände | `waende_auto` (`steil`, `hoch`, `stueck` oder false), `waende` (von Hand), `waende_weglassen`, `wandnamen`, `leichteste_frei` (schreibt das Programm), `grat_steil`, `feldgroesse_m`, `markant` |
| Lagen | `wegpunkte_berichtigt` („Name“, „Berg\|Name“ oder „Kennung\|Name“), `wegpunkte_neu`, `wegpunkte_korrektur`, `wegpunkte_route`, `wegpunkte_richtung`, `wegpunkte_einfuegen`, `wegpunkte_genau`, `wegpunkte_strahl`, `zwischenpunkte`, `berichtigt`, `orte_korrektur`, `orte_zusatz`, `orte_dazu`, `gelaendelinie`, `wege_suchen` |
| Routen | `abschnitt_korrektur`, `routen_korrektur`, `route_wert`, `folgt_auch`, `folgt_route` (dieselbe Route zweimal), `lager_wert`, `lager_ohne_wert` |
| Namen | `namen`, `namen_dazu`, `namen_umschrift`, `namen_umkreis_m` |
| Nadeln aus dem Laserscan (USA) | `hoehen`: `["usa_1m","usa"]` mit `laserscan` (Namen der Kacheln, je 300 MB), `nadeln` (schmale Spitzen nicht wegmitteln), `waende` mit `art`: `nadel` (ein Netz rundherum). Vorlage `konfig/massiv_76.json` |
| Einzelfälle | `eis_dazu` (Eisrinne, die im Gletscherarchiv fehlt), `osm_ohne` (Weg der Landkarte, der in Wahrheit Kletterei ist), `spalten_hoechstens`, `wand_teile` (Teil einer großen Wand mit eigenem Wert), `ohne_waende` (Gebiet ohne eigene Wandnetze), `wand_osm_gipfel`, `route_korrektur`, `orte_ohne`, `eisgefahr_recherche` (false) |
| Klettergarten | `felsen`, `linien`, `laserscan`, `punktwolke`, `scan_flicken`, `wege_zwischen`, `weg_breite_m`, `weg_stueck_m`, `weg_einheit_m`, `streifen_m`, `netz_m`, `feld_min_m`, `griffe_passend`, `gelaende_heben` (false, wenn an niedrigen Felsen Felder zu schmal werden), `orte_lage`, `maske_ansicht_teiler` |

Wie ein Schalter genau aussieht, steht am Anfang der Datei, die ihn liest: `grep -ln SCHALTER *.py`. Ein Beispiel findet `grep -l SCHALTER ../konfig/*.json`.

## Neue Höhenquelle

Eine Datei in `quellen/` mit `NAME`, `LIZENZ` und `hoehen(B,epsg,ziel,form,res,da)`, Vorlage `spanien.py` (Kartendienst) oder `trentino.py` (Kacheln). Dazu ein Kasten in `GEBIETE` in `quellen/__init__.py`. Nur frei, ohne Anmeldung und mit Erlaubnis zum Weitergeben.

## Gut zu wissen

- `wandform` nur an wirklich senkrechten Wänden (Türme, Tafelberge). In gewöhnlichem Hochgebirge macht es die groben Höhen schlechter, das ist an vier Bergen nachgemessen.
- Bei `rechnen` werden Berge, an denen viele Routen eng nebeneinander liegen, besser von Hand gesetzt. Danach immer das Bild ansehen.
- Fertige Nachbarn legen Grenze, Netz und Höhen am Rand fest. Das neue Stück passt sich an, der Nachbar bleibt unverändert.
