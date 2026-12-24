# Liste der Recherche für den Rest des Grundspiels

Erzeugt am 21.12.2026 aus `daten/karten.json`, `daten/routen.json` und `daten/massivliste.json`. Das sind die 27 Karten des Grundspiels (P329), die nicht in Welle 1 sind: 27 Stücke, 119 Ziele, 448 Einträge. Es gelten derselbe Auftrag und dieselben Regeln wie für Welle 1 (`recherche/AUFTRAG_WELLE1.md`, `recherche/FORMAT_RECHERCHE.md` mit allen Ergänzungen am Ende). Bearbeitet wird nur der Block, der freigegeben ist. Ist ein Ziel fertig und hochgeladen, aus `[ ]` ein `[x]` machen. Die Zahl ist die Zahl der Einträge in `daten/routen.json`. Bei 0 die Routen nach der Tabelle unten selbst suchen.

**Was recherchiert wird (P319, P215).**

| Gebirge | Was recherchiert wird |
|---|---|
| Himalaya, Karakorum, Patagonien und andere große Gebirge | Alle echten Routen, dazu leichtester Weg und Abstieg |
| Alpen, Dolomiten, Yosemite und ähnliche | Alle Routen, die eine große Wand ab rund 300 m ganz durchsteigen und deren Verlauf bekannt ist, dazu leichtester Weg und Abstieg und alle Einträge aus `daten/routen.json` |
| Einzelne Türme wie Devils Tower oder Castleton Tower | Alle Routen mit bekanntem Verlauf |
| Klettergärten, und jedes Gebiet ohne Wand ab rund 300 m | Die bekanntesten Routen je Fels oder Wand, höchstens zehn neue. Was schon in `daten/routen.json` steht, bleibt immer drin |
| Nebengipfel (Ziel mit `NEU` und `nebengipfel_von`) | Eine oder zwei echte Routen, wenn sie bekannt sind, sonst keine. Nicht lange suchen (P215) |

- Jedes Ziel bekommt echte Routen, außer Nebengipfel ohne bekannte Route. Steht bei einem Ziel 0, die Routen nach dieser Tabelle selbst suchen.
- Einträge mit der Art `ATTEMPT` sind Versuche und keine fertigen Routen. Sie werden als Versuch erfasst, eine Route dazu wird nicht erfunden.
- Felsen in einem Klettergarten, die eigene Ziele sein sollten, kommen als eigene Datei dazu und stehen am Ende unter `neue_ziele` in der Datei des Ziels, zu dem sie gehören.
- **Dateinamen.** Der Dateiname ist die Kennung des Ziels, darin wird jedes der Zeichen `< > : " / \ | ? *` durch `_` ersetzt, weil Windows sie in Dateinamen nicht erlaubt. In der Datei selbst (Feld `ziel`) bleibt die Kennung unverändert. Die Pfade in den Listen sind schon so geschrieben.

# Block Achttausender

## Stück 108.1 Kangchenjunga und Janak (12 Ziele, 36 Einträge)

- [x] Jannu (7710 m), 11, `recherche/massiv_95/OBJ_HIMALAYA_KANCHENJUNGA_HIMAL_JANNU.json`
- [x] Kangchenjunga (8586 m), 7, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_KANGCHENJUNGA.json`
- [x] Yalung Kang (8505 m), 1, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_YALUNG_KANG.json`
- [x] Kabru South (7318 m), 2, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_KABRU_SOUTH.json`
- [x] Siniolchu (6888 m), 2, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_SINIOLCHU.json`
- [x] Kangchenjunga South (8476 m), 1, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_KANGCHENJUNGA_SOUTH.json`
- [x] Kangchenjunga Central (8473 m), 1, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_KANGCHENJUNGA_CENTRAL.json`
- [x] Kabru (7412 m), 3, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_KABRU.json`
- [x] Jongsang (7462 m), 2, `recherche/massiv_210/OBJ_HIMALAYA_KANGCHENJUNGA_JANAK_HIMAL_JONGSANG.json`
- [x] Domo (7447 m), 2, `recherche/massiv_210/OBJ_HIMALAYA_KANGCHENJUNGA_JANAK_HIMAL_DOMO.json`, dazu die 3 Einträge von Dome Kang, das hier als Teil von Domo zählt
- [x] Nepal Peak (7177 m), 2, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_NEPAL_PEAK.json`
- [x] Pandim (6691 m), 2, `recherche/massiv_95/OBJ_HIMALAYA_KANGCHENJUNGA_HIMAL_PANDIM.json`

## Stück 127.1 Manaslu Himal (4 Ziele, 14 Einträge)

