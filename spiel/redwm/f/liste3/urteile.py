# Jede Zeile der Liste 3 bekommt ein Ergebnis. Aufruf vom Wurzelordner, nach grenzen.py und klassen.py.
import collections, pathlib
rows = [l.split('\t') for l in open('spiel/redwm/f/liste3/klassen.tsv').read().splitlines()]
# Nachgerechnet: Datei, Methode, Textstück der Zeile, Probe
N = '''GeldKonto.cs|Zahle|Konto(wer) < betrag - davon|grenze
GeldHaushalt.cs|MieteWohnung|Konto(wer) < kosten|grenze
GeldHaushalt.cs|KaufeWohnung|Konto(wer) < preis - kredit|grenze
GeldHaushalt.cs|KaufeWohnung|kredit < 0|grenze
GeldHaushalt.cs|KaufeFahrzeug|Konto(wer) < R.Fahrzeugpreis|grenze3
Privatleben.cs|FahrtZusammenWeg|tage < 1|grenze
Privatleben.cs|FragtNachTreffen|K.Bestand.Alter(wen) < 18|grenze, grenze3
Leutethema.cs|KannKlettern|>= 14|grenze
GeldEreignisse.cs|FragtBank|betrag <= 0|grenze
GeldEreignisse.cs|FragtBank|Alter(ich) < 18|grenze
GeldKredit.cs|NimmKredit|betrag <= 0|grenze2
GeldKredit.cs|Kreditrahmen|Alter(wer) < 18|grenze
GeldUrlaub.cs|NimmFrei|bis < von|grenze
GeldBeruf.cs|WechsleBeruf|AddMonths(12) > K.Heute|grenze
Fahrten.cs|Frei|f.Abreise < bis|grenze
Fragen.cs|Beantworte|wahl < 0|grenze
RuhmGeschichte.cs|NenneRoute|> 60|grenze
GeldGeber.cs|GeberZahlt|betrag < 0|grenze2
GeldGeber.cs|GeberZahlt|da < betrag|grenze2
GeldGeber.cs|GeberGibt|betrag < 0|grenze2
GeldKredit.cs|ZahleRaten|g.Stand >= k.Rate|grenze2
GeldKredit.cs|ZahleRaten|k.Bezahlt >= 12|grenze2
GeldKredit.cs|ZahleRaten|AddMonths(R.D|grenze2
Streit.cs|Entschuldige|D.Entschuldigung.WiederNach|grenze2
Streit.cs|Entschuldige|D.Entschuldigung.Ab|grenze2
Heimlich.cs|FrageStrafe|>= s.Offen|grenze2
Heimlich.cs|ZahltStrafen|>= s.Offen|grenze2
RuhmEhrung.cs|PruefeEhrung|_halleAb|grenze2
GeldGeber.cs|VereinNimmt|Ansehen(wer) >=|grenze2
Genehmigungen.cs|KeineChance|AddMonths(-r.VorlaufMonate)|grenze3
Einlagern.cs|MieteFaellig|Konto(wer) >= m|grenze3
Zuhause.cs|FragtNachFest|Konto(K.Spieler) < geld|grenze3
Privatleben.cs|Frage|MonateZusammen|grenze3
Privatleben.cs|Frage|l.Heirat > 0|grenze3
LeuteKinder.cs|KindMitnehmen|alter >= 18|grenze3
GeldregelnGeber.cs|Gibt|jahr >= Ab|grenze4
Geldregeln.cs|SindFerien|tag >= von|grenze4
Geldregeln.cs|NachDenFerien|bis >= tag|grenze4
Geldregeln.cs|GibtArbeit|ski <= jahr|grenze4
PlanungsregelnZahlen.cs|NochEinVersuch|tageUebrig <|grenze4
PlanungsregelnZahlen.cs|HeimMitVerfassung|v < _heimUnter|grenze4
PlanungsregelnZahlen.cs|FaehrtTrotzdem|_abMonatslohn|grenze4
PlanungsregelnZahlen.cs|Angebot|verlust > h|grenze4
Planungsregeln.cs|AlsTraum|schritte >= TraumVon|grenze4
Genehmigungsregeln.cs|Ostblock|jahr <= _ostblockBis|grenze4
Staat.cs|PassKlappt|von.Year >|grenze4
Fernregeln.cs|MitFlaschen|jahr < 1978|grenze4
Fernregeln.cs|MitFlaschen|braucht > 0|grenze4
GeldUrlaub.cs|Arbeitet|GesperrtBis > tag|grenze5
GeldUrlaub.cs|Arbeitet|x.Von <= tag|grenze5
GeldRechte.cs|DarfVermarkten|AddYears(1)|grenze5
GeldStiftung.cs|WasSagtDieStiftung|>= Frist(f)|grenze5
GeldStiftung.cs|Termin|t > ab|grenze5
GeldKonto.cs|Zahle|betrag < 0|grenze6
GeldKonto.cs|Muss|betrag < 0|grenze6
GeldKonto.cs|Bekomme|betrag < 0|grenze6
GeldKonto.cs|Buche|g.Stand <= 0 && vorher > 0|grenze7
GeldKonto.cs|Schulden|g.Stand < 0 && g.SchuldenSeit is null|grenze6
GeldKonto.cs|Schulden|g.Stand >= 0 && g.SchuldenSeit is not null|grenze6
GeldKonto.cs|Rechne|g.Summe < 0 && g.Stand >= 0|grenze6
GeldKonto.cs|Rechne|g.Summe > 0 && g.Stand < 0|grenze6
GeldKonto.cs|VerbindeKonto|g.SchuldenSeit is null && Kontostand(g) <= 0|grenze8
GeldKonto.cs|SpielerMonat|b.Tag < K.Heute.AddYears(-2)|grenze8
GeldHaushalt.cs||k.Seit.AddYears(k.Jahre) <= K.Heute|grenze6
GeldHaushalt.cs||g.UnterhaltBis <= K.Heute|grenze6
GeldHaushalt.cs|Wohnkosten|g.Eigen > 0|grenze8
GeldHaushalt.cs|Einnahmen|g.GesperrtBis > K.Heute|grenze7
GeldHaushalt.cs|WieErLebt|Einnahmen(wer, g) < Kosten|grenze7
GeldHaushalt.cs|SpartUnterwegs|< 7|grenze8
GeldHaushalt.cs|ZeltPunkte|>= 80|grenze7
GeldHaushalt.cs|MieteWohnung|R.Mindestens|grenze8
GeldHaushalt.cs|MieteWohnung|g.Eigen > 0|grenze8
GeldHaushalt.cs|KaufeWohnung|g.RatenSeit is not null|grenze7
GeldHaushalt.cs|KaufeWohnung|if (kredit > 0) {|grenze7
GeldHaushalt.cs|Trennen|var k in meine|grenze7
GeldHaushalt.cs|Trennen|var k in vomPartner|grenze8
GeldHaushalt.cs|ZwoelfMonateSchulden|R.Kletterpunkte(|grenze7
GeldHaushalt.cs|ZwoelfMonateSchulden|if (zelt && R.Zahl|grenze7
GeldHaushalt.cs|ZwoelfMonateSchulden|neu != g.Wohnung && Konto(wer) >=|grenze7
GeldHaushalt.cs|ZwoelfMonateSchulden|g.Fahrzeug == Fahrzeug.Keins && Konto(wer) >=|grenze7
GeldHaushalt.cs|ZwoelfMonateSchulden|Konto(wer) > 500|grenze7
GeldKredit.cs|Banklohn|b.Tag > ab|grenze7
GeldKredit.cs|BesitzTeil|k.Betrag > 0|grenze8
GeldKredit.cs|Kreditrahmen|j <= 5|grenze6
GeldKredit.cs|TrautSichKredit|GeldGrenze|grenze8
GeldKredit.cs|ZahleRaten|g.RatenOffen > 0 && g.Stand > 0|grenze6
GeldKredit.cs|KannKaufen|Konto(wer) >= Preis|grenze7
GeldKredit.cs|RettungenZuletzt|t > ab|grenze6
GeldUrlaub.cs|Verspaetet|KrankBezahltBis > t|grenze9
GeldUrlaub.cs|Verspaetet|y.Tag <= K.Heute.AddMonths|grenze9
GeldUrlaub.cs|Verspaetet|alle >= r.GetProperty|grenze9
GeldUrlaub.cs|KommtZurueck|letzter < x.Plan|grenze9
GeldUrlaub.cs|FreiFuer|bis < f.Abreise|grenze9
GeldUrlaub.cs|MeldeAn|y.Bis < K.Heute.AddDays(-40)|grenze9
GeldUrlaub.cs|MeldeAn|j < K.Heute.Year|grenze9
GeldUrlaub.cs|LiegtKrank|KrankBezahltBis > K.Heute|grenze9
GeldUrlaub.cs|LiegtKrank|bis <= von|grenze9
GeldAusruestung.cs|Kaufe|Konto(wer) + altes < a.Zusammen|grenze9
GeldAusruestung.cs|ZuAlt|HaeltJahre|grenze9
Privatleben.cs|BekanntAls|t.Tag < ab|grenze10
Privatleben.cs|Frage|ErMag < D.Heirat.Sympathie|grenze10
Privatleben.cs|Frage|ErMag < D.Heirat.KindSympathie|grenze10
Privatleben.cs|BleibtZuhause|Juengstes(Ich) >=|grenze10
Privatleben.cs|NimmtGemeinsamesGeld|ueber <= 0|grenze10
Privatleben.cs|ZiehtMit|schulkind =|grenze10
Privatleben.cs|FaehrtLos|Z.ZuhauseBis > Tag|grenze10
Privatleben.cs|SchonDurch|EinmalInMo|grenze10
Familie.cs|Klein|geboren > K.Heute|grenze10
Familie.cs|KinderDaheim|t > ab|grenze10
Familie.cs|Babypause|l.Pause > Tag|grenze10
Familie.cs|Babypause|t > Tag && t - Tag|grenze10
GeldGeber.cs|NeuesJahr|v.Bis is { } bis && bis < K.Heute|grenze11
GeldGeber.cs|GibtDazu|betrag <= 0|grenze11
GeldBeruf.cs|VerbindeBeruf|g.GesperrtBis <= K.Heute|grenze11
GeldBeruf.cs|VerbindeBeruf|g.LerntBis > K.Heute|grenze11
GeldBeruf.cs|DarfBeruf|g.AnerkanntAb > K.Heute|grenze11
GeldEreignisse.cs|FragtBank|a.Hoechstens < betrag|grenze11
Mentor.cs|KoennteZahlen|D.MentorAnteil|grenze12
Streit.cs|Gilt|D.Rivale.Ab|grenze12
Streit.cs|BereutStreit|D.Entschuldigung.Streit|grenze12
Genehmigungen.cs|Gesperrt|s.Bis > tag.DayNumber|grenze12
Genehmigungen.cs|DarfErLos|AddDays(1)|grenze12
GeldGeber.cs|Frei|jahr <= K.Heute.Year|grenze12
PlanungSpieler.cs|Vorschlaege|Alter(wer) < 15|grenze13
PlanungSpieler.cs|Plane|t.Ab < K.Heute|grenze13
PlanungSpieler.cs|Antwortfrist||grenze13
Einladen.cs|LeiterHat|>= m|grenze13
Staat.cs|Beste|Alter(w) >= 18|grenze13
Familie.cs|Passt||grenze14
Familie.cs|GemeinsamMoeglich||grenze14
Familie.cs|NurNochSchwanger||grenze14
Privatleben.cs|LiestZeitung|x.Tag < Tag - 120|grenze14
Privatleben.cs|WiederZuhause|Tag - 365|grenze14
Vereinsziele.cs|Vormerken|los > K.Heute|grenze15
PlanungSaison.cs|Notiere|frist > HeuteNr|grenze16
PlanungSaison.cs|Zurueckgelegt||grenze16
PlanungSaison.cs|Spaeter|p.Verschoben == 0|grenze16
PlanungSaison.cs|Eigenes||grenze16
Genehmigungen.cs|Spaetestens||grenze16
LeuteGesundheit.cs|KrankBis|KrankBis > Tag|grenze17
LeuteGesundheit.cs|Verletze|bis <= K.Heute|grenze17
LeuteGesundheit.cs|KoerperFuerTour|> 32|grenze17
GeldJahresfrage.cs|Rat|< 18 or > 65|grenze17
GeldGeber.cs|NeuesJahr|talente_schluss|grenze17
GeldEreignisse.cs|MerkeKnapp||grenze17
GeldEreignisse.cs|BuchWirdKnapp|AddMonths(7)|grenze17
Beben.cs|LetztesStarkes||grenze18
Mentor.cs|Sucht|Alter(wer) is|grenze18
Zuhause.cs|VersprichtReise||grenze18
LeuteKinder.cs|MerkeKind|tag < K.Heute|grenze18
Tricks.cs|Redet||grenze18
Privatdaten.cs|VieleTote||grenze19
Privatdaten.cs|Weltberuehmt||grenze19
Privatdaten.cs|BrauchtKeineHochzeit||grenze19
GeldregelnGeber.cs|Passt|talente_schluss|grenze19
GeldregelnGeber.cs|Passt|jahr >= 1980|grenze19
Jahreszeiten.cs|Winterbegehung||grenze19
Angaben.cs|Leer||grenze19
PlanungMitkommen.cs|NimmtEigenesTeam|< 180|grenze19
PlanungsregelnZahlen.cs|FaehrtHin||grenze19
Bekannte.cs|HoertAufDenSpieler||grenze19
LeuteFrauen.cs|NimmtFrauMit|punkte >= braucht|grenze19
GeldGeber.cs|GibtDazu|betrag <= 0|grenze20
ZeitthemaReisen.cs|public|a.Preis <= konto|grenze20'''
nach = [z.split('|') for z in N.splitlines()]
# Ab grenze21 je Zeile eingetragen: Datei, Zeilennummer, Probe
Z = {}
for teil in '''Privatleben.cs|grenze21|137 170 212 223 400 412 414 434 439 518 519 574 584 595
Privatleben.cs|grenze22|229 230 306 325 495 511 548 614 622 678 707
PlanungSaison.cs|grenze23|38 40 63 72 77 85
PlanungSaison.cs|grenze24|98 99 120 148 161 194 210 235 245 253 254 269 308 322 346 348
PlanungSaison.cs|grenze25|122 283 284
PlanungMitkommen.cs|grenze26|47 101 103 137 144 153 154 165 172
PlanungMitkommen.cs|grenze27|27 107 111 112 115 142
PlanungRoute.cs|grenze29|122 134 143 191 194 202 207 210 211 219 225 232 233
PlanungSpieler.cs|grenze30|14 18 22 66 91 92 121 125 142
Vereinsziele.cs|grenze31|61 62 78 109 121
Genehmigungen.cs|grenze31|71 121 142 149 170 181
Einladen.cs|grenze32|54 58 101 147 155
Staat.cs|grenze32|15 29 128 129
Einladen.cs|grenze33|121
Aufstellung.cs|grenze33|55
Fristen.cs|grenze33|18 19 24
Beben.cs|grenze33|79 95
Heimlich.cs|grenze33|23 31 87
Genehmigungsregeln.cs|grenze33|103
Vereine.cs|grenze33|84 90
Firmen.cs|grenze33|45
GeldJahresfrage.cs|grenze34|65 73 133 137 140 142
GeldAusruestung.cs|grenze34|84 88 176 262 263 289
Geldregeln.cs|grenze35|127 144 222
GeldregelnHaushalt.cs|grenze35|139
GeldregelnAusruestung.cs|grenze35|50
Geldtexte.cs|grenze35|56
GeldregelnGeber.cs|grenze35|108
GeldKredit.cs|grenze35|83
GeldMedien.cs|grenze35|123
GeldBeruf.cs|grenze35|188 234
GeldKonto.cs|grenze35|95 126
GeldHaushalt.cs|grenze35|318 359
GeldGeber.cs|grenze36|169 384 411 414
GeldFahrt.cs|grenze36|68 134 148 218
GeldEreignisse.cs|grenze36|26 63 88 102
GeldStiftung.cs|grenze36|122 133
Leiter.cs|grenze36|32 33 62
Mentor.cs|grenze37|24
Privatdaten.cs|grenze37|231
Tricks.cs|grenze37|36
Glaube.cs|grenze37|42 44
RuhmVermarktung.cs|grenze37|100 346
Leuteregeln.cs|grenze37|146 147
Reiseregeln.cs|grenze37|83 189
RuhmChronik.cs|grenze37|121
Kinderregie.cs|grenze37|33
Etappenblatt.cs|grenze37|75
Denkstand.cs|grenze37|61
Angaben.cs|grenze37|36
LeuteGesundheit.cs|grenze37|97
LeuteFrauen.cs|grenze37|24 44
Zuhause.cs|grenze38|133 167 197 279 297
Mentor.cs|grenze38|130 131 237
NachDerTour.cs|grenze38|124 126
Bekannte.cs|grenze38|29
Beben.cs|grenze38|63
Familie.cs|grenze38|83
Tricks.cs|grenze38|217
ZeitthemaReisen.cs|grenze38|85 102 105
ZeitthemaGefahr.cs|grenze38|24 62
RuhmWertung.cs|grenze39|106 108 111 114 118
LeuteKinder.cs|grenze39|90 107 112 114 125
RuhmTouren.cs|grenze40|159 166
ZeitthemaGeschichte.cs|grenze40|25
RuhmRueckblick.cs|grenze40|44
RuhmPrivat.cs|grenze40|40
RuhmEreignisse.cs|grenze40|108
RuhmEhrung.cs|grenze40|27
LeuteLernen.cs|grenze40|123
Fernlauf.cs|grenze40|35 63 71 79 157
PlanungZiele.cs|grenze28|58 66 69 71 96 97 100 109 177 231 260 263 270 293 318 384'''.splitlines():
    d, probe, nr = teil.split('|')
    for n in nr.split(): Z[(d, n)] = probe
