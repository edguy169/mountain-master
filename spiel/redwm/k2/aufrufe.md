# Aufrufe, die nur Prüfungen benutzen (zweite Runde K2)

Werkzeug `spiel/redwm/k2/aufrufe/` liest den ganzen Kern und die Prüfungen und folgt den Aufrufen. Das Fenster (Hauptfenster) ist nicht mit übersetzt, seine Aufrufe stehen unten bei Technik.

F Fund, D das Spiel rechnet dasselbe auf anderem Weg, H Hilfsrechnung oder Abfrage ohne eigene Spielregel, T Technik, O offen.

H ist am Namen, der Beschreibung und der Stelle beurteilt, nicht am laufenden Spiel.

Zahlen: 162 Aufrufe. F 12, D 25, H 87, T 31, O 7

| Nr | Art | Aufruf | Datei:Zeile | Bewertung |
|---|---|---|---|---|
| 1 | H | Abenteuererzaehler.Satz | Abenteuererzaehler.cs:33 | Satz zu einem Abenteuerereignis holen |
| 2 | H | Abenteuerkarte.Kachel | Abenteuerkarte.cs:142 | Reliefbild zeichnen, Aufruf kommt nur über das Fenster oder Prüfungen |
| 3 | H | Reliefbild.Png | Reliefbild.cs:32 | Reliefbild zeichnen, Aufruf kommt nur über das Fenster oder Prüfungen |
| 4 | H | Reliefbild.Rand | Reliefbild.cs:95 | Reliefbild zeichnen, Aufruf kommt nur über das Fenster oder Prüfungen |
| 5 | H | Reliefbild.Deckend | Reliefbild.cs:98 | Reliefbild zeichnen, Aufruf kommt nur über das Fenster oder Prüfungen |
| 6 | H | Spielkern.AbenteuerAb | SpielkernAbenteuer.cs:52 | Abfrage, ab welchem Jahr man hinkommt |
| 7 | H | Unterwegs.WennEineKommt | Aufstellung.cs:137 | Lawinenschätzung für eine Seilschaft, Rechenhilfe |
| 8 | H | Bewegungsregeln.GriffHaelt | Bewegungsregeln.cs:239 | Tabellenwert |
| 9 | D | Fixseile.BessereAus | Fixseile.cs:127 | Fixseile werden in Expeditionskarte.cs:264 ausgegraben und ausgebessert |
| 10 | O | Seilschaften.DarfLos | Seilschaften.cs:19 | Regel, wann man allein losgehen darf. Keine Seite und keine Rechnung im Spiel ruft sie. Nicht am Spiel nachgestellt |
| 11 | H | Steckend.SeilschaftenBis | Steckend.cs:147 | Auskunft über steckende Haken |
| 12 | H | Steckend.Plaetze | Steckend.cs:153 | Auskunft über steckende Haken |
| 13 | D | Unterwegs.AmBerg | UnterwegsBerg.cs:26 | Lawinen auf Lager rechnet die Expedition selbst (ExpeditionTag.cs:539 Berg.Zerstoert) |
| 14 | T | Bruecke.VonOberflaeche | Bruecke.cs:86 | Verbindung zur Oberfläche |
| 15 | T | Bruecke.Beschreibung | Bruecke.cs:155 | Verbindung zur Oberfläche |
| 16 | T | Datenbestand.Pflicht | Datenbestand.cs:32 | Daten laden |
| 17 | T | DatenLader.LadeGegend | DatenLader.cs:10 | Daten laden |
| 18 | T | DatenLader.LadeGegenden | DatenLader.cs:25 | Daten laden |
| 19 | T | DatenLader.LadeDaten | DatenLader.cs:56 | Daten laden |
| 20 | H | Wandnetz.FeldAn | MassivTeile.cs:142 | Feld in der Wand suchen |
| 21 | H | Bergereignisse.Gibt | Bergereignis.cs:471 | Abfrage |
| 22 | F | Bergtour.NimmTablette | BergtourHelfen.cs:44 | B18 Tabletten |
| 23 | H | Entscheidung.Hilft | Entscheidung.cs:277 | Rechenhilfe der Entscheidung |
| 24 | H | Gefahrenlage.Hoechstens | Gefahrenlage.cs:267 | Obergrenze für eine Schätzung |
| 25 | H | Wechten.RaeumeAuf | Wechten.cs:99 | Aufräumen alter Merker |
| 26 | H | LeutePlatzhalter.Trainingstage | LeutePlatzhalter.cs:103 | nur für Prüfungen gebaut |
| 27 | H | ZeitPlatzhalter.Freigepaeck | ZeitPlatzhalter.cs:61 | leerer Ersatz, wenn das Thema fehlt |
| 28 | H | ZeitPlatzhalter.Monatswerte | ZeitPlatzhalter.cs:66 | leerer Ersatz, wenn das Thema fehlt |
| 29 | H | ZeitPlatzhalter.Entfuehrt | ZeitPlatzhalter.cs:68 | leerer Ersatz, wenn das Thema fehlt |
| 30 | H | Postkarten.Karten | Postkarten.cs:41 | Beispielthema |
| 31 | H | Ereignisverzeichnis.Von | Ereignisverzeichnis.cs:16 | Nachschlagen eines Ereignisses |
| 32 | H | Ereignisverzeichnis.Zu | Ereignisverzeichnis.cs:31 | Nachschlagen eines Ereignisses |
| 33 | H | Expeditionsthema.HubschrauberMal | Beben.cs:32 | Abfrage zum Beben |
| 34 | T | Etappenblatt.MitStand | BlattErgaenzen.cs:15 | Werkzeug zum Bauen der Etappenblätter |
| 35 | T | Etappenblaetter.Kartenstand | Etappenblaetter.cs:9 | Werkzeug zum Bauen der Etappenblätter |
| 36 | T | Etappenblaetter.Baue | Etappenblaetter.cs:15 | Werkzeug zum Bauen der Etappenblätter |
| 37 | T | Etappenblaetter.BaueMitLinienAus | Etappenblaetter.cs:25 | Werkzeug zum Bauen der Etappenblätter |
| 38 | T | Etappenblaetter.BaueMitWegen | Etappenblaetter.cs:33 | Werkzeug zum Bauen der Etappenblätter |
| 39 | F | Geldthema.BestelleBuch | GeldAusruestung.cs:285 | B11 Buch kaufen (schon gemeldet) |
| 40 | F | Geldthema.SetzeNebenjob | GeldBeruf.cs:196 | B16 Nebenjob im Studium |
| 41 | D | Geldthema.Teile | GeldFahrt.cs:100 | Aufteilung der Kosten rechnet GeldFahrt.cs:121-126 selbst. Die Prüfung prüft eine Rechnung, die das Spiel nicht benutzt |
| 42 | F | Geldthema.SetzeAlpenverein | GeldKredit.cs:117 | B17 Alpenverein |
| 43 | F | Geldthema.SetzeRechte | GeldRechte.cs:27 | B1 Rechte an Buch und Film (schon gemeldet) |
| 44 | H | Geldtexte.Von | Geldtexte.cs:41 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 45 | H | Geldtexte.Von | Geldtexte.cs:42 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 46 | H | Geldtexte.Von | Geldtexte.cs:48 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 47 | H | Geldtexte.Von | Geldtexte.cs:55 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 48 | H | Geldtexte.Von | Geldtexte.cs:56 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 49 | H | Geldtexte.Von | Geldtexte.cs:58 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 50 | H | Geldtexte.Von | Geldtexte.cs:59 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 51 | H | Geldtexte.Von | Geldtexte.cs:61 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 52 | H | Geldtexte.Von | Geldtexte.cs:64 | Textbausteine ohne Verwendung, das Spiel baut diese Texte anders oder zeigt sie nicht (Vertragsende wird über VertragVorbei gesagt) |
| 53 | H | Jahreszeiten.Am | Jahreszeiten.cs:40 | Jahreszeit nachschlagen |
| 54 | T | Messung.Leeren | Messung.cs:21 | Zeitmessung |
| 55 | T | Themenwahl.Nur | Themenwahl.cs:35 | Themen für Prüfungen austauschen |
| 56 | T | Themenwahl.Und | Themenwahl.cs:41 | Themen für Prüfungen austauschen |
| 57 | T | Themenwahl.Statt | Themenwahl.cs:43 | Themen für Prüfungen austauschen |
| 58 | H | Kindheit.Koennen | Kindheit.cs:70 | Abfrage |
| 59 | H | Leutethema.HatteSchlaganfall | LeuteGesundheit.cs:39 | Abfrage, der Wert wird beim Körper übernommen |
| 60 | H | Planungsregeln.Denkbar | PlanungsregelnZahlen.cs:164 | Rechenhilfe, der Glaube an das Mögliche rechnet selbst (Leiten/Glaube.cs) |
| 61 | H | Planungstexte.Von | Planungstexte.cs:16 | Textbausteine ohne Verwendung |
| 62 | H | Planungstexte.Von | Planungstexte.cs:19 | Textbausteine ohne Verwendung |
| 63 | H | Planungstexte.Von | Planungstexte.cs:20 | Textbausteine ohne Verwendung |
| 64 | H | Planungstexte.Von | Planungstexte.cs:21 | Textbausteine ohne Verwendung |
| 65 | D | Ruhmthema.Gelesen | RuhmPost.cs:11 | Gelesen merkt sich die Post-Seite selbst (PostSeite.cs:58) |
| 66 | F | Ruhmthema.Sammlungen | RuhmTouren.cs:171 | C9 Stand der Sammelziele wird nie gezeigt |
| 67 | F | Reiseregeln.Freigepaeck | Reiseregeln.cs:176 | B19 Freigepäck je Fahrzeug zählt nie |
| 68 | O | Zeitthema.FuehrerInDerNaehe | ZeitthemaBerg.cs:300 | Bergführer in der Nähe (Anfrage 37, keine Konzeptregel gefunden), keine Seite zeigt sie |
| 69 | H | Zeitthema.Entfuehrt | ZeitthemaGefahr.cs:28 | Abfrage, die Entführung selbst läuft im Thema und wird dem Spieler gesagt |
| 70 | F | Zeitthema.Freigepaeck | ZeitthemaReisen.cs:66 | B19 Freigepäck je Fahrzeug zählt nie |
| 71 | H | Zeitthema.Monatswerte | ZeitthemaReisen.cs:127 | Gute Monate zeigt das Spiel über GuteMonate |
| 72 | H | Bezeichnungen.Schluessel | Bezeichnungen.cs:123 | Textschlüssel und Abfrage |
| 73 | H | Hochtraegerregeln.FuehrtTrupp | Hochtraeger.cs:68 | Textschlüssel und Abfrage |
| 74 | F | NeuerKletterer.Hinweise | NeuerKletterer.cs:191 | C11 Hinweis zum Staatskader wird nie gezeigt |
| 75 | H | Spielkern.NeuerKletterer | SpielkernKletterer.cs:35 | Vorlagen zum Erzeugen von Kletterern |
| 76 | H | Teams.Mitkletterer | Vorlagen.cs:45 | Vorlagen zum Erzeugen von Kletterern |
| 77 | H | Sauerstoff.Reicht | Sauerstoff.cs:26 | Anzeige von Sauerstoff |
| 78 | H | Sauerstoff.Anzeige | Sauerstoff.cs:43 | Anzeige von Sauerstoff |
| 79 | D | Spielkern.TrageEin | SpielkernKoerper.cs:53 | Bewegung trägt die Tour selbst in die Körper ein |
| 80 | D | Lagerbuch.LegeAb | Lager.cs:167 | Lager, Essen und Abbauen rechnet die Expedition mit eigenen Lagern. Nicht Zeile für Zeile verglichen |
| 81 | D | Lagerbuch.Iss | Lager.cs:179 | Lager, Essen und Abbauen rechnet die Expedition mit eigenen Lagern. Nicht Zeile für Zeile verglichen |
| 82 | D | Lagerbuch.BaueAb | Lager.cs:199 | Lager, Essen und Abbauen rechnet die Expedition mit eigenen Lagern. Nicht Zeile für Zeile verglichen |
| 83 | H | Lagerplaner.Flaschen | Lagerplaner.cs:212 | Bedarf an Flaschen und Essen, die Expedition rechnet über Leiterregeln.Flaschen |
| 84 | H | Lagerplaner.Rationen | Lagerplaner.cs:217 | Bedarf an Flaschen und Essen, die Expedition rechnet über Leiterregeln.Flaschen |
| 85 | H | Lagertexte.Schluessel | Lagerplaner.cs:281 | Textschlüssel |
| 86 | H | Lagertexte.Schluessel | Lagerplaner.cs:282 | Textschlüssel |
| 87 | H | Lagertexte.Schluessel | Lagerplaner.cs:283 | Textschlüssel |
| 88 | H | Lagertexte.Schluessel | Lagerplaner.cs:284 | Textschlüssel |
| 89 | H | Vorraete.Kg | Vorraete.cs:23 | Gewicht und Ablegen von Vorräten |
| 90 | H | Vorraete.Lege | Vorraete.cs:41 | Gewicht und Ablegen von Vorräten |
| 91 | D | Erzaehlregeln.Neu | Erzaehlen.cs:38 | Weitererzählen läuft über Tricks.cs:129-137 und Erzaehlregeln.Weitererzaehlen. Die Lügenprüfung WarGelogen ruft niemand, gehört zu B13 |
| 92 | D | Erzaehlregeln.WarGelogen | Erzaehlen.cs:52 | Weitererzählen läuft über Tricks.cs:129-137 und Erzaehlregeln.Weitererzaehlen. Die Lügenprüfung WarGelogen ruft niemand, gehört zu B13 |
| 93 | H | Expedition.StehtAn | ExpeditionLager.cs:283 | ruhige Tage überspringen, die Seite hat eine eigene Schleife |
| 94 | H | Expedition.Weiter | ExpeditionLager.cs:292 | ruhige Tage überspringen, die Seite hat eine eigene Schleife |
| 95 | H | Expeditionskarte.Seile | Expeditionskarte.cs:272 | Abfrage zu Seilen |
| 96 | F | Krisenregeln.GeldKnapp | Krisenregeln.cs:88 | C12 Regel bei knappem Geld auf der Expedition kommt nie vor |
| 97 | H | Leiterregeln.Flaschen | Leiterregeln.cs:218 | Rechenhilfen des Leiters, das Spiel nutzt andere Fassungen derselben Rechnung |
| 98 | H | Leiterregeln.WerZuerst | Leiterregeln.cs:302 | Rechenhilfen des Leiters, das Spiel nutzt andere Fassungen derselben Rechnung |
| 99 | D | Leiterregeln.ZweitesZiel | Leiterregeln.cs:314 | Zweites Ziel rechnet SpielkernSpaehen.cs:70-84 selbst |
| 100 | D | Leiterregeln.Rueckmarsch | Leiterregeln.cs:343 | Rückmarsch rechnet ExpeditionMorgen.cs:323 mit der ausführlichen Fassung |
| 101 | H | Marschregeln.Weg | Marschregeln.cs:43 | Anmarsch, das Spiel nutzt andere Fassungen |
| 102 | H | Marschregeln.Grob | Marschregeln.cs:76 | Anmarsch, das Spiel nutzt andere Fassungen |
| 103 | O | Spielkern.FuerDieFamilien | SpielkernExpedition.cs:48 | Zahlung an die Familien toter Hochträger: diese Summe ruft keine Seite und keine Geldrechnung auf. Nicht am Spiel nachgestellt |
| 104 | T | Spielkern.MarschBisEtwasPassiert | SpielkernExpedition.cs:91 | Aufrufe für den Ablauf ohne Seiten |
| 105 | T | Spielkern.WeiterBisEtwasPassiert | SpielkernExpedition.cs:106 | Aufrufe für den Ablauf ohne Seiten |
| 106 | T | Spielkern.Entscheide | SpielkernExpedition.cs:111 | Aufrufe für den Ablauf ohne Seiten |
| 107 | F | Spielkern.NimmTablette | SpielkernLeiten.cs:253 | B18 Tabletten |
| 108 | H | Tourverlauf.Oben | Tourverlauf.cs:155 | Abfrage |
| 109 | D | Umplanen.Aenderungen | Umplanen.cs:45 | Umplanen zuhause rechnet die Planung selbst (PlanungsregelnZahlen.cs:81 und :105, Gemuet.cs:169). Nur WasJetzt wird benutzt |
| 110 | D | Umplanen.Rueckschlag | Umplanen.cs:87 | Umplanen zuhause rechnet die Planung selbst (PlanungsregelnZahlen.cs:81 und :105, Gemuet.cs:169). Nur WasJetzt wird benutzt |
| 111 | D | Umplanen.FaehrtHin | Umplanen.cs:91 | Umplanen zuhause rechnet die Planung selbst (PlanungsregelnZahlen.cs:81 und :105, Gemuet.cs:169). Nur WasJetzt wird benutzt |
| 112 | D | Umplanen.ErstErkunden | Umplanen.cs:100 | Umplanen zuhause rechnet die Planung selbst (PlanungsregelnZahlen.cs:81 und :105, Gemuet.cs:169). Nur WasJetzt wird benutzt |
| 113 | D | Umplanen.BesseresAngebot | Umplanen.cs:108 | Umplanen zuhause rechnet die Planung selbst (PlanungsregelnZahlen.cs:81 und :105, Gemuet.cs:169). Nur WasJetzt wird benutzt |
| 114 | H | Plankopf.Von | Bergbild.cs:16 | Rechenhilfen der Linien |
| 115 | H | Linienbuch.Vergiss | Linienbuch.cs:30 | Rechenhilfen der Linien |
| 116 | H | Linienplaner.Tippe | Linienplaner.cs:99 | Feld für Feld malen, die Oberfläche malt über AusStrich |
| 117 | H | Linienplaner.KurzeRouten | Linienplaner.cs:160 | Vorschläge für kurze Routen und Teams anderer, nur im Bauwerkzeug und in Prüfungen |
| 118 | H | Linienplaner.WandVon | Linienplaner.cs:218 | Vorschläge für kurze Routen und Teams anderer, nur im Bauwerkzeug und in Prüfungen |
| 119 | H | Linienplaner.DurchDieWand | Linienplaner.cs:258 | Vorschläge für kurze Routen und Teams anderer, nur im Bauwerkzeug und in Prüfungen |
| 120 | O | Linienplaner.Erkunde | Linienplaner.cs:539 | Einen Tag mit dem Fernglas schauen (P221). Keine Seite ruft es. Nicht am Spiel nachgestellt |
| 121 | H | Spielkern.KurzeRoutenFuer | SpielkernLinien.cs:46 | Vorschläge für kurze Routen und Teams anderer, nur im Bauwerkzeug und in Prüfungen |
| 122 | D | Heimwegregeln.Allein | Heimweg.cs:49 | Allein heimgehen rechnet Heimwegregeln.Gehe (SpielkernNotfall.cs:54) |
| 123 | F | Heimwegregeln.Verletzt | Heimweg.cs:83 | B20 Verletzt nach Hause |
| 124 | D | Verschollenregeln.FindetFern | Verschollene.cs:32 | Funde weit weg rechnet RuhmGeschichte.cs:125-137 |
| 125 | D | Verschollene.FernVorbei | Verschollene.cs:113 | Funde weit weg rechnet RuhmGeschichte.cs:125-137 |
| 126 | T | Bergansicht.Bild | Bergansicht.cs:338 | Bild, Laden, Fenster schließen, Start |
| 127 | T | Spielwerte.Reliefdaten | SpielwerteAbenteuer.cs:280 | Bild, Laden, Fenster schließen, Start |
| 128 | T | Spielkern.Lade | SpielkernSeiten.cs:111 | Bild, Laden, Fenster schließen, Start |
| 129 | T | Spielkern.FensterSchliesst | SpielkernSeiten.cs:211 | Bild, Laden, Fenster schließen, Start |
| 130 | T | Spielkern.Starte | Spielkern.cs:50 | Bild, Laden, Fenster schließen, Start |
| 131 | H | Ortswendungen.Ist | Ortswendungen.cs:22 | Textbausteine für Szenen |
| 132 | H | Szenenfolge.Kopf | Tourende.cs:13 | Textbausteine für Szenen |
| 133 | H | Szenenfolge.Text | Tourende.cs:18 | Textbausteine für Szenen |
| 134 | H | Spielkern.LegeTeamAn | SpielkernTeams.cs:173 | weitere Teams anlegen, nur für Prüfungen |
| 135 | H | Spielkern.LegeTeamAnDerWandAn | SpielkernTeams.cs:183 | weitere Teams anlegen, nur für Prüfungen |
| 136 | O | Gemeinschaft.SeilBesitzer | Teilen.cs:16 | Wem ein Seil gehört und wer am selben Tag zuerst geht. Die Reihenfolge ruft niemand. Nicht am Spiel nachgestellt |
| 137 | O | Gemeinschaft.WerZuerst | Teilen.cs:79 | Wem ein Seil gehört und wer am selben Tag zuerst geht. Die Reihenfolge ruft niemand. Nicht am Spiel nachgestellt |
| 138 | T | Tempo.Eintragen | Tempo.cs:53 | Zeitmessung |
| 139 | T | Texte.Lade | Texte.cs:57 | Texte laden |
| 140 | T | Texte.Aus | Texte.cs:88 | Texte laden |
| 141 | T | Texte.FuerSeite | Texte.cs:241 | Texte laden |
| 142 | H | Berg.AusSchritten | Berg.cs:43 | Rechenhilfen zu Gelände und Sicht. VonRoute wären die Bilder eines Freundes, gehört zu C4 |
| 143 | H | Gelaende.PlatzInRoute | Gelaende.cs:255 | Rechenhilfen zu Gelände und Sicht. VonRoute wären die Bilder eines Freundes, gehört zu C4 |
| 144 | H | Routensicht.Sichtbarkeit | Routensicht.cs:120 | Rechenhilfen zu Gelände und Sicht. VonRoute wären die Bilder eines Freundes, gehört zu C4 |
| 145 | H | Routensicht.VonRoute | Routensicht.cs:167 | Rechenhilfen zu Gelände und Sicht. VonRoute wären die Bilder eines Freundes, gehört zu C4 |
| 146 | H | Vorrat.Unbekannt | Routensicht.cs:212 | andere Fassung wird benutzt |
| 147 | H | Schneelage.Lawinenstufe | Schnee.cs:465 | Abfragen |
| 148 | H | Spuren.Tritt | Spuren.cs:39 | Abfragen |
| 149 | H | Vorhersage.Kosten | Vorhersage.cs:120 | Abfragen |
| 150 | H | Wegsuche.Lager | Wegsuche.cs:266 | Abfragen |
| 151 | D | Wegsuche.Auswege | Wegsuche.cs:275 | Auswege und Weg unterwegs: die Tour rechnet in BergtourHelfen und ExpeditionMorgen selbst. Nicht Zeile für Zeile verglichen |
| 152 | D | Wegsuche.Unterwegs | Wegsuche.cs:315 | Auswege und Weg unterwegs: die Tour rechnet in BergtourHelfen und ExpeditionMorgen selbst. Nicht Zeile für Zeile verglichen |
| 153 | H | Wegsuche.Gruppe | Wegsuche.cs:338 | Name eines Eintrags |
| 154 | D | Wegsuche.WoSuchen | Wegsuche.cs:342 | Suchen rechnen BergtourSuche und ExpeditionSuche selbst. Die Expedition zählt dabei keine Felder (nur gelesen) |
| 155 | D | Wegsuche.SucheAb | Wegsuche.cs:386 | Suchen rechnen BergtourSuche und ExpeditionSuche selbst. Die Expedition zählt dabei keine Felder (nur gelesen) |
| 156 | H | Weltjahr.BekannteRouten | Weltjahr.cs:118 | Abfrage |
| 157 | D | Wetter.Umschwung | Wetter.cs:226 | Umschwung rechnet Vorausschau.cs:89 über MerktStunden |
| 158 | O | Tourwertung.Merke | Tourwertung.cs:502 | Trägt gelungene Leistungen in das Buch der Berge ein. Nur Prüfungen rufen es. Welche Folge das im Spiel hat, ist nicht geklärt |
| 159 | T | Zufall.Kopie | Zufall.cs:126 | Zufall |
| 160 | T | Zufall.Choices | Zufall.cs:309 | Zufall |
| 161 | T | Zufall.Shuffle | Zufall.cs:349 | Zufall |
| 162 | T | Zufall.Ganze | Zufall.cs:412 | Zufall |

