# Liste der Recherche für die Abenteuer (Block L)

Erzeugt am 21.12.2026 aus `daten/massivliste.json` und `daten/routen.json`. 21 Abenteuer nach P46 und P331. Fram und Transglobe sind gestrichen. Die Varianten allein oder ohne Unterstützung am Süd- und Nordpol und quer durch die Antarktis stehen in der Massivliste mit `doppelt_von` und gehören zu ihrem Abenteuer. Die Zahl ist die Zahl der Einträge in `daten/routen.json`.

Jedes Abenteuer hat genau eine Route (P46). Stehen in `daten/routen.json` zwei Einträge, ist einer die Route und der andere eine Variante oder ein Stil. Dann die üblichste Strecke als Route nehmen und den Rest unter `varianten` vermerken. Was je Abenteuer recherchiert wird und wie die Datei aussieht, steht am Ende von `recherche/FORMAT_RECHERCHE.md` unter „Abenteuer (P331)“. Geprüft wird mit `python3 recherche/pruefen_abenteuer.py <datei>`.

- [x] Ski to the South Pole, 2, `recherche/abenteuer/ADV_ANTARCTICA_SOUTH_POLE_SKI_TO_THE_SOUTH_POLE.json`. Die Varianten allein oder ohne Unterstützung sind Stile auf derselben Route, keine eigenen Abenteuer. Ihre Einträge aus `daten/routen.json` gehören hierher, vor allem für die Rekorde.
- [ ] Southern Patagonian Icefield Crossing (neu recherchieren, Querung vom Fiordo Calvo zum Lago Argentino wie Tilman 1955/56, entschieden am 24.12.2026), 1, `recherche/abenteuer/ADV_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_SOUTHERN_PATAGONIAN_ICEFIELD_CROSSING.json`.
- [x] Full North-South Patagonian Icefield Traverse, 1, `recherche/abenteuer/ADV_PATAGONIA_SOUTHERN_PATAGONIAN_ICEFIELD_FULL_NORTH_SOUTH_PATAGONIAN_ICEFIELD_TRAVERSE.json`.
- [x] Alaska-Yukon Wilderness Traverse, 1, `recherche/abenteuer/ADV_NORTH_AMERICA_ALASKA_YUKON_ALASKA_YUKON_WILDERNESS_TRAVERSE.json`.
- [x] Ski to the North Pole, 3, `recherche/abenteuer/ADV_ARCTIC_NORTH_POLE_SKI_TO_THE_NORTH_POLE.json`. Die Varianten allein oder ohne Unterstützung sind Stile auf derselben Route, keine eigenen Abenteuer. Ihre Einträge aus `daten/routen.json` gehören hierher, vor allem für die Rekorde.
- [x] Sahara Desert Traverse, 2, `recherche/abenteuer/ADV_AFRICA_SAHARA_SAHARA_DESERT_TRAVERSE.json`.
- [x] Sahara West-East Crossing, 1, `recherche/abenteuer/ADV_AFRICA_SAHARA_SAHARA_WEST_EAST_CROSSING.json`.
- [x] Amazon Jungle Traverse, 1, `recherche/abenteuer/ADV_SOUTH_AMERICA_AMAZON_BASIN_AMAZON_JUNGLE_TRAVERSE.json`.
- [x] Amazon Source-to-Sea Expedition, 1, `recherche/abenteuer/ADV_SOUTH_AMERICA_AMAZON_BASIN_AMAZON_SOURCE_TO_SEA_EXPEDITION.json`.
- [x] Grand Canyon Rim-to-Rim-to-Rim, 2, `recherche/abenteuer/ADV_NORTH_AMERICA_GRAND_CANYON_GRAND_CANYON_RIM_TO_RIM_TO_RIM.json`.
- [x] Greenland East-West Crossing, 1, `recherche/abenteuer/ADV_ARCTIC_GREENLAND_ICE_SHEET_GREENLAND_EAST_WEST_CROSSING.json`.
- [x] Greenland Longitudinal Crossing, 1, `recherche/abenteuer/ADV_ARCTIC_GREENLAND_ICE_SHEET_GREENLAND_LONGITUDINAL_CROSSING.json`.
- [x] Jostedalsbreen Traverse, 2, `recherche/abenteuer/ADV_EUROPE_EUROPEAN_GLACIERS_JOSTEDALSBREEN_TRAVERSE.json`.
- [x] Northern Patagonian Icefield Crossing, 2, `recherche/abenteuer/ADV_PATAGONIA_NORTHERN_PATAGONIAN_ICEFIELD_NORTHERN_PATAGONIAN_ICEFIELD_CROSSING.json`.
- [x] Antarctica Transcontinental Crossing, 2, `recherche/abenteuer/ADV_ANTARCTICA_CONTINENTAL_TRAVERSE_ANTARCTICA_TRANSCONTINENTAL_CROSSING.json`. Die Varianten allein oder ohne Unterstützung sind Stile auf derselben Route, keine eigenen Abenteuer. Ihre Einträge aus `daten/routen.json` gehören hierher, vor allem für die Rekorde.
- [x] Gobi Longitudinal Crossing, 1, `recherche/abenteuer/ADV_ASIA_GOBI_GOBI_LONGITUDINAL_CROSSING.json`.
- [x] Shackleton Endurance Escape Recreation, 1, `recherche/abenteuer/ADV_GLOBAL_HISTORIC_EXPEDITION_RECREATION_SHACKLETON_ENDURANCE_ESCAPE_RECREATION.json`. Nur die Überquerung von Südgeorgien zu Fuß, die Bootsfahrt ist die Anreise (P331).
- [x] South Island Alpine Traverse, 1, `recherche/abenteuer/ADV_OCEANIA_NEW_ZEALAND_SOUTH_ISLAND_ALPINE_TRAVERSE.json`.
- [x] Taklamakan Desert Crossing, 1, `recherche/abenteuer/ADV_ASIA_TAKLAMAKAN_TAKLAMAKAN_DESERT_CROSSING.json`.
- [x] Thar Desert Crossing, 1, `recherche/abenteuer/ADV_ASIA_THAR_DESERT_THAR_DESERT_CROSSING.json`.
- [x] Ténéré Crossing, 1, `recherche/abenteuer/ADV_AFRICA_TENERE_TENERE_CROSSING.json`.
