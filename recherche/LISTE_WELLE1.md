# Liste der Recherche Welle 1

Erzeugt am 20.12.2026 aus `daten/karten.json`, `daten/routen.json` und `daten/massivliste.json`. Reihenfolge von oben nach unten. Ist ein Ziel fertig und hochgeladen, aus `[ ]` ein `[x]` machen. Die Zahl ist die Zahl der Einträge in `daten/routen.json`. Bei 0 die Routen nach der Tabelle unten selbst suchen. Stück 3.1 ist in zwei Blöcke geteilt, D1 bis einschließlich Aiguille d'Argentière, D2 ab Mont Maudit.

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
- **Dateinamen.** Der Dateiname ist die Kennung des Ziels, darin wird jedes der Zeichen `< > : " / \ | ? *` durch `_` ersetzt, weil Windows sie in Dateinamen nicht erlaubt. In der Datei selbst (Feld `ziel`) bleibt die Kennung unverändert. Die Pfade in den Listen sind schon so geschrieben.


## Stück 1.1 Khumbu mit Everest (17 Ziele, 79 Einträge)

- [x] Mount Everest (8849 m), 17, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST.json`
- [x] Makalu (8485 m), 11, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MAKALU.json`
- [x] Ama Dablam (6812 m), 8, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_AMA_DABLAM.json`
- [x] Lhotse (8516 m), 4, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_LHOTSE.json`
- [x] Lhotse Middle (8410 m), 4, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_LHOTSE_MIDDLE.json`
- [x] Lhotse Shar (8383 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_LHOTSE_SHAR.json`
- [x] Cholatse (6440 m), 6, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_CHOLATSE.json`
- [x] Nuptse (7861 m), 5, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_NUPTSE.json`
- [x] Pumori (7161 m), 5, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_PUMORI.json`
- [x] Chamlang (7319 m), 3, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_CHAMLANG.json`
- [x] Kangchungtse (7678 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_KANGCHUNGTSE.json`
- [x] Baruntse (7129 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_BARUNTSE.json`
- [x] Lingtren (6713 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_LINGTREN.json`
- [x] Taboche (6495 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_TABOCHE.json`
- [x] Mera Peak (6476 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MERA_PEAK.json`
- [x] Imja Tse (6165 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_IMJA_TSE.json`
- [x] Lobuche East (6119 m), 2, `recherche/massiv_01/OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_LOBUCHE_EAST.json`

## Stück 1.2 Rolwaling Himal, Cho Oyu (7 Ziele, 21 Einträge)

- [x] Cho Oyu (8188 m), 8, `recherche/massiv_02/OBJ_HIMALAYA_MAHALANGUR_HIMAL_CHO_OYU.json`
- [x] Gaurishankar (7134 m), 3, `recherche/massiv_190/OBJ_HIMALAYA_ROLWALING_HIMAL_GAURISHANKAR.json`
- [x] Kang Nachugo (6735 m), 3, `recherche/massiv_190/OBJ_HIMALAYA_ROLWALING_HIMAL_KANG_NACHUGO.json`
- [x] Chobutse (6686 m), 3, `recherche/massiv_190/OBJ_HIMALAYA_ROLWALING_HIMAL_CHOBUTSE.json`
- [x] Gyachung Kang (7952 m), 2, `recherche/massiv_02/OBJ_HIMALAYA_TIBET_HIMALAYA_GYACHUNG_KANG.json`
- [x] Melungtse (7181 m), 1, `recherche/massiv_190/OBJ_HIMALAYA_ROLWALING_HIMAL_MELUNGTSE.json`
- [x] Tseringma (6333 m), 1, `recherche/massiv_190/OBJ_HIMALAYA_ROLWALING_HIMAL_TSERINGMA.json`

## Stück 2.1 Baltoro mit K2, Broad Peak (13 Ziele, 48 Einträge)

- [x] Broad Peak (8051 m), 8, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_BROAD_PEAK.json`
- [x] Gasherbrum II (8035 m), 8, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GASHERBRUM_II.json`
- [x] Gasherbrum I (8080 m), 7, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GASHERBRUM_I.json`
- [x] Gasherbrum IV (7932 m), 7, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GASHERBRUM_IV.json`
- [x] Broad Peak Central (8011 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_CENTRAL_KARAKORAM_BROAD_PEAK_CENTRAL.json`
- [x] Chogolisa I (7668 m), 3, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_CHOGOLISA_I.json`
- [x] Gasherbrum III (7946 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GASHERBRUM_III.json`
- [x] Mitre Peak (6010 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_MITRE_PEAK.json`
- [x] Pioneer Peak (6501 m), 1, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_CENTRAL_KARAKORAM_PIONEER_PEAK.json`
- [x] Chogolisa II (7654 m), 2, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_CHOGOLISA_II.json`
- [x] Baltoro Kangri (7312 m), 2, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_BALTORO_KANGRI.json`
- [x] Gasherbrum V (7147 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GASHERBRUM_V.json`
- [x] Gasherbrum VI (6979 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GASHERBRUM_VI.json`

## Stück 2.2 Baltoro mit K2, K2 (10 Ziele, 53 Einträge)

- [ ] K2 (8611 m), 11, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_K2.json`
- [ ] Nameless Tower (6239 m), 10, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_NAMELESS_TOWER.json`
- [ ] Shipton Spire (5885 m), 10, `recherche/massiv_04/OBJ_KARAKORAM_TRANGO_GROUP_SHIPTON_SPIRE.json`
- [ ] Masherbrum (7821 m), 6, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_MASHERBRUM.json`
- [ ] Muztagh Tower (7276 m), 3, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_MUZTAGH_TOWER.json`
- [ ] Great Trango Tower (6286 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_GREAT_TRANGO_TOWER.json`
- [ ] Uli Biaho Tower (6109 m), 5, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_ULI_BIAHO_TOWER.json`
- [ ] Laila Peak (6096 m), 2, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_LAILA_PEAK.json`
- [ ] Skyang Kangri (7545 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_SKYANG_KANGRI.json`
- [ ] Skil Brum (7410 m), 2, `recherche/massiv_03/OBJ_KARAKORAM_BALTORO_MUZTAGH_SKIL_BRUM.json`

## Stück 3.1 Mont Blanc (62 Ziele, 292 Einträge)

- [ ] Grandes Jorasses (4208 m), 33, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES.json`
- [ ] Mont Blanc (4806 m), 28, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC.json`
- [ ] Aiguille Verte (4122 m), 19, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_VERTE.json`
- [ ] Grand Capucin (3838 m), 19, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_GRAND_CAPUCIN.json`
- [ ] Aiguille du Dru (3754 m), 18, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_DRU.json`
- [ ] Aiguille du Midi (3842 m), 17, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_MIDI.json`
- [ ] Grand Combin (4309 m), 8, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_GRAND_COMBIN.json`
- [ ] Aiguille du Plan (3673 m), 8, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_PLAN.json`
- [ ] Aiguille des Grands Charmoz (3445 m), 8, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DES_GRANDS_CHARMOZ.json`
- [ ] Grand Pilier d'Angle (4243 m), 5, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_GRAND_PILIER_D_ANGLE.json`
- [ ] Aiguille Noire de Peuterey (3773 m), 5, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_NOIRE_DE_PEUTEREY.json`
- [ ] Petites Jorasses (3649 m), 5, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_PETITES_JORASSES.json`
- [ ] Aiguille Blanche de Peuterey (4112 m), 4, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_BLANCHE_DE_PEUTEREY.json`
- [ ] Aiguille du Chardonnet (3824 m), 4, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_CHARDONNET.json`
- [ ] Aiguille de Blaitière (3522 m), 4, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_BLAITIERE.json`
- [ ] Aiguille du Fou (3501 m), 4, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_FOU.json`
- [ ] Dent du Géant (4013 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_DENT_DU_GEANT.json`
- [ ] Aiguille du Grépon (3502 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_GREPON.json`
- [ ] Aiguille du Moine (3412 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_MOINE.json`
- [ ] Aiguille de Roc (3409 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_ROC.json`
- [ ] Aiguille du Peigne (3192 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_PEIGNE.json`
- [ ] Rocher de la Tournette (4677 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_ROCHER_DE_LA_TOURNETTE.json`
- [ ] Pic Luigi Amedeo (4469 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_PIC_LUIGI_AMEDEO.json`
- [ ] Dent du Requin (3422 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_DENT_DU_REQUIN.json`
- [ ] Aiguille des Pélerins (3318 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DES_PELERINS.json`
- [ ] Aiguilles du Diable (4114 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLES_DU_DIABLE.json`
- [ ] Pointe Lachenal (3613 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_POINTE_LACHENAL.json`
- [ ] Mont Blanc du Tacul (4248 m), 16, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC_DU_TACUL.json`
- [ ] Les Droites (4000 m), 15, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_LES_DROITES.json`
- [ ] Les Courtes (3856 m), 6, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_LES_COURTES.json`
- [ ] Aiguille d'Argentière (3900 m), 4, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_D_ARGENTIERE.json`
- [ ] Mont Maudit (4465 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_MONT_MAUDIT.json`
- [ ] Aiguille de Tré-la-Tête (3920 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_TRE_LA_TETE.json`
- [ ] Aiguille de Triolet (3870 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_TRIOLET.json`
- [ ] Aiguille des Glaciers (3817 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DES_GLACIERS.json`
- [ ] Tour Ronde (3792 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_TOUR_RONDE.json`
- [ ] Aiguille du Tour (3544 m), 3, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_TOUR.json`
- [ ] Mont Brouillard (4069 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BROUILLARD.json`
- [ ] Aiguille de Bionnassay (4052 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_BIONNASSAY.json`
- [ ] Mont Dolent (3820 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_MONT_DOLENT.json`
- [ ] Mont Vélan (3765 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MONT_VELAN.json`
- [ ] Dômes de Miage (3673 m), 2, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_DOMES_DE_MIAGE.json`
- [ ] Mont Blanc de Courmayeur (4748 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC_DE_COURMAYEUR.json`
- [ ] Dôme du Goûter (4304 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_DOME_DU_GOUTER.json`
- [ ] Grande Rocheuse (4102 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_GRANDE_ROCHEUSE.json`
- [ ] Aiguille du Jardin (4035 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_JARDIN.json`
- [ ] Dôme de Rochefort (4015 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_DOME_DE_ROCHEFORT.json`
- [ ] Aiguille de Rochefort (4001 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_ROCHEFORT.json`
- [ ] Aiguille du Goûter (3863 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DU_GOUTER.json`
- [ ] Grand Flambeau (3559 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_GRAND_FLAMBEAU.json`
- [ ] Aiguille de l'M (2844 m), 1, `recherche/massiv_05/OBJ_ALPS_MONT_BLANC_MASSIF_AIGUILLE_DE_L_M.json`
- [ ] Grandes Jorasses, Pointe Whymper (4184 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Grandes Jorasses, Pointe Whymper.json`
- [ ] Combin de Valsorey (4184 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Combin de Valsorey.json`
- [ ] Combin de la Tsessette (4132 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Combin de la Tsessette.json`
- [ ] Grandes Jorasses, Pointe Croz (4110 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Grandes Jorasses, Pointe Croz.json`
- [ ] Aiguilles du Diable, Pointe Carmen (4109 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Aiguilles du Diable, Pointe Carmen.json`
- [ ] Aiguilles du Diable, Pointe Médiane (4097 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Aiguilles du Diable, Pointe Médiane.json`
- [ ] Aiguilles du Diable, Pointe Chaubert (4074 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Aiguilles du Diable, Pointe Chaubert.json`
- [ ] Grandes Jorasses, Pointe Marguerite (4065 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Grandes Jorasses, Pointe Marguerite.json`
- [ ] Aiguilles du Diable, Corne du Diable (4064 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Aiguilles du Diable, Corne du Diable.json`
- [ ] Grandes Jorasses, Pointe Elena (4045 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Grandes Jorasses, Pointe Elena.json`
- [ ] Punta Baretti (4013 m), 0, `recherche/massiv_05/NEU_Mont Blanc_Punta Baretti.json`

## Stück 3.3 Berner Alpen, Blüemlisalphorn (7 Ziele, 21 Einträge)

- [ ] Blüemlisalphorn (3660 m), 5, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_BLUEMLISALPHORN.json`
- [ ] Doldenhorn (3638 m), 4, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_DOLDENHORN.json`
- [ ] Altels (3630 m), 3, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_ALTELS.json`
- [ ] Rinderhorn (3449 m), 3, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_RINDERHORN.json`
- [ ] Balmhorn (3697 m), 2, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_BALMHORN.json`
- [ ] Wildhorn (3250 m), 2, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_WILDHORN.json`
- [ ] Wildstrubel (3244 m), 2, `recherche/massiv_06/OBJ_ALPS_BERNESE_ALPS_WILDSTRUBEL.json`

## Stück 3.4 Walliser Alpen, Matterhorn (44 Ziele, 145 Einträge)

- [ ] Matterhorn (4478 m), 26, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN.json`
- [ ] Weisshorn (4505 m), 7, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_WEISSHORN.json`
- [ ] Breithorn (4160 m), 6, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_BREITHORN.json`
- [ ] Castor (4225 m), 4, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_CASTOR.json`
- [ ] Pollux (4089 m), 4, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_POLLUX.json`
- [ ] Dent Blanche (4357 m), 10, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_DENT_BLANCHE.json`
- [ ] Dufourspitze (Monte Rosa) (4634 m), 5, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_DUFOURSPITZE_MONTE_ROSA.json`
- [ ] Liskamm (4532 m), 5, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_LISKAMM.json`
- [ ] Täschhorn (4491 m), 5, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_TASCHHORN.json`
- [ ] Dom (4546 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_DOM.json`
- [ ] Aiguille de la Tsa (3668 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_AIGUILLE_DE_LA_TSA.json`
- [ ] Dent d'Hérens (4173 m), 6, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_DENT_D_HERENS.json`
- [ ] La Ruinette (3875 m), 5, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_LA_RUINETTE.json`
- [ ] Besso (3667 m), 5, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_BESSO.json`
- [ ] Signalkuppe / Punta Gnifetti (4554 m), 4, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_SIGNALKUPPE_PUNTA_GNIFETTI.json`
- [ ] Mont Collon (3637 m), 4, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MONT_COLLON.json`
- [ ] Lenzspitze (4294 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_LENZSPITZE.json`
- [ ] Zinalrothorn (4221 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_ZINALROTHORN.json`
- [ ] Alphubel (4206 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_ALPHUBEL.json`
- [ ] Strahlhorn (4190 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_STRAHLHORN.json`
- [ ] Bishorn (4151 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_BISHORN.json`
- [ ] Ober Gabelhorn (4063 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_OBER_GABELHORN.json`
- [ ] Grand Cornier (3962 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_GRAND_CORNIER.json`
- [ ] Mont Blanc de Cheilon (3870 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MONT_BLANC_DE_CHEILON.json`
- [ ] Nordend (Monte Rosa) (4608 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_NORDEND_MONTE_ROSA.json`
- [ ] Nadelhorn (4327 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_NADELHORN.json`
- [ ] Rimpfischhorn (4199 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_RIMPFISCHHORN.json`
- [ ] Allalinhorn (4027 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_ALLALINHORN.json`
- [ ] Pigne d'Arolla (3787 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_PIGNE_D_AROLLA.json`
- [ ] L'Évêque (3738 m), 2, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_L_EVEQUE.json`
- [ ] Zumsteinspitze (Monte Rosa) (4563 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_ZUMSTEINSPITZE_MONTE_ROSA.json`
- [ ] Parrotspitze (4434 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_PARROTSPITZE.json`
- [ ] Ludwigshöhe (4341 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_LUDWIGSHOHE.json`
- [ ] Stecknadelhorn (4240 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_STECKNADELHORN.json`
- [ ] Hohberghorn (4218 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_HOHBERGHORN.json`
- [ ] Vincent Pyramid (4215 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_VINCENT_PYRAMID.json`
- [ ] Dürrenhorn / Dirruhorn (4035 m), 1, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_DURRENHORN_DIRRUHORN.json`
- [ ] Liskamm Westgipfel (4479 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Liskamm Westgipfel.json`
- [ ] Schwarzhorn (Corno Nero) (4321 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Schwarzhorn (Corno Nero).json`
- [ ] Breithorn Mittelgipfel (4154 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Breithorn Mittelgipfel.json`
- [ ] Östliches Breithorn (4138 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Östliches Breithorn.json`
- [ ] Breithorn, Gendarm (4106 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Breithorn, Gendarm.json`
- [ ] Breithorn, Roccia Nera (4075 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Breithorn, Roccia Nera.json`
- [ ] Punta Giordani (4046 m), 0, `recherche/massiv_07/NEU_Walliser Alpen_Punta Giordani.json`

## Stück 3.5 Walliser Alpen, Weissmies (3 Ziele, 11 Einträge)

- [ ] Weissmies (4013 m), 4, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_WEISSMIES.json`
- [ ] Fletschhorn (3985 m), 4, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_FLETSCHHORN.json`
- [ ] Lagginhorn (4010 m), 3, `recherche/massiv_07/OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_LAGGINHORN.json`

## Stück 4.1 Dolomiten, Marmolada (13 Ziele, 62 Einträge)

- [x] Marmolada (3343 m), 22, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_MARMOLADA.json`
- [x] Fünffingerspitze (2996 m), 3, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_FUENFFINGERSPITZE.json`
- [x] Grohmannspitze (3114 m), 7, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_GROHMANNSPITZE.json`
- [x] Vajolet Towers (2821 m), 6, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_VAJOLET_TOWERS.json`
- [x] Cimon della Pala (3184 m), 4, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_CIMON_DELLA_PALA.json`
- [x] Sass Maor (2812 m), 4, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_SASS_MAOR.json`
- [x] Sass Rigais (3025 m), 3, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_SASS_RIGAIS.json`
- [x] Langkofel (3181 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_LANGKOFEL.json`
- [x] Delagoturm (2790 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_DELAGOTURM.json`
- [x] Kesselkogel (3004 m), 3, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_KESSELKOGEL.json`
- [x] Cima della Vezzana (3192 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_CIMA_DELLA_VEZZANA.json`
- [x] Piz Boè (3152 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_PIZ_BOE.json`
- [x] Rosengartenspitze (2981 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_ROSENGARTENSPITZE.json`

## Stück 4.2 Dolomiten, Tre Cime di Lavaredo (11 Ziele, 84 Einträge)

- [ ] Tre Cime di Lavaredo (2999 m), 35, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_TRE_CIME_DI_LAVAREDO.json`
- [ ] Monte Civetta (3220 m), 13, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_MONTE_CIVETTA.json`
- [ ] Tofana di Rozes (3225 m), 9, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_TOFANA_DI_ROZES.json`
- [ ] Torre Trieste (2458 m), 9, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_TORRE_TRIESTE.json`
- [ ] Monte Pelmo (3168 m), 5, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_MONTE_PELMO.json`
- [ ] Tofana di Mezzo (3244 m), 4, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_TOFANA_DI_MEZZO.json`
- [ ] Cima Scotoni (2874 m), 3, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_CIMA_SCOTONI.json`
- [ ] Sorapiss (3205 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_SORAPISS.json`
- [ ] Monte Cristallo (3221 m), 1, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_MONTE_CRISTALLO.json`
- [ ] Antelao (3263 m), 2, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_ANTELAO.json`
- [ ] Cinque Torri (2361 m), 1, `recherche/massiv_08/OBJ_ALPS_DOLOMITES_CINQUE_TORRI.json`

## Stück 6.1 Chaltén mit Fitz Roy und Cerro Torre (17 Ziele, 122 Einträge)

- [ ] Fitz Roy (3405 m), 32, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_FITZ_ROY.json`
- [ ] Cerro Torre (3128 m), 19, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_CERRO_TORRE.json`
- [ ] Aguja Poincenot (3002 m), 17, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_POINCENOT.json`
- [ ] Aguja Standhardt (2730 m), 13, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_STANDHARDT.json`
- [ ] Torre Egger (2685 m), 9, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_TORRE_EGGER.json`
- [ ] Aguja Guillaumet (2574 m), 4, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_GUILLAUMET.json`
- [ ] Aguja Mermoz (2732 m), 3, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_MERMOZ.json`
- [ ] Aguja Desmochada (2650 m), 3, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_DESMOCHADA.json`
- [ ] Aguja Saint-Exupéry (2558 m), 3, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_SAINT_EXUPERY.json`
- [ ] Aguja Rafael Juárez (2450 m), 3, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_RAFAEL_JUAREZ.json`
- [ ] El Mocho (1951 m), 3, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_EL_MOCHO.json`
- [ ] Punta Herron (2750 m), 2, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_PUNTA_HERRON.json`
- [ ] Cerro Piergiorgio (2719 m), 2, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_CERRO_PIERGIORGIO.json`
- [ ] Aguja de la Silla (2938 m), 3, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_DE_LA_SILLA.json`
- [ ] Cerro Pollone (2579 m), 2, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_CERRO_POLLONE.json`
- [ ] Cerro Marconi Central (2401 m), 2, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_CERRO_MARCONI_CENTRAL.json`
- [ ] Aguja de l'S (2335 m), 2, `recherche/massiv_10/OBJ_PATAGONIA_CHALTEN_MASSIF_AGUJA_DE_L_S.json`

## Stück 7.1 Annapurna (8 Ziele, 29 Einträge)

- [x] Annapurna I (8091 m), 5, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_ANNAPURNA_I.json`
- [x] Annapurna III (7555 m), 8, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_ANNAPURNA_III.json`
- [x] Annapurna II (7937 m), 4, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_ANNAPURNA_II.json`
- [x] Machapuchare (6993 m), 2, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_MACHAPUCHARE.json`
- [x] Annapurna IV (7525 m), 4, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_ANNAPURNA_IV.json`
- [x] Gangapurna (7455 m), 2, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_GANGAPURNA.json`
- [x] Lamjung Himal (6983 m), 2, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_LAMJUNG_HIMAL.json`
- [ ] Hiunchuli (6441 m), 2, `recherche/massiv_11/OBJ_HIMALAYA_ANNAPURNA_HIMAL_HIUNCHULI.json`

## Stück 8.1 Dhaulagiri (7 Ziele, 22 Einträge)

- [ ] Dhaulagiri I (8167 m), 9, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_I.json`
- [ ] Dhaulagiri II (7751 m), 2, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_II.json`
- [ ] Dhaulagiri IV (7661 m), 3, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_IV.json`
- [ ] Dhaulagiri III (7715 m), 2, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_III.json`
- [ ] Dhaulagiri V (7618 m), 2, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_V.json`
- [ ] Dhaulagiri VI (7268 m), 2, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_VI.json`
- [ ] Gurja Himal (7193 m), 2, `recherche/massiv_12/OBJ_HIMALAYA_DHAULAGIRI_HIMAL_GURJA_HIMAL.json`

## Stück 9.1 Nanga Parbat (1 Ziele, 4 Einträge)

- [ ] Nanga Parbat (8126 m), 4, `recherche/massiv_13/OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT.json`

## Stück 10.1 Alaska Range, Denali (10 Ziele, 58 Einträge)

- [ ] Denali (6190 m), 12, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI.json`
- [ ] Mount Huntington (3731 m), 12, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_HUNTINGTON.json`
- [ ] Mount Foraker (5304 m), 8, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_FORAKER.json`
- [ ] Moose's Tooth (3150 m), 6, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOOSE_S_TOOTH.json`
- [ ] Mount Hunter (4442 m), 5, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_HUNTER.json`
- [ ] Mount Dickey (2909 m), 4, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_DICKEY.json`
- [ ] Mount Barrill (2320 m), 4, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_BARRILL.json`
- [ ] Denali North Peak (5934 m), 3, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI_NORTH_PEAK.json`
- [ ] Mount Silverthrone (4029 m), 2, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_SILVERTHRONE.json`
- [ ] Mount Crosson (3883 m), 2, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_CROSSON.json`

## Stück 11.1 Alaska Range, Mount Deborah (3 Ziele, 10 Einträge)

- [ ] Mount Deborah (3761 m), 4, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_DEBORAH.json`
- [ ] Mount Hayes (4216 m), 3, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_HAYES.json`
- [ ] Mount Moffit (3969 m), 3, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_MOFFIT.json`

## Stück 12.1 Alaska Range, Mount Russell (1 Ziele, 3 Einträge)

- [ ] Mount Russell (3557 m), 3, `recherche/massiv_14/OBJ_ALASKA_YUKON_ALASKA_RANGE_MOUNT_RUSSELL.json`

## Stück 13.1 Torres del Paine (7 Ziele, 25 Einträge)

- [ ] Torre Central del Paine (2460 m), 6, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_TORRE_CENTRAL_DEL_PAINE.json`
- [ ] Torre Sur del Paine (2500 m), 4, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_TORRE_SUR_DEL_PAINE.json`
- [ ] Paine Grande (2884 m), 3, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_PAINE_GRANDE.json`
- [ ] Torre Norte del Paine (2260 m), 5, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_TORRE_NORTE_DEL_PAINE.json`
- [ ] Cuerno Principal (2600 m), 3, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_CUERNO_PRINCIPAL.json`
- [ ] Cerro Fortaleza (2681 m), 2, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_CERRO_FORTALEZA.json`
- [ ] Cerro Almirante Nieto (2670 m), 2, `recherche/massiv_15/OBJ_PATAGONIA_TORRES_DEL_PAINE_CERRO_ALMIRANTE_NIETO.json`
