# Bericht FIX-5b, Korrekturen Team und Expedition

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_FIX.md`, Abschnitt FIX-5, Funde in `spiel/BERICHT_RED2_K.md`. Gebaut unter Linux, unter Windows ist nichts gelaufen.

## Kurz gesagt

- Alle 15 Funde des Teils 5b sind behoben. Das meiste war schon gerechnet, aber die Expedition hat es nicht benutzt. Bei C22 fehlt nur noch die Seite, auf der der Spieler gefragt wird (S6).
- Zu den beiden schweren Funden (B5, B6) gibt es vier Prüfungen. Ich habe die Korrekturen einmal ausgebaut, alle vier wurden rot, mit ihnen sind sie grün.
- Am Everest ändert sich im Ganzen nichts, was über Zufall hinausgeht (Tabelle unten). Mit 19 Kletterern und 37 Hochträgern kommen 77 statt 80 % hinauf, und es sterben gleich viele.
- Gesamtlauf 16 Minuten, 552 Prüfungen grün, 3 rot, alle Proben gegen Python gleich. Die drei roten kamen davon, dass die neue Datei `glaube` nicht in der Pflichtliste stand, das ist behoben und nachgeprüft.
- Danach kamen das neue Wetter (FIX-W) und FIX-5a dazu, und ich habe noch eine Kleinigkeit ergänzt. Dafür liefen nur die betroffenen Prüfungen. Eine ist rot, `TeamsMiteinanderTests.Gespeichert_und_geladen_geht_es_genauso_weiter`. Sie ist auch ohne meine Änderungen rot. Laden und Speichern stimmen, aber mit den neuen Werten kommt in ihren Beispielen niemand mehr an ein gemeinsames Seil, und genau das will sie einmal gesehen haben. `kern/Teams` gehört nicht zu diesem Auftrag, deshalb habe ich sie nicht angefasst.

## Die Funde

Alle Prüfungen stehen in `kern.tests/Leiten/Fix5bTests.cs`.

| Fund | Behoben | Wo | Geprüft mit |
|---|---|---|---|
| B5 Rollen im Team | Ab vier Leuten gibt es Stellvertreter, Kletterchef, Seilchef, Materialchef, Verbindung und Arzt. Der Beste bekommt sie, der Leiter kann sie jederzeit umgeben, fällt einer aus, rückt der Nächste nach. Stirbt der Leiter, übernimmt der Stellvertreter. Passt die Rolle zur Lage, zählt das Wort 6 Punkte mehr | `Rollen.cs`, `ExpeditionRollen.cs`, Anschluss in `BergtourEntscheiden.cs` | `Rollen_im_Team`, `Rolle_zaehlt_in_der_Abstimmung` |
| B6 Umstände in der Expedition | Neue Route, Rekord, Rivale und Zuschauer zählen bei jeder Entscheidung der Expedition mit, dazu Familie und eine gescheiterte Tour davor. Auch eine gescheiterte Expedition wirkt jetzt nach | `ExpeditionUmstand.cs`, `SpielkernUmstand.cs` | `Umstaende_wirken_auch_auf_der_Expedition`, `Der_Kern_kennt_die_Umstaende`, `Eine_gescheiterte_Expedition_wirkt_nach` |
| C15 Treuer Freund | Beim Gipfelgang bricht er dem Leiter das Wort nie | `ExpeditionTag.cs` | `Ein_treuer_Freund_haelt_sein_Wort` (ohne Freundschaft 2 Brüche in 40 Expeditionen, als Freunde 0) |
| C16 Aufbruch | Jede Etappe beginnt nach der Regel, im Beispiel mit dem Eisbruch um 3:30 Uhr. Gilt auch für die Etappen des Spielers | `ExpeditionWeg.cs`, `Expeditionskarte.cs`, `SpielkernLeiten.cs` | `Aufbruch_nach_der_Regel` (Karte Everest) |
| C17 Zahl der Flaschen | Gekauft wird nach der Regel mit der Reserve des Leiters, nicht mehr einfach die Hälfte mehr. Im Beispiel 37 statt 55. Wer ohne geht, hat eine für den Notfall | `ExpeditionWeg.cs` | `Flaschen_nach_der_Regel` |
| C18 Knappe Flaschen | Zuerst Kranke und Verletzte, dann Gipfelleute, dann Helfer, nachts, auf dem Weg hinunter und am Gipfeltag | `ExpeditionWeg.cs`, `ExpeditionTag.cs` | `Flaschen_nach_der_Regel` |
| C19 Depot | Unter 30 Energie, oder wenn es nur ohne Last vor der Dunkelheit reicht, bleibt die Last am Weg liegen | `ExpeditionWeg.cs` | `Lasten_werden_abgelegt` |
| C20 Aufgaben abgeben | Was der Leiter nicht schafft und niemandem gibt, wird erst morgen gemacht | `ExpeditionWeg.cs` | `Aufgaben_abgeben` (Führung 1: kontrollierend bleibt 0,19 je Tag liegen, gelassen 0) |
| C21 Pause nach Todesfall | Enge Freunde ruhen 5 Tage, alle anderen 3 | `ExpeditionMorgen.cs` | `Nach_einem_Todesfall` |
| C22 Zelt im Sturm | Einer muss hinausgehen und sichern, sonst nützt es den Zelten nichts, dass sie bewohnt sind. Der Spieler wird gefragt. Antwortet er nicht, entscheidet seine Figur | `ExpeditionNot.cs`, `Lager.cs` | `Zelte_im_Sturm` |
| C23 Fremde | Vertrauensvolle beginnen mit 60, Misstrauische mit 40 | `Beziehungen.cs` | `Was_Eigenschaften_unter_Leuten_bewirken` |
| C24 Gebrochenes Wort | Zählt bei Treuen doppelt | `Beziehungen.cs` | wie C23 |
| C25 Abgebrühte | Verlieren nach einem Todesfall 5 Sympathie bei den Mitfühlenden, auch auf Touren ohne Expedition | `ExpeditionMorgen.cs`, `SpielkernExpedition.cs` | `Nach_einem_Todesfall`, `Nach_einem_Todesfall_auf_einer_Tour` |
| C26 Entschuldigen | Stolze nur bei Sympathie ab 68, Bescheidene immer und von selbst | `ExpeditionLager.cs` | wie C23 |
| C27 Block im Kopf | Ohne Flasche geht es 1963 bis 8.517 m, im Alpinstil bis 7.760 m, frei bis VI+, im Winter auf keinen Achttausender. Weiter gehen nur Visionäre, der Spieler und wer ihnen ab 60 vertraut. Schafft es jemand am Berg früher, fällt der Block früher | `Glaube.cs`, `daten/glaube.json`, `Gruppenplan.cs`, `Expedition` | `Was_als_unmoeglich_gilt` |

## Everest, 30 Expeditionen vorher und nachher

Beide Läufe auf demselben Stand (`61fae003`, also schon mit dem neuen Wetter aus FIX-W und mit FIX-5a), einmal mit und einmal ohne meine Änderungen.

| Kletterer und Hochträger, Können | am Gipfel | im Schnitt oben | Tote je 100 Leute | mit Toten | erster Gipfel, Tag |
|---|---|---|---|---|---|
| 19 und 37, 8 | 80 % → 77 % | 2,3 → 2,0 | 1,1 → 1,0 | 47 % → 43 % | 59 → 56 |
| 12 und 20, 8 | 7 % → 10 % | 0,1 → 0,2 | 0,9 → 1,4 | 27 % → 33 % | 75 → 73 |
| 12 und 20, 6 | 0 % → 0 % | 0,0 → 0,0 | 0,8 → 1,0 | 27 % → 33 % | keiner |
| 12 und 20, 4 | 0 % → 0 % | 0,0 → 0,0 | 1,3 → 0,7 | 33 % → 20 % | keiner |
| 8 und 4, 8 | 0 % → 0 % | 0,0 → 0,0 | 0,8 → 1,4 | 10 % → 13 % | keiner |
| 8 und 4, 6 | 0 % → 0 % | 0,0 → 0,0 | 1,7 → 1,1 | 20 % → 13 % | keiner |
| 4 und 0, 8 | 0 % → 0 % | 0,0 → 0,0 | 0,0 → 0,0 | 0 % → 0 % | keiner |

Dreißig Expeditionen je Zeile sind wenig, einzelne Zeilen schwanken deshalb nach oben und unten. Über alle Zeilen zusammen sind es rund 56 Tote vorher und 56 nachher bei je 5.400 Leuten. Dass kleine Teams fast nie hinaufkommen, war vorher schon so und steht als T3 und T4 in `spiel/EICHEN.md`.

## Fragen, jeweils mit dem Vorschlag, der jetzt gebaut ist

1. **Bekommt der Leiter selbst eine Rolle?** Vorschlag: nein, er leitet schon. Hochträger bekommen auch keine, und die Verbindung gibt es nur, wenn welche dabei sind.
2. **Wann zählt die Verbindung?** Im Konzept steht „wenn Hochträger nicht wollen“. Darüber stimmt heute niemand ab, die Hochträger entscheiden selbst. Vorschlag: so lassen, die Verbindung zählt also noch nirgends.
3. **Wer schon am Vorabend losmüsste**, geht zwischen den Lagern um Mitternacht los. Vorschlag: so lassen.
4. **Ab wann gilt ein Stück als gefährlich genug für die Nacht?** Vorschlag: ab 0,3 % Eisschlag und Lawinen auf der Etappe, so viel wie bei der Warnung über Funk.
5. **Was ist ein Rekord, der Wetteifernde anspornt?** Vorschlag: der erste Gipfel überhaupt, die erste Begehung der Route, der erste ohne Flasche und der erste im Winter, und nur, bis die Ersten aus dem Team oben waren.
6. **Wer ist ein Rivale?** Vorschlag: im Prototyp ein Team am selben Berg, das dasselbe will. Persönliche Rivalen kommen mit dem World Mode.
7. **Was ist eine Aufgabe beim Abgeben?** Vorschlag: jede Gruppe, die am Weg arbeitet, Lasten trägt oder Seile prüft, dazu Kranke versorgen und Flicken. Kranke hinunterbringen und der Gipfelgang bleiben nie liegen.
8. **Was kostet es, im Sturm hinauszugehen?** Vorschlag: eine halbe Stunde Arbeit je Zelt. Unter 20 Energie oder ab einer mittleren Verletzung geht keiner mehr.
9. **Frei klettern nach 1963.** Das Konzept nennt nur VI+ für 1963. Vorschlag: danach gelten die Jahre, die schon bei den großen Preisen stehen (1970 und 1991).
10. **Leiter ohne Glauben an den Gipfel ohne Flasche.** Vorschlag: Er plant dann von selbst mit Flaschen.

11. **Wann ist eine Expedition gescheitert?** Vorschlag: wenn niemand aus dem Team oben war. War einer oben, hat sie für alle geklappt.

## Für andere Chats

- **S6:** Es fehlen zwei Seiten. Rollen vergeben (`Expedition.Rollen`, `GibRolle`) und die Frage im Sturm (`Sturmfrage`, `AntworteSturm`). Texte auf Deutsch und Englisch sind da (`Leitentexte.Schluessel(Teamrolle)`, `Leitentexte.Sturm`).
- **Wer `kern/Teams` hat:** Für die rote Prüfung oben braucht es ein Beispiel, in dem zwei Gruppen an einem Seil weitergehen.
- **Andere Teams mit Lagern** (`LegeExpeditionAn` in `kern/Teams`) kennen Rivalen, Zuschauer und den Block im Kopf noch nicht. Dafür müssten sie dort genauso verbunden werden wie die Expedition des Spielers.
- **World Mode:** Schafft jemand anderswo auf der Welt etwas früher als in echt, muss die Karriere es `Glaube.DenkbarBis` sagen. Bis dahin gelten dort die echten Jahre.

## Abnahme durch den Betreuer (24.12.2026)

Angenommen, alle 15 Prüfungen sind auch hier grün. Alle elf Fragen gelten wie vorgeschlagen. Die rote Prüfung in `kern/Teams` geht an FIX-6. Die beiden Seiten (Rollen vergeben, Frage im Sturm) gehen an S6. Andere Teams mit Lagern bekommen Rivalen, Zuschauer und den Block im Kopf ebenfalls mit FIX-6.
