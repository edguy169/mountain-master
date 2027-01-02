# Nachkontrolle World Mode, Prüfer 5E (Konzept und Verstand)

## Welche Stände geprüft wurden

| Teil | Stand von main |
|---|---|
| Eigene Liste, Liste von 5C, neue Teile | e462675f (S4c NACHSCHUB) |
| Punkte von WM-LEUTE (fertig gemeldet) | 3ca3243f (Nachkontrolle 5I) |
| Karten | 8b56c7a2 |

Nur geprüft, nichts behoben. Nachgestellt im laufenden Spiel mit eigenen Probeläufen in Kopien. Wo Abweichungen davon gelten, steht es beim Punkt.
Seit 3ca3243f ist main weitergelaufen (bis 2ff0a07e). Die Stellen zu N1, N2 und C28 sind dort unverändert (Fernthema.cs hat nur eine gelöschte Zeile, die die Stelle nicht berührt). Neu laufen gelassen wurde dort nichts.

## Das Wichtigste zuerst

### N1, Schwere A, neu: Ab April 1965 kommt in einer Welt keine fremde Tour mehr vom Berg zurück
* Stand 3ca3243f, Welt 9711 (Büroangestellter, 5.000 M), jeden Tag weiter, alle Fragen mit der Vorgabe beantwortet.
* Ab 04.04.1965 bleiben 47 Touren für immer am Berg. Rund 100 von 128 bis 135 Kletterern hängen dort fest. Touren am Berg je Jahr: 1963 237, 1964 318, 1965 56, 1966 4, 1967 4, 1968 7, 1969 4, 1970 2. Es erscheint keine Fehlermeldung.
* Welt 9712 lief auf demselben Stand normal, auf e462675f liefen beide Welten normal.
* Ursache: Ein kleines Team auf fremder Genehmigung (Fahrt 690, Istor-o-Nal) wartet mit der Rechnung auf die große Expedition (Fahrt 678). Als 678 am 04.04. dazukommt, zählt 690 nicht mehr als "wartet auf das Dach" (678 ist schon am Berg), aber noch als unberechnet. Darum glaubt das Spiel, eine Rechnung sei schon vorgemerkt, und merkt keine vor. Das gilt dann für immer.
* Stelle: kern/Karriere/Fern/Fernthema.cs, Rechne (Zeile mit "wartet") und WartetAufDach. Im Lauf mit Zwischenmeldungen gesehen: ab 04.04. nie wieder RechneNeue.

### N2, Schwere A, neu kaputt (bei B24): Die Trennung wird zweimal gefragt und zweimal bezahlt
* Stand e462675f. Wer zweimal "behalten" wählt, zahlt die Hälfte zweimal (Englisch 94.893, dann 90.393, dann 85.893. Deutsch 94.751, 90.251, 85.751).
* Stelle: kern/Karriere/Beziehungen/Familie.cs Zeile 216 meldet die Trennung doppelt, kern/Karriere/Geld/GeldHaushalt.cs Trennen läuft zweimal.

## Eigene Liste (Stand e462675f)

