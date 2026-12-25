# Bericht RED-C, Runde 2: Fehler im Code von S4 und S5

Geprüft ist der feste Stand `b38cdf39`. Am Spiel, an den Daten und am Konzept ist nichts geändert. Alle Funde sind wirklich ausgelöst, die eigenen Prüfprogramme liegen außerhalb des Projekts.

| Schwere | Zahl | Nummern | Heute |
|---|---|---|---|
| **A** Absturz, Spielstand kaputt, Ergebnis klar falsch | **5** | 1, 2, 3, 4, 6 | alle behoben |
| **B** Regel fehlt oder rechnet anders | **8** | 5, 7, 8, 9, 10, 11, 12, 16 | alle behoben |
| **C** Kleinigkeit | **3** | 13, 14, 15 | alle behoben |

**Die wichtigsten:** Wer einem anderen Team half, dessen Spiel war vorbei (1). Ein Spielstand ließ sich nicht mehr laden (3). Eine Tour am 1. Januar 1963 stürzte in fast jeder zweiten Welt ab (6). Ein Gipfel zählte 900 m zu tief (2). Ein Tod stand nirgends (4).

**Verdrehte Stellen:** 51 verdreht, 26 fielen auf, 24 blieben unbemerkt, eine zählt nicht. Von den 24 fallen heute 12 auf, **12 sind noch offen.** Sie stehen gleich hier.

## Noch unbemerkt, dafür fehlt eine Prüfung

| Nr | Datei | Was verdreht war |
|---|---|---|
| 12 | `Leiten/ExpeditionTag.cs` | Flaschen unterwegs kosten nichts |
| 14 | `Leiten/ExpeditionTag.cs` | ein zerstörtes Lager verliert nichts |
| 15 | `Leiten/ExpeditionMorgen.cs` | stirbt der Leiter, führt danach ein Hochträger |
| 19 | `Lager/Lager.cs` | Schneelast drückt keine Zelte ein |
| 31 | `Notfall/BergtourNotfall.cs` | Rettern passiert nie etwas |
| 34 | `Teams/Begegnung.cs` | Weitererzähltes wird nicht ungenauer |
| 38 | `Teams/Helfen.cs` | Helfer kommen ohne Kraftverlust an |
| 39 | `Szenen/Szenenfolge.cs` | nach Fehlversuchen wird nie wieder gefragt |
| 42 | `Szenen/Tourende.cs` | der Bericht nennt die Toten nicht |
| 43 | `Szenen/Lagerszenen.cs` | im Lager steht jeden Tag dasselbe |
| 47 | `Leiten/SpielkernExpedition.cs` | unterwegs verlorene Lasten sind trotzdem da |
| 49 | `Leiten/ExpeditionTag.cs` | abgesagter Gipfelgang verbraucht die Flaschen |

Nachgeprüft am Stand `751c8f36`. Dort sind die Stellen noch einmal verdreht. Gelaufen sind die Prüfungen, die FIX-6 dafür geschrieben hat, für die Stellen aus seiner Liste `LueckenTests`, für die anderen die zu den Funden aus `Fix6Tests`. Die Prüfungen des jeweiligen Bereichs liefen nur am Stand `b38cdf39`. Ob eine Prüfung des Bereichs sie inzwischen bemerkt, ist also offen. Beim Lesen fiel an den Stellen selbst kein Fehler auf, es würde nur niemand merken, wenn sie jemand kaputt macht.

Nummer 6 (ohne Essen wird man trotzdem satt) zählt nicht. Eine zweite Stelle, `Lagerregeln.RationJeTag`, gibt ohne Essen ohnehin nichts, die Verdrehung ändert also nichts. FIX-6 braucht dafür keine Prüfung, der Bericht dort nennt sie als erledigt.

## Funde

