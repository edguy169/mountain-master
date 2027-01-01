# RED World Mode, Gegenprüfung (Prüfer 6)

Stand 01.01.2027, Zweig redwm. Am Spiel ist nichts geändert.

## Für den Auftraggeber, in einfachen Worten

Ich habe die Funde der Prüfer 2, 3, 4, 7 und 8 selbst nachgestellt, doppelte zusammengefasst, nach weiteren Stellen gesucht und Lücken nachgeholt. Es bleiben **82 Punkte**, davon 8 schwer, 43 mittel und 31 klein. Die Liste unten ist zugleich der Auftrag zum Beheben.

**Das Wichtigste**

1. Das Spiel vergibt Erstbesteigungen, ohne dass jemand oben war (Nr 1).
2. Das Spiel kann abstürzen oder in einer Frage hängen bleiben (Nr 2 und 12).
3. Bei der eigenen Figur gehen Geld und Schulden falsch auf (Nr 10, 11).
4. Nach dem Laden fehlen Dinge, die vorher da waren (Nr 7, 8, 9).
5. Fahrten platzen, Leute springen ab oder der Leiter wechselt, und niemand sagt es.
6. Mehrere Regeln aus dem Konzept wirken noch gar nicht, etwa Krieg, Bergführerpflicht, Verschollene und Versicherung.

**Die häufigste Ursache.** Wenn das Spiel selbst etwas ändert (neuer Leiter, verschobene Fahrt, Umzug, Trennung), erfahren die anderen Teile und du nichts davon. Wird das an je einer Stelle gelöst, erledigen sich viele Punkte zusammen. Darum ist die Liste nach solchen Ursachen gebündelt.

**Was gut ist.** In einem langen Probelauf von 1963 bis 2001 gab es keinen Absturz. Beruf und Partner änderten sich nie ohne Frage. Wer eine Einladung annahm, war auch wirklich dabei. Auf derselben Route bringt mehr Können auf fernen Touren mehr Gipfel und weniger Tote.

**Was fehlt.** Die Berichte der Prüfer 1 (Spielen über die Knöpfe) und 5 (Verstand) gibt es nicht. Ich habe nur Teile davon nachgeholt. Bericht 7 ist inzwischen abgeschlossen. Seine lange Liste mit Grenzwerten wurde auf deine Entscheidung gekürzt, 1.681 von 2.488 Zeilen sind weder nachgerechnet noch gelesen, zwei bei Geld blieben offen. Dort können weitere Fehler stecken.

**Fragen an dich.** Nur wo das Konzept schweigt.

1. Wer eine vorhandene Figur übernimmt, verliert eine Partnerin, die nur als Name existiert, samt Kindern und Unterhalt. Vorschlag ist, es so zu lassen und beim Übernehmen zu sagen, dass das Privatleben neu beginnt.
2. Wer beim Systemwechsel im Westen bleibt, zahlt Umzugskosten und kann ins Minus rutschen. Vorschlag ist, dann keine zu verlangen.
3. Wird eine versicherte Fahrt abgesagt, gibt es die Versicherung nicht zurück. Vorschlag ist, sie zurückzuzahlen, solange noch niemand abgereist ist.
4. Wie zählt beim Kredit die Zeit vor Spielbeginn? Vorschlag ist, für alle den heutigen Lohn als Vorgeschichte zu nehmen (gehört zu Nr 13).
5. Die Programmierer haben an 161 Stellen selbst etwas angenommen (Liste in `spiel/redwm/b/annahmen.txt`). Vorschlag ist eine gemeinsame Liste mit Ja oder Nein je Zeile. Beispiele, nur gelesen und nicht nachgestellt, sind Firmentage, die nur bei dir zählen, Flicken, das nichts kostet, Gegenden, die von jeder Tour wissen, und beschädigte Teile eines Spielstands, die still wegfallen.

## Liste

Schwere A heißt Absturz, Spielstand kaputt oder klar falsch. B heißt, eine Regel fehlt oder du wirst übergangen. C ist klein. „Alte Nummern“ nennen Bericht und Fund, dort stehen die Befehle zum Nachstellen. „neu“ sind eigene Funde. Dateien liegen unter `spiel/kern/Karriere/`.