| Nr | Ergebnis | Wie nachgestellt |
|---|---|---|
| B3 | behoben | Anfänger (Können 1) lädt zum Nordpol ein, alle sagen ab ("noch nicht gut genug"). Mit Können 9 kommen Begleiter mit |
| B16 | behoben | Nebenjob mit keiner, 5 oder 11 Tagen, Lohn kommt, hält nach Speichern und Laden, Deutsch geprüft |
| B17 | behoben | Alpenverein 50 M im Jahr, einmal je Jahr, nach Speichern und Laden, Deutsch |
| B18 | behoben | Schmerzmittel und Aufputschmittel auf Expeditions- und Tourseite wählbar |
| B19 | behoben | Gepäck je Fahrzeug, nur beim Flugzeug kostet Übergewicht |
| B20 | behoben | Schwere Verletzung im Ausland: Krankenhaus mit Frage (18 % gegen 42 % bleibender Schaden), Zeile mit Datum, zwei Plätze im Flugzeug 3.374 M, Rückfahrt erstattet, mit und ohne Versicherung, sehr schwer 10 Tage, auch bei anderen Kletterern, mittlere Verletzung ohne Krankenhaus. Neue Funde N5 bis N7 |
| B21 | behoben | Nach Lukla gehen oder fliegen, Ausrüstung, bleibt gespeichert |
| B22 | behoben | Alle Ziele in 13 Gruppen, Suche, Auswahl, Deutsch |
| B23 | behoben | In der Pause kein Training, leichtes Training ab 3 Monaten |
| B24 | neu kaputt | Der alte Fund ist weg, dafür N2 (A) und N3 (B) |
| B28 | behoben | Warnung mit Betrag, Genehmigung verfällt, Frage, Knopf zum Beantragen. Dass die verfallene Gebühr (2.000 M) weg ist, steht in dieser Frage nicht |
| B29 | behoben | Abenteuer: Liste, Plan, Reise, Nachschub, Einladen, Tag für Tag, Bericht "als Erster", Tourenbuch, Zeitung. Neuer Fund N9 |
| C9 | behoben | Sammlungen im Tagebuch (1 von 82), nach Speichern und Laden, Deutsch |
| C10 | behoben | Meldung bei Streik |
| C11 | behoben | Hinweis auf den Staatskader in China und Russland |
| C12 | behoben | Ängstliche Träger, Meldung doppelter Lohn. Der Spieler als Leiter wird nicht gefragt, es wird von selbst gezahlt (Konzept um Zeile 3088 und 4256) |
| C24 | behoben | Einstellung für Routennamen |
| C26 | nicht behoben (B) | Der Abzug 25 nach dem großen Projekt kommt nach einem Erfolg nie (11.145 bis 0.981 nur 10), weil der Traum vorher gestrichen wird. Nach einem Fehlversuch kommt er. Der Teil "Gesellige ohne Freund" ist behoben. LeuteGesundheit.cs TrauerNachTour, Konzept um Zeile 8539 |
| C27 | behoben | Meldung "zu spät", Fristen beim Fragen. Neuer Fund N8 |
| C29 | behoben | Stolzer und egoistischer Partner (Konzept um Zeile 12220) |
| C30 | behoben | Anzahlung am Berg ausgegeben führt zu Stufe 3 mit Tagebucheintrag |

## Liste von 5C (Stand e462675f)

| Nr | Ergebnis | Wie nachgestellt |
|---|---|---|
| F1 | behoben | Abstiege: 775 Berge, 2.916 Routen, kein Berg mit Abstiegsroute in der Auswahl |
| F2 | behoben | Lohn an Tag 2, 16, 30: 110, 175, 240, kein Sprung. Bergführer nicht erlaubt, Wechsel zu Profi und Student an Tag 16: 122 |
| F3 | behoben für den gemeldeten Fall | 3 Welten bis Mitte 1965: 7 von 111 Geretteten mit 2 Rechnungen in 10 Tagen, keiner mit 3 oder mehr. Neuer Fund N10 |
| F9 | behoben | Lebenslauf bis 1977: Teilzeit, bei leerem Konto zurück in den alten Beruf, nie Schulden. 5 Lebende mit über 5.000 Schulden, davon keiner in Teilzeit, Studium oder ohne Arbeit |
| F10 | behoben | 6.957 Ziele, nur 1 ohne Höhe (ein Abenteuer), Teufelsturm 387 m, keine Seite mit 0 m |
| F11 | behoben | Denver nach Fitz Roy nur Schiff oder Flugzeug, nach Alaska Flugzeug oder Land mit Fähre (443 M, 7 Tage). Die Fähre wird nirgends genannt |
| F12 | nicht geändert | Tsering Norbu: 0 Touren, Konto 696 auf 969.245 bis 1976. Der Bauer hat es als Frage gelassen. Konzept um Zeile 15784: Fixum jeden Monat, ohne Bedingung. Keine neuere Entscheidung in der Merkliste. Offene Frage an den Auftraggeber |

