# Liste 2: jede Zeile aus stellen.tsv bekommt ein Ergebnis. Aufruf vom Wurzelordner: python3 spiel/redwm/f/liste2/urteile.py
import collections
D = 'spiel/redwm/f/liste2/'
rows = [l.split('\t') for l in open(D + 'stellen.tsv').read().splitlines()][1:]
erg = {}   # (Datei ohne Ordner, Methode) -> (Ergebnis, Grund)
def E(ergebnis, grund, datei, *methoden):
    for m in methoden: erg[(datei, m)] = (ergebnis, grund)
S = 'stimmt'
# ---- Funde und Verdacht
E('Fund F16', 'Lohn des Bezahlten verschwindet (restgeld2)', 'GeldFahrt', 'Auf<FahrtVorbei>', 'Zahlt')
E('Fund F9', 'Ersparnis der Heimreise bleibt nach Absage (weiter 7)', 'PlanungRoute', 'SpartDieHeimreise')
E('Fund F11', 'Waren verschwinden bei 0 M (lagern 3)', 'Einlagern', 'LagereEin', 'SchickHeim')
E('Fund F10', 'Geliehenes Stück bleibt beim Verleiher (ausstellen)', 'GeldAusruestung', 'NachDerTour')
E('Fund F6', 'Fernumzug vergisst genommenen Urlaub (urlaub 3)', 'GeldBeruf', 'Zieht')
E('Fund F13', 'Buchvorschuss doppelt zurück (buchrest 3)', 'GeldMedien', 'NichtGeliefert')
E('Fund F5', 'Vertragsgeld geht bei verschobener Fahrt verloren (topf 3)', 'GeldGeber', 'TopfZurueck')
E('Verdacht V2', 'gleiches Jahr und nächstes Jahr rechnen verschieden', 'GeldGeber', 'FuelleVertraege')
E('Verdacht V4', 'Alpenverein ein zweites Mal im selben Winter', 'GeldKredit', 'SetzeAlpenverein')
# ---- einzeln nachgerechnet
for datei, namen, grund in [
 ('Beben', 'HilftImTal', 'restgeld, restgeld4'), ('Beben', 'NachBeben', 'restplaetze'), ('Mentor', 'Zahlt', 'restgeld'),
 ('Privatleben', 'FahrtZusammenWeg', 'restgeld2'), ('Privatleben', 'NimmtPartnerMit', 'begleitung, restplaetze'), ('Privatleben', 'PartnerBleibtDoch', 'restliste'),
 ('Privatleben', 'Frage ZiehenUm', 'restplaetze'), ('Zuhause', 'Feiert Polizei', 'restgeld'), ('Zuhause', 'GeldFuerDenBerg', 'restplaetze'),
 ('Einlagern', 'MieteFaellig', 'restgeld'), ('Firmen', 'FuehrtFirma FirmaFertig', 'restplaetze'), ('Fristen', 'Fliegt', 'restgeld'),
 ('Genehmigungen', 'ZahltGebuehr', 'restgeld'), ('Heimlich', 'BeiAntwort("expeditionen/strafe" Bestraft ZahltStrafen', 'restgeld'),
 ('Leiter', 'NimmtGast', 'geldzwei'), ('Leiter', 'NimmtAuftrag', 'restplaetze'), ('Marschieren', 'MarschVorbei', 'restgeld4'), ('Marschieren', 'ZahltFamilien', 'restgeld'),
 ('Fahrtkasse', 'Lege Nimm', 'restliste, restgeld4'),
 ('GeldAusruestung', 'Kaufe Verkaufe', 'geldstellen'), ('GeldAusruestung', 'Ruestet Bekommt', 'restliste'), ('GeldAusruestung', 'Bestelle Faellig("geld/paket" Auf<Zwischenfall>', 'ausstellen, restgeld'),
 ('GeldAusruestung', 'NutztAb', 'restliste'),
 ('GeldBeruf', 'SetzeBeruf', 'urlaubstellen'), ('GeldFahrt', 'Filmtage', 'restgeld5'), ('GeldFahrt', 'Zurueck SchonBezahlt MussStehen', 'restliste'), ('GeldFahrt', 'Auf<FahrtGeplatzt>', 'restgeld3, restliste'),
 ('GeldFuehren', 'SpielerFuehrt', 'restgeld4'), ('GeldGeber', 'Firmensumme Teile Weg GeberZahlt Stellt', 'restliste'), ('GeldGeber', 'NeuesJahr', 'vertragstellen'), ('GeldGeber', 'GibtDazu', 'restliste'),
 ('GeldHaushalt', 'SpartUnterwegs', 'restgeld4'), ('GeldHaushalt', 'ZeltMitPartner ZiehtKosten FamilieNeu', 'restgeld3'), ('GeldHaushalt', 'MieteWohnung KaufeWohnung VerkaufeEigenes KaufeFahrzeug VerkaufeFahrzeug', 'geldstellen'),
 ('GeldHaushalt', 'Trennen', 'geldzwei'), ('GeldHaushalt', 'JahresfrageHaushalt', 'restliste'), ('GeldHaushalt', 'Faellig("geld/kredit"', 'restliste'),
 ('GeldKonto', 'Zahle Muss Bekomme', 'restgeld4, restliste'), ('GeldKonto', 'SpielerMonat', 'restliste (Lohnhöhe), Läufe (Konto gleich Summe der Buchungen)'),
 ('GeldKredit', 'NimmKredit', 'geldstellen'), ('GeldKredit', 'ZahleRaten', 'restliste'), ('GeldKredit', 'Versichere', 'restgeld3'), ('GeldKredit', 'BezahleRettung', 'geldzwei'),
 ('GeldMedien', 'Faellig("geld/tantieme"', 'restgeld5'), ('GeldMedien', 'VerkaufeVorab VerkaufeDanach MedienZurueck MedienGeplatzt', 'restgeld3'),
 ('GeldRechte', 'GegenDieRechte', 'geldzwei, restgeld'), ('GeldStiftung', 'Entscheiden', 'restliste'),
 ('GeldUrlaub', 'BucheVerlust NurZurueck Verspaetet LiegtKrank Urlaubsrest NimmFrei MeldeAn GibZurueck', 'urlaubstellen'), ('GeldUrlaub', 'HoleKrankNach FreiFuer NichtMehrFrei KommtZurueck', 'restliste'),
 ('PlanungSpieler', 'Auf<BleibtDort> WocheDort FahrHeim', 'restgeld, restgeld3'),
 ('RuhmEreignisse', 'InterviewZurEhrung', 'restgeld4'), ('RuhmEreignisse', 'GibGeldZurueck', 'restgeld'), ('RuhmRueckblick', 'HoereAuf', 'restplaetze'),
 ('RuhmVermarktung', 'BeiAntwort("ruhm/werbung" Vortrag', 'restgeld3'), ('RuhmVermarktung', 'Lesung', 'restgeld4'),
 ('LeuteKindheit', 'GeheNeueRoute', 'restplaetze'),
 ('ZeitthemaBerg', 'GrosseFertig Folgen SpielerFolgen', 'nahgross'), ('GeldHaushalt', 'SpielerKosten', 'restgeld2, restgeld3, restgeld4, restgeld5, letzte2'),
 ('Aufstellung', 'Stelle Uebliche', 'letzte2'), ('GeldAusruestung', 'KommtAusruestung', 'letzte2'), ('RuhmVermarktung', 'Bezahlt Erscheint', 'letzte2'), ('ZeitthemaGefahr', 'Auf<AmBergAngekommen>', 'restgeld5'), ('ZeitthemaReisen', 'ReiseBeginnt', 'restgeld3'),
]:
    # Methodennamen mit Anführungszeichen enthalten kein Leerzeichen, darum reicht das Trennen am Leerzeichen
    E(S, grund, datei, *namen.split(' '))