| Nr | Was der Spieler erlebt | Ursache | Wo noch | Vorschlag | Alte Nummern |
|---|---|---|---|---|---|
| | **Ein alter, gescheiterter Versuch gilt als Route.** Gemeinsam. Versuche bleiben Geschichte und werden nie eine Route. Dazu eine Probe, dass jede Route am Gipfel oder am Wandende endet. | | | | |
| **1** A | Es gibt eine Erstbesteigung weit unter dem Gipfel. Dhaulagiri II 1963 auf einer Linie, die 2.200 m darunter endet, Cerro Torre 1964 800 m darunter. Der Berg gilt dann als bestiegen. | Beim Zurücksetzen auf „noch nicht geklettert“ geht das Merkmal „nur ein Versuch“ verloren. `spiel/kern/Daten/MassivTeile.cs` (NochOffen). Das Konzept sagt, alte Versuche beenden keine Route | Berg auf der Karte (`spiel/kern/Welt/Weltgeschichte.cs`) und ferne Touren (`Fern/BlattErgaenzen.cs`). In den Karten 255 Versuche ab 1963, davon enden 211 mehr als 150 m unter dem höchsten Punkt | Das Merkmal behalten. Schon eingetragene Erfolge in alten Ständen prüfen | neu |
| | **Eine Fahrt wird verschoben, und nicht alles wandert mit.** Gemeinsam. Eine gemeinsame Stelle für jedes Verschieben, die alles neu setzt, was am Datum hängt (Erinnerungen, Zahltag, Urlaub, Förderung, Genehmigung). | | | | |
| **2** A | Das Spiel stürzt mit „Die Frist ist schon vorbei“ ab, nachdem eine Fahrt nach vorn verlegt wurde (20 von 20). Heute verlegt das Spiel selbst nur nach hinten, der Weg ist für die Seiten offen. | Beim Verlegen bleiben die alten Erinnerungen liegen. `Expeditionen/Fristen.cs` | Materialfrage rechnet genauso, dort kein Absturz erreicht | Alte Erinnerungen beim Verlegen streichen | 3/F1 |
| **3** A | Fahrt um ein Jahr verschoben, kassiert wird trotzdem am alten Tag. Leute fliegen aus dem Team, auch der Leiter. | Der Zahltag hört nicht auf das Verschieben. `Geld/GeldFahrt.cs` | Nr 4 und 5, auch Verschieben durch die Genehmigung | Zahltag mit der Fahrt verschieben | 7/F3 |
| **4** B | Der Urlaub bleibt am alten Datum gebucht und fehlt im Urlaubsrest. | `Geld/GeldUrlaub.cs` hört das Verschieben nicht | „Ein Jahr später“ aus dem Spiel und der spätere Termin bei der Genehmigung | Beim Verschieben neu buchen | 3/F5, 7/F7 |
| **5** B | Wird eine geförderte Fahrt verschoben und dann abgesagt, ist das Fördergeld weg (bis 5.000 M). | Förderung wandert nicht mit. `Geld/GeldGeber.cs` | Nr 3 und 4 | Förderung mit der Fahrt verschieben | 7/F8 |
| **6** C | Dieselbe Materialfrage steht zweimal gleichzeitig offen (dreimal gesehen, 1981, 1996, 1998). | Ursache offen, vermutlich alte Erinnerung wie Nr 2 | nicht gesucht | Zusammen mit Nr 2 ansehen | neu |
| | **Nach dem Laden fehlt etwas.** Gemeinsam. Alles, was sich ein Teil merkt, mitspeichern. Dazu eine Probe, die gespeichert und ungespeichert weiterlaufen lässt und vergleicht. | | | | |
| **7** A | Eine große Tour war „ohne Seil“ geplant, nach dem Laden ist sie „üblich“ und endet an einem anderen Tag. | Der Stil wird nicht gespeichert. `Fern/Fernfahrt.cs` | Nr 8 und 9 | Stil speichern | 7/F4 |
| **8** A | Eine Rettung steht nach dem Laden nicht mehr in der Chronik. | Nicht gespeichert. `Ruhm/RuhmTouren.cs` | Nr 7 und 9 | Mitspeichern | 7/F5 |
| **9** B | Wer jemanden am Berg zurückgelassen hat, verliert durch Laden den schlechten Ruf. | Nicht gespeichert. `Beziehungen/NachDerTour.cs` | Nr 7 und 8 | Mitspeichern | 7/F6 |
| | **Wege nur für die eigene Figur (oder nur für die anderen).** Gemeinsam. Für beide denselben Weg nehmen. | | | | |
| **10** A | Mit Schulden isst die Figur trotzdem „normal“ und kommt nicht heraus. Nach drei Jahren minus 157 M, dieselbe Figur als anderer plus 3.119 M. | Der Lohn löscht mitten im Monat den Schuldenstand, danach wird das Essen gewählt. `Geld/GeldHaushalt.cs` | Die 12 Monate bis zur kleineren Wohnung beginnen jeden Monat neu. Partnerlohn, Fixum, Raten | Lebensart einmal vor allen Buchungen des Monats festlegen | 4/4.1 |
| **11** A | Wer eine Figur übernimmt oder nach einer Trennung Schulden teilt, schuldet wieder fast alles (7.392 wird 8.696, 41.084 wird 64.500). | Für andere wird das schon Bezahlte nicht mitgeführt. `Geld/GeldKredit.cs` | Teilen der Schulden bei Trennung | Für alle mitführen | 7/F2 |
| **12** A | Die Frage nach dem Namen der neuen Route kommt endlos wieder, wenn alle Vorschläge vergeben sind. Bei automatischer Antwort Absturz. | Nur der Spielerweg hat keinen Ersatznamen. `Ruhm/RuhmGeschichte.cs` (FrageNachName) | Andere haben Ersatz in `Fern/Fernthema.cs` (NameFuer) | Denselben Ersatz nehmen | 7/F1 |
| **13** B | Die Bank leiht der Figur am Anfang viel weniger als derselben Figur als anderer (294 M gegen 3.529 M). | Figur zählt echte Buchungen, andere den heutigen Lohn als ganzes Jahr. `Geld/GeldKredit.cs` (Banklohn) | Wohnungskauf und die Frage, ob man sich einen Kredit traut | Für beide gleich rechnen, fehlende Monate für beide mit heutigem Lohn füllen | 4/4.3 |
| **14** B | Trotz Schulden bekommt nur die Figur einen neuen Kredit. | Zusätzliche Sperre nur für andere. `Geld/GeldKredit.cs` (Kreditrahmen) | keine weitere gefunden | Laut Konzept sperrt nur eine unbezahlte Rate, also die Zusatzsperre streichen | 4/4.4 |
| **15** B | Freunde nehmen die Figur nie auf eine kleine Tour mit und fragen sie nicht (0 von 43, als anderer 43 von 43). | Die Figur wird übersprungen. `Beziehungen/Kennen.cs` (BringtJemandMit) | Für die Figur gibt es auch keine Frage, ob sie selbst jemanden mitbringt | Als Einladungsfrage stellen | 4/4.7 |
| **16** B | Ist ein Platz am Berg vergeben, hat die Figur vier Auswege. Andere werden um ein Jahr verschoben, auch in eine Sperre, und platzen. | Die vier Wege gibt es nur für die Figur. `Expeditionen/Genehmigungen.cs` | `Planung/PlanungSaison.cs` (Verschiebe) prüft die Genehmigung im neuen Jahr nicht | Andere wählen aus denselben Wegen, „ein Jahr später“ nur wenn dann erlaubt | 4/4.8 |
| | **Der Kern ändert etwas und sagt es niemandem.** Gemeinsam. Jede Änderung an einer Fahrt mit dem Spieler (abgesagt, geplatzt, gestrichen, neuer Leiter) an einer Stelle melden. Darauf hören Meldung, Genehmigung und Erinnerungen. | | | | |
| **17** B | Die geplante Fahrt ist einfach weg, oder der Spieler ist gestrichen, ohne ein Wort. Gründe z. B. Geld fehlt am Zahltag, Leiter ohne Geld, verspätet heim. | Niemand schreibt dazu etwas. `Geld/GeldFahrt.cs` (MussStehen), `Geruest/Fahrten.cs` (Heraus) | Kein Geld, keine Genehmigung, zu wenige Leute. Medienvorschuss wird dabei still zurückgeholt | Ein Satz mit Grund für jeden dieser Fälle | 8/F19, 3 Verdacht verspätet, neu |
| **18** B | Jemand springt ab, der Leiter wechselt oder man ist plötzlich selbst Leiter, ohne ein Wort. | Auf das Ausscheiden hört keine Meldung. `Geruest/Fahrten.cs` (Heraus) | Abreisetag (Verletzte, noch Reisende) | Ein Satz je Ausfall und Leiterwechsel | 8/F20 |
| **19** B | Nach einem Leiterwechsel fährt eine Expedition ohne die nötige Genehmigung los, ohne Strafe (4 von rund 1.900). | Leiterwechsel löst keine neue Prüfung aus. `Expeditionen/Genehmigungen.cs` | Nr 20 | Bei neuem Leiter neu prüfen | 3/F2 |
| **20** B | Wer die Leitung übernimmt, bekommt keine Erinnerungen und keine Frage bei zu wenigen Leuten. | Erinnerungen entstehen nur beim Aufstellen und Verschieben. `Expeditionen/Fristen.cs` | Jeder Weg, auf dem man später Leiter wird | Bei Leiterwechsel anlegen | 3/F3 |
| **21** B | Eine Einladung oder das Firmenangebot annehmen streicht still die eigene Fahrt zur selben Zeit, beim Freund zählt das als Wortbruch. Vorher keine Warnung. Firmenangebot, während man unterwegs ist, bewirkt ein Ja nichts. | `Expeditionen/Einladen.cs`, `Expeditionen/Firmen.cs`, `Planung/PlanungMitkommen.cs` (MachtFrei) | Nur bei „mitkommen“ steht die Warnung schon dran | Vor der Zusage sagen, was wegfällt. Geht es nicht, sagen warum | 2/V1, neu |
| **22** B | Man lädt jemanden zu einer Tour ein und bekommt keine Antwort. | Nur bei Expeditionen gibt es den Satz. `Expeditionen/Einladen.cs` | Wunschleute beim Planen (`Planung/PlanungSpieler.cs`) | „Kommt mit“ oder „kommt nicht mit“ wie bei Expeditionen | 8/F21 |
| **23** B | Wer das Anhalten bei Einladungen abschaltet, erfährt gar nicht mehr, wer zu- oder absagt. | Ohne Anhalten wird der Satz weggeworfen. `Karrierewelt.Halte` | Verlorener Gipfelplatz, Konkurrenz um die Erstbesteigung, Geldgeber weg | Satz immer ablegen, Anhalten nur zusätzlich | 8/F31 |
| **24** B | Herzinfarkt oder Schlaganfall ohne Meldung, man liest nur „Dein Konto ist leer“. | Niemand hört auf das Ereignis. `Leute/LeuteGesundheit.cs` | Zu Hause gibt es gar keinen Satz über eigene Krankheit oder Verletzung | Satz dazu | 8/F22 |
| **25** B | Ohne Geld passiert still nichts. „Strafe zahlen“ gewählt, Frage weg, Sperre bleibt. Einlagern gewählt, Material wird heimgeschickt oder ist weg (500 kg). | Kein Zweig für „reicht nicht“. `Expeditionen/Heimlich.cs`, `Expeditionen/Einlagern.cs` | Polizei und großes Feiern (dort kommt ein Satz) | Sagen, dass das Geld nicht reicht | 8/F3, 7/F16 |
| **26** B | Liegen weniger als 14 Tage bis zur Frist, kommt keine Erinnerung und das Material fliegt still mit Aufpreis. | `Expeditionen/Fristen.cs` | alle Fristen kurz vor Abreise | Dann sofort fragen | 7/V6 |
| **27** C | Nach Freilassung aus einer Entführung, Raub oder erreichtem kleinen Ziel kommt kein Satz. | Nur ein Zeichen ohne Text | nicht gesucht | Sätze ergänzen | 8/V3 zum Teil |
| **28** C | Verlorene oder kaputte Ausrüstung (z. B. das Seil) verschwindet ohne Satz. | `Geld/GeldAusruestung.cs` | nicht gesucht | Satz ergänzen | 8/V4 |
| | **Umzug.** Gemeinsam. Beim Umzug geplante Fahrten und den Urlaub neu rechnen. | | | | |
| **29** B | Nach dem Umzug rechnet die geplante Fahrt weiter mit der Anreise vom alten Ort (32 Tage statt 2). | Reisetage hören nicht auf den Umzug. `Geruest/Fahrten.cs` | Urlaub und Heimkehr hängen daran | Neu rechnen, wenn alle dann Zeit haben | 3/F4 |
| **30** B | Nach weitem Umzug wird Urlaub doppelt bezahlt (Anspruch 19 Tage, 27 bezahlt). | `Geld/GeldBeruf.cs` | nicht gesucht | Schon verbrauchte Tage mitnehmen | 7/F11 |
| | **Nach einer Trennung bleibt etwas hängen.** Gemeinsam. Eine Meldung „getrennt“ für jede Trennung und jeden Tod des Partners, auf die alle hören. | | | | |
| **31** B | Die Ex bleibt Begleitung im Basislager, das Geld dafür (5.932 M) ist weg. | Beim Trennen bleibt die Begleitung stehen. `Beziehungen/Privatleben.cs` | Tod des Partners | Begleitung streichen, Geld zurück | 7/F10 |
| **32** C | Bei Ehen von vor Spielbeginn gilt der Ex weiter als Angehöriger. | Das Merkmal wird nie entfernt. `Beziehungen/Familie.cs` | Später geschlossene Ehen setzen es gar nicht | Bei Heirat setzen, bei Trennung löschen | 7/F18 |
| | **Aufgehört oder tot, trotzdem noch dabei.** Gemeinsam. Beim Aufhören und beim Tod an einer Stelle Pläne, Fragen und Ämter aufräumen. | | | | |
| **33** B | Wer beschlossen hat aufzuhören, plant jahrelang neue Fahrten (20 von 20). | Die Planung fragt den Entschluss nicht. `Ruhm/RuhmKarriere.cs` | Aufhören aus Altersgründen | Nur Angefangenes zu Ende bringen (Konzept) | 7/F9 |
| **34** C | Nach dem Aufhören kann man eine alte Anfrage noch annehmen, ist wieder Leiter und wird am Abreisetag still gestrichen. | Offene Fragen bleiben. `Ruhm/RuhmRueckblick.cs` | Fürsprache, Gegenangebot | Fragen zu Fahrten zurückziehen | 3/F6 |
| **35** C | Anfragen von Toten bleiben offen, beim Mitbringen kommt der Freund noch dazu. | Beim Tod bleiben die Fragen. `Beziehungen/Kennen.cs` und Fragenverwaltung | Gegenangebot (wird abgefangen) | Fragen des Toten entfernen | 3/F7 |
| **36** C | Ein toter (oder aufhörender) Organisator bleibt Organisator, auch am Berg (30 von 30). | `Expeditionen/Vereine.cs` gibt Ämter ab, nicht dieses Feld | Organisator, der aufhört | Aufgabe weitergeben | 3/F8 |
| **37** C | Rentner oder Eltern in Babypause antworten „Ich bin noch nicht wieder gesund“. | Ein Satz für alle Gründe. `Planung/PlanungMitkommen.cs` | jede Absage aus anderem Grund | Den wahren Grund nennen | 7 Liste 3, Fund 19 |
| | **Geld verschwindet oder entsteht.** Gemeinsam. Jede Rückgabe an einer Stelle buchen, mit Probe vorher gleich nachher. | | | | |
| **38** B | Unverbrauchter Buchvorschuss geht zurück, danach wird der volle Vorschuss noch einmal verlangt (4 von 4). | `Geld/GeldMedien.cs` | andere Verträge mit Vorschuss | Nur den offenen Rest verlangen | 7/F12 |
| **39** B | Ein bezahlter Mitfahrer fällt aus, sein Lohn (3.000 M) ist weg. Bei Absage verlieren die Zahler ihren Anteil. | `Geld/GeldFahrt.cs` | Reisegeld für Eingeladene (nicht nachgestellt) | Nicht Verdientes an die Zahler zurück | 7/F13 |
| **40** B | Die Gutschrift für die gesparte Heimreise bleibt auch nach der Absage. | `Planung/PlanungRoute.cs` | nicht gesucht | Bei Absage zurückbuchen | 7/F14 |
| **41** B | Fördergeld aus demselben Jahr verfällt zur Hälfte, aus dem Folgejahr nicht. | `Geld/GeldGeber.cs` | Nr 5 | Gleich behandeln | 7/V2 |
| **42** B | Bei einer neuen Sperre im Land sagt das Spiel „die Gebühr kommt zurück“, es kommt nichts. | Keine Rückbuchung. `Expeditionen/Genehmigungen.cs` (NeueSperren) | Teilnehmer bekommt danach noch „Antrag abgelehnt“ | Gebühr zurückbuchen | 8/V1 |
| **43** C | Ein geliehenes Stück geht am Berg verloren, der Verleiher hat es trotzdem. | `Geld/GeldAusruestung.cs` | nicht gesucht | Beim Verleiher abziehen | 7/F15 |
| **44** C | Alpenverein im Dezember verlassen und wieder beitreten kostet noch einmal 50 M. | `Geld/GeldKredit.cs` | nicht gesucht | Bezahltes Jahr merken | 7/V3 |
| | **Namen in den Daten passen nicht zusammen.** Gemeinsam. Über feste Kennungen vergleichen statt über Namen, dazu eine Probe, die jeden Namen sucht. | | | | |
| **45** B | Am Kilimandscharo kostet es nie Eintritt (Konzept 100 M je Person). | Daten schreiben „Kilimandscharo“, Bergliste „Kilimanjaro“. `daten/genehmigungen.json`, `Expeditionen/Genehmigungsregeln.cs` | 18 Namen ohne Berg, die meisten noch nicht auf den Karten | Kennungen | 2/2.1, 8/F23 |
| **46** B | Yala Peak und Langshisa Ri verlangen ab 2002 eine große Genehmigung (500 und 1.000 M, 2 Monate). | „Yala“ und „Langsisa Ri“ in den Regeln. `daten/genehmigungen.json` | wie Nr 45 | Kennungen | 2/2.2, 8/F24 |
| **47** B | Sechs Expeditionen von 1963 gehen eine ganz andere Route (Nanga Parbat Normalweg statt Rupalflanke). | Route wird am Wort gesucht und sonst still leer. `Leute/LeuteExpeditionen.cs` | nur diese Stelle | Routenkennung in die Daten, fehlende Route melden | 8/F33 |
| | **Regel aus dem Konzept ist nicht angeschlossen.** Gemeinsam. Je Regel anschließen und mit einer Probe zeigen, dass sie etwas ändert. | | | | |
| **48** B | Lawinen auf fernen Touren haben keine Folgen (keine Schuld, kein Gerede). Rund 15.000 Touren, 4 Tote, 0 Meldungen. | Die Lawine wird nicht weitergegeben. `Fern/Fernthema.cs` (KommHeim), Fernrechnung ohne Eintrag | `WM_ANFRAGEN.md` Nr 80 steht auf erledigt | Wie bei Touren auf der Karte melden | 2/2.4, 4/4.6 |
| **49** B | „Ab 1991 nur mit Bergführer“ gilt nie. | `fuehrer_pflicht_ab` liest niemand | alle Berge mit diesem Eintrag | Beim Planen prüfen und Grund nennen | 2/2.3, 8/F23 |
| **50** B | Eine Genehmigung läuft nie ab (200 Tage am K2 trotz 12 Wochen). | `gueltig_wochen` liest niemand | alle Länder mit 6, 8 oder 12 Wochen | Dauer beim Antrag prüfen | 2/V2, 8/F25 |
| **51** B | Im Kriegsgebiet kommt trotzdem der Hubschrauber. | Rettung fragt nicht nach Krieg (Notfallregeln, Dienst) | alle Kriegsgegenden mit Hubschrauber, auch ferne Teams | Im Krieg kein Hubschrauber | 8/F28 |
| **52** B | Partner und Familie stört ein Kriegsgebiet nicht. | Gefahrenstufe kennt keinen Krieg. `Beziehungen/Privatleben.cs` (Klingt) | Ärger zu Hause nach der Tour | Krieg mitzählen | 8/F29 |
| **53** B | Verschollene werden nie gefunden (383 Tote, 20 Verschollene, 0 im Merkbuch). | Ferne Tote werden nicht eingetragen, `Verschollene.FernVorbei` ruft niemand. `Fern/Fernthema.cs` | Verschollene von vor 1963, eigene Funde ändern die Chronik nicht | Eintragen und Regel aufrufen | 8/F30 |
| **54** B | Bei der Versicherung schwindeln hat keine Folgen. | Angaben werden nicht gespeichert. `Anschluss/IGeld.cs` (Versichere), `Geld/GeldKredit.cs` | Winter, Höhe, „ohne Seil“ | Angaben speichern und bei der Rettung vergleichen | 8/F32 |
| **55** B | Die Genehmigung vor Ort auf einen anderen Berg umschreiben wirkt sofort, obwohl das Konzept Wartetage verlangt. | Wartetage werden gerechnet und nicht benutzt. `Expeditionen/Genehmigungen.cs` (Umschreiben) | nicht gesucht | Team wartet die Tage | 8/V6 |
| **56** C | „Aufgabe verpatzt“, „durch ihn gescheitert“, „alle in Gefahr gebracht“ ändern nie ein Verhältnis, fünf weitere Zeilen der Konzepttabelle fehlen ganz. | Werte in `daten/beziehungen_karriere.json` liest niemand. Ursache offen | Konzept Tabelle der Anlässe | Anschließen | 8/F26 |
| **57** C | 16 Leute auf einem Trekkingberg, erlaubt sind 12. Höchstzahlen werden nur beim Antrag geprüft, nicht wenn später jemand dazukommt. | `hoechstens_leute` der Einzelberge wird nicht geladen. `Expeditionen/Genehmigungsregeln.cs` | 18 Trekkingberge, Länder mit 12 und 15 | Laden und auch beim Dazukommen prüfen | 8/F27, 8/V5 |
| **58** C | Zwei eingestellte Werte wirken nicht. | `daten/privatleben_karriere.json` | keine | Anschließen oder streichen | 8/V8 |
| | **Angezeigte Zahl, Grund oder Satz stimmt nicht.** Gemeinsam. Anzeige aus derselben Rechnung nehmen wie die Wirkung, für jeden Grund einen eigenen Satz. | | | | |
| **59** B | Die Gefahr, ohne Genehmigung erwischt zu werden, ist zu klein angezeigt (3 statt 13 von 100). | Anzeige rechnet ohne andere Expeditionen. `Expeditionen/Genehmigungen.cs` (Ohne), `Expeditionen/Heimlich.cs` | beide Fragen mit „Ohne gehen“ | Dieselbe Rechnung | 4/4.5 |
| **60** B | Angezeigt 5 Jahre Sperre, es werden 10. Angezeigt 2.000 M Strafe, bezahlt 500 (Anteil). In Tibet fehlt die Haft. | `Expeditionen/Genehmigungen.cs` (Ohne) | beide Fragen mit „Ohne gehen“ | Die eigene Sperre und den eigenen Anteil zeigen | 8/F12, 4/V4 |
| **61** B | Frachtpreise passen nicht zur Abbuchung (Flugzeug 1.166 M, gebucht 273). Schon Gelagertes wird neu gefragt. | Frage und Buchung rechnen verschieden. `Expeditionen/Fristen.cs` | keine zweite Frachtfrage | Den Betrag zeigen, der wirklich dazukommt | 8/F13 |
| **62** B | „Dafür ist kein Geld da“, obwohl nur das Team voll ist. | Drei Gründe, ein Satz. `Expeditionen/Einladen.cs` (Reagiere) | Bitte, umsonst mitzufahren | Eigene Sätze | 8/F6 |
| **63** B | „Du hast das Buch nicht fertig geschrieben“ bei einem Zeitungsvertrag. | Jeder Vertrag heißt Buch. `Geld/GeldMedien.cs` | Filmverträge, Warnung vorher nur beim Buch | Satz je Vertragsart | 8/F16 |
| **64** B | Auf einem Antwortknopf steht „{wer}“. | Antwort ohne Namen. `Beziehungen/Privatleben.cs` (Stelle) | nur diese Antwort | Namen mitgeben | 8/F10 |
| **65** C | Ist ein Begleiter gesperrt, heißt es „zu spät“. | `Expeditionen/Genehmigungen.cs` (FrageLeer) | mehr als drei Jahre im Voraus, Land mit Einladung | Eigener Satz | 2/2.6 |
| **66** C | „Vom letzten Kredit sind noch X M offen“ meint nur rückständige Raten, nicht die Restschuld. | Text passt nicht zur Zahl (er_bank_nein_raten) | keine | „Rückstand“ schreiben | 8/V2 |
| **67** C | „Höchstens 0 M“ kurz nach einem Angebot über 1.423 M. | Die 0 steht fest im Programm. `Geld/GeldEreignisse.cs` | keine | Echte Zahl | 8/F11 |
| **68** C | „Höchstens 0 M nehmen“, „0 M anbieten“. | `Beziehungen/Zuhause.cs`, `Expeditionen/Einladen.cs` | keine | Antwort mit 0 nicht anbieten | 8/F14 |
| **69** C | „Dein Buch verkauft sich ordentlich. Es bringt 0 M“ (selbst nachgestellt, Lauf 11). | Urteil gewürfelt, Betrag 0. `Ruhm/RuhmVermarktung.cs` (Erscheint) | Film | Satz nach dem Betrag wählen | 8/F15 |
| **70** C | Anzeige der Haushaltskosten doppelt so hoch wie die Buchung (Partner mit eigenem Konto). | `Geld/GeldHaushalt.cs` | nicht gesucht | Anteil zeigen | 7/F17 |
| **71** C | „Du bist zurück von Matterhorn. Du warst 89 Tage weg.“ kommt am Tag des Abstiegs, die Heimreise läuft noch 6 Wochen, und man kann dort bleiben. | Satz rechnet mit der geplanten Rückkehr. `Zeit/ZeitthemaReisen.cs` | jede Tour mit langer Heimreise | Erst beim Heimkommen sagen, mit echten Tagen | neu |
| | **Sprache und Kleinkram.** Gemeinsam. In einem Durchgang erledigen. | | | | |
| **72** C | „1 Freunde“, „seit 1 Jahren“, „1 Tage weg“, „Matthias Schober have“. | Keine Einzahl. `Texte.Hole` | viele Sätze mit Zahl | Eine gemeinsame Regel für 1 | 8/F1 |
| **73** C | Ein Student hat „gekündigt“. | `Beziehungen/Bekannte.cs` | keine | Vorherigen Beruf beachten | 8/F2 |
| **74** C | „Am liebsten auf den Berg“, diese Antwort gibt es aber nicht. | `Beziehungen/Privatleben.cs` | kletternde Partner, die nicht reichen | Satz an die Antwort binden | 8/F4 |
| **75** C | „Hat sein Wort gebrochen“ bei einer Frau. | `Beziehungen/Streit.cs` | rund 12 weitere Sätze | Satz ohne Fürwort | 8/F5 |
| **76** C | „Das hast du selbst entschieden“ nach einer Verletzung. | `Leute/Kindheit/KindheitTouren.cs` | Freund stirbt | Grund beachten | 8/F7 |
| **77** C | Nach Sprachwechsel bleiben alte Wörter, im deutschen Text steht „February“ oder „I cannot afford it“. | Übersetzt wird beim Erzeugen. `Einladen.cs`, `PlanungSpieler.cs`, `Staat.cs`, `Fristen.cs` | jeder Monat und Zielname in Sätzen | Schlüssel speichern, beim Zeigen übersetzen | 8/F8 |
| **78** C | Datum als 1977-07-24. | `Beziehungen/Zuhause.cs`, `Geld/GeldEreignisse.cs`, `Privatleben.cs`, `Mentor.cs`, `Ruhm/RuhmEreignisse.cs` | Schwangerschaft, Reisen, Geld fehlt | Eine gemeinsame Datumsschreibweise | 8/F9 |
| **79** C | „Fels etwa 1.5“ auf Deutsch. | `Texte.Werte` | nur dieser Satz | Komma je Sprache | 8/F17 |
| **80** C | „Sowjetunion“, „Schweiz“ im englischen Text. | Länder gehen deutsch in den Satz | sechs weitere Sätze | Über Schlüssel übersetzen | 8/F18 |
| **81** C | „… weiß, was du getan hast“ sagt nicht was. Nach geglaubtem Abstreiten kommt gar keine Antwort (selbst nachgestellt). | `Beziehungen/Tricks.cs` (StehtRede) | Frage an Opfer von Tricks | Tat nennen, „er glaubt dir“ sagen | neu |
| **82** C | Eine kaputte Kartendatei wird nie gemeldet, die Berge wirken wie ohne Karte. | Fehler wird gemerkt, nie gezeigt. `Fern/Blattregal.cs` | gespeicherte Gegend (`Fern/Ferngegend.cs`, so gewollt) | Meldung zeigen | 8/V10 |

