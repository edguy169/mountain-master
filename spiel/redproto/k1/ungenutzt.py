# Urteil zu jedem Aufruf im Kern, den keine Seite erreicht. Aufruf aus spiel/:
#   dotnet <ungenutzt.dll> $PWD > /tmp/ungenutzt.tsv; python3 -I redproto/k1/ungenutzt.py /tmp/ungenutzt.tsv
# F = Fund, V = Verdacht, A = geschieht auf anderem Weg, H = nur Zugriff oder Hilfe, N = nicht im Prototyp oder nicht mein Teil
import sys, re
U = {}
def u(art, grund, namen):
    for n in namen.split(): U[n] = (art, grund)

u('F', 'F01 Tablette nicht zu nehmen', 'Bergtour.NimmTablette Spielkern.NimmTablette')
u('F', 'F03 Warnungen vor dem Start nie gezeigt', 'NeuerKletterer.Hinweise')
u('F', 'F17 Füllstand der Flaschen nie gezeigt', 'Sauerstoff.Anzeige Sauerstoff.Reicht Sauerstoff.LeereWeg')
u('F', 'F18 Führung ohne Leiter gerechnet, nie benutzt', 'Gruppenplan.Traut')
u('F', 'F22 Fixseile ohne Leute nie abgerissen', 'Unterwegs.AmBerg')
u('F', 'F23 Alleingang anderer wird nicht abgelehnt', 'Seilschaften.DarfLos')
u('F', 'F24 Rekordbuch bekommt nie eine Tour', 'Tourwertung.Merke Rekordbuch.Merke Rekordbuch.MerkeGerade')
u('V', 'V3 die halbe Stunde je flach gelegtem Zelt kostet keine Zeit', 'Lagerregeln.FlachlegenStunden')
u('V', 'V4 weitere Teams sprechen nicht ab, wer zuerst geht (Code sagt: gleicher Tag)', 'Gemeinschaft.WerZuerst Leiterregeln.WerZuerst')

u('A', 'Lager reißt die Expedition selbst weg (Expeditionskarte.Zerstoert), Beben auch', 'Fixseile.Beschaedige Lagerbuch.Finde')
u('A', 'Seile werden beim Auftrag Seile prüfen und beim Graben von selbst ausgebessert', 'Fixseile.BessereAus Expeditionskarte.Seile IExpeditionsberg.Seile')
u('A', 'Überfällig und Suche laufen in ExpeditionSuche, nach zwei Meldungen oder einem Tag', 'Krisenregeln.Ueberfaellig')
u('A', 'Todesursache wird über die Anteile je Richtung gewürfelt (ExpeditionTag.cs:207)', 'Etappenblick.Zieh')
u('A', 'zweites Ziel läuft über SpielkernSpaehen.SucheKleineresZiel', 'Leiterregeln.ZweitesZiel')
u('A', 'Helfen läuft über Notfall, Szenenfolge und ExpeditionTag', 'Entscheidung.Hilft')
u('A', 'Auswege stellt ExpeditionMorgen.LagerWeg selbst zusammen', 'Wegsuche.Auswege')
u('A', 'Umweg und Umkehren laufen über die Knöpfe am Berg', 'Wegsuche.Unterwegs')
u('A', 'Suche hat eigene Rechnung (BergtourSuche, ExpeditionSuche)', 'Wegsuche.WoSuchen Wegsuche.SucheAb')
u('A', 'Vorwarnung läuft über Vorausschau.MerktStunden', 'Wetter.Umschwung')
u('A', 'Zeichnen per Klick läuft über Linienplaner.AusStrich', 'Linienplaner.Tippe')
u('A', 'Ansehen mit Fernglas und Erkunden sind eigene Knöpfe vor der Tour', 'Linienplaner.Erkunde Vorrat.Unbekannt')
u('A', 'Zufallsteam nimmt die Länderanteile auch (wieAndere)', 'Teams.Mitkletterer Spielkern.NeuerKletterer')
u('A', 'Trupps führt Expedition.FuehrtTrupp', 'Hochtraegerregeln.FuehrtTrupp')
u('A', 'Flaschen und Essen rechnet die Planung an anderer Stelle (Vorräte je Lager, Packen)', 'Lagerplaner.Flaschen Lagerplaner.Rationen Leiterregeln.Flaschen')
u('A', 'Essen und Abbauen rechnet die Expedition mit eigenen Lagern', 'Lagerbuch.LegeAb Lagerbuch.Iss Lagerbuch.BaueAb Vorraete.Lege Vorraete.Kg Lager.Erfaehrt')
u('A', 'Griff und Lawinenstufe werden innen direkt gerechnet', 'Bewegungsregeln.GriffHaelt Schneelage.Lawinenstufe')
u('A', 'Spuren entstehen über die andere Form von Tritt', 'Spuren.Tritt')
u('A', 'die Wahl am Knopf geht über Expedition direkt, gespeichert wird danach', 'Spielkern.Entscheide Spielkern.WeiterBisEtwasPassiert Expedition.Weiter Expedition.StehtAn')
u('A', 'übersprungene Szenen stehen im Rückblick des Tages (Ganze Tour)', 'Szenenfolge.SeitDerLetzten')
u('A', 'der Satz wird an anderer Stelle gebaut', 'Abenteuererzaehler.Satz Szenenfolge.Kopf Szenenfolge.Text')