F4 bis F6 macht S4e, F13 ist geklärt.

## Neue Teile gegen das Konzept (Stand e462675f)

| Teil | Ergebnis |
|---|---|
| Krankenhaus und Heimreise | läuft, siehe N5 bis N7 |
| Gepäck fliegen | passt |
| Abenteuer | laufen, auch der Nachschub (Planung, Fahrtseite, Packseite je Ort, bei Geldmangel kein Los, andere Kletterer auch). Umschalten kann nur der Leiter. Siehe N9 |
| Wer zahlt, entscheidet | passt für Eingeladene, Zurückbleibende und andere Kletterer. Siehe N5 |
| Firmen an weiteren Bergen | Zahlen passen zum Konzept (um Zeile 15509: Everest 13 Teams in 2016, Cho Oyu 3, Lhotse 4, Manaslu 6, Ama Dablam 6), Angebote und Lohn kommen an. Siehe N4 |
| Zelt kostet | passt (Denali, 125 M nach der Tour abgebucht). Der Preis steht nur da, wenn ein Zelt nötig ist |

## Punkte von WM-LEUTE (Stand 3ca3243f)

| Nr | Ergebnis | Wie nachgestellt |
|---|---|---|
| B25 | behoben | Nach gemeinsamer Tour Knopf "Lehren anbieten", Klick, Schüler lernt, Knopf zum Beenden. Passt eine Bedingung nicht, fehlt der Knopf ohne Grund |
| B26 | behoben | Fremde über Bekannte einladbar, 3 von 5 kamen. Neuer Fund N12 |
| B27 | behoben | 2 Welten bis 1966: 20 von 2.315 Touren anderer nach hinten verschoben |
| C13 | behoben | Toter Bekannter ohne Freundschaft: kein bleibender Verlust. Toter Freund: 25 |
| C14 | behoben | Ruf nur noch, wenn es jemand merkt: 11 von 12 mit Zurücklassen, 0 von 12 ohne |
| C16 | behoben | Nach einer Tour kennt man zuerst den bemerkten Zug |
| C17 | behoben | Drei leichte Alleingänge: Nachbar weiß es, wer weit weg ist nicht |
| C18 | behoben | Lebensziel neue Routen: 25, 50 und 100 je nach eigenen Routen |
| C19 | behoben | Nach der ersten eigenen Route ändert sich die Neugier, Tagebucheintrag |
| C20 | behoben | Gefahr in unbekannter Linie je nach Risikoblick 0.20 bis 1.00 |
| C21 | nicht behoben (C) | Eingebaut, kommt im Spiel aber nie vor. Welt 9712 bis 1970: 268 mal keine bekannte Route und nicht am Hausberg, 0 mal hat sich das Nachsehen "gelohnt". Der kleine Blick kostet je Kopf etwa so viel wie die ganze Fahrt (Beispiele: Meru 3.180 gegen 2.775, Vinson 13.422 gegen 13.257), erlaubt ist höchstens die Hälfte. Mit bekannter Route wurde in 2 Fällen erkundet. Das Konzept (um Zeile 14348) lässt kleine Gruppen direkt fahren, große Leiter, Vereine und Staat sollen erkunden. PlanungSaison.cs Vorbereitet |
| C22 | zu Recht gestrichen | Konzept um Zeile 11245: Rivalen werden können sie wie alle anderen. Mein alter Fund war falsch |
| C23 | behoben | Personenseite: "missing on the Eiger since 1963" und "Last seen 15 January 1963, West Flank", auch nach Speichern und Laden |
| C25 | behoben | Frage steht auf der Startseite, alle drei Antworten wirken (mitkommen, Linie gemerkt, abwarten). Beantwortet wurde im Lauf über das Programm, nicht über den Knopf |
| C28 | nicht behoben (C) | Während der Tour schweigt der Begleiter. Nach der Rückkehr, also genau dann, wenn laut Konzept (um Zeile 12580) erzählt wird, verrät ein treuer Begleiter auf einer weiter geheimen Tour sofort. Grund: Die beendete Fahrt wird nicht mehr gefunden, darum gilt niemand als "war dabei". Tricks.cs MerkeTrick. Nachgestellt an zwei stillen Touren, den Trick habe ich dabei selbst ausgelöst |
| F7 | behoben | Matterhorn bis 1966: Hörnli 87, Nordwand 74, Furggen 61, Zmutt 37 Personentouren. Siehe N11 |
| F8 | behoben | Gleiche Route 5 mal hintereinander in 90 Tagen: 0 |

