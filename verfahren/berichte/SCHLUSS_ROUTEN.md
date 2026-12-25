# Schlussprüfung, Routen auf den fertigen Karten

Werkzeug `verfahren/routen_glatt.py`. Felder, Höhen und Nachbarn bleiben, geändert sind nur die Linien und die Werte der Felder darauf. Gezählt wird, wo eine Linie deutlich länger ist als der kürzeste Weg auf dem Fels zwischen zwei Wegpunkten. Umwege, die als Wegpunkt in der Recherche stehen, zählen nicht.

| | Karte | Zacken vorher | danach | Felder mit berichtigten Haken | Pendel neu | Routen mit neuer Lage | prüfen, widerspruch |
|---|---|---|---|---|---|---|---|
| [x] | massiv_130_damaraland_spitzkoppe | 2 | 0 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_104_rakaposhi_haramosh | 14 | 0 | 0 | 0 | 1 | ja, ja |
| [x] | massiv_10_fitz_roy_cerro_torre | 341 | 14 | 0 | 3 | 0 | ja, ja |
| [x] | massiv_03_broad_peak | 165 | 9 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_02_rolwaling_cho_oyu | 72 | 0 | 0 | 0 | 1 | ja, ja |
| [x] | massiv_12_dhaulagiri | 80 | 0 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_11_annapurna | 101 | 0 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_101_manaslu | 39 | 0 | 0 | 0 | 2 | ja, ja |
| [x] | massiv_13_nanga_parbat | 29 | 12 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_107_shishapangma | 43 | 3 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_06_eiger_moench_jungfrau | 269 | 7 | 0 | 0 | 52 | ja, ja |
| [x] | massiv_07_matterhorn | 182 | 0 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_07_weissmies | 4 | 0 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_05_mont_blanc | 531 | 24 | 345 | 3 | 2 | ja, ja |
| [x] | massiv_09_yosemite | 14 | 0 | 0 | 0 | 32 | ja, ja |
| [x] | massiv_08_tre_cime | 118 | 12 | 0 | 0 | 0 | ja, ja |
| [x] | massiv_14_denali | 150 | 9 | 0 | 1 | 0 | ja, ja |
| [x] | massiv_01_everest | 217 | 10 | 0 | 0 | 1 | ja, ja |
| [x] | massiv_03_k2 | 115 | 0 | 0 | 1 | 1 | ja, ja |
| [x] | massiv_95_kangchenjunga | 114 | 0 | 0 | 0 | 0 | ja, ja |

## Behalten wie vorher oder nachzusehen

## Außerhalb des Grundspiels

Macht der Agent für Bilder und Lagen, 145 Karten, alle ohne Haken unten in der Liste sind vergeben und in Arbeit. Alle übrigen Karten außerhalb des Grundspiels haben keine Treffer, keine berichtigten Haken und keine Pendel und bleiben, wie sie sind.