## Gestrichen und warum

| Alte Nummer | Grund |
|---|---|
| 2/V3 Route in der Kindheit fehlt | Die Route gibt es in den Karten |
| 3 Verdacht, Absturz bei der Materialfrage | Fünf Anläufe, kein Absturz |
| 3 Verdacht, Einladung hängt am alten Leiter | Die Antwort geht an den neuen Leiter, nur der Text nennt den alten |
| 4/4.2 eigene Figur und Geld ohne Seiten | Hängt an den Seiten, die noch nicht gebaut sind |
| 7/V1 Gelerntes wird täglich geleert | Betrifft nur Teams neben dir auf der Karte, das Spielen dort ist noch nicht gebaut. Gelesen, nicht nachgestellt |
| 7/V4 vier statt drei Kletterer | Liegt im erlaubten Rahmen von 2 bis 8 |
| 7/V5 weniger bei Polizei und Feier ohne Geld | Dafür gibt es eigene Sätze |
| 8/V3 zum Teil (Verspätung, Weiterziehen, Bekanntheit) | Wird an anderer Stelle gesagt |
| 8/V7 und 8/V9 | Ausdrücklich als Annahme notiert, siehe Frage 5 |
| 7 Probe `grenze36`, 10 Abweichungen beim Planen anderer Leiter | Selbst nachgestellt, 10 von 10 gleich. Ein späterer Schritt lehnt bei Schulden ab, betrifft nur die Pläne anderer |
| eigene Beobachtung, Bekanntschaft nach „Gern“ verloren | Das Treffen trägt man auf einer Seite ein, die noch fehlt |

