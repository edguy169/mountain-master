# Liste 4: eine Zeile je Liste im Programm (aus inventar.tsv, per Programm erzeugt), mit Urteil aus den Läufen listen_3/8.tsv und den gezielten Proben.
import re, collections
inv = [l.rstrip('\n').split('\t') for l in open('inventar.tsv')]
lauf = collections.defaultdict(list)
for s in (3, 8):
    for l in open(f'listen_{s}.tsv'):
        z = l.rstrip('\n').split('\t')
        if z[0] == 'zeile': lauf[(z[1], z[3].split('(')[0])].append(z)

regel = re.compile(r'(daten|regeln|texte|verzeichnis|katalog)$|^(Kennungen|Orte|Etappenblatt|Blatt\w*|Etappenblaetter|Form|Bergzustand|Messung|Wuerfler)$')
rueckblick = re.compile(r'^(Chronikeintrag|Toureintrag|Erstbegehung|Ereignis|Verschwiegen|Fahrtkasse|Niederlagen|Name|Zeitungsausgabe|Zeitungsmeldung|Buchangabe|Arbeit|Rufstand|Zettel)$')
rueckblick_glieder = {('Ruhmthema', n) for n in '_touren _chronik _tourenAm _chronikAm _tourenVon _chronikVon TourenVon TourenAm ChronikAm ChronikVon Geschichte GeschichteVon TourenIndex Buecher _buecher HallOfFame Post _post VonDamals _vonDamals NewsUeber _ereignisse _zuege Zuege _totAmBerg _benannt _geteilt _freundeVon _stoff _abende _arbeit'.split()} | {('Beziehungsthema', '_tagebuch'), ('Beziehungsthema', 'Tagebuch')}
hand = {  # gezielt hergestellt und nachgelesen
    ('Beziehungsthema', 'Rivalen'): ('stimmt', 'gezielt: tote Rivalen 0 von 10, Aufgehörte bleiben Rivalen (Vergangenheit)'),
    ('Planungsthema', 'WenFragen'): ('stimmt', 'gezielt: 63 Aufrufe, 923 Namen, Tote 0, Aufgehörte 0'),
    ('Expeditionsthema', 'ImBasislager'): ('stimmt', 'gezielt: 16 laufende Expeditionen, je einer unten gestorben, Tote unten 0'),
    ('Ruhmthema', 'Nachfolger'): ('stimmt', 'gezielt: totes Kind und Zehnjähriges fehlen, lebendes und genau 18 stehen drin'),
    ('Expedition', 'Unten'): ('stimmt', 'gezielt wie ImBasislager'),
    ('Beziehungsthema', 'Angehoerige'): ('Fund', 'F18 Ex-Ehepartner bleibt Angehöriger'),
    ('Beziehungsthema', '_begleiter'): ('Fund', 'F12 Begleitung bleibt nach der Trennung'),
    ('Planungsthema', 'Jahresplan'): ('Fund', 'F17 wer aufhören will, bekommt weiter neue Vorhaben'),
}
for k in [('Fahrt','LeuteListe'),('Fahrt','Leute'),('Fahrt','Geblieben'),('Fahrten','_alle'),('Fahrten','_je'),('Fahrten','Alle')]: hand[k] = ('stimmt', 'Tote nur auf Fahrten, die schon auf der Rückreise sind; geplante Fahrten ohne Tote (wernoch2)')
for k in [('Aufstellung','Hochtraeger'),('Beziehungsthema','KamVor'),('Leben','Weg'),('Zweisam','Touren'),('Zweisam','Gesagt'),('Expedition','Marken'),('Freizeit','Urlaub'),('Geldstand','UrlaubWeg'),('Leutethema','Stufen'),('Denkstand','Merkliste'),('Planungsthema','Wochenendziele'),('Zeitthema','GuteMonate'),('Zeitthema','Monatswerte')]: hand[k] = ('keine Personenliste', 'nachgesehen: die Zahlen sind Tage, Stufen, Anzahlen oder Fähigkeiten')
hand[('Lehrer','Mentoren')] = ('stimmt', 'gespeichert bleiben Tote, ausgegeben wird nur, wer lebt (Mentor.cs 69)')
hand[('Adressbuch','Leute')] = ('stimmt', 'Freunde und Familie behalten Tote mit Absicht (Beziehungsthema.cs 141); Bekannte(wer) liefert keine Toten')
hand[('Karrierewelt','_halte')] = ('stimmt', 'Haltegründe der Uhr, der Tod ist selbst ein Grund')
hand[('Expeditionsthema','Trifft')] = ('stimmt', 'gezielt2: 2776 Aufrufe mit je einem Toten im Team, der Tote nie betroffen')
hand[('Weiterspielen','Freunde')] = ('stimmt', 'gezielt2: Nachfolger bekommt keine toten Freunde, Spieler lebend und tot')
aus = []
for bereich, typ, art, glied, ruecktyp in inv:
    name = glied.split('(')[0]; key = (typ, name); z = lauf.get(key, [])
    status = [x[5] for x in z]; treffer = ' | '.join(sorted({x[9] for x in z if len(x) > 9 and x[9]}))[:200]
    if key in hand: u, g = hand[key]
    elif regel.search(typ): u, g = 'keine Personenliste', 'Regeltabelle, Karte oder Nummernverzeichnis'
    elif 'Platzhalter' in typ: u, g = 'keine Personenliste', 'Platzhalter, liefert im Spiel nichts'
    elif name in ('Speichern', 'Schreibe', 'Lies', 'Hebe') or typ == 'Postkarten': u, g = 'keine Personenliste', 'Speicherfunktion, siehe Liste 1'
    elif (typ, name) == ('Expeditionsthema', 'Fristen'): u, g = 'stimmt', 'wernoch3: keine offenen Fristen zu abgesagten Fahrten'
    elif not z: u, g = 'nicht geprüft', 'im Lauf nicht erreichbar (kein lebendes Objekt dieser Art)'
    elif all(s == 'nicht aufgerufen' for s in status): u, g = 'nicht geprüft', 'nicht aufgerufen (braucht besondere Eingaben oder ändert den Stand)'
    elif all(s in ('leer', 'nicht aufgerufen') for s in status): u, g = 'nicht geprüft', 'blieb in beiden Läufen leer'
    elif all(s in ('leer', 'keine Person drin', 'nicht aufgerufen') for s in status): u, g = 'keine Personenliste', 'Inhalt ohne Personen oder Fahrten'
    elif typ in ('Bestand', 'Angaben`1') or (name.startswith('_') and typ.endswith('thema') and 'getrennt' not in treffer): u, g = 'Speicher je Person', 'Tote oder Rentner dürfen als Schlüssel bleiben' 
    elif rueckblick.search(typ) or key in rueckblick_glieder: u, g = 'stimmt', 'Rückblick, Tote und Aufgehörte dürfen drin stehen'
    elif 'tot:' not in treffer and 'fahrtab:' not in treffer: u, g = 'stimmt', 'gelesen: keine Toten, keine abgesagten Fahrten' + ('; Aufgehörte dürfen als Bekannte bleiben' if 'rente:' in treffer else '') + ('; Getrennte bleiben Bekannte' if 'getrennt:' in treffer else '')
    elif key == ('Vormerkliste', 'Fuer') or key == ('Vormerkliste', '_nachNr'): u, g = 'stimmt', 'Vormerkungen für Tote werden beim Ausführen übersprungen (Vormerkliste.cs 89 gelesen, Läufe ohne Nachrichten an Tote)'
    elif key == ('Leutethema', 'Arbeitstage'): u, g = 'keine Personenliste', 'die Zahlen sind Tage'
    else: u, g = 'Verdacht', 'Treffer nicht einzeln geklärt'
    aus.append((bereich, typ, art, glied, u, g, treffer))
with open('ergebnis.tsv', 'w') as f:
    for a in aus: f.write('\t'.join(a) + '\n')
c = collections.Counter(a[4] for a in aus); print(len(aus), dict(c))
for a in aus:
    if a[4] == 'Verdacht': print(a[1], a[3], a[6][:150])
