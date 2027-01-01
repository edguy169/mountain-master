# RED Prototyp, Gegenprüfung (Prüfer 6)

Stand 01.01.2027, Zweig redproto. Am Spiel ist nichts geändert.

## Für den Auftraggeber, in einfachen Worten

Geprüft habe ich die Funde aus den Berichten Spieler (1), Worte und Zahlen (8), Speichern der Kindheit (7F), Zustand (7) und Oberfläche (9). Doppelte sind zusammengefasst, Ursachen gebündelt. Offen sind **106 Punkte**, davon 4 schwer, 59 mittel und 43 klein. 2 schwere Punkte sind auf dem Hauptzweig schon behoben.

**Das Wichtigste**

1. Nach einer Rettung oder einem Abbruch sind Zurückgelassene und Tote wieder im Team (Nr 1 und 2).
2. Der Bericht ändert seine Zahlen, wenn du „Was danach geschah“ liest (Nr 5), und verschweigt Rettungen und Tote.
3. Speichern beim Anlegen der Kindheit zerstört den Spielstand (Nr 70).
4. Viele Sätze passen nicht zu Wetter, Ort, Zeit oder Zustand.
5. Fragen fehlen oder Warnungen kommen nicht, das Spiel entscheidet für dich.
6. Kästen und Namen sind abgeschnitten, ohne dass man merkt, dass noch etwas kommt.

**Schon behoben auf dem Hauptzweig** (Stand 2d161001). Eigene Spielstände je Tour, die Kindheit wird nicht mehr überschrieben (Nr 71). Beim Vorspulen ohne Essen hält das Spiel an und fragt (Nr 84).

**Umbau S4e.** 19 Punkte tragen den Vermerk S4e, weil dort gerade umgebaut wird. Sie gehören mit in diesen Umbau oder werden danach neu geprüft.

**Was fehlt.** Die Berichte Zustand (7) und Oberfläche (9) waren bei Abgabe noch nicht abgegeben. Bei 7 fehlen die Zahlen zu den Prüflisten, bei 9 die acht Listen, andere Bildschirmgrößen, Gesichter und der Abgleich mit alten Funden. Was bei ihnen bis jetzt stand, ist hier enthalten. Nur unter Windows Sichtbares hat niemand geprüft.

**Wie sicher ist was.** Spalte „Nachweis“. *Lauf* heißt, ich habe es selbst im Spiel nachgestellt. *Bild* heißt, der Prüfer hat es im Spiel gezeigt, ich habe sein Bild und seine Angaben geprüft, aber nicht selbst gespielt. *Text* heißt, ich habe nur die Stelle im Programm gelesen, das ist nach dem Protokoll noch kein Beweis. *Verdacht* ist nicht nachgestellt. Alle schweren offenen Punkte sind Lauf.

**Fragen an dich.** Nur wo das Konzept schweigt.

1. Soll ein Alleingang mitten in der Nacht losgehen, ohne eigene Frage? Vorschlag ist zu fragen, sobald der Start vor der Dämmerung liegt (alt 25, die Uhrzeit wird inzwischen vorher genannt).
2. Die Programmierer rechnen beim Legen von festen Seilen kein Material ab, obwohl das Seil im Lager als Material zählt. Vorschlag ist, es so zu lassen.
3. Anmarschsätze, die nie gezeigt werden, zeigen oder löschen? Vorschlag ist zeigen.

## Liste

Schwere A heißt Absturz, Spielstand kaputt oder klar falsch. B heißt, eine Regel fehlt oder du wirst übergangen. C ist klein. „Alte Nummern“ nennen Bericht und Fund (9/21 ist Bericht 9, Fund 21), dort stehen die Befehle und Bilder zum Nachstellen. „alt“ mit Zahl ist aus `spiel/RED5_FUNDE.md` und heißt nicht behoben. Dateien liegen unter `spiel/kern/`, Texte unter `spiel/texte/`.

