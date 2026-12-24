# Bericht S5T, Texte am Berg

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S4.md`, Konzept v448.

## Kurz gesagt

S5.2 ist fertig, unter Linux geprüft und hochgeladen. In `daten/ereignisliste.json` stehen jetzt 319 Ereignisse am Berg, und jedes davon hat englische Sätze, zusammen 2.243. Der Gesamtlauf am Ende hatte 238 Prüfungen ohne Fehler und dauerte 64 Sekunden. Unter Windows ist nichts gelaufen.

| Teil | Stand | Wo |
|---|---|---|
| Liste der Ereignisse | fertig | `daten/ereignisliste.json`, 307 neue Einträge, 12 vorhandene ergänzt. Was die neuen Felder heißen, steht oben in der Datei unter `am_berg` |
| Englische Sätze | fertig | `spiel/texte/berg.en.json` |
| Einlesen | fertig | `spiel/kern/Bergtexte.cs`, dazu kleine Einfügungen in `spiel/kern/Texte.cs` |
| Prüfung | fertig | `spiel/kern.tests/Texte/BergtexteTests.cs`, 11 Prüfungen in rund 2 Sekunden |

| Gruppe | Ereignisse | Davon häufig | Sätze |
|---|---|---|---|
| Unterwegs | 42 | 14 | 427 |
| Schnee und Boden | 13 | 3 | 71 |
| Seil und Sturz | 14 | 1 | 108 |
| Wetter | 19 | 8 | 132 |
| Gefahr | 31 | 2 | 191 |
| Körper | 34 | 1 | 279 |
| Kopf | 12 | 0 | 82 |
| Entscheidung | 31 | 3 | 258 |
| Lager und Nacht | 33 | 6 | 192 |
| Funk und Leiten | 33 | 2 | 177 |
| Andere | 15 | 0 | 55 |
| Not und Rettung | 26 | 0 | 130 |
| Tod | 3 | 0 | 53 |
| Gipfel und Abstieg | 13 | 5 | 88 |
| Zusammen | 319 | 45 | 2.243 |

## Wie die Sätze gebaut sind

- **Passend zur Lage.** 595 Sätze kommen nur, wenn sie stimmen, etwa in einer Rinne, nachts, im Nebel, im Abstieg, allein oder über 7.000 m. Alle 20 Geländebausteine haben eigene.
- **Passend zum Charakter.** 242 Sätze sind gesprochen, 92 richten sich nach einer Eigenschaft. Der Pessimist redet anders als der Waghalsige.
- **Für wen.** Trifft es den Spieler, steht dort „you“, trifft es andere, der Name. Dafür gibt es eigene Sätze.
- **Er oder sie.** Kein Satz verrät, ob es ein Mann oder eine Frau ist. Es wird immer der Name wiederholt oder umgangen.
- **Nichts verraten.** Eine Gefahr kommt nur vor, wenn sie jemand erkannt hat. Wer sich verlaufen hat und es nicht weiß, liest auch nichts davon.
- **Ton.** Trocken und kurz, so wie die Beispielsätze im Konzept. Beim Sterben ernst und ohne Witz.
- **Stellen mit Namen.** 39 bekannte Stellen haben einen eigenen Satz, 17 in der Gegend um den Eiger, 11 im Yosemite-Tal, 11 am Everest.

Drei Beispiele.

| Lage | Satz |
|---|---|
| Fuß der Kletterei | You put a hand on it, as if you had to introduce yourself. |
| Zehen taub | You cannot feel your toes any more. They hurt before, and that was better. |
| Der Stolze will umkehren | I don't want to say this. I'll say it once. We should go back. |

## Was die Prüfung findet

- Ereignisse ohne Text, egal ob aus der Liste oder aus `Bergereignis.cs`
- Unterschiede zwischen Liste und `Bergereignis.cs`
- Zu wenig Fassungen, häufige brauchen acht und seltene drei, für den Spieler und für andere einzeln gezählt
- Lagen, in denen zu wenig passt. Durchgespielt werden alle Bausteine, Wetter, Tageszeiten, auf und ab, allein und in der Gruppe
- Unbekannte Platzhalter und unbekannte Bedingungen, auch falsche Namen von Orten, Verletzungen, Ausrüstung und Eigenschaften
- Doppelte Sätze, Zahlen, Gedankenstriche, zu lange Sätze, „he“ und „she“

**Tempo.** 100.000 Ereignisse nachschlagen dauert unter 0,1 Sekunden. Gelesen wird nur beim Start. Die Sätze stehen nicht im Spielstand.

## Was in Bergereignis noch fehlt

S4a hat 168 Ereignisse in der festen Liste, alle haben Texte. Aus dem Konzept kommen 151 dazu, die dort noch nicht stehen. Sie haben eigene Kennungen und fertige Sätze. Kommen sie in `Bergereignis.cs` dazu, müssen nur Kennung, Leute und Werte wie in `daten/ereignisliste.json` heißen, die Prüfung sagt es sonst.

| Gruppe | Kennungen (davor immer `berg.`) |
|---|---|
| Unterwegs | `gelaende_neu`, `stelle_schwerer_als_gedacht`, `stelle_leichter_als_gedacht`, `leicht_voran`, `gescheitert_wieder`, `andere_steigt_vor`, `ziehen`, `kaum_sicherung`, `haken_reisst`, `firn_gefangen`, `bohrhaken`, `kein_zurueck`, `sackgasse`, `neue_linie`, `ans_seil`, `ohne_seil`, `rast`, `last_zu_schwer`, `schnell`, `weg_nicht_gefunden`, `heiterer_moment`, `zustieg`, `verstiegen`, `ueberschreitung`, `beide_in_der_spalte` |
| Schnee und Boden | `spuren_wechsel`, `spur_weg`, `firn_hart`, `blankeis`, `fels_nass`, `fels_vereist`, `eis_hart`, `eis_weich`, `fels_bruechig` |
| Seil und Sturz | `abklettern`, `seil_kuerzer`, `teil_alt`, `flicken_misslingt` |
| Wetter | `sicht_frei`, `sturm_vorbei`, `blitz_nah`, `grosse_kaelte`, `hitze`, `sonne_auf_schnee`, `dunkel_weiter`, `vorhersage_falsch`, `vorhersage_schlecht` |
| Gefahr | `warnung_funk`, `lawine_obenauf`, `graben`, `schneebruecke`, `spalte_gehalten`, `spalte_fest`, `randkluft`, `fixseile_weg`, `rinne_ruhig`, `warnung_rufen` |
| Körper | `fuesse_waermen`, `hitze_krank`, `rippe_vom_husten`, `wunde_entzuendet`, `medizin`, `tabletten`, `tabletten_zu_viel`, `tiefer_besser`, `angepasst`, `wird_schlimmer`, `alte_verletzung` |
| Kopf | `kopf_muede`, `allein`, `mut_gemacht` |
| Entscheidung | `will_seil`, `einig`, `treffpunkt`, `streit`, `entschuldigung_abgelehnt`, `steine_losgetreten`, `ausrede`, `rennt_davon`, `recht_behalten`, `dank`, `last_abgenommen`, `umkehrzeit_ausgemacht` |
| Lager und Nacht | `posten_frei`, `erzaehlt_vom_berg`, `luege_gemerkt`, `partner_faellt_aus`, `huette_voll`, `nacht`, `morgen`, `zelt_eng`, `zelt_freunde`, `windmauer`, `zelt_beschaedigt`, `lager_verschneit`, `lager_verlassen`, `vorrat_leer`, `depot_gefunden`, `depot_weg`, `ruhetag`, `ausruestung_geflickt`, `winterraum`, `zelte_flachgelegt` |
| Funk und Leiten | `versprechen_gebrochen`, `anderes_ziel`, `funk_meldung`, `funk_nichts_von_ihnen`, `unfall_gehoert`, `auftrag_erledigt`, `melden_ja`, `melden_nein`, `hinterher`, `ein_hochtraeger_bleibt`, `leiter_sagt_ja`, `arzt_rat`, `fernglas`, `erkundung_zurueck`, `lasten_oben`, `pause_nach_tod`, `wer_macht_weiter`, `heimgehen`, `fixseil_ausgebessert` |
| Andere | `toter_gefunden`, `andere_gesehen`, `andere_kommen_herunter`, `zusammen_frage`, `ueberholt`, `engstelle`, `andere_waren_zuerst`, `teilen_erlaubt`, `teilen_abgelehnt`, `anders_als_abgemacht` |
| Not und Rettung | `notruf_gehoert`, `hilfe_angeboten`, `hilfe_verweigert`, `keine_hilfe`, `hubschrauber_wartet`, `hubschrauber_da`, `suche_nichts`, `suche_aufgegeben`, `haelt_durch`, `leeres_lager`, `noch_jemand_da`, `todgeglaubter_zurueck` |
| Tod | `seilschaft_tot`, `abschied` |
| Gipfel und Abstieg | `gipfel_worte`, `andere_waren_hier`, `abstieg_lang`, `anderer_abstieg`, `zurueck_ohne` |

## Für S5.1 (Szenen)

- `Texte.Berg.Passende(kennung, lage)` gibt alle Fassungen, die gerade stimmen. Welche kommt, entscheidet die Szene. Am besten zuerst die, die genauer passen (`Genau`), und keine, die vor kurzem dran war.
- Den Satz holt wie immer `Texte.Hole` mit dem Schlüssel der Fassung.
- `Gesprochen` heißt, der Satz gehört mit Bild über die Auswahl.
- Deutsch kommt später in `berg.de.json`, dieselbe Kennung und Nummer, nur der Satz. Bis dahin zeigt das deutsche Spiel den englischen.

## Annahmen

- Den Anmarsch mit Trägern gibt es im Prototyp nicht (P323). Eingetragen ist nur der Weg vom Ausgangspunkt zum Fuß des Bergs. Streik der Träger und kaputte Brücken kommen später mit dem Rest von A49.
- Tageszeiten sind neu eingeteilt, „früh“ ist die Stunde um das Hellwerden, „Abend“ die letzte Stunde vor dem Dunkelwerden. „Kalt“ heißt gefühlt unter minus 20 Grad. Das steht oben in der Liste.
- Ob ein Ereignis häufig ist, sagt S4a. Bei Sturm, Gewitter und den erkannten Gefahren stehen trotzdem mindestens acht Sätze.
- Die Knöpfe zur Auswahl haben hier keine Texte, die gehören zu S4a (`entscheiden.`).
- Nummer 18 der alten Liste (unfairer Trick ist möglich) ist nur eine Auswahl und hat deshalb keinen Satz.
- Die Karte vom Everest fehlt noch. Die Namen der 11 Stellen dort kommen aus der Recherche und werden beim Bau der Karte noch einmal geprüft.

## Fragen mit Vorschlag

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 1 | Viele Orte haben in den Karten deutsche Namen, zum Beispiel „Spinne (Weisse Spinne, Eisfeld)“. Im englischen Satz stünde dann dieser Name | Jeder Ort bekommt in der Karte zusätzlich einen kurzen englischen Namen zum Anzeigen. Bei den 39 Stellen mit eigenem Satz ist er schon englisch |
| 2 | Die 151 Ereignisse, die in `Bergereignis.cs` fehlen | S4a nimmt die auf, die sein Teil schon auslöst. Der Rest kommt mit Notfall, anderen Teams und Szenen dazu |