- [x] Manaslu (8163 m), 7, `recherche/massiv_101/OBJ_HIMALAYA_MANASLU_HIMAL_MANASLU.json`
- [x] Himalchuli (7893 m), 3, `recherche/massiv_101/OBJ_HIMALAYA_MANASLU_HIMAL_HIMALCHULI.json`
- [x] Ngadi Chuli (7871 m), 2, `recherche/massiv_101/OBJ_HIMALAYA_MANASLU_HIMAL_NGADI_CHULI.json`
- [x] Baudha (6672 m), 2, `recherche/massiv_101/OBJ_HIMALAYA_MANASLU_HIMAL_BAUDHA.json`

## Stück 137.1 Langtang und Jugal (4 Ziele, 14 Einträge)

- [x] Shishapangma (8027 m), 5, `recherche/massiv_174/OBJ_HIMALAYA_JUGAL_HIMAL_SHISHAPANGMA.json`
- [x] Langtang Lirung (7227 m), 5, `recherche/massiv_107/OBJ_HIMALAYA_LANGTANG_HIMAL_LANGTANG_LIRUNG.json`
- [x] Dorje Lakpa (6966 m), 2, `recherche/massiv_107/OBJ_HIMALAYA_LANGTANG_HIMAL_DORJE_LAKPA.json`
- [x] Yala Peak (5500 m), 2, `recherche/massiv_107/OBJ_HIMALAYA_LANGTANG_HIMAL_YALA_PEAK.json`

# Block Ostalpen

## Stück 14.1 Wetterstein und Karwendel (9 Ziele, 41 Einträge)

- [x] Birkkarspitze (2749 m), 0, `recherche/massiv_17/NEU_Karwendel_Birkkarspitze.json`
- [x] Grubenkarspitze (2663 m), 0, `recherche/massiv_17/NEU_Karwendel_Grubenkarspitze.json`
- [x] Lamsenspitze (2508 m), 0, `recherche/massiv_17/NEU_Karwendel_Lamsenspitze.json`
- [x] Schüsselkarspitze (2553 m), 15, `recherche/massiv_16/OBJ_ALPS_WETTERSTEIN_MOUNTAINS_SCHUSSELKARSPITZE.json`
- [x] Laliderer Spitze (2588 m), 8, `recherche/massiv_17/OBJ_ALPS_KARWENDEL_LALIDERER_SPITZE.json`
- [x] Zugspitze (2962 m), 6, `recherche/massiv_16/OBJ_ALPS_WETTERSTEIN_MOUNTAINS_ZUGSPITZE.json`
- [x] Oberreintalturm (2014 m), 6, `recherche/massiv_16/OBJ_ALPS_WETTERSTEIN_MOUNTAINS_OBERREINTALTURM.json`
- [x] Hochwanner (2744 m), 3, `recherche/massiv_16/OBJ_ALPS_WETTERSTEIN_MOUNTAINS_HOCHWANNER.json`
- [x] Alpspitze (2628 m), 3, `recherche/massiv_16/OBJ_ALPS_WETTERSTEIN_MOUNTAINS_ALPSPITZE.json`

## Stück 15.1 Kaisergebirge (5 Ziele, 54 Einträge)

- [x] Bauernpredigtstuhl (2119 m), 4, `recherche/massiv_18/OBJ_ALPS_KAISER_MOUNTAINS_BAUERNPREDIGTSTUHL.json`
- [x] Fleischbank (2186 m), 23, `recherche/massiv_18/OBJ_ALPS_KAISER_MOUNTAINS_FLEISCHBANK.json`
- [x] Predigtstuhl (2116 m), 12, `recherche/massiv_18/OBJ_ALPS_KAISER_MOUNTAINS_PREDIGTSTUHL.json`
- [x] Kleine Halt (2116 m), 9, `recherche/massiv_18/OBJ_ALPS_KAISER_MOUNTAINS_KLEINE_HALT.json`
- [x] Totenkirchl (2190 m), 6, `recherche/massiv_18/OBJ_ALPS_KAISER_MOUNTAINS_TOTENKIRCHL.json`

## Stück 16.1 Berchtesgadener Alpen (3 Ziele, 15 Einträge)

- [x] Watzmann (2713 m), 6, `recherche/massiv_19/OBJ_ALPS_BERCHTESGADEN_ALPS_WATZMANN.json`
- [x] Hochkönig (2941 m), 5, `recherche/massiv_19/OBJ_ALPS_BERCHTESGADEN_ALPS_HOCHKONIG.json`
- [x] Hochkalter (2607 m), 4, `recherche/massiv_19/OBJ_ALPS_BERCHTESGADEN_ALPS_HOCHKALTER.json`