1. **Wer einem anderen Team hilft, dessen Spiel ist vorbei.** Sagt der Spieler Ja, endet die Tour in den Szenen sofort, und im Bericht steht zum Beispiel „umgekehrt und heil unten“. In Wirklichkeit ist die Gruppe noch am Berg (`Szenen/Szenenfolge.cs:55` und `:89`).
2. **Ausweg „Weniger Lager“, danach falscher Gipfel.** Die Strecke zwischen den Lagern wird nicht neu eingeteilt. Am Everest endete der Gipfelgang bei 7.933 m und zählte als Gipfel, der Berg hat 8.831 m (`Leiten/ExpeditionMorgen.cs:108`).
3. **Spielstand, der sich nicht mehr laden lässt.** Geht eine geteilte Gruppe zu den anderen zurück, um zu helfen, bleibt ihr alter Führer eingetragen, obwohl niemand mehr in ihr ist (`Notfall/BergtourNotfall.cs:198`, `Entscheiden/BergtourSpeicher.cs:92`).
4. **Tod ohne Eintrag.** Stirbt jemand, während die Gruppe ihr Lager für die Nacht baut, steht das nirgends (`Entscheiden/BergtourGehen.cs:208`).
5. **Sauerstoff vermehrt sich.** Wird ein Gipfelgang abgesagt, kommen die Flaschen zurück ins Lager und bleiben zugleich voll am Körper (`Leiten/ExpeditionTag.cs:168` und `:180`).

Zu 1 bis 5, damit man es nachstellen kann:

| Nr | Auslöser | Stand `12580ac5`, vor FIX-6 |
|---|---|---|
| 1 | Eiger, Mittellegigrat 1966, ein zweites Team dahinter, dort ein gebrochenes Bein. Der Spieler wird gefragt und sagt Ja. In 3 von 3 Fällen war das Spiel vorbei, die Gruppe stand noch auf „bei anderen“ | **Behoben** mit S6.4 (`Szenenfolge.Hilft`). Nachgestellt, 5 von 5 Mal läuft die Zeit weiter, bis die Gruppe unten ist |
| 2 | Everest Südseite, 12 und 20 Leute, Können 8, am Tag 25 `Waehle(2, WenigerLager)`. Der Leiter wählt es auch von selbst, das kam in 199 Expeditionen dreimal vor. Es fehlt der Aufruf von `Expeditionskarte.Setze` | Nachgestellt, noch da, jetzt Zeile 112 |
| 3 | Mönch 1975, zu fünft, einer in Not, zwei gehen los und kommen zurück. 3 von 1.700 Touren am Eiger ließen sich danach nicht laden | **Behoben**, der Führer wird jetzt ausgetragen (`BergtourNotfall.cs:213`), nur gelesen |
| 4 | Wadi Rum, Towering Inferno 1998, zu viert, einer mit sehr schwerem Beinbruch. Er muss beim Bauen mitarbeiten und stirbt dabei. Nach `Arbeite` fehlt der Aufruf von `Pruefe`. 2 von 300 Touren dort | Unverändert, jetzt Zeile 215 |
| 5 | Ausgedachter Everest aus den Prüfungen, 15 und 7 Leute. An drei Tagen hintereinander abgesagt, danach hatten beide je 85 Teile am Körper, das sind über fünf volle Flaschen | Unverändert, jetzt Zeile 172 und 184 |

