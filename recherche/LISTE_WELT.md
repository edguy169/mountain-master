# Liste der Recherche für den Rest der Welt

Erzeugt am 21.12.2026 aus `daten/karten.json`, `daten/routen.json` und `daten/massivliste.json`. Das sind alle Stücke außerhalb von Welle 1 (`recherche/LISTE_WELLE1.md`) und dem Rest des Grundspiels (`recherche/LISTE_GRUNDSPIEL.md`): 273 Stücke, 578 Ziele, 1633 Einträge. Die Abenteuer stehen in Block L (P331), nicht hier.

Die Phasen folgen den Wellen der Kartenliste: Phase 1 ist Welle 2, Phase 2 ist Welle 3, Phase 3 ist Welle 4. Innerhalb einer Phase sind die Blöcke nach Gegend geordnet und so geschnitten, dass jeder etwa gleich viel Arbeit macht, höchstens 40 Ziele. Ein Klettergarten zählt dabei wie zehn Routen je Fels, ein Ziel ohne Einträge wie fünf. Jeder Block ist ein Chat, höchstens drei gleichzeitig, nur was freigegeben ist.

Es gelten derselbe Auftrag und dieselben Regeln wie für Welle 1 (`recherche/AUFTRAG_WELLE1.md`, `recherche/FORMAT_RECHERCHE.md` mit allen Ergänzungen am Ende). Die Zahl hinter dem Namen ist die Zahl der Einträge in `daten/routen.json`.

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

## Übersicht

| Block | Phase | Stücke | Ziele | Einträge |
|---|---|---|---|---|
| M1 Europa | 1 | 31.1, 3.6, 36.1, 35.1, 17.1, 19.1, 22.1, 37.1 | 20 | 54 |
| M2 Klettergärten weltweit | 1 | 38.1 | 8 | 18 |
| M3 Afrika und Nahost | 2 | 101.1, 103.1, 164.1, 102.1, 99.1, 100.1, 98.1, 162.1, 97.1 | 13 | 51 |
| M4 Asien 1 | 2 | 107.1, 106.1, 105.1, 139.1, 140.1 | 24 | 93 |
| M5 Asien 2 | 2 | 145.1, 144.1, 134.1, 138.1, 124.1, 87.1, 88.1 | 29 | 63 |
| M6 Asien 3 | 2 | 135.1, 136.1 | 13 | 22 |
| M7 Europa 1 | 2 | 153.1, 66.1, 64.1, 69.1, 60.1, 59.1, 56.1, 57.1 | 18 | 140 |
| M8 Europa 2 | 2 | 58.1, 167.1, 68.1, 67.1, 154.1, 65.1, 169.1, 89.1, 90.1, 150.1, 63.1, 62.1 | 23 | 81 |
| M9 Europa 3 | 2 | 61.1, 151.1, 152.1, 141.1, 148.1, 158.1, 146.1, 147.1, 157.1 | 18 | 43 |
| M10 Japan | 2 | 44.1, 45.1, 43.1, 47.1, 40.1, 41.1, 42.1, 46.1 | 18 | 22 |
| M11 Kaukasus | 2 | 74.1, 73.1, 72.1, 70.1, 71.1 | 11 | 50 |
| M12 Klettergärten weltweit 1 | 2 | 171.1, 173.1, 196.1, 194.1, 189.1, 180.1, 191.1, 179.1, 182.1, 184.1 | 16 | 8 |
| M13 Klettergärten weltweit 2 | 2 | 181.1, 193.1, 190.1, 168.1, 192.1, 178.1, 188.1, 175.1, 186.1, 195.1, 177.1, 176.1, 43.2, 163.1, 170.1 | 17 | 19 |
| M14 Nordamerika und Arktis 1 | 2 | 143.1, 142.1, 126.1, 125.1, 132.1, 133.1, 75.1, 76.1, 165.1, 172.1, 173.2, 78.1, 80.1, 81.1 | 25 | 123 |
| M15 Nordamerika und Arktis 2 | 2 | 82.1, 83.1, 84.1, 79.1, 174.1, 161.1, 185.1, 85.1, 86.1 | 18 | 68 |
| M16 Ozeanien | 2 | 156.1, 160.1, 159.1, 149.1, 104.1, 155.1, 50.1, 52.1, 49.1, 48.1, 51.1, 53.1, 55.1, 54.1 | 26 | 53 |
| M17 Südamerika 1 | 2 | 96.1, 95.1, 114.1, 113.1, 109.1, 110.1, 115.1, 111.1, 116.1, 112.1, 128.1, 129.1, 130.1 | 30 | 91 |
| M18 Südamerika 2 | 2 | 131.1, 91.1, 92.1, 94.1, 121.1, 123.1, 93.1, 120.1, 122.1, 117.1, 118.1, 119.1 | 22 | 45 |
| M19 Afrika und Nahost | 3 | 248.1, 249.1, 290.1, 299.1, 295.1, 296.1, 227.1, 303.1, 237.1, 289.1, 210.1, 257.1, 281.1, 282.1 | 22 | 59 |
| M20 Antarktis | 3 | 284.1, 208.1, 269.1, 247.1, 300.1, 293.1, 301.1, 274.1, 294.1, 275.1, 298.1 | 21 | 34 |
| M21 Asien 1 | 3 | 221.1, 222.1, 199.1, 262.1, 261.1, 291.1, 272.1, 2.5, 2.3, 2.4 | 28 | 78 |
| M22 Asien 2 | 3 | 207.1, 134.2 | 10 | 36 |
| M23 Asien 3 | 3 | 219.1, 220.1, 259.1, 251.1, 268.1, 250.1, 245.1, 266.1 | 32 | 63 |
| M24 Asien 4 und Europa | 3 | 239.1, 243.1, 242.1, 288.1, 238.1, 292.1, 255.1, 254.1, 297.1, 263.1, 285.1, 264.1, 258.1, 265.1 | 27 | 59 |
| M25 Nordamerika und Arktis 1 | 3 | 267.1, 201.1, 202.1, 206.1, 200.1, 205.1, 204.1, 203.1, 260.1, 273.1, 226.1, 218.1, 278.1, 235.1, 236.1, 198.1 | 30 | 104 |
| M26 Nordamerika und Arktis 2 und Ozeanien | 3 | 215.1, 229.1, 228.1, 230.1, 231.1, 279.1, 256.1, 276.1, 283.1, 280.1, 270.1, 271.1, 209.1, 240.1, 241.1, 244.1, 302.1, 304.1, 277.1, 286.1, 287.1, 216.1, 217.1 | 34 | 74 |
| M27 Südamerika | 3 | 234.1, 232.1, 233.1, 252.1, 253.1, 197.1, 213.1, 212.1, 211.1, 225.1, 223.1, 224.1, 246.1, 214.1 | 25 | 82 |

## Block M1 Europa (Phase 1: 8 Stücke, 20 Ziele, 54 Einträge)

### Stück 31.1 Cottische Alpen (2 Ziele, 0 Einträge)

- [x] Monviso (3841 m), 0, `recherche/massiv_36/NEU_Cottische Alpen_Monviso.json`
- [x] Rocca Provenzale (2402 m), 0, `recherche/massiv_36/NEU_Cottische Alpen_Rocca Provenzale.json`

### Stück 3.6 Urner Alpen, Wendenstöcke (5 Ziele, 27 Einträge)

- [x] Dammastock (3630 m), 0, `recherche/massiv_31/NEU_Urner Alpen_Dammastock.json`
- [x] Galenstock (3586 m), 0, `recherche/massiv_31/NEU_Urner Alpen_Galenstock.json`
- [x] Titlis (3238 m), 0, `recherche/massiv_31/NEU_Urner Alpen_Titlis.json`
- [x] Salbitschijen (2981 m), 0, `recherche/massiv_31/NEU_Urner Alpen_Salbitschijen.json`
- [x] Wendenstöcke (3042 m), 27, `recherche/massiv_31/OBJ_ALPS_URI_ALPS_WENDENSTOCKE.json`

### Stück 36.1 Silvretta (1 Ziele, 2 Einträge)

- [x] Piz Buin (3312 m), 2, `recherche/massiv_41/OBJ_ALPS_SILVRETTA_PIZ_BUIN.json`

### Stück 35.1 Rätikon (2 Ziele, 11 Einträge)

- [x] Kirchlispitzen (2551 m), 6, `recherche/massiv_40/OBJ_ALPS_RATIKON_KIRCHLISPITZEN.json`
- [x] Drusenfluh (2827 m), 5, `recherche/massiv_40/OBJ_ALPS_RATIKON_DRUSENFLUH.json`

### Stück 17.1 Allgäuer und Lechtaler Alpen (6 Ziele, 3 Einträge)

- [x] Großer Krottenkopf (2656 m), 0, `recherche/massiv_20/NEU_Allgäuer Alpen_Großer Krottenkopf.json`
- [x] Mädelegabel (2645 m), 0, `recherche/massiv_20/NEU_Allgäuer Alpen_Mädelegabel.json`
- [x] Trettachspitze (2595 m), 0, `recherche/massiv_20/NEU_Allgäuer Alpen_Trettachspitze.json`
- [x] Hochvogel (2592 m), 0, `recherche/massiv_20/NEU_Allgäuer Alpen_Hochvogel.json`
- [x] Höfats (2259 m), 0, `recherche/massiv_20/NEU_Allgäuer Alpen_Höfats.json`
- [x] Parseierspitze (3036 m), 3, `recherche/massiv_42/OBJ_ALPS_LECHTAL_ALPS_PARSEIERSPITZE.json`

### Stück 19.1 Hohe Tauern, Hochalmspitze (1 Ziele, 2 Einträge)

- [x] Hochalmspitze (3360 m), 2, `recherche/massiv_23/OBJ_ALPS_HOHE_TAUERN_HOCHALMSPITZE.json`

### Stück 22.1 Hochschwab (1 Ziele, 0 Einträge)

- [x] Hochschwab (2277 m), 0, `recherche/massiv_26/NEU_Gesäuse und Hochschwab_Hochschwab.json`

### Stück 37.1 Totes Gebirge (2 Ziele, 9 Einträge)

- [ ] Schermberg (2396 m), 3, `recherche/massiv_45/OBJ_ALPS_TOTES_GEBIRGE_SCHERMBERG.json`
- [ ] Großer Priel (2515 m), 6, `recherche/massiv_45/OBJ_ALPS_TOTES_GEBIRGE_GROSSER_PRIEL.json`

## Block M2 Klettergärten weltweit (Phase 1: 1 Stücke, 8 Ziele, 18 Einträge)

### Stück 38.1 Sächsische Schweiz (8 Ziele, 18 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Höllenhund, 0, `recherche/massiv_47/NEU_Sächsische Schweiz_Höllenhund.json`
- [ ] Lokomotive, 0, `recherche/massiv_47/NEU_Sächsische Schweiz_Lokomotive.json`
- [ ] Rauschenstein, 0, `recherche/massiv_47/NEU_Sächsische Schweiz_Rauschenstein.json`
- [ ] Barbarine, 0, `recherche/massiv_47/NEU_Sächsische Schweiz_Barbarine.json`
- [ ] Bloßstock, 0, `recherche/massiv_47/NEU_Sächsische Schweiz_Bloßstock.json`
- [ ] Schrammsteine, 0, `recherche/massiv_47/NEU_Sächsische Schweiz_Schrammsteine.json`
- [ ] Falkenstein (381 m), 12, `recherche/massiv_47/OBJ_EUROPE_OUTSIDE_ALPS_SAXON_SWITZERLAND_FALKENSTEIN.json`
- [ ] Teufelsturm, 6, `recherche/massiv_47/OBJ_EUROPE_OUTSIDE_ALPS_SAXON_SWITZERLAND_TEUFELSTURM.json`

## Block M3 Afrika und Nahost (Phase 2: 9 Stücke, 13 Ziele, 51 Einträge)

### Stück 101.1 Tafelberg bei Kapstadt (1 Ziele, 3 Einträge)

- [x] Table Mountain (1085 m), 3, `recherche/massiv_91/OBJ_SOUTHERN_AFRICA_CAPE_PENINSULA_TABLE_MOUNTAIN.json`

### Stück 103.1 Cederberg, Tafelberg (1 Ziele, 0 Einträge)

- [x] Tafelberg (1969 m), 0, `recherche/massiv_92/NEU_Cederberg_Tafelberg.json`

### Stück 164.1 Damaraland / Spitzkoppe (1 Ziele, 10 Einträge)

- [x] Great Spitzkoppe (1728 m), 10, `recherche/massiv_130/OBJ_SOUTHERN_AFRICA_DAMARALAND_GREAT_SPITZKOPPE.json`

### Stück 102.1 Cederberg, Sneeuberg (1 Ziele, 0 Einträge)

- [x] Sneeuberg (2027 m), 0, `recherche/massiv_92/NEU_Cederberg_Sneeuberg.json`

### Stück 99.1 Drakensberg, Giant's Castle (2 Ziele, 3 Einträge)

- [x] Giant's Castle (3315 m), 1, `recherche/massiv_90/OBJ_AFRICA_SOUTHERN_AFRICA_GIANT_S_CASTLE.json`
- [x] Thabana Ntlenyana (3482 m), 2, `recherche/massiv_90/OBJ_SOUTHERN_AFRICA_DRAKENSBERG_THABANA_NTLENYANA.json`

### Stück 100.1 Drakensberg, Champagne Castle (1 Ziele, 2 Einträge)

- [x] Champagne Castle (3377 m), 2, `recherche/massiv_90/OBJ_AFRICA_SOUTHERN_AFRICA_CHAMPAGNE_CASTLE.json`

### Stück 98.1 Drakensberg, Mont-aux-Sources (1 Ziele, 2 Einträge)

- [x] Mont-aux-Sources (3282 m), 2, `recherche/massiv_90/OBJ_AFRICA_SOUTHERN_AFRICA_MONT_AUX_SOURCES.json`

### Stück 162.1 Wadi Rum (1 Ziele, 14 Einträge)

- [ ] Jebel Rum (1754 m), 14, `recherche/massiv_128/OBJ_MIDDLE_EAST_WADI_RUM_JEBEL_RUM.json`

### Stück 97.1 Mount Kenya (4 Ziele, 17 Einträge)

- [x] Batian (5199 m), 10, `recherche/massiv_89/OBJ_EAST_AFRICA_MOUNT_KENYA_MASSIF_BATIAN.json`
- [x] Nelion (5188 m), 2, `recherche/massiv_89/OBJ_EAST_AFRICA_MOUNT_KENYA_MASSIF_NELION.json`
- [x] Point Lenana (4985 m), 3, `recherche/massiv_89/OBJ_AFRICA_EAST_AFRICA_POINT_LENANA.json`
- [x] Point John (4883 m), 2, `recherche/massiv_89/OBJ_AFRICA_EAST_AFRICA_POINT_JOHN.json`