## Stück 18.1 Stubaier Alpen, Wildspitze (7 Ziele, 9 Einträge)

- [x] Wilder Freiger (3418 m), 0, `recherche/massiv_21/NEU_Stubaier Alpen_Wilder Freiger.json`
- [x] Pflerscher Tribulaun (3097 m), 0, `recherche/massiv_21/NEU_Stubaier Alpen_Pflerscher Tribulaun.json`
- [x] Schlicker Seespitze (2804 m), 0, `recherche/massiv_21/NEU_Stubaier Alpen_Schlicker Seespitze.json`
- [x] Wildspitze (3768 m), 3, `recherche/massiv_43/OBJ_ALPS_OTZTAL_ALPS_WILDSPITZE.json`
- [x] Weißkugel (3738 m), 2, `recherche/massiv_43/OBJ_ALPS_OTZTAL_ALPS_WEISSKUGEL.json`
- [x] Similaun (3606 m), 2, `recherche/massiv_43/OBJ_ALPS_OTZTAL_ALPS_SIMILAUN.json`
- [x] Zuckerhütl (3507 m), 2, `recherche/massiv_21/OBJ_ALPS_STUBAI_ALPS_ZUCKERHUTL.json`

## Stück 18.2 Zillertaler Alpen, Großglockner (8 Ziele, 22 Einträge)

- [x] Großglockner (3798 m), 5, `recherche/massiv_23/OBJ_ALPS_HOHE_TAUERN_GROSSGLOCKNER.json`
- [x] Großvenediger (3657 m), 5, `recherche/massiv_23/OBJ_ALPS_HOHE_TAUERN_GROSSVENEDIGER.json`
- [x] Kleinglockner (3770 m), 2, `recherche/massiv_24/OBJ_ALPS_EASTERN_ALPS_GLOCKNER_GROUP_KLEINGLOCKNER.json`
- [x] Großes Wiesbachhorn (3564 m), 2, `recherche/massiv_23/OBJ_ALPS_HOHE_TAUERN_GROSSES_WIESBACHHORN.json`
- [x] Hochfeiler (3509 m), 2, `recherche/massiv_22/OBJ_ALPS_ZILLERTAL_ALPS_HOCHFEILER.json`
- [x] Großer Möseler (3480 m), 2, `recherche/massiv_22/OBJ_ALPS_ZILLERTAL_ALPS_GROSSER_MOSELER.json`
- [x] Olperer (3476 m), 2, `recherche/massiv_22/OBJ_ALPS_ZILLERTAL_ALPS_OLPERER.json`
- [x] Hochgall (3436 m), 2, `recherche/massiv_44/OBJ_ALPS_RIESERFERNER_GROUP_HOCHGALL.json`

## Stück 20.1 Dachstein (4 Ziele, 14 Einträge)

- [x] Hoher Dachstein (2995 m), 7, `recherche/massiv_25/OBJ_ALPS_DACHSTEIN_MOUNTAINS_HOHER_DACHSTEIN.json`
- [x] Großer Donnerkogel (2054 m), 3, `recherche/massiv_25/OBJ_ALPS_DACHSTEIN_MOUNTAINS_GROSSER_DONNERKOGEL.json`
- [x] Strichkogel (2034 m), 2, `recherche/massiv_25/OBJ_ALPS_DACHSTEIN_MOUNTAINS_STRICHKOGEL.json`
- [x] Gosauer Mandl (2011 m), 2, `recherche/massiv_25/OBJ_ALPS_DACHSTEIN_MOUNTAINS_GOSAUER_MANDL.json`

## Stück 21.1 Gesäuse und Hochschwab, Planspitze (2 Ziele, 7 Einträge)

- [x] Hochtor (2369 m), 0, `recherche/massiv_26/NEU_Gesäuse und Hochschwab_Hochtor.json`
- [x] Planspitze (2117 m), 7, `recherche/massiv_26/OBJ_ALPS_ENNSTAL_ALPS_PLANSPITZE.json`

## Stück 23.1 Gesäuse und Hochschwab, Heukuppe (Rax) (1 Ziele, 0 Einträge)

- [x] Heukuppe (Rax) (2007 m), 0, `recherche/massiv_26/NEU_Gesäuse und Hochschwab_Heukuppe (Rax).json`

# Block Westalpen und Südalpen

## Stück 24.1 Ortler, Adamello und Brenta (8 Ziele, 48 Einträge)

