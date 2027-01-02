"""Baut zeilen.tsv: eine Zeile je Regel K001 bis K530 mit den zwei Antworten.
Aufruf aus spiel/: python3 -I redproto/k1/zeilen.py
Die erste Antwort (rechnet) kommt aus RED_K_LISTE, ausser wo hier SELBST nachgesehen steht.
Die zweite Antwort (Wahl und erfaehrt) steht unten je Gruppe. "einzeln" heisst die Stelle selbst nachgesehen,
"Gruppe" heisst der Weg zum Spieler (Seite oder Satz) ist fuer die ganze Gruppe einmal geprueft."""
import re, csv

# (von, bis, wie geprueft, Wahl und was beim Spieler ankommt)
E, G, N, P, K = "einzeln", "Gruppe", "nicht geprueft", "Probe", "nicht im Prototyp"
S = []
def s(a, b, wie, text): S.append((a, b, wie, text))
s(1,1,G,"Keine Wahl. Nirgends Erfolgsprozente, laut Liste alle Texte durchsucht")
s(2,2,E,"Wahl ueber Speicherknoepfe, bei Tod eine eigene Zeile (Seiten/Drueber)")
s(3,6,E,"Beim Anlegen sichtbar, Punkte selbst verteilbar (SpielwerteNeu)")
s(7,8,E,"Eigenschaften waehlbar, Grenzen gelten (SpielwerteNeu)")
s(9,18,G,"Keine Wahl nach dem Anlegen. Namen der Eigenschaften im Profil, Wirkung zeigt sich nur im Verlauf")
s(19,19,E,"Vorlieben beim Anlegen waehlbar (SpielwerteNeu)")
s(20,27,G,"Zufall beim Wuerfeln, der Spieler darf alles selbst waehlen")
s(28,30,G,"Erzeugung der Leute, keine Wahl")
s(31,31,E,"Sherpa und Talent selbst waehlbar")
s(32,38,G,"Erzeugung der Leute, keine Wahl (38 ist eine Vergleichsprobe)")
s(39,39,G,"Zustaende kommen als Saetze (verletzt, krank, erfroren usw.)")
s(40,40,E,"Behandeln fragt nach (Notfallfrage). Dass sich der Betroffene taeuschen kann, ist nirgends gebaut")
s(41,50,G,"Keine Wahl. Verletzung wird mit Namen gemeldet")
s(51,59,G,"Keine Wahl. Krankheit, Durst, Hitze, Schneeblindheit kommen als Satz (berg.krank, berg.durst usw.)")
s(60,61,E,"Fund F01, Tabletten und Aufputschmittel sind nicht waehlbar")
s(62,63,G,"Keine Wahl. 63 nur Karriere")
s(64,66,E,"Alter, Land, Ort, Punkte waehlbar (SpielwerteNeu)")
s(67,67,E,"Fund F03, der Satz zum Staatskader wird nie gezeigt")
s(68,71,G,"Erzeugung und Ortswahl beim Anlegen")
s(72,73,K,"Hausberge und Kunden nur in der Karriere")
s(74,74,E,"Abstieg als eigene Zeile waehlbar")
s(75,75,E,"Fund F10, Tempo nicht waehlbar. Organisation, Stil, Seil, Frei sind waehlbar")
s(76,77,E,"Alleingang ohne Seil waehlbar. Schnell nur wenn die Zeit knapp ist oder beim Lauf auf Zeit (F10)")
s(78,78,E,"Alle sechs Arten auf der Zielseite waehlbar")
s(79,87,E,"Schalter Frei waehlbar, am Berg wird gefragt ob Haken (Was.Haken)")
s(88,88,E,"Rollen auf eigener Seite vergebbar, Wirkung siehe F12")
s(89,89,G,"Keine Wahl. Eigene Karte je Gruppe")
s(90,90,E,"Gruppe plant, Einwaende auf eigener Seite (SpielwerteGruppe)")
s(91,91,E,"Fund F16, Uhrzeit und Umkehrzeit nicht stellbar. Reserve, Runden, Lager sind stellbar (Expedition, S4e)")
s(92,92,G,"Gruppe ohne Chef plant ueber Gruppenplan, Einwaende sichtbar")
s(93,93,E,"Worum es geht (Gipfel, Route, beides, egal) waehlbar")
s(94,95,G,"Keine Wahl, Irrtum des Leiters. 95 ist eine Probe")
s(96,108,G,"Lager und Seile laufen in der Expedition (S4e). Meldungen lager_steht, fixseil. 108 nur Karriere")
s(109,112,G,"Keine Wahl. Sturz und gehaltener Sturz als Satz")
s(113,113,E,"Nach dem Riss: Satz zum gerissenen Seil, Seil wird kuerzer")
s(114,116,G,"Lagerplaetze waehlbar auf der Karte vor dem Start (Expedition, S4e)")
s(117,118,G,"Aufgaben am Morgen waehlbar (Expedition)")
s(119,119,E,"Alleingang wird gefragt (niemand vor, Nacht)")
s(120,122,G,"Morgenseite der Expedition, vorspulen waehlbar (S4e)")
s(123,124,G,"Ruhetag und Flicken als Aufgabe waehlbar, Satz dazu")
s(125,125,E,"Mut machen waehlbar, Satz dazu")
s(126,127,E,"Zahl der Runden waehlbar (Planseite, S4e). 127 ist eine Probe")
s(128,128,G,"Training, Krankheit, Verschweigen kommen als Satz (berg.verschweigt)")
s(129,130,E,"Reserve, Funk, Flaschenplan waehlbar")
s(131,132,G,"Funk waehlbar. Aufbruch und Umkehrzeit nicht (F16)")
s(133,134,G,"Gipfelteam stellt das Spiel zusammen, Satz gipfelteam oder nicht_im_gipfelteam (S4e)")
s(135,135,E,"Umkehrzeit setzt das Spiel (F16). Gebrochene Umkehrzeit wird gemeldet")
s(136,137,G,"Rettung und Durchhalten, Notfallfrage und Saetze")
s(138,138,G,"Auf eigene Faust kommt als Satz, eigene Figur wird gefragt (Mitmachen)")
s(139,139,G,"Andere Gruppen, Frage beim Teilen und Zusammengehen")
s(140,141,E,"Heimgehen als Knopf mit Rueckfrage")
s(142,143,G,"Erkunden und Route wechseln auf der Planseite, Arzt ohne Wahl (S4e)")
s(144,148,G,"Hochtraeger beim Zusammenstellen waehlbar (S4e)")
s(149,151,G,"Keine Wahl, Gipfelliste und Rekordbuch")
s(152,154,E,"Abstieg und Linie selbst waehlbar und zeichenbar")
s(155,161,G,"Keine Wahl. Wissen zeigt sich auf der Karte (bekannt oder grau)")
s(162,162,G,"Keine Wahl, Vorschlag haengt am Charakter")
s(163,167,G,"Keine Wahl. Im Prototyp keine Bilder zu kaufen, Wissen auf der Karte")
s(168,168,E,"Kein Fernglas zum Einpacken, bekannt (Frage in FIX-12)")
s(169,175,G,"Keine Wahl. Schaetzungen auf der Karte. 174 nur Karriere")
s(176,180,G,"Keine Wahl. Erzaehltes als Satz, eigene Karte")
s(181,182,G,"Szenen und Warnungen als Satz, volle Stunden")
s(183,183,E,"Drei Spielweisen umschaltbar")
s(184,184,G,"Saetze aus der Lage. Zehn Ereignisse ohne Satz (F02)")
s(185,186,G,"Verfassung wirkt, keine Wahl")
s(187,187,G,"Uneinigkeit wird gefragt (Lage Uneinig)")
s(188,188,G,"Verirren als Satz")
s(189,194,G,"Hunger, Abnutzung, Griffbruch, Blitz als Satz. Kein Tempo waehlbar (F10)")
s(195,195,E,"Zustand der Route wirkt, wird aber nicht als Blatt gezeigt (nur Welt mit Fortbestand)")
s(196,209,G,"Reine Zeitrechnung, Spieler sieht die Zeiten. 198 Eichprobe")
s(210,214,G,"Verletzt unterwegs: langsamer, Satz und Frage")
s(215,219,E,"Versorgen wird gefragt, Satz versorgt")
s(220,220,P,"Probelauf, kein Spielerteil (S7.1)")
s(221,222,E,"Tempo nicht waehlbar (F10)")
s(223,227,G,"Wetter als Saetze und Vorhersage")
s(228,231,E,"Seil ja oder nein waehlbar, Wechsel am Berg gefragt")
s(232,243,G,"Keine Wahl ausser Haken ja oder nein. Sturz und Haken als Satz")
s(244,245,E,"Abseilen gemeldet. Klemmt das Seil, entscheidet das Spiel (F14)")
s(246,256,G,"Keine Wahl. Gescheitert, Sturz, Griff bricht als Satz. Keine Prozente")
s(257,257,E,"Einueben im Prototyp nur durch Wiederholen, keine Wahl")
s(258,259,P,"Probelauf, kein Spielerteil")
s(260,260,G,"Griff bricht als Satz")
s(261,283,G,"Abzuege ohne Wahl, Spieler merkt Zeit, Kraft und Saetze (nass, vereist, weich)")
s(284,284,P,"Probelauf")
s(285,285,G,"Keine Wahl")
s(286,286,P,"Probelauf")
s(287,292,G,"Nacht, Kraft, Verfassung ohne Wahl")
s(293,293,E,"Schneehoehle graebt das Spiel selbst (F15)")
s(294,297,G,"Keine Wahl, Satz dazu")
s(298,298,P,"Probelauf")
s(299,309,G,"Energie ohne Wahl. Rast als Wahl am Berg (Pause, Warten)")
s(310,311,P,"Probelauf")
s(312,317,G,"Seilschaft laeuft selbst. Ziehen als Satz")
s(318,318,P,"Probelauf")
s(319,319,G,"Wetter kommt als Satz vorher")
s(320,320,E,"Kartenwerte, laut Nachtrag 24.12. berichtigt")
s(321,322,P,"Probelauf")
s(323,329,E,"Haken ja oder nein waehlbar, braucht Seil, Leiter, Hammer")
s(330,330,E,"Schalter Frei waehlbar")
s(331,331,P,"Probelauf")
s(332,334,G,"Rast und Auszehrung ohne Wahl")
s(335,335,E,"An Ruhetagen der Expedition fehlt es noch, steht fuer S4e")
s(336,336,P,"Probelauf")
s(337,341,G,"Erfrierungen als Satz")
s(342,342,P,"Probelauf")
s(343,345,G,"Unterkuehlt als Satz")
s(346,356,G,"Anpassung und Hoehenkrankheit als Satz, Runden waehlbar")
s(357,358,P,"Probelauf")
s(359,359,G,"Irrtum beim Rueckweg, keine Wahl")
s(360,361,G,"Verfassung und Trauer als Satz")
s(362,362,E,"Schock und Panik als Satz, behoben mit FIX-5a")
s(363,365,G,"Grundsaetze, keine Wahl")
s(366,372,G,"Lawine: Anzeichen als Satz (lawinenhang_voraus), Umweg waehlbar, keine Stufe sichtbar")
s(373,373,E,"Triebschnee wirkt, kein Spielerteil")
s(374,379,E,"Eisschlag, Steinschlag, Spalten: Zahlen aus dem Kartenbau, Satz voraus")
s(380,385,G,"Spalten: Satz voraus, Umweg waehlbar. Sehen ohne Wahl")
s(386,387,P,"Probelauf, 386 K2 nicht im Prototyp")
s(388,391,G,"Lawine: Notfallfrage (graben, erst schauen, rufen, in Sicherheit)")
s(392,396,E,"Spalte: Notfallfrage (herausziehen, rufen, in Sicherheit). Wie man herauskommt, laeuft selbst")
s(397,397,P,"Probelauf")
s(398,402,G,"Wechte: Satz voraus, Bruch als Satz")
s(403,403,E,"Satz 'keine Wechte gesehen' nicht gefunden")
s(404,405,G,"Keine Wahl. 405 Probe")
s(406,406,E,"Fund F17, Fuellstand wird nie gezeigt")
s(407,421,G,"Ausruestung je Teil, Rucksaecke umpackbar. Kaputt und alt als Satz. Markt nur Karriere")
s(422,425,E,"Packliste sichtbar, umpacken und unten lassen waehlbar")
s(426,426,K,"Einkauf nur Karriere")
s(427,431,G,"Gewicht beim Rucksack sichtbar, umpacken waehlbar")
s(432,432,E,"Funk waehlbar")
s(433,435,G,"Rettung: Notfallfrage und Saetze (hilfe_gerufen, rettung_da)")
s(436,436,K,"Feste Figuren nur Karriere")
s(437,441,G,"Erzeugung der Leute, keine Wahl")
s(442,442,E,"Punkte selbst verteilen")
s(443,449,G,"Erzeugung und Rechnung, keine Wahl")
s(450,450,K,"Zeitziel fuer die Karriere")
s(451,452,G,"Etappen ohne Wahl. Schwere Tage mit Streit oder Zusammenwachsen noch offen (S4d)")
s(453,454,G,"Andere Gruppen und Frauenanteil, keine Wahl")
s(455,455,K,"Nur Karriere")
s(456,457,G,"Vertrauen wirkt, keine Wahl, keine Zahl sichtbar")
s(458,458,E,"Fund F13, fremdes Koennen genau sichtbar")
s(459,459,K,"Nur Karriere")
s(460,460,G,"Keine Wahl")
s(461,461,E,"Wie gross ein Ziel ist, rechnet nur die Karriere. Auf der Tour waehlt man 'worum es geht'")
s(462,463,G,"Keine Wahl, Zeit je nach Seilschaft")
s(464,464,G,"Keine Wahl. Winter ergibt sich aus dem Datum")
s(465,466,K,"Nur Karriere")
s(467,467,E,"Zweiter Versuch laeuft ueber die Expedition (P177, S4e)")
s(468,473,G,"Entscheiden: eigene Figur wird gefragt, keine Punkte sichtbar")
s(474,476,G,"Seilschaften teilt das Spiel auf, der Spieler kann das Team waehlen")
s(477,478,E,"Teilen und Zusammengehen wird gefragt, wenn die eigene Figur fuehrt")
s(479,480,G,"Konkurrenten und anderes Ziel als Satz, Route wechseln waehlbar")
s(481,482,E,"Helfen und Suchen werden gefragt")
s(483,483,G,"Verirren als Satz")
s(484,485,E,"Halbe Rationen gemeldet, Flaschenplan waehlbar")
s(486,486,G,"Geraet kaputt als Satz")
s(487,487,G,"Keine Punkte sichtbar, alle Wahlen erlaubt")
s(488,488,P,"Probe zum Entscheiden")
s(489,489,K,"Nur Karriere")
s(490,490,G,"Fertige Seile und Spur als Satz")
s(491,491,E,"Keine erfundenen Routennamen und kein Schalter, Routen tragen echte Namen (bekannt aus der Liste)")
s(492,492,E,"Fund F11, Erstbegeher und Jahr nicht gezeigt")
s(493,493,G,"Vermisste: Suche als Satz")
s(494,505,G,"Ruhm und Rekorde, keine Wahl. Auf der Tour im Bericht")
s(506,506,K,"Sammelziele nur Karriere")
s(507,511,G,"Keine Wahl")
s(512,519,G,"Funk und Vorhersage: Funk und Wetterbericht waehlbar, Vorhersage als Satz")
s(520,520,E,"Block im Kopf gebaut (FIX-5b, Glaube)")
s(521,523,G,"Keine Wahl, Karte")
s(524,531,E,"Lagerplatz auf der Karte waehlbar (Expedition), Biwak und Warten am Berg waehlbar. Art des Schlafplatzes waehlt das Spiel")