## Datenfelder, die nur Prüfungen lesen (230)

Das sind keine Rechnungen, die eine Seite aufrufen müsste (gespeicherte Werte, Anzahlen, Listen). Geprüft wurde nur, ob eine Spielregel darin steckt: Bergtour.KannTablette gehört zu B18, sonst keine gefunden.

Art.Haeufig, Art.Anlass, Gelaendekachel.Hoehen, Gelaendekachel.Boden, Gelaendekachel.Spalten, Abenteuerkarte.Kacheln, Abenteuerkarte.Kachelpunkte, Abenteuerangabe.Ziel, Abenteuerangabe.Kurz, Abenteuerangabe.VergleichJahr, Abenteuerangabe.VergleichTage, Abenteuerregeln.Alle, Abenteuerregeln.Gestrichen, Gefahrregeln.AlleWer, Spielkern.Abenteuerordner, Bergfassung.JahrAb, Bergfassung.JahrBis, Bergfassung.HoeheAb, Bergtexte.Kennungen, Lawinenhergang.Hang, Lawinenhergang.Feld, Steckend.Risse, Punktstand.Fels, Punktstand.Eis, Unfall.Stunde, Stueck.Sturz, Stueck.Tot, Bergereignis.Tag, Bergereignis.Uhr, Bergereignis.Feld, Bergereignis.Was, Bergereignis.Lager, Bergereignis.Seile, Etappe.Stellen, Etappe.LaengeM, Etappe.Hoehenmeter, Etappe.Wert, Etappe.Gefahr, Etappe.Ort, Etappe.Minuten, Dateiserver.Adresse, Dateizugriff.Gelesen, Dateizugriff.Geschrieben, Datenbestand.Anzahl, Gegend.Ordner, Gegend.Felder, Gegend.Da, Massiv.Routenzahl, Massiv.Ortezahl, Bergort.Stelle, Bergort.BreiteM, Ereignisart.Haeufig, Ereignisart.Anlass, Berggruppe.GeplanteStunden, Beratung.Grenzen, Bergtour.KannTablette, Gemuet.Leer, Planblick.Sturz, Planblick.Draussen, Planblick.Summe, Abschnitt.Seil, Stellenblick.Fehlversuche, Verhaeltnis.Touren, Kennengelernt.A, Kennengelernt.B, Kennengelernt.Wo, FreundschaftGeaendert.Neu, Ausgemacht.Was, FerneTourVorbei.Versuche, Fuehrung.Stufe, Aufteilung.JeZahler, Aufteilung.Gaeste, Aufteilung.JeGast, Vertragsangabe.Geber, Vertragsangabe.Von, VertragGeschlossen.Betrag, Gefuehrt.Fuehrung, MedienErschienen.Einnahmen, Nachlass.Wer, Nachlass.Da, Nachlass.Schulden, Nachlass.Leute, Nachlass.Wartet, Nachlass.Draussen, Nachlass.Verfallen, Geerbt.Wer, Geerbt.Wohnung, Geerbt.Sachen, SchadenGeblieben.Stufe, Vorhaben.Art, Tourauskunft.Bergtage, Tourauskunft.JahreSelbst, TraumGeaendert.Alt, Zugesagt.Wer, Zugesagt.Fragt, Abgesagt.Wer, Abgesagt.Grund, ZielErreicht.Wer, ZielErreicht.Ziel, Leistungseintrag.Ruhm, Sammelstand.Id, Vermarktungsweg.Ruhm, Buchangabe.Ziel, BekannterGeworden.Wer, PostDa.Nr, ZeitungDa.Jahr, ZeitungDa.Monat, Frachtauskunft.TageVon, KarteGewechselt.Ordner, RuhmPlatzhalter.ChronikAnzahl, Hausereignis.Kennung, Hausereignis.Wege, Hausereignis.Antworten, Hausereignis.Werte, Hausereignis.Bedingungen, Blattregal.Karten, Bestand.Anzahl, Vorlauf.Bis, Karriereregeln.Berufe, NichtDabei.Grund, Messung.Zeiten, Themenwahl.Kennungen, Vormerkliste.Anzahl, Ruhmthema.ChronikAnzahl, Kartenlager.Geladen, Kartenstueck.Gebiet, Zielregeln.Stuecke, Eigenschaften.Regionen, Kletterer.DarfZumGipfel, Kartei.Anzahl, Profile.Alle, Versorgung.Grund, Lager.KenntPlatz, Lagerbedarf.Leute, Lagerbedarf.Durch, Bauplatz.Stufe, Bauplatz.Mehrere, Bauplatz.Liegen, Packzeile.Preis, Packergebnis.Stunden, Packergebnis.Preis, Packergebnis.Kg, Expedition.PauseBis, Lagerblick.Nr, Lagebild.Tag, Gruppenergebnis.Planer, Gruppenergebnis.Vorschlaege, Gruppenergebnis.Sicht, Gruppenergebnis.Grenzen, Gruppenergebnis.Gewaehlt, Gruppenergebnis.Kommt, Gruppenergebnis.Aufgaben, Gruppenergebnis.Anfuehrer, Tourverlauf.Fertig, Tourverlauf.Hochtraeger, Kolonne.TragenKg, Umplanen.RuhetagPlus, Geradheit.AbweichungM, Linienstueck.Anzahl, Linienbuch.Alle, Linienmeinung.Schwerste, Linienmeinung.Gefahr, Markierung.Wert, Umweg.Bis, Umweg.MehrStunden, Umweg.Schwerste, Umweg.Gefahr, Vorschlag.Route, Vorschlag.Neu, Aussichtsplatz.Unbekannt, Bergtour.TotGeglaubt, Heimwegblick.Tage, Heimwegblick.Ueberlebt, Heimreise.Krankenhaustage, Heimreise.Begleiter, Heimreise.MussFliegen, Heimreise.Plaetze, Heimreise.KrankenhausM, Notfalldienst.Karte, ToterAmBerg.Todesart, ToterAmBerg.HoechsterPunkt, Verirrung.Bemerkt, Verirrung.Gefunden, Tourort.Andere, Seitenthema.Berichte, Kopfspeicher.Anzahl, Spielwerte.Zeituhr, Spielkern.Gegenden, LadeErgebnis.GeladeneVersion, LadeErgebnis.Sicherung, LadeErgebnis.Schritte, LadeErgebnis.Sekunden, SpielstandException.Schluessel, Ortswendungen.Orte, Szene.Zeit, Tagebuchzeile.Uhr, Tagebuchzeile.Ort, Tagebuchzeile.Ergebnis, Firmenort.Unterwegs, Helfer.Woher, Tempo.Messungen, Texte.Fehlende, Texte.Schluessel, EigeneKarte.Staende, EigeneKarte.Abgesucht, Linie.Stunden, Linie.Gefahr, Linie.Schwerste, Linie.Grau, Linie.Luecken, AuswegAufDerKarte.Art, AuswegAufDerKarte.Tage, AuswegAufDerKarte.Gefahr, AuswegAufDerKarte.Felder, WegUnterwegs.Art, WegUnterwegs.Felder, WegUnterwegs.Stunden, WegUnterwegs.Chance, WegUnterwegs.Summe, WegUnterwegs.Nacht, WegUnterwegs.ZumZiel, Wegsuche.Schwer, Wegsuche.Gefahr, Erfolg.Jahr, Weltjahr.UngeklaerteRouten, Wetterphase.Von, Wetter.Zonen, Stufenrechnung.Gefahr, Tourwertung.Regeln, Bergangabe.Nebengipfel