# Zeilen mit Fund
F = {('PlanungMitkommen.cs', '26'): 'Fund 19, Probe grenze26b'}
KEIN = {('Mentor.cs', '32'): 'von Hand gelesen: legt nur eine Liste an, keine Schwelle', ('Leuteregeln.cs', '162'): 'von Hand gelesen: legt nur eine Liste an, keine Schwelle'}
# Bei Geld und Verboten offen geblieben, mit Grund
OFFEN = {('ZeitthemaBerg.cs', '150'): 'braucht eine große fremde Expedition auf der Karte des Spielers, nicht nachgestellt',
         ('Fernblick.cs', '236'): 'Schwelle wählt nur den Speicherplatz in der Sichtrechnung, nicht nachgestellt'}
benutzt = collections.Counter()
out = []
for r in rows:
    klasse, art, datei, zeile, methode, code = r
    if klasse != 'Tor': urteil, grund = 'kein Tor', klasse[10:]
    else:
        treffer = [n for n in nach if datei.endswith('/' + n[0]) and methode == n[1] and n[2] in code]
        z = next((v for (d, n), v in Z.items() if datei.endswith('/' + d) and n == zeile), None)
        f = next((v for (d, n), v in F.items() if datei.endswith('/' + d) and n == zeile), None)
        if (datei.rsplit('/', 1)[-1], zeile) in KEIN: urteil, grund = 'kein Tor', KEIN[(datei.rsplit('/', 1)[-1], zeile)]
        elif f: urteil, grund = 'Fund', f
        elif z: urteil, grund = 'stimmt', 'Probe ' + z
        elif treffer: urteil, grund = 'stimmt', 'Probe ' + treffer[0][3]; benutzt[(treffer[0][0], treffer[0][1], treffer[0][2])] += 1
        elif art in ('Geld', 'Tor'): urteil, grund = 'nicht geprüft', OFFEN[(datei.rsplit('/', 1)[-1], zeile)]
        else: urteil, grund = 'nicht geprüft, gestrichen', 'Kürzung durch den Auftraggeber am 1.1.2027, nicht nachgerechnet und nicht einzeln gelesen'
    out.append((urteil, art, datei, zeile, methode, grund, code))
pathlib.Path('spiel/redwm/f/liste3/ergebnis.tsv').write_text(''.join('\t'.join(o) + '\n' for o in out))
print(collections.Counter(o[0] for o in out))
print(collections.Counter((o[1], o[0]) for o in out))
print('Proben ohne Zeile:', [(n[0], n[1], n[2]) for n in nach if not benutzt[(n[0], n[1], n[2])]])
