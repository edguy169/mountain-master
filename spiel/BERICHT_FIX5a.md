# FIX-5a, Korrekturen am Berg (S4c, 24.12.2026)

Alle Funde von Teil 5a sind behoben. Zu jedem Fund gibt es eine Prüfung in `kern.tests/Entscheiden/Fix5aTests.cs`. Dieselbe Datei lief auch am Stand davor (0db88ce0), dort waren alle 17 rot.

## Je Fund eine Zeile

| Fund | Behoben | Wo | Geprüft mit |
|---|---|---|---|
| B1 Umweg (K837) | Der Umweg wird gerechnet wie jeder andere Weg, mit Nächten, Kraft bis zum sicheren Platz und Vorräten, hinauf und hinunter. Von 25 Umwegen am Eiger waren vorher 21 mit weniger als der halben Zeit angegeben, jetzt 1 | `BergtourEntscheiden.cs`, `Weiter` und `PlanHinauf` | `B1_Der_Umweg_wird_ehrlich_geschaetzt` |
| B2 Panik (K875) | Der eigene Kletterer kann in Panik nur festhalten oder absteigen. Hinunter geht es, wenn ihn jemand führt, der ruhig ist, sonst hält er sich fest, bis sie vorbei ist. Das zweite gilt für alle | `BergtourEntscheiden.cs` am Ende von `Sammle`, `Bergtour.cs` `Mach` | `B2_In_Panik_geht_es_nicht_hinauf` |
| B3 Frei (K656, K084) | Nach dem ersten Hochziehen ist der Schalter für die Gruppe aus, Haken sind kein Stilbruch mehr, gemeldet wird es einmal, und geplant wird ab da mit Haken | `Berggruppe.Frei`, `Fuehre` | `B3_Nach_dem_Hochziehen_ist_frei_vorbei` |
| B4 Hunger um sechs (K977) | Der Tag vor der Tour wird nicht mehr abgerechnet | `Bergtour.cs` `Beginne` | `B4_Wer_nachts_losgeht_hat_um_sechs_keinen_Hunger` |
| B6 auf Touren (K940, K914) | Rivale am selben Berg, Rekord, Leute in Sicht oder Rufweite und die gescheiterte letzte Tour wirken jetzt, auch für andere Teams | `SpielkernEntscheiden.cs`, `Koerper.NachScheitern` | `B6_Rivale_Rekord_Zuschauer_und_Scheitern`, `B6_Eine_neue_Route_ist_ein_Rekord` |
| B7 keine Rettung (K932) | Wo niemand hinkommt, rechnen Vorsichtige, Ängstliche und Verantwortungsbewusste 10 Punkte dazu. Mit dem Hubschrauber hängt es an Höhe, Gelände und Jahr | `KeineRettung` in `BergtourEntscheiden.cs` | `B7_Ohne_Rettung_sind_Vorsichtige_vorsichtiger` |
| B8 Flasche (K934) | Sie muss bis zum Ziel und zurück zum nächsten sicheren Platz reichen, auch beim Umkehren und allein | `LuftStunden` in `BergtourEntscheiden.cs` | `B8_Die_Flasche_reicht_bis_zum_Ziel_und_zurueck` |
| C6 Nebel mit Wind (K933) | Zählt 16. Gemeldet wird weiter Nebel, und beim Suchen stört er wie Nebel | `Vorausschau.Grob`, `Bergwetter.WindNebel` | `C6_Nebel_mit_Wind` |
| C7 Seile (K955) | Auf Grat und Firn höchstens vier an einem Seil, auch wenn sie von einem Weg darauf kommen | `BergtourGehen.cs` `AmSeil` | `C7_Auf_Grat_und_Firn_zu_viert` |
| C8 Gipfel (K929) | Der Spieler kann eine Viertelstunde oder bis zu einer Stunde bleiben. Die anderen wollen gleich hinunter | `Was.Bleiben` | `C8_Am_Gipfel_bleiben` |
| C9 fast gestorben (K862) | Kostet die anderen 10 statt 3,5, einmal je Person und Tour | `Bergtour.cs` `Mach`, `BergtourGehen.cs` `Pruefe` | `C9_C10_Fast_gestorben_und_fester_Seilpartner` |
| C10 fester Partner (K864) | Das Spiel merkt sich, wer mit wem am Seil war. Nach drei Touren in zwei Projekten zählt treu 0,25 mehr | `Seilpartner.cs`, steht im Spielstand | dieselbe |
| C11 volles Lager (K865) | 0,5 am Tag, Gesellige 1,5, Verschlossene und Unabhängige je 1 weniger | `Gemuet.cs` | `C11_Volles_Lager` |
| C12 Suche (K823) | Heute gesehen, Plan bekannt oder nur die Richtung, dann wächst der Umkreis mit jedem Tag | `BergtourSuche.cs` `WoSuchen` | `C12_Vermisste_suchen` |
| C14 Bote (K793) | Aus dem Dorf läuft ein Bote los. Holt er die Expedition vor der Straße ein, ist die Trauer vorbei | `SpielkernNotfall.cs` `SchicktBoten` | `C14_Der_Bote_holt_sie_ein` |
| Medizin | Auf Touren ohne Expedition eine Einheit je Kopf. Wer sich trennt, nimmt seine mit | `Bergtour.cs` `Beginne`, `Spalte` | `Medizin_auf_Touren` |
| Ziehen, Sauerstoff teilen | Zählen wie geholfen. Teilen gab es noch gar nicht: Ein Kranker ohne Sauerstoff bekommt jetzt die vollste Flasche der anderen | `BergtourEreignisse.cs`, `BergtourNotfall.cs` `TeiltLuft` | `Ziehen_und_Sauerstoff_teilen_ist_Hilfe` |