6. **(A) Tour im Januar 1963 stürzt beim Start ab.** Die Tour beginnt dann am 1. Januar. Ist an diesem Tag kein gutes Wetter, sucht das Spiel auch einen Tag davor, und so weit reicht die Welt nicht zurück. In 24 von 50 Welten am Eiger und 19 von 50 im Yosemite. Januar 1963 kann man in der Auswahl einstellen. Stelle `Entscheiden/Vorausschau.cs:248`. Soll: Tage vor dem Beginn der Welt überspringen. Bei `12580ac5` noch da.
7. **(B) Endet die Expedition, sind alle sofort unten.** Wer dann noch in einem Lager am Berg ist, muss nie absteigen. Everest, Tag 40, vier Kletternde in Lager 1 auf 6.276 m, einer davon mit gebrochenem Bein, der Spieler bricht ab. Am selben Tag beginnen alle den Heimweg. In 45 Expeditionen am Guggi waren am Ende 255 Leute noch oben, in 25 am Everest 155. Stellen `Leiten/ExpeditionMorgen.cs:12` (`Schluss`) und `Leiten/SpielkernExpedition.cs:78`. Soll: Sie steigen erst ab, mit Gefahr, Zeit und Essen, wer liegt, wird geholt. Im Konzept und in den Aufträgen habe ich keine Stelle gefunden, die es anders erlaubt. Bei `12580ac5` noch da.
8. **(B) Beim Zuschauen am Ausgangspunkt hungert man.** Westflanke 1966, zwei Leute mit je 4 Rationen, `Spaehe(Zuschauen, 10)`. Danach haben beide mittleren Hunger, obwohl sie unten essen, was dort liegt. Die Rationen werden erst nach dem letzten Tag wieder aufgefüllt, und die halben Rationen bleiben eingeschaltet. Stelle `Entscheiden/BergtourSpaehen.cs:46`, ebenso `WarteUnten` in Zeile 50. Soll: jeden Tag auffüllen, `HalbeRationen` zurücksetzen. Bei `12580ac5` noch da.
9. **(B) Eine Lawine trifft ein Lager, und die Expedition merkt es nicht.** Löst eine Gruppe, die Feld für Feld geht, eine Lawine oder Eis aus, wird das Lager nur im Lagerbuch gelöscht. Everest, Tag 25, Lager 2 mit `Lagerbuch.Zerstoere` getroffen, das ist derselbe Aufruf wie in `Bewegung/UnterwegsBerg.cs:64`. Danach steht das Lager in der Expedition weiter, alle Vorräte sind da, sieben Leute schlafen dort, und es stehen umsonst neue Zelte. Stellen `Leiten/Expeditionskarte.cs:86` (`Eigenes` nimmt auch Lager, die weg sind) und `:92`. Soll: Das Lager ist auch für die Expedition verloren.
10. **(B) Nach dem Laden wird neu gewürfelt, ob sie merken, dass sie sich verirrt haben.** Wetterhorn 1963, zu sechst, verirrt und noch nicht bemerkt, gerade ist eine Frage offen. Speichern und Laden gibt einen zweiten Wurf, wer oft lädt, merkt es also sicher. Der Wurf liegt vor der Frage, und nach dem Laden läuft der Schritt noch einmal. Stelle `Entscheiden/Bergtour.cs:131`. Soll: Bei offener Frage kein neuer Wurf.
11. **(B) Teilt sich eine Gruppe, wird aus einem Zelt zwei.** Mit 2, 3 oder 4 Leuten und einem Zelt haben danach beide Teile eines. Stelle `Entscheiden/BergtourEntscheiden.cs:335`, die neue Gruppe bekommt es, der alten wird es nicht genommen. Soll: Nur eine hat es. Bei `12580ac5` noch da. Die Medizin wird dort inzwischen richtig geteilt.
12. **(B) Wer noch nachkommt, wird beim Heimweg vergessen.** Everest, Nr 2 kommt laut Plan in sechs Tagen nach, der Spieler bricht vorher ab. Beim Rückmarsch fehlt Nr 2 und steht auch nicht unter denen, die allein heimgehen. Stelle `Leiten/SpielkernExpedition.cs:78`, `Da` lässt Leute mit `KommtAm` weg. Soll: Sie treffen sich unterwegs und gehen mit. Bei `12580ac5` noch da.
13. **(C) Zwei Lager in einer Nacht zerstört.** Die Leute aus dem oberen kommen in das darunter, das in derselben Nacht auch zerstört wurde, und schlafen dort ohne Zelt. Vier Leute, ausgedachter Everest, Lauf 38, Tag 19. Stelle `Leiten/ExpeditionTag.cs:241`. Soll: bis zum nächsten Lager, das noch steht.
14. **(C) Die Leitung ist schon abgeholt und führt noch einen Tag.** Wer mit dem Hubschrauber geholt wird, gilt erst nach der Wahl der neuen Leitung als weg. Guggi, Lauf 7, Tag 28. Stelle `Notfall/Expeditionsnot.cs:59`. Soll: Danach gleich jemand anderen bestimmen.
15. **(C) Eigene Linien bekommen nach dem Laden andere Nummern.** Schon das Suchen nach einem Umweg zählt weiter. Nach dem Laden mit offener Frage wird noch einmal gesucht, dann heißt dieselbe Linie „linie|5“ statt „linie|4“. Bei 7 von rund 900 geladenen Touren. Stelle `Linien/Linienplaner.cs:467` mit `Linien/Linienbuch.cs:21`. Soll: Eine Nummer erst vergeben, wenn die Linie gegangen wird.
16. **(B) Nach dem Laden schätzt das Team dieselbe Gefahr anders.** Das Spiel merkt sich Schätzungen und rechnet erst neu, wenn sich an den Leuten viel ändert. Nach dem Laden ist alles Gemerkte weg. Wadi Rum, Thamudic Way 1966, zu dritt, Frage beim Abstieg: Ohne Laden steht beim Biwak Gefahr 49 und 183 Stunden, nach Speichern und Laden Gefahr 37 und 164 Stunden. In einem anderen Fall kam die Gruppe danach anders voran. Stelle `Entscheiden/Vorausschau.cs:148` (`Stelle` mit `_gemerkt`) am Stand `ff815966`. Soll: Mit und ohne Laden dieselben Zahlen.