| | Karte | Zacken vorher | danach | Felder mit berichtigten Haken | Pendel neu | Routen mit neuer Lage | prüfen, widerspruch |
|---|---|---|---|---|---|---|---|
| [ ] | massiv_56_neuseelaendische_alpen_aoraki_mount_cook | | | | | | |
| [ ] | massiv_94_garhwal_himalaya_meru_peak | | | | | | |
| [ ] | massiv_88_cordillera_blanca_huascaran_sur | | | | | | |
| [ ] | massiv_74_kaukasus_ushba | | | | | | |
| [ ] | massiv_49_hida_gebirge_norden | | | | | | |
| [ ] | massiv_99_central_tien_shan | | | | | | |
| [ ] | massiv_183_waddington_range | | | | | | |
| [ ] | massiv_78_kanadische_rockies_north_twin_peak | | | | | | |
| [ ] | massiv_179_high_hindu_kush_noshaq | | | | | | |
| [ ] | massiv_49_hida_gebirge_hotaka_dake | | | | | | |
| [ ] | massiv_182_hispar_muztagh_kunyang_chhish | | | | | | |
| [ ] | massiv_193_western_kokshaal_too | | | | | | |
| [ ] | massiv_197_academy_of_sciences_range | | | | | | |
| [ ] | massiv_94_nanda_devi_und_kumaon | | | | | | |
| [ ] | massiv_106_qionglai_mountains | | | | | | |
| [ ] | massiv_168_panmah_muztagh | | | | | | |
| [ ] | massiv_31_urner_alpen_wendenstoecke | | | | | | |
| [ ] | massiv_97_cordillera_real_huayna_potosi | | | | | | |
| [ ] | massiv_103_central_washington_cascades_mount_stuart | | | | | | |
| [ ] | massiv_171_kilimanjaro | | | | | | |
| [ ] | massiv_200_high_atlas_jebel_toubkal | | | | | | |
| [ ] | massiv_98_principal_cordillera_aconcagua | | | | | | |
| [ ] | massiv_100_southern_washington_cascades_mount_adams | | | | | | |
| [ ] | massiv_163_cordillera_huayhuash | | | | | | |
| [ ] | massiv_169_sentinel_range | | | | | | |
| [ ] | massiv_170_baffin_island_auyuittuq | | | | | | |
| [ ] | massiv_196_suedgroenland_tasermiut | | | | | | |
| [ ] | massiv_199_fenriskjeften | | | | | | |
| [ ] | massiv_207_shakhdara_range | | | | | | |
| [ ] | massiv_20_allgaeuer_und_lechtaler_alpen | | | | | | |
| [ ] | massiv_51_tanigawa_gebirge | | | | | | |
| [ ] | massiv_57_arthurs_pass | | | | | | |
| [ ] | massiv_63_black_cuillin | | | | | | |
| [ ] | massiv_70_steiner_alpen | | | | | | |
| [ ] | massiv_75_north_cascades_early_winters_spires | | | | | | |
| [ ] | massiv_77_teton_range | | | | | | |
| [ ] | massiv_87_cajon_del_maipo | | | | | | |
| [ ] | massiv_97_cordillera_real_illampu | | | | | | |
| [ ] | massiv_103_central_washington_cascades_mount_index | | | | | | |
| [ ] | massiv_175_selkirk_mountains | | | | | | |
| [ ] | massiv_215_trans_alay_range | | | | | | |
| [ ] | massiv_219_ellesmere_island_barbeau_peak | | | | | | |
| [ ] | massiv_23_hohe_tauern_hochalmspitze | | | | | | |
| [ ] | massiv_36_cottische_alpen | | | | | | |
| [ ] | massiv_55_uebrige_berge_in_japan_daisen | | | | | | |
| [ ] | massiv_66_snowdonia | | | | | | |
| [ ] | massiv_71_pyrenaeen_pic_du_midi_d_ossau | | | | | | |
| [ ] | massiv_75_north_cascades_mount_baker | | | | | | |
| [ ] | massiv_81_ala_archa_kyrgyz_ala_too | | | | | | |
| [ ] | massiv_83_jotunheimen | | | | | | |
| [ ] | massiv_90_drakensberg_giant_s_castle | | | | | | |
| [ ] | massiv_98_principal_cordillera_cerro_juncal | | | | | | |
| [ ] | massiv_98_principal_cordillera_cerro_mercedario | | | | | | |
| [ ] | massiv_100_southern_washington_cascades_mount_rainier | | | | | | |
| [ ] | massiv_102_colombian_andes_ritacuba_blanco | | | | | | |
| [ ] | massiv_117_kebnekaise_massif | | | | | | |
| [ ] | massiv_118_nordland_mountains | | | | | | |
| [ ] | massiv_164_bugaboos | | | | | | |
| [ ] | massiv_166_saint_elias_mountains_mount_lucania | | | | | | |
| [ ] | massiv_172_cordillera_darwin_monte_sarmiento | | | | | | |
| [ ] | massiv_180_central_hindu_kush_koh_i_marchech | | | | | | |
| [ ] | massiv_181_central_volcanic_zone_llullaillaco | | | | | | |
| [ ] | massiv_181_central_volcanic_zone_monte_pissis | | | | | | |
| [ ] | massiv_181_central_volcanic_zone_ojos_del_salado | | | | | | |
| [ ] | massiv_187_southern_patagonian_icefield_cerro_murallon | | | | | | |
| [ ] | massiv_188_wind_river_range_wolfs_head | | | | | | |
| [ ] | massiv_191_rwenzori | | | | | | |
| [ ] | massiv_195_bhutan_himalaya_jomolhari | | | | | | |
| [ ] | massiv_201_kongur_tagh | | | | | | |
| [ ] | massiv_217_yazgulem_range | | | | | | |
| [ ] | massiv_55_uebrige_berge_in_japan_rishiri | | | | | | |
| [ ] | massiv_69_julische_alpen | | | | | | |
| [ ] | massiv_71_pyrenaeen_aneto | | | | | | |
| [ ] | massiv_74_kaukasus_mount_bazarduezue | | | | | | |
| [ ] | massiv_82_transili_alatau | | | | | | |
| [ ] | massiv_88_cordillera_blanca_ranrapalca | | | | | | |
| [ ] | massiv_89_mount_kenya | | | | | | |
| [ ] | massiv_90_drakensberg_mont_aux_sources | | | | | | |
| [ ] | massiv_102_colombian_andes_nevado_del_huila | | | | | | |
| [ ] | massiv_102_colombian_andes_nevado_del_ruiz | | | | | | |
| [ ] | massiv_102_colombian_andes_pico_simon_bolivar | | | | | | |
| [ ] | massiv_109_himachal_himalaya_indrasan | | | | | | |
| [ ] | massiv_113_southern_carpathians_costila | | | | | | |
| [ ] | massiv_114_lyngen_alps | | | | | | |
| [ ] | massiv_116_apennin | | | | | | |
| [ ] | massiv_119_sierra_nevada | | | | | | |
| [ ] | massiv_120_korsika | | | | | | |
| [ ] | massiv_125_krimgebirge | | | | | | |
| [ ] | massiv_131_squamish_sea_to_sky | | | | | | |
| [ ] | massiv_133_orkney | | | | | | |
| [ ] | massiv_135_verdon_gorge | | | | | | |
| [ ] | massiv_145_calanques | | | | | | |
| [ ] | massiv_147_battert | | | | | | |
| [ ] | massiv_165_pamir_alai | | | | | | |
| [ ] | massiv_166_saint_elias_mountains_mount_blackburn | | | | | | |
| [ ] | massiv_166_saint_elias_mountains_mount_fairweather | | | | | | |
| [ ] | massiv_166_saint_elias_mountains_mount_logan | | | | | | |
| [ ] | massiv_177_lord_howe_island | | | | | | |
| [ ] | massiv_180_central_hindu_kush_koh_e_bandaka | | | | | | |
| [ ] | massiv_180_central_hindu_kush_mir_samir | | | | | | |
| [ ] | massiv_185_central_mexican_volcanoes_la_malinche | | | | | | |
| [ ] | massiv_185_central_mexican_volcanoes_nevado_de_toluca | | | | | | |
| [ ] | massiv_192_ganesh_und_sringi | | | | | | |
| [ ] | massiv_194_baffin_island_walker_citadel | | | | | | |
| [ ] | massiv_195_bhutan_himalaya_gangkhar_puensum | | | | | | |
| [ ] | massiv_198_cordillera_occidental | | | | | | |
| [ ] | massiv_200_high_atlas_m_goun | | | | | | |
| [ ] | massiv_202_northern_patagonian_icefield_monte_san_lorenzo | | | | | | |
| [ ] | massiv_208_california_cascades | | | | | | |
| [ ] | massiv_220_gangdise_kailash_range | | | | | | |
| [ ] | massiv_224_sawatch_range | | | | | | |
| [ ] | massiv_227_colima_volcanic_complex | | | | | | |
| [ ] | massiv_228_costa_rica | | | | | | |
| [ ] | massiv_237_nalakankar_himal | | | | | | |
| [ ] | massiv_238_namcha_barwa_himal | | | | | | |
| [ ] | massiv_246_royal_society_range | | | | | | |
| [ ] | massiv_247_schweizerland | | | | | | |
| [ ] | massiv_40_raetikon | | | | | | |
| [ ] | massiv_45_totes_gebirge | | | | | | |
| [ ] | massiv_55_uebrige_berge_in_japan_myogi | | | | | | |
| [ ] | massiv_56_fiordland | | | | | | |
| [ ] | massiv_58_vulkane_der_nordinsel_ruapehu | | | | | | |
| [ ] | massiv_58_vulkane_der_nordinsel_taranaki | | | | | | |
| [ ] | massiv_68_hohe_tatra | | | | | | |
| [ ] | massiv_74_kaukasus_mount_elbrus | | | | | | |
| [ ] | massiv_74_kaukasus_tebulosmta | | | | | | |
| [ ] | massiv_78_banff_und_bow_valley | | | | | | |
| [ ] | massiv_78_kanadische_rockies_mount_robson | | | | | | |
| [ ] | massiv_78_kanadische_rockies_mount_temple | | | | | | |
| [ ] | massiv_80_white_mountains_und_maine_katahdin | | | | | | |
| [ ] | massiv_84_romsdal_alps | | | | | | |
| [ ] | massiv_85_bariloche_mit_frey_tronador | | | | | | |
| [ ] | massiv_91_tafelberg_bei_kapstadt | | | | | | |
| [ ] | massiv_93_snowy_mountains | | | | | | |
| [ ] | massiv_96_ecuadorian_andes_illiniza_sur | | | | | | |
| [ ] | massiv_96_ecuadorian_andes_rucu_pichincha | | | | | | |
| [ ] | massiv_98_principal_cordillera_cerro_tupungato | | | | | | |
| [ ] | massiv_108_batura_muztagh | | | | | | |
| [ ] | massiv_113_southern_carpathians_moldoveanu | | | | | | |
| [ ] | massiv_226_zion_canyon | | | | | | |
| [ ] | massiv_71_pyrenaeen_mallos_de_riglos | | | | | | |
| [ ] | massiv_78_kanadische_rockies_mount_assiniboine | | | | | | |
| [ ] | massiv_78_kanadische_rockies_mount_edith_cavell | | | | | | |
| [ ] | massiv_85_bariloche_mit_frey_cerro_catedral | | | | | | |
| [ ] | massiv_94_garhwal_himalaya_panchachuli_ii | | | | | | |
- massiv_03_k2, Eternal Flame (Ewige Flamme), Südpfeiler: Pendel Pendel nicht eingesetzt, kein Platz auf rund 5600 m
- massiv_10_fitz_roy_cerro_torre, Padrijo (Westwand): Von Bürgermeister (Westwand) verlöre die schwerste Stelle, bleibt
- massiv_10_fitz_roy_cerro_torre, Condori-Korten (Variante der Beger-Jennings): hätte dieselben Felder wie eine andere Route, bleibt
- massiv_10_fitz_roy_cerro_torre, The Gambler (Ostwand): schwerste Stelle wäre (5, 8) statt (6, 8), bleibt
- massiv_10_fitz_roy_cerro_torre, Anker-Piola (Ostwand): Beger-Jennings (Ostwand) verlöre die schwerste Stelle, bleibt
- massiv_10_fitz_roy_cerro_torre, Eslovena (Ostwand): schwerste Stelle wäre (5, 3) statt (7, 3), bleibt
- massiv_10_fitz_roy_cerro_torre, So Long Charlie (Variante des Couloir Fowler): schwerste Stelle wäre (4, 5) statt (4, 6), bleibt
- massiv_10_fitz_roy_cerro_torre, Pilar del Quinto Sol (Ostwand): Travesía Cresta Sur (Guillaumet bis zur Scharte zur Mermoz) verlöre die schwerste Stelle, bleibt
- massiv_10_fitz_roy_cerro_torre, MacLeod-Muskett (Ostwand): schwerste Stelle wäre (1, 5) statt (7, 6), bleibt
- massiv_10_fitz_roy_cerro_torre, Anglo-Americana (Südsüdost-Sporn): schwerste Stelle wäre (7, 3) statt (8, 4), bleibt
- massiv_10_fitz_roy_cerro_torre, Al Abordaje! (Nordwestwand des Goretta-Pfeilers): schwerste Stelle wäre (8, 3) statt (8, 4), bleibt
- massiv_10_fitz_roy_cerro_torre, Potter-Davis (Kopfwand der Ostwand): Extreme Emotions (Ostwand) verlöre die schwerste Stelle, bleibt
- massiv_10_fitz_roy_cerro_torre, Escama del Dragón (Nordwand): schwerste Stelle wäre (8, 0) statt (8, 2), bleibt
- massiv_10_fitz_roy_cerro_torre, Southern Cross (Westwand und Südwestwand): Pendel Pendel nicht eingesetzt, kein Platz auf rund 2600 m
- massiv_10_fitz_roy_cerro_torre, Piola-Anker (Nordgrat): Pendel Pendel nicht eingesetzt, kein Platz auf rund 2395 m
- massiv_95_kangchenjunga, Dome Kang über den Sattel zum Jongsang (2012): liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_06_eiger_moench_jungfrau, Südwand von Biwak im Bietschtal (Zsigmondy, Purtscheller, Schulz): schwerste Stelle wäre (4, 1) statt (4, 2), bleibt
- massiv_05_mont_blanc, Normalweg von der Conscrits-Hütte über den Col des Dômes zum Hauptdom: schwerste Stelle wäre (0, 2) statt (1, 2), bleibt
- massiv_05_mont_blanc, Ostwand, Mer-de-Glace-Wand (Knubel-Riss): schwerste Stelle wäre (6, 2) statt (7, 2), bleibt
- massiv_05_mont_blanc, Südwand, Burgasser-Route: liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_05_mont_blanc, Voyage selon Gulliver (Südwand): schwerste Stelle wäre (7, 1) statt (8, 1), bleibt
- massiv_05_mont_blanc, Voie Petit (Ostwand): schwerste Stelle wäre (8, 1) statt (9, 1), bleibt
- massiv_05_mont_blanc, Nordwand, klassische Route Gonella-Berthod: schwerste Stelle wäre (0, 4) statt (4, 4), bleibt
- massiv_05_mont_blanc, Westnordwestwand (in der Quelle ohne Nordwand, nächste belegte Wand): schwerste Stelle wäre (2, 3) statt (3, 3), bleibt
- massiv_05_mont_blanc, Richard Cranium Memorial, Nordwestwand: schwerste Stelle wäre (4, 5) statt (5, 5), bleibt
- massiv_05_mont_blanc, Rébuffat-Terray, Nordwand: Pendel Pendel nicht eingesetzt, kein Platz auf rund 3200 m
- massiv_08_tre_cime, A quarant'anni dalla cima, Pilastro: liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_08_tre_cime, Au Milieu de Nulle Part: liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_08_tre_cime, ISO 2000 an der Nordwand der Cima Grande: liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_08_tre_cime, Leichtester Weg, Normalweg der Cima Nord: Via Finlandia, Ostwand der Cima Nord verlöre die schwerste Stelle, bleibt
- massiv_01_everest, Normalroute von Norden (Erstbesteigung 1953): von Khare über den Mera La und das Hochlager zum Zentralgipfel: neue Lage nicht eingebaut, die Linie läge bei [[19248, 43695], [19259, 43684]] über 100 m neben der alten, obwohl sich dort keine Lage ändert, bleibt
- massiv_01_everest, Nordgipfel (Mera North) über die Gletscherhänge im Norden, Franzosen 1973: Weg nur dem Namen nach belegt: neue Lage nicht eingebaut, die Linie läge bei [[19248, 43695], [19259, 43684]] über 100 m neben der alten, obwohl sich dort keine Lage ändert, bleibt
- massiv_03_k2, Eternal Flame (Ewige Flamme), Südpfeiler: Pendel Pendel nicht eingesetzt, kein Platz auf rund 5600 m