E(S, 'restgeld (Raub)', 'ZeitthemaGefahr', 'Trifft')   # nur die Geldzeile, Ueberfall siehe unten

# Zeilen, die keine eigene Stelle sind
falsch = {('FernthemaKarte', '64'), ('Karrierewelt', '120'), ('Karrierewelt', '100'), ('SpielkernKarriere', '34'), ('SpielkernKarriere', '88'), ('SpielkernZeit', '37'), ('SpielkernZeit', '46'),
          ('NachDerTour', '42'), ('Beziehungsthema', '131'), ('Familie', '325'), ('Familie', '328'), ('Streit', '114'), ('Wuerfler', '74'), ('LeuteStart', '75'), ('LeuteStart', '42'), ('Hochtraeger', '54'), ('RuhmTouren', '69'), ('NachDerTour', '41')}
laden = {('Bekanntschaft', '50'), ('Bergzustand', '41'), ('Fahrtkasse', '82'), ('Geldstand', '77'), ('Geldstand', '98'), ('Geldstand', '121'), ('Geldstand', '122'), ('GeldstandAusruestung', '41'), ('GeldstandHaushalt', '70')}

def urteil(sorte, datei, zeile, methode):
    ordner, name = datei.split('/')[0], datei.split('/')[-1][:-3]
    if ordner == 'Anschluss': return 'keine Stelle', 'nur Beschreibung einer Schnittstelle'
    if (name, zeile) in falsch: return 'keine Stelle', 'Suchwort trifft etwas anderes'
    if (name, zeile) in laden: return S, 'Laden, in Liste 1 geprüft'
    if name == 'ZeitthemaGefahr' and methode == 'Trifft' and sorte == 'Leute': return 'mitgezählt', 'Überfall, nur im Bestand mitgezählt'
    if name == 'GeldFahrt' and methode == 'MussStehen' and sorte == 'Plaetze': return 'mitgezählt', 'Platz nur im Bestand mitgezählt'
    if name == 'GeldUrlaub' and methode in ('MeldeAn',) : return S, erg[(name, methode)][1]
    if (name, methode) in erg: return erg[(name, methode)]
    if sorte in ('Plaetze', 'Leute'): return 'mitgezählt', 'Team und Leute nach jedem Schritt nachgezählt, Ergebnis dieser Stelle nicht einzeln'
    return 'nicht einzeln nachgerechnet', ''

aus = []
for r in rows:
    sorte, datei, zeile, methode = r[0], r[1], r[2], r[3]
    e, g = urteil(sorte, datei, zeile, methode)
    aus.append((sorte, datei, zeile, methode, e, g))
open(D + 'ergebnis.tsv', 'w').write(''.join('\t'.join(a) + '\n' for a in aus))
art = lambda e: 'Fund' if e.startswith('Fund') else 'Verdacht' if e.startswith('Verdacht') else e
alle = collections.Counter(art(a[4]) for a in aus)
print(len(aus), 'Zeilen', dict(alle))
for s in sorted({a[0] for a in aus}):
    print(s, sum(a[0] == s for a in aus), dict(collections.Counter(art(a[4]) for a in aus if a[0] == s)))
print('offen:'); [print('  ', a[0], a[1], a[2], a[3]) for a in aus if a[4] == 'nicht einzeln nachgerechnet']
wichtig = [a for a in aus if a[0] in ('Geld', 'Schulden', 'Leute', 'Plaetze') and a[4] != 'keine Stelle']
print('wichtig', len(wichtig), dict(collections.Counter(art(a[4]) for a in wichtig)))