## Block M4 Asien 1 (Phase 2: 5 Stücke, 24 Ziele, 93 Einträge)

### Stück 107.1 Garhwal Himalaya, Panchachuli II (1 Ziele, 1 Einträge)

- [x] Panchachuli II (6904 m), 1, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_PANCHACHULI_II.json`

### Stück 106.1 Nanda Devi und Kumaon (8 Ziele, 28 Einträge)

- [x] Nanda Devi (7816 m), 4, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_NANDA_DEVI.json`
- [x] Changabang (6864 m), 8, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_CHANGABANG.json`
- [x] Kalanka (6931 m), 4, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_KALANKA.json`
- [x] Trisul I (7120 m), 2, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_TRISUL_I.json`
- [x] Dunagiri (7066 m), 3, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_DUNAGIRI.json`
- [x] Maiktoli (6803 m), 3, `recherche/massiv_121/OBJ_HIMALAYA_KUMAON_HIMALAYA_MAIKTOLI.json`
- [x] Nanda Kot (6861 m), 2, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_NANDA_KOT.json`
- [x] Devistan I (6678 m), 2, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_DEVISTAN_I.json`

### Stück 105.1 Garhwal Himalaya, Meru Peak (12 Ziele, 57 Einträge)

- [x] Meru Peak (6660 m), 9, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_MERU_PEAK.json`
- [x] Shivling (6543 m), 7, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_SHIVLING.json`
- [x] Bhagirathi III (6454 m), 6, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_BHAGIRATHI_III.json`
- [ ] Thalay Sagar (6904 m), 9, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_THALAY_SAGAR.json`
- [ ] Bhagirathi II (6512 m), 5, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_BHAGIRATHI_II.json`
- [ ] Kamet (7756 m), 4, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_KAMET.json`
- [ ] Bhagirathi I (6856 m), 3, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_BHAGIRATHI_I.json`
- [ ] Nilkantha (6596 m), 4, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_NILKANTHA.json`
- [ ] Mana Peak (7272 m), 3, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_MANA_PEAK.json`
- [ ] Chaukhamba I (7138 m), 3, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_CHAUKHAMBA_I.json`
- [ ] Abi Gamin (7355 m), 2, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_ABI_GAMIN.json`
- [ ] Kedar Dome (6831 m), 2, `recherche/massiv_94/OBJ_HIMALAYA_GARHWAL_HIMALAYA_KEDAR_DOME.json`

### Stück 139.1 Himachal Himalaya, Indrasan (2 Ziele, 5 Einträge)

- [ ] Indrasan (6221 m), 3, `recherche/massiv_109/OBJ_HIMALAYA_HIMACHAL_HIMALAYA_INDRASAN.json`
- [ ] Deo Tibba (6001 m), 2, `recherche/massiv_109/OBJ_HIMALAYA_HIMACHAL_HIMALAYA_DEO_TIBBA.json`

### Stück 140.1 Himachal Himalaya, Hanuman Tibba (1 Ziele, 2 Einträge)

- [ ] Hanuman Tibba (5982 m), 2, `recherche/massiv_109/OBJ_HIMALAYA_HIMACHAL_HIMALAYA_HANUMAN_TIBBA.json`

## Block M5 Asien 2 (Phase 2: 7 Stücke, 29 Ziele, 63 Einträge)

### Stück 145.1 Kishtwar (7 Ziele, 13 Einträge)

- [x] Cerro Kishtwar (6155 m), 5, `recherche/massiv_189/OBJ_HIMALAYA_KISHTWAR_HIMALAYA_CERRO_KISHTWAR.json`
- [x] Hagshu (6515 m), 2, `recherche/massiv_189/OBJ_HIMALAYA_KISHTWAR_HIMALAYA_HAGSHU.json`
- [x] Kishtwar Kailash (6451 m), 1, `recherche/massiv_189/OBJ_HIMALAYA_KISHTWAR_HIMALAYA_KISHTWAR_KAILASH.json`
- [x] Brammah I (6416 m), 1, `recherche/massiv_189/OBJ_HIMALAYA_KISHTWAR_HIMALAYA_BRAMMAH_I.json`
- [x] Arjuna (6230 m), 1, `recherche/massiv_189/OBJ_HIMALAYA_KISHTWAR_HIMALAYA_ARJUNA.json`
- [x] Kishtwar Shivling (5935 m), 1, `recherche/massiv_189/OBJ_HIMALAYA_KISHTWAR_HIMALAYA_KISHTWAR_SHIVLING.json`
- [x] Sickle Moon Peak (6574 m), 2, `recherche/massiv_112/OBJ_HIMALAYA_KASHMIR_HIMALAYA_SICKLE_MOON_PEAK.json`

### Stück 144.1 Kashmir Himalaya, Nun (2 Ziele, 4 Einträge)

- [x] Nun (7135 m), 2, `recherche/massiv_112/OBJ_HIMALAYA_KASHMIR_HIMALAYA_NUN.json`
- [x] Kun (7077 m), 2, `recherche/massiv_112/OBJ_HIMALAYA_KASHMIR_HIMALAYA_KUN.json`

### Stück 134.1 Rakaposhi-Haramosh Mountains, Rakaposhi (5 Ziele, 13 Einträge)

- [x] Rakaposhi (7788 m), 5, `recherche/massiv_104/OBJ_KARAKORAM_RAKAPOSHI_HARAMOSH_MOUNTAINS_RAKAPOSHI.json`
- [x] Diran (7266 m), 2, `recherche/massiv_104/OBJ_KARAKORAM_RAKAPOSHI_HARAMOSH_MOUNTAINS_DIRAN.json`
- [x] Haramosh Peak (7409 m), 3, `recherche/massiv_104/OBJ_KARAKORAM_RAKAPOSHI_HARAMOSH_MOUNTAINS_HARAMOSH_PEAK.json`
- [x] Malubiting (7458 m), 2, `recherche/massiv_104/OBJ_KARAKORAM_RAKAPOSHI_HARAMOSH_MOUNTAINS_MALUBITING.json`
- [x] Spantik (7027 m), 1, `recherche/massiv_248/OBJ_KARAKORAM_SPANTIK_SOSBUN_MOUNTAINS_SPANTIK.json`

### Stück 138.1 Batura Muztagh (4 Ziele, 7 Einträge)

- [x] Batura Sar (7795 m), 2, `recherche/massiv_108/OBJ_KARAKORAM_BATURA_MUZTAGH_BATURA_SAR.json`
- [x] Ultar Sar (7388 m), 2, `recherche/massiv_108/OBJ_KARAKORAM_BATURA_MUZTAGH_ULTAR_SAR.json`
- [x] Passu Sar (7476 m), 2, `recherche/massiv_108/OBJ_KARAKORAM_BATURA_MUZTAGH_PASSU_SAR.json`
- [x] Shispare (7611 m), 1, `recherche/massiv_108/OBJ_KARAKORAM_BATURA_MUZTAGH_SHISPARE.json`

### Stück 124.1 Central Tien Shan (6 Ziele, 19 Einträge)

- [x] Khan Tengri (7010 m), 6, `recherche/massiv_99/OBJ_TIEN_SHAN_CENTRAL_TIEN_SHAN_KHAN_TENGRI.json`
- [x] Jengish Chokusu (7439 m), 4, `recherche/massiv_99/OBJ_TIEN_SHAN_CENTRAL_TIEN_SHAN_JENGISH_CHOKUSU.json`
- [x] Military Topographers Peak (6873 m), 4, `recherche/massiv_99/OBJ_TIEN_SHAN_CENTRAL_TIEN_SHAN_MILITARY_TOPOGRAPHERS_PEAK.json`
- [x] Marble Wall (6400 m), 2, `recherche/massiv_99/OBJ_TIEN_SHAN_CENTRAL_TIEN_SHAN_MARBLE_WALL.json`
- [x] Gorky Peak (6050 m), 2, `recherche/massiv_99/OBJ_TIEN_SHAN_CENTRAL_TIEN_SHAN_GORKY_PEAK.json`
- [x] Chapaev Peak (6371 m), 1, `recherche/massiv_99/OBJ_TIEN_SHAN_CENTRAL_TIEN_SHAN_CHAPAEV_PEAK.json`

### Stück 87.1 Ala Archa / Kyrgyz Ala-Too (3 Ziele, 7 Einträge)

- [x] Free Korea Peak (4740 m), 3, `recherche/massiv_81/OBJ_TIEN_SHAN_ALA_ARCHA_KYRGYZ_ALA_TOO_FREE_KOREA_PEAK.json`
- [ ] Korona Peak (4860 m), 2, `recherche/massiv_81/OBJ_TIEN_SHAN_ALA_ARCHA_KYRGYZ_ALA_TOO_KORONA_PEAK.json`
- [ ] Semenov-Tianshansky Peak (4895 m), 2, `recherche/massiv_81/OBJ_TIEN_SHAN_ALA_ARCHA_KYRGYZ_ALA_TOO_SEMENOV_TIANSHANSKY_PEAK.json`

### Stück 88.1 Transili-Alatau (2 Ziele, 0 Einträge)

- [ ] Pik Talgar (4973 m), 0, `recherche/massiv_82/NEU_Transili-Alatau_Pik Talgar.json`
- [ ] Pik Komsomol (4330 m), 0, `recherche/massiv_82/NEU_Transili-Alatau_Pik Komsomol.json`

## Block M6 Asien 3 (Phase 2: 2 Stücke, 13 Ziele, 22 Einträge)

### Stück 135.1 Daxue Mountains (7 Ziele, 11 Einträge)

- [x] Minya Konka (7556 m), 2, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_MINYA_KONKA.json`
- [x] Mount Edgar (6618 m), 2, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_MOUNT_EDGAR.json`
- [x] Daddomain (6380 m), 2, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_DADDOMAIN.json`
- [x] Longemain (6294 m), 2, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_LONGEMAIN.json`
- [x] Mount Grosvenor (6376 m), 1, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_MOUNT_GROSVENOR.json`
- [x] Reddomain (6112 m), 1, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_REDDOMAIN.json`
- [x] Lamo-she (6070 m), 1, `recherche/massiv_105/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_LAMO_SHE.json`

### Stück 136.1 Qionglai Mountains (6 Ziele, 11 Einträge)

- [x] Siguniang Shan - Yaomei Feng (6250 m), 2, `recherche/massiv_106/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_SIGUNIANG_SHAN_YAOMEI_FENG.json`
- [x] Pomiu (5413 m), 2, `recherche/massiv_106/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_POMIU.json`
- [x] Seerdengpu (5592 m), 1, `recherche/massiv_106/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_SEERDENGPU.json`
- [x] Siguniang Shan - San Feng (5355 m), 2, `recherche/massiv_106/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_SIGUNIANG_SHAN_SAN_FENG.json`
- [x] Siguniang Shan - Er Feng (5276 m), 2, `recherche/massiv_106/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_SIGUNIANG_SHAN_ER_FENG.json`
- [x] Siguniang Shan - Da Feng (5025 m), 2, `recherche/massiv_106/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_SIGUNIANG_SHAN_DA_FENG.json`

## Block M7 Europa 1 (Phase 2: 8 Stücke, 18 Ziele, 140 Einträge)

### Stück 153.1 Sierra Nevada (1 Ziele, 4 Einträge)

- [ ] Mulhacén (3479 m), 4, `recherche/massiv_119/OBJ_EUROPE_OUTSIDE_ALPS_SIERRA_NEVADA_MULHACEN.json`

### Stück 66.1 Pyrenäen, Mallos de Riglos (1 Ziele, 10 Einträge)

- [ ] Mallos de Riglos (1045 m), 10, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_MALLOS_DE_RIGLOS.json`

### Stück 64.1 Pyrenäen, Pic du Midi d'Ossau (6 Ziele, 27 Einträge)