## Je Fehlerart eine Zeile

| Art | Gefunden (Nr) | Versucht und Zahl der Fälle |
|---|---|---|
| 1 Sonderweg Spieler | 10, 11, 12, 13, 14, 15, 16 | 642 Stellen sortiert, Proben mit 8 Figuren über 10 Jahre, 43 Mitbringlagen, 4 Platzlagen |
| 2 Nur an einer Stelle repariert | 16, 48 | Nur die jüngsten Korrekturen und 3 Ladeläufe, nicht alle 40. Teilweise |
| 3 Übergang halb | 3, 4, 5, 29, 30, 31, 38, 39, 40 | Verschieben 22 bis 30, Nachfolge 40, Umzug 7, vier Listen aus Bericht 7 |
| 4 Seltene Kombination | 2 | Zufallsspiele, Sonderfälle am Berg 12, Kind als Nachfolger 6. Nicht jedes Paar, keine 150 Spiele. Teilweise |
| 5 Stilles Ausweichen | 47, 82 | 1.391 Stellen gelesen, 590 Ersatzwerte griffen in Läufen. Nicht jeder einzeln bewertet |
| 6 Entscheidung ohne dich | 17, 21 | Eigene Läufe über bis zu 38 Jahre, 46 angenommene Einladungen in einem Lauf, alle dabei. Keine Liste aller Wunschentscheidungen |
| 7 Keine Rückmeldung | 17, 18, 22, 23, 24, 25, 28 | 97 Meldungsarten, 65 Änderungssorten aus 6 Läufen, Geldmangel 3 Fälle |
| 8 Folgen vorher unsichtbar | 21, 60 | Nur nebenbei, Seiten fehlen. Nicht gezielt geprüft |
| 9 Anzeige passt nicht | 59, 60, 61, 70 | 211 Sätze mit Zahl, 143 Monatsabrechnungen, je 2.000 Würfe |
| 10 Falscher Ersatzwert | 46, 67 | Nur nebenbei bei den Grenzwerten (407 nachgerechnet) |
| 11 Falscher Zeitraum | 3, 4, 5 | Nur über Verschieben. Nicht gezielt geprüft |
| 12 Läuft, ist aber Unsinn | 1 | Eigene Läufe mit Saat 3, 4, 12 und 21, nur stichprobenweise gelesen, keine 60 Spiele. Teilweise |
| 13 Im Mittel richtig, einzeln falsch | 1 | 4.500 ferne Touren in 8 Jahren, längste, kürzeste, tödlichste und 15 zufällige angesehen. In 27 von 55 tödlichen stirbt die ganze Gruppe, das erlaubt das Konzept (ganze Seilschaft fällt), die Welt ist nicht geeicht. Am Berg selbst **nicht geprüft**. Teilweise |
| 14 Abgeschaltetes kommt zurück | 23, 33, 34, 35, 36 | 61 erzwungene Tode, 16 Nachfolgen, Liste von 1.040 Speichern |
| 15 Letzter Eintrag gewinnt | keine | Rund 25.000 Spielertage Buchungen gleich Kontostand, keine doppelten Kennungen |
| 16 Prüfung nach der Zusage | 21, 57 | Einladung, Firmenangebot, Höchstzahl. Nicht alle Zusagen aufgelistet. Teilweise |
| 17 Falsche Reihenfolge | keine | Rund 150 Paare früher gegen später, Genehmigung im selben Monat |
| 18 Harte Sperre | 12, 65 | 50 Ablehnungsgründe haben Text, Genehmigung davor und danach 3 Fälle |
| 19 Versteckt eingeschaltet | Frage 5 | 161 Annahmen gelistet, 937 Kommentare gelesen |
| 20 Beschriftung falsch herum | 75 | Nur beim Lesen von 2.003 Sätzen. Schalter auf Seiten fehlen |
| 21 Meldung ohne Zusammenhang | 81 | Beim Lesen mitgeprüft, nicht eigens gezählt. Teilweise |
| 26 Nie angeschlossen | 49, 50, 51, 52, 53, 54, 55, 56, 58 | 9 Zählläufe, 984 Blöcke nie durchlaufen, 135 Datennamen. Nicht jeder Block bewertet |
| 27 Eingangsdaten | 45, 46, 47 | 125 Bergnamen, 167 Heimatorte, 35 Länder, 20 Startfahrten |
| 28 Nach dem Laden anders | 7, 8, 9, 77 | 3.079 Felder, 69 Speicherpunkte |
| 29 Text passt nicht | 62, 63, 64, 69, 73, 74, 76 und weitere unter „Angezeigte Zahl“ und „Sprache und Kleinkram“ | 2.003 von 2.003 Sätzen neben ihrer Bedingung gelesen |
| 30 Falsche Richtung | keine | Ferne Touren, je 180 Teams, Matterhorn und Mont Blanc mit Können 6 gegen 9, dazu 3 gegen 9 und Waghalsigkeit. 3 statt 5 Berge, keine 400 Touren. Teilweise |
| 31 Prüfung prüft nichts | keine | 507 Prüfungen durchsucht, 17 verdächtige mit Zählern laufen lassen, alle prüfen wirklich. Gesamtlauf aller Prüfungen nicht gemacht |
| 32 Regeln widersprechen sich | 14, 51 | Nur nebenbei, Konzept nicht Seite für Seite gegen sich gelesen |

