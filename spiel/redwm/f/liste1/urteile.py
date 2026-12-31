# Liste 1: jede Zeile aus felder.tsv bekommt ein Ergebnis. Aufruf vom Wurzelordner: python3 spiel/redwm/f/liste1/urteile.py
import re, collections
D = 'spiel/redwm/f/liste1/'
rows = [l.split('\t') for l in open(D + 'felder.tsv').read().splitlines()]
erg = {}
for f in ('verstelle_a.tsv', 'verstelle_b.tsv'):
    for l in open(D + f).read().splitlines():
        a = l.split('\t')
        try: v = [int(x) for x in a[1:10]]
        except ValueError: continue
        o = erg.get(a[0], [0] * 9); erg[a[0]] = [x + y for x, y in zip(o, v)]
saved = {r[0].rsplit('.', 1)[0] for r in rows if re.search(r'Speicher|Schreib|Lade|Lies|\bAus\b', ' '.join(r[4:6]))}

fund = {
 'Fernfahrt.Stil': 'F1 Kletterstil geht verloren (stilfund)',
 'Ruhmthema._rettung': 'F2 Rettung am Berg geht verloren (rettfund)',
 'Ruhmthema._fern': 'F2 Ausgang der Expedition geht verloren (rettfund)',
 'Beziehungsthema._liessZurueck': 'F3 Zurücklassen geht verloren (rettfund)',
}
kind = 'Stand Region Alter _szene Spieler Freund Mentor ZweiterMentor Beruf PruefungGeschafft FreundGeschafft SeilGeschenkt Spektakulaer _allein _verletzt _gespielt _schwere _tage _oft _schwer _bestandenMit _folge _gelernt _was _koennen _freundKoennen _training _touren Weg NeueRoute NeueRouteAusgang'.split()
lehr = 'Teil _nr _versuche _offen Folge _marken _weg Gaeste _gesperrt _gewitter _nebel Erlebt'.split()
hand = {'Halt': '', 'Form': '', 'FruehereTour': '', 'Sammeltour': '', 'LawineAmBerg': '', 'Ruhmthema+Kind': ''}
handfeld = {'Karrierewelt._halte', 'Lernstand.Form', 'Leutethema._fruehereTouren', 'Name.Sammelt', 'Beziehungsthema._lawinen', 'Ruhmthema._kinder',
            'Expeditionslernen._eis', 'Expeditionslernen._gipfel', 'Expeditionslernen._flaschen', 'Expeditionslernen._gefuehrt', 'Expeditionslernen._not', 'Expeditionslernen._durch', 'Expeditionslernen._zettel'}
daten = re.compile(r'(regeln|daten|Daten)$|^(Berginfo|Bergverzeichnis|Blattdatei|Blattlinie|Etappenblatt|Kopf|Geberangabe|Berufsangabe|Buchangabe|Fernroute|Kennungen|Lehrplantour|Lektion|Lehrknopf|Kindertour|Jugend|Stoff|Lernstoff|Zettel|Adressbuch|Kartenlager|Szene)$')