- [ ] Pic du Midi d'Ossau (2884 m), 8, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_PIC_DU_MIDI_D_OSSAU.json`
- [ ] Pique Longue du Vignemale (3298 m), 6, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_PIQUE_LONGUE_DU_VIGNEMALE.json`
- [ ] Monte Perdido (3355 m), 4, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_MONTE_PERDIDO.json`
- [ ] Pic du Marboré (3248 m), 3, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_PIC_DU_MARBORE.json`
- [ ] Pointe Chausenque (3204 m), 3, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_POINTE_CHAUSENQUE.json`
- [ ] Balaïtous (3144 m), 3, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_BALAITOUS.json`

### Stück 69.1 Picos de Europa (2 Ziele, 26 Einträge)

- [ ] Picu Urriellu (2519 m), 22, `recherche/massiv_73/OBJ_EUROPE_OUTSIDE_ALPS_PICOS_DE_EUROPA_PICU_URRIELLU.json`
- [ ] Torre Cerredo (2650 m), 4, `recherche/massiv_73/OBJ_EUROPE_OUTSIDE_ALPS_CANTABRIAN_MOUNTAINS_TORRE_CERREDO.json`

### Stück 60.1 Snowdonia (2 Ziele, 18 Einträge)

- [ ] Snowdon (1085 m), 11, `recherche/massiv_66/OBJ_EUROPE_SNOWDONIA_SNOWDON.json`
- [ ] Tryfan (917 m), 7, `recherche/massiv_67/OBJ_EUROPE_SNOWDONIA_TRYFAN.json`

### Stück 59.1 Lake District (2 Ziele, 26 Einträge)

- [ ] Scafell (964 m), 16, `recherche/massiv_64/OBJ_EUROPE_LAKE_DISTRICT_SCAFELL.json`
- [ ] Pillar Rock (892 m), 10, `recherche/massiv_65/OBJ_EUROPE_LAKE_DISTRICT_PILLAR_ROCK.json`

### Stück 56.1 Ben Nevis und Glencoe (2 Ziele, 21 Einträge)

- [ ] Ben Nevis (1345 m), 17, `recherche/massiv_60/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_BEN_NEVIS.json`
- [ ] Buachaille Etive Mòr (1022 m), 4, `recherche/massiv_61/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_BUACHAILLE_ETIVE_MOR.json`

### Stück 57.1 Central Cairngorms (2 Ziele, 8 Einträge)

- [ ] Ben Macdui (1309 m), 4, `recherche/massiv_62/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_BEN_MACDUI.json`
- [ ] Cairn Gorm (1245 m), 4, `recherche/massiv_62/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_CAIRN_GORM.json`

## Block M8 Europa 2 (Phase 2: 12 Stücke, 23 Ziele, 81 Einträge)

### Stück 58.1 Black Cuillin (3 Ziele, 10 Einträge)

- [ ] Sgùrr Dearg - Inaccessible Pinnacle (986 m), 3, `recherche/massiv_63/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_SGURR_DEARG_INACCESSIBLE_PINNACLE.json`
- [ ] Sgùrr nan Gillean (964 m), 3, `recherche/massiv_63/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_SGURR_NAN_GILLEAN.json`
- [ ] Sgùrr Alasdair (992 m), 4, `recherche/massiv_63/OBJ_EUROPE_OUTSIDE_ALPS_SCOTTISH_HIGHLANDS_SGURR_ALASDAIR.json`

### Stück 167.1 Orkney (2 Ziele, 9 Einträge)

- [ ] St John's Head (346 m), 6, `recherche/massiv_133/OBJ_EUROPE_OUTSIDE_ALPS_ORKNEY_ST_JOHNS_HEAD.json`
- [ ] Old Man of Hoy (137 m), 3, `recherche/massiv_133/OBJ_EUROPE_OUTSIDE_ALPS_ORKNEY_OLD_MAN_OF_HOY.json`

### Stück 68.1 Katalonische Berge, Montserrat (1 Ziele, 0 Einträge)

- [ ] Montserrat (1236 m), 0, `recherche/massiv_72/NEU_Katalonische Berge_Montserrat.json`

### Stück 67.1 Katalonische Berge, Pedraforca (1 Ziele, 0 Einträge)

- [ ] Pedraforca (2506 m), 0, `recherche/massiv_72/NEU_Katalonische Berge_Pedraforca.json`

### Stück 154.1 Korsika (1 Ziele, 3 Einträge)

- [ ] Monte Cinto (2706 m), 3, `recherche/massiv_120/OBJ_EUROPE_OUTSIDE_ALPS_CORSICA_MONTE_CINTO.json`

### Stück 65.1 Pyrenäen, Aneto (3 Ziele, 13 Einträge)

- [ ] Aneto (3404 m), 6, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_ANETO.json`
- [ ] Posets (3375 m), 4, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_POSETS.json`
- [ ] Maladeta (3308 m), 3, `recherche/massiv_71/OBJ_EUROPE_OUTSIDE_ALPS_PYRENEES_MALADETA.json`

### Stück 169.1 Verdon Gorge (1 Ziele, 8 Einträge)

- [ ] Escalès Wall, 8, `recherche/massiv_135/OBJ_EUROPE_OUTSIDE_ALPS_VERDON_GORGE_ESCALES_WALL.json`

### Stück 89.1 Jotunheimen (2 Ziele, 9 Einträge)

- [ ] Store Skagastølstind (2405 m), 6, `recherche/massiv_83/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_STORE_SKAGAST_LSTIND.json`
- [ ] Galdhøpiggen (2469 m), 3, `recherche/massiv_83/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_GALDH_PIGGEN.json`

### Stück 90.1 Romsdal Alps (2 Ziele, 10 Einträge)

- [ ] Store Trolltind (1788 m), 7, `recherche/massiv_84/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_STORE_TROLLTIND.json`
- [ ] Romsdalshornet (1550 m), 3, `recherche/massiv_84/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_ROMSDALSHORNET.json`

### Stück 150.1 Apennin (1 Ziele, 4 Einträge)

- [ ] Corno Grande (2912 m), 4, `recherche/massiv_116/OBJ_EUROPE_OUTSIDE_ALPS_APENNINES_CORNO_GRANDE.json`

### Stück 63.1 Steiner Alpen (3 Ziele, 0 Einträge)

- [ ] Grintovec (2558 m), 0, `recherche/massiv_70/NEU_Steiner Alpen_Grintovec.json`
- [ ] Skuta (2532 m), 0, `recherche/massiv_70/NEU_Steiner Alpen_Skuta.json`
- [ ] Planjava (2394 m), 0, `recherche/massiv_70/NEU_Steiner Alpen_Planjava.json`

### Stück 62.1 Julische Alpen (3 Ziele, 15 Einträge)

- [ ] Triglav (2864 m), 11, `recherche/massiv_69/OBJ_ALPS_JULIAN_ALPS_TRIGLAV.json`
- [ ] Škrlatica (2740 m), 2, `recherche/massiv_69/OBJ_ALPS_JULIAN_ALPS_SKRLATICA.json`
- [ ] Jalovec (2645 m), 2, `recherche/massiv_69/OBJ_ALPS_JULIAN_ALPS_JALOVEC.json`

## Block M9 Europa 3 (Phase 2: 9 Stücke, 18 Ziele, 43 Einträge)

### Stück 61.1 Hohe Tatra (9 Ziele, 17 Einträge)

- [ ] Gánok (2462 m), 3, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_GANOK.json`
- [ ] Malý Kežmarský štít (2513 m), 2, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_MALY_KEZMARSKY_STIT.json`
- [ ] Zamarła Turnia (2179 m), 2, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_ZAMARA_TURNIA.json`
- [ ] Mnich (2068 m), 2, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_MNICH.json`
- [ ] Lomnický štít (2634 m), 1, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_LOMNICKY_STIT.json`
- [ ] Ľadový štít (2627 m), 1, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_LADOVY_STIT.json`
- [ ] Vysoká (2547 m), 1, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_VYSOKA.json`
- [ ] Jastrabia veža (2137 m), 1, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_JASTRABIA_VEZA.json`
- [ ] Gerlachovský štít (2655 m), 4, `recherche/massiv_68/OBJ_EUROPE_OUTSIDE_ALPS_HIGH_TATRAS_GERLACHOVSKY_STIT.json`

### Stück 151.1 Kebnekaise Massif (1 Ziele, 4 Einträge)

- [ ] Kebnekaise (2097 m), 4, `recherche/massiv_117/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_KEBNEKAISE.json`

### Stück 152.1 Nordland Mountains (1 Ziele, 4 Einträge)

- [ ] Stetind (1391 m), 4, `recherche/massiv_118/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_STETIND.json`

### Stück 141.1 Lofoten (2 Ziele, 7 Einträge)

- [ ] Presten (590 m), 4, `recherche/massiv_110/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_PRESTEN.json`
- [ ] Svolværgeita (569 m), 3, `recherche/massiv_110/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_SVOLV_RGEITA.json`

### Stück 148.1 Lyngen Alps (1 Ziele, 5 Einträge)

- [ ] Jiehkkevárri (1834 m), 5, `recherche/massiv_114/OBJ_EUROPE_OUTSIDE_ALPS_SCANDINAVIAN_MOUNTAINS_JIEHKKEVARRI.json`

### Stück 158.1 Krimgebirge (1 Ziele, 0 Einträge)

- [ ] Ai-Petri (1234 m), 0, `recherche/massiv_125/NEU_Krimgebirge_Ai-Petri.json`

### Stück 146.1 Southern Carpathians, Coștila (1 Ziele, 3 Einträge)

- [ ] Coștila (2490 m), 3, `recherche/massiv_113/OBJ_EUROPE_OUTSIDE_ALPS_SOUTHERN_CARPATHIANS_COSTILA.json`

### Stück 147.1 Southern Carpathians, Moldoveanu (1 Ziele, 3 Einträge)

- [ ] Moldoveanu (2544 m), 3, `recherche/massiv_113/OBJ_EUROPE_OUTSIDE_ALPS_SOUTHERN_CARPATHIANS_MOLDOVEANU.json`

### Stück 157.1 Chibinen (1 Ziele, 0 Einträge)

- [ ] Juditschwumtschorr (1200 m), 0, `recherche/massiv_124/NEU_Chibinen_Juditschwumtschorr.json`

## Block M10 Japan (Phase 2: 8 Stücke, 18 Ziele, 22 Einträge)

### Stück 44.1 Fuji (1 Ziele, 4 Einträge)

- [ ] Mount Fuji (3776 m), 4, `recherche/massiv_54/OBJ_EAST_ASIA_OCEANIA_JAPAN_MOUNT_FUJI.json`

### Stück 45.1 Übrige Berge in Japan, Daisen (1 Ziele, 0 Einträge)

- [ ] Daisen (1729 m), 0, `recherche/massiv_55/NEU_Übrige Berge in Japan_Daisen.json`

### Stück 43.1 Akaishi-Gebirge, Aka-dake (4 Ziele, 5 Einträge)

- [ ] Kaikoma-ga-take (2967 m), 0, `recherche/massiv_52/NEU_Akaishi-Gebirge_Kaikoma-ga-take.json`
- [ ] Mizugaki (2230 m), 0, `recherche/massiv_55/NEU_Übrige Berge in Japan_Mizugaki.json`
- [ ] Aka-dake (2899 m), 3, `recherche/massiv_53/OBJ_EAST_ASIA_OCEANIA_JAPAN_AKA_DAKE.json`
- [ ] Kita-dake (3193 m), 2, `recherche/massiv_52/OBJ_EAST_ASIA_OCEANIA_JAPAN_KITA_DAKE.json`

### Stück 47.1 Übrige Berge in Japan, Myōgi (1 Ziele, 0 Einträge)

- [ ] Myōgi (1104 m), 0, `recherche/massiv_55/NEU_Übrige Berge in Japan_Myōgi.json`

### Stück 40.1 Hida-Gebirge, Hotaka-dake (4 Ziele, 4 Einträge)

- [ ] Kita-Hotaka-dake mit Takidani (3106 m), 0, `recherche/massiv_49/NEU_Hida-Gebirge_Kita-Hotaka-dake mit Takidani.json`
- [ ] Byōbu-iwa am Hotaka (2565 m), 0, `recherche/massiv_49/NEU_Hida-Gebirge_Byōbu-iwa am Hotaka.json`
- [ ] Hotaka-dake (3190 m), 2, `recherche/massiv_49/OBJ_EAST_ASIA_OCEANIA_JAPAN_HOTAKA_DAKE.json`
- [ ] Mount Yari (3180 m), 2, `recherche/massiv_49/OBJ_EAST_ASIA_OCEANIA_JAPAN_MOUNT_YARI.json`

### Stück 41.1 Hida-Gebirge, Norden (4 Ziele, 6 Einträge)

- [ ] Shirouma-dake (2932 m), 0, `recherche/massiv_49/NEU_Hida-Gebirge_Shirouma-dake.json`
- [ ] Tsurugi-dake (2999 m), 3, `recherche/massiv_50/OBJ_EAST_ASIA_OCEANIA_JAPAN_TSURUGI_DAKE.json`
- [ ] Kashimayari-ga-take (2889 m), 2, `recherche/massiv_49/OBJ_EAST_ASIA_OCEANIA_JAPAN_KASHIMAYARI_GA_TAKE.json`
- [ ] Goryū-dake (2814 m), 1, `recherche/massiv_49/OBJ_EAST_ASIA_OCEANIA_JAPAN_GORYU_DAKE.json`

### Stück 42.1 Tanigawa-Gebirge (2 Ziele, 3 Einträge)

- [ ] Ichinokurasawa am Tanigawa (1977 m), 0, `recherche/massiv_51/NEU_Tanigawa-Gebirge_Ichinokurasawa am Tanigawa.json`
- [ ] Tanigawa-dake (1977 m), 3, `recherche/massiv_51/OBJ_EAST_ASIA_OCEANIA_JAPAN_TANIGAWA_DAKE.json`

### Stück 46.1 Übrige Berge in Japan, Rishiri (1 Ziele, 0 Einträge)

- [ ] Rishiri (1721 m), 0, `recherche/massiv_55/NEU_Übrige Berge in Japan_Rishiri.json`

## Block M11 Kaukasus (Phase 2: 5 Stücke, 11 Ziele, 50 Einträge)

### Stück 74.1 Kaukasus, Mount Bazardüzü (1 Ziele, 2 Einträge)

- [ ] Mount Bazardüzü (4466 m), 2, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_MOUNT_BAZARDUZU.json`

### Stück 73.1 Kaukasus, Tebulosmta (1 Ziele, 2 Einträge)

- [ ] Tebulosmta (4493 m), 2, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_TEBULOSMTA.json`

### Stück 72.1 Kaukasus, Mount Kazbek (1 Ziele, 3 Einträge)

- [ ] Mount Kazbek (5054 m), 3, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_MOUNT_KAZBEK.json`

### Stück 70.1 Kaukasus, Ushba (7 Ziele, 39 Einträge)

