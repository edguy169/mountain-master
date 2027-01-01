# Aufrufe im Kern, die keine Seite erreicht

Gesucht mit `redproto/k1/ungenutzt` (liest alle Aufrufe ab den Seiten und der Brücke). PRUEF heißt, nur Prüfungen rufen es; TOT heißt, auch die nicht.
Karriere ist nicht mein Teil und fehlt hier. Reine Datenfelder sind keine Aufrufe und stehen nur in der Rohliste.
F Fund, V Verdacht, A geschieht auf anderem Weg (im Programm gelesen, nicht je nachgestellt), H nur Zugriff oder Hilfe, N nicht im Prototyp.

Anzahl: A 42, F 12, H 68, N 30, V 3

| Urteil | Aufruf | Stelle | Art | Grund |
|---|---|---|---|---|
| F | Bergtour.NimmTablette | Entscheiden/BergtourHelfen.cs:44 | PRUEF | F01 Tablette nicht zu nehmen |
| F | Gruppenplan.Traut | Leiten/Gruppenplan.cs:66 | PRUEF | F18 Führung ohne Leiter gerechnet, nie benutzt |
| F | NeuerKletterer.Hinweise | Kletterer/NeuerKletterer.cs:191 | PRUEF | F03 Warnungen vor dem Start nie gezeigt |
| F | Rekordbuch.Merke | Wert/Rekordbuch.cs:224 | PRUEF | F24 Rekordbuch bekommt nie eine Tour |
| F | Rekordbuch.MerkeGerade | Wert/Rekordbuch.cs:248 | TOT | F24 Rekordbuch bekommt nie eine Tour |
| F | Sauerstoff.Anzeige | Koerper/Sauerstoff.cs:43 | PRUEF | F17 Füllstand der Flaschen nie gezeigt |
| F | Sauerstoff.LeereWeg | Koerper/Sauerstoff.cs:40 | TOT | F17 Füllstand der Flaschen nie gezeigt |
| F | Sauerstoff.Reicht | Koerper/Sauerstoff.cs:26 | PRUEF | F17 Füllstand der Flaschen nie gezeigt |
| F | Seilschaften.DarfLos | Bewegung/Seilschaften.cs:19 | PRUEF | F23 Alleingang anderer wird nicht abgelehnt |
| F | Spielkern.NimmTablette | Leiten/SpielkernLeiten.cs:253 | PRUEF | F01 Tablette nicht zu nehmen |
| F | Tourwertung.Merke | Wert/Tourwertung.cs:502 | PRUEF | F24 Rekordbuch bekommt nie eine Tour |
| F | Unterwegs.AmBerg | Bewegung/UnterwegsBerg.cs:26 | PRUEF | F22 Fixseile ohne Leute nie abgerissen |
| V | Gemeinschaft.WerZuerst | Teams/Teilen.cs:79 | PRUEF | V4 weitere Teams sprechen nicht ab, wer zuerst geht (Code sagt: gleicher Tag) |
| V | Lagerregeln.FlachlegenStunden | Lager/Lagerregeln.cs:197 | TOT | V3 die halbe Stunde je flach gelegtem Zelt kostet keine Zeit |
| V | Leiterregeln.WerZuerst | Leiten/Leiterregeln.cs:302 | PRUEF | V4 weitere Teams sprechen nicht ab, wer zuerst geht (Code sagt: gleicher Tag) |
| A | Abenteuererzaehler.Satz | Abenteuer/Abenteuererzaehler.cs:33 | PRUEF | der Satz wird an anderer Stelle gebaut |
| A | Bewegungsregeln.GriffHaelt | Bewegung/Bewegungsregeln.cs:239 | PRUEF | Griff und Lawinenstufe werden innen direkt gerechnet |
| A | Entscheidung.Hilft | Entscheiden/Entscheidung.cs:277 | PRUEF | Helfen läuft über Notfall, Szenenfolge und ExpeditionTag |
| A | Etappenblick.Zieh | Leiten/Expeditionsteile.cs:203 | PRUEF | Todesursache wird über die Anteile je Richtung gewürfelt (ExpeditionTag.cs:207) |
| A | Expedition.StehtAn | Leiten/ExpeditionLager.cs:283 | PRUEF | die Wahl am Knopf geht über Expedition direkt, gespeichert wird danach |
| A | Expedition.Weiter | Leiten/ExpeditionLager.cs:292 | PRUEF | die Wahl am Knopf geht über Expedition direkt, gespeichert wird danach |
| A | Expeditionskarte.Seile | Leiten/Expeditionskarte.cs:272 | PRUEF | Seile werden beim Auftrag Seile prüfen und beim Graben von selbst ausgebessert |
| A | Fixseile.Beschaedige | Bewegung/Fixseile.cs:125 | TOT | Lager reißt die Expedition selbst weg (Expeditionskarte.Zerstoert), Beben auch |
| A | Fixseile.BessereAus | Bewegung/Fixseile.cs:127 | PRUEF | Seile werden beim Auftrag Seile prüfen und beim Graben von selbst ausgebessert |
| A | Hochtraegerregeln.FuehrtTrupp | Kletterer/Hochtraeger.cs:68 | PRUEF | Trupps führt Expedition.FuehrtTrupp |
| A | IExpeditionsberg.Seile | Leiten/Expeditionsteile.cs:314 | PRUEF | Seile werden beim Auftrag Seile prüfen und beim Graben von selbst ausgebessert |
| A | Krisenregeln.Ueberfaellig | Leiten/Krisenregeln.cs:97 | TOT | Überfällig und Suche laufen in ExpeditionSuche, nach zwei Meldungen oder einem Tag |
| A | Lager.Erfaehrt | Lager/Lager.cs:47 | PRUEF | Essen und Abbauen rechnet die Expedition mit eigenen Lagern |
| A | Lagerbuch.BaueAb | Lager/Lager.cs:199 | PRUEF | Essen und Abbauen rechnet die Expedition mit eigenen Lagern |
| A | Lagerbuch.Finde | Lager/Lager.cs:102 | PRUEF | Lager reißt die Expedition selbst weg (Expeditionskarte.Zerstoert), Beben auch |
| A | Lagerbuch.Iss | Lager/Lager.cs:179 | PRUEF | Essen und Abbauen rechnet die Expedition mit eigenen Lagern |
| A | Lagerbuch.LegeAb | Lager/Lager.cs:167 | PRUEF | Essen und Abbauen rechnet die Expedition mit eigenen Lagern |
| A | Lagerplaner.Flaschen | Lager/Lagerplaner.cs:212 | PRUEF | Flaschen und Essen rechnet die Planung an anderer Stelle (Vorräte je Lager, Packen) |
| A | Lagerplaner.Rationen | Lager/Lagerplaner.cs:217 | PRUEF | Flaschen und Essen rechnet die Planung an anderer Stelle (Vorräte je Lager, Packen) |
| A | Leiterregeln.Flaschen | Leiten/Leiterregeln.cs:218 | PRUEF | Flaschen und Essen rechnet die Planung an anderer Stelle (Vorräte je Lager, Packen) |
| A | Leiterregeln.ZweitesZiel | Leiten/Leiterregeln.cs:314 | PRUEF | zweites Ziel läuft über SpielkernSpaehen.SucheKleineresZiel |
| A | Linienplaner.Erkunde | Linien/Linienplaner.cs:539 | PRUEF | Ansehen mit Fernglas und Erkunden sind eigene Knöpfe vor der Tour |
| A | Linienplaner.Tippe | Linien/Linienplaner.cs:99 | PRUEF | Zeichnen per Klick läuft über Linienplaner.AusStrich |
| A | Schneelage.Lawinenstufe | Welt/Schnee.cs:465 | PRUEF | Griff und Lawinenstufe werden innen direkt gerechnet |
| A | Spielkern.AbenteuerAb | Abenteuer/SpielkernAbenteuer.cs:52 | PRUEF | die Auswahl der Abenteuer prüft das Startjahr selbst |
| A | Spielkern.Entscheide | Leiten/SpielkernExpedition.cs:111 | PRUEF | die Wahl am Knopf geht über Expedition direkt, gespeichert wird danach |
| A | Spielkern.Entscheide | Leiten/SpielkernExpedition.cs:112 | PRUEF | die Wahl am Knopf geht über Expedition direkt, gespeichert wird danach |
| A | Spielkern.NeuerKletterer | Kletterer/SpielkernKletterer.cs:35 | PRUEF | Zufallsteam nimmt die Länderanteile auch (wieAndere) |
| A | Spielkern.WeiterBisEtwasPassiert | Leiten/SpielkernExpedition.cs:106 | PRUEF | die Wahl am Knopf geht über Expedition direkt, gespeichert wird danach |
| A | Spuren.Tritt | Welt/Spuren.cs:39 | PRUEF | Spuren entstehen über die andere Form von Tritt |
| A | Szenenfolge.Kopf | Szenen/Tourende.cs:13 | PRUEF | der Satz wird an anderer Stelle gebaut |
| A | Szenenfolge.SeitDerLetzten | Szenen/Tourende.cs:89 | TOT | übersprungene Szenen stehen im Rückblick des Tages (Ganze Tour) |
| A | Szenenfolge.Text | Szenen/Tourende.cs:18 | PRUEF | der Satz wird an anderer Stelle gebaut |
| A | Teams.Mitkletterer | Kletterer/Vorlagen.cs:45 | PRUEF | Zufallsteam nimmt die Länderanteile auch (wieAndere) |
| A | Vorraete.Kg | Lager/Vorraete.cs:23 | PRUEF | Essen und Abbauen rechnet die Expedition mit eigenen Lagern |
| A | Vorraete.Lege | Lager/Vorraete.cs:41 | PRUEF | Essen und Abbauen rechnet die Expedition mit eigenen Lagern |
| A | Vorrat.Unbekannt | Welt/Routensicht.cs:212 | PRUEF | Ansehen mit Fernglas und Erkunden sind eigene Knöpfe vor der Tour |
| A | Wegsuche.Auswege | Welt/Wegsuche.cs:275 | PRUEF | Auswege stellt ExpeditionMorgen.LagerWeg selbst zusammen |
| A | Wegsuche.SucheAb | Welt/Wegsuche.cs:386 | PRUEF | Suche hat eigene Rechnung (BergtourSuche, ExpeditionSuche) |
| A | Wegsuche.Unterwegs | Welt/Wegsuche.cs:315 | PRUEF | Umweg und Umkehren laufen über die Knöpfe am Berg |
| A | Wegsuche.WoSuchen | Welt/Wegsuche.cs:342 | PRUEF | Suche hat eigene Rechnung (BergtourSuche, ExpeditionSuche) |
| A | Wetter.Umschwung | Welt/Wetter.cs:226 | PRUEF | Vorwarnung läuft über Vorausschau.MerktStunden |
| N | Erzaehlregeln.Neu | Leiten/Erzaehlen.cs:38 | PRUEF | Weitererzählen zwischen Fremden und Lügen gehören zur Karriere; im Team erzählt ExpeditionSpaehen |
| N | Erzaehlregeln.WarGelogen | Leiten/Erzaehlen.cs:52 | PRUEF | Weitererzählen zwischen Fremden und Lügen gehören zur Karriere; im Team erzählt ExpeditionSpaehen |
| N | Heimwegregeln.Allein | Notfall/Heimweg.cs:49 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Heimwegregeln.Verletzt | Notfall/Heimweg.cs:83 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Krisenregeln.GeldKnapp | Leiten/Krisenregeln.cs:88 | PRUEF | Geld, gibt es im Prototyp nicht |
| N | Leiterregeln.Rueckmarsch | Leiten/Leiterregeln.cs:343 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Linienplaner.DurchDieWand | Linien/Linienplaner.cs:258 | PRUEF | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Linienplaner.KurzeFuerAndere | Linien/Linienplaner.cs:163 | TOT | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Linienplaner.KurzeRouten | Linien/Linienplaner.cs:160 | PRUEF | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Linienplaner.WandVon | Linien/Linienplaner.cs:218 | PRUEF | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Marsch.BisEtwasPassiert | Leiten/Marsch.cs:251 | TOT | Reisen und Anmarsch, im Prototyp nicht |
| N | Marschregeln.Basislager | Leiten/Marschregeln.cs:39 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Marschregeln.Grob | Leiten/Marschregeln.cs:76 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Marschregeln.Plane | Leiten/Marschregeln.cs:88 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Marschregeln.Weg | Leiten/Marschregeln.cs:43 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Spielkern.FuerDieFamilien | Leiten/SpielkernExpedition.cs:48 | PRUEF | Geld, gibt es im Prototyp nicht |
| N | Spielkern.KurzeRoutenFuer | Linien/SpielkernLinien.cs:46 | PRUEF | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Spielkern.LegeTeamAn | Teams/SpielkernTeams.cs:173 | PRUEF | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Spielkern.LegeTeamAnDerWandAn | Teams/SpielkernTeams.cs:183 | PRUEF | fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route |
| N | Spielkern.MarschBisEtwasPassiert | Leiten/SpielkernExpedition.cs:91 | PRUEF | Reisen und Anmarsch, im Prototyp nicht |
| N | Umplanen.Aenderungen | Leiten/Umplanen.cs:45 | PRUEF | Umplanen zuhause gehört zur Karriere |
| N | Umplanen.BesseresAngebot | Leiten/Umplanen.cs:108 | PRUEF | Geld, gibt es im Prototyp nicht |
| N | Umplanen.ErstErkunden | Leiten/Umplanen.cs:100 | PRUEF | Umplanen zuhause gehört zur Karriere |
| N | Umplanen.FaehrtHin | Leiten/Umplanen.cs:91 | PRUEF | Geld, gibt es im Prototyp nicht |
| N | Umplanen.Rueckschlag | Leiten/Umplanen.cs:87 | PRUEF | Umplanen zuhause gehört zur Karriere |
| N | Umplanen.WortGebrochen | Leiten/Umplanen.cs:117 | PRUEF | Umplanen zuhause gehört zur Karriere |
| N | Umplanen.WortIstIhmEgal | Leiten/Umplanen.cs:118 | TOT | Umplanen zuhause gehört zur Karriere |
| N | Verschollene.FernVorbei | Notfall/Verschollene.cs:113 | PRUEF | Gruppen weit weg, nur in der großen Welt der Karriere |
| N | Verschollenregeln.FindetFern | Notfall/Verschollene.cs:32 | PRUEF | Gruppen weit weg, nur in der großen Welt der Karriere |
| N | Vorhersage.Kosten | Welt/Vorhersage.cs:120 | PRUEF | Geld, gibt es im Prototyp nicht |
| H | Abenteuer.WasserBeiKm | Abenteuer/Abenteuer.cs:196 | TOT | Wasser kommt als Ereignis im Abenteuer |
| H | Abschnitt.Hat | Abenteuer/Abenteuerkarte.cs:17 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Berg.AusSchritten | Welt/Berg.cs:43 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Bergbild.Sperre | Linien/Bergbild.cs:203 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Bergereignisse.Gibt | Entscheiden/Bergereignis.cs:471 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Bergtexte.Gebraucht | Bergtexte.cs:139 | PRUEF | Laden der Daten und Texte |
| H | Bergtexte.Lade | Bergtexte.cs:182 | PRUEF | Laden der Daten und Texte |
| H | Bergtexte.MitOrt | Bergtexte.cs:137 | TOT | Laden der Daten und Texte |
| H | Bezeichnungen.Schluessel | Kletterer/Bezeichnungen.cs:123 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Bisher.Dazu | Wert/Rekordbuch.cs:24 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Dateiserver.Dispose | Daten/Dateiserver.cs:30 | PRUEF | Laden der Daten und Texte |
| H | Dateizugriff.OeffneZumLesen | Daten/Dateizugriff.cs:25 | TOT | Laden der Daten und Texte |
| H | DatenLader.LadeDaten | Daten/DatenLader.cs:56 | PRUEF | Laden der Daten und Texte |
| H | DatenLader.LadeGegend | Daten/DatenLader.cs:10 | PRUEF | Laden der Daten und Texte |
| H | DatenLader.LadeGegenden | Daten/DatenLader.cs:25 | PRUEF | Laden der Daten und Texte |
| H | Datenbestand.Fuege | Daten/Datenbestand.cs:23 | TOT | Laden der Daten und Texte |
| H | Datenbestand.Pflicht | Daten/Datenbestand.cs:32 | PRUEF | Laden der Daten und Texte |
| H | Datenform.Pruefe | Daten/Datenform.cs:13 | PRUEF | Laden der Daten und Texte |
| H | EigeneKarte.SzeneLernt | Welt/EigeneKarte.cs:94 | TOT | nirgends benutzt, ohne Regel dahinter |
| H | Gefahrenlage.Hoechstens | Gefahren/Gefahrenlage.cs:267 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Gelaende.PlatzInRoute | Welt/Gelaende.cs:255 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Gemeinschaft.LaufeBis | Teams/Gemeinschaft.cs:101 | TOT | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Gemeinschaft.SeilBesitzer | Teams/Teilen.cs:16 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Grenzen.Von | Tempo.cs:15 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | LadeBericht.Hinweis | Daten/LadeBericht.cs:26 | PRUEF | Laden der Daten und Texte |
| H | Lagertexte.Schluessel | Lager/Lagerplaner.cs:281 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Lagertexte.Schluessel | Lager/Lagerplaner.cs:282 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Lagertexte.Schluessel | Lager/Lagerplaner.cs:283 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Lagertexte.Schluessel | Lager/Lagerplaner.cs:284 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Linienbuch.Vergiss | Linien/Linienbuch.cs:30 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Massiv.I2 | Daten/Massiv.cs:70 | TOT | Laden der Daten und Texte |
| H | Ortswendungen.Ist | Szenen/Ortswendungen.cs:22 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Plankopf.Von | Linien/Bergbild.cs:16 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Routensicht.Beste | Welt/Routensicht.cs:130 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Routensicht.Bild | Welt/Routensicht.cs:117 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Routensicht.Foto | Welt/Routensicht.cs:123 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Routensicht.Sichtbarkeit | Welt/Routensicht.cs:120 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Routensicht.Sieht | Welt/Routensicht.cs:91 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Routensicht.VonRoute | Welt/Routensicht.cs:167 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Seilpartner.Touren | Entscheiden/Seilpartner.cs:18 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Seilpartner.Vergiss | Entscheiden/Seilpartner.cs:30 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Spielkern.Starte | Spielkern.cs:50 | PRUEF | Laden der Daten und Texte |
| H | Spielkern.TrageEin | Koerper/SpielkernKoerper.cs:53 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Spielkern.ZumGipfelNach | Wert/SpielkernGipfel.cs:19 | TOT | nirgends benutzt, ohne Regel dahinter |
| H | Steckend.Plaetze | Bewegung/Steckend.cs:153 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Steckend.SeilschaftenBis | Bewegung/Steckend.cs:147 | PRUEF | Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere |
| H | Stellenrechnung.Gletscherbruch | Bewegung/Stellenrechnung.cs:45 | TOT | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Stellenrechnung.Platte | Bewegung/Stellenrechnung.cs:43 | TOT | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Tempo.Eintragen | Tempo.cs:53 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Tempo.Messen | Tempo.cs:42 | TOT | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Tempo.Messen | Tempo.cs:51 | TOT | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Texte.Aus | Texte.cs:88 | PRUEF | Laden der Daten und Texte |
| H | Texte.Lade | Texte.cs:57 | PRUEF | Laden der Daten und Texte |
| H | Texte.Luecken | Texte.cs:249 | PRUEF | Laden der Daten und Texte |
| H | Tourgedaechtnis.Wie | Szenen/Tourgedaechtnis.cs:47 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Tourverlauf.Oben | Leiten/Tourverlauf.cs:155 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Unterwegs.WennEineKommt | Bewegung/Aufstellung.cs:137 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Wandnetz.FeldAn | Daten/MassivTeile.cs:142 | PRUEF | Laden der Daten und Texte |
| H | Wechten.RaeumeAuf | Gefahren/Wechten.cs:99 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Wegsuche.Gruppe | Welt/Wegsuche.cs:338 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Wegsuche.Lager | Welt/Wegsuche.cs:266 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Weltjahr.BekannteRouten | Welt/Weltjahr.cs:118 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Zufall.Choices | Zufall.cs:309 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Zufall.Ganze | Zufall.cs:412 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Zufall.GaussReihe | Zufall.cs:405 | TOT | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Zufall.Kopie | Zufall.cs:126 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Zufall.Seed | Zufall.cs:44 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
| H | Zufall.Shuffle | Zufall.cs:349 | PRUEF | nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen |
