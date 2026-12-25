# FIX-6, Fehler im Code aus RED-C Runde 2 (S4c, 25.12.2026)

Alle 16 Funde, die Spuren und der Nachtrag aus FIX-5b sind erledigt. Zu jedem Fund gibt es eine Prüfung in `kern.tests/Suche/Fix6Tests.cs`, die ohne die Korrektur rot ist. Funde 1 und 3 waren schon behoben, dafür habe ich die Korrektur zum Beweis kurz herausgenommen.

## Je Fund eine Zeile

| Fund | Was jetzt gilt | Wo | Prüfung |
|---|---|---|---|
| 1 Hilfe beendet die eigene Tour | War behoben (S6.4), auch mit Speichern mittendrin | `Szenenfolge.Hilft` | `Fund_1` |
| 2 Weniger Lager, falscher Gipfel | Aus den zwei Etappen um das Lager wird eine, der Gipfelgang endet auf dem Gipfel. Vermisste und Meldungen ziehen mit um | `ExpeditionMorgen.cs`, `Expeditionskarte.OhneLager` | `Fund_2` |
| 3 Stand lädt nach Hilfe nicht | War behoben | `BergtourNotfall.cs` | `Fund_3` |
| 4 Tod beim Bauen ohne Eintrag | Steht im Verlauf, wird erzählt, die anderen erleben es mit. Gilt auch beim Graben einer Schneehöhle und beim Suchen des Wegs | `BergtourGehen.Arbeiten` | `Fund_4` |
| 5 Sauerstoff vermehrt sich | Wer in einem Lager ankommt, legt seine Flaschen dort ab, angebrochene bleiben angebrochen | `ExpeditionWeg.LegtFlaschenAb` | `Fund_5` |
| 6 Absturz im Januar 1963 | Tage vor dem Beginn der Welt werden übersprungen | `Vorausschau.GuteZeit` | `Fund_6` |
| 7 Am Ende sind alle sofort unten | Nach dem Abbruch steigen erst alle ab, mit Gefahr, Zeit und Essen, wer liegt, wird getragen oder geholt. Zu Ende ist sie, wenn keiner mehr oben ist und keiner mehr gesucht wird | `ExpeditionMorgen.cs`, `ZiehtAb` | `Fund_7` |
| 8 Hunger am Ausgangspunkt | Unten isst man jeden Tag, was dort liegt, halbe Rationen hören auf | `BergtourGehen.Vor` | `Fund_8` |
| 9 Lawine trifft ein Lager | Das Lager ist auch für die Expedition weg, mit den Vorräten, und es wird gemeldet | `ExpeditionNot.Zelte` | `Fund_9` |
| 10 Neuer Wurf nach dem Laden | Eine offene Frage steht nach dem Laden gleich wieder da, ohne neuen Wurf | `Bergtour.StelleFrageWieder` | `Fund_10` |
| 11 Aus einem Zelt werden zwei | Ein Zelt ist für zwei (P69). Reichen die Zelte nach dem Trennen nicht für beide Teile, hat sie der Teil mit dem Verletzten, sonst der größere. Aus dem einen Zelt von zwei Leuten werden also nie zwei, vier Leute haben aber zwei Zelte und dürfen je eines mitnehmen | `BergtourEntscheiden.Spalte` | `Fund_11` |
| 12 Wer nachkommt, wird vergessen | Er geht mit heim | `SpielkernExpedition.cs` | `Fund_12` |
| 13 Zwei Lager in einer Nacht zerstört | Sie steigen bis zum nächsten ab, das noch steht | `ExpeditionTag.Raeume` | `Fund_13` |
| 14 Geholter Leiter führt weiter | Noch am selben Tag leitet jemand anderes | `Expedition.NachAbholung` | `Fund_14` |
| 15 Andere Nummern nach dem Laden | Dieselbe gesuchte Linie heißt immer gleich, Suchen verbraucht keine Nummer | `Linienbuch.Suchkennung` | `Fund_15` |
| 16 Nach dem Laden andere Zahlen | Die Leute hatten sich Schätzungen gemerkt, die nicht im Spielstand stehen. Beim Speichern und vor jeder Frage an den Spieler wird neu geschätzt | `Vorausschau.Vergiss` in `Entscheide`, `EntscheideNot`, `Speicherstand` | `Fund_16` |

## Spuren, Nachtrag und eigene Funde

| Was | Ergebnis |
|---|---|
| Absturz in der Expedition (leerer Verweis) | Kam im eigenen Lauf kein einziges Mal mehr vor. Die alte Ursache habe ich nicht einzeln gefunden |
| „Die Tour hat keine Frage mehr“ | Nachgestellt und behoben, mit Fund 10 |
| Leute oben, Expedition zu Ende | Behoben mit Fund 7. Vorher in etwa jeder zweiten zufälligen Expedition |
| Leiter fort, obwohl er lebt | Behoben mit Fund 14 |
| Nach dem Laden minimal anders | Dieselbe Ursache wie Fund 16, behoben |
| Eigener Fund, Tod ohne Meldung in der Expedition | Wer erfror oder auf der Etappe starb, stand nirgends. Jetzt gemeldet oder vermisst |
| Eigener Fund, Helfer doppelt | Dieselben Leute brachen zu zwei Verletzten gleichzeitig auf |
| Sauerstoff abgeben | Neuer Knopf im Notfall, „Sauerstoff abgeben“ und „Give them some of your oxygen“. Danach entscheidet man weiter |
| Fester Partner zum Start | Gilt sofort als fester Seilpartner, `Seilpartner.BeginneFest` |
| Andere Teams mit Lagern (FIX-5b) | Kennen Rivalen, Zuschauer und den Block im Kopf, auch nach dem Laden |
| Rote Prüfung in `kern/Teams` (FIX-5b) | Wieder grün, sie sucht jetzt weiter, bis ein gemeinsames Seil vorkommt |

