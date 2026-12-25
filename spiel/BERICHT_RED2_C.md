# Bericht RED-C, Runde 2: Fehler im Code von S4 und S5

Geprüft ist der feste Stand `b38cdf39`. Am Spiel, an den Daten und am Konzept ist nichts geändert. Alle Funde unter A, B und C sind wirklich ausgelöst, die eigenen Prüfprogramme liegen außerhalb des Projekts. **Zwischenstand, die Verdrehungen und einige Läufe fehlen noch.**

## Bisher sicher

1. **Wer einem anderen Team hilft, dessen Spiel ist vorbei.** Sagt der Spieler Ja, endet die Tour in den Szenen sofort, und im Bericht steht zum Beispiel „umgekehrt und heil unten“. In Wirklichkeit ist die Gruppe noch am Berg (`Szenen/Szenenfolge.cs:55` und `:89`).
2. **Ausweg „Weniger Lager“, danach falscher Gipfel.** Die Strecke zwischen den Lagern wird nicht neu eingeteilt. Am Everest endete der Gipfelgang bei 7.933 m und zählte als Gipfel, der Berg hat 8.831 m (`Leiten/ExpeditionMorgen.cs:108`).
3. **Spielstand, der sich nicht mehr laden lässt.** Geht eine geteilte Gruppe zu den anderen zurück, um zu helfen, bleibt ihr alter Führer eingetragen, obwohl niemand mehr in ihr ist (`Notfall/BergtourNotfall.cs:198`, `Entscheiden/BergtourSpeicher.cs:92`).
4. **Tod ohne Eintrag.** Stirbt jemand, während die Gruppe ihr Lager für die Nacht baut, steht das nirgends (`Entscheiden/BergtourGehen.cs:208`).
5. **Sauerstoff vermehrt sich.** Wird ein Gipfelgang abgesagt, kommen die Flaschen zurück ins Lager und bleiben zugleich voll am Körper (`Leiten/ExpeditionTag.cs:168` und `:180`).

Zu 1 bis 5, damit man es nachstellen kann:

| Nr | Auslöser | Neuester Stand (`12580ac5`) |
|---|---|---|
| 1 | Eiger, Mittellegigrat 1966, ein zweites Team dahinter, dort ein gebrochenes Bein. Der Spieler wird gefragt und sagt Ja. In 3 von 3 Fällen war das Spiel vorbei, die Gruppe stand noch auf „bei anderen“ | **Behoben** mit S6.4 (`Szenenfolge.Hilft`). Nachgestellt, 5 von 5 Mal läuft die Zeit weiter, bis die Gruppe unten ist |
| 2 | Everest Südseite, 12 und 20 Leute, Können 8, am Tag 25 `Waehle(2, WenigerLager)`. Der Leiter wählt es auch von selbst, das kam in 199 Expeditionen dreimal vor. Es fehlt der Aufruf von `Expeditionskarte.Setze` | Nachgestellt, noch da, jetzt Zeile 112 |
| 3 | Mönch 1975, zu fünft, einer in Not, zwei gehen los und kommen zurück. 3 von 1.700 Touren am Eiger ließen sich danach nicht laden | **Behoben**, der Führer wird jetzt ausgetragen (`BergtourNotfall.cs:213`), nur gelesen |
| 4 | Wadi Rum, Towering Inferno 1998, zu viert, einer mit sehr schwerem Beinbruch. Er muss beim Bauen mitarbeiten und stirbt dabei. Nach `Arbeite` fehlt der Aufruf von `Pruefe`. 2 von 300 Touren dort | Unverändert, jetzt Zeile 215 |
| 5 | Ausgedachter Everest aus den Prüfungen, 15 und 7 Leute. An drei Tagen hintereinander abgesagt, danach hatten beide je 85 Teile am Körper, das sind über fünf volle Flaschen | Unverändert, jetzt Zeile 172 und 184 |