- [x] Campanile Basso (2883 m), 14, `recherche/massiv_28/OBJ_ALPS_BRENTA_DOLOMITES_CAMPANILE_BASSO.json`
- [x] Ortler (3905 m), 11, `recherche/massiv_27/OBJ_ALPS_ORTLER_ALPS_ORTLER.json`
- [x] Crozzon di Brenta (3135 m), 8, `recherche/massiv_28/OBJ_ALPS_BRENTA_DOLOMITES_CROZZON_DI_BRENTA.json`
- [x] Königspitze (3851 m), 5, `recherche/massiv_27/OBJ_ALPS_ORTLER_ALPS_KONIGSPITZE.json`
- [x] Monte Zebrù (3735 m), 3, `recherche/massiv_27/OBJ_ALPS_ORTLER_ALPS_MONTE_ZEBRU.json`
- [x] Thurwieserspitze (3652 m), 3, `recherche/massiv_27/OBJ_ALPS_ORTLER_ALPS_THURWIESERSPITZE.json`
- [x] Monte Cevedale (3769 m), 2, `recherche/massiv_27/OBJ_ALPS_ORTLER_ALPS_MONTE_CEVEDALE.json`
- [x] Cima Presanella (3558 m), 2, `recherche/massiv_46/OBJ_ALPS_ADAMELLO_PRESANELLA_ALPS_CIMA_PRESANELLA.json`

## Stück 25.1 Bernina und Bergell (11 Ziele, 55 Einträge)

- [x] Piz Badile (3308 m), 23, `recherche/massiv_30/OBJ_ALPS_BREGAGLIA_RANGE_PIZ_BADILE.json`
- [x] Piz Bernina (4048 m), 5, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_PIZ_BERNINA.json`
- [x] Piz Palü (3899 m), 6, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_PIZ_PALU.json`
- [x] Piz Cengalo (3369 m), 5, `recherche/massiv_30/OBJ_ALPS_BREGAGLIA_RANGE_PIZ_CENGALO.json`
- [x] Piz Scerscen (3971 m), 3, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_PIZ_SCERSCEN.json`
- [x] Piz Roseg (3937 m), 3, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_PIZ_ROSEG.json`
- [x] Crast' Agüzza (3870 m), 3, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_CRAST_AGUZZA.json`
- [x] Piz Zupò (3996 m), 2, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_PIZ_ZUPO.json`
- [x] Piz Morteratsch (3751 m), 2, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_PIZ_MORTERATSCH.json`
- [x] Monte Disgrazia (3678 m), 2, `recherche/massiv_30/OBJ_ALPS_BREGAGLIA_RANGE_MONTE_DISGRAZIA.json`
- [x] Bellavista (3922 m), 1, `recherche/massiv_29/OBJ_ALPS_BERNINA_RANGE_BELLAVISTA.json`

## Stück 26.1 Alpstein (4 Ziele, 0 Einträge)

- [x] Säntis (2502 m), 0, `recherche/massiv_32/NEU_Alpstein_Säntis.json`
- [x] Altmann (2435 m), 0, `recherche/massiv_32/NEU_Alpstein_Altmann.json`
- [x] Hundstein (2157 m), 0, `recherche/massiv_32/NEU_Alpstein_Hundstein.json`
- [x] Kreuzberge (2065 m), 0, `recherche/massiv_32/NEU_Alpstein_Kreuzberge.json`

## Stück 27.1 Écrins (7 Ziele, 37 Einträge)

- [x] Dôme de Neige des Écrins (4015 m), 0, `recherche/massiv_33/NEU_Écrins_Dôme de Neige des Écrins.json`
- [x] Ailefroide (3954 m), 0, `recherche/massiv_33/NEU_Écrins_Ailefroide.json`
- [x] Mont Pelvoux (3946 m), 0, `recherche/massiv_33/NEU_Écrins_Mont Pelvoux.json`
- [x] Les Bans (3669 m), 0, `recherche/massiv_33/NEU_Écrins_Les Bans.json`
- [x] Aiguille Dibona (3131 m), 0, `recherche/massiv_33/NEU_Écrins_Aiguille Dibona.json`
- [x] La Meije (3984 m), 24, `recherche/massiv_33/OBJ_ALPS_CRINS_MASSIF_LA_MEIJE.json`
- [x] Barre des Écrins (4102 m), 13, `recherche/massiv_33/OBJ_ALPS_ECRINS_MASSIF_BARRE_DES_ECRINS.json`

## Stück 28.1 Vercors und Chartreuse, Grand Veymont (2 Ziele, 0 Einträge)

- [x] Grand Veymont (2341 m), 0, `recherche/massiv_34/NEU_Vercors und Chartreuse_Grand Veymont.json`
- [x] Mont Aiguille (2085 m), 0, `recherche/massiv_34/NEU_Vercors und Chartreuse_Mont Aiguille.json`