| Nr | Was der Spieler erlebt | Ursache | Wo noch | Vorschlag | Alte Nummern | Teil | Nachweis |
|---|---|---|---|---|---|---|---|
| | **Nach Rettung, Abbruch oder Tod stimmt nicht, wer noch dabei ist.** Gemeinsam. Eine einzige Stelle entscheidet nach jeder Rettung, jedem Abbruch und jedem Tod, wer wirklich zurück ist und gehen kann. Vor jedem Aufbruch wird das noch einmal geprüft. | | | | | | |
| **1** A | Du lässt bei der Rettung einen Verletzten zurück und brichst ab. Am Start steht er mit Beinbruch wieder in deinem Team. | `Leiten/SpielkernLeiten.cs` `RechneTag` (um 264 bis 292). Wer in irgendeiner Gruppe ist, gilt als zurück. | Saat 202 bis 204, jedes Mal. | Nur wer wirklich unten ist, steht wieder im Team. | 1/F02 | Notfall | Lauf |
| **2** A | Ein toter Partner bleibt in der Mannschaft, bekommt einen Rucksack und steht in der Seilschaft. Beim letzten Sturz heißt es, die ganze Seilschaft sei gemeinsam gegangen, er mit ihr. Im Bericht fehlt seine Zeile unter Tote. | Dieselbe Stelle wie Nr 1, Tote werden beim Zurückkehren nicht ausgenommen. | Rucksäcke, Seilschaft, Schlusssatz, Totenliste. | Tote beim Zurücksetzen entfernen. | 9/21 | Notfall | Lauf |
| **3** B | Ein Partner mit Beinbruch bricht ohne jede Warnung wieder mit auf, der Notfall kommt sofort. | Wie Nr 1, dazu keine Prüfung beim Aufbruch. | Nach jeder Rettung. | Vor dem Aufbruch Verletzte nennen und nicht mitnehmen. | 1/F08, 9/22 | Notfall | Lauf |
| **4** B | Eine Tour startet, obwohl niemand vorsteigen kann. | Ursache offen. Der Aufbruch prüft das nicht. | Einzeltour mit schwachem Team. | Beim Aufbruch prüfen und sagen. | 9/9 | Notfall | Lauf |
| | **Der Bericht verschweigt oder verdreht.** Gemeinsam. Beim Ende der Tour alles Wichtige einmal festschreiben (Dauer, höchster Punkt, Verletzte, Tote, Rettungen) und den Bericht nur daraus bauen. | | | | | | |
| **5** A | Du liest „Was danach geschah“ und gehst zurück. Jetzt stehen im Bericht andere Zahlen. Auf dem Hauptzweig werden aus 9 Tagen 89 Tage, aus 5.076 m werden 7.661 m, aus „keine Verletzungen“ ein Rippenbruch. | `Notfall/Nachspiel.cs` 28 und 29 spielt die laufende Expedition zu Ende, die Berichtsseite liest Dauer, Höhe und Verletzungen frisch daraus. | Nach Zeile 28 wird auch eine offene Einzeltour weitergespielt (Verdacht). | Zahlen beim Ende festschreiben oder das Nachspiel auf einer Kopie rechnen. | 1/F61 | Seiten | Lauf |
| **6** B | Du hast jemanden gerettet oder eine Lawine überlebt, im Bericht steht nichts davon. Manchmal heißt es, du seist umgekehrt, bevor es richtig losging. | `Szenen/Tourende.cs` 44 bis 56 hat keine Zeile für Rettung, Unfall oder Lawine. | Auch der Tod eines Partners fehlt. | Eine Zeile je Rettung, Unfall, Lawine und Tod. | 1/F01, 9/3 (Teil) | Seiten | Lauf |
| **7** B | „Verletzungen und Erfrierungen keine“, obwohl es Tote und Erfrierungen gab. | `Szenen/Tourende.cs` 57 und `SpielwerteExpedition.cs` um 510 zählen nur Lebende. | Auch der Bericht beim Abenteuer (`SpielwerteAbenteuer.cs`). | Tote mitzählen. | 1/F28, 9/23, 8/9 (Teil) | Seiten | Lauf |
| **8** B | Der Todestag steht im Bericht einen Tag zu früh, mit „0 Uhr“. | `Seiten/Formate.cs` 83 rundet die Stunde und fängt bei 24 wieder bei 0 an, ohne den Tag zu erhöhen. | Jede Uhrzeit kurz vor Mitternacht. | Erst runden, dann Tag und Stunde bestimmen. | 9/4 | Seiten | Lauf |
| **9** C | Der höchste Punkt im Bericht liegt unter dem, was unterwegs zu sehen war (2.434 statt 2.491 m). | Nur fertig gegangene Stücke zählen. | Alle Berichte. | Liegeplatz mitzählen. | 1/F40, alt 98 | Seiten | Bild |
| **10** C | Unter „selbst entschieden“ steht, dass die anderen es wollten. | Überschrift und Inhalt passen nicht zusammen (`Szenen/Tourende.cs`). | Jede Umkehr auf Wunsch der anderen. | Überschrift „Was unterwegs entschieden wurde“ oder nur eigene Entscheidungen. | 9/53 | Texte | Bild |
| | **„Was danach geschah“.** Gemeinsam. Namen aus allen Beteiligten holen, nach Datum ordnen, Sätze über das Alleinsein nur, wenn wirklich niemand da ist. | | | | | | |
| **11** B | Namen fehlen („ging mit anderen los, um dich zu suchen“ ohne Wer). | `Notfall/Nachspiel.cs` um 65 bis 77 sucht den Namen nur unter Leuten außerhalb der eigenen Gruppe. | Gefunden, tot gefunden, losgegangen. | Auch die eigene Gruppe durchsuchen. | 9/1 | Notfall | Text |
| **12** C | Die Zeilen stehen nicht nach Datum (20. August vor Juli). | `Notfall/Nachspiel.cs` 79 setzt eine Zeile immer ganz oben ein. | Jede Nachgeschichte mit dieser Zeile. | Nach Datum sortieren. | 9/2 | Notfall | Text |
| **13** B | Du liest „nur du“, gleich dahinter sind andere bei dir. Allein heißt es „Ihr seid noch da“ oder „Jemandem geht es nicht gut“. | Sätze gibt es nur in der Mehrzahl oder von außen, ohne Prüfung, wer da ist (`texte/de.json`, `texte/en.json`). | Sturmnacht allein in Neuseeland, Alleingang Antarktis. | Eigene Sätze für „du bist allein“. | 9/5, 9/6 | Texte | Lauf |
| **14** C | Bei der letzten Zeile fehlt das Datum. | `Notfall/Nachspiel.cs`, Schlusszeile ohne Tag. | Jede Nachgeschichte. | Datum des Endes nehmen oder Zeile abheben. | 9/40 | Notfall | Lauf |
| | **Du wirst übergangen oder nicht gewarnt.** Gemeinsam. Jede Entscheidung, die dich oder dein Team trifft, wird vorher gefragt oder wenigstens mit Namen und Grund gemeldet. | | | | | | |
| **15** B (S4e) | Die Expedition endet plötzlich, ohne Ansage. | `Leiten/ExpeditionMorgen.cs` um 178 bis 181 beendet nach 14 Tagen ohne Meldung. | Nur bei zu gefährlich gesehen. | Vorher ankündigen, am Ende Grund nennen. S4e. | 1/F25 | Expedition | Text |
| **16** B (S4e) | Vermisste sind nach der Suche tot, ohne jede Meldung. Lebende gelten als tot. | `Leiten/ExpeditionNot.cs` um 52 macht den Tod bekannt, ohne ihn zu melden. | Jede Suche. | Immer melden, wer tot ist. S4e. | 1/F53 | Expedition | Bild |
| **17** B (S4e) | „Niemand kommt mehr mit“, obwohl alle gesund sind und kein Grund genannt wird. | Verdacht `Leiten/ExpeditionMorgen.cs` um 203 (ohne Flasche gilt als unmöglich). | Everest ohne Sauerstoff. | Grund nennen. S4e. | 1/F07 | Expedition | Verdacht |
| **18** B (S4e) | Ein Kranker wird höher geschickt, ohne dass du vorher gewarnt wirst. | Ursache offen. | Jeder Auftrag an Kranke. | Krankheit neben dem Namen zeigen und nachfragen. S4e. | 1/F59 | Expedition | Bild |
| **19** C (S4e) | Ein Kranker, den du ins Basislager schickst, fährt für immer heim. Das liest du nirgends. | So gewollt (Konzept P65, P192), nur ungesagt. | Jede Krankheit im Basislager. | Am Knopf und in der Meldung sagen. S4e. | 1/F57 | Expedition | Text |
| **20** C (S4e) | Jemand „setzt sich hin und kann nicht mehr“, danach ist er einfach unten. | Offen (`koerper.zusammengebrochen`). | Viermal in Expeditionen gesehen. | Sagen, wie er herunterkommt. S4e. | 1/F58 | Expedition | Verdacht |
| **21** B | Du rufst um Hilfe, trotzdem klettert deine Figur nach kurzer Zeit selbst ab. | `Notfall/BergtourFestsitzen.cs` um 36 entscheidet nach einem Viertel der Zeit ohne Frage. | Jedes Festsitzen. | Vorher fragen. | 1/F24 | Notfall | Bild |
| **22** B | Vor dem Rufen steht zwar eine Warnung, der Knopf sagt aber „fühlt sich gut an“. Zweimal rufen ist für alle tödlich. | `Notfall/BergtourFestsitzen.cs` 31 bis 45, Knopfsatz aus `Szenen/Szenenfolge.cs`. | Siehe Nr 31. | Bei Lebensgefahr einen eigenen Knopfsatz. | 1/F23 | Notfall | Text |
| **23** B | Du wählst „Zusammen absteigen“ und bist trotzdem im Notfall. | `Szenen/Lehrplan.cs` um 97 bis 99 (geführte Tour). | Lektionen der Kindheit. | Die Wahl beendet die Notlage. | 1/F45 | Kindheit | Text |
| **24** B | Du wählst „Weitergehen“ und gibst sofort auf. | `Szenen/AbenteuerEntscheiden.cs` um 108 bis 116, der Leiter überstimmt ohne Satz. | Jede Gruppe im Abenteuer. | Sagen, wer überstimmt hat und warum. | 1/F49 | Abenteuer | Bild |
| **25** B | „Mit den anderen gehen“ sagt nicht, was die anderen wollen. | `Entscheiden/BergtourEntscheiden.cs` um 459. | Jede Abstimmung am Berg. | Den Wunsch in den Knopf schreiben. | 1/F10, 1/F13 | Notfall | Bild |
| **26** B (S4e) | Auf dem Abstieg schlägt das Spiel vor, weiter nach oben zu gehen. | Ursache offen. | Nur einmal beim Prüfer gesehen. | Auf dem Abstieg nur abwärts anbieten. S4e. | 9/49 | Expedition | Bild |
| **27** B | „Schnell durch“ dauert genauso lang oder länger als „Weitergehen“. | `Entscheiden/BergtourEntscheiden.cs` 137 und 138. | 12 von 12 und 10 von 10 Stellen. | Schnell muss kürzer sein, sonst nicht anbieten. | 9/38 | Notfall | Lauf |
| **28** B | Ein Doppelklick am Berg trifft zwei Entscheidungen. | `oberflaeche` schickt `wahl` zweimal, der Kern nimmt beide. | Alle Wahlknöpfe. | Nach dem Klick sperren, bis die neue Karte da ist. | 9/42 | Seiten | Lauf |
| **29** C | „Isao kommt nicht allein hinunter“, daneben steht „ausgeruht“, ohne Grund. | Ursache offen. | El Capitan gesehen. | Grund in der Meldung nennen (Regel 21). | 9/45 | Texte | Bild |
| | **Knöpfe, Antworten und Karten passen nicht zur Lage.** Gemeinsam. Knopfsätze und Karten nach der Lage wählen, gleiche Knöpfe zusammenlegen oder unterscheidbar beschriften. | | | | | | |
| **30** B | Zweimal „Auf besseres Wetter warten“ mit verschiedener Dauer. | `Entscheiden/BergtourEntscheiden.cs` 179 und 181. | 11 doppelte Karten gezählt. | Dauer in den Knopf schreiben oder nur einen anbieten. | 1/F31, 8/7, alt 78 | Texte | Lauf |
| **31** B | Unter fast jeder Antwort steht „Damit fühle ich mich wohl.“, auch bei Lebensgefahr. | `Szenen/Szenenfolge.cs` um 273. | 462 von 978 Karten. | Nur zeigen, wenn die Antworten sich unterscheiden, und nach Lage wählen. | 8/2, 9/20 | Texte | Lauf |
| **32** B | Bei Rettungen stehen Sätze und Gedanken, die nicht zur Rettung passen. | `Szenen/Szenenfolge.cs` um 227 bis 251. | 78 Karten gesammelt. | Eigene Sätze für Rettung. | 8/1, alt 31 | Notfall | Lauf |
| **33** B | In Panik heißt es, jemand „rennt“, er bleibt aber stehen. | `Entscheiden/Bergtour.cs` um 169, `BergtourGehen.cs` um 222 (P129). | 20 von 20. | Satz an das anpassen, was geschieht. | 8/20 | Notfall | Lauf |
| | **Sätze passen nicht zu Wetter, Ort, Zeit oder Zustand.** Gemeinsam. Jedem Satz eine Bedingung geben und sie an einer Stelle prüfen. Eine Prüfung legt jeden Satz neben seine Bedingung. | | | | | | |
| **34** B | Der Satz beschreibt anderes Wetter als angezeigt. | `Szenen/Beobachter.cs` um 60 und 66. | Regen bei klar, Sturmsätze bei laufendem Sturm. | Wetter prüfen. | 8/3 | Texte | Lauf |
| **35** B | „Der Wind ist weg“, während es weiter weht. | `Entscheiden/Bergtour.cs` um 296, `Beobachter.cs` um 120. | Jede Wetteränderung. | Nur bei Windstille. | 8/4 | Texte | Lauf |
| **36** B | Sand und Schlitten, wo beides nicht vorkommt. | Bedingung fehlt in den Abenteuersätzen. | Wüsten und Eisgegenden vertauscht. | Gegend prüfen. | 8/5, alt 102 | Abenteuer | Lauf |
| **37** B | Gute Laune, während jemand zurückbleibt oder tot ist („Das ist das Schöne am Alleinsein“). | Satzauswahl kennt den Verlust nicht. | 3 von 3 beim Abbruch. | Nach einem Verlust keine heiteren Sätze. | 1/F03 | Texte | Lauf |
| **38** B | Ein ganz frischer Bruch heißt „alte Verletzung“. | `Entscheiden/BergtourGehen.cs` um 322. | Jede neue Verletzung unterwegs. | Alter der Verletzung prüfen. | 1/F16 | Texte | Text |
| **39** B | Abschied, bevor jemand beim Gestürzten war. | `Szenen/Beobachter.cs` um 184. | Jeder Absturz im Einsatz. | Erst nach dem Erreichen. | 1/F22 | Notfall | Bild |
| **40** B | Das Tagebuch schreibt nach deinem Tod weiter. | Tagebuchsätze prüfen nicht, ob der Erzähler lebt. | Everest Lauf. | Mit dem Tod endet das Tagebuch. | 9/24 | Texte | Lauf |
| **41** B (S4e) | Deine Figur redet mit sich selbst („Ich nicht, sagst du zu Stanislav“, und Stanislav bist du). | `Leiten/ExpeditionTag.cs` 48 schließt dich nur aus, wenn du selbst gewählt hast. `ExpeditionLager.cs` um 199 und `ExpeditionMorgen.cs` um 235 und 317 prüfen es gar nicht. | Alle drei Stellen. | Den Spieler als Gesprächspartner immer ausschließen. S4e. | 9/28 | Expedition | Text |
| **42** B (S4e) | „Hier ist niemand krank“ bei Lungenentzündung. | `Leiten/ExpeditionLager.cs` um 154 und 169, krank erst ab mittlerer Stufe. | Jede leichte Krankheit im Lager. | Eine Regel für krank überall. S4e. | 1/F55 | Expedition | Bild |
| **43** C (S4e) | „Sagt der Funk“, obwohl niemand ein Funkgerät hat. | `Leiten/ExpeditionLager.cs` um 255. | Auch „Wir sehen euch“. | Funk prüfen. S4e. | 1/F26 | Expedition | Text |
| **44** C | Mitten an der Wand „Du stehst allein am Start und kletterst los“. | `Szenen/Beobachter.cs` um 163, erstes Kletterstück gilt als Start. | Jede Route mit langem Zustieg. | Startsatz nur am Start. | 1/F64 | Texte | Lauf |
| **45** C | Viele einzelne Erzählsätze passen nicht. Regensatz bei klarem Himmel, Nachtsatz am Morgen, „Das war die ganze Sache“ bei Beinbruch, allein „ihr seht euch an“, am Bahnhof „wie ein Klavier abgeseilt“, zwei Sätze, die sich widersprechen, „heiß“ bei 4 Grad, „es schneit“ bei klar, halbe Rationen zweimal neu, „du rennst“ bei 15 Stunden Weg, ein Streit mit jemandem, der nie vorkam, „tausend Fuß Luft“ bei Metern, „bis Mittag“ am Nachmittag, „guten Morgen“ um 14 Uhr. | Bedingung fehlt je Satz (`texte`, `daten`). Beim Satz nach dem Ziel ohne Verletzungsprüfung am Code bestätigt. | Alle Erzählsätze. | Wie oben. | 1/F09, F17, F18, F19, F39, F50, F51, F52, F60, F63, 8/11, 8/14, 8/19, alt 80 | Texte | Verdacht |
| **46** C | „Opa ist zufrieden“, obwohl Opa nicht dabei ist. | Satz ohne Prüfung, wer dabei ist. | Kindheit. | Namen prüfen. | 9/25 | Kindheit | Bild |
| **47** C | Die Todeskarte sagt nur „Keiner von ihnen ... Stiefel“, ohne Sinn, und zwei Zeilen „Tote“. | Satz ohne Zusammenhang (`texte`). | Jeder Tod in der Gruppe. | Ganzen Satz und nur eine Zeile. | 8/9 | Texte | Lauf |
| **48** C | „Schlechtes Wetter ab 3. Juli“, dabei ist es nur wechselhaft. | Verdacht `SpielwerteGrund.cs` um 37. | Vorhersage beim Packen. | „Schlecht“ nur bei schlecht. | 1/F35 | Texte | Verdacht |
| **49** C | „Ein Sturz von 100 m“ am Fuß der Route. | Offen. | Todesmeldungen. | Ort und Höhe der Figur nehmen. | 1/F20 | Texte | Verdacht |
| | **Namen und Sprache.** Gemeinsam. Überall denselben Weg für Namen (bei Gleichen mit Nachnamen) und Sätze erst beim Anzeigen übersetzen, nie fertige Texte speichern. | | | | | | |
| **50** B | „Hans and Hans“, zwei gleiche Vornamen, dazu Fragen wie „Erst die Verletzungen behandeln“ ohne Namen. Ein Toter und ein Lebender heißen gleich. | `SpielwerteSuche.cs` 11 und `SpielwerteExpedition.cs` 73, 87, 198, 393, 426 nehmen nur den Vornamen. | Alle Listen mit Vornamen. | Bei Gleichen den Nachnamen dazu. | 1/F06, 9/8 | Texte | Lauf |
| **51** B | Die eigenen Leute heißen plötzlich „Fremde“. | Offen, nach dem Abbruch gehören sie nicht mehr zur eigenen Gruppe. | Saat 209. | Eigene Leute behalten ihren Namen. | 1/F14 | Notfall | Bild |
| **52** B | Nach dem Umstellen der Sprache bleibt der Bericht halb englisch. | `Seiten/Spiel/SpielwerteZurueck.cs` um 30 speichert fertige Sätze der Ziele. | Auch „Was danach geschah“ (`SpielwerteDanach.cs` speichert fertigen Text). | Schlüssel speichern, beim Zeigen übersetzen. | 9/11 | Seiten | Lauf |
| **53** B | Das deutsche Spiel ist halb englisch. Im englischen stehen deutsche Ortsnamen, auf der Karte halb deutsche. | Deutsch ist noch nicht fertig (so geplant). Ortsnamen ohne Übersetzung (`daten/orte.json`, `daten/namen_am_berg.json`). | Rund 3000 von 17000 Orten. | Sagen, dass Deutsch noch nicht fertig ist. Beschreibende Ortsnamen übersetzen. | 9/12, 9/50, 1/F30, 8/12, alt 119 | Texte | Lauf |
| **54** C | Ein Ortsname liest sich wie ein Satz („Climb to the divide ... du hattest es dir größer vorgestellt“). | `daten/namen_am_berg.json`, „Anstieg zur Wasserscheide“ ist eine Wegbeschreibung. | Wegnamen mit Tätigkeit. | Solche Namen nicht als Ort einsetzen. | 8/15 | Abenteuer | Text |
| **55** C | Verletzungsliste liest sich wie vier Einträge („back, slight, fingers, slight“). | Anzeige der Leute am Berg trennt Stelle und Grad mit Komma. | Alle Personen mit zwei Verletzungen. | „back (slight), fingers (slight)“. | 8/16 | Seiten | Verdacht |
| **56** C | „Ungefähr 0 Stunden“. | `SpielwerteGrund.cs` um 23. | Kurze Wege. | „Unter einer Stunde“. | 8/10, alt 89 | Texte | Lauf |
| **57** C | Meter, obwohl Fuß eingestellt ist. | `texte/karriere_kindheit.*.json` haben Meter fest im Satz. | Kindheitstexte. | Zahlen einsetzen statt schreiben. | 8/6 | Kindheit | Lauf |
| **58** C | Wetterwörter kleben aneinander („wechselhaftwechselhaft“). | Anzeige setzt zwei Wörter ohne Abstand. | Wetterleiste. | Abstand und nur einmal. | 9/15 | Seiten | Bild |
| **59** C | „Normal Route: Normal Route“ und „Stays at Starting point“. | `texte/titel.json` und ein Baustein mit großem Anfang. | Titel und Packseite. | Doppelten Namen weglassen, kleinschreiben. | 9/29, 9/54 | Texte | Text |
| **60** C | Das Namensfeld einer Route zeigt einen Vornamen („Harry“). | Offen. | Einmal gesehen. | Dasselbe Feld wie der Routenname. | 1/F29 | Seiten | Bild |
| **61** C | Kopfzeile sagt „ausgeruht“, obwohl schwer ausgetrocknet. | Kopfzeile zeigt nur die Müdigkeit, nicht die Krankheit. | Jede Krankheit unterwegs. | Das Schlimmste zeigen. | alt 62 | Texte | Bild |
| **62** C | „Biwak bis zum Morgen“ wird schon am Vormittag angeboten. | `Entscheiden/BergtourEntscheiden.cs`, keine Uhrzeit geprüft. | 47 Fälle in 17 Spielen des Prüfers. | Nur am Abend anbieten, sonst „Rasten“. | alt 79 | Texte | Bild |
| **63** C | Am Wanderweg Zugspitze steht unter deinen Entscheidungen „Hier ging es nicht weiter“. | Teilweise behoben, kein „zu schwer“ mehr beim Einrichten. | Rettungsabstiege. | Nicht als eigene Entscheidung führen. | alt 22, alt 76 | Texte | Bild |
| | **Zahlen, die sich widersprechen.** Gemeinsam. Eine Rechnung je Zahl, alle Seiten lesen dieselbe. | | | | | | |
| **64** B | Es ist weniger Essen gepackt, als der Plan Nächte ansagt (Everest 30 Nächte, 13 Tage), trotzdem „Alles ist gepackt“. | Nächte und Essen werden getrennt gerechnet. | Nuptse 31 zu 20, eigene Läufe. | Eine Rechnung, Warnung beim Aufbruch. | 9/33, 1/F34, alt 32, 75 | Expedition | Lauf |
| **65** B (S4e) | Everest im Februar, schon im Basislager geht nichts mehr. | Offen. | Einmal gesehen. | Vor dem Aufbruch warnen. S4e. | 1/F27 | Expedition | Bild |
| **66** C (S4e) | Die Zahl der Lager widerspricht sich (Packen 8, Expedition 10). | Wahrscheinlich wie Nr 85, Packprobe ohne echtes Team. | K2 und Everest. | Dieselbe Planung für beide Seiten. S4e. | 1/F05, alt 93 | Expedition | Bild |
| **67** C (S4e) | Lagerhöhen sind je nach Seite verschieden (10.531 und 10.484), dieselbe Höhe steht zweimal verschieden da (4.850 und 4.848). | Zwei Quellen für Höhen. | Höhenbild und Listen. | Einmal runden, eine Quelle. S4e. | 9/10, 8/13, 9/36 | Seiten | Lauf |
| **68** C (S4e) | Karte sagt „Essen für 0 Tage“, Vorratsseite „25 Tagesrationen“. | `Leiten/ExpeditionLager.cs` um 263 teilt durch das ganze Team. | Jedes Lager. | Nur durch die Leute dort teilen. S4e. | 1/F56 | Expedition | Bild |
| **69** C | Zeiten und Temperaturen wirken falsch (Glockner „2 Stunden“ trotz Nacht, 7 auf 18 Grad in einer Stunde, Gipfel um 23 Uhr ohne ein Wort zur Nacht). | Offen. | Kindheit. | Ab Aufbruch rechnen, Verlauf glätten, Dunkelheit nennen. | 1/F46, F41, F48 | Kindheit | Verdacht |
| | **Laden und Speichern.** Gemeinsam. Alles speichern, was das Spiel nach dem Laden braucht. Vor dem Überschreiben fragen. Eine Prüfung speichert und lädt auf jeder Seite. | | | | | | |
| **70** A | Speichern beim Anlegen der Kindheitsfigur zerstört den Spielstand („teams“). Ein guter Stand davor ist weg. Auch auf dem Hauptzweig. | `Seiten/Spiel/Spielwerte.cs`, beim Laden wird ein Team ohne Person abgelehnt. | Alle vier Seiten beim Anlegen. | Leeres Team beim Anlegen erlauben. | 7F/1 | Speichern | Lauf |
| **71** A | ERLEDIGT. Eine einzelne Tour löschte die gespeicherte Kindheit. | War `SpielkernSeiten.cs`. | Hauptzweig hat eigene Stände je Tour (WM-SEITEN D). | Nichts mehr. | 7F/2 | Speichern | Lauf |
| **72** B | „Für später speichern“ einer Route speichert nichts. | `Seiten/Berg/BergSeiten.cs` um 100, die Linie bleibt nur im Speicher. | Vor jeder Tour. | Mit in den Spielstand. | 1/F33, alt 84 | Speichern | Text |
| **73** B | Du antwortest beim Versorgen, speicherst, lädst und wirst noch einmal gefragt. | `Notfall/Notlage.cs`, `Versorgt1` wird nicht gespeichert. | Die anderen zwei Notfragen sind in Ordnung. | Feld mitspeichern. | 7/2 | Speichern | Lauf |
| **74** B (S4e) | Die Kindheit läuft nach dem Laden anders als ohne Laden (Spuren, Schneelage, Sätze). | Nicht alles vom Gelände und von der Satzauswahl steht im Spielstand. | Auch andere Erzählsätze nach dem Laden. | Spuren und Satzstand speichern. Spuren S4e. | 7F/V1, 7F/V2, alt 115 | Speichern | Lauf |
| **75** C | Nach dem Laden steht ein falscher Grund da. | `Leiten/SpielkernLeiten.cs`, `KeinPlan` wird nicht gespeichert. | Expedition ohne Plan. | Mitspeichern. | 7F/3, alt 92 | Speichern | Lauf |
| **76** C | Der Satz zur Sturmnacht fehlt nach dem Laden. | `Leiten/Expedition.cs`, `Sturmnacht` wird nicht gespeichert. | Sturmnächte. | Mitspeichern. | 7/4 | Speichern | Lauf |
| **77** C | Dieselbe Kindheit noch einmal speichern meldet eine andere, nicht beendete Tour. | Neue Kennung beim Aufbruch, die eigene Tour wird nicht erkannt. | Kindheit. Auf dem Hauptzweig nicht neu geprüft. | Eigene Tour erkennen. | 1/F43 | Speichern | Text |
| **78** B | „Beenden“ zwischen zwei Kindheitstouren ohne Nachfrage. | `SpielkernSeiten.cs`, gefragt wird nur während einer Tour. | Auf dem Hauptzweig nicht neu geprüft. | Auch dazwischen fragen. | 1/F36 | Speichern | Text |
| **79** C | Nach dem Laden bist du auf einer anderen Seite (Planung, Route, Vorräte, Rollen, Rucksäcke, Menü). | Offene Unterseite wird nicht gespeichert. | 12 von 14 Seiten. | Seite mitspeichern. | 9/57 | Speichern | Bild |
| **80** C | Laden tut bei einem leeren Spielstand nichts und sagt nichts. | Kein Fehlersatz für diesen Schaden. | Nur mit von Hand erzeugtem Stand. | Satz wie bei anderen Schäden. | 9/56 | Speichern | Bild |
| **81** C | Beim Speicherfehler steht roher Rechnertext im Fenster. | `SpielkernSeiten.cs`, `Spielstand/SpielkernStaende.cs`. | Auf dem Hauptzweig nicht neu geprüft. | Eigener verständlicher Satz. | 9/30 | Speichern | Text |
| **82** C | Nur Ansehen schreibt schon etwas in den Spielstand. | Entwurf wird beim Anschauen gemerkt. | Ohne Folge für dich. | Kann bleiben. | 9/37 | Speichern | Bild |
| **83** C | Im Spielstand steht 1963 statt des Tourjahrs. | Offen. | Kindheit. | Tourjahr nehmen. | 1/F37 | Speichern | Verdacht |
| | **Lager, Material und Mannschaft am Berg.** Gemeinsam. Zusammen mit dem Umbau S4e. Material entsteht und verschwindet nicht, Tote zählen nirgends mehr mit. | | | | | | |
| **84** A (S4e) | ERLEDIGT. Beim Vorspulen verdurstete man im Lager ohne Frage. | Auf dem Hauptzweig hält das Vorspulen an und fragt „Absteigen oder bleiben“. | Nur dein eigenes Lager geprüft. Lager der anderen ohne Essen gehören zu S4e. | Rest mit S4e. | 1/F54 | Expedition | Lauf |
| **85** B | Die Wahl „ohne Sauerstoff“ gilt beim Packen nicht, in jedem Lager liegen 3 Flaschen. Auch auf dem Hauptzweig. | `SpielwertePackgrund.cs` um 56, die Packprobe rechnet die Leute ohne deine Wahl (P195). | Everest 1975 geprüft. | Die Wahl an die Packprobe weitergeben. | 1/F04 | Expedition | Lauf |
| **86** B | Teilt sich die Gruppe zum Helfen, entsteht Medizin aus nichts. | `Notfall/BergtourEinsatz.cs` um 100, `Entscheiden/Bergtour.cs` um 85. | 3 von 3. | Vorrat teilen statt kopieren. | 7/1 | Notfall | Lauf |
| **87** B | Ein Toter zählt beim Planen der Zeit mit. | `Entscheiden/Bergtour.cs` um 99. | Jede Rechnung über alle Leute. | Nur Lebende. | 7/5 | Notfall | Lauf |
| **88** C (S4e) | Mehr Zelte stehen, als du Material hast. | `Leiten/Expeditionskarte.cs` `Nacht()`. | Jede Nacht im Lager. S4e. | Nur vorhandene Zelte. | 7/3 | Expedition | Lauf |
| **89** B (S4e) | Lager liegen nur 32 bis 95 m auseinander. | `Lager/Lagerplaner.cs`. | Mehrere Achttausender. | Mindestabstand. S4e. | 8/8 | Expedition | Lauf |
| **90** B | Stundenlang „Weiter“, und die Höhe ändert sich nicht. | Offen. | Einmal gesehen. | Nach einigen Schritten Grund sagen. | 1/F15 | Notfall | Verdacht |
| **91** B | Dieselbe eigene Linie wird unterwegs anders bewertet (29 Felder und Stufe 6, dann 72 Felder und Stufe 7). | Offen, der Zustieg scheint mitgezählt. | Eigene Linien. | Beide Male dieselbe Rechnung. | 1/F32 | Seiten | Bild |
| **92** C (S4e) | Kranke dürfen Lasten tragen, aber nicht trainieren, ohne Erklärung. | Verschiedene Regeln je Aufgabe. | Fenster „Wer macht heute was“. | Gleiche Regel oder Grund nennen. S4e. | 9/55 | Expedition | Bild |
| | **Bedienung und Anzeige.** Gemeinsam. Jede Liste zeigt, dass es weitergeht. Kein Text wird abgeschnitten. Grauer Knopf nennt seinen Grund. Eine Bildprüfung mit langen Namen und deutschem Text. | | | | | | |
| **93** B | Der linke Pfeil bei „Worum geht es dir“ geht vorwärts. | `Seiten/Spiel/SpielwerteZiel.cs` 199 beachtet die Richtung nicht. | Nur diese Zeile hat mehr als zwei Werte. | Richtung verwenden wie in den anderen Zeilen. | 9/52 | Seiten | Text |
| **94** B | Wer durch die Kletterstile blättert, macht aus „Solo“ wieder „mit Partnern“. Auch auf dem Hauptzweig. | `Seiten/Spiel/SpielwerteZiel.cs`, `SetzeStil` vergisst die Wahl. | Auch die Zeile Solo verschwindet dabei. | Wahl merken. | alt 43 | Seiten | Lauf |
| **95** B | Bei mehreren Zielen oder viel Inhalt sind Kästen abgeschnitten, ohne Zeichen zum Schieben. Man sieht nur das erste Ziel. | `oberflaeche` und `stil.css`. | Wo und wann, Routen, Rucksäcke, Bericht, Tagebuch, Team. | Sichtbaren Rollbalken oder Verlauf unten. | 9/3, 9/13 | Seiten | Bild |
| **96** B | „Was jetzt?“ drückt das Höhenbild winzig, bei vielen Leuten ist der Teamkasten leer. | `stil.css`, Kasten ohne Mindestplatz. | Ab 3 Leuten. | Mindesthöhen, Rest schiebbar. | 9/14 | Seiten | Bild |
| **97** B | Namen werden zu „Al...“ oder verschwinden, lange Zustände laufen aus dem Bild. Schilder liegen übereinander. | Feste Breiten. | Team, Höhenbild, große Expeditionen. | Umbrechen statt kürzen. | 9/19, 9/47, 1/F62 | Seiten | Bild |
| **98** B | Auf Deutsch ragt die Warnung aus dem Knopf und wird abgeschnitten. | `oberflaeche/stil.css` um 257, kein Zeilenumbruch erlaubt. | Lange deutsche Sätze. | Umbrechen erlauben. | 9/39 | Seiten | Bild |
| **99** B | Zwölf Absagen stehen als eine riesige Überschrift. | Alle Sätze in einer Überschrift. | Große Einladungen. | Kurze Überschrift, je Grund eine Zeile mit Namen. | 9/7 | Seiten | Lauf |
| **100** B | Lange Namen liegen im Rollenfenster übereinander, lange Namen laufen aus Knöpfen. | Feste Breiten. | 30 Zeichen sind erlaubt. | Umbrechen. | 9/58, 9/59 | Seiten | Bild |
| **101** B | Wer selbst einteilt, sieht den Knopf zum Einteilen nicht. | Knopf wird abgeschnitten. | Planung. | Platz schaffen. | 9/32 | Seiten | Lauf |
| **102** C | Grauer Knopf ohne Grund, „Rückgängig“ tut nichts, „Los klettern“ sieht drückbar aus und tut nichts. | Keine Begründung am Knopf. | Planung, Routenzeichnen, Packübung. | Grau mit Grund. | 9/26, 9/18, 9/34, 1/F44 | Seiten | Bild |
| **103** C | „Fehlt in den Rucksäcken“ sagt nicht, bei wem. | Text ohne Namen. | Packseite. | Namen nennen. | 9/31 | Texte | Bild |
| **104** C | Kleine Darstellungsfehler. Beschriftungen abgeschnitten oder übereinander, Hinweis verdeckt Rucksäcke, leeres Fenster bei „Ganze Tour“, acht Gesichter für neun Leute, „Am Berg“ leer. | `oberflaeche`. | Siehe Bilder in `redproto9/bilder`. | Im Zug der Bildprüfung. | 9/16, 17, 27, 41, 43, 44, 46, 48, 51 | Seiten | Bild |
| | **Kindheit und Abenteuer, Sonstiges.** Gemeinsam. Einzeln. | | | | | | |
| **105** B | Die geführte Übungstour zählt als deine Erstbegehung. | Erstbegehung prüft nicht, ob die Tour geführt war. | Alle Übungstouren. | Geführte Touren nicht zählen. | 1/F42 | Kindheit | Bild |
| **106** B | In manchen Gegenden gibt es nur einen passenden Satz, eine Prüfung des Projekts ist rot. Auch auf dem Hauptzweig. | `texte`, „ausgegraben du, Eis“ und „tot er, Eis, allein, Kälte“. | 2 Fälle. | Je einen Satz ergänzen. | 8/18 | Abenteuer | Lauf |
| **107** C | Mit 16 und 17 kommt wörtlich dieselbe Szene. | Nur eine Fassung. | Kindheit. | Zweite Fassung. | 1/F47 | Kindheit | Verdacht |
| **108** C | 27 Sätze für den Anmarsch werden nie gezeigt. | Keine Stelle ruft sie auf. | `texte`, Anmarsch. | Zeigen oder löschen. | 8/17, alt 123 | Texte | Text |