6. **(A) Tour im Januar 1963 stürzt beim Start ab.** Die Tour beginnt dann am 1. Januar. Ist an diesem Tag kein gutes Wetter, sucht das Spiel auch einen Tag davor, und so weit reicht die Welt nicht zurück. In 24 von 50 Welten am Eiger und 19 von 50 im Yosemite. Januar 1963 kann man in der Auswahl einstellen. Stelle `Entscheiden/Vorausschau.cs:248`. Soll: Tage vor dem Beginn der Welt überspringen. Am neuesten Stand nachgestellt, noch da.
7. **(B) Endet die Expedition, sind alle sofort unten.** Wer dann noch in einem Lager am Berg ist, muss nie absteigen. Everest, Tag 40, vier Kletternde in Lager 1 auf 6.276 m, einer davon mit gebrochenem Bein, der Spieler bricht ab. Am selben Tag beginnen alle den Heimweg. In 45 Expeditionen am Guggi waren am Ende 255 Leute noch oben, in 25 am Everest 155. Stellen `Leiten/ExpeditionMorgen.cs:12` (`Schluss`) und `Leiten/SpielkernExpedition.cs:78`. Soll: Sie steigen erst ab, mit Gefahr, Zeit und Essen, wer liegt, wird geholt. Im Konzept und in den Aufträgen habe ich keine Stelle gefunden, die es anders erlaubt. Am neuesten Stand nachgestellt, noch da.
8. **(B) Beim Zuschauen am Ausgangspunkt hungert man.** Westflanke 1966, zwei Leute mit je 4 Rationen, `Spaehe(Zuschauen, 10)`. Danach haben beide mittleren Hunger, obwohl sie unten essen, was dort liegt. Die Rationen werden erst nach dem letzten Tag wieder aufgefüllt, und die halben Rationen bleiben eingeschaltet. Stelle `Entscheiden/BergtourSpaehen.cs:46`, ebenso `WarteUnten` in Zeile 50. Soll: jeden Tag auffüllen, `HalbeRationen` zurücksetzen. Am neuesten Stand nachgestellt, noch da.
9. **(B) Eine Lawine trifft ein Lager, und die Expedition merkt es nicht.** Löst eine Gruppe, die Feld für Feld geht, eine Lawine oder Eis aus, wird das Lager nur im Lagerbuch gelöscht. Everest, Tag 25, Lager 2 mit `Lagerbuch.Zerstoere` getroffen, das ist derselbe Aufruf wie in `Bewegung/UnterwegsBerg.cs:64`. Danach steht das Lager in der Expedition weiter, alle Vorräte sind da, sieben Leute schlafen dort, und es stehen umsonst neue Zelte. Stellen `Leiten/Expeditionskarte.cs:86` (`Eigenes` nimmt auch Lager, die weg sind) und `:92`. Soll: Das Lager ist auch für die Expedition verloren.
10. **(B) Nach dem Laden wird neu gewürfelt, ob sie merken, dass sie sich verirrt haben.** Wetterhorn 1963, zu sechst, verirrt und noch nicht bemerkt, gerade ist eine Frage offen. Speichern und Laden gibt einen zweiten Wurf, wer oft lädt, merkt es also sicher. Der Wurf liegt vor der Frage, und nach dem Laden läuft der Schritt noch einmal. Stelle `Entscheiden/Bergtour.cs:131`. Soll: Bei offener Frage kein neuer Wurf.
11. **(B) Teilt sich eine Gruppe, wird aus einem Zelt zwei.** Mit 2, 3 oder 4 Leuten und einem Zelt haben danach beide Teile eines. Stelle `Entscheiden/BergtourEntscheiden.cs:335`, die neue Gruppe bekommt es, der alten wird es nicht genommen. Soll: Nur eine hat es. Am neuesten Stand nachgestellt, noch da. Die Medizin wird dort inzwischen richtig geteilt.
12. **(B) Wer noch nachkommt, wird beim Heimweg vergessen.** Everest, Nr 2 kommt laut Plan in sechs Tagen nach, der Spieler bricht vorher ab. Beim Rückmarsch fehlt Nr 2 und steht auch nicht unter denen, die allein heimgehen. Stelle `Leiten/SpielkernExpedition.cs:78`, `Da` lässt Leute mit `KommtAm` weg. Soll: Sie treffen sich unterwegs und gehen mit. Am neuesten Stand nachgestellt, noch da.
13. **(C) Zwei Lager in einer Nacht zerstört.** Die Leute aus dem oberen kommen in das darunter, das in derselben Nacht auch zerstört wurde, und schlafen dort ohne Zelt. Vier Leute, ausgedachter Everest, Lauf 38, Tag 19. Stelle `Leiten/ExpeditionTag.cs:241`. Soll: bis zum nächsten Lager, das noch steht.
14. **(C) Die Leitung ist schon abgeholt und führt noch einen Tag.** Wer mit dem Hubschrauber geholt wird, gilt erst nach der Wahl der neuen Leitung als weg. Guggi, Lauf 7, Tag 28. Stelle `Notfall/Expeditionsnot.cs:59`. Soll: Danach gleich jemand anderen bestimmen.
15. **(C) Eigene Linien bekommen nach dem Laden andere Nummern.** Schon das Suchen nach einem Umweg zählt weiter. Nach dem Laden mit offener Frage wird noch einmal gesucht, dann heißt dieselbe Linie „linie|5“ statt „linie|4“. Bei 7 von rund 900 geladenen Touren. Stelle `Linien/Linienplaner.cs:467` mit `Linien/Linienbuch.cs:21`. Soll: Eine Nummer erst vergeben, wenn die Linie gegangen wird.
16. **(B) Nach dem Laden schätzt das Team dieselbe Gefahr anders.** Das Spiel merkt sich Schätzungen und rechnet erst neu, wenn sich an den Leuten viel ändert. Nach dem Laden ist alles Gemerkte weg. Wadi Rum, Thamudic Way 1966, zu dritt, Frage beim Abstieg: Ohne Laden steht beim Biwak Gefahr 49 und 183 Stunden, nach Speichern und Laden Gefahr 37 und 164 Stunden. In einem anderen Fall kam die Gruppe danach anders voran. Stelle `Entscheiden/Vorausschau.cs:148` (`Stelle` mit `_gemerkt`) am Stand `ff815966`. Soll: Mit und ohne Laden dieselben Zahlen.