def finde(n):
    for a,b,wie,t in S:
        if a <= n <= b: return wie,t
    return N,""
FUND = {40:"F31",60:"F01",61:"F01",67:"F03",75:"F10",222:"F10",221:"F10",77:"F10",245:"F14",293:"F15",91:"F16",135:"F16",131:"F16",406:"F17",458:"F13",472:"F12",88:"F12",492:"F11",170:"F02",184:"F02"}
FUND.pop(170)
FUND.update({92:"F18",403:"F19"})
BEKANNT = {168:"Frage in BERICHT_FIX12",491:"Liste: vergessen",335:"steht fuer S4e"}
# selbst nachgerechnet oder Werte verglichen
SELBST_NEU = {62:"koerper.json, Hoechstwerte und Erholung je Alter",63:None,69:"Wuerfeln nach Anteil, Aufnahme je Jahr (NeuerKletterer)",71:"daten/orte.json",92:"Gruppenplan.cs, Ergebnis ohne Leser",113:"UnterwegsWurf.cs",150:"nebengipfel.py 30/100 m",325:"Unterwegs.cs, Leiter und Haken noetig",360:"verwiesen auf K862-865, laut Liste behoben",373:"Welt/Schnee.cs, Wind verfrachtet",398:"bau.py Gratfelder aus dem Raster",403:"kein Satz in texte/",407:"Geraetezustand je Teil",421:"Geher.cs bestes Modell",427:"keine Schuhe oder Kleidung in der Packliste",467:"verwiesen auf K753, laut Liste stimmt",469:"verwiesen auf K932-934, laut Liste behoben",508:"verwiesen auf K911/914, laut Liste behoben",524:"Unterkunftsarten (Vorausschau.cs)"}
SELBST = {14:"Daten durchfall 0,75/1,3",51:"koerper.json",52:"koerper.json",59:"koerper.json",60:"koerper.json",61:"koerper.json",144:"hochtraeger.json",151:"erstbesteigungen.json",280:"koerper.json",
 320:"routen.json Eiger 6, Mittellegi 2",374:"gefahren.py, 100 ha alle 2,8 statt 2 Tage",377:"bau.py STEIN_FEST",379:"spalten.py GRENZE",399:"gefahren.json",400:"gefahren.json",401:"gefahren.json",
 362:"FIX-5a",520:"kern/Leiten/Glaube.cs",472:"Bergtour.Rolle nie gesetzt",458:"Profil zeigt genau",406:"Sauerstoff.Anzeige ohne Aufrufer",491:"Routennamen",
 2:"Speichern",7:"Grenzen beim Anlegen",8:"Grenzen beim Anlegen",64:"SpielwerteNeu",65:"SpielwerteNeu",66:"SpielwerteNeu",79:"Was.Haken",152:"Abstiegszeile",183:"Umschalter",245:"SeilKlemmt",293:"GrabenHoehle",392:"AusDerSpalte",395:"AusDerSpalte",396:"AusDerSpalte"}

