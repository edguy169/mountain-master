# Routen glätten, Karten außerhalb des Grundspiels (25.12.2026)

Mit `verfahren/routen_glatt.py`, dem Programm aus der Reihe des Grundspiels. Alle 145 Karten sind durch.

- Zacken gefunden: 1762, berichtigt: 1696.
- Haken berichtigt auf 124 Feldern, neue Pendel: 3 (Bugaboos Midnight Route, Zion Prodigal Sun, Tetons Direct South Buttress).
- 114 Karten geändert und hochgeladen, bei allen beide Prüfungen ja. Bei den übrigen 31 gab es im letzten Lauf nichts mehr zu ändern.
- Einige Karten liefen zweimal, weil das Programm zwischendurch verbessert wurde. Die Zahlen sind die des letzten Laufs, was der erste schon berichtigt hatte, fehlt darin.
- In 30 Fällen blieb die alte Linie. Die Gründe, die das Programm nennt, stehen unten.
- Karten ohne Treffer, Haken und Pendel wurden nicht angefasst.

## Nachsehen

- 88 Huascarán, Nordostgrat: Die Linie war 5.831 m lang und ist jetzt 3.690 m, an einer Stelle 211 m neben der alten. Alle anderen Linien liegen höchstens 150 m neben der alten.

Pendel ohne Platz in der Linie, nicht eingesetzt (9):

- massiv_94_garhwal_himalaya_meru_peak: Nordpfeiler, Moveable Feast (2016): Pendel nicht eingesetzt, kein Platz auf rund 6000 m
- massiv_78_kanadische_rockies_north_twin_peak: House-Prezelj, Nordwand (Variante zu Lowe-Jones): Pendel nicht eingesetzt, kein Platz auf rund 2320 m
- massiv_182_hispar_muztagh_kunyang_chhish: Südwand und Südgrat (Polen 1971, Erstbesteigung): Pendel nicht eingesetzt, kein Platz auf rund 7300 m
- massiv_168_panmah_muztagh: Südwestsporn, Westgrat und Westgipfel (Erstbesteigung 1977): Pendel nicht eingesetzt, kein Platz auf rund 7200 m
- massiv_168_panmah_muztagh: Südpfeiler und Gipfelwand (Huber, Stöcker, Wolf 2001): Pendel nicht eingesetzt, kein Platz auf rund 7180 m
- massiv_75_north_cascades_early_winters_spires: Südturm, Lower East Buttress zur Südostwand: Pendel nicht eingesetzt, kein Platz auf rund 2190 m
- massiv_81_ala_archa_kyrgyz_ala_too: Mitte der Nordwand (Bessubkin): Pendel nicht eingesetzt, kein Platz auf rund 4420 m
- massiv_71_pyrenaeen_mallos_de_riglos: Directa a la Visera: Pendel nicht eingesetzt, kein Platz auf rund 840 m
- massiv_85_bariloche_mit_frey_cerro_catedral: Torre Principal, Siniestro Total (Westwand): Pendel nicht eingesetzt, kein Platz auf rund 2292 m

Behaltene Linien mit Grund (17):