Zu Art 30. Bei freier Routenwahl meiner Probe sah es so aus, als stürben mittlere Könner am meisten. Auf fester Route (Brenvaflanke, Brouillardpfeiler) bringt mehr Können weniger Tote und nicht weniger Gipfel. Darum kein Fund.

## Was nicht geprüft werden konnte

- Alles, was erst auf den Seiten des World Mode angeklickt wird, und das Spielen der eigenen Expedition auf der Karte (nicht gebaut).
- Die Prüfpunkte der Prüfer 1 und 5, soweit oben „nicht geprüft“ oder „teilweise“ steht.
- Bericht 7, Liste der Grenzwerte, Stand 451f4af4. 1.681 Zeilen gestrichen (186 Fristen, 149 Leute, 1.346 übrige), 2 bei Geld offen (`Zeit/ZeitthemaBerg.cs` 150, `Fern/Fernblick.cs` 236). 397 Zeilen haben nach einem Skript keine Grenze, davon sind nur zwei von Hand angesehen. Diese Lücke habe ich nicht nachgeholt.
- Lange Läufe nur mit der Startfigur der Probewelt. Die verschiedenen Leben (Kind, verheiratet mit Kindern, Star, 45 Jahre) habe ich nicht eigens durchgespielt.
- Nr 6 hat noch keine gezeigte Ursache.

## Eigene Funde nachstellen

`spiel/redwm/gp/baue.py` baut die Proben in einer Kopie. Danach vom Wurzelordner `dotnet <Ziel>/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll gp <Fall>`.

| Nr | Fall | Bekommen |
|---|---|---|
| 1 | `einzeln` | 2 Erstbesteigungen und 3 neue Routen auf Versuchslinien in 8 Jahren |
| 6 | `lauf3`, `lauf12` mit `BIS=2001` | zwei gleiche Materialfragen offen |
| 17 | `arm` | Fahrt in 5, 61 und 200 Tagen platzt am Zahltag, kein Satz |
| 21 | `firma`, `firma_unterwegs` | eigene Fahrt weg ohne Satz, Ja unterwegs ohne Wirkung |
| 71 | `LESEN=1 ... gp lauf3`, 25.06.1980 | 89 Tage weg, Rückkehr erst am 05.08. |
| 81 | `rede` | geglaubtes Abstreiten, 0 Sätze |

## Anhang, nicht World Mode

Nichts Eigenes gefunden. Der Berg selbst war nicht Teil der Prüfung.