- [ ] Ushba (4710 m), 11, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_USHBA.json`
- [ ] Tetnuldi (4858 m), 8, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_TETNULDI.json`
- [ ] Shkhara (5193 m), 5, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_SHKHARA.json`
- [ ] Dykh-Tau (5205 m), 4, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_DYKH_TAU.json`
- [ ] Koshtan-Tau (5152 m), 4, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_KOSHTAN_TAU.json`
- [ ] Janga (5051 m), 5, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_JANGA.json`
- [ ] Laila (4008 m), 2, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_LAILA.json`

### Stück 71.1 Kaukasus, Mount Elbrus (1 Ziele, 4 Einträge)

- [ ] Mount Elbrus (5642 m), 4, `recherche/massiv_74/OBJ_CAUCASUS_GREATER_CAUCASUS_MOUNT_ELBRUS.json`

## Block M12 Klettergärten weltweit 1 (Phase 2: 10 Stücke, 16 Ziele, 8 Einträge)

### Stück 171.1 Smith Rock State Park (2 Ziele, 5 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Monkey Face (894 m), 3, `recherche/massiv_137/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SMITH_ROCK_MONKEY_FACE.json`
- [ ] The Dihedrals (839 m), 2, `recherche/massiv_137/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SMITH_ROCK_THE_DIHEDRALS.json`

### Stück 173.1 Castleton Tower (1 Ziele, 3 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Castleton Tower (2030 m), 3, `recherche/massiv_139/OBJ_NORTH_AMERICA_COLORADO_PLATEAU_CASTLE_VALLEY_CASTLETON_TOWER.json`

### Stück 196.1 Suesca (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Rocas de Suesca, 0, `recherche/massiv_162/NEU_Suesca_Rocas de Suesca.json`

### Stück 194.1 Shawangunks (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] The Trapps, 0, `recherche/massiv_160/NEU_Shawangunks_The Trapps.json`

### Stück 189.1 La Pedriza (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] El Yelmo (1717 m), 0, `recherche/massiv_154/NEU_La Pedriza_El Yelmo.json`

### Stück 180.1 Cornwall (2 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Land’s End, 0, `recherche/massiv_146/NEU_Cornwall_Land’s End.json`
- [ ] Bosigran, 0, `recherche/massiv_146/NEU_Cornwall_Bosigran.json`

### Stück 191.1 Peak District (3 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Stanage Edge (458 m), 0, `recherche/massiv_157/NEU_Peak District_Stanage Edge.json`
- [ ] Curbar Edge, 0, `recherche/massiv_157/NEU_Peak District_Curbar Edge.json`
- [ ] Froggatt Edge, 0, `recherche/massiv_157/NEU_Peak District_Froggatt Edge.json`

### Stück 179.1 Calanques (2 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Grande Candelle (454 m), 0, `recherche/massiv_145/NEU_Calanques_Grande Candelle.json`
- [ ] En-Vau, 0, `recherche/massiv_145/NEU_Calanques_En-Vau.json`

### Stück 182.1 Donautal und Battert, Stuhlfels (2 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Stuhlfels, 0, `recherche/massiv_147/NEU_Donautal und Battert_Stuhlfels.json`
- [ ] Schaufelsen, 0, `recherche/massiv_147/NEU_Donautal und Battert_Schaufelsen.json`

### Stück 184.1 Fontainebleau (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Cuvier und Trois Pignons, 0, `recherche/massiv_149/NEU_Fontainebleau_Cuvier und Trois Pignons.json`

## Block M13 Klettergärten weltweit 2 (Phase 2: 15 Stücke, 17 Ziele, 19 Einträge)

### Stück 181.1 Donautal und Battert, Battertfelsen (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Battertfelsen, 0, `recherche/massiv_147/NEU_Donautal und Battert_Battertfelsen.json`

### Stück 193.1 Pfälzer Felsenland (3 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Trifelsfelsen, 0, `recherche/massiv_159/NEU_Pfälzer Felsenland_Trifelsfelsen.json`
- [ ] Asselstein, 0, `recherche/massiv_159/NEU_Pfälzer Felsenland_Asselstein.json`
- [ ] Teufelstisch, 0, `recherche/massiv_159/NEU_Pfälzer Felsenland_Teufelstisch.json`

### Stück 190.1 Nideggen in der Eifel (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Nideggener Felsen, 0, `recherche/massiv_155/NEU_Nideggen in der Eifel_Nideggener Felsen.json`

### Stück 168.1 Meteora (1 Ziele, 8 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Meteora Towers, 8, `recherche/massiv_134/OBJ_EUROPE_OUTSIDE_ALPS_METEORA_METEORA_TOWERS.json`

### Stück 192.1 Peilstein (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Peilstein (716 m), 0, `recherche/massiv_158/NEU_Peilstein_Peilstein.json`

### Stück 178.1 Böhmisches Paradies (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Hrubá Skála, 0, `recherche/massiv_144/NEU_Böhmisches Paradies_Hrubá Skála.json`

### Stück 188.1 Krakauer Jura (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Mirów und Podlesice, 0, `recherche/massiv_153/NEU_Krakauer Jura_Mirów und Podlesice.json`

### Stück 175.1 Adersbach und Teplitz (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Adersbacher Felsen, 0, `recherche/massiv_142/NEU_Adersbach und Teplitz_Adersbacher Felsen.json`

### Stück 186.1 Hell’s Gate (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Fischer’s Tower, 0, `recherche/massiv_151/NEU_Hell’s Gate_Fischer’s Tower.json`

### Stück 195.1 Stolby bei Krasnojarsk (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Stolby, 0, `recherche/massiv_161/NEU_Stolby bei Krasnojarsk_Stolby.json`

### Stück 177.1 Arapiles und Grampians, Taipan Wall (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Taipan Wall, 0, `recherche/massiv_143/NEU_Arapiles und Grampians_Taipan Wall.json`

### Stück 176.1 Arapiles und Grampians, Mount Arapiles (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Mount Arapiles (369 m), 0, `recherche/massiv_143/NEU_Arapiles und Grampians_Mount Arapiles.json`

### Stück 43.2 Ogawayama, Yaneiwa (1 Ziele, 0 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Yaneiwa, 0, `recherche/massiv_156/NEU_Ogawayama_Yaneiwa.json`

### Stück 163.1 Tasman Peninsula (1 Ziele, 5 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Totem Pole (65 m), 5, `recherche/massiv_129/OBJ_EAST_ASIA_OCEANIA_TASMANIA_TOTEM_POLE.json`

### Stück 170.1 Mount Piddington (1 Ziele, 6 Einträge) Klettergarten: die bekanntesten Routen je Fels, höchstens zehn (P319).

- [ ] Mount Piddington climbing area (1090 m), 6, `recherche/massiv_136/OBJ_EAST_ASIA_OCEANIA_AUSTRALIA_MOUNT_PIDDINGTON_CLIMBING_AREA.json`

## Block M14 Nordamerika und Arktis 1 (Phase 2: 14 Stücke, 25 Ziele, 123 Einträge)

### Stück 143.1 Oregon Cascades, Mount Jefferson (1 Ziele, 3 Einträge)

- [ ] Mount Jefferson (3199 m), 3, `recherche/massiv_111/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_JEFFERSON.json`

### Stück 142.1 Oregon Cascades, Mount Hood (1 Ziele, 4 Einträge)

- [ ] Mount Hood (3429 m), 4, `recherche/massiv_111/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_HOOD.json`

### Stück 126.1 Southern Washington Cascades, Mount Adams (1 Ziele, 3 Einträge)

- [ ] Mount Adams (3742 m), 3, `recherche/massiv_100/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_ADAMS.json`

### Stück 125.1 Southern Washington Cascades, Mount Rainier (1 Ziele, 14 Einträge)

- [ ] Mount Rainier (4392 m), 14, `recherche/massiv_100/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_RAINIER.json`

### Stück 132.1 Central Washington Cascades, Mount Stuart (1 Ziele, 5 Einträge)

- [ ] Mount Stuart (2870 m), 5, `recherche/massiv_103/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_STUART.json`

### Stück 133.1 Central Washington Cascades, Mount Index (2 Ziele, 8 Einträge)

- [ ] Mount Index (1826 m), 4, `recherche/massiv_103/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_INDEX.json`
- [ ] Index Town Wall (549 m), 4, `recherche/massiv_103/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_INDEX_TOWN_WALL.json`

### Stück 75.1 North Cascades, Early Winters Spires (5 Ziele, 22 Einträge)

- [ ] Early Winters Spires (2380 m), 8, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_EARLY_WINTERS_SPIRES.json`
- [ ] Forbidden Peak (2680 m), 4, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_FORBIDDEN_PEAK.json`
- [ ] Liberty Bell Mountain (2353 m), 4, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_LIBERTY_BELL_MOUNTAIN.json`
- [ ] Mount Goode (2804 m), 3, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_GOODE.json`
- [ ] Sahale Peak (2642 m), 3, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_SAHALE_PEAK.json`

### Stück 76.1 North Cascades, Mount Baker (3 Ziele, 15 Einträge)

- [ ] Mount Baker (3286 m), 5, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_BAKER.json`
- [ ] Mount Shuksan (2783 m), 5, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_SHUKSAN.json`
- [ ] Mount Slesse (2439 m), 5, `recherche/massiv_75/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_NORTH_CASCADES_MOUNT_SLESSE.json`

### Stück 165.1 Squamish / Sea-to-Sky (1 Ziele, 10 Einträge)

- [ ] Stawamus Chief (702 m), 10, `recherche/massiv_131/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_COAST_MOUNTAINS_STAWAMUS_CHIEF.json`

### Stück 172.1 Navajo Volcanic Field (1 Ziele, 4 Einträge)

- [ ] Shiprock (2188 m), 4, `recherche/massiv_138/OBJ_NORTH_AMERICA_COLORADO_PLATEAU_SHIPROCK.json`

### Stück 173.2 Fisher Towers, The Titan (1 Ziele, 2 Einträge)

- [ ] The Titan (1863 m), 2, `recherche/massiv_140/OBJ_NORTH_AMERICA_COLORADO_PLATEAU_FISHER_TOWERS_THE_TITAN.json`

### Stück 78.1 Teton Range (3 Ziele, 20 Einträge)

- [ ] Grand Teton (4199 m), 11, `recherche/massiv_77/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_GRAND_TETON.json`
- [ ] Mount Moran (3842 m), 5, `recherche/massiv_77/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_MOUNT_MORAN.json`
- [ ] Mount Owen (3940 m), 4, `recherche/massiv_77/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_MOUNT_OWEN.json`

### Stück 80.1 Kanadische Rockies, Mount Assiniboine (1 Ziele, 4 Einträge)

- [ ] Mount Assiniboine (3618 m), 4, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_ASSINIBOINE.json`

### Stück 81.1 Banff und Bow Valley (3 Ziele, 9 Einträge)

- [ ] Yamnuska (2240 m), 0, `recherche/massiv_79/NEU_Bow Valley_Yamnuska.json`
- [ ] Mount Louis (2682 m), 6, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_LOUIS.json`
- [ ] Mount Rundle (2949 m), 3, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_RUNDLE.json`

## Block M15 Nordamerika und Arktis 2 (Phase 2: 9 Stücke, 18 Ziele, 68 Einträge)

### Stück 82.1 Kanadische Rockies, Mount Temple (5 Ziele, 17 Einträge)

- [ ] Mount Temple (3544 m), 5, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_TEMPLE.json`
- [ ] Mount Victoria (3464 m), 4, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_VICTORIA.json`
- [ ] Mount Lefroy (3423 m), 3, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_LEFROY.json`
- [ ] Mount Stephen (3199 m), 3, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_STEPHEN.json`
- [ ] Mount Hungabee (3492 m), 2, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_HUNGABEE.json`

### Stück 83.1 Kanadische Rockies, North Twin Peak (6 Ziele, 21 Einträge)

- [ ] North Twin Peak (3730 m), 4, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_NORTH_TWIN_PEAK.json`
- [ ] Mount Alberta (3619 m), 4, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_ALBERTA.json`
- [ ] Mount Andromeda (3450 m), 4, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_ANDROMEDA.json`
- [ ] Mount Columbia (3747 m), 3, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_COLUMBIA.json`
- [ ] Mount Kitchener (3505 m), 3, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_KITCHENER.json`
- [ ] Mount Athabasca (3491 m), 3, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_ATHABASCA.json`

### Stück 84.1 Kanadische Rockies, Mount Edith Cavell (1 Ziele, 4 Einträge)