## Weitere neue Funde

| Nr | Schwere | Fund | Stelle im Konzept oder Programm |
|---|---|---|---|
| N3 | B | Bei der Trennung steht "Verkaufst du, bekommst du 9.000 M", der Spieler bekommt 4.500 M | um Zeile 12386 |
| N4 | B | Angenommenes Führerangebot einer Firma wird wie eine eigene Expedition behandelt: Fragen zu Stil und Kosten je Kopf, endlose Suche nach Leuten, "braucht 8 Leute", "Absagen" kippt den Firmenauftrag ohne Folge, Fahrtseite zeigt "Wer: fragen" und "Für dich 100 M". Erst "kleiner planen" führt in die normale Firmentour | um Zeile 15556: Die Firma zahlt Reise, Genehmigung, Ausrüstung, der Spieler führt ihr Team |
| N5 | C | Nach "nach Hause" oder Entlassung aus dem Krankenhaus ist das Geld abgebucht, die Startseite zeigt bis zur Ankunft weiter "du lebst bei ... [Nach Hause]", der Knopf tut nichts | ZuhauseSeite.cs, PlanungSpieler.cs FahrHeim |
| N6 | C | Im Krankenhaus wird "heim oder bleiben" gefragt, "bleiben" bewirkt nichts. Der Wochenplan bietet dort weiter Training an. Die Startseite zeigt höchstens 3 offene Fragen und verdeckt die Krankenhauszeile | Krankenhaus |
| N7 | B | Sterben auf dem Weg ins Krankenhaus gibt es nicht | um Zeile 4798 (P178) |
| N8 | C | Kachel "Für ein Wochenende" (2 Klettertage) öffnet den Plan mit 7 Tagen am Berg, dadurch gilt die Frist von 4 Wochen zum Fragen | um Zeile 1689 und 13131, PlanenSeite.cs |
| N9 | C | Abenteuer: "Zahlen bis" zeigt ein Datum in der Vergangenheit (29.12.1962 bei Plan am 01.01.1963) | Fahrtseite |
| N10 | C | Suche und Rettung desselben Notfalls werden einzeln berechnet (2 Rechnungen an 2 Tagen). Dazu nur im Programm gelesen: "umsonst gerufen" wird nicht gespeichert. Das zeigt sich nur bei Speichern mitten in einer laufenden Suche, dahin bin ich im Spiel nicht gekommen | BergtourNotfall.cs, BergtourSuche.cs |
| N11 | B | Matterhorn Hörnligrat (leichteste Route): 0 von 87 oben, Nordwand 17 von 72. Laut Bauer Sache der Eichung | Stand 3ca3243f |
| N12 | C | Ein eingeladener Fremder steht beim Planen meist nicht in der Liste der Begleiter, keine Antwort, nicht entfernbar, Absage ohne Grund (29 von 36 nicht in der Liste) | PlanungMitkommen.cs Erreichbare gegen Mentor.cs DarfFragen |
| N13 | C | Kathmandu nach Everest bietet "Schiff 259 M, 13 Tage, Bombay Kalkutta" an (schon vorher so) | Reiseregeln.cs |

Außerdem: Die Prüfung EverestTeamsTests "Ab 1995 richten Firmen den Weg her" ist auf e462675f rot (38 von 39). Vom Bauer als alt gemeldet, gehört S4e.