u('N', 'Geld, gibt es im Prototyp nicht', 'Krisenregeln.GeldKnapp Vorhersage.Kosten Spielkern.FuerDieFamilien Umplanen.FaehrtHin Umplanen.BesseresAngebot')
u('N', 'Reisen und Anmarsch, im Prototyp nicht', 'Marschregeln.Basislager Marschregeln.Weg Marschregeln.Grob Marschregeln.Plane Spielkern.MarschBisEtwasPassiert Marsch.BisEtwasPassiert Leiterregeln.Rueckmarsch Heimwegregeln.Allein Heimwegregeln.Verletzt')
u('N', 'Umplanen zuhause gehört zur Karriere', 'Umplanen.Aenderungen Umplanen.Rueckschlag Umplanen.ErstErkunden Umplanen.WortGebrochen Umplanen.WortIstIhmEgal')
u('N', 'fremde Teams mit eigener Linie, im Prototyp wählt der Spieler deren Route', 'Linienplaner.KurzeRouten Linienplaner.KurzeFuerAndere Linienplaner.WandVon Linienplaner.DurchDieWand Spielkern.KurzeRoutenFuer Spielkern.LegeTeamAn Spielkern.LegeTeamAnDerWandAn')
u('N', 'Gruppen weit weg, nur in der großen Welt der Karriere', 'Verschollene.FernVorbei Verschollenregeln.FindetFern')
u('N', 'Weitererzählen zwischen Fremden und Lügen gehören zur Karriere; im Team erzählt ExpeditionSpaehen', 'Erzaehlregeln.Neu Erzaehlregeln.WarGelogen')

u('H', 'Laden der Daten und Texte', 'Bergtexte.Gebraucht Bergtexte.Lade Dateiserver.Dispose Datenbestand.Pflicht Datenform.Pruefe DatenLader.LadeGegend DatenLader.LadeGegenden DatenLader.LadeDaten LadeBericht.Hinweis Wandnetz.FeldAn Texte.Lade Texte.Aus Texte.Luecken Spielkern.Starte Dateizugriff.OeffneZumLesen Datenbestand.Fuege Massiv.I2 Bergtexte.MitOrt')
u('H', 'nur ein Nachschlagen oder Zählen, der Wert wird innen direkt gelesen', 'Abschnitt.Hat Bergereignisse.Gibt Seilpartner.Touren Seilpartner.Vergiss Gefahrenlage.Hoechstens Wechten.RaeumeAuf Bezeichnungen.Schluessel Lagertexte.Schluessel Kindheit.Koennen Kindheit.KoennenFreund Linienbuch.Vergiss Bergbild.Sperre Plankopf.Von Ortswendungen.Ist Tourgedaechtnis.Wie Gemeinschaft.SeilBesitzer Gemeinschaft.LaufeBis Grenzen.Von Tempo.Eintragen Tempo.Messen Berg.AusSchritten Gelaende.PlatzInRoute Tourverlauf.Oben Wegsuche.Lager Wegsuche.Gruppe Weltjahr.BekannteRouten Bisher.Dazu Zufall.Seed Zufall.Kopie Zufall.Choices Zufall.Shuffle Zufall.Ganze Zufall.GaussReihe Stellenrechnung.Platte Stellenrechnung.Gletscherbruch Spielkern.TrageEin Unterwegs.WennEineKommt')
u('H', 'Rechnung über Sicht auf Bilder oder Geschichte der Route, für Prüfungen und Karriere', 'Routensicht.Sieht Routensicht.Bild Routensicht.Sichtbarkeit Routensicht.Foto Routensicht.Beste Routensicht.VonRoute Steckend.SeilschaftenBis Steckend.Plaetze')
u('H', 'Wasser kommt als Ereignis im Abenteuer', 'Abenteuer.WasserBeiKm')
u('H', 'nirgends benutzt, ohne Regel dahinter', 'Spielkern.ZumGipfelNach EigeneKarte.SzeneLernt')
u('A', 'die Auswahl der Abenteuer prüft das Startjahr selbst', 'Spielkern.AbenteuerAb')

rows = [l.rstrip('\n').split('\t') for l in open(sys.argv[1], encoding='utf-8') if l.strip()]
aus, offen, zahl = [], [], {}
for r in rows:
    if len(r) < 4 or r[3] != 'Method' or r[2].startswith('Karriere'): continue
    n = r[1]
    if n not in U: offen.append(n); continue
    art, grund = U[n]; zahl[art] = zahl.get(art, 0) + 1
    aus.append((art, n, r[2], r[0], grund))
kopf = ['# Aufrufe im Kern, die keine Seite erreicht', '',
 'Gesucht mit `redproto/k1/ungenutzt` (liest alle Aufrufe ab den Seiten und der Brücke). PRUEF heißt, nur Prüfungen rufen es; TOT heißt, auch die nicht.',
 'Karriere ist nicht mein Teil und fehlt hier. Reine Datenfelder sind keine Aufrufe und stehen nur in der Rohliste.',
 'F Fund, V Verdacht, A geschieht auf anderem Weg (im Programm gelesen, nicht je nachgestellt), H nur Zugriff oder Hilfe, N nicht im Prototyp.', '',
 'Anzahl: ' + ', '.join(f'{k} {v}' for k, v in sorted(zahl.items())), '',
 '| Urteil | Aufruf | Stelle | Art | Grund |', '|---|---|---|---|---|']
for a, n, s, p, g in sorted(aus, key=lambda x: ('FVANH'.index(x[0]), x[1])): kopf.append(f'| {a} | {n} | {s} | {p} | {g} |')
open('redproto/k1/ungenutzt.md', 'w', encoding='utf-8').write('\n'.join(kopf) + '\n')
print(zahl, 'ohne Urteil:', sorted(set(offen)))
