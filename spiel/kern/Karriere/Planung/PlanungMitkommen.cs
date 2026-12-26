using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Planung;

// Mitkommen und absagen (WM3.4: P84, P149, P233, P235, P247, P298)
public sealed partial class Planungsthema
{
    private void VerbindeMitkommen() => K.Fragen.BeiAntwort("planung/mitkommen", (f, wahl) => { int i = f.Angabe.LastIndexOf('|'); Antworte(K.Spieler, f.Von, f.Angabe[..i], f.Angabe[(i + 1)..], f.Zahl, new Zusage(wahl == 0, wahl == 0 ? Neingrund.Keiner : Neingrund.AnderePlaene)); });

    // ---- Wann einer Ja sagt (P298) ---------------------------------------------------------------------------------------------------------------

    public Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis) { var m = WasSagtEr(wer, fragt, ziel, "", von, bis, K.Regeln.Fahrtart(ziel), R.Finde(ziel) is { Expedition: true } ? R.ExpeditionLeute : R.TourLeute, true); return new Zusage(m.Ja, m.Nein); }

    /// <summary>Dieselbe Logik wie bei eigenen Projekten: Geht es überhaupt? Will er? Traut er sich? Und mit wem?</summary>
    /// <param name="kalender">Auch schauen, ob er in dieser Zeit frei ist. Beim Weiterziehen und beim besseren Angebot ist das schon geklärt.</param>
    private Mitkommer WasSagtEr(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, Fahrtart art, int leute, bool kalender)
    {
        Mitkommer Nein(Neingrund g) => new(wer, false, g, Jagrund.Keiner); if (!_kopf.TryGetValue(wer, out var k) || !K.Bestand.Lebt(wer) || !Klettert(wer)) return Nein(Neingrund.MachtErNie); var b = R.Berg(ziel); var w = Wesen(wer);
        // 1. Geht es überhaupt?
        if (!K.Leute.KannKlettern(wer) && !(K.Leute.KrankBis(wer) <= von)) return Nein(Neingrund.Verletzt); if (K.Ruhm.Stand(wer) == Karrierestand.Rente) return Nein(Neingrund.KeineLust); if (!Darf(wer, b, von)) return Nein(Neingrund.DarfNicht); if (kalender && !K.Fahrten.Frei(wer, von, bis)) return Nein(Neingrund.AnderePlaene);
        if (K.Zeit.Sicherheit(ziel, von) == Unsicherheit.Krieg && !Mutig(w)) return Nein(Neingrund.Kriegsgebiet); if (K.Beziehungen.Vertrauen(wer, fragt) < R.VertrauenAb) return Nein(Neingrund.MagIhnNicht); bool winter = Winter(b, von.AddDays(5)); if (winter && R.Hat(w, "nie winter")) return Nein(Neingrund.MachtErNie);
        // 2. Will er es, und traut er sich? Hier zählt, was ihm der Berg bedeutet, was er mag und wer fragt
        var r = Route(ziel, route) ?? LeichtesteRoute(ziel); if (r is { Bigwall: true } && R.Hat(w, "nie bigwall")) return Nein(Neingrund.MachtErNie); var kraft = Kraefte(wer); double luft = r is null ? 1 : Luft(kraft, b, r.Route); if (luft <= -R.ZuSchwerAb) return Nein(Neingrund.ZuSchwer); var gewicht = Gewicht(wer, ziel, route);
        // Als zweiter Mann reicht es, höchstens zwei Punkte schlechter zu sein als die schwerste Stelle, der andere steigt ja vor
        double gefahr = R.Gefahr(Math.Max(luft, -1), b.Hoehe, kraft.Hoehe, r is { Route.Bekannt: false }, r?.Route.Gefahr ?? 0, winter, false, false); bool fuerTraum = k.Traum is { } t && b.Expedition && R.Ziel(t.Nr).Hoehe >= 7000 && k.Hoch < b.Hoehe, mag = PasstZuIhm(wer, k, b, r) > 0 && Planungsregeln.Zahl(Mag(b, r) & w) > 0;      // eine fremde Art zählt als etwas, das er nicht mag (P350)
        var (nein, grund, dafuer) = R.Antwort(z => Grenze(wer, w, z, r is { Route.Bekannt: false }), mag, gefahr, 100, K.Beziehungen.Sympathie(wer, fragt), gewicht, luft, art == Fahrtart.Expedition, fuerTraum); if (nein != Neingrund.Keiner) return Nein(nein);
        // 3. Zeit, Familie und Geld
        if (K.Beziehungen.Babypause(wer) is { } pause && pause > von) return Nein(Neingrund.Familie);
        if (!DarfFehlen(wer, von, bis.AddDays(-1), dafuer)) return Nein(K.Beziehungen.WasSagtDieFamilie(wer, ziel, von, bis) is Familienantwort.Streit or Familienantwort.Ungern ? Neingrund.Familie : Neingrund.KeineZeit); int tage = Math.Max(1, Tag(bis) - Tag(von) - 2 * K.Zeit.Reise(wer, ziel, von).TageHin); return Geld(wer, ziel, art, leute, von, tage, dafuer == Zielgewicht.Traum).Ja ? new Mitkommer(wer, true, Neingrund.Keiner, grund) : Nein(Neingrund.KeinGeld);
    }

    public void Frage(int wer, int fragt, string ziel, DateOnly von, DateOnly bis, string antwort, long zahl)
    {
        var f = K.Fahrten.Finde((int)zahl); string route = f is not null && f.Ziel == ziel ? f.Route : ""; var art = f?.Art ?? K.Regeln.Fahrtart(ziel); int leute = Math.Max(2, f?.Leute.Count ?? 2); var m = WasSagtEr(wer, fragt, ziel, route, von, bis, art, leute, true);
        // Er hat schon etwas vor. Ist das Neue wirklich größer, überlegt er es sich noch einmal (P227)
        if (m.Nein == Neingrund.AnderePlaene && !SelbstDran(wer) && K.Fahrten.Laufende(wer) is null && K.Fahrten.Von(wer).Where(x => x.Abreise < bis && von < x.Rueckkehr).ToArray() is { Length: 1 } alt && WasSagtEr(wer, fragt, ziel, route, von, bis, art, leute, false) is { Ja: true } ja)
        {
            var a = BesseresAngebot(wer, alt[0], ziel, route, Braucht(wer, ziel, art, leute, von, Math.Max(1, Tag(bis) - Tag(von)))); if (a == Angebotsantwort.Wechselt) { SpringtAb(wer, alt[0]); m = ja; } else if (a == Angebotsantwort.BleibtWortGegeben) K.Beziehungen.HaeltWort(wer, alt[0].Leiter, true, alt[0].Nr);
        }
        if (!SelbstDran(wer) || m.Nein is Neingrund.Verletzt or Neingrund.AnderePlaene or Neingrund.DarfNicht) { Antworte(wer, fragt, ziel, antwort, zahl, new Zusage(m.Ja, m.Nein)); return; } FrageSpieler(wer, fragt, ziel, route, von, bis, art, leute, antwort, zahl, m);
    }

    private void Antworte(int wer, int fragt, string ziel, string antwort, long zahl, Zusage z) { K.Vormerkliste.Merke(K.Heute, antwort, wer, zahl, z.Ja ? "ja" : "nein"); Melde(z.Ja ? new Zugesagt(wer, fragt, ziel) : new Abgesagt(wer, fragt, ziel, z.Grund)); }

    /// <summary>Wer ohne guten Grund abspringt, bricht sein Wort, mehr als drei Monate vorher nur halb (P84). Was das für die Beziehung heißt, trägt das Thema Beziehungen ein.</summary>
    private void SpringtAb(int wer, Fahrt f) { int leiter = f.Leiter; double mal = R.WortMal(Tag(f.Abreise) - HeuteNr); if (leiter != wer) Melde(new WortGebrochen(wer, leiter, f.Nr, mal)); K.Fahrten.Heraus(f, wer, Ausfallgrund.Abgesagt); }

    // ---- Die Leute zusammenbekommen (P84, P149, P243, P274) --------------------------------------------------------------------------------------------

    /// <summary>Wen er fragt: zuerst den Menschen, mit dem er zusammen ist, dann seinen festen Seilpartner, dann die, die er am liebsten mag, dann Freunde von Freunden, wenn er denen vertraut. Mit genug Ansehen hören auch Fremde aus dem eigenen Land zu.</summary>
    private IEnumerable<int> Fragbare(int wer, string ziel = "")
    {
        var schon = new HashSet<int> { wer }; var l = K.Beziehungen.Bekannte(wer).OrderByDescending(x => (K.Beziehungen.PartnerNummer(wer) == x ? 2000 : 0) + (K.Kern.Seilpartner.Fest(wer, x) || K.Leute.PartnerAmAnfang(wer) == x ? 1000 : 0) + K.Beziehungen.Sympathie(wer, x)).ThenBy(x => x).ToArray(); foreach (int x in l) if (schon.Add(x)) yield return x;
        foreach (int x in l.Take(5)) if (K.Beziehungen.Vertrauen(x, wer) >= 50) foreach (int y in K.Beziehungen.Bekannte(x).OrderByDescending(y => K.Beziehungen.Sympathie(x, y)).ThenBy(y => y).Take(5)) if (schon.Add(y) && ErreichbarTrotzMauer(wer, y)) yield return y;
        // Wer eine Genehmigung hat, bekommt Post von Leuten, die dorthin wollen und es nicht selbst leiten können (P235)
        if (_sucht.TryGetValue(ziel, out var s)) foreach (int y in s.ToArray()) if (schon.Add(y) && ErreichbarTrotzMauer(wer, y)) yield return y;
        double gehoer = K.Ruhm.Gehoer(wer); if (gehoer < 300) yield break; string land = Wer(wer).Land; if (_landsleute.GetValueOrDefault(land) is not { Count: > 0 } zufall) yield break; for (int i = 0; i < 4; i++) { int y = zufall[(int)Wuerfel.RandRange(zufall.Count)]; if (K.Bestand.Lebt(y) && schon.Add(y) && K.Ruhm.Ansehen(y) < (gehoer >= 1000 ? double.MaxValue : 1000)) yield return y; }
    }
    /// <summary>Kletterer aus der Sowjetunion und China erreicht bis 1989 niemand von außen (P83).</summary>
    private bool ErreichbarTrotzMauer(int a, int b) => Wer(a).Land == Wer(b).Land || !Startregeln.Staatskader(Wer(b).Land, K.Heute.Year) && !Startregeln.Staatskader(Wer(a).Land, K.Heute.Year);
    /// <summary>Alle Lebenden je Land, nach ihrer Nummer.</summary>
    private readonly Dictionary<string, List<int>> _landsleute = new(StringComparer.Ordinal);
    private void Landsmann(int wer) { string land = Wer(wer).Land; if (!_landsleute.TryGetValue(land, out var l)) _landsleute[land] = l = new(); int i = l.BinarySearch(wer); if (i < 0) l.Insert(~i, wer); }

    /// <summary>Wie gut ein anderer ist, weiß man nur ungefähr, je besser man ihn kennt, desto genauer (P240). Mentor und Schützling kennen sich genau.</summary>
    private Kraft Geschaetzt(int wer, int wen) => wer == wen || K.Beziehungen.Mentoren(wer).Contains(wen) || K.Beziehungen.Schuetzlinge(wer).Contains(wen) ? Kraefte(wen) : new(K.Beziehungen.Schaetzt(wer, wen, Faehigkeit.Fels).Mitte, K.Beziehungen.Schaetzt(wer, wen, Faehigkeit.Eis).Mitte, K.Beziehungen.Schaetzt(wer, wen, Faehigkeit.Hoehe).Mitte);
    /// <summary>Ist er für diese Tour gut genug? Zu zweit muss er mithalten, auf einer Expedition reicht es, die Höhe zu vertragen.</summary>
    private bool GutGenug(int fragt, int wer, Bergblick b, Routenblick? r) { if (!Klettert(wer) || !K.Leute.KannKlettern(wer)) return false; var k = Geschaetzt(fragt, wer); return (r is null || Luft(k, r.Route) >= (b.Expedition ? -2 : -1)) && k.Hoehe - R.HoeheBraucht(b.Hoehe) >= -1; }

    /// <summary>
    /// Der Leiter fragt die Leute, und wenn genug zusagen, steht die Fahrt. Gibt nein, wenn er das Team nicht zusammenbekommt.
    /// </summary>
    private bool Trommle(int wer, Denkstand k, Planstand p)
    {
        var b = R.Berg(p.Ziel); var art = Art(b); var r = Route(p.Ziel, p.Route); var ab = Datum(p.Ab); int soll = Soll(b); var reise = K.Zeit.Reise(wer, p.Ziel, ab); var bis = ab.AddDays(reise.TageHin + p.Tage + reise.TageZurueck); bool allein = WillAllein(wer, k, p); var team = new List<int> { wer }; int gefragt = 0; bool spieler = false, nurFrauen = NurFrauen(wer, k, p); var alte = new List<int>();
        if (!allein) foreach (int x in Fragbare(wer, p.Ziel))
        {
            if (team.Count >= soll || gefragt >= R.GefragtHoechstens) break; if (nurFrauen && !Wer(x).Frau || !GutGenug(wer, x, b, r) || !K.Fahrten.Frei(x, ab, bis)) continue; if (K.Leute.NimmtFrauMit(wer, x, b.Expedition, team.Any(t => R.Hat(Wesen(t), "feminist"))) == Frauenantwort.Nein) { K.Leute.FrauAbgelehnt(wer, x, team); continue; } gefragt++; if (b.Expedition && K.Ruhm.Stand(x) == Karrierestand.Halbrente) alte.Add(x);
            if (SelbstDran(x)) { spieler = true; continue; } var m = WasSagtEr(x, wer, p.Ziel, p.Route, ab, bis, art, soll, false); if (!m.Ja) { Melde(new Abgesagt(x, wer, p.Ziel, m.Nein)); continue; }
            team.Add(x); Melde(new Zugesagt(x, wer, p.Ziel));
        }
        if (team.Count < Mindestens(b, p) && !allein) { if (spieler && team.Count == 1 && !b.Expedition) { FrageObZweiter(wer, p, ab, bis); return true; } return false; }
        if (team.Count > 1 && !b.Expedition && r is not null && team.Max(t => Luft(Geschaetzt(wer, t), r.Route)) < 0) return false; if (K.Fahrten.Plane(new Fahrtplan(Kennung, art, p.Ziel, p.Route, wer, team, ab, p.Tage)) is not { Fahrt: { } f }) return false;
        p.Fahrt = f.Nr; Notiere(f, p.Nr, p.Art, p.Verschoben); Beitraege(f); foreach (int x in alte) Melde(new Eingeladen(x, wer, f.Nr)); if (spieler && K.SpielerLebt && f.Leute.Count < (b.Expedition ? soll : 4) && Tag(ab) > HeuteNr + 1) Frage(K.Spieler, wer, p.Ziel, ab, f.Rueckkehr, "planung/dazu", f.Nr); return true;
    }
    /// <summary>Eine Expedition nur mit Frauen (P274): weil sie davon träumt oder weil ein Leiter sie abgelehnt hat.</summary>
    private bool NurFrauen(int wer, Denkstand k, Planstand p) => p.Art == Vorhabenart.Traum && k.Traum is { } t && (R.Ziel(t.Nr).Suche.Wie & Zielart.Frauenteam) != 0 || R.Berg(p.Ziel).Expedition && K.Leute.WillFrauenexpedition(wer);
    private int Mindestens(Bergblick b, Planstand p) => b.Expedition ? b.Hoehe >= 7000 ? 4 : 3 : 2;
    /// <summary>Allein geht nur, wer es mag und wem es nicht zu gefährlich ist, oder wenn sein Ziel genau das verlangt.</summary>
    private bool WillAllein(int wer, Denkstand k, Planstand p)
    {
        var w = Wesen(wer); if (R.Hat(w, "nie allein") || R.Berg(p.Ziel).Expedition && p.Art != Vorhabenart.Traum) return false; bool ziel = p.Art == Vorhabenart.Traum && k.Traum is { } t && (R.Ziel(t.Nr).Suche.Wie & (Zielart.Allein | Zielart.OhneSeil)) != 0; if (!ziel && !R.Hat(w, "mag allein")) return false; if (Route(p.Ziel, p.Route) is not { } r) return false; var kraft = Kraefte(wer); double luft = Luft(kraft, R.Berg(p.Ziel), r.Route); return (ziel || luft >= 2) && R.Gefahr(luft, R.Berg(p.Ziel).Hoehe, kraft.Hoehe, !r.Route.Bekannt, r.Route.Gefahr, false, true, false) <= Grenze(wer, w, p.Gewicht);
    }

    /// <summary>Wer was zahlt (P149): Freunde teilen. Ein Mentor nimmt seinen Schützling umsonst mit. Rechte an der Geschichte werden vorher ausgemacht (P294).</summary>
    private void Beitraege(Fahrt f) { foreach (int w in f.Leute.ToArray()) { if (w == f.Leiter) continue; if (K.Beziehungen.Mentor(w) == f.Leiter) K.Geld.SetzeBeitrag(f.Nr, w, Beitragsart.Eingeladen); if (f.Art == Fahrtart.Expedition && f.Leute.Count > 2 && K.Geld.VerhandeltRechte(f.Nr, w, false, Gewicht(w, f.Ziel, f.Route) == Zielgewicht.Traum) is null) { K.Fahrten.Heraus(f, w, Ausfallgrund.Abgesagt); Melde(new Abgesagt(w, f.Leiter, f.Ziel, Neingrund.KeineRechte)); if (f.Stand != Fahrtstand.Geplant) return; } } }

    /// <summary>Statt ihm kommt ein anderer mit, wenn sich einer findet, der es sich leisten kann. Sonst fahren sie ohne ihn, wenn es dann noch reicht.</summary>
    private void Ersetze(Fahrt f, int wer)
    {
        var b = R.Berg(f.Ziel); var r = Route(f.Ziel, f.Route); int tage = Tag(f.BergBis) - Tag(f.BergAb) + 1, gefragt = 0; foreach (int x in Fragbare(f.Leiter, f.Ziel)) { if (++gefragt > R.GefragtHoechstens) break; if (f.Leute.Contains(x) || SelbstDran(x) || !GutGenug(f.Leiter, x, b, r) || !K.Fahrten.Frei(x, f.Abreise, f.Rueckkehr) || !WasSagtEr(x, f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, f.Art, f.Leute.Count, false).Ja || !Rechnet(x, f, tage) || !K.Fahrten.Dazu(f, x)) continue; Teilnehmer(f); break; }
        // Bleiben ohne Ersatz zu wenige übrig, rückt lieber die ganze Fahrt ein Jahr nach hinten, dann kann er wieder dabei sein
        if (f.Leute.Count - 1 < (b.Expedition ? 3 : 2) && Verschiebe(f)) return; K.Fahrten.Heraus(f, wer, Ausfallgrund.Abgesagt);
    }

    /// <summary>
    /// Einer fällt aus. Fahren die anderen trotzdem (P247)? Der Stellvertreter übernimmt, wenn seine Führung reicht. Sind sie zu wenige, hängt es daran, wie viel eigenes Geld sonst weg wäre.
    /// </summary>
    public int? FaehrtTrotzdem(Fahrt f, int ausgefallen)
    {
        var b = R.Berg(f.Ziel); int leiter = f.Leute.Contains(f.Leiter) ? f.Leiter : f.Leute.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(); if (b.Expedition && leiter != f.Leiter && !SelbstDran(leiter) && K.Leute.Koennen(leiter, Faehigkeit.Fuehrung) < R.NoetigeFuehrung(true, false, Wesen(leiter))) return null;
        int braucht = b.Expedition ? 3 : 2; if (f.Leute.Count >= braucht) return leiter; if (SelbstDran(leiter)) return leiter; if (f.Leute.Count == 1) return _kopf.TryGetValue(leiter, out var k) && WillAllein(leiter, k, new Planstand { Nr = 0, Ziel = f.Ziel, Route = f.Route, Art = _fahrten.GetValueOrDefault(f.Nr)?.Art ?? Vorhabenart.Tour }) ? leiter : null;
        bool bezahlt = Tag(f.Abreise) - HeuteNr <= R.FristExpedition; double weg = !bezahlt ? 0 : K.Geld.Kosten(leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, Tag(f.BergBis) - Tag(f.BergAb) + 1).Posten.Where(p => p.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung).Sum(p => p.Betrag) / (double)f.Leute.Count; return R.FaehrtTrotzdem(weg, K.Geld.Lohn(leiter), Wesen(leiter), Lebenstraum(leiter)?.Berg == f.Ziel) ? leiter : null;
    }

    // ---- Pro und eigenes Team (P233, P235) ------------------------------------------------------------------------------------------------------------------

    public int? VerlangtAlsPro(int wer, string ziel, string route, DateOnly von, DateOnly bis)
    {
        if (!_kopf.TryGetValue(wer, out var k)) return null; var b = R.Berg(ziel); var w = Wesen(wer); var kraft = Kraefte(wer); var r = Route(ziel, route) ?? LeichtesteRoute(ziel); double luft = r is null ? 1 : Luft(kraft, b, r.Route), gefahr = R.Gefahr(Math.Max(luft, -1), b.Hoehe, kraft.Hoehe, r is { Route.Bekannt: false }, r?.Route.Gefahr ?? 0, false, false, false); var g = Gewicht(wer, ziel, route); bool mag = PasstZuIhm(wer, k, b, r) > 0 && Planungsregeln.Zahl(Mag(b, r) & w) > 0; int lust = g == Zielgewicht.Traum ? 3 : g == Zielgewicht.Gross ? 2 : mag ? 1 : 0;
        // Gefahr verkauft nur, wer Schulden hat oder für ein eigenes großes Ziel spart
        bool braucht = K.Geld.Konto(wer) < 0 || K.Geld.Haushalt(wer).Kreditrest > 0 || k.Plaene.Any(p => p.Gewicht >= Zielgewicht.Gross) || k.Traum is not null && Braucht(wer, ziel, Art(b), 6, von, 30) > K.Geld.Konto(wer); return R.Forderung(Math.Max(K.Geld.Lohn(wer), 1), Math.Max(.25, (Tag(bis) - Tag(von)) / 30.4), lust, gefahr, w, braucht, K.Beziehungen.HatPartner(wer) || K.Beziehungen.Kinder(wer) > 0);
    }

    public bool NimmtEigenesTeam(int fahrtNr, int wer, bool wollenDasselbeAlsErste)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f || Startregeln.Staatskader(Wer(f.Leiter).Land, K.Heute.Year) || Tag(f.Abreise) - HeuteNr < 180) return false; var w = Wesen(f.Leiter); if (wollenDasselbeAlsErste && (R.Hat(w, "wetteifernd") || R.Hat(w, "egoistisch"))) return false; if (wollenDasselbeAlsErste) return false;
        // Er muss etwas davon haben: Geld, jemanden für die schwerste Stelle, oder er mag ihn
        var r = Route(f.Ziel, f.Route) ?? LeichtesteRoute(f.Ziel); bool fehltGeld = !Geld(f.Leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, Tag(f.BergBis) - Tag(f.BergAb) + 1, false).Ja, fehltKoennen = r is not null && f.Leute.Max(x => Luft(Kraefte(x), r.Route)) < 0 && Luft(Kraefte(wer), r.Route) >= 0; return f.Leute.Count < 12 && (fehltGeld || fehltKoennen || K.Beziehungen.Sympathie(f.Leiter, wer) >= R.EigenesTeamSympathie);
    }

    public IReadOnlyList<Mitkommer> WerKaemeMit(int wer, string ziel, string route, DateOnly von, DateOnly bis) => !K.Bestand.Lebt(wer) || R.Finde(ziel) is not { } b ? Array.Empty<Mitkommer>() : K.Beziehungen.Bekannte(wer).Select(x => WasSagtEr(x, wer, ziel, route, von, bis, Art(b), Soll(b), true)).OrderByDescending(m => m.Ja).ThenByDescending(m => K.Beziehungen.Sympathie(m.Wer, wer)).ThenBy(m => m.Wer).ToArray();
}