# Von Hand entschieden: (Muster für Klasse.Feld, Ergebnis, Grund)
regeln = [
 (r'\.(_k|_kern|_kind|_r|_d|_e|_j|_jugend|R|K|L|V|D)$', 'kein Stand', 'Verbindung oder Regeln, beim Start gesetzt'),
 (r'^Karrierewelt\.(Beziehungen|Expeditionen|Fern|Geld|Leute|Planung|Ruhm|Zeit|Seiten|Kern|Regeln|Messung|Verteiler|Wahl|Themen)$', 'kein Stand', 'Verbindung zu einem Teil, dessen Angaben einzeln gezählt sind'),
 (r'^Karrierewelt\.(Bestand|Fahrten|Fragen|Kalender|Rueckblick|Vormerkliste|Heute)$', 'stimmt', 'Teil ist im Spielstand, Spielstand gleich (gleich)'),
 (r'^Karrierewelt\._laeuft$', 'kein Stand', 'wird beim Laden gesetzt'),
 (r'\.(_regeln|_leuteregeln|_fernregeln|_planung|_zeitregeln|_ziele|_wissen|_lagen|_kalender|_bebenkalender|_bebenfolgen|_startansehen|_traum1963|_regal|_karten|_wetter|_vorhersage|_uhr|_warm|_fest|_angaben)$', 'kein Stand', 'aus Daten und Saat neu gebaut'),
 (r'^Ruhmthema\._(bekannt|dramaAb|emailAb|eng|gross|halleAb|hochtraeger|huerdePerson|huerdeTour|postHoechstens|preisAb|schnell|spaetBis|telegrammBis|neuerungen|bergNamen|kuerzel|vonDamals|geschichte)$', 'kein Stand', 'Schwelle oder Nachschlagewerk aus den Daten'),
 (r'^Ruhmthema\._(berg|route|alter|chronikAm|chronikVon|tourenAm|tourenVon|everestLaender|frauOben|freieWeltweit|zuege)$', 'kein Stand', 'wird aus der gespeicherten Chronik neu gerechnet, 120 Tage gleich weitergelaufen (gleich)'),
 (r'^Ruhmthema\._(fertig|listenNeu)$', 'kein Stand', 'lebt nur innerhalb eines Aufrufs'),
 (r'^Planungsthema\._(bekannte|bericht|berichtVom|kandidaten|kontinent|mitBlatt|namens|orte|routen|tourtage|weit|wochenende)$', 'kein Stand', 'Zwischenspeicher, wird neu gerechnet'),
 (r'^Planungsthema\._(stil|letzte)$', 'kein Stand', 'wird im selben Zug verbraucht (stil bei nahen großen Expeditionen ohnehin leer)'),
 (r'^Planungsthema\._(alsErster|gemerkt|landsleute|sucht)$', 'stimmt', 'wird in Lies gefüllt, Spielstand gleich (gleich)'),
 (r'^Beziehungsthema\._(ehepaare|ziehenGerade)$', 'kein Stand', 'lebt nur innerhalb eines Aufrufs'),
 (r'^Beziehungsthema\._(gelernt|gelerntAm)$', 'kein Stand', 'gilt nur am selben Tag (siehe Verdacht V1)'),
 (r'^Beziehungsthema\._amOrt$', 'kein Stand', 'Verzeichnis, fehlen nur leere Listen'),
 (r'^Beziehungsthema\._(kennt|leben|mentor|ruf|taten|verlor)$', 'kein Stand', 'Griff auf die Angaben je Person, deren Felder einzeln gezählt sind'),
 (r'^Beziehungsthema\._(schueler|start|startTag|wiederAb|probeMit)$|^Beziehungsthema\.Z$', 'stimmt', 'wird gespeichert, Spielstand gleich (gleich)'),
 (r'^Expeditionsthema\._(da|fern|geber|geberJahr)$', 'kein Stand', 'Merker beim Aufbau oder Nachschlagewerk'),
 (r'^Fernthema\._(koepfe|nummer)$|^Fernfahrt\.Rechnet$', 'stimmt', 'wird gespeichert, Spielstand gleich (gleich)'),
 (r'^Fernthema\._(packt|wetterDa|gegenden)$|^Ferngegend\.|^Fernthema\._regeln$', 'kein Stand', 'Zwischenspeicher der fernen Karten, Zustand der Gegend wird eigens gespeichert'),
 (r'^Geldthema\._(fuehrziele|vertragVon)$', 'kein Stand', 'Verzeichnis, wird neu gebaut'),
 (r'^Geldthema\._geld$|^Leutethema\._(krank|lern|person)$', 'kein Stand', 'Griff auf die Angaben je Person, deren Felder einzeln gezählt sind'),
 (r'^Leutethema\._(alle|anOrt|neu|verwandt|wuerfler|freund|mentor2|mentor)$', 'kein Stand', 'Verzeichnis oder Merker beim Weltaufbau'),
 (r'^Zeitthema\._(angebote|hoehenmeter|nah)$', 'kein Stand', 'Zwischenspeicher'),
 (r'^Zeitthema\._(nahe|tick)$', 'stimmt', 'wird in LiesBerg gelesen, Spielstand gleich (gleich)'),
 (r'^Thema\.|^Vormerkliste\._(k|tun|dran)$|^Fragen\._tun$|^Kalender\._taten$', 'kein Stand', 'Verbindungen'),
 (r'^(Bestand|Fahrten|Kalender|Rueckblick|Vormerkliste|Fragen)\._', 'kein Stand', 'Verzeichnis oder Verbindung, wird beim Laden neu gebaut'),
 (r'^(Vormerkung|Termin|Karrierefrage|Tagesplan|Tagebuchzeile|Zeitungsmeldung|Nachricht|Mensch|Tat|Toureintrag|Startexpedition|RouteEroeffnet|Verschwiegen|Expeditionsthema\+Verschwiegen|Erstbegehung|Tourrechte|Stueck|Ruhmthema\+Ereignis|Chronikeintrag)\.', 'stimmt', 'wird gespeichert, Spielstand gleich; die Abweichung beim Verstellen traf den Schlüssel selbst oder ein nie gesetztes Feld'),
 (r'^Expeditionslernen\._(tag|vorher)$', 'kein Stand', 'gilt nur zwischen Morgen und Abend desselben Tages'),
 (r'^Bergerzaehlung\.|^Tourvorschlag\.|^Umschreibung\.', 'kein Stand', 'Antwort an die Anzeige, wird jedes Mal neu gerechnet'),
 (r'^(RuhmPlatzhalter|GeldPlatzhalter|LeutePlatzhalter|BeziehungenPlatzhalter|PlanungPlatzhalter|ExpeditionenPlatzhalter|Postkarten|Bekannter|Plan|Geldstand\+Platz)', 'kein Stand', 'Platzhalter oder Beispiel, im Spiel nicht eingebaut'),
]