Dazu alle verdrehten Stellen, die RED-C bis jetzt als unbemerkt gemeldet hat. Sie fallen jetzt auf (`kern.tests/Suche/LueckenTests.cs`, mit absichtlich verdrehtem Code nachgewiesen).

Zwei weitere alte Prüfungen waren schon vor FIX-6 rot, weil sie ein bestimmtes Wetter brauchen (`SicherungTests` Fixseile, `Fix4Tests` N59). Sie suchen sich jetzt einen passenden Tag. `TexteTests` hielt zwei Dateinamen von WM-E für Texte, das ist auch behoben.

## Der Suchlauf

`dotnet run -- zufall expedition` oder `zufall szenen`, mit `--nr` ein einzelner Lauf, mit `--spur` steht dabei, was er tut. Mit `zwilling-szenen` und `zwilling-expedition` läuft jeder Lauf einmal mit und einmal ohne Laden, beides muss gleich enden.

| Lauf | Zahl | Abstürze und Widersprüche | Dabei |
|---|---|---|---|
| Expeditionen, jede vierte am Everest | 200 | **0** | 919 Mal geladen, 1.000 Etappen Feld für Feld gespielt |
| Touren in Szenen, Nose, Eiger-Nordwand, Westflanke, teils mit anderen Teams | 200 | **0** | 260 Mal geladen |
| Mit und ohne Laden | 40 Touren, 16 Expeditionen | **0** | Alle enden gleich |

Geprüft wird dabei nach jedem Tag, dass keine Vorräte unter null fallen, keine Flasche doppelt da ist, der Leiter da ist, jeder Tod gemeldet ist, niemand in zwei Gruppen steht und am Ende keiner vergessen wurde.

## Vorher und nachher

Ausgedachter Everest aus den Prüfungen, je 60 Expeditionen. Die Werte bleiben fast gleich, nur das Ende kommt ein bis zwei Tage später, weil jetzt wirklich abgestiegen wird.

| Leute und Können | Gipfel vorher | nachher | mit Toten vorher | nachher | Ende vorher | nachher |
|---|---|---|---|---|---|---|
| 12 und 20 Träger, Können 6 | 38 % | 37 % | 33 % | 35 % | Tag 76 | Tag 78 |
| 12 und 20 Träger, Können 8 | 75 % | 75 % | 28 % | 28 % | Tag 71 | Tag 72 |
| 12 und 20 Träger, Können 4 | 0 % | 0 % | 20 % | 20 % | Tag 80 | Tag 81 |

## Annahmen

1. Beim Abzug warten sie einen Sturm nur ab, solange im Lager Essen für alle liegt.
2. Nach 30 Tagen Abzug gilt als vermisst, wer immer noch oben liegt.
3. Von einem Lager, das eine Lawine trifft, bleibt nichts übrig. Bei einem Sturm bleibt wie bisher ein Rest.

## Fragen mit Vorschlag

1. **Wer gilt 1963 als fester Partner?** Die ausgelosten festen Partner vom Start gibt es im Code noch nicht, sie kommen mit der Karriere. Bis dahin zählen die echten Paare, die beide mindestens 70 Vertrauen und Sympathie haben, wie ein fester Partner im Konzept. Vorschlag: so lassen, und die Karriere ruft für die ausgelosten Partner dieselbe Stelle auf.
2. **Darf man den Abstieg am Ende überspringen?** Nach dem Abbrechen läuft die Expedition noch Tage weiter, bis alle unten sind. Vorschlag: Der Knopf „Weiter“ läuft dann von selbst bis unten durch und hält nur an, wenn etwas passiert.

## Für andere Chats

- **S6:** Nach dem Abbrechen ist die Expedition nicht sofort vorbei, `Expedition.ZiehtAb` ist dann wahr. Die Seite könnte das sagen, etwa mit „Abstieg“ im Kopf. Einen neuen Text habe ich dafür nicht angelegt.
- **S6 und S4d:** Der neue Knopf im Notfall heißt `Nothandlung.SauerstoffGeben` und kommt von selbst in die Szenen.
- **WM:** Ausgeloste feste Partner beim Start der Karriere mit `Seilpartner.BeginneFest(a, b)` eintragen.

## Abnahme durch den Betreuer (25.12.2026)

Angenommen, beide Fragen wie vorgeschlagen. Der Knopf, der bis unten durchläuft, und das Wort „Abstieg“ im Kopf der Seite kommen mit dem Nachtrag für S6 nach der Pause.