## Am neuesten Stand nachgesehen

Nachgestellt am Stand `0510e54f`, mit denselben Programmen wie vorher, soweit nichts anderes dabeisteht.

| Fund | Ergebnis |
|---|---|
| 1 | Nach dem Ja läuft die Zeit weiter, bis beide Gruppen unten sind |
| 2 | Nach „Weniger Lager“ geht der letzte Weg bis 8.831 m |
| 3 | 750 Touren, 264 davon mittendrin gespeichert und geladen, alle ließen sich laden |
| 4 | In denselben Touren kein Tod mehr ohne Eintrag |
| 5 | 59 Expeditionen, an keinem Tag mehr Flaschen als vorher |
| 6 | 100 Welten, kein Absturz (Stand `ff815966`) |
| 7 | Nach dem Abbrechen läuft die Expedition weiter, bis alle unten sind (Stand `ff815966`). Siehe Vermutung 1 |
| 8, 12 | Behoben (Stand `ff815966`) |
| 9 | Kein Lager steht mehr in der Expedition, das im Lagerbuch weg ist (Stand `ff815966`) |
| 10, 15, 16 | Mit und ohne Laden kommt dieselbe Frage mit denselben Zahlen und dieselbe Linie |
| 11 | Zu zweit bleibt es ein Zelt. Ab drei Leuten zählt es als zwei Zelte (P69), so hat es FIX-6 begründet |
| 13 | In 59 Expeditionen schläft niemand mehr in einem Lager, das weg ist |
| 14 | Nicht selbst nachgestellt, FIX-6 hat eine Prüfung dafür |

Nach dem Laden sind heute noch zwei innere Merkwerte anders: der zuletzt gemerkte Grund einer Entscheidung und der Beginn der Woche, wenn jemand allein geht. Auf die Tour wirkte sich das nicht aus, deshalb kein Fund.

Die Spur „Absturz in der Expedition (leerer Verweis)“ aus dem Auftrag FIX-6 war kein Fehler im Spiel. Bei sehr schwachen Teams gibt der Planer absichtlich keinen Plan zurück, und mein Prüfprogramm hat das nicht abgefangen.

## Vermutungen, nur gelesen

1. **Heimweg während des Abstiegs.** `Leiten/SpielkernExpedition.cs`, `BeginneRueckmarsch` fragt nicht, ob noch jemand oben ist. Ruft eine Seite das nach dem Abbrechen zu früh auf, sind wieder alle sofort unten. Mein Programm konnte das am Stand `ff815966`. Im Spiel ruft es bisher keine Seite auf.
2. **Meldung doppelt nach dem Laden.** Dass sie vor einer Engstelle schon Schlange standen (`Berggruppe.GewartetAn`) und dass sie jemanden über sich bemerkt haben (`Gemeinschaft._ueber`), steht nicht im Spielstand.
3. **Meldung fehlt am Tag des Ladens.** Welche Etappen Firmengruppen heute gehen (`Firmenteam.Heute`), steht nicht im Spielstand.
4. **Überspringen sagt immer Ja.** Fragt ein anderes Team, etwa um Hilfe, antwortet das Spiel beim Überspringen ohne Abwägen mit Ja (`Szenen/Szenenfolge.cs:55`).
5. **Auf eigene Faust zum Gipfel.** Wer am selben Tag erst ins oberste Lager steigt oder noch im vorletzten ist, darf trotzdem los (`Leiten/ExpeditionTag.cs`, `AufEigeneFaust`). In meinen Läufen kam es nie vor.
6. **Erkundung mit leerer Liste stürzt ab.** `Leiten/SpielkernSpaehen.cs:22` nimmt die erste Person, bevor geprüft wird, ob jemand da ist.
7. **Von Hand veränderter Spielstand.** Eine Leitung mit einer Nummer, die es nicht gibt, wird geladen und führt später zum Absturz. Einer von 240 absichtlich beschädigten Ständen, sonst wurden 159 klar abgelehnt und 80 liefen weiter.
8. **Mut beim Anmarsch.** Nach dem Laden wird er aus dem heutigen Können gerechnet, nicht aus dem vom Start (`Leiten/Marsch.cs`).

