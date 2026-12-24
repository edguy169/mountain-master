# D2 Orte und Wege, Bericht (24.12.2026)

## Was da ist

| Was | Menge | Wo |
|---|---|---|
| Gebirge mit Lage, Land und nächstem Ort | 268 | `daten/orte.json` |
| Häfen und Flugplätze mit Jahr | 28 | `daten/orte.json` |
| Wohnorte | 85 | `daten/orte.json` |
| Bergregionen der Herkunft mit Lage | 164 | `daten/orte.json` |
| Neue Anmärsche | 17 (jetzt 125 Basislager) | `daten/anmarsch.json` |
| Erstes Dorf je Basislager | 125, davon 10 ohne Dorf | `daten/anmarsch.json` |

Die 108 alten Anmärsche sind unverändert, sie haben nur das erste Dorf dazubekommen.

## Wie sicher das ist

| Teil | belegt | abgeleitet | geschätzt |
|---|---|---|---|
| Lage der Gebirge | | 268 (aus unseren Bergdateien) | |
| Häfen und Flugplätze (Jahr) | 12 | | 16 |
| Wohnorte | | | 85 |
| Erstes Dorf | 3 (K2, Kangchenjunga Nord, Nanda Devi) | 60 | 62 |

- **Nächster Ort** bei den Gebirgen ist überall aus Kenntnis eingetragen, nicht nachgeschlagen.
- **Wohnorte** sind bekannte Städte. Die Koordinaten stammen aus Kenntnis.
- **Häfen** haben als Jahr 1900. Das heißt nur, dass es sie bei Spielbeginn schon lange gibt.
- **Flugplätze** mit belegtem Jahr haben oft eine Lage aus Kenntnis. Das steht dann beim Eintrag.
- **Neue Anmärsche** sind fast alle geschätzt. Nur Federation Peak ist belegt.
- **Gehtage zum ersten Dorf** sind meist aus den Entfernungen geschätzt. Bei „abgeleitet“ ist vor allem der Ortsname gesichert.

## Ohne Dorf

Vinson, Erebus, Lister, Minto, Barbeau Peak, Watkins-Berge, Cordillera Darwin, Cirque of the Unclimbables, Ojos del Salado und Westlicher Kokschaal-Too. Bei den letzten vier ist „unbewohnt“ meine Einschätzung.

## Was auffällt

- Für die 17 neuen Gebiete rechnet das Spiel künftig mit einem Anmarsch, wo vorher keiner war. Welche Berge gemeint sind, steht je Eintrag unter `berge`. Der Programmier-Chat sollte darauf achten, dass zum Beispiel der Mount Cook nicht den Anmarsch vom Mount Aspiring bekommt.
- Reine Flugziele in der Antarktis ohne Fußweg (Fenriskjeften, Mount Kirkpatrick) haben keinen neuen Anmarsch.
- Neue Straßen in den neuen Gebieten habe ich nicht nachgesucht, dort gilt durchgehend der Stand von 1963.
- Städte und Gebirge in der Massivliste, die weit auseinander liegende Berge zusammenfassen (Baffin, Rockies, Japan), haben als Lage den wichtigsten Berg.

## Vorschlag

Die geschätzten Koordinaten der Städte lassen sich mit einer freien Ortsliste (GeoNames) auf belegt heben. Dafür müsste ich eine Datei herunterladen, das mache ich nur mit deiner Erlaubnis.