- massiv_56_neuseelaendische_alpen_aoraki_mount_cook: Bowie Face: schwerste Stelle wäre (6, 3) statt (7, 3), bleibt
- massiv_56_neuseelaendische_alpen_aoraki_mount_cook: East Ridge (Weg der Erstbesteigung): schwerste Stelle wäre (3, 3) statt (4, 3), bleibt
- massiv_94_garhwal_himalaya_meru_peak: Westgrat (indisch-französisch 1985): schwerste Stelle wäre (5, 5) statt (7, 5), bleibt
- massiv_88_cordillera_blanca_huascaran_sur: Weg der französischen Führer, Südwand und Südsüdostgrat: ANZAC Variante am dritten Pfeiler der Südwestwand verlöre die schwerste Stelle, bleibt
- massiv_88_cordillera_blanca_huascaran_sur: GMHM Route in der Südwand: ANZAC Variante am dritten Pfeiler der Südwestwand verlöre die schwerste Stelle, bleibt
- massiv_200_high_atlas_jebel_toubkal: Nordgrat über Tadat und Akioud: liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_163_cordillera_huayhuash: Südwestgrat zum Yerupajá Sur: schwerste Stelle wäre (4, 4) statt (4, 5), bleibt
- massiv_170_baffin_island_auyuittuq: Nordturm, Scott Route am Ostpfeiler: liefe im schweren Abschnitt über einen Weg, bleibt
- massiv_77_teton_range: Black Ice Couloir: schwerste Stelle wäre (5, 3) statt (5, 5), bleibt
- massiv_66_snowdonia: Clogwyn Du'r Arddu, Great-Bow Combination: Clogwyn Du'r Arddu, White Slab verlöre die schwerste Stelle, bleibt
- massiv_66_snowdonia: West Indian Face: hätte dieselben Felder wie eine andere Route, bleibt
- massiv_81_ala_archa_kyrgyz_ala_too: Linke Nordwand (Kustowski): schwerste Stelle wäre (6, 5) statt (6, 6), bleibt
- massiv_81_ala_archa_kyrgyz_ala_too: Erster Turm (Belobatschenko): Erster Turm (Gawrilow) verlöre die schwerste Stelle, bleibt
- massiv_164_bugaboos: Voodoo Chile: schwerste Stelle wäre (8, 1) statt (8, 2), bleibt
- massiv_131_squamish_sea_to_sky: Unfinished Symphony: schwerste Stelle wäre (5, 0) statt (8, 0), bleibt
- massiv_133_orkney: Crew–Haston Route (Südostkante): schwerste Stelle wäre (6, 0) statt (7, 0), bleibt
- massiv_85_bariloche_mit_frey_cerro_catedral: Campanile Esloveno, Nordostwand (Fonrouge-Bertoncelj): schwerste Stelle wäre (6, 0) statt (8, 0), bleibt

## Vier Klettergärten mit feinen Höhen neu gebaut

Die Landesdienste von England, Nordrhein-Westfalen und Polen gehen von hier weiter nicht. Dieselben Laserscans mit 1 m gibt es aber über Mapterhorn, dafür ist `programm/quellen/mapterhorn_1m.py` neu. Alle vier: beide Prüfungen ja, oben.

| Karte | Felder | Routen | was neu ist |
|---|---|---|---|
| 155 Nideggen in der Eifel | 316 | 8 | Felsen stehen dort, wo die Landkarte sie nennt, Aachener Wand dazu, Weg von Hirtzley zum Hinkelstein neu |
| 157 Peak District | 618 | 36 | Kanten 4 bis 18 m hoch statt 22 bis 34 m, Curbar Edge in sechs Stücken |
| 146 Cornwall | 789 | 24 | echte Klippen, Lage von Hotel Buttress und Longships Wall geschätzt |
| 153 Krakauer Jura | 307 | 12 | echte Felsen, Ringi kursowe und Nieznana rysa am Ostpfeiler (geschätzt) |

Was geschätzt ist, steht je Karte in `offen.md`. Lizenzen: England Open Government Licence v3.0, Geobasis NRW, GUGiK, Kacheln © Mapterhorn, alle mit Nennung.

## Alle Karten