- [ ] Mount Edith Cavell (3363 m), 4, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_EDITH_CAVELL.json`

### Stück 79.1 Kanadische Rockies, Mount Robson (1 Ziele, 10 Einträge)

- [ ] Mount Robson (3954 m), 10, `recherche/massiv_78/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_MOUNT_ROBSON.json`

### Stück 174.1 Sierra Madre Oriental (1 Ziele, 2 Einträge)

- [ ] Peña de Bernal (2510 m), 2, `recherche/massiv_141/OBJ_MEXICO_CENTRAL_AMERICA_SIERRA_MADRE_ORIENTAL_PENA_DE_BERNAL.json`

### Stück 161.1 Devils Tower (1 Ziele, 14 Einträge)

- [ ] Devils Tower (1559 m), 14, `recherche/massiv_127/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_DEVILS_TOWER.json`

### Stück 185.1 Franconia Notch (1 Ziele, 0 Einträge)

- [ ] Cannon Cliff (1240 m), 0, `recherche/massiv_150/NEU_Franconia Notch_Cannon Cliff.json`

### Stück 85.1 White Mountains und Maine, Mount Washington (1 Ziele, 0 Einträge)

- [ ] Mount Washington (1917 m), 0, `recherche/massiv_80/NEU_White Mountains und Maine_Mount Washington.json`

### Stück 86.1 White Mountains und Maine, Katahdin (1 Ziele, 0 Einträge)

- [ ] Katahdin (1606 m), 0, `recherche/massiv_80/NEU_White Mountains und Maine_Katahdin.json`

## Block M16 Ozeanien (Phase 2: 14 Stücke, 26 Ziele, 53 Einträge)

### Stück 156.1 Eastern Arthur Range (1 Ziele, 2 Einträge)

- [ ] Federation Peak (1224 m), 2, `recherche/massiv_123/OBJ_EAST_ASIA_OCEANIA_AUSTRALIA_FEDERATION_PEAK.json`

### Stück 160.1 Tasmanien, Frenchmans Cap (1 Ziele, 0 Einträge)

- [ ] Frenchmans Cap (1446 m), 0, `recherche/massiv_126/NEU_Tasmanien_Frenchmans Cap.json`

### Stück 159.1 Tasmanien, Cradle Mountain (1 Ziele, 0 Einträge)

- [ ] Cradle Mountain (1545 m), 0, `recherche/massiv_126/NEU_Tasmanien_Cradle Mountain.json`

### Stück 149.1 Victorian Alps (1 Ziele, 5 Einträge)

- [ ] Mount Feathertop (1922 m), 5, `recherche/massiv_115/OBJ_EAST_ASIA_OCEANIA_AUSTRALIA_MOUNT_FEATHERTOP.json`

### Stück 104.1 Snowy Mountains (1 Ziele, 3 Einträge)

- [ ] Mount Kosciuszko (2228 m), 3, `recherche/massiv_93/OBJ_EAST_ASIA_OCEANIA_AUSTRALIA_MOUNT_KOSCIUSZKO.json`

### Stück 155.1 Warrumbungles (2 Ziele, 3 Einträge)

- [ ] Crater Bluff (1090 m), 2, `recherche/massiv_122/OBJ_EAST_ASIA_OCEANIA_AUSTRALIA_CRATER_BLUFF.json`
- [ ] Belougery Spire (1200 m), 1, `recherche/massiv_122/OBJ_EAST_ASIA_OCEANIA_AUSTRALIA_BELOUGERY_SPIRE.json`

### Stück 50.1 Fiordland (3 Ziele, 4 Einträge)

- [ ] Mitre Peak (1690 m), 0, `recherche/massiv_59/NEU_Fiordland_Mitre Peak.json`
- [ ] Sabre Peak (2160 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_SABRE_PEAK.json`
- [ ] Mount Tutoko (2723 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_TUTOKO.json`

### Stück 52.1 Neuseeländische Alpen, Mount Earnslaw (1 Ziele, 0 Einträge)

- [ ] Mount Earnslaw (2830 m), 0, `recherche/massiv_56/NEU_Neuseeländische Alpen_Mount Earnslaw.json`

### Stück 49.1 Neuseeländische Alpen, Mount Aspiring (1 Ziele, 3 Einträge)

- [ ] Mount Aspiring (3033 m), 3, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_ASPIRING.json`

### Stück 48.1 Neuseeländische Alpen, Aoraki / Mount Cook (8 Ziele, 29 Einträge)

- [ ] Aoraki / Mount Cook (3724 m), 9, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_AORAKI_MOUNT_COOK.json`
- [ ] Mount Tasman (3497 m), 3, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_TASMAN.json`
- [ ] Malte Brun (3199 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MALTE_BRUN.json`
- [ ] Mount Sefton (3151 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_SEFTON.json`
- [ ] Mount Hicks (3216 m), 6, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_HICKS.json`
- [ ] Hochstetter Dome (2827 m), 3, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_HOCHSTETTER_DOME.json`
- [ ] Mount Dampier (3440 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_DAMPIER.json`
- [ ] The Footstool (2764 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_THE_FOOTSTOOL.json`

### Stück 51.1 Neuseeländische Alpen, Mount Whitcombe (2 Ziele, 4 Einträge)

- [ ] Mount Whitcombe (2650 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_WHITCOMBE.json`
- [ ] Mount Evans (2620 m), 2, `recherche/massiv_56/OBJ_EAST_ASIA_OCEANIA_NEW_ZEALAND_SOUTHERN_ALPS_MOUNT_EVANS.json`

### Stück 53.1 Arthur’s Pass (2 Ziele, 0 Einträge)

- [ ] Mount Rolleston (2275 m), 0, `recherche/massiv_57/NEU_Arthur’s Pass_Mount Rolleston.json`
- [ ] Avalanche Peak (1833 m), 0, `recherche/massiv_57/NEU_Arthur’s Pass_Avalanche Peak.json`

### Stück 55.1 Vulkane der Nordinsel, Taranaki (1 Ziele, 0 Einträge)

- [ ] Taranaki (2518 m), 0, `recherche/massiv_58/NEU_Vulkane der Nordinsel_Taranaki.json`

### Stück 54.1 Vulkane der Nordinsel, Ruapehu (1 Ziele, 0 Einträge)

- [ ] Ruapehu (2797 m), 0, `recherche/massiv_58/NEU_Vulkane der Nordinsel_Ruapehu.json`

## Block M17 Südamerika 1 (Phase 2: 13 Stücke, 30 Ziele, 91 Einträge)

### Stück 96.1 Cordillera Blanca, Ranrapalca (4 Ziele, 10 Einträge)

- [ ] Ranrapalca (6162 m), 4, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_RANRAPALCA.json`
- [ ] Tocllaraju (6034 m), 2, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_TOCLLARAJU.json`
- [ ] Vallunaraju (5686 m), 2, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_VALLUNARAJU.json`
- [ ] Ishinca (5530 m), 2, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_ISHINCA.json`

### Stück 95.1 Cordillera Blanca, Huascarán Sur (10 Ziele, 47 Einträge)

- [ ] Huascarán Sur (6768 m), 7, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_HUASCARAN_SUR.json`
- [ ] Alpamayo (5947 m), 6, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_ALPAMAYO.json`
- [ ] Taulliraju (5830 m), 7, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_TAULLIRAJU.json`
- [ ] Chacraraju (6112 m), 6, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_CHACRARAJU.json`
- [ ] Artesonraju (6025 m), 3, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_ARTESONRAJU.json`
- [ ] Huandoy (6395 m), 5, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_HUANDOY.json`
- [ ] Chopicalqui (6354 m), 4, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_CHOPICALQUI.json`
- [ ] Santa Cruz (6259 m), 4, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_SANTA_CRUZ.json`
- [ ] Quitaraju (6036 m), 3, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_QUITARAJU.json`
- [ ] Pisco (5752 m), 2, `recherche/massiv_88/OBJ_ANDES_CORDILLERA_BLANCA_PISCO.json`

### Stück 114.1 Ecuadorian Andes, Sangay (1 Ziele, 2 Einträge)

- [ ] Sangay (5230 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_SANGAY.json`

### Stück 113.1 Ecuadorian Andes, El Altar - El Obispo (1 Ziele, 2 Einträge)

- [ ] El Altar - El Obispo (5319 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_EL_ALTAR_EL_OBISPO.json`

### Stück 109.1 Ecuadorian Andes, Chimborazo (2 Ziele, 4 Einträge)

- [ ] Chimborazo (6263 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_CHIMBORAZO.json`
- [ ] Carihuairazo (5018 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_CARIHUAIRAZO.json`

### Stück 110.1 Ecuadorian Andes, Cotopaxi (1 Ziele, 2 Einträge)

- [ ] Cotopaxi (5897 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_COTOPAXI.json`

### Stück 115.1 Ecuadorian Andes, Illiniza Sur (2 Ziele, 4 Einträge)

- [ ] Illiniza Sur (5248 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_ILLINIZA_SUR.json`
- [ ] Illiniza Norte (5126 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_ILLINIZA_NORTE.json`

### Stück 111.1 Ecuadorian Andes, Antisana (1 Ziele, 3 Einträge)

- [ ] Antisana (5758 m), 3, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_ANTISANA.json`

### Stück 116.1 Ecuadorian Andes, Rucu Pichincha (1 Ziele, 2 Einträge)

- [ ] Rucu Pichincha (4696 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_RUCU_PICHINCHA.json`

### Stück 112.1 Ecuadorian Andes, Cayambe (1 Ziele, 2 Einträge)

- [ ] Cayambe (5790 m), 2, `recherche/massiv_96/OBJ_ANDES_ECUADORIAN_ANDES_CAYAMBE.json`

### Stück 128.1 Colombian Andes, Nevado del Huila (1 Ziele, 3 Einträge)

- [ ] Nevado del Huila (5364 m), 3, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_NEVADO_DEL_HUILA.json`

### Stück 129.1 Colombian Andes, Nevado del Ruiz (2 Ziele, 4 Einträge)

- [ ] Nevado del Ruiz (5321 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_NEVADO_DEL_RUIZ.json`
- [ ] Nevado del Tolima (5215 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_NEVADO_DEL_TOLIMA.json`

### Stück 130.1 Colombian Andes, Ritacuba Blanco (3 Ziele, 6 Einträge)

- [ ] Ritacuba Blanco (5380 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_RITACUBA_BLANCO.json`
- [ ] Pan de Azúcar (5100 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_PAN_DE_AZUCAR.json`
- [ ] Cóncavo (5200 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_CONCAVO.json`

## Block M18 Südamerika 2 (Phase 2: 12 Stücke, 22 Ziele, 45 Einträge)

### Stück 131.1 Colombian Andes, Pico Simón Bolívar (2 Ziele, 4 Einträge)

- [ ] Pico Simón Bolívar (5720 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_PICO_SIMON_BOLIVAR.json`
- [ ] Pico Cristóbal Colón (5712 m), 2, `recherche/massiv_102/OBJ_ANDES_COLOMBIAN_ANDES_PICO_CRISTOBAL_COLON.json`

### Stück 91.1 Bariloche mit Frey, Cerro Catedral (1 Ziele, 0 Einträge)

- [ ] Cerro Catedral (2405 m), 0, `recherche/massiv_85/NEU_Bariloche mit Frey_Cerro Catedral.json`

### Stück 92.1 Bariloche mit Frey, Tronador (1 Ziele, 0 Einträge)

- [ ] Tronador (3491 m), 0, `recherche/massiv_85/NEU_Bariloche mit Frey_Tronador.json`

### Stück 94.1 Cajón del Maipo (3 Ziele, 0 Einträge)

- [ ] Marmolejo (6108 m), 0, `recherche/massiv_87/NEU_Cajón del Maipo_Marmolejo.json`
- [ ] San José (5856 m), 0, `recherche/massiv_87/NEU_Cajón del Maipo_San José.json`
- [ ] Cerro El Morado (4647 m), 0, `recherche/massiv_87/NEU_Cajón del Maipo_Cerro El Morado.json`

### Stück 121.1 Principal Cordillera, Cerro Tupungato (1 Ziele, 3 Einträge)

- [ ] Cerro Tupungato (6570 m), 3, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_CERRO_TUPUNGATO.json`

### Stück 123.1 Principal Cordillera, Cerro Juncal (2 Ziele, 4 Einträge)

- [ ] Cerro Juncal (5953 m), 2, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_CERRO_JUNCAL.json`
- [ ] Cerro El Plomo (5424 m), 2, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_CERRO_EL_PLOMO.json`

### Stück 93.1 Cordón del Plata (2 Ziele, 0 Einträge)

- [ ] Cerro El Plata (5968 m), 0, `recherche/massiv_86/NEU_Cordón del Plata_Cerro El Plata.json`
- [ ] Cerro Vallecitos (5461 m), 0, `recherche/massiv_86/NEU_Cordón del Plata_Cerro Vallecitos.json`

### Stück 120.1 Principal Cordillera, Aconcagua (1 Ziele, 6 Einträge)

- [ ] Aconcagua (6961 m), 6, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_ACONCAGUA.json`

### Stück 122.1 Principal Cordillera, Cerro Mercedario (3 Ziele, 7 Einträge)

- [ ] Cerro Mercedario (6720 m), 3, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_CERRO_MERCEDARIO.json`
- [ ] Cerro Ramada (6384 m), 2, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_CERRO_RAMADA.json`
- [ ] Cerro La Mesa (6200 m), 2, `recherche/massiv_98/OBJ_ANDES_PRINCIPAL_CORDILLERA_CERRO_LA_MESA.json`

### Stück 117.1 Cordillera Real, Illimani (1 Ziele, 9 Einträge)

- [ ] Illimani (6438 m), 9, `recherche/massiv_97/OBJ_ANDES_CORDILLERA_REAL_ILLIMANI.json`

### Stück 118.1 Cordillera Real, Huayna Potosí (3 Ziele, 7 Einträge)

- [ ] Huayna Potosí (6088 m), 3, `recherche/massiv_97/OBJ_ANDES_CORDILLERA_REAL_HUAYNA_POTOSI.json`
- [ ] Cabeza del Cóndor (5648 m), 2, `recherche/massiv_97/OBJ_ANDES_CORDILLERA_REAL_CABEZA_DEL_CONDOR.json`
- [ ] Pequeño Alpamayo (5370 m), 2, `recherche/massiv_97/OBJ_ANDES_CORDILLERA_REAL_PEQUENO_ALPAMAYO.json`

### Stück 119.1 Cordillera Real, Illampu (2 Ziele, 5 Einträge)

- [ ] Illampu (6368 m), 3, `recherche/massiv_97/OBJ_ANDES_CORDILLERA_REAL_ILLAMPU.json`
- [ ] Ancohuma (6427 m), 2, `recherche/massiv_97/OBJ_ANDES_CORDILLERA_REAL_ANCOHUMA.json`

## Block M19 Afrika und Nahost (Phase 3: 14 Stücke, 22 Ziele, 59 Einträge)

### Stück 248.1 High Atlas, Jebel Toubkal (2 Ziele, 4 Einträge)

- [ ] Jebel Toubkal (4167 m), 2, `recherche/massiv_200/OBJ_NORTH_AFRICA_HIGH_ATLAS_JEBEL_TOUBKAL.json`
- [ ] Ouanoukrim (4089 m), 2, `recherche/massiv_200/OBJ_NORTH_AFRICA_HIGH_ATLAS_OUANOUKRIM.json`

### Stück 249.1 High Atlas, M'Goun (1 Ziele, 2 Einträge)

- [ ] M'Goun (4071 m), 2, `recherche/massiv_200/OBJ_NORTH_AFRICA_HIGH_ATLAS_M_GOUN.json`

### Stück 290.1 Mount Cameroon (1 Ziele, 2 Einträge)

- [ ] Mount Cameroon (4040 m), 2, `recherche/massiv_236/OBJ_AFRICA_CENTRAL_AFRICA_MOUNT_CAMEROON.json`

### Stück 299.1 Hoggar / Ahaggar (1 Ziele, 1 Einträge)

- [ ] Mount Tahat (2908 m), 1, `recherche/massiv_244/OBJ_AFRICA_SAHARA_MOUNT_TAHAT.json`

### Stück 295.1 Tibesti, Emi Koussi (1 Ziele, 1 Einträge)

- [ ] Emi Koussi (3415 m), 1, `recherche/massiv_241/OBJ_AFRICA_SAHARA_EMI_KOUSSI.json`

### Stück 296.1 Tibesti, Toussidé (1 Ziele, 1 Einträge)

- [ ] Toussidé (3315 m), 1, `recherche/massiv_241/OBJ_AFRICA_SAHARA_TOUSSIDE.json`

### Stück 227.1 Mulanje Massif (1 Ziele, 15 Einträge)

- [ ] Chambe Peak (2557 m), 15, `recherche/massiv_184/OBJ_SOUTHERN_AFRICA_MULANJE_MASSIF_CHAMBE_PEAK.json`

### Stück 303.1 Virunga (1 Ziele, 1 Einträge)

- [ ] Mount Karisimbi (4507 m), 1, `recherche/massiv_250/OBJ_EAST_AFRICA_VIRUNGA_MOUNT_KARISIMBI.json`

### Stück 237.1 Rwenzori (7 Ziele, 13 Einträge)

- [ ] Margherita Peak (5109 m), 2, `recherche/massiv_191/OBJ_EAST_AFRICA_RWENZORI_MARGHERITA_PEAK.json`
- [ ] Mount Speke (4890 m), 2, `recherche/massiv_191/OBJ_EAST_AFRICA_RWENZORI_MOUNT_SPEKE.json`
- [ ] Mount Baker (4844 m), 2, `recherche/massiv_191/OBJ_EAST_AFRICA_RWENZORI_MOUNT_BAKER.json`
- [ ] Mount Emin (4798 m), 2, `recherche/massiv_191/OBJ_AFRICA_EAST_AFRICA_MOUNT_EMIN.json`
- [ ] Mount Gessi (4715 m), 2, `recherche/massiv_191/OBJ_AFRICA_EAST_AFRICA_MOUNT_GESSI.json`
- [ ] Mount Luigi di Savoia (4627 m), 2, `recherche/massiv_191/OBJ_AFRICA_EAST_AFRICA_MOUNT_LUIGI_DI_SAVOIA.json`
- [ ] Alexandra Peak (5091 m), 1, `recherche/massiv_191/OBJ_EAST_AFRICA_RWENZORI_ALEXANDRA_PEAK.json`

### Stück 289.1 Meru Massif (1 Ziele, 2 Einträge)

- [ ] Mount Meru (4566 m), 2, `recherche/massiv_235/OBJ_AFRICA_EAST_AFRICA_MOUNT_MERU.json`

### Stück 210.1 Kilimanjaro (2 Ziele, 10 Einträge)

- [ ] Kilimanjaro (5895 m), 9, `recherche/massiv_171/OBJ_EAST_AFRICA_KILIMANJARO_MASSIF_KILIMANJARO.json`
- [ ] Mawenzi (5149 m), 1, `recherche/massiv_171/OBJ_EAST_AFRICA_KILIMANJARO_MASSIF_MAWENZI.json`

### Stück 257.1 Ndoto Mountains (1 Ziele, 5 Einträge)

- [ ] Mount Poi (2000 m), 5, `recherche/massiv_205/OBJ_EAST_AFRICA_NDOTO_MOUNTAINS_MOUNT_POI.json`

### Stück 281.1 Ethiopian Highlands, Abuna Yosef (1 Ziele, 1 Einträge)

- [ ] Abuna Yosef (4260 m), 1, `recherche/massiv_229/OBJ_AFRICA_ETHIOPIAN_HIGHLANDS_ABUNA_YOSEF.json`

### Stück 282.1 Ethiopian Highlands, Ras Dashen (1 Ziele, 1 Einträge)

- [ ] Ras Dashen (4550 m), 1, `recherche/massiv_229/OBJ_AFRICA_ETHIOPIAN_HIGHLANDS_RAS_DASHEN.json`

## Block M20 Antarktis (Phase 3: 11 Stücke, 21 Ziele, 34 Einträge)

### Stück 284.1 Heritage Range (1 Ziele, 2 Einträge)

- [ ] Mount Bursik (2500 m), 2, `recherche/massiv_231/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_BURSIK.json`

### Stück 208.1 Sentinel Range (7 Ziele, 15 Einträge)

- [ ] Vinson Massif (4892 m), 5, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_VINSON_MASSIF.json`
- [ ] Mount Tyree (4852 m), 2, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_TYREE.json`
- [ ] Mount Shinn (4661 m), 1, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_SHINN.json`
- [ ] Mount Epperly (4359 m), 1, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_EPPERLY.json`
- [ ] Mount Gardner (4587 m), 2, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_GARDNER.json`
- [ ] Mount Craddock (4368 m), 2, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_CRADDOCK.json`
- [ ] Mount Ostenso (4180 m), 2, `recherche/massiv_169/OBJ_ANTARCTICA_ELLSWORTH_MOUNTAINS_MOUNT_OSTENSO.json`

### Stück 269.1 Antarctic Peninsula (2 Ziele, 3 Einträge)

- [ ] Mount Français (2760 m), 1, `recherche/massiv_218/OBJ_ANTARCTICA_ANTARCTIC_PENINSULA_MOUNT_FRANCAIS.json`
- [ ] Mount William (1600 m), 2, `recherche/massiv_218/OBJ_ANTARCTICA_ANTARCTIC_PENINSULA_MOUNT_WILLIAM.json`

### Stück 247.1 Fenriskjeften (4 Ziele, 6 Einträge)

- [ ] Ulvetanna (2931 m), 2, `recherche/massiv_199/OBJ_ANTARCTICA_QUEEN_MAUD_LAND_ULVETANNA.json`
- [ ] Holtanna (2650 m), 2, `recherche/massiv_199/OBJ_ANTARCTICA_QUEEN_MAUD_LAND_HOLTANNA.json`
- [ ] Kinntanna (2724 m), 1, `recherche/massiv_199/OBJ_ANTARCTICA_QUEEN_MAUD_LAND_KINNTANNA.json`
- [ ] Fenriskjeften (2401 m), 1, `recherche/massiv_199/OBJ_ANTARCTICA_QUEEN_MAUD_LAND_FENRISKJEFTEN.json`

### Stück 300.1 Humboldt Mountains (1 Ziele, 1 Einträge)

- [ ] Humboldt Mountains objectives (2801 m), 1, `recherche/massiv_245/OBJ_ANTARCTICA_QUEEN_MAUD_LAND_HUMBOLDT_MOUNTAINS_OBJECTIVES.json`

### Stück 293.1 Queen Alexandra Range, Mount Kirkpatrick (1 Ziele, 1 Einträge)

- [ ] Mount Kirkpatrick (4528 m), 1, `recherche/massiv_239/OBJ_ANTARCTICA_TRANSANTARCTIC_MOUNTAINS_MOUNT_KIRKPATRICK.json`

### Stück 301.1 Royal Society Range (1 Ziele, 1 Einträge)

- [ ] Mount Lister (4025 m), 1, `recherche/massiv_246/OBJ_ANTARCTICA_TRANSANTARCTIC_MOUNTAINS_MOUNT_LISTER.json`

### Stück 274.1 Ross Island, Mount Erebus (1 Ziele, 2 Einträge)

- [ ] Mount Erebus (3794 m), 2, `recherche/massiv_223/OBJ_ANTARCTICA_TRANSANTARCTIC_MOUNTAINS_MOUNT_EREBUS.json`

### Stück 294.1 Queen Alexandra Range, Mount Elizabeth (1 Ziele, 1 Einträge)

- [ ] Mount Elizabeth (4480 m), 1, `recherche/massiv_239/OBJ_ANTARCTICA_TRANSANTARCTIC_MOUNTAINS_MOUNT_ELIZABETH.json`

### Stück 275.1 Ross Island, Mount Terror (1 Ziele, 1 Einträge)

- [ ] Mount Terror (3262 m), 1, `recherche/massiv_223/OBJ_ANTARCTICA_TRANSANTARCTIC_MOUNTAINS_MOUNT_TERROR.json`

### Stück 298.1 Admiralty Mountains (1 Ziele, 1 Einträge)

- [ ] Mount Minto (4163 m), 1, `recherche/massiv_243/OBJ_ANTARCTICA_TRANSANTARCTIC_MOUNTAINS_MOUNT_MINTO.json`

## Block M21 Asien 1 (Phase 3: 10 Stücke, 28 Ziele, 78 Einträge)

### Stück 221.1 Central Hindu Kush, Koh-e-Ka-Safed (11 Ziele, 17 Einträge)

- [ ] Koh-e-Ka-Safed (6192 m), 3, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_E_KA_SAFED.json`
- [ ] Koh-i-Chrebek (6290 m), 2, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_CHREBEK.json`
- [ ] Koh-i-Tundy Shagai Shah (6121 m), 2, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_TUNDY_SHAGAI_SHAH.json`
- [ ] Koh-i-Parshui (6010 m), 2, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_PARSHUI.json`
- [ ] Mir Samir (5809 m), 2, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_MIR_SAMIR.json`
- [ ] Koh-i-Marchech (6450 m), 1, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_MARCHECH.json`
- [ ] Koh-i-Mondi (6234 m), 1, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_MONDI.json`
- [ ] Shakh-i-Khabud (6190 m), 1, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_SHAKH_I_KHABUD.json`
- [ ] Koh-i-Sisgeikh (6130 m), 1, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_SISGEIKH.json`
- [ ] Koh-i-Jumi (6000 m), 1, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_JUMI.json`
- [ ] Koh-i-Askival (5870 m), 1, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_I_ASKIVAL.json`

### Stück 222.1 Central Hindu Kush, Koh-e Bandaka (1 Ziele, 3 Einträge)

- [ ] Koh-e Bandaka (6843 m), 3, `recherche/massiv_180/OBJ_HINDU_KUSH_CENTRAL_HINDU_KUSH_KOH_E_BANDAKA.json`

### Stück 199.1 Pamir-Alai (2 Ziele, 23 Einträge)

- [ ] Rocky Ak-Su (5217 m), 14, `recherche/massiv_165/OBJ_CENTRAL_ASIA_PAMIR_ALAI_ROCKY_AK_SU.json`
- [ ] Pik Slesova (4240 m), 9, `recherche/massiv_165/OBJ_CENTRAL_ASIA_PAMIR_ALAI_PIK_SLESOVA.json`

### Stück 262.1 Gurans Himal, Saipal (1 Ziele, 2 Einträge)

- [ ] Saipal (7031 m), 2, `recherche/massiv_209/OBJ_HIMALAYA_GURANS_HIMAL_SAIPAL.json`

### Stück 261.1 Gurans Himal, Api (1 Ziele, 2 Einträge)

- [ ] Api (7132 m), 2, `recherche/massiv_209/OBJ_HIMALAYA_GURANS_HIMAL_API.json`

### Stück 291.1 Nalakankar Himal (1 Ziele, 2 Einträge)

- [ ] Gurla Mandhata (7694 m), 2, `recherche/massiv_237/OBJ_HIMALAYA_TIBET_HIMALAYA_GURLA_MANDHATA.json`

### Stück 272.1 Gangdise / Kailash Range (1 Ziele, 3 Einträge)

- [ ] Mount Kailash (6638 m), 3, `recherche/massiv_220/OBJ_HIMALAYA_TIBET_HIMALAYA_MOUNT_KAILASH.json`

### Stück 2.5 Siachen Muztagh, Rimo I (1 Ziele, 5 Einträge)

- [ ] Rimo I (7385 m), 5, `recherche/massiv_186/OBJ_KARAKORAM_SIACHEN_MUZTAGH_RIMO_I.json`

### Stück 2.3 Masherbrum Mountains, K7 (2 Ziele, 10 Einträge)

- [ ] K7 (6934 m), 6, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_K7.json`
- [ ] K6 (7282 m), 4, `recherche/massiv_167/OBJ_KARAKORAM_MASHERBRUM_MOUNTAINS_K6.json`

### Stück 2.4 Siachen Muztagh, Saltoro Kangri (7 Ziele, 11 Einträge)

- [ ] Saltoro Kangri (7742 m), 2, `recherche/massiv_186/OBJ_KARAKORAM_SIACHEN_MUZTAGH_SALTORO_KANGRI.json`
- [ ] Teram Kangri I (7462 m), 2, `recherche/massiv_186/OBJ_KARAKORAM_SIACHEN_MUZTAGH_TERAM_KANGRI_I.json`
- [ ] Sherpi Kangri I (7380 m), 2, `recherche/massiv_214/OBJ_KARAKORAM_SALTORO_MOUNTAINS_SHERPI_KANGRI_I.json`
- [ ] Apsarasas Kangri I (7245 m), 2, `recherche/massiv_186/OBJ_KARAKORAM_SIACHEN_MUZTAGH_APSARASAS_KANGRI_I.json`
- [ ] K12 (7428 m), 1, `recherche/massiv_214/OBJ_KARAKORAM_SALTORO_MOUNTAINS_K12.json`
- [ ] Ghent Kangri I (7401 m), 1, `recherche/massiv_214/OBJ_KARAKORAM_SALTORO_MOUNTAINS_GHENT_KANGRI_I.json`
- [ ] Singhi Kangri (7202 m), 1, `recherche/massiv_186/OBJ_KARAKORAM_SIACHEN_MUZTAGH_SINGHI_KANGRI.json`

## Block M22 Asien 2 (Phase 3: 2 Stücke, 10 Ziele, 36 Einträge)

### Stück 207.1 Panmah Muztagh (4 Ziele, 19 Einträge)

- [ ] Baintha Brakk (7285 m), 8, `recherche/massiv_168/OBJ_KARAKORAM_PANMAH_MUZTAGH_BAINTHA_BRAKK.json`
- [ ] Latok I (7145 m), 6, `recherche/massiv_168/OBJ_KARAKORAM_PANMAH_MUZTAGH_LATOK_I.json`
- [ ] Latok II (7108 m), 3, `recherche/massiv_168/OBJ_KARAKORAM_PANMAH_MUZTAGH_LATOK_II.json`
- [ ] Latok III (6949 m), 2, `recherche/massiv_168/OBJ_KARAKORAM_PANMAH_MUZTAGH_LATOK_III.json`

### Stück 134.2 Hispar Muztagh, Kunyang Chhish (6 Ziele, 17 Einträge)

- [ ] Kunyang Chhish (7852 m), 7, `recherche/massiv_182/OBJ_KARAKORAM_HISPAR_MUZTAGH_KUNYANG_CHHISH.json`
- [ ] Distaghil Sar (7885 m), 3, `recherche/massiv_182/OBJ_KARAKORAM_HISPAR_MUZTAGH_DISTAGHIL_SAR.json`
- [ ] Kanjut Sar (7760 m), 2, `recherche/massiv_182/OBJ_KARAKORAM_HISPAR_MUZTAGH_KANJUT_SAR.json`
- [ ] Trivor (7577 m), 2, `recherche/massiv_182/OBJ_KARAKORAM_HISPAR_MUZTAGH_TRIVOR.json`
- [ ] Yukshin Gardan Sar (7530 m), 2, `recherche/massiv_182/OBJ_KARAKORAM_HISPAR_MUZTAGH_YUKSHIN_GARDAN_SAR.json`
- [ ] Momhil Sar (7343 m), 1, `recherche/massiv_182/OBJ_KARAKORAM_HISPAR_MUZTAGH_MOMHIL_SAR.json`

## Block M23 Asien 3 (Phase 3: 8 Stücke, 32 Ziele, 63 Einträge)

### Stück 219.1 High Hindu Kush, Noshaq (21 Ziele, 37 Einträge)

- [ ] Noshaq (7492 m), 4, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_NOSHAQ.json`
- [ ] Tirich Mir (7708 m), 3, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_TIRICH_MIR.json`
- [ ] Saraghrar (7349 m), 3, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_SARAGHRAR.json`
- [ ] Lunkho-i-Dosare (6901 m), 3, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_LUNKHO_I_DOSARE.json`
- [ ] Koh-i-Kishmi Khan (6745 m), 3, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_I_KISHMI_KHAN.json`
- [ ] Istor-o-Nal (7403 m), 2, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_ISTOR_O_NAL.json`
- [ ] Lunkho-i-Hawar (6895 m), 2, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_LUNKHO_I_HAWAR.json`
- [ ] Shingeik Zom (7291 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_SHINGEIK_ZOM.json`
- [ ] Darban Zom (7219 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_DARBAN_ZOM.json`
- [ ] Koh-e-Tez (7015 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_E_TEZ.json`
- [ ] Koh-i-Hevad (6849 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_I_HEVAD.json`
- [ ] Gumbaz-e-Safed (6800 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_GUMBAZ_E_SAFED.json`
- [ ] Koh-i-Mandaras (6629 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_I_MANDARAS.json`
- [ ] Koh-i-Warg (6500 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_I_WARG.json`
- [ ] Koh-i-Spurditsch (6300 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_I_SPURDITSCH.json`
- [ ] Langar Zom (7140 m), 3, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_LANGAR_ZOM.json`
- [ ] Udren Zom (7108 m), 2, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_UDREN_ZOM.json`
- [ ] Shakawr (7084 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_SHAKAWR.json`
- [ ] Urgent (7038 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_URGENT.json`
- [ ] Akher Chioh (7020 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_AKHER_CHIOH.json`
- [ ] Koh-i-Nadir Shah (6814 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_KOH_I_NADIR_SHAH.json`

### Stück 220.1 High Hindu Kush, Baba Tangi (1 Ziele, 1 Einträge)

- [ ] Baba Tangi (6516 m), 1, `recherche/massiv_179/OBJ_HINDU_KUSH_HIGH_HINDU_KUSH_BABA_TANGI.json`

### Stück 259.1 Shakhdara Range (2 Ziele, 5 Einträge)

- [ ] Karl Marx Peak (6726 m), 3, `recherche/massiv_207/OBJ_PAMIR_SHAKHDARA_RANGE_KARL_MARX_PEAK.json`
- [ ] Engels Peak (6510 m), 2, `recherche/massiv_207/OBJ_PAMIR_SHAKHDARA_RANGE_ENGELS_PEAK.json`

### Stück 251.1 Kongur Shan, Muztagh Ata (1 Ziele, 2 Einträge)

- [ ] Muztagh Ata (7546 m), 2, `recherche/massiv_201/OBJ_PAMIR_KONGUR_SHAN_MUZTAGH_ATA.json`

### Stück 268.1 Yazgulem Range (1 Ziele, 4 Einträge)

- [ ] Independence Peak (6940 m), 4, `recherche/massiv_217/OBJ_PAMIR_YAZGULEM_RANGE_INDEPENDENCE_PEAK.json`

### Stück 250.1 Kongur Tagh (2 Ziele, 4 Einträge)

- [ ] Kongur Tagh (7649 m), 2, `recherche/massiv_201/OBJ_PAMIR_KONGUR_SHAN_KONGUR_TAGH.json`
- [ ] Kongur Tiube (7530 m), 2, `recherche/massiv_201/OBJ_PAMIR_KONGUR_SHAN_KONGUR_TIUBE.json`

### Stück 245.1 Academy of Sciences Range (3 Ziele, 6 Einträge)

- [ ] Ismoil Somoni Peak (7495 m), 3, `recherche/massiv_197/OBJ_PAMIR_ACADEMY_OF_SCIENCES_RANGE_ISMOIL_SOMONI_PEAK.json`
- [ ] Peak Ozodi (7105 m), 2, `recherche/massiv_197/OBJ_PAMIR_ACADEMY_OF_SCIENCES_RANGE_PEAK_OZODI.json`
- [ ] Mount Garmo (6595 m), 1, `recherche/massiv_197/OBJ_PAMIR_ACADEMY_OF_SCIENCES_RANGE_MOUNT_GARMO.json`

### Stück 266.1 Trans-Alay Range (1 Ziele, 4 Einträge)

- [ ] Lenin Peak (7134 m), 4, `recherche/massiv_215/OBJ_PAMIR_TRANS_ALAY_RANGE_LENIN_PEAK.json`

## Block M24 Asien 4 und Europa (Phase 3: 14 Stücke, 27 Ziele, 59 Einträge)

### Stück 239.1 Western Kokshaal-Too (3 Ziele, 9 Einträge)

- [ ] Dankova Peak (5982 m), 3, `recherche/massiv_193/OBJ_TIEN_SHAN_WESTERN_KOKSHAAL_TOO_DANKOVA_PEAK.json`
- [ ] Kyzyl Asker (5842 m), 3, `recherche/massiv_193/OBJ_TIEN_SHAN_WESTERN_KOKSHAAL_TOO_KYZYL_ASKER.json`
- [ ] Pik Sabor (4850 m), 3, `recherche/massiv_193/OBJ_TIEN_SHAN_WESTERN_KOKSHAAL_TOO_PIK_SABOR.json`

### Stück 243.1 Bhutan Himalaya, Jomolhari (2 Ziele, 4 Einträge)

- [ ] Jomolhari (7326 m), 2, `recherche/massiv_195/OBJ_HIMALAYA_BHUTAN_HIMALAYA_JOMOLHARI.json`
- [ ] Jitchu Drake (6662 m), 2, `recherche/massiv_195/OBJ_HIMALAYA_BHUTAN_HIMALAYA_JITCHU_DRAKE.json`

### Stück 242.1 Bhutan Himalaya, Gangkhar Puensum (2 Ziele, 4 Einträge)

- [ ] Gangkhar Puensum (7570 m), 2, `recherche/massiv_195/OBJ_HIMALAYA_BHUTAN_HIMALAYA_GANGKHAR_PUENSUM.json`
- [ ] Kula Kangri (7538 m), 2, `recherche/massiv_195/OBJ_HIMALAYA_BHUTAN_HIMALAYA_KULA_KANGRI.json`

### Stück 288.1 Labuche / Lapche Kang Group (1 Ziele, 2 Einträge)

- [ ] Lapche Kang I (7367 m), 2, `recherche/massiv_234/OBJ_HIMALAYA_TIBET_HIMALAYA_LAPCHE_KANG_I.json`

### Stück 238.1 Ganesh und Sringi (6 Ziele, 12 Einträge)

- [ ] Yangra (7422 m), 2, `recherche/massiv_192/OBJ_HIMALAYA_GANESH_HIMAL_YANGRA.json`
- [ ] Chamar (7165 m), 2, `recherche/massiv_240/OBJ_HIMALAYA_SRINGI_HIMAL_CHAMAR.json`
- [ ] Ganesh II (7118 m), 2, `recherche/massiv_192/OBJ_HIMALAYA_GANESH_HIMAL_GANESH_II.json`
- [ ] Pabil (7104 m), 2, `recherche/massiv_192/OBJ_HIMALAYA_GANESH_HIMAL_PABIL.json`
- [ ] Salasungo (7043 m), 2, `recherche/massiv_192/OBJ_HIMALAYA_GANESH_HIMAL_SALASUNGO.json`
- [ ] Paldor (5896 m), 2, `recherche/massiv_192/OBJ_HIMALAYA_GANESH_HIMAL_PALDOR.json`

### Stück 292.1 Namcha Barwa Himal (1 Ziele, 2 Einträge)

- [ ] Namcha Barwa (7782 m), 2, `recherche/massiv_238/OBJ_HIMALAYA_TIBET_HIMALAYA_NAMCHA_BARWA.json`

### Stück 255.1 Altai, Khüiten Peak (1 Ziele, 2 Einträge)

- [ ] Khüiten Peak (4374 m), 2, `recherche/massiv_203/OBJ_CENTRAL_ASIA_ALTAI_KHUITEN_PEAK.json`

### Stück 254.1 Altai, Belukha (1 Ziele, 3 Einträge)

- [ ] Belukha (4506 m), 3, `recherche/massiv_203/OBJ_CENTRAL_ASIA_ALTAI_BELUKHA.json`

### Stück 297.1 Yulong Snow Mountains (1 Ziele, 2 Einträge)

- [ ] Yulong Xueshan (5596 m), 2, `recherche/massiv_242/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_YULONG_XUESHAN.json`

### Stück 263.1 Meili Snow Mountains (3 Ziele, 4 Einträge)

- [ ] Kawagebo (6740 m), 2, `recherche/massiv_211/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_KAWAGEBO.json`
- [ ] Cogar Lakpa (6516 m), 1, `recherche/massiv_211/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_COGAR_LAKPA.json`
- [ ] Mianzimu (6054 m), 1, `recherche/massiv_211/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_MIANZIMU.json`

### Stück 285.1 Huangshan Massif (1 Ziele, 2 Einträge)

- [ ] Lotus Peak (1864 m), 2, `recherche/massiv_232/OBJ_EAST_ASIA_OCEANIA_CHINA_OUTSIDE_HIMALAYA_LOTUS_PEAK.json`

### Stück 264.1 Olympus Massif (1 Ziele, 4 Einträge)

- [ ] Mount Olympus (Mytikas) (2918 m), 4, `recherche/massiv_212/OBJ_EUROPE_OUTSIDE_ALPS_OLYMPUS_MASSIF_MOUNT_OLYMPUS_MYTIKAS.json`

### Stück 258.1 Pirin (2 Ziele, 5 Einträge)

- [ ] Sinanitsa (2516 m), 1, `recherche/massiv_206/OBJ_EUROPE_OUTSIDE_ALPS_PIRIN_SINANITSA.json`
- [ ] Vihren (2914 m), 4, `recherche/massiv_206/OBJ_EUROPE_OUTSIDE_ALPS_PIRIN_VIHREN.json`

### Stück 265.1 Rila (2 Ziele, 4 Einträge)

- [ ] Malyovitsa (2729 m), 1, `recherche/massiv_213/OBJ_EUROPE_OUTSIDE_ALPS_RILA_MALYOVITSA.json`
- [ ] Musala (2925 m), 3, `recherche/massiv_213/OBJ_EUROPE_OUTSIDE_ALPS_RILA_MUSALA.json`

## Block M25 Nordamerika und Arktis 1 (Phase 3: 16 Stücke, 30 Ziele, 104 Einträge)

### Stück 267.1 Wrangell Mountains (2 Ziele, 4 Einträge)

- [ ] Mount Sanford (4949 m), 2, `recherche/massiv_216/OBJ_ALASKA_YUKON_WRANGELL_MOUNTAINS_MOUNT_SANFORD.json`
- [ ] Mount Wrangell (4317 m), 2, `recherche/massiv_216/OBJ_ALASKA_YUKON_WRANGELL_MOUNTAINS_MOUNT_WRANGELL.json`

### Stück 201.1 Saint Elias Mountains, Mount Fairweather (2 Ziele, 9 Einträge)

- [ ] Mount Fairweather (4671 m), 7, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_FAIRWEATHER.json`
- [ ] Mount Quincy Adams (4150 m), 2, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_QUINCY_ADAMS.json`

### Stück 202.1 Saint Elias Mountains, Mount Saint Elias (1 Ziele, 5 Einträge)

- [ ] Mount Saint Elias (5489 m), 5, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_SAINT_ELIAS.json`

### Stück 206.1 Saint Elias Mountains, Mount Vancouver (1 Ziele, 3 Einträge)

- [ ] Mount Vancouver (4812 m), 3, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_VANCOUVER.json`

### Stück 200.1 Saint Elias Mountains, Mount Logan (2 Ziele, 8 Einträge)

- [ ] Mount Logan (5959 m), 5, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_LOGAN.json`
- [ ] King Peak (5173 m), 3, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_KING_PEAK.json`

### Stück 205.1 Saint Elias Mountains, Mount Lucania (3 Ziele, 8 Einträge)

- [ ] Mount Lucania (5226 m), 3, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_LUCANIA.json`
- [ ] Mount Steele (5073 m), 3, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_STEELE.json`
- [ ] Mount Wood (4842 m), 2, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_WOOD.json`

### Stück 204.1 Saint Elias Mountains, Mount Bona (1 Ziele, 3 Einträge)

- [ ] Mount Bona (5005 m), 3, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_BONA.json`

### Stück 203.1 Saint Elias Mountains, Mount Blackburn (1 Ziele, 3 Einträge)

- [ ] Mount Blackburn (4996 m), 3, `recherche/massiv_166/OBJ_ALASKA_YUKON_SAINT_ELIAS_MOUNTAINS_MOUNT_BLACKBURN.json`

### Stück 260.1 California Cascades (1 Ziele, 4 Einträge)

- [ ] Mount Shasta (4322 m), 4, `recherche/massiv_208/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CASCADE_RANGE_MOUNT_SHASTA.json`

### Stück 273.1 Olympic Mountains (1 Ziele, 3 Einträge)

- [ ] Mount Olympus (2429 m), 3, `recherche/massiv_222/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_OLYMPIC_MOUNTAINS_MOUNT_OLYMPUS.json`

### Stück 226.1 Waddington Range (4 Ziele, 17 Einträge)

- [ ] Mount Waddington (4019 m), 5, `recherche/massiv_183/OBJ_ALASKA_YUKON_COAST_MOUNTAINS_MOUNT_WADDINGTON.json`
- [ ] Mount Combatant (3762 m), 5, `recherche/massiv_183/OBJ_ALASKA_YUKON_COAST_MOUNTAINS_MOUNT_COMBATANT.json`
- [ ] Mount Tiedemann (3838 m), 5, `recherche/massiv_183/OBJ_ALASKA_YUKON_COAST_MOUNTAINS_MOUNT_TIEDEMANN.json`
- [ ] Serra Peaks (3642 m), 2, `recherche/massiv_183/OBJ_ALASKA_YUKON_COAST_MOUNTAINS_SERRA_PEAKS.json`

### Stück 218.1 Mackenzie Mountains (1 Ziele, 2 Einträge)

- [ ] Lotus Flower Tower (2570 m), 2, `recherche/massiv_178/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_MACKENZIE_MOUNTAINS_LOTUS_FLOWER_TOWER.json`

### Stück 278.1 Zion Canyon (2 Ziele, 3 Einträge)

- [ ] Angels Landing (1765 m), 2, `recherche/massiv_226/OBJ_NORTH_AMERICA_COLORADO_PLATEAU_ZION_ANGELS_LANDING.json`
- [ ] Great White Throne (2063 m), 1, `recherche/massiv_226/OBJ_NORTH_AMERICA_COLORADO_PLATEAU_ZION_GREAT_WHITE_THRONE.json`

### Stück 235.1 Wind River Range, Wolf’s Head (4 Ziele, 9 Einträge)

- [ ] Wolf’s Head (3703 m), 3, `recherche/massiv_188/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_WOLF_S_HEAD.json`
- [ ] Mount Hooker (3860 m), 2, `recherche/massiv_188/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_MOUNT_HOOKER.json`
- [ ] Monolith Peak (3718 m), 2, `recherche/massiv_188/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_MONOLITH_PEAK.json`
- [ ] Pingora Peak (3610 m), 2, `recherche/massiv_188/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_PINGORA_PEAK.json`

### Stück 236.1 Wind River Range, Gannett Peak (1 Ziele, 3 Einträge)

- [ ] Gannett Peak (4209 m), 3, `recherche/massiv_188/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_GANNETT_PEAK.json`

### Stück 198.1 Bugaboos (3 Ziele, 20 Einträge)

- [ ] Snowpatch Spire (3084 m), 9, `recherche/massiv_164/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_SNOWPATCH_SPIRE.json`
- [ ] Howser Spire (3412 m), 6, `recherche/massiv_164/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_HOWSER_SPIRE.json`
- [ ] Bugaboo Spire (3204 m), 5, `recherche/massiv_164/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_CANADIAN_ROCKIES_BUGABOO_SPIRE.json`

## Block M26 Nordamerika und Arktis 2 und Ozeanien (Phase 3: 23 Stücke, 34 Ziele, 74 Einträge)

### Stück 215.1 Selkirk Mountains (1 Ziele, 4 Einträge)

- [ ] Mount Sir Donald (3284 m), 4, `recherche/massiv_175/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SELKIRK_MOUNTAINS_MOUNT_SIR_DONALD.json`

### Stück 229.1 Central Mexican Volcanoes, Pico de Orizaba (1 Ziele, 3 Einträge)

- [ ] Pico de Orizaba (5636 m), 3, `recherche/massiv_185/OBJ_MEXICO_CENTRAL_AMERICA_TRANS_MEXICAN_VOLCANIC_BELT_PICO_DE_ORIZABA.json`

### Stück 228.1 Central Mexican Volcanoes, Popocatépetl (2 Ziele, 6 Einträge)

- [ ] Popocatépetl (5426 m), 3, `recherche/massiv_185/OBJ_MEXICO_CENTRAL_AMERICA_TRANS_MEXICAN_VOLCANIC_BELT_POPOCATEPETL.json`
- [ ] Iztaccíhuatl (5230 m), 3, `recherche/massiv_185/OBJ_MEXICO_CENTRAL_AMERICA_TRANS_MEXICAN_VOLCANIC_BELT_IZTACCIHUATL.json`

### Stück 230.1 Central Mexican Volcanoes, Nevado de Toluca (1 Ziele, 3 Einträge)

- [ ] Nevado de Toluca (4680 m), 3, `recherche/massiv_185/OBJ_MEXICO_CENTRAL_AMERICA_TRANS_MEXICAN_VOLCANIC_BELT_NEVADO_DE_TOLUCA.json`

### Stück 231.1 Central Mexican Volcanoes, La Malinche (1 Ziele, 2 Einträge)

- [ ] La Malinche (4461 m), 2, `recherche/massiv_185/OBJ_MEXICO_CENTRAL_AMERICA_TRANS_MEXICAN_VOLCANIC_BELT_LA_MALINCHE.json`

### Stück 279.1 Colima Volcanic Complex (1 Ziele, 2 Einträge)

- [ ] Nevado de Colima (4260 m), 2, `recherche/massiv_227/OBJ_MEXICO_CENTRAL_AMERICA_SIERRA_NEVADA_NEVADO_DE_COLIMA.json`

### Stück 256.1 Black Canyon of the Gunnison (2 Ziele, 5 Einträge)

- [ ] Painted Wall, 3, `recherche/massiv_204/OBJ_NORTH_AMERICA_BLACK_CANYON_PAINTED_WALL.json`
- [ ] North Chasm View Wall (2216 m), 2, `recherche/massiv_204/OBJ_NORTH_AMERICA_BLACK_CANYON_NORTH_CHASM_VIEW_WALL.json`

### Stück 276.1 Sawatch Range (1 Ziele, 3 Einträge)

- [ ] Mount of the Holy Cross (4270 m), 3, `recherche/massiv_224/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_ROCKY_MOUNTAINS_MOUNT_OF_THE_HOLY_CROSS.json`

### Stück 283.1 Guatemalan Highlands (1 Ziele, 2 Einträge)

- [ ] Volcán Tajumulco (4203 m), 2, `recherche/massiv_230/OBJ_MEXICO_CENTRAL_AMERICA_GUATEMALAN_HIGHLANDS_VOLCAN_TAJUMULCO.json`

### Stück 280.1 Costa Rica (1 Ziele, 2 Einträge)

- [ ] Irazú Volcano (3432 m), 2, `recherche/massiv_228/OBJ_MEXICO_CENTRAL_AMERICA_COSTA_RICA_IRAZU_VOLCANO.json`

### Stück 270.1 Ellesmere Island, Barbeau Peak (1 Ziele, 2 Einträge)

- [ ] Barbeau Peak (2616 m), 2, `recherche/massiv_219/OBJ_ARCTIC_ELLESMERE_ISLAND_BARBEAU_PEAK.json`

### Stück 271.1 Ellesmere Island, Commonwealth Mountain (1 Ziele, 1 Einträge)

- [ ] Commonwealth Mountain (2225 m), 1, `recherche/massiv_219/OBJ_ARCTIC_ELLESMERE_ISLAND_COMMONWEALTH_MOUNTAIN.json`

### Stück 209.1 Baffin Island, Auyuittuq (4 Ziele, 15 Einträge)

- [ ] Mount Asgard (2015 m), 10, `recherche/massiv_170/OBJ_ARCTIC_BAFFIN_ISLAND_MOUNT_ASGARD.json`
- [ ] Mount Odin (2147 m), 2, `recherche/massiv_194/OBJ_ARCTIC_BAFFIN_ISLAND_MOUNT_ODIN.json`
- [ ] Mount Thor (1675 m), 2, `recherche/massiv_194/OBJ_ARCTIC_BAFFIN_ISLAND_MOUNT_THOR.json`
- [ ] Mount Tête Blanche (2156 m), 1, `recherche/massiv_194/OBJ_ARCTIC_BAFFIN_ISLAND_MOUNT_TETE_BLANCHE.json`

### Stück 240.1 Baffin Island, Walker Citadel (2 Ziele, 2 Einträge)

- [ ] Walker Citadel (1501 m), 1, `recherche/massiv_194/OBJ_ARCTIC_BAFFIN_ISLAND_WALKER_CITADEL.json`
- [ ] Polar Sun Spire (1401 m), 1, `recherche/massiv_194/OBJ_ARCTIC_BAFFIN_ISLAND_POLAR_SUN_SPIRE.json`

### Stück 241.1 Baffin Island, Scott Island towers (1 Ziele, 1 Einträge)

- [ ] Scott Island towers (1001 m), 1, `recherche/massiv_194/OBJ_ARCTIC_BAFFIN_ISLAND_SCOTT_ISLAND_TOWERS.json`

### Stück 244.1 Südgrönland, Tasermiut (5 Ziele, 8 Einträge)

- [ ] Nalumasortoq (2046 m), 2, `recherche/massiv_196/OBJ_ARCTIC_GREENLAND_NALUMASORTOQ.json`
- [ ] Ulamertorsuaq (1831 m), 2, `recherche/massiv_196/OBJ_ARCTIC_GREENLAND_ULAMERTORSUAQ.json`
- [ ] Ketil (1715 m), 2, `recherche/massiv_196/OBJ_ARCTIC_GREENLAND_KETIL.json`
- [ ] Hermelnbjerg (1912 m), 1, `recherche/massiv_196/OBJ_ARCTIC_GREENLAND_HERMELNBJERG.json`
- [ ] Agdlerussakasit (1751 m), 1, `recherche/massiv_249/OBJ_ARCTIC_GREENLAND_AGDLERUSSAKASIT.json`

### Stück 302.1 Schweizerland (1 Ziele, 1 Einträge)

- [ ] Mont Forel (3377 m), 1, `recherche/massiv_247/OBJ_ARCTIC_GREENLAND_MONT_FOREL.json`

### Stück 304.1 Watkins Range (1 Ziele, 1 Einträge)

- [ ] Gunnbjørn Fjeld (3694 m), 1, `recherche/massiv_251/OBJ_ARCTIC_GREENLAND_GUNNBJ_RN_FJELD.json`

### Stück 277.1 Vatnajökull / Öræfi (1 Ziele, 3 Einträge)

- [ ] Hvannadalshnúkur (2110 m), 3, `recherche/massiv_225/OBJ_EUROPE_OUTSIDE_ALPS_ICELAND_HVANNADALSHNUKUR.json`

### Stück 286.1 Jayawijaya Mountains, Puncak Mandala (1 Ziele, 1 Einträge)

- [ ] Puncak Mandala (4760 m), 1, `recherche/massiv_233/OBJ_EAST_ASIA_OCEANIA_NEW_GUINEA_HIGHLANDS_PUNCAK_MANDALA.json`

### Stück 287.1 Jayawijaya Mountains, Puncak Trikora (1 Ziele, 1 Einträge)

- [ ] Puncak Trikora (4750 m), 1, `recherche/massiv_233/OBJ_EAST_ASIA_OCEANIA_NEW_GUINEA_HIGHLANDS_PUNCAK_TRIKORA.json`

### Stück 216.1 Sudirman Range (2 Ziele, 4 Einträge)

- [ ] Puncak Jaya (4884 m), 3, `recherche/massiv_176/OBJ_EAST_ASIA_OCEANIA_NEW_GUINEA_HIGHLANDS_PUNCAK_JAYA.json`
- [ ] Ngga Pulu (4862 m), 1, `recherche/massiv_176/OBJ_EAST_ASIA_OCEANIA_NEW_GUINEA_HIGHLANDS_NGGA_PULU.json`

### Stück 217.1 Lord Howe Island (1 Ziele, 2 Einträge)

- [ ] Ball's Pyramid (562 m), 2, `recherche/massiv_177/OBJ_EAST_ASIA_OCEANIA_LORD_HOWE_ISLAND_BALLS_PYRAMID.json`

## Block M27 Südamerika (Phase 3: 14 Stücke, 25 Ziele, 82 Einträge)

### Stück 234.1 Southern Patagonian Icefield, Cerro Mayo (1 Ziele, 2 Einträge)

- [ ] Cerro Mayo (2380 m), 2, `recherche/massiv_187/OBJ_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_CERRO_MAYO.json`

### Stück 232.1 Southern Patagonian Icefield, Cerro Murallón (3 Ziele, 8 Einträge)

- [ ] Cerro Murallón (2656 m), 3, `recherche/massiv_187/OBJ_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_CERRO_MURALLON.json`
- [ ] Cerro Riso Patrón (2550 m), 3, `recherche/massiv_187/OBJ_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_CERRO_RISO_PATRON.json`
- [ ] Cerro Don Bosco (2500 m), 2, `recherche/massiv_187/OBJ_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_CERRO_DON_BOSCO.json`

### Stück 233.1 Southern Patagonian Icefield, Lautaro (1 Ziele, 2 Einträge)

- [ ] Lautaro (3623 m), 2, `recherche/massiv_187/OBJ_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_LAUTARO.json`

### Stück 252.1 Northern Patagonian Icefield, Monte San Lorenzo (1 Ziele, 3 Einträge)

- [ ] Monte San Lorenzo (3706 m), 3, `recherche/massiv_202/OBJ_PATAGONIA_NORTHERN_PATAGONIAN_ICEFIELD_MONTE_SAN_LORENZO.json`

### Stück 253.1 Northern Patagonian Icefield, Monte San Valentín (1 Ziele, 3 Einträge)

- [ ] Monte San Valentín (4058 m), 3, `recherche/massiv_202/OBJ_PATAGONIA_NORTHERN_PATAGONIAN_ICEFIELD_MONTE_SAN_VALENTIN.json`

### Stück 197.1 Cordillera Huayhuash (3 Ziele, 25 Einträge)

- [ ] Siula Grande (6344 m), 10, `recherche/massiv_163/OBJ_ANDES_CORDILLERA_HUAYHUASH_SIULA_GRANDE.json`
- [ ] Jirishanca (6094 m), 10, `recherche/massiv_163/OBJ_ANDES_CORDILLERA_HUAYHUASH_JIRISHANCA.json`
- [ ] Yerupajá (6635 m), 5, `recherche/massiv_163/OBJ_ANDES_CORDILLERA_HUAYHUASH_YERUPAJA.json`

### Stück 213.1 Cordillera Darwin, Monte Italia (1 Ziele, 2 Einträge)

- [ ] Monte Italia (2350 m), 2, `recherche/massiv_172/OBJ_PATAGONIA_CORDILLERA_DARWIN_MONTE_ITALIA.json`

### Stück 212.1 Cordillera Darwin, Monte Darwin (1 Ziele, 2 Einträge)

- [ ] Monte Darwin (2438 m), 2, `recherche/massiv_172/OBJ_PATAGONIA_CORDILLERA_DARWIN_MONTE_DARWIN.json`

### Stück 211.1 Cordillera Darwin, Monte Sarmiento (1 Ziele, 4 Einträge)

- [ ] Monte Sarmiento (2207 m), 4, `recherche/massiv_172/OBJ_PATAGONIA_CORDILLERA_DARWIN_MONTE_SARMIENTO.json`

### Stück 225.1 Central Volcanic Zone, Monte Pissis (2 Ziele, 5 Einträge)

- [ ] Monte Pissis (6793 m), 3, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_MONTE_PISSIS.json`
- [ ] Cerro Bonete Chico (6759 m), 2, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_CERRO_BONETE_CHICO.json`

### Stück 223.1 Central Volcanic Zone, Ojos del Salado (5 Ziele, 11 Einträge)

- [ ] Ojos del Salado (6893 m), 3, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_OJOS_DEL_SALADO.json`
- [ ] Nevado Tres Cruces Sur (6748 m), 2, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_NEVADO_TRES_CRUCES_SUR.json`
- [ ] Incahuasi (6621 m), 2, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_INCAHUASI.json`
- [ ] Cerro El Muerto (6488 m), 2, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_CERRO_EL_MUERTO.json`
- [ ] Cerro San Francisco (6018 m), 2, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_CERRO_SAN_FRANCISCO.json`

### Stück 224.1 Central Volcanic Zone, Llullaillaco (1 Ziele, 2 Einträge)

- [ ] Llullaillaco (6739 m), 2, `recherche/massiv_181/OBJ_ANDES_CENTRAL_VOLCANIC_ZONE_LLULLAILLACO.json`

### Stück 246.1 Cordillera Occidental (3 Ziele, 6 Einträge)

- [ ] Nevado Sajama (6542 m), 2, `recherche/massiv_198/OBJ_ANDES_CORDILLERA_OCCIDENTAL_NEVADO_SAJAMA.json`
- [ ] Parinacota (6348 m), 2, `recherche/massiv_198/OBJ_ANDES_CORDILLERA_OCCIDENTAL_PARINACOTA.json`
- [ ] Pomerape (6282 m), 2, `recherche/massiv_198/OBJ_ANDES_CORDILLERA_OCCIDENTAL_POMERAPE.json`

### Stück 214.1 Guiana Highlands (1 Ziele, 7 Einträge)

- [ ] Mount Roraima (2810 m), 7, `recherche/massiv_173/OBJ_SOUTH_AMERICA_GUIANA_HIGHLANDS_MOUNT_RORAIMA.json`