## Was gelaufen ist, Stand `b38cdf39`

| Lauf | Zahl | Ergebnis |
|---|---|---|
| Gewürfelte Touren mit Verletzungen, Teilen und Zusammengehen (Eiger, Yosemite, Wadi Rum, Everest) | 2.450 | Rund 830 mal mittendrin geladen, 81 davon im Notfall. Funde 3, 4, 6, 10, 15 |
| Expeditionen ganz durch | 269 | 199 ausgedachte, 45 am Guggi, 25 am Everest. 65 mal mittendrin geladen, 8 davon in einer Etappe, danach immer gleich weiter. Funde 2, 5, 7, 13, 14 |
| Tage mit mehreren Teams | 30 | 22 mal geladen, 9 davon im gemeinsamen Verbund, in Ordnung |
| Touren in Szenen | 100 | In Ordnung bis auf Fund 1 |
| Märsche | 340 | In Ordnung |
| Beschädigte Spielstände | 240 | Siehe Vermutung 7 |
| Vorhandene Prüfungen der betroffenen Bereiche | alle | Grün bis auf zwei Zeitprüfungen. Der Rechner war belegt, das zählt nicht. Eine Prüfung zu gesperrten Dateien ist hier rot, weil auf diesem Rechner alles gelesen werden darf |

## Gelesene Dateien

Jede einmal ganz, bei den alten Ordnern jede Änderung seit Runde 1.

- [x] **Entscheiden** (20): Bergereignis.cs, Berggruppe.cs, Bergtour.cs, BergtourAndere.cs, BergtourEntscheiden.cs, BergtourEreignisse.cs, BergtourGehen.cs, BergtourHelfen.cs, BergtourSpaehen.cs, BergtourSpeicher.cs, Entscheidung.cs, Entscheidungsregeln.cs, Entscheidungstexte.cs, Gemuet.cs, Mitglied.cs, Person.cs, Routenpruefung.cs, SpielkernEntscheiden.cs, Vorausschau.cs, Wesen.cs
- [x] **Leiten** (28): Akklimatisierungsplaner.cs, Aufbauplaner.cs, Basislagerregeln.cs, Beziehungen.cs, Erzaehlen.cs, Expedition.cs, ExpeditionLager.cs, ExpeditionMorgen.cs, ExpeditionNot.cs, ExpeditionSpaehen.cs, ExpeditionTag.cs, Expeditionskarte.cs, Expeditionsplaner.cs, Expeditionsteile.cs, Gipfelwahl.cs, Gruppenplan.cs, Krisenregeln.cs, Leitentexte.cs, Leiterregeln.cs, Marsch.cs, Marschregeln.cs, SpielkernExpedition.cs, SpielkernHeimweg.cs, SpielkernLeiten.cs, SpielkernSpaehen.cs, Tourverlauf.cs, Umplanen.cs, Zusammenhalt.cs
- [x] **Lager** (7): Abnutzung.cs, Lager.cs, Lagerplaner.cs, Lagerregeln.cs, Packliste.cs, SpielkernLager.cs, Vorraete.cs
- [x] **Linien** (10): Bergbild.cs, Direttissima.cs, Linie.cs, Linienbuch.cs, Linienende.cs, Linienmeinung.cs, Linienplaner.cs, Linienregeln.cs, Neuheit.cs, SpielkernLinien.cs
- [x] **Wert** (7): Leistung.cs, Rekordbuch.cs, SpielkernWert.cs, Tourbericht.cs, Tourgefahr.cs, Tourwertung.cs, Wertregeln.cs
- [x] **Notfall** (9): BergtourNotfall.cs, BergtourSuche.cs, Expeditionsnot.cs, Heimweg.cs, Notfallregeln.cs, Notfalltexte.cs, Notlage.cs, SpielkernNotfall.cs, Verschollene.cs
- [x] **Teams** (13): Andrang.cs, Begegnung.cs, Firmen.cs, Gemeinschaft.cs, Helfen.cs, Hobbyleute.cs, Konkurrenz.cs, SpielkernSteine.cs, SpielkernTeams.cs, Tage.cs, Team.cs, Teamregeln.cs, Teilen.cs
- [x] **Szenen** (8): Beobachter.cs, Erzaehler.cs, Lagerszenen.cs, SpielkernSzenen.cs, Szene.cs, Szenenfolge.cs, Szenenregeln.cs, Tourende.cs
- [x] **Spielstand** (3): Abzug.cs, Spielstand.cs, SpielstandDatei.cs
- [x] **Änderungen in den alten Ordnern** (57): Bergtexte.cs, Bewegung/Bewegungsregeln.cs, Bewegung/Fixseile.cs, Bewegung/Fussweg.cs, Bewegung/Geher.cs, Bewegung/Sicherung.cs, Bewegung/SpielkernBewegung.cs, Bewegung/Steckend.cs, Bewegung/Stellenrechnung.cs, Bewegung/Stueck.cs, Bewegung/Unterwegs.cs, Bewegung/UnterwegsBerg.cs, Bewegung/UnterwegsWurf.cs, Bewegung/Verhaeltnisse.cs, Bewegung/Vorgehen.cs, Bewegung/Weg.cs, Daten/DatenLader.cs, Daten/Karten.cs, Daten/Massiv.cs, Daten/MassivTeile.cs, Daten/Packung.cs, Daten/daten_pflicht.json, Gefahren/Gefahrenlage.cs, Gefahren/Gefahrenregeln.cs, Gefahren/Kletternde.cs, Gefahren/Lawinenhaenge.cs, Gefahren/Treffer.cs, Kletterer/Anlage.cs, Kletterer/Aussehen.cs, Kletterer/Bezeichnungen.cs, Kletterer/Hochtraeger.cs, Kletterer/Kartei.cs, Kletterer/NeuerKletterer.cs, Kletterer/SpielkernKletterer.cs, Kletterer/Startregeln.cs, Kletterer/Teamwahl.cs, Kletterer/Vorlagen.cs, Koerper/Abzuege.cs, Koerper/Hoehe.cs, Koerper/Kaelte.cs, Koerper/Koerper.cs, Koerper/KoerperAbfragen.cs, Koerper/Koerperregeln.cs, Koerper/Krankheiten.cs, Koerper/SpielkernKoerper.cs, Spielkern.cs, Texte.cs, Welt/EigeneKarte.cs, Welt/Routensicht.cs, Welt/Schnee.cs, Welt/Sicht.cs, Welt/Spuren.cs, Welt/Tageslicht.cs, Welt/Weltjahr.cs, Welt/Wissensregeln.cs, Zufall.cs, kern.csproj