## Verdrehte Stellen

51 Stellen sind in einer Kopie verdreht, 42 davon sind durch. 20 blieben unbemerkt, 22 wurden erkannt. „Niemand“ heißt, alle Prüfungen des betroffenen Bereichs blieben grün. Die Kopie liegt außerhalb des Projekts, zurückzunehmen ist nichts.

| Nr | Datei | Was verdreht war | Erkannt von |
|---|---|---|---|
| 1 | `Entscheiden/Entscheidung.cs` | allein weiter ohne Sicherheitsabstand | **niemand** |
| 2 | `Entscheiden/Entscheidung.cs` | Kranke dürfen allein als Gruppe weggeschickt werden | **niemand** |
| 3 | `Entscheiden/Entscheidung.cs` | Aussicht auf Hilfe viel zu gut geschätzt | `NotfallregelnTests.Helfen_und_den_Weg_wiederfinden_wie_in_P170` |
| 4 | `Entscheiden/Entscheidung.cs` | Auftrag zählt für Verantwortungsbewusste nicht doppelt | **niemand** |
| 5 | `Entscheiden/Bergtour.cs` | Umkehrzeit gilt drei Stunden zu spät | **niemand** |
| 6 | `Entscheiden/BergtourGehen.cs` | ohne Essen wird man trotzdem satt | **niemand** |
| 7 | `Entscheiden/BergtourSpeicher.cs` | verbrauchte Haken stehen nicht im Spielstand | **niemand** |
| 8 | `Entscheiden/BergtourSpaehen.cs` | Zuschauen am Berg geht auch ohne Essen | `SpaehenTests.Auf_einer_Tour` |
| 9 | `Entscheiden/BergtourGehen.cs` | wer schläft, erholt sich nur wie beim Rasten | **niemand** |
| 10 | `Leiten/Krisenregeln.cs` | enge Freunde trauern nicht länger | **niemand** |
| 11 | `Leiten/Krisenregeln.cs` | Hochträger hören nach einem Unglück nie auf | **niemand** |
| 12 | `Leiten/ExpeditionTag.cs` | Flaschen unterwegs kosten nichts | **niemand** |
| 14 | `Leiten/ExpeditionTag.cs` | ein zerstörtes Lager verliert nichts | **niemand** |
| 15 | `Leiten/ExpeditionMorgen.cs` | stirbt der Leiter, führt danach ein Hochträger | **niemand** |
| 16 | `Leiten/Marsch.cs` | auf dem Anmarsch wird nichts gegessen | **niemand** |
| 17 | `Leiten/SpielkernLeiten.cs` | die Medizin kommt nie zurück | **niemand** |
| 18 | `Lager/Lager.cs` | Lager auf dem Gletscher verschwinden nie | `LagerTests.Auf_dem_Gletscher_ist_ein_Lager_irgendwann_verloren` |
| 19 | `Lager/Lager.cs` | Schneelast drückt keine Zelte ein | **niemand** |
| 20 | `Lager/Lagerregeln.cs` | gutes Einteilen spart kein Essen | `LagerTests.Mit_Ueberleben_reicht_das_Essen_laenger` |
| 21 | `Wert/Tourwertung.cs` | Flaschensauerstoff mindert den Wert nicht | `TourwertungTests.Expedition_verteilt_nach_Rolle_und_zaehlt_die_Hochtraeger` |
| 22 | `Wert/Tourwertung.cs` | fremde Fixseile zählen beim Rang nicht | `TourwertungTests.Am_hohen_Berg_zaehlen_Fixseile_Alleingang_Winter_und_die_andere_Seite` |
| 23 | `Wert/Tourwertung.cs` | Zeitrekord auch, wenn man langsamer war | `LaengeTests.Wer_verlaengert_bekommt_mindestens_so_viel_wie_fuer_die_Wiederholung` |
| 24 | `Wert/Tourwertung.cs` | erste Frau zählt nie | `TourwertungTests.Erste_Frau_und_Drama` |
| 25 | `Linien/Linienbuch.cs` | nach dem Laden bekommen neue Linien alte Nummern | `LinieTests.SpielstandHaeltLinien` |
| 26 | `Notfall/Notfallregeln.cs` | der Hubschrauber fliegt nachts | `NotfallregelnTests.Wer_von_aussen_kommt_haengt_an_Gegend_und_Jahr` |
| 27 | `Notfall/Notlage.cs` | wer Hilfe holt, ist nach dem Laden vergessen | `NotfalltourTests.Mitten_im_Notfall_gespeichert_geht_es_genauso_weiter` |
| 28 | `Notfall/Notlage.cs` | die Zahl der Suchrunden geht beim Laden verloren | `NotfalltourTests.Mitten_im_Notfall_gespeichert_geht_es_genauso_weiter` |
| 29 | `Notfall/BergtourNotfall.cs` | für eine Rettung ist niemand dankbar | `NotfalltourTests.Wer_Hilfe_holt_und_wer_dann_kommt` |
| 30 | `Notfall/Verschollene.cs` | wer unter Eis liegt, wird sofort gefunden | `NotfallregelnTests.Verschwundene_und_wer_sie_findet` |
| 31 | `Notfall/BergtourNotfall.cs` | Rettern passiert nie etwas | **niemand** |
| 32 | `Notfall/BergtourSuche.cs` | kein Toter wird je hinuntergebracht | `NotfalltourTests.Begleiten_und_Tote_mitnehmen` |
| 33 | `Teams/Gemeinschaft.cs` | Konkurrenten lassen einander vorbei | `MehrereTeamsTests.An_der_Engstelle_wird_gewartet_und_vorgelassen` |
| 34 | `Teams/Begegnung.cs` | Weitererzähltes wird nicht ungenauer | **niemand** |
| 35 | `Teams/Firmen.cs` | Firmengruppen verunglücken wie ein Einzelner | **niemand** |
| 36 | `Teams/Tage.cs` | wen man heute schon traf, ist nach dem Laden vergessen | `TeamsMiteinanderTests.Gespeichert_und_geladen_geht_es_genauso_weiter` |
| 38 | `Teams/Helfen.cs` | Helfer kommen ohne Kraftverlust an | **niemand** |
| 44 | `Spielstand/SpielstandDatei.cs` | vor dem Umbau gibt es keine Sicherung | `SpielstandTests.Aelterer_Stand_wird_gesichert_und_Schritt_fuer_Schritt_auf_die_neue_Version_gebracht` |
| 45 | `Spielstand/Abzug.cs` | nach missglücktem Laden bleibt Neues stehen | `SpielstandSeitenTests.Geht_das_Laden_nicht_laeuft_das_alte_Spiel_unveraendert_weiter` |
| 46 | `Spielkern.cs` | fehlt ein Teil der Datei, merkt es niemand | `Fix4Tests.Fehlt_ein_ganzer_Teil_gibt_es_eine_klare_Meldung` |
| 49 | `Leiten/ExpeditionTag.cs` | abgesagter Gipfelgang verbraucht die Flaschen | **niemand** |
| 50 | `Linien/Direttissima.cs` | auch eine krumme Linie ist eine Direttissima | `LinienplanerTests.Direttissima_ist_nur_was_gerade_hinaufgeht` |
| 51 | `Linien/Linienende.cs` | an steckenden Ständen kann man nicht abseilen | `KurzeRoutenTests.Andere_Kletterer_bekommen_kurze_Routen_mit_derselben_Suche` |