## Gestrichen oder zusammengelegt

| Fund | Grund |
|---|---|
| 1/F38 | Doppelt gemeldet. |
| 1/F65 | Gleich wie 1/F03. |
| 8, Verdacht zum Verschlucken von Fehlern in `SeitenHilfe` | Kein Weg gefunden, auf dem dabei ein Fehler verloren geht. |
| 7F, alter Fund 56 (Leiter geht verloren) | In 153 Ladungen nicht nachzustellen. |
| 9/35 Zweimal auf eine Route drücken wählt sie ab | Sieht nach gewolltem An und Aus aus. |
| 9, Fälle mit künstlichem Tod | Entstehen durch die Prüfhilfe, nicht im Spiel. |

## Nur Verdacht, nicht in der Liste

1/F11 (beim Hilfeholen verschwinden zwei, genannt wird einer), 1/F12 (zweimal dasselbe Hakenset), 1/F21 (allein „wir kommen nicht zurück“), 9/V1 (zu krank fürs Basislager, während man in Lager 1 ist, S4e). Aus Bericht 8 kleine Lawine mit „nichts tut weh“, Erdbeben „du fällst auf die Knie“ mitten in der Wand, Abschiedssteine ohne Toten, Satz zum Rastessen ohne Essen, Kindheitsgeschenk Seil nur gelagert, Mentor rät nur aus vier Gründen. Aus 7F die Seite „Route selbst wählen lassen“ und Speichern beim Tod eines Freundes, beides ungeprüft.

## Nachstellen

Werkzeuge zu meinen Läufen liegen in `spiel/redproto/6/`. `durst` spielt eine Expedition mit Lagern ohne Essen (Nr 84 und 5), Aufruf `durst <repo> en 264 264`, mit `G6_ANTWORT=1` für „bleiben“.
