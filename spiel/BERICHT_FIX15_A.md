# Bericht FIX-15 Teil A (Chat 5D)

Was im Prototyp beim Spieler nicht ankam. Stand 02.01.2027.

## Wahl am Berg

- **F01 Tabletten:** Im Lager und am Berg gibt es zwei Knöpfe, mit Warnung vor der zweiten Tablette.
- **F10 Tempo:** Am Berg und in der Planung kann man vorsichtig, normal oder schnell wählen, vorsichtig nur, wo es leicht genug dafür ist.
- **F14 Klemmendes Seil:** Das Spiel fragt, ob man noch einmal hinaufsteigt oder das Seil abschneidet, und die Frage übersteht das Speichern.
- **F15 Schneehöhle:** Bei einer beschlossenen Nacht draußen oder beim Abwarten fragt das Spiel, ob gegraben wird.
- **F16 Losgehen und Umkehrzeit:** Die Uhrzeit zum Losgehen gab es beim Ziel schon, neu ist die Zeile zur Umkehrzeit beim Ziel und in der Planung.

## Angaben

- **F17 Flasche:** Am Berg und im Rucksack steht, wie voll jede Flasche ist.
- **F11 Erstbegehung:** Beim Ziel und auf der Routenseite stehen Jahr und Namen, wenn man sie weiß und es kein Versuch war.
- **F19 Wechte:** Vor einem Schneegrat steht, ob eine Wechte zu sehen ist, auch "keine gesehen", wenn eine da ist, die niemand erkennt.
- **F03 Talente:** Auf der Talentseite steht, warum im Staatskader Stufen fehlen.
- **F18 Wer führt:** Am ersten Tag steht, wer führt und wer sich um Weg, Wetter und Packen kümmert, und ein Anführer zählt jetzt bei Abstimmungen mehr, ohne das letzte Wort zu haben.
- **F12 Rolle bei Streit:** War schon gebaut (ab vier Leuten bekommt der Beste die passende Rolle und sein Wort zählt mehr), geändert wurde nichts, eine Prüfung hält es fest.

## Kindheit und Startseite

- **F04 Trainingsplan:** Der eigene Plan zählt jetzt sofort.
- **F05 Gefährlichste Wahl:** Der Mentor warnt vorher und fragt noch einmal.
- **F06 Kalifornien:** Mit 13 gibt es auch die Hakentour.
- **F07 Umkehren:** Auf der ersten Tour kann man mit sieben heim.
- **F08 Mentor:** Beim Treffen sagt er, dass er staunt.
- **F09 Freund:** Man kann ihn ins Training eintragen.
- **F20 Runden zum Anpassen:** Die Erklärung steht bis zur ersten Expedition da.
- **F21 Gefahren bei eigenen Touren:** Der Mentor warnt auf der Packliste vor Lawine, Eisschlag und Steinschlag.
- **Eigener Knopf:** "Kindheit" steht auf der Startseite und geht ohne Schalter.

## Zu entscheiden (jeweils schon so gebaut wie vorgeschlagen)

| Frage | So ist es jetzt |
|---|---|
| Die Kindheit vom Startknopf endet wo, solange der World Mode gesperrt ist? | Auf der Startseite. Vorschlag für später: diesen Kletterer in Einzeltouren mitnehmen dürfen |
| Soll der Mentor auch warnen, wenn der Freund mitkommt? | Nein, gewarnt wird nur beim Training allein |
| Ab welcher Gefahr warnt der Mentor? | Ab Stufe 2 (Annahme, steht in ZAHLEN_OFFEN.md) |
| Welche Antwort ist bei Seil und Schneehöhle vorausgewählt? | Das, was das Spiel bisher selbst getan hätte |
| Wer baut auf der Tourseite die Bitte anderer, ein festes Seil nutzen zu dürfen (Wunsch von 5G)? | Noch niemand, gehört nicht zu Teil A. Vorschlag: 5H mit seinen Touren |
| Was sollen die Aufgaben Weg, Wetter, Packen bewirken? | Sie werden nur genannt. Vorschlag: später beim Wetterlesen und Packen die Werte dieser Person nehmen |

## Dazu repariert

- Nach dem Zusammenführen mit Teil B fehlte in der Kindheit ein Feld, dadurch brachen Kindheitstouren ab.
- Nach einem Abenteuer ließ sich der Bericht nicht öffnen, die Klickprobe hat es gefunden.

## Prüfungen

- Die 20 neuen Prüfungen zu diesem Auftrag sind grün (Kindheit 9, Wahl am Berg 5, Angaben 6).
- Der Gesamtlauf wurde nach 20 Minuten abgebrochen (rund 300 von 1.369 Prüfungen). Danach liefen die betroffenen Bereiche einzeln: Seiten, Bergtouren, Entscheidungen, Speichern, Kindheit und Szenen.
- Rot sind noch einige Prüfungen aus anderen Aufträgen, sie stehen in `BRUECKE.md`. Bei den meisten ist belegt, dass sie ohne meine Änderungen genauso rot sind.

## Was nicht ganz geprüft ist

- Das Aussehen der neuen Zeilen wurde nicht angeschaut, geprüft ist, dass der Text ankommt.
- Die Frage zur Schneehöhle ist nur geprüft, indem die Prüfung sie selbst auslöst. In 98 gewürfelten Touren kam sie von allein nie vor.