SELBST.update({k:v for k,v in SELBST_NEU.items() if v})
SELBST.update({40:"BergtourGehen.cs, Satz nach wahrer Schwere",113:"UnterwegsWurf.cs:301, nur gelesen"})
for k in (63,108,160,174,461): SELBST.pop(k,None)
PROBE_NEU={95,121,127,196,198}
KARRIERE_NEU={63,108,160,174,461,386}
liste = {}
for l in open("RED_K_LISTE.md", encoding="utf-8"):
    m = re.match(r"\| K(\d+) \|", l)
    if m and int(m.group(1)) <= 530:
        c = [x.strip() for x in l.split("|")[1:-1]]
        liste[int(m.group(1))] = c
zahl = {}
EINZELN = {}
for l in open("redproto/k1/einzeln.tsv", encoding="utf-8"):
    c = l.rstrip("\n").split("\t")
    if len(c) >= 3: EINZELN[int(c[0])] = (c[1], c[2], c[3] if len(c) > 3 else "")
with open("redproto/k1/zeilen.tsv", "w", newline="", encoding="utf-8") as o:
    w = csv.writer(o, delimiter="\t", lineterminator="\n")
    GRUND={95:"gleiche Probe steht als K685 bei 5H",121:"gleiche Probe steht als K701 bei 5H",127:"wie viele krank werden und sterben, laut Auftrag kein Fund",
      488:"gleiche Probe steht als K981 bei 5H",196:"haengt an einer Firnflanke, die das Konzept nicht nennt",258:"wie viele sterben, laut Auftrag kein Fund",259:"wie viele sterben, laut Auftrag kein Fund",
      387:"wie viele sterben, laut Auftrag kein Fund",397:None}
    w.writerow(["Nr","P","Regel","Rechnet das Spiel sie","Wahl und was ankommt","Wie geprueft","Ergebnis"])
    for n in range(1, 531):
        c = liste[n]; stand = c[4]; wie, text = finde(n)
        if n in PROBE_NEU: wie, text = P, "Probelauf, kein Spielerteil"
        if n in KARRIERE_NEU: wie, text = K, "nur Karriere"
        if n in (69,71): wie, text = E, "Land, Ort und Wuerfeln beim Anlegen"
        if n == 92: wie, text = E, "Fund F18, Anfuehrer und Aufgaben erfaehrt man nicht"
        if n == 403: wie, text = E, "Fund F19, der Satz fehlt"
        if n == 113: wie, text = E, "Satz zum Seilriss; das kaputte Fixseil wird nach einem Sturz entfernt"
        ez = EINZELN.get(n)
        if ez: wie, text = E, ez[1]
        if ez: rechnet = "selbst nachgesehen: " + ez[0]; zahl["selbst"] = zahl.get("selbst",0)+1
        elif n in SELBST: rechnet = "selbst nachgesehen: " + SELBST[n]; zahl["selbst"] = zahl.get("selbst",0)+1
        elif wie == P: rechnet = "nicht geprueft, Probelauf (Liste: %s)" % stand
        elif wie == K: rechnet = "nicht im Prototyp"
        elif stand == "Stimmt": rechnet = "ja laut Liste (%s)" % ("nachgerechnet" if "achgerechnet" in c[5] else "gelesen")
        else: rechnet = "Liste: %s, nicht neu nachgerechnet" % stand
        if n in FUND: erg = "Verdacht " + FUND[n] if FUND[n].startswith("V") else "Fund " + FUND[n]
        elif n in BEKANNT: erg = "bekannt: " + BEKANNT[n]
        elif wie == P and n == 397: erg = "stimmt"
        elif wie == P: erg = "offen: Eichprobe, " + GRUND.get(n, "ist als Paket S7.1 geplant")
        elif wie == K: erg = "nicht im Prototyp"
        elif rechnet.startswith("Liste:"): erg = "Rechnung offen"
        else: erg = "stimmt"
        if ez and ez[2]: erg = ez[2]
        zahl[wie] = zahl.get(wie,0)+1; zahl["erg "+erg.split()[0].rstrip(":")] = zahl.get("erg "+erg.split()[0].rstrip(":"),0)+1
        w.writerow(["K%03d"%n, c[1], c[3], rechnet, text, wie, erg])
print(zahl)