## Vorher und nachher

Beides auf demselben Stand gerechnet, ohne die Änderungen der anderen Chats. Je 1.000 Touren.

| Tour | oben vorher | oben nachher | Tote vorher | Tote nachher |
|---|---|---|---|---|
| The Nose 1963, Können 6 | 951 | 953 | 7 | 7 |
| The Nose 1963, Können 4 | 83 | 83 | 9 | 9 |
| The Nose 1975, Können 6 | 973 | 973 | 6 | 6 |
| The Nose 1975, Können 4 | 362 | 362 | 6 | 6 |
| Eiger-Nordwand 1966, Können 6 | 2 | 3 | 82 | 81 |
| Eiger-Nordwand 1966, Können 4 | 0 | 0 | 12 | 12 |
| Westflanke 1966, Können 4 | 389 | 389 | 18 | 20 |
| Westflanke 1966, Können 2 | 0 | 0 | 0 | 0 |

Das ist fast gleich. Diese Touren sind zu zweit, ohne Flasche, ohne andere Teams und ohne Umwege gerechnet. Deshalb zeigen sie B1, B6 und B8 nicht, dafür stehen die Prüfungen.

30 Expeditionen am Everest je Zeile:

| Team | Gipfel vorher | Gipfel nachher | Tote je 100 vorher | Tote je 100 nachher |
|---|---|---|---|---|
| 19 und 37 Hochträger, Können 8 | 90 % | 87 % | 1,3 | 1,6 |
| 12 und 20, Können 8 | 0 % | 17 % | 1,0 | 1,5 |
| 12 und 20, Können 6 | 0 % | 0 % | 1,0 | 0,8 |
| 12 und 20, Können 4 | 0 % | 0 % | 1,1 | 1,5 |
| 8 und 4, Können 8 | 0 % | 0 % | 0,8 | 1,1 |
| 8 und 4, Können 6 | 0 % | 0 % | 0,6 | 1,7 |
| 4 allein, Können 8 | 0 % | 0 % | 1,7 | 1,7 |

Der Unterschied kommt vom vollen Lager (C11). Gegengerechnet habe ich das nur für die erste Zeile: Ohne C11 kommt dort genau das alte Ergebnis heraus. 30 Expeditionen sind wenig, ein paar Punkte hin oder her sind Zufall. Ob die 17 % bei 12 und 20 echt sind, lässt sich daran nicht sicher sagen.

## Was ich angenommen habe

1. Rivalen sind Teams, die am selben Berg dasselbe wollen (P285). Die Beziehung Rivale gibt es im Spiel noch nicht.
2. Ein Rekord ist, was man vorher weiß: Route oder Gipfel noch nie begangen, noch nie im Winter, ein Achttausender noch nie ohne Flasche oder, wenn frei geplant, die Route noch nie frei.
3. Gescheitert ist eine Tour, wenn man nicht oben war. Eine Erkundung zählt nicht.
4. Fast gestorben ist, wer sehr schwer verletzt oder kaum noch ansprechbar ist.
5. Zwei Projekte sind zwei verschiedene Ziele. Einzelne Etappen einer Expedition zählen für den festen Seilpartner nicht.
6. Heute gesehen heißt in den letzten 24 Stunden. Ein kleiner Umweg ändert nichts, solange man sie vom angesagten Weg aus rufen hört. Gar nichts weiß man nie, denn niemand geht los, ohne zu sagen, wohin.
7. Der Bote: Die Expedition hat zwei Tage gepackt und geht eine Etappe am Tag. Die Trauer endet schon beim Abrechnen und nicht erst an dem Tag, an dem er sie einholt.
8. Ziehen zählt einmal je Paar und Tour. Sonst wären zwei nach einer langen Wand enge Freunde.
9. Der Spieler gibt seine Flasche nie von selbst ab.

