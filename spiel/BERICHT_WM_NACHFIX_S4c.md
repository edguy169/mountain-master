# Bericht WM-NACHFIX, Chat S4c (Abenteuer, Kindheit, Texte in Anzeigen)

Stand 02.01.2027. Alle 17 Funde der Zeile S4c sind bearbeitet. Keine neuen Zahlen.

| Fund | Was jetzt anders ist | Geprüft |
|---|---|---|
| 5I N22 | In der Kindheit nimmt niemand Tabletten. Der Knopf fehlt, und auch im Kern geht es nicht, für das Kind wie für die Begleiter. Nach dem Start der Karriere geht es wieder | Kindheit in den Französischen Alpen gespielt, mit Medizin im Gepäck |
| 5I N12 | Vor der Route steht der Artikel, „gepackt für die Vaudrin-Route“, „for the Vaudrin Route“. Eigennamen wie The Nose bleiben ohne | feste Prüfung |
| 5I N13 | Zwischen Dauer und „Gepackt ist für“ steht ein Punkt | gelesen, nicht nachgespielt |
| 5I N14 | Alte Zeilen über verschobene Fahrten behalten ihren alten Satz mit dem Jahr. Diese Ursache habe ich im Code gefunden, einen Spielstand mit dem Fund hatte ich nicht | nachgebaute alte Zeilen in beiden Sprachen |
| 5I N16 | Ein graues Ziel sagt den Grund, zum Beispiel „Das ist ein Ziel für Frauen“ oder „Dafür bekommst du gerade keine Genehmigung“ | alle 100 Ziele |
| 5I N17 | Deutsche Namen für alle Wohngegenden und Gebirge, die im Deutschen anders heißen. Beginnt die Reise am Berg selbst, steht „Zu kaufen in der Gegend“ | alle Gebirge durchgesehen |
| 5I N23 | Hocheck bleibt Hocheck. Dazu Schöner Fleck, Hoher Torstein und Gerades Geiereck | feste Prüfung |
| 5I N28 | „1 porter“ und „2 porters“ | feste Prüfung |
| 5I N29 | Kein deutscher Gegendname mehr im Englischen. Umgekehrt hießen die beiden Eisfelder in Patagonien im Deutschen noch englisch | alle Gebirge |
| 5I N32 | Nach einem Abenteuer in der Karriere steht „Weiter“ auf dem Knopf | drei Abenteuer über die Knöpfe durchgespielt |
| 5I N33 | Gibt es kein Foto, fällt das leere Feld auf der Reiseseite weg | im Browser, Grönland längs |
| 5I N34 | „Zum zweiten Mal überhaupt“ und „Zum ersten Mal überhaupt“, das passt für alle | feste Prüfung |
| 5I N35 | Der Satz nennt jetzt die Länge des Abschnitts, der beginnt. Vorher stand dort, wie weit man schon war. „Vor dem Schlafen“ ist weg, weil der Satz unterwegs kommt | Südgeorgien und Ténéré bis zum Ziel gespielt |
| 5I N36 | Steht der Berg fest, fällt „zum Beispiel den Nanga Parbat“ weg, auch im Lebenslauf | feste Prüfung |
| 5E N9 | „Zahlen bis“ liegt nie mehr in der Vergangenheit. Wer spät plant, zahlt heute | Fahrt zum Pumori bis zur Abreise |
| 5B N5 | Bei den Erstbegehern stehen nur noch Namen, kein Tag und keine Anmerkung. Im Englischen sind die kleinen Wörter übersetzt. Bleibt ein deutscher Satz übrig, steht nur das Jahr da | 4.546 Einträge aus der Recherche, 601 davon im Englischen nur mit Jahr |
| 5B F23 | Der Bericht nennt die Route so wie der Titel. Drei Routen mit Bindestrich (Eiger, Mönch, Wetterhorn) heißen im Englischen jetzt „… Route“ | rund 3.000 Routennamen durchgesehen |

## Annahmen

1. Kinder und ihre Begleiter bekommen bis zum Beginn der Karriere gar keine Tabletten, auch keine gegen Schmerzen. Das Konzept sagt zu Tabletten in der Kindheit nichts. Vorschlag: so lassen.
2. Eigennamen von Routen wie Biancograt, Liongrat oder Nadelgrat bleiben im Englischen deutsch, 71 Stück. Vorschlag: so lassen, es sind Namen.

## Prüfungen

Neu ist `NachfixS4cTests`, zehn Prüfungen, alle grün. Dazu die Prüfungen zu Funden, Abenteuern, Texten, Karriereende und Kindheit. Sieben Prüfungen zur Kindheit fallen hier aus, weil ihre Karten auf diesem Rechner fehlen.

Drei sind rot, und sie sind es auch ohne meine Änderungen, am Stand davor nachgeprüft: `SaetzeBehebenTests.Nr56`, `SaetzeBehebenTests.Nr66` und `HelfenTests.Aufputschmittel`.

Nicht nachgespielt: N22 stammt von einer Kindheit in Bayern, deren Karten hier fehlen. Die Sperre gilt für alle Regionen gleich.
