using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Planung;

// Mitkommen und absagen (WM3.4: P84, P149, P233, P235, P247, P298)
public sealed partial class Planungsthema
{
    private void VerbindeMitkommen() => K.Fragen.BeiAntwort("planung/mitkommen", (f, wahl) => { int i = f.Angabe.LastIndexOf('|'); if (wahl == 0 && K.Fahrten.Finde((int)f.Zahl) is { Stand: Fahrtstand.Geplant } neu && !neu.Leute.Contains(K.Spieler)) MachtFrei(neu.Abreise, neu.Rueckkehr); Antworte(K.Spieler, f.Von, f.Angabe[..i], f.Angabe[(i + 1)..], f.Zahl, new Zusage(wahl == 0, wahl == 0 ? Neingrund.Keiner : Neingrund.AnderePlaene)); });

    // ---- Wann einer Ja sagt (P298) ---------------------------------------------------------------------------------------------------------------

    public Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis) { var m = WasSagtEr(wer, fragt, ziel, "", von, bis, K.Regeln.Fahrtart(ziel), R.Finde(ziel) is { Expedition: true } ? R.ExpeditionLeute : R.TourLeute, true); return new Zusage(m.Ja, m.Nein); }

    public Mitkommer WasSagtEr(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, int zahlt = -1) => WasSagtEr(wer, fragt, ziel, route, von, bis, K.Regeln.Fahrtart(ziel), R.Finde(ziel) is { } b ? Soll(b) : R.TourLeute, true, null, zahlt);
    public IReadOnlyList<int> WenFragen(int leiter, string ziel, string route, DateOnly von, DateOnly bis, int hoechstens = 30)
    {
        if (R.Finde(ziel) is not { } b) return Array.Empty<int>(); var r = Route(ziel, route) ?? LeichtesteRoute(ziel); return Fragbare(leiter, ziel).Where(x => GutGenug(leiter, x, b, r) && K.Fahrten.Frei(x, von, bis)).Take(hoechstens).ToArray();
    }

    /// <summary>Dieselbe Logik wie bei eigenen Projekten: Geht es überhaupt? Will er? Traut er sich? Und mit wem?</summary>
    /// <param name="kalender">Auch schauen, ob er in dieser Zeit frei ist. Beim Weiterziehen und beim besseren Angebot ist das schon geklärt.</param>
    private Mitkommer WasSagtEr(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, Fahrtart art, int leute, bool kalender, Aufstellung? plan = null, int zahlt = -1, bool heimlich = false)
    {
        Mitkommer Nein(Neingrund g) => new(wer, false, g, Jagrund.Keiner); if (K.Bestand.Lebt(wer) && _kopf.ContainsKey(wer) && !K.Ruhm.PlantNochNeues(wer)) return Nein(Neingrund.Aufgehoert); if (!_kopf.TryGetValue(wer, out var k) || !K.Bestand.Lebt(wer) || !Klettert(wer)) return Nein(Neingrund.MachtErNie); var b = R.Berg(ziel); var w = Wesen(wer);
        // 1. Geht es überhaupt?
        // Wer gerade ein kleines Kind hat, klettert auch nicht, ist aber nicht krank (REDWM 37)
        if (K.Beziehungen.Babypause(wer) is { } klein && klein > von) return Nein(Neingrund.Babypause); if (K.Leute.KrankBis(wer) is { } krank ? krank > von : !K.Leute.KannKlettern(wer) && K.Beziehungen.Babypause(wer) is null) return Nein(Neingrund.Verletzt); if (heimlich ? !K.Expeditionen.WuerdeHeimlich(wer, ziel, von) : !Darf(wer, b, von)) return Nein(heimlich ? Neingrund.MachtErNie : Neingrund.DarfNicht); if (!K.Expeditionen.PassKlappt(wer, fragt, ziel, von) || K.Expeditionen.StaatPlant(wer) && Wer(fragt).Land != Wer(wer).Land) return Nein(Neingrund.DarfNicht); if (kalender && !K.Fahrten.Frei(wer, von, bis)) return Nein(Neingrund.AnderePlaene);
        if (K.Zeit.Sicherheit(ziel, von) == Unsicherheit.Krieg && !Mutig(w)) return Nein(Neingrund.Kriegsgebiet); if (K.Beziehungen.Vertrauen(wer, fragt) < R.VertrauenAb) return Nein(Neingrund.MagIhnNicht); bool winter = Winter(b, von.AddDays(5)); if (winter && R.Hat(w, "nie winter")) return Nein(Neingrund.MachtErNie);
        // 2. Will er es, und traut er sich? Hier zählt, was ihm der Berg bedeutet, was er mag und wer fragt
        var r = Route(ziel, route) ?? LeichtesteRoute(ziel); if (r is { Bigwall: true } && R.Hat(w, "nie bigwall")) return Nein(Neingrund.MachtErNie); var kraft = Kraefte(wer); double luft = b.Abenteuer ? LuftAbenteuer(wer, b) : r is null ? 1 : Luft(kraft, b, r.Route); if (luft <= -R.ZuSchwerAb) return Nein(Neingrund.ZuSchwer); var gewicht = Gewicht(wer, ziel, route);
        // Als zweiter Mann reicht es, höchstens zwei Punkte schlechter zu sein als die schwerste Stelle, der andere steigt ja vor
        double gefahr = b.Abenteuer ? GefahrAbenteuer(wer, b, von) : R.Gefahr(Math.Max(luft, -1), b.Hoehe, kraft.Hoehe, r is { Route.Bekannt: false }, r?.Route.Gefahr ?? 0, winter, false, false); bool fuerTraum = k.Traum is { } t && b.Expedition && R.Ziel(t.Nr).Hoehe >= 7000 && k.Hoch < b.Hoehe, mag = b.Abenteuer ? MagAbenteuer(wer, w) : PasstZuIhm(wer, k, b, r) > 0 && Planungsregeln.Zahl(Mag(b, r) & w) > 0;      // eine fremde Art zählt als etwas, das er nicht mag (P350)
        var (nein, grund, dafuer) = R.Antwort(z => b.Abenteuer ? GrenzeAbenteuer(wer, w, z) : Grenze(wer, w, z, r is { Route.Bekannt: false }), mag, gefahr, 100, K.Beziehungen.Sympathie(wer, fragt), gewicht, luft, art == Fahrtart.Expedition, fuerTraum); if (nein != Neingrund.Keiner) return Nein(nein);
        // 3. Zeit, Familie und Geld
        if (!DarfFehlen(wer, von, bis.AddDays(-1), dafuer)) return Nein(K.Beziehungen.WasSagtDieFamilie(wer, ziel, von, bis) is Familienantwort.Streit or Familienantwort.Ungern ? Neingrund.Familie : Neingrund.KeineZeit); int tage = Math.Max(1, Tag(bis) - Tag(von) - 2 * K.Zeit.Reise(wer, ziel, von).TageHin); return Geld(wer, ziel, art, leute, von, tage, dafuer == Zielgewicht.Traum, 0, null, plan, zahlt).Ja ? new Mitkommer(wer, true, Neingrund.Keiner, grund) : Nein(Neingrund.KeinGeld);
    }

    public void Frage(int wer, int fragt, string ziel, DateOnly von, DateOnly bis, string antwort, long zahl)
    {
        var f = K.Fahrten.Finde((int)zahl); string route = f is not null && f.Ziel == ziel ? f.Route : ""; var art = f?.Art ?? K.Regeln.Fahrtart(ziel); int leute = Math.Max(2, f?.Leute.Count ?? 2); var m = WasSagtEr(wer, fragt, ziel, route, von, bis, art, leute, true);
        // Er hat schon etwas vor. Ist das Neue wirklich größer, überlegt er es sich noch einmal (P227)
        if (m.Nein == Neingrund.AnderePlaene) m = TrotzPlan(wer, fragt, ziel, route, von, bis, art, leute);
        if (!SelbstDran(wer) || m.Nein is Neingrund.Verletzt or Neingrund.Babypause or Neingrund.Aufgehoert or Neingrund.DarfNicht || m.Nein == Neingrund.AnderePlaene && ImWeg(wer, von, bis) is null) { Antworte(wer, fragt, ziel, antwort, zahl, new Zusage(m.Ja, m.Nein)); return; } FrageSpieler(wer, fragt, ziel, route, von, bis, art, leute, antwort, zahl, m);
    }

    /// <summary>Was er dafür absagen müsste. Nichts, wenn er da schon unterwegs ist, denn von dort springt keiner ab.</summary>
    private Fahrt[]? ImWeg(int wer, DateOnly von, DateOnly bis) { var l = K.Fahrten.Von(wer).Where(x => x.Abreise < bis && von < x.Rueckkehr).ToArray(); return l.All(x => x.Stand == Fahrtstand.Geplant) ? l : null; }
    public IReadOnlyList<Fahrt>? WasFaelltWeg(DateOnly von, DateOnly bis) => ImWeg(K.Spieler, von, bis);
    /// <summary>Er hat schon etwas vor. Andere sagen das Alte ab, wenn das Neue wirklich größer ist (P227). Der Spieler sagt nichts ab, seine Figur sagt nur, was sie täte.</summary>
    private Mitkommer TrotzPlan(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, Fahrtart art, int leute, List<(int Wer, Fahrt Alt)>? spaeter = null)
    {
        var nein = new Mitkommer(wer, false, Neingrund.AnderePlaene, Jagrund.Keiner); if (ImWeg(wer, von, bis) is not { Length: 1 } alt || WasSagtEr(wer, fragt, ziel, route, von, bis, art, leute, false) is not { Ja: true } ja) return nein;
        var a = BesseresAngebot(wer, alt[0], ziel, route, Braucht(wer, ziel, art, leute, von, Math.Max(1, Tag(bis) - Tag(von))), bis); if (SelbstDran(wer)) return a is Angebotsantwort.Wechselt or Angebotsantwort.Beides ? ja : nein; if (a == Angebotsantwort.Beides && GehtBeides(wer, alt[0], bis) is { } neu) { _rueckt[(wer, alt[0].Nr)] = neu; if (spaeter is null) SpringtAb(wer, alt[0]); else spaeter.Add((wer, alt[0])); return ja; }
        if (a == Angebotsantwort.Wechselt) { if (spaeter is null) SpringtAb(wer, alt[0]); else spaeter.Add((wer, alt[0])); return ja; } if (a == Angebotsantwort.BleibtWortGegeben) K.Beziehungen.HaeltWort(wer, alt[0].Leiter, true, alt[0].Nr); return nein;
    }
    public bool HaetteZeit(int wer, DateOnly von, DateOnly bis) => DarfFehlen(wer, von, bis.AddDays(-1), Zielgewicht.Gross);      // was ihm an Lohn entgeht, ist im Preis drin
    public Fahrt? LiesseFallen(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, int leute) { var l = new List<(int Wer, Fahrt Alt)>(); return TrotzPlan(wer, fragt, ziel, route, von, bis, K.Regeln.Fahrtart(ziel), leute, l).Ja && l.Count > 0 ? l[0].Alt : null; }
    public void LaesstFallen(int wer, Fahrt alt) { if (alt.Stand == Fahrtstand.Geplant) SpringtAb(wer, alt); }
    /// <summary>Der Spieler hat zugesagt, obwohl er da schon etwas vorhatte. Das Alte sagt er damit ab.</summary>
    public void MachtFrei(DateOnly von, DateOnly bis) { foreach (var f in ImWeg(K.Spieler, von, bis) ?? Array.Empty<Fahrt>()) if (f.Stand == Fahrtstand.Geplant) SpringtAb(K.Spieler, f); }

    private void Antworte(int wer, int fragt, string ziel, string antwort, long zahl, Zusage z) { if (antwort == "expeditionen/antwort" && z.Ja && SelbstDran(fragt) && K.Fahrten.Finde((int)zahl) is { } f) { K.Vormerkliste.Merke(K.Heute.AddDays(Antwortet(f.Art, f.Abreise, f.Rueckkehr, fragt, wer)), antwort, wer, zahl, "ja"); K.Vormerkliste.Merke(K.Heute.AddDays(Antwortet(f.Art, f.Abreise, f.Rueckkehr, fragt, wer)), ZusageArt, wer, zahl); Melde(new Zugesagt(wer, fragt, ziel)); return; } K.Vormerkliste.Merke(K.Heute, antwort, wer, zahl, z.Ja ? "ja" : "nein"); if (antwort == "expeditionen/antwort") SagtObErMitkommt(fragt, wer, ziel, new Mitkommer(wer, z.Ja, z.Grund, Jagrund.Keiner)); Melde(z.Ja ? new Zugesagt(wer, fragt, ziel) : new Abgesagt(wer, fragt, ziel, z.Grund)); }

    /// <summary>Wer ohne guten Grund abspringt, bricht sein Wort, mehr als drei Monate vorher nur halb (P84). Was das für die Beziehung heißt, trägt das Thema Beziehungen ein.</summary>
    private readonly Dictionary<(int Wer, int Fahrt), DateOnly> _rueckt = new();      // gilt nur bis zur Entscheidung im selben Schritt und wird deshalb nie gespeichert
    private void SpringtAb(int wer, Fahrt f) { if (_rueckt.Remove((wer, f.Nr), out var spaeter) && spaeter > f.Abreise && K.Fahrten.Verschiebe(f, spaeter).Count == 0) return; int leiter = f.Leiter; double mal = R.WortMal(Tag(f.Abreise) - HeuteNr); if (leiter != wer) Melde(new WortGebrochen(wer, leiter, f.Nr, mal)); K.Fahrten.Heraus(f, wer, Ausfallgrund.Abgesagt); }

    // ---- Die Leute zusammenbekommen (P84, P149, P243, P274) --------------------------------------------------------------------------------------------

    /// <summary>Wen er fragt: zuerst den Menschen, mit dem er zusammen ist, dann seinen festen Seilpartner, dann die, die er am liebsten mag, dann Freunde von Freunden, wenn er denen vertraut. Mit genug Ansehen hören auch Fremde aus dem eigenen Land zu.</summary>
    private IEnumerable<int> Fragbare(int wer, string ziel = "")
    {
        int zuerst = _kopf.TryGetValue(wer, out var kopf) ? kopf.Zuerst : 0; var schon = new HashSet<int> { wer }; var l = K.Beziehungen.Bekannte(wer).OrderByDescending(x => (zuerst == x ? 4000 : 0) + (K.Beziehungen.PartnerNummer(wer) == x ? 2000 : 0) + (K.Kern.Seilpartner.Fest(wer, x) || K.Leute.PartnerAmAnfang(wer) == x ? 1000 : 0) + 0).ThenByDescending(x => K.Leute.Charakterpunkte(wer, x)).ThenByDescending(x => K.Beziehungen.Sympathie(wer, x)).ThenBy(x => x).ToArray(); foreach (int x in l) if (schon.Add(x)) yield return x;
        foreach (int x in l.OrderByDescending(x => K.Beziehungen.Sympathie(wer, x)).ThenBy(x => x).Take(5)) if (K.Beziehungen.Vertrauen(x, wer) >= 50) foreach (int y in K.Beziehungen.Bekannte(x).OrderByDescending(y => K.Beziehungen.Sympathie(x, y)).ThenBy(y => y).Take(5).OrderByDescending(y => K.Leute.Charakterpunkte(wer, y))) if (schon.Add(y) && ErreichbarTrotzMauer(wer, y)) yield return y;
        // Wer eine Genehmigung hat, bekommt Post von Leuten, die dorthin wollen und es nicht selbst leiten können (P235)
        if (_sucht.TryGetValue(ziel, out var s)) foreach (int y in s.ToArray()) if (schon.Add(y) && ErreichbarTrotzMauer(wer, y)) yield return y;
        double gehoer = K.Ruhm.Gehoer(wer); if (gehoer < 300) yield break; string land = Wer(wer).Land; if (_landsleute.GetValueOrDefault(land) is { Count: > 0 } zufall) for (int i = 0; i < 4; i++) { int y = zufall[(int)Wuerfel.RandRange(zufall.Count)]; if (K.Bestand.Lebt(y) && schon.Add(y) && HoertZu(y, gehoer, true)) yield return y; }
        // Ab Ansehen 1.000 auch im Ausland alle unter 3.000, ab 3.000 jeder (P84)
        if (gehoer < 1000) yield break; for (int i = 0; i < 4; i++) { int y = Irgendwer(); if (y > 0 && schon.Add(y) && ErreichbarTrotzMauer(wer, y) && HoertZu(y, gehoer, Wer(y).Land == land)) yield return y; }
    }
    private bool HoertZu(int fremder, double gehoer, bool land) { if (gehoer >= 3000) return true; double a = K.Ruhm.Ansehen(fremder); return gehoer >= 1000 && (land || a < 3000) || gehoer >= 300 && land && a < 1000; }
    /// <summary>Irgendjemand auf der Welt, 0 wenn es keinen gibt.</summary>
    private int Irgendwer()
    {
        int n = 0; foreach (var l in _landsleute.Values) n += l.Count; if (n == 0) return 0; int i = (int)Wuerfel.RandRange(n); foreach (var land in _landsleute.OrderBy(x => x.Key, StringComparer.Ordinal)) { if (i < land.Value.Count) return land.Value[i] is var y && K.Bestand.Lebt(y) ? y : 0; i -= land.Value.Count; } return 0;
    }
    /// <summary>Kletterer aus der Sowjetunion und China erreicht bis 1989 niemand von außen (P83).</summary>
    private bool ErreichbarTrotzMauer(int a, int b) => Wer(a).Land == Wer(b).Land || !Startregeln.Staatskader(Wer(b).Land, K.Heute.Year) && !Startregeln.Staatskader(Wer(a).Land, K.Heute.Year);
    /// <summary>Alle Lebenden je Land, nach ihrer Nummer.</summary>
    private readonly Dictionary<string, List<int>> _landsleute = new(StringComparer.Ordinal);
    private void Landsmann(int wer) { string land = Wer(wer).Land; if (!_landsleute.TryGetValue(land, out var l)) _landsleute[land] = l = new(); int i = l.BinarySearch(wer); if (i < 0) l.Insert(~i, wer); }

    /// <summary>Wie gut ein anderer ist, weiß man nur ungefähr, je besser man ihn kennt, desto genauer (P240). Mentor und Schützling kennen sich genau.</summary>
    private Kraft Geschaetzt(int wer, int wen) => wer == wen || K.Beziehungen.Mentoren(wer).Contains(wen) || K.Beziehungen.Schuetzlinge(wer).Contains(wen) ? Kraefte(wen) : K.Beziehungen.Schaetzt(wer, wen, Faehigkeit.Fels).Mitte is var fels && K.Beziehungen.Schaetzt(wer, wen, Faehigkeit.Eis).Mitte is var eis ? new(fels, eis, K.Beziehungen.Schaetzt(wer, wen, Faehigkeit.Hoehe).Mitte, fels, eis) : default;
    /// <summary>Ist er für diese Tour gut genug? Zu zweit muss er mithalten, auf einer Expedition reicht es, die Höhe zu vertragen.</summary>
    private bool GutGenug(int fragt, int wer, Bergblick b, Routenblick? r) { if (!Klettert(wer) || !K.Leute.KannKlettern(wer)) return false; if (b.Abenteuer) return LuftAbenteuer(wer, b) >= -R.FesteSchritteFehlen; var k = Geschaetzt(fragt, wer); return (r is null || Luft(k, r.Route) >= (b.Expedition ? -2 : -1)) && Hoehenluft(k, b) >= -1; }

    /// <summary>
    /// Der Leiter fragt die Leute, und wenn genug zusagen, steht die Fahrt. Gibt nein, wenn er das Team nicht zusammenbekommt.
    /// </summary>
    private bool Trommle(int wer, Denkstand k, Planstand p)
    {
        var b = R.Berg(p.Ziel); var art = Art(b); var r = Route(p.Ziel, p.Route); var ab = Datum(p.Ab); string linie = p.Route; if (p.Art == Vorhabenart.Erkundung && r is { Route.Bekannt: false }) (r, linie) = (null, "");      // die neue Linie sehen sie sich nur an, klettern muss sie dafür keiner können
        var plan = PlanFuer(wer, p); int soll = Math.Min(plan?.Kletterer ?? Soll(b), K.Expeditionen.HoechstensLeute(wer, p.Ziel, ab)); var abgemacht = new Dictionary<int, Absprache>(); var reise = K.Zeit.Reise(wer, p.Ziel, ab); var bis = ab.AddDays(reise.TageHin + p.Tage + reise.TageZurueck); bool allein = WillAllein(wer, k, p); var team = new List<int> { wer }; int gefragt = 0; bool spieler = false, nurFrauen = NurFrauen(wer, k, p); var alte = new List<int>(); var wechsel = new List<(int Wer, Fahrt Alt)>();
        if (!allein) foreach (int x in Fragbare(wer, p.Ziel))
        {
            if (team.Count >= soll || gefragt >= R.GefragtHoechstens && !b.Expedition) break;      // für eine Expedition geht jeder seine ganze Liste durch (P84)
            if (nurFrauen && !Wer(x).Frau || !GutGenug(wer, x, b, r)) continue; bool frei = K.Fahrten.Frei(x, ab, bis);
            // Wer schon etwas vorhat, wird nur für etwas Großes gefragt (P227). Die eigene Figur entscheidet das selbst
            if (!frei && (p.Gewicht < Zielgewicht.Gross && !SelbstDran(x) || ImWeg(x, ab, bis) is null)) continue; if (K.Leute.NimmtFrauMit(wer, x, b.Expedition, team.Any(t => R.Hat(Wesen(t), "feminist"))) == Frauenantwort.Nein) { K.Leute.FrauAbgelehnt(wer, x, team); continue; } gefragt++; if (b.Expedition && K.Ruhm.Stand(x) == Karrierestand.Halbrente) alte.Add(x);
            if (x == k.Zuerst) k.Zuerst = 0; if (SelbstDran(x)) { spieler = true; continue; } var m = frei ? WasSagtEr(x, wer, p.Ziel, linie, ab, bis, art, soll, false, plan, -1, p.Heimlich) : TrotzPlan(x, wer, p.Ziel, linie, ab, bis, art, soll, wechsel); if (!m.Ja)
            {
                // Vielleicht kommt er mit einem besseren Angebot: umsonst, oder als Pro, wenn es ohne ihn nicht geht (P233, P234)
                if (!b.Expedition || !frei || K.Expeditionen.BesseresAngebot(wer, x, p.Ziel, p.Route, ab, bis, m.Nein, team.Count < Mindestens(b, p) && gefragt > R.GefragtHoechstens / 2) is not { } besser) { Melde(new Abgesagt(x, wer, p.Ziel, m.Nein)); continue; } abgemacht[x] = besser;
            }
            team.Add(x); Melde(new Zugesagt(x, wer, p.Ziel));
        }
        if (team.Count < Mindestens(b, p) && !allein) { if (spieler && team.Count == 1 && !b.Expedition) { FrageObZweiter(wer, p, ab, bis); return true; } return false; }
        if (team.Count > 1 && !b.Expedition && r is not null && team.Max(t => Luft(Geschaetzt(wer, t), r.Route)) < R.ProjektLuftAb) return false;
        // Abgesprungen wird erst, wenn das Team steht
        foreach (var (x, alt) in wechsel) if (alt.Stand == Fahrtstand.Geplant) SpringtAb(x, alt); if (K.Fahrten.Plane(new Fahrtplan(Kennung, art, p.Ziel, p.Route, wer, team, ab, p.Tage) { Stil = StilFuer(wer, k, p, team.Count) }) is not { Fahrt: { } f }) return false;
        p.Fahrt = f.Nr; if (plan is not null) K.Expeditionen.Stelle(f.Nr, plan, abgemacht); if (p.Heimlich) K.Expeditionen.GehHeimlich(f.Nr); if (f.Stand != Fahrtstand.Geplant) return true; Notiere(f, p.Nr, p.Art, p.Verschoben); Beitraege(f); foreach (int x in alte) Melde(new Eingeladen(x, wer, f.Nr)); if (spieler && K.SpielerLebt && f.Leute.Count < (b.Expedition ? soll : 4) && Tag(ab) > HeuteNr + 1) { if (b.Expedition) K.Expeditionen.LadeEin(f.Nr, K.Spieler); else Frage(K.Spieler, wer, p.Ziel, ab, f.Rueckkehr, "planung/dazu", f.Nr); } return true;
    }
    /// <summary>Eine Expedition nur mit Frauen (P274): weil sie davon träumt oder weil ein Leiter sie abgelehnt hat.</summary>
    private bool NurFrauen(int wer, Denkstand k, Planstand p) => p.Art == Vorhabenart.Traum && k.Traum is { } t && (R.Ziel(t.Nr).Suche.Wie & Zielart.Frauenteam) != 0 || R.Berg(p.Ziel).Expedition && K.Leute.WillFrauenexpedition(wer);
    private int Mindestens(Bergblick b, Planstand p) => p.Art == Vorhabenart.Erkundung ? 2 : b.Expedition ? b.Hoehe >= 7000 ? 4 : 3 : 2;
    /// <summary>Welche seiner Ziele diese Tour erfüllen könnte, wenn sie so geklettert wird, wie das Ziel es verlangt.</summary>
    private IEnumerable<Zielsuche> ZieleDort(int wer, Denkstand k, Planstand p)
    {
        if (Route(p.Ziel, p.Route) is not { } r) yield break; var b = R.Berg(p.Ziel); foreach (var v in k.Kleine.Prepend(p.Art == Vorhabenart.Traum ? k.Traum : null).OfType<Vorsatzstand>()) { var s = R.Ziel(v.Nr).Suche; if (s.AmBerg && (v.Berg.Length == 0 || v.Berg == p.Ziel) && PasstBerg(wer, s, b) && r.Stufe >= s.StufeAb && r.Stufe <= s.StufeBis && r.Route.Fels >= s.FelsAb && r.Route.Hoehenmeter >= s.HmAb && (s.Wand.Length == 0 || s.Wand.Any(x => p.Route.Contains(x, StringComparison.Ordinal)))) yield return s; }
    }
    /// <summary>Wer sich etwas frei oder ohne Seil vorgenommen hat, klettert es auch so (Anfrage 67). Frei geht nur, wer die schwerste Stelle ohne Haken schaffen kann.</summary>
    private Kletterstil StilFuer(int wer, Denkstand k, Planstand p, int leute)
    {
        if (R.Berg(p.Ziel).Expedition || Route(p.Ziel, p.Route) is not { } r) return Kletterstil.Ueblich; var wie = Zielart.Egal; foreach (var s in ZieleDort(wer, k, p)) wie |= s.Wie; double luft = Luft(Kraefte(wer), r.Route); return leute == 1 && (wie & Zielart.OhneSeil) != 0 && luft >= 2 ? Kletterstil.OhneSeil : (wie & (Zielart.Frei | Zielart.OhneSeil)) != 0 && luft >= 0 ? Kletterstil.Frei : Kletterstil.Ueblich;
    }
    /// <summary>Allein geht nur, wer es mag und wem es nicht zu gefährlich ist, oder wenn sein Ziel genau das verlangt.</summary>
    private bool WillAllein(int wer, Denkstand k, Planstand p)
    {
        var w = Wesen(wer); if (R.Hat(w, "nie allein") || R.Berg(p.Ziel).Expedition && p.Art != Vorhabenart.Traum) return false; bool ziel = p.Art == Vorhabenart.Traum && k.Traum is { } t && (R.Ziel(t.Nr).Suche.Wie & (Zielart.Allein | Zielart.OhneSeil)) != 0 || ZieleDort(wer, k, p).Any(s => (s.Wie & (Zielart.Allein | Zielart.OhneSeil)) != 0 && (s.Wie & Zielart.Winter) == 0); if (!ziel && !R.Hat(w, "mag allein")) return false; if (Route(p.Ziel, p.Route) is not { } r) return false; var kraft = Kraefte(wer); double luft = Luft(kraft, R.Berg(p.Ziel), r.Route); return (ziel || luft >= 2) && R.Gefahr(luft, R.Berg(p.Ziel).Hoehe, kraft.Hoehe, !r.Route.Bekannt, r.Route.Gefahr, false, true, false) <= Grenze(wer, w, p.Gewicht);
    }

    /// <summary>Wer was zahlt (P149): Freunde teilen. Ein Mentor nimmt seinen Schützling umsonst mit. Rechte an der Geschichte werden vorher ausgemacht (P294).</summary>
    private void Beitraege(Fahrt f) { foreach (int w in f.Leute.ToArray()) { if (w == f.Leiter) continue; if (K.Beziehungen.Mentor(w) == f.Leiter && K.Expeditionen.Abgemacht(f.Nr, w)?.Geld is null or Beitragsart.Eingeladen) K.Geld.SetzeBeitrag(f.Nr, w, Beitragsart.Eingeladen); if (f.Art == Fahrtart.Expedition && f.Leute.Count > 2 && K.Geld.WillMehrRechte(f.Nr, w)) { if (K.Geld.VerhandeltRechte(f.Nr, w, f.Leute.All(y => y == w || Math.Max(K.Leute.Koennen(y, Faehigkeit.Fels), K.Leute.Koennen(y, Faehigkeit.Eis)) < Math.Max(K.Leute.Koennen(w, Faehigkeit.Fels), K.Leute.Koennen(w, Faehigkeit.Eis))), Gewicht(w, f.Ziel, f.Route) == Zielgewicht.Traum) is { } einig) { if (einig < K.Geld.Rechte(f.Nr)) K.Geld.SetzeRechte(f.Nr, einig); continue; } K.Fahrten.Heraus(f, w, Ausfallgrund.Abgesagt); Melde(new Abgesagt(w, f.Leiter, f.Ziel, Neingrund.KeineRechte)); if (f.Stand != Fahrtstand.Geplant) return; } } }

    /// <summary>Statt ihm kommt ein anderer mit, wenn sich einer findet, der es sich leisten kann. Sonst fahren sie ohne ihn, wenn es dann noch reicht.</summary>
    private void Ersetze(Fahrt f, int wer)
    {
        var b = R.Berg(f.Ziel); var r = Route(f.Ziel, f.Route); int tage = Tag(f.BergBis) - Tag(f.BergAb) + 1, gefragt = 0; foreach (int x in Fragbare(f.Leiter, f.Ziel)) { if (++gefragt > R.GefragtHoechstens) break; if (f.Leute.Contains(x) || SelbstDran(x) || !GutGenug(f.Leiter, x, b, r) || !K.Fahrten.Frei(x, f.Abreise, f.Rueckkehr) || !WasSagtEr(x, f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, f.Art, f.Leute.Count, false).Ja || !Rechnet(x, f, tage) || !K.Fahrten.Dazu(f, x)) continue; Teilnehmer(f); break; }
        // Bleiben ohne Ersatz zu wenige übrig, rückt lieber die ganze Fahrt ein Jahr nach hinten, dann kann er wieder dabei sein
        if (f.Leute.Count - 1 < (b.Expedition ? 3 : 2) && Verschiebe(f)) return; K.Fahrten.Heraus(f, wer, Ausfallgrund.KeinGeld);
    }

    /// <summary>
    /// Einer fällt aus. Fahren die anderen trotzdem (P247)? Der Stellvertreter übernimmt, wenn seine Führung reicht. Sind sie zu wenige, hängt es daran, wie viel eigenes Geld sonst weg wäre.
    /// </summary>
    public int? FaehrtTrotzdem(Fahrt f, int ausgefallen)
    {
        var b = R.Berg(f.Ziel); int leiter = f.Leute.Contains(f.Leiter) ? f.Leiter : f.Leute.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(); if (b.Expedition && leiter != f.Leiter && !SelbstDran(leiter) && K.Leute.Koennen(leiter, Faehigkeit.Fuehrung) < R.NoetigeFuehrung(true, false, Wesen(leiter))) return null;
        int braucht = b.Expedition ? 3 : 2; if (f.Leute.Count >= braucht) return leiter; if (SelbstDran(leiter)) return leiter; if (f.Leute.Count == 1) return _kopf.TryGetValue(leiter, out var k) && WillAllein(leiter, k, new Planstand { Nr = 0, Ziel = f.Ziel, Route = f.Route, Art = _fahrten.GetValueOrDefault(f.Nr)?.Art ?? Vorhabenart.Tour }) ? leiter : null;
        bool bezahlt = Tag(f.Abreise) - HeuteNr <= R.FristExpedition; double weg = !bezahlt ? 0 : K.Geld.Kosten(leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, Tag(f.BergBis) - Tag(f.BergAb) + 1).Posten.Where(p => p.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung or Zahlgrund.Nachschub).Sum(p => p.Betrag) / (double)f.Leute.Count; return R.FaehrtTrotzdem(weg, K.Geld.Lohn(leiter), Wesen(leiter), Lebenstraum(leiter)?.Berg == f.Ziel) ? leiter : null;
    }

    /// <summary>Der Spieler hört von einer Tour und fragt, ob er mitkann (P194). Der Leiter entscheidet wie bei allen: Es muss Platz sein, er muss gut genug sein, und er muss ihn mögen.</summary>
    public bool FragtObErMitkann(int fahrtNr)
    {
        int ich = K.Spieler; if (!K.SpielerLebt || K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant, Art: Fahrtart.Tour } f || f.Leute.Contains(ich) || !K.Beziehungen.DarfFragen(ich, f.Leiter) || !K.Fahrten.Frei(ich, f.Abreise, f.Rueckkehr)) return false;
        bool ja = f.Leute.Count < 4 && GutGenug(f.Leiter, ich, R.Berg(f.Ziel), Route(f.Ziel, f.Route)) && K.Beziehungen.Vertrauen(f.Leiter, ich) >= R.VertrauenAb && K.Beziehungen.Sympathie(f.Leiter, ich) >= 50 && K.Leute.NimmtFrauMit(f.Leiter, ich, false, false) != Frauenantwort.Nein && K.Fahrten.Dazu(f, ich); if (ja) Teilnehmer(f); return ja;
    }

    // ---- Pro und eigenes Team (P233, P235) ------------------------------------------------------------------------------------------------------------------

    public int? VerlangtAlsPro(int wer, string ziel, string route, DateOnly von, DateOnly bis) => AlsPro(wer, ziel, route, von, bis, false);
    public int? EchterPreis(int wer, string ziel, string route, DateOnly von, DateOnly bis) => AlsPro(wer, ziel, route, von, bis, true);
    private int? AlsPro(int wer, string ziel, string route, DateOnly von, DateOnly bis, bool echt)
    {
        if (!_kopf.TryGetValue(wer, out var k)) return null; var b = R.Berg(ziel); var w = Wesen(wer); var kraft = Kraefte(wer); var r = Route(ziel, route) ?? LeichtesteRoute(ziel); double luft = b.Abenteuer ? LuftAbenteuer(wer, b) : r is null ? 1 : Luft(kraft, b, r.Route), gefahr = b.Abenteuer ? GefahrAbenteuer(wer, b, von) : R.Gefahr(Math.Max(luft, -1), b.Hoehe, kraft.Hoehe, r is { Route.Bekannt: false }, r?.Route.Gefahr ?? 0, false, false, false); var g = Gewicht(wer, ziel, route); bool mag = b.Abenteuer ? MagAbenteuer(wer, w) : PasstZuIhm(wer, k, b, r) > 0 && Planungsregeln.Zahl(Mag(b, r) & w) > 0; int lust = g == Zielgewicht.Traum ? 3 : g == Zielgewicht.Gross ? 2 : mag ? 1 : 0;
        // Gefahr verkauft nur, wer Schulden hat oder für ein eigenes großes Ziel spart
        bool braucht = K.Geld.Konto(wer) < 0 || K.Geld.Haushalt(wer).Kreditrest > 0 || k.Plaene.Any(p => p.Gewicht >= Zielgewicht.Gross) || k.Traum is not null && Braucht(wer, ziel, Art(b), 6, von, 30) > K.Geld.Konto(wer); double lohn = Math.Max(K.Geld.Lohn(wer), 1), monate = Math.Max(.25, (Tag(bis) - Tag(von)) / 30.4); bool familie = K.Beziehungen.HatPartner(wer) || K.Beziehungen.Kinder(wer) > 0; return echt ? R.Preis(lohn, monate, lust, gefahr, w, braucht, familie) : R.Forderung(lohn, monate, lust, gefahr, w, braucht, familie);
    }

    /// <summary>Was hätte der Leiter davon, wenn ein eigenes Team mitläuft (P235)? Ob er ja sagt, entscheidet das Thema Expeditionen.</summary>
    public Mitlaufnutzen WasBringtEigenesTeam(int fahrtNr, int fragt, IReadOnlyList<int> leute)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f) return new(false, false, false); var r = Route(f.Ziel, f.Route) ?? LeichtesteRoute(f.Ziel); var da = leute.Where(K.Bestand.Lebt).ToArray(); long eigen = _kopf.TryGetValue(f.Leiter, out var ko) && ko.Plaene.FirstOrDefault(p => p.Fahrt == fahrtNr) is { } p0 ? p0.Nr : 0;          // was er für diese Fahrt schon zurückgelegt hat, zählt nicht doppelt
        return new(!Geld(f.Leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, Tag(f.BergBis) - Tag(f.BergAb) + 1, false, eigen).Ja, r is not null && da.Length > 0 && f.Leute.Max(x => Luft(Kraefte(x), r.Route)) < 0 && da.Max(x => Luft(Kraefte(x), r.Route)) >= 0, K.Beziehungen.Kennt(f.Leiter, fragt) && K.Beziehungen.Sympathie(f.Leiter, fragt) >= R.EigenesTeamSympathie);          // wen er nicht kennt, den kann er nicht mögen, auch wenn Fremde bei 50 anfangen
    }

    /// <summary>Wen er fragen kann (P84), für die Seiten und ohne zu würfeln: wen er kennt, Freunde von Freunden, die ihm trauen, und mit genug Ansehen auch Fremde, jeden Monat andere. Die Fremden müssen für die Tour gut genug sein.</summary>
    private IEnumerable<int> Erreichbare(int wer, Bergblick b, string ziel, string route)
    {
        var l = K.Beziehungen.Bekannte(wer); var schon = new HashSet<int>(l) { wer }; foreach (int x in l) yield return x; var r = Route(ziel, route) ?? LeichtesteRoute(ziel);
        foreach (int x in l.Where(x => K.Bestand.Lebt(x) && K.Beziehungen.Vertrauen(x, wer) >= 50).OrderByDescending(x => K.Beziehungen.Sympathie(wer, x)).ThenBy(x => x).Take(5)) foreach (int y in K.Beziehungen.Bekannte(x).OrderByDescending(y => K.Beziehungen.Sympathie(x, y)).ThenBy(y => y).Take(5)) if (Passt(y)) yield return y;
        double gehoer = K.Ruhm.Gehoer(wer); if (gehoer < 300) yield break; string land = Wer(wer).Land; var nah = _landsleute.GetValueOrDefault(land) ?? new List<int>(); foreach (int y in Jeden(nah, 1)) if (HoertZu(y, gehoer, true) && Passt(y)) yield return y;
        if (gehoer < 1000) yield break; foreach (int y in Jeden(_landsleute.Where(x => x.Key != land).OrderBy(x => x.Key, StringComparer.Ordinal).SelectMany(x => x.Value).ToList(), 2)) if (HoertZu(y, gehoer, false) && Passt(y)) yield return y;
        bool Passt(int y) => K.Bestand.Lebt(y) && !schon.Contains(y) && ErreichbarTrotzMauer(wer, y) && GutGenug(wer, y, b, r) && schon.Add(y);
        IEnumerable<int> Jeden(List<int> alle, int reihe) { if (alle.Count == 0) yield break; int von = (int)((K.Heute.Year * 12L + K.Heute.Month) * 7919 * reihe % alle.Count); for (int i = 0; i < 4; i++) yield return alle[(int)((von + (long)i * 104729) % alle.Count)]; }
    }
    public IReadOnlyList<Mitkommer> WerKaemeMit(int wer, string ziel, string route, DateOnly von, DateOnly bis) => !K.Bestand.Lebt(wer) || R.Finde(ziel) is not { } b ? Array.Empty<Mitkommer>() : Erreichbare(wer, R.Finde(ziel)!, ziel, route).Select(x => WasSagtEr(x, wer, ziel, route, von, bis, Art(b), Soll(b), true)).OrderByDescending(m => m.Ja).ThenByDescending(m => K.Beziehungen.Sympathie(m.Wer, wer)).ThenBy(m => m.Wer).ToArray();
}