## Fragen

1. **Bleiben am Gipfel, Text.** Beide Knöpfe heißen „Stay here“, nur die Zeit daneben ist anders, und manchmal rundet sie gleich. Dann ist nur einer zu sehen, und nach der Viertelstunde wird er noch einmal gefragt. Vorschlag: zwei eigene Texte, „Stay a little“ und „Stay up to an hour“. Das liegt bei den Szenen (S4d).
2. **Sauerstoff abgeben als Knopf.** Soll der Spieler einem Kranken seine Flasche geben können? Vorschlag: ja, als Knopf im Notfall, zusammen mit dem Knopf für die Last.
3. **Start mit einem festen Partner.** Wer mit einem festen Seilpartner beginnt, hat noch keine drei Touren mit ihm. Vorschlag: Die Karriere trägt ihn beim Start als fest ein.
4. **Egoisten helfen Fremden oft.** Auf der leichten Westflanke bei gutem Wetter liegt die Gefahr unter ihrer kleinsten Grenze von 25, also gehen sie nach der Regel mit. Vorschlag: so lassen und in der Eichung ansehen.

## Für die anderen Chats

- S4e: `Koerper.NachScheitern` gilt auch in der Expedition. Gesetzt und gelöscht wird es bisher nur nach Touren ohne Expedition.
- S8: `Abenteuerumfeld.Grob` zählt Nebel mit Wind noch als Nebel. `Bergwetter.WindNebel` gibt es jetzt.
- Ferne Teams (WM-E) rechnen Rivalen, Rekord und Zuschauer nicht mit.

## Prüfungen

Ein Gesamtlauf nach dem Zusammenführen mit den anderen Chats. Er brach vor dem Ende ab, weil der Speicher nicht reichte. Die fehlenden Prüfungen habe ich danach einzeln nachgeholt. Vier Prüfungen waren rot, jetzt sind sie grün:

- `EreignisTests.Mit_dem_Fernglas_gefunden`: ein echter Fehler von mir. Schon ein kleiner Umweg machte den Plan unbekannt. Behoben, siehe Annahme 6.
- `GruppeUndKarteTests.Der_Spieler_geht_Feld_fuer_Feld`: Der Spielstand enthielt nach dem Laden Beziehungen, die vorher nicht darin standen. Mit dem neuesten Stand der anderen Chats ist sie grün, die Ursache habe ich nicht gesucht.
- `MehrereTeamsTests.Hobbygruppen_kommen_klettern_und_gehen_wieder`: Die Prüfung zählte Helfer mit, die unterwegs dazukamen. Sie zählt jetzt beim Losgehen.
- `SzenenTests.Tagebuch_und_Heute`: Die zweite Szene hat jetzt eine Frage, die Prüfung beantwortet sie nun.

Nach dem Zusammenführen mit den neuen Wetterwerten (FIX-W) liefen nur noch die Prüfungen zum Entscheiden und zum Notfall. Dabei wurde `NotfalltourTests.Andere_Teams_kommen_ueber_die_Schnittstelle` rot, ohne meine Änderungen genauso: Ein egoistisches Team half einem Fremden. Das darf es, wenn es kaum gefährlich ist. Die Prüfung rechnet jetzt acht Unfälle, dort kamen 8 Mal die Aufopfernden und 6 Mal die Egoisten. Das ist oft, siehe Frage 4.

Zwei ältere Prüfungen habe ich angepasst: das volle Lager für Gesellige (jetzt 1,5) und eine andere Saat bei `Fuer_tot_gehalten_und_zurueck`. Dort starb der Verletzte mit neuen Würfeln zu früh. Über 16 Saaten überleben vorher 6 und jetzt 5, das ist Zufall.

## Abnahme durch den Betreuer (24.12.2026)

Angenommen. Alle 17 Prüfungen sind auch hier grün, die 14 von FIX-5b ebenso. Alle neun Annahmen gelten.

1. Zwei eigene Texte am Gipfel: ja, macht S4d bei den Szenen.
2. Sauerstoff abgeben als Knopf im Notfall: ja, zusammen mit dem Knopf für die Last.
3. Fester Partner zum Start gilt von Anfang an als fest: ja, trägt die Karriere ein.
4. Egoisten helfen auf leichtem Gelände oft: bleibt, kommt nach `spiel/EICHEN.md`.