# Nachgeprüfte Einzelzeilen (vor den allgemeinen Regeln)
einzeln = [
 (r'^Angaben<T>\.', 'kein Stand', 'Behälter, die Inhalte je Person sind einzeln gezählt'),
 (r'^Bestand\.Durchgaenge$', 'kein Stand', 'Zähler für die Laufzeit'),
 (r'Lebenslauf\.Kinder$|Landzeile\.Saison$|^Orte\.|^Zielsuche\.|^Vorgabe\.|^Jahreszeiten\.', 'kein Stand', 'Daten aus den Spieldateien'),
 (r'^Beziehungsthema\._paare$', 'stimmt', 'gespeichert, nach dem Laden gleich bis auf die Reihenfolge (verstelle)'),
 (r'^Kontakt\.Am$', 'stimmt', 'nur gespeichert, wenn die Sympathie unter der Grenze liegt, nur dann wird es gelesen'),
 (r'^Kontakt\.(Sympathie|Vertrauen)$', 'stimmt', 'gespeichert auf zwei Stellen gerundet (verstelle: 80,953 zu 80,95)'),
 (r'(Expedition|Fahrt|Fahrtkasse|Medienvertrag|Vertrag|Fernfahrt|Arbeit)\.Nr$|Antrag\.Fahrt$|Vereinsstand\.Id$', 'stimmt', 'Schlüssel, im Speichercode vorhanden, Spielstand gleich (gleich)'),
 (r'^Expedition\.Plan$', 'stimmt', 'Spielstand gleich (gleich); leer kommt im Spiel nicht vor'),
 (r'^Bergseiten\.|Rohlinie\.Felder$', 'kein Stand', 'Anzeige oder Rechenspeicher'),
 (r'^Bergzustand\.(Haken|SeileBis)$', 'stimmt', 'gespeichert (SeileBis nur zusammen mit Seilen)'),
 (r'^Fernausgang\.', 'stimmt', 'alle Felder von Hand gefüllt, gespeichert, geladen, gleich (ausgang)'),
 (r'^Fernfahrt\.Aus$', 'stimmt', 'verstellt, nach dem Laden gleich'),
 (r'^Freizeit\.Krank(Ab|Bis)$', 'stimmt', 'von Hand gefüllt, gleich (hand2)'),
 (r'^Geldstand\.(AlpenvereinJahr|RatenOffen)$|^Gesundheit\.(Zehrt|ZehrtAm)$', 'stimmt', 'von Hand gefüllt, gleich (hand2)'),
 (r'^Geldstand\.(LerntBis|UnterhaltBis)$', 'stimmt', 'nur zusammen mit Lehre bzw. Unterhalt gespeichert, nur dann gelesen'),
 (r'^Geldstand\.Sachen$', 'stimmt', 'gleich; der Teilname wird beim Gebrauch aus dem Modell neu bestimmt'),
 (r'Kindstand\.', 'stimmt', 'von Hand gefüllt, gleich (hand2, 13 Felder)'),
 (r'^Kindheit\._(freundGeprueft|gegangen|geprueft|ruhig)$', 'kein Stand', 'lebt nur innerhalb eines Aufrufs'),
 (r'^Kindheit\._w$', 'kein Stand', 'Verbindung'),
 (r'^Kindheit\.Lehrtour$|^Lehrtour\.Plan$', 'stimmt', 'Lehrtour wird über ihre Kennung gespeichert (kindlauf, 423 Vergleiche)'),
 (r'^Ruhmthema\._abende$', 'stimmt', 'nur das laufende Jahr zählt und wird gespeichert (hand2)'),
 (r'^Ruhmthema\._fuerWen$', 'stimmt', 'von Hand gefüllt, gleich (hand2)'),
 (r'^Ruhmthema\._halbrente$', 'stimmt', 'wird aus dem gespeicherten Karrierestand neu gebaut (hand2)'),
 (r'^Ruhmthema\._id$', 'kein Stand', 'Verzeichnis der Kennungen'),
 (r'^Ruhmthema\._(imKasten|name)$', 'stimmt', 'im Speichercode vorhanden, Spielstand gleich (gleich)'),
 (r'Nah\.', 'stimmt', 'Speichern während man selbst am Berg ist, 6 Teams in 3 Karrieren gleich (bergstand)'),
 (r'^Koerper\.FormFehlt$', 'stimmt', 'Körper speichert das Feld auf vier Stellen'),
 (r'^Spielkern\.(Karrierewelt|Kindheit|Lernbuch)$', 'stimmt', 'im Spielstand, Spielstand gleich (gleich, kindlauf)'),
 (r'^Spielkern\.', 'kein Stand', 'Regeln, Einstellung oder Zwischenspeicher'),
]
aus = []; z = collections.Counter()
for r in rows:
    voll, feld = r[0].rsplit('.', 1); k = voll.split('+')[-1]; name = f'{voll}.{feld}'
    k0 = re.sub(r'<.*>', '', k)
    v = erg.get(r[0])
    e = g = None
    if name in fund: e, g = 'Fund', fund[name]
    elif (ez := next(((x, y) for m, x, y in einzeln if re.search(m, name)), None)): e, g = ez
    elif v and v[1] > 0 and sum(v[2:6]) == 0: e, g = 'stimmt', f'verstellt, gespeichert, geladen, gleich ({v[0]} Versuche)'
    elif voll == 'Kindheit' and feld in kind: e, g = 'stimmt', 'kindlauf, 745 Vergleiche'
    elif voll == 'Lehrtour' and feld in lehr: e, g = 'stimmt', 'kindlauf, 423 Vergleiche'
    elif voll in hand or name in handfeld: e, g = 'stimmt', 'von Hand hergestellt, gespeichert, geladen (hand)'
    elif daten.search(k0) or daten.search(voll): e, g = 'kein Stand', 'Regel-, Karten- oder Rechendaten'
    elif voll.startswith('Fernblick') or voll.startswith('Fernlauf') or voll in ('Liniensucher+Berg', 'Bergtour', 'Blattregal', 'Messung', 'Verteiler', 'Meldung', 'Planungsthema+Blick'): e, g = 'kein Stand', 'Arbeitsspeicher einer Rechnung'
    elif voll in ('Bisherstand', 'Hochpunkt'): e, g = 'kein Stand', 'wird aus der gespeicherten Chronik neu gerechnet'
    elif voll == 'Vorsatzstand': e, g = 'stimmt', 'Denkstand schreibt und liest alle Felder, Spielstand gleich (gleich)'
    else:
        for muster, erg_, grund in regeln:
            if re.search(muster, name): e, g = erg_, grund; break
    if e is None:
        art = r[2]
        if voll not in saved and art == 'nur beim Anlegen': e, g = 'kein Stand', 'Wert in einer kurzlebigen Angabe (Meldung, Anfrage, Antwort), kein Teil speichert diese Klasse'
        elif voll not in saved: e, g = 'offen', ''
        else: e, g = 'offen', ''
    z[e] += 1; aus.append((name, r[1], r[2], r[3], e, g))
open(D + 'ergebnis.tsv', 'w').write(''.join('\t'.join(a) + '\n' for a in aus))
print(len(aus), dict(z))
off = collections.defaultdict(list)
for a in aus:
    if a[4] == 'offen': off[a[0].rsplit('.', 1)[0]].append(a[0].rsplit('.', 1)[1])
for k, v in sorted(off.items()): print(k, v)