| Karte | Zacken vorher | berichtigt | Felder mit berichtigten Haken | Pendel neu | alte Linie behalten | prüfen, widerspruch |
|---|---|---|---|---|---|---|
| massiv_56_neuseelaendische_alpen_aoraki_mount_cook | 4 | 0 | 0 | 0 | 2 | nichts geändert |
| massiv_94_garhwal_himalaya_meru_peak | 131 | 113 | 0 | 0 | 5 | ja, ja |
| massiv_88_cordillera_blanca_huascaran_sur | 46 | 42 | 6 | 0 | 2 | ja, ja |
| massiv_74_kaukasus_ushba | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_49_hida_gebirge_norden | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_99_central_tien_shan | 79 | 79 | 0 | 0 | 0 | ja, ja |
| massiv_183_waddington_range | 53 | 53 | 0 | 0 | 0 | ja, ja |
| massiv_78_kanadische_rockies_north_twin_peak | 23 | 23 | 0 | 0 | 0 | ja, ja |
| massiv_179_high_hindu_kush_noshaq | 40 | 40 | 0 | 0 | 0 | ja, ja |
| massiv_49_hida_gebirge_hotaka_dake | 8 | 8 | 0 | 0 | 0 | ja, ja |
| massiv_182_hispar_muztagh_kunyang_chhish | 24 | 24 | 0 | 0 | 0 | ja, ja |
| massiv_193_western_kokshaal_too | 42 | 42 | 0 | 0 | 0 | ja, ja |
| massiv_197_academy_of_sciences_range | 57 | 57 | 0 | 0 | 0 | ja, ja |
| massiv_94_nanda_devi_und_kumaon | 33 | 33 | 0 | 0 | 0 | ja, ja |
| massiv_106_qionglai_mountains | 29 | 29 | 0 | 0 | 0 | ja, ja |
| massiv_168_panmah_muztagh | 37 | 37 | 0 | 0 | 0 | ja, ja |
| massiv_31_urner_alpen_wendenstoecke | 44 | 44 | 0 | 0 | 0 | ja, ja |
| massiv_97_cordillera_real_huayna_potosi | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_103_central_washington_cascades_mount_stuart | 12 | 12 | 0 | 0 | 0 | ja, ja |
| massiv_171_kilimanjaro | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_200_high_atlas_jebel_toubkal | 5 | 0 | 0 | 0 | 1 | nichts geändert |
| massiv_98_principal_cordillera_aconcagua | 22 | 22 | 0 | 0 | 0 | ja, ja |
| massiv_100_southern_washington_cascades_mount_adams | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_163_cordillera_huayhuash | 38 | 37 | 0 | 0 | 1 | ja, ja |
| massiv_169_sentinel_range | 18 | 18 | 0 | 0 | 0 | ja, ja |
| massiv_170_baffin_island_auyuittuq | 34 | 33 | 0 | 0 | 1 | ja, ja |
| massiv_196_suedgroenland_tasermiut | 39 | 29 | 0 | 0 | 4 | ja, ja |
| massiv_199_fenriskjeften | 12 | 12 | 76 | 0 | 0 | ja, ja |
| massiv_207_shakhdara_range | 36 | 36 | 0 | 0 | 0 | ja, ja |
| massiv_20_allgaeuer_und_lechtaler_alpen | 20 | 20 | 0 | 0 | 0 | ja, ja |
| massiv_51_tanigawa_gebirge | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_57_arthurs_pass | 12 | 12 | 0 | 0 | 0 | ja, ja |
| massiv_63_black_cuillin | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_70_steiner_alpen | 12 | 12 | 0 | 0 | 0 | ja, ja |
| massiv_75_north_cascades_early_winters_spires | 25 | 25 | 0 | 0 | 0 | ja, ja |
| massiv_77_teton_range | 52 | 48 | 0 | 1 | 1 | ja, ja |
| massiv_87_cajon_del_maipo | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_97_cordillera_real_illampu | 14 | 14 | 0 | 0 | 0 | ja, ja |
| massiv_103_central_washington_cascades_mount_index | 18 | 18 | 0 | 0 | 0 | ja, ja |
| massiv_175_selkirk_mountains | 7 | 7 | 0 | 0 | 0 | ja, ja |
| massiv_215_trans_alay_range | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_219_ellesmere_island_barbeau_peak | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_23_hohe_tauern_hochalmspitze | 5 | 5 | 0 | 0 | 0 | ja, ja |
| massiv_36_cottische_alpen | 19 | 19 | 0 | 0 | 0 | ja, ja |
| massiv_55_uebrige_berge_in_japan_daisen | 8 | 8 | 0 | 0 | 0 | ja, ja |
| massiv_66_snowdonia | 4 | 1 | 0 | 0 | 2 | ja, ja |
| massiv_71_pyrenaeen_pic_du_midi_d_ossau | 22 | 22 | 0 | 0 | 0 | ja, ja |
| massiv_75_north_cascades_mount_baker | 18 | 18 | 0 | 0 | 0 | ja, ja |
| massiv_81_ala_archa_kyrgyz_ala_too | 45 | 43 | 29 | 0 | 2 | ja, ja |
| massiv_83_jotunheimen | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_90_drakensberg_giant_s_castle | 7 | 7 | 0 | 0 | 0 | ja, ja |
| massiv_98_principal_cordillera_cerro_juncal | 6 | 6 | 0 | 0 | 0 | ja, ja |
| massiv_98_principal_cordillera_cerro_mercedario | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_100_southern_washington_cascades_mount_rainier | 5 | 5 | 0 | 0 | 0 | ja, ja |
| massiv_102_colombian_andes_ritacuba_blanco | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_117_kebnekaise_massif | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_118_nordland_mountains | 5 | 0 | 0 | 0 | 3 | nichts geändert |
| massiv_164_bugaboos | 45 | 44 | 0 | 1 | 1 | ja, ja |
| massiv_166_saint_elias_mountains_mount_lucania | 13 | 13 | 0 | 0 | 0 | ja, ja |
| massiv_172_cordillera_darwin_monte_sarmiento | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_180_central_hindu_kush_koh_i_marchech | 14 | 14 | 0 | 0 | 0 | ja, ja |
| massiv_181_central_volcanic_zone_llullaillaco | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_181_central_volcanic_zone_monte_pissis | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_181_central_volcanic_zone_ojos_del_salado | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_187_southern_patagonian_icefield_cerro_murallon | 20 | 20 | 0 | 0 | 0 | ja, ja |
| massiv_188_wind_river_range_wolfs_head | 24 | 24 | 0 | 0 | 0 | ja, ja |
| massiv_191_rwenzori | 8 | 8 | 0 | 0 | 0 | ja, ja |
| massiv_195_bhutan_himalaya_jomolhari | 12 | 12 | 0 | 0 | 0 | ja, ja |
| massiv_201_kongur_tagh | 13 | 13 | 0 | 0 | 0 | ja, ja |
| massiv_217_yazgulem_range | 8 | 8 | 0 | 0 | 0 | ja, ja |
| massiv_55_uebrige_berge_in_japan_rishiri | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_69_julische_alpen | 15 | 15 | 0 | 0 | 0 | ja, ja |
| massiv_71_pyrenaeen_aneto | 6 | 6 | 0 | 0 | 0 | ja, ja |
| massiv_74_kaukasus_mount_bazarduezue | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_82_transili_alatau | 7 | 7 | 0 | 0 | 0 | ja, ja |
| massiv_88_cordillera_blanca_ranrapalca | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_89_mount_kenya | 21 | 21 | 0 | 0 | 0 | ja, ja |
| massiv_90_drakensberg_mont_aux_sources | 17 | 17 | 0 | 0 | 0 | ja, ja |
| massiv_102_colombian_andes_nevado_del_huila | 3 | 3 | 0 | 0 | 0 | ja, ja |
| massiv_102_colombian_andes_nevado_del_ruiz | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_102_colombian_andes_pico_simon_bolivar | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_109_himachal_himalaya_indrasan | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_113_southern_carpathians_costila | 1 | 1 | 1 | 0 | 0 | ja, ja |
| massiv_114_lyngen_alps | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_116_apennin | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_119_sierra_nevada | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_120_korsika | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_125_krimgebirge | 6 | 6 | 12 | 0 | 0 | ja, ja |
| massiv_131_squamish_sea_to_sky | 6 | 4 | 0 | 0 | 1 | ja, ja |
| massiv_133_orkney | 4 | 3 | 0 | 0 | 1 | ja, ja |
| massiv_135_verdon_gorge | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_145_calanques | 11 | 11 | 0 | 0 | 0 | ja, ja |
| massiv_147_battert | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_165_pamir_alai | 13 | 13 | 0 | 0 | 0 | ja, ja |
| massiv_166_saint_elias_mountains_mount_blackburn | 3 | 3 | 0 | 0 | 0 | ja, ja |
| massiv_166_saint_elias_mountains_mount_fairweather | 9 | 9 | 0 | 0 | 0 | ja, ja |
| massiv_166_saint_elias_mountains_mount_logan | 16 | 16 | 0 | 0 | 0 | ja, ja |
| massiv_177_lord_howe_island | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_180_central_hindu_kush_koh_e_bandaka | 7 | 7 | 0 | 0 | 0 | ja, ja |
| massiv_180_central_hindu_kush_mir_samir | 14 | 14 | 0 | 0 | 0 | ja, ja |
| massiv_185_central_mexican_volcanoes_la_malinche | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_185_central_mexican_volcanoes_nevado_de_toluca | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_192_ganesh_und_sringi | 49 | 49 | 0 | 0 | 0 | ja, ja |
| massiv_194_baffin_island_walker_citadel | 4 | 4 | 0 | 0 | 0 | ja, ja |
| massiv_195_bhutan_himalaya_gangkhar_puensum | 12 | 12 | 0 | 0 | 0 | ja, ja |
| massiv_198_cordillera_occidental | 3 | 3 | 0 | 0 | 0 | ja, ja |
| massiv_200_high_atlas_m_goun | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_202_northern_patagonian_icefield_monte_san_lorenzo | 9 | 9 | 0 | 0 | 0 | ja, ja |
| massiv_208_california_cascades | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_220_gangdise_kailash_range | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_224_sawatch_range | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_227_colima_volcanic_complex | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_228_costa_rica | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_237_nalakankar_himal | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_238_namcha_barwa_himal | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_246_royal_society_range | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_247_schweizerland | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_40_raetikon | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_45_totes_gebirge | 8 | 8 | 0 | 0 | 0 | ja, ja |
| massiv_55_uebrige_berge_in_japan_myogi | 3 | 3 | 0 | 0 | 0 | ja, ja |
| massiv_56_fiordland | 17 | 17 | 0 | 0 | 0 | ja, ja |
| massiv_58_vulkane_der_nordinsel_ruapehu | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_58_vulkane_der_nordinsel_taranaki | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_68_hohe_tatra | 9 | 5 | 0 | 0 | 2 | ja, ja |
| massiv_74_kaukasus_mount_elbrus | 7 | 7 | 0 | 0 | 0 | ja, ja |
| massiv_74_kaukasus_tebulosmta | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_78_banff_und_bow_valley | 5 | 5 | 0 | 0 | 0 | ja, ja |
| massiv_78_kanadische_rockies_mount_robson | 6 | 6 | 0 | 0 | 0 | ja, ja |
| massiv_78_kanadische_rockies_mount_temple | 14 | 14 | 0 | 0 | 0 | ja, ja |
| massiv_80_white_mountains_und_maine_katahdin | 4 | 4 | 0 | 0 | 0 | ja, ja |
| massiv_84_romsdal_alps | 8 | 8 | 0 | 0 | 0 | ja, ja |
| massiv_85_bariloche_mit_frey_tronador | 2 | 2 | 0 | 0 | 0 | ja, ja |
| massiv_91_tafelberg_bei_kapstadt | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_93_snowy_mountains | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_96_ecuadorian_andes_illiniza_sur | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_96_ecuadorian_andes_rucu_pichincha | 1 | 1 | 0 | 0 | 0 | ja, ja |
| massiv_98_principal_cordillera_cerro_tupungato | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_108_batura_muztagh | 10 | 10 | 0 | 0 | 0 | ja, ja |
| massiv_113_southern_carpathians_moldoveanu | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_226_zion_canyon | 6 | 6 | 0 | 1 | 0 | ja, ja |
| massiv_71_pyrenaeen_mallos_de_riglos | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_78_kanadische_rockies_mount_assiniboine | 0 | 0 | 0 | 0 | 0 | nichts geändert |
| massiv_78_kanadische_rockies_mount_edith_cavell | 3 | 3 | 0 | 0 | 0 | ja, ja |
| massiv_85_bariloche_mit_frey_cerro_catedral | 4 | 3 | 0 | 0 | 1 | ja, ja |
| massiv_94_garhwal_himalaya_panchachuli_ii | 0 | 0 | 0 | 0 | 0 | nichts geändert |