## Stück 29.1 Vercors und Chartreuse, Dent de Crolles (1 Ziele, 0 Einträge)

- [x] Dent de Crolles (2062 m), 0, `recherche/massiv_34/NEU_Vercors und Chartreuse_Dent de Crolles.json`

## Stück 30.1 Grajische Alpen (1 Ziele, 12 Einträge)

- [x] Gran Paradiso (4061 m), 12, `recherche/massiv_35/OBJ_ALPS_GRAIAN_ALPS_GRAN_PARADISO.json`

## Stück 32.1 Grigna und Resegone (3 Ziele, 0 Einträge)

- [x] Grigna Settentrionale (2409 m), 0, `recherche/massiv_37/NEU_Grigna und Resegone_Grigna Settentrionale.json`
- [x] Grignetta (2177 m), 0, `recherche/massiv_37/NEU_Grigna und Resegone_Grignetta.json`
- [x] Resegone (1875 m), 0, `recherche/massiv_37/NEU_Grigna und Resegone_Resegone.json`

# Block Klettergärten und USA

## Stück 39.1 Fränkische Schweiz (5 Ziele, 3 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [x] Weißenstein, 0, `recherche/massiv_48/NEU_Fränkische Schweiz_Weißenstein.json`
- [x] Rodenstein, 0, `recherche/massiv_48/NEU_Fränkische Schweiz_Rodenstein.json`
- [x] Röthelfels, 0, `recherche/massiv_48/NEU_Fränkische Schweiz_Röthelfels.json`
- [x] Krottenseer Turm, 2, `recherche/massiv_48/OBJ_EUROPE_OUTSIDE_ALPS_FRANCONIAN_JURA_KROTTENSEER_TURM.json`
- [x] Waldkopf, 1, `recherche/massiv_48/OBJ_EUROPE_OUTSIDE_ALPS_FRANCONIAN_JURA_WALDKOPF.json`

## Stück 5.2 Tuolumne, The Incredible Hulk (5 Ziele, 16 Einträge)

- [x] The Incredible Hulk (3444 m), 5, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_THE_INCREDIBLE_HULK.json`
- [x] Mount Conness (3837 m), 4, `recherche/massiv_39/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MOUNT_CONNESS.json`
- [x] Mount Ritter (4006 m), 3, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MOUNT_RITTER.json`
- [x] Cathedral Peak (3326 m), 3, `recherche/massiv_39/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_CATHEDRAL_PEAK.json`
- [x] Matthes Crest (3201 m), 1, `recherche/massiv_39/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MATTHES_CREST.json`

## Stück 33.1 High Sierra, Temple Crag (4 Ziele, 20 Einträge)

- [x] Temple Crag (3957 m), 7, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_TEMPLE_CRAG.json`
- [x] Mount Sill (4316 m), 6, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MOUNT_SILL.json`
- [x] North Palisade (4343 m), 4, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_NORTH_PALISADE.json`
- [x] Thunderbolt Peak (4268 m), 3, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_THUNDERBOLT_PEAK.json`

## Stück 34.1 High Sierra, Mount Whitney (3 Ziele, 11 Einträge)

- [x] Mount Whitney (4421 m), 4, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MOUNT_WHITNEY.json`
- [x] Mount Russell (4296 m), 4, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MOUNT_RUSSELL.json`
- [x] Mount Williamson (4383 m), 3, `recherche/massiv_38/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_MOUNT_WILLIAMSON.json`

## Stück 77.1 Front Range (2 Ziele, 10 Einträge)

- [x] Longs Peak (4346 m), 7, `recherche/massiv_76/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_LONGS_PEAK.json`
- [x] Petit Grepon (3658 m), 3, `recherche/massiv_76/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_PETIT_GREPON.json`

## Stück 166.1 Tahquitz (1 Ziele, 10 Einträge)

- [x] Tahquitz Rock (2438 m, Höhe berichtigt), 10, `recherche/massiv_132/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SAN_JACINTO_MOUNTAINS_TAHQUITZ_ROCK.json`

## Stück 183.1 Eldorado Canyon und Flatirons (2 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [x] Flatirons, 0, `recherche/massiv_148/NEU_Eldorado Canyon und Flatirons_Flatirons.json`
- [x] Redgarden Wall, 0, `recherche/massiv_148/NEU_Eldorado Canyon und Flatirons_Redgarden Wall.json`

## Stück 187.1 Joshua Tree (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [x] Hidden Valley und Saddle Rocks, 0, `recherche/massiv_152/NEU_Joshua Tree_Hidden Valley und Saddle Rocks.json`