## Nicht geprüft

- Oberfläche und Seiten, auch ihre Änderungen seit Runde 1 (gehört zu S6.4), und das Abenteuer (S8).
- Windows, langsame Platten und gesperrte Dateien.
- Tempo. Der Rechner war durch andere Arbeiten belegt, Messungen hätten nichts gesagt.
- Der Code, der nach `b38cdf39` dazukam. Davon habe ich nur angesehen, was die Funde betrifft.

## Verdrehte Stellen

Verdreht wurde immer nur in einer Kopie außerhalb des Projekts, im Spiel ist nichts zurückzunehmen. „Niemand“ heißt, die angegebenen Prüfungen blieben alle grün.

| Nr | Datei | Was verdreht war | Am Stand `b38cdf39` erkannt von | Heute erkannt von |
|---|---|---|---|---|
| 1 | `Entscheiden/Entscheidung.cs` | allein weiter ohne Sicherheitsabstand | **niemand** | `LueckenTests.L1_L4_Allein_mit_Abstand_und_der_Auftrag` |
| 2 | `Entscheiden/Entscheidung.cs` | Kranke dürfen allein als Gruppe weggeschickt werden | **niemand** | `LueckenTests.L2_Kranke_nicht_allein` |
| 3 | `Entscheiden/Entscheidung.cs` | Aussicht auf Hilfe viel zu gut geschätzt | `NotfallregelnTests.Helfen_und_den_Weg_wiederfinden_wie_in_P170` |  |
| 4 | `Entscheiden/Entscheidung.cs` | Auftrag zählt für Verantwortungsbewusste nicht doppelt | **niemand** | `LueckenTests.L1_L4_Allein_mit_Abstand_und_der_Auftrag` |
| 5 | `Entscheiden/Bergtour.cs` | Umkehrzeit gilt drei Stunden zu spät | **niemand** | `LueckenTests.L5_Umkehrzeit_gilt_sofort` |
| 6 | `Entscheiden/BergtourGehen.cs` | ohne Essen wird man trotzdem satt | **niemand** | zählt nicht, siehe oben |
| 7 | `Entscheiden/BergtourSpeicher.cs` | verbrauchte Haken stehen nicht im Spielstand | **niemand** | `LueckenTests.L7_Haken_im_Spielstand` |
| 8 | `Entscheiden/BergtourSpaehen.cs` | Zuschauen am Berg geht auch ohne Essen | `SpaehenTests.Auf_einer_Tour` |  |
| 9 | `Entscheiden/BergtourGehen.cs` | wer schläft, erholt sich nur wie beim Rasten | **niemand** | `LueckenTests.L6_L9_Essen_und_Schlaf` |
| 10 | `Leiten/Krisenregeln.cs` | enge Freunde trauern nicht länger | **niemand** | `LueckenTests.L10_L11_Nach_dem_Unglueck` |
| 11 | `Leiten/Krisenregeln.cs` | Hochträger hören nach einem Unglück nie auf | **niemand** | `LueckenTests.L10_L11_Nach_dem_Unglueck` |
| 12 | `Leiten/ExpeditionTag.cs` | Flaschen unterwegs kosten nichts | **niemand** | **niemand** |
| 13 | `Leiten/ExpeditionTag.cs` | Leute bleiben in einem Lager, das weg ist | **niemand** | `Fix6Tests.Fund_9_Lawine_ins_Lager` |
| 14 | `Leiten/ExpeditionTag.cs` | ein zerstörtes Lager verliert nichts | **niemand** | **niemand** |
| 15 | `Leiten/ExpeditionMorgen.cs` | stirbt der Leiter, führt danach ein Hochträger | **niemand** | **niemand** |
| 16 | `Leiten/Marsch.cs` | auf dem Anmarsch wird nichts gegessen | **niemand** | `LueckenTests.L16_Anmarsch_kostet_Essen` |
| 17 | `Leiten/SpielkernLeiten.cs` | die Medizin kommt nie zurück | **niemand** | `LueckenTests.L17_Medizin_kommt_zurueck` |
| 18 | `Lager/Lager.cs` | Lager auf dem Gletscher verschwinden nie | `LagerTests.Auf_dem_Gletscher_ist_ein_Lager_irgendwann_verloren` |  |
| 19 | `Lager/Lager.cs` | Schneelast drückt keine Zelte ein | **niemand** | **niemand** |
| 20 | `Lager/Lagerregeln.cs` | gutes Einteilen spart kein Essen | `LagerTests.Mit_Ueberleben_reicht_das_Essen_laenger` |  |
| 21 | `Wert/Tourwertung.cs` | Flaschensauerstoff mindert den Wert nicht | `TourwertungTests.Expedition_verteilt_nach_Rolle_und_zaehlt_die_Hochtraeger` |  |
| 22 | `Wert/Tourwertung.cs` | fremde Fixseile zählen beim Rang nicht | `TourwertungTests.Am_hohen_Berg_zaehlen_Fixseile_Alleingang_Winter_und_die_andere_Seite` |  |
| 23 | `Wert/Tourwertung.cs` | Zeitrekord auch, wenn man langsamer war | `LaengeTests.Wer_verlaengert_bekommt_mindestens_so_viel_wie_fuer_die_Wiederholung` |  |
| 24 | `Wert/Tourwertung.cs` | erste Frau zählt nie | `TourwertungTests.Erste_Frau_und_Drama` |  |
| 25 | `Linien/Linienbuch.cs` | nach dem Laden bekommen neue Linien alte Nummern | `LinieTests.SpielstandHaeltLinien` |  |
| 26 | `Notfall/Notfallregeln.cs` | der Hubschrauber fliegt nachts | `NotfallregelnTests.Wer_von_aussen_kommt_haengt_an_Gegend_und_Jahr` |  |
| 27 | `Notfall/Notlage.cs` | wer Hilfe holt, ist nach dem Laden vergessen | `NotfalltourTests.Mitten_im_Notfall_gespeichert_geht_es_genauso_weiter` |  |
| 28 | `Notfall/Notlage.cs` | die Zahl der Suchrunden geht beim Laden verloren | `NotfalltourTests.Mitten_im_Notfall_gespeichert_geht_es_genauso_weiter` |  |
| 29 | `Notfall/BergtourNotfall.cs` | für eine Rettung ist niemand dankbar | `NotfalltourTests.Wer_Hilfe_holt_und_wer_dann_kommt` |  |
| 30 | `Notfall/Verschollene.cs` | wer unter Eis liegt, wird sofort gefunden | `NotfallregelnTests.Verschwundene_und_wer_sie_findet` |  |
| 31 | `Notfall/BergtourNotfall.cs` | Rettern passiert nie etwas | **niemand** | **niemand** |
| 32 | `Notfall/BergtourSuche.cs` | kein Toter wird je hinuntergebracht | `NotfalltourTests.Begleiten_und_Tote_mitnehmen` |  |
| 33 | `Teams/Gemeinschaft.cs` | Konkurrenten lassen einander vorbei | `MehrereTeamsTests.An_der_Engstelle_wird_gewartet_und_vorgelassen` |  |
| 34 | `Teams/Begegnung.cs` | Weitererzähltes wird nicht ungenauer | **niemand** | **niemand** |
| 35 | `Teams/Firmen.cs` | Firmengruppen verunglücken wie ein Einzelner | **niemand** | `LueckenTests.L35_Grosse_Firmengruppen_trifft_es_oefter` |
| 36 | `Teams/Tage.cs` | wen man heute schon traf, ist nach dem Laden vergessen | `TeamsMiteinanderTests.Gespeichert_und_geladen_geht_es_genauso_weiter` |  |
| 37 | `Teams/Teilen.cs` | eine Hütte ist nie voll | `MehrereTeamsTests.In_der_vollen_Huette_bleibt_der_Boden` |  |
| 38 | `Teams/Helfen.cs` | Helfer kommen ohne Kraftverlust an | **niemand** | **niemand** |
| 39 | `Szenen/Szenenfolge.cs` | nach Fehlversuchen wird nie wieder gefragt | **niemand** | **niemand** |
| 40 | `Szenen/Szene.cs` | der rote Streifen fehlt nach dem Laden | `SzenenTests.Gespeichert_und_geladen_erzaehlt_es_genauso_weiter` |  |
| 41 | `Szenen/Erzaehler.cs` | derselbe Satz kommt immer wieder | `SzenenTests.Ganze_Touren_laufen_als_Text_durch` |  |
| 42 | `Szenen/Tourende.cs` | der Bericht nennt die Toten nicht | **niemand** | **niemand** |
| 43 | `Szenen/Lagerszenen.cs` | im Lager steht jeden Tag dasselbe | **niemand** | **niemand** |
| 44 | `Spielstand/SpielstandDatei.cs` | vor dem Umbau gibt es keine Sicherung | `SpielstandTests.Aelterer_Stand_wird_gesichert_und_Schritt_fuer_Schritt_auf_die_neue_Version_gebracht` |  |
| 45 | `Spielstand/Abzug.cs` | nach missglücktem Laden bleibt Neues stehen | `SpielstandSeitenTests.Geht_das_Laden_nicht_laeuft_das_alte_Spiel_unveraendert_weiter` |  |
| 46 | `Spielkern.cs` | fehlt ein Teil der Datei, merkt es niemand | `Fix4Tests.Fehlt_ein_ganzer_Teil_gibt_es_eine_klare_Meldung` |  |
| 47 | `Leiten/SpielkernExpedition.cs` | unterwegs verlorene Lasten sind trotzdem da | **niemand** | **niemand** |
| 48 | `Leiten/ExpeditionMorgen.cs` | der Ausweg Weniger Lager tut nichts | `ExpeditionTests.Ein_Lager_ist_weg` |  |
| 49 | `Leiten/ExpeditionTag.cs` | abgesagter Gipfelgang verbraucht die Flaschen | **niemand** | **niemand** |
| 50 | `Linien/Direttissima.cs` | auch eine krumme Linie ist eine Direttissima | `LinienplanerTests.Direttissima_ist_nur_was_gerade_hinaufgeht` |  |
| 51 | `Linien/Linienende.cs` | an steckenden Ständen kann man nicht abseilen | `KurzeRoutenTests.Andere_Kletterer_bekommen_kurze_Routen_mit_derselben_Suche` |  |

## Abnahme durch den Betreuer (25.12.2026)

Angenommen. Die zwölf fehlenden Prüfungen und die zwei Vermutungen (Heimweg, solange noch jemand oben ist, und das immer gleiche Ja beim Überspringen) kommen nach der Coding-Pause.
