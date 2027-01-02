using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern;

/// <summary>Warum auf einer Linie keine Lager gehen: Es gibt keinen Platz, der Leiter hält keinen für sicher genug, oder von einem zum nächsten ist es an einem Tag zu weit.</summary>
public enum Planhindernis : byte { KeinPlatz, ZuGefaehrlich, ZuWeit }
/// <summary>Was der Rechenkern zum Leiten hält (S4.2): planen, sich einigen, eine Expedition Tag für Tag.</summary>
public sealed partial class Spielkern
{
    private Umplanen? _umplanen; private Erzaehlregeln? _erzaehlregeln; private Basislagerregeln? _basislager; private Expeditionsplaner? _expeditionsplaner; private Glaube? _glaube; private Flaschenwahl? _flaschenwahl; private Datenbestand? _leitenAus;
    private void LadeLeitregeln()
    {
        var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (_umplanen is not null && ReferenceEquals(d, _leitenAus)) return; var e = d["expedition"];
        _umplanen = new Umplanen(d["leiten"], d["versuche"], d["umplanen"], Leiterregeln); _erzaehlregeln = new Erzaehlregeln(d["erzaehlen"]); _basislager = new Basislagerregeln(e); _glaube = new Glaube(d["glaube"]); _flaschenwahl = new Flaschenwahl(d, Leiterregeln.E);
        _expeditionsplaner = new Expeditionsplaner(Lagerplaner, new Aufbauplaner(e), new Akklimatisierungsplaner(e, Koerperregeln), new Gipfelwahl(e), Leiterregeln); _leitenAus = d;
    }
    public Umplanen Umplanen { get { LadeLeitregeln(); return _umplanen!; } }
    public Erzaehlregeln Erzaehlregeln { get { LadeLeitregeln(); return _erzaehlregeln!; } }
    public Basislagerregeln Basislagerregeln { get { LadeLeitregeln(); return _basislager!; } }
    public Expeditionsplaner Expeditionsplaner { get { LadeLeitregeln(); return _expeditionsplaner!; } }
    /// <summary>Wer an einem Achttausender Flaschen nimmt (P59, P195).</summary>
    public Flaschenwahl Flaschenwahl { get { LadeLeitregeln(); return _flaschenwahl!; } }
    /// <summary>Was die Leute für unmöglich halten (P195, P242).</summary>
    public Glaube Glaube { get { LadeLeitregeln(); return _glaube!; } }
    /// <summary>Gemeinsam planen ohne Chef, in der gebauten Welt (P182).</summary>
    public Gruppenplan Gruppenplan => new(Leiterregeln, Linienplaner, Vorausschau, Eigenschaften) { GiltAlsUnmoeglich = (linie, tag, haken) => GiltAlsUnmoeglich(linie, tag, true, true, !haken), Glaube = Glaube };

    // ---- Eine Expedition planen --------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Plan des Leiters mit der Karte dazu.</summary>
    public sealed record Expeditionsvorhaben(Expeditionsplan Plan, Expeditionskarte Karte, Linie Linie);

    /// <summary>
    /// Der grobe Plan für eine Expedition auf dieser Linie, so wie ihn dieser Leiter macht (P172). null, wenn es auf der Linie keinen Weg mit Schlafplätzen gibt.
    /// </summary>
    /// <param name="linie">Vom Basislager bis zum Gipfel.</param>
    /// <param name="hochtraeger">Nummern derer, die als Hochträger mitgehen.</param>
    /// <param name="zufall">Von -1 bis 1, wie weit er sich bei den Tagen verschätzt.</param>
    /// <param name="ohne">Wer ohne Flasche geht, obwohl die anderen welche nehmen, aus <see cref="WerOhneGeht"/> (EICHEN-P). Ohne Angabe gehen alle gleich.</param>
    public Expeditionsvorhaben? PlaneExpedition(int leiter, IReadOnlyList<Mitglied> leute, IReadOnlySet<int> hochtraeger, Linie linie, DateOnly beginn, bool flaschen = false, Reserve? reserve = null, Lagerzahl? zahl = null, int mehrRunden = 0, double zufall = 0, bool nurDieExpedition = false, IReadOnlyList<int>? lagerFelder = null, IReadOnlyCollection<int>? ohne = null, IReadOnlyCollection<int>? gaeste = null)
    {
        var v = Vorausschau; var g = Gelaende!; var chef = leute.First(l => l.Nummer == leiter); var wann = beginn.ToDateTime(new TimeOnly(9, 0)); int tag = Wetter.TagNr(beginn); linie = UmGefahrHerum(linie, chef, tag); var weg = linie.Weg(g, Unterwegs.Regeln, false, Welt!.Jahr.Steht); var karte = Karte(weg, linie: linie, koennen: Koennen(leute.Where(l => !hochtraeger.Contains(l.Nummer)))); karte.LagerUnter = Koerperregeln.AngepasstBis + Expeditionsplaner.Aufbau.NichtUeber;
        // Hält der Leiter es ohne Flasche für unmöglich, denkt er nicht einmal darüber nach und plant mit (P195)
        if (ohne is not null && leute.All(l => hochtraeger.Contains(l.Nummer) || ohne.Contains(l.Nummer))) flaschen = false; bool alleMit = flaschen && !(ohne is not null && 2 * leute.Count(l => !hochtraeger.Contains(l.Nummer) && ohne.Contains(l.Nummer)) >= leute.Count(l => !hochtraeger.Contains(l.Nummer)));      // geplant wird für die Mehrheit, bei gleich vielen für die ohne (FIX-18, vorher immer für die ohne, und das brachte ein Lager mehr, das keiner fertig bekam)
        if (!flaschen && ohne is null && !chef.Spieler && !chef.Wesen.Hat(Wesen.Visionaer) && Glaube.GiltAlsUnmoeglich(Unmoegliches.OhneFlasche, beginn.Year, g.Z[linie.Ziel], Hoechstes(b => b.OhneFlasche > 0))) flaschen = alleMit = true;
        // Wo ein Lager sicher ist und was oben unbekannt ist, sagt ihm seine eigene Karte
        Func<int, bool> sicher = _ => true, grau = _ => false; double ruhig = Linienplaner.Regeln.GefahrRuhigBis; bool auchUnbekannt = false;
        if (chef.Karte is { } k) { var bild = Linienplaner.Bild.Lies(k, Linien.Plankopf.Von(chef), tag); var schaetzt = linie.Felder.SelectMany(f => g.Nachbarn(f).ToArray().Append(f)).Distinct().ToDictionary(f => f, f => (bild.Gefahr[f], bild.Grau[f])); karte.Platzgefahr = f => schaetzt.TryGetValue(f, out var x) && !x.Item2 ? x.Item1 : 100; sicher = f => schaetzt.TryGetValue(f, out var x) && (auchUnbekannt || !x.Item2) && x.Item1 <= ruhig; grau = f => schaetzt.TryGetValue(f, out var x) && x.Item2; }
        else karte.Platzgefahr = f => v.U.Gefahren.Platzgefahr(f, chef.Wer.Nummer, chef.Wer[Faehigkeit.Risiko]);
        if (lagerFelder is not null) { var (s0, g0) = (sicher, grau); var p0 = karte.Platzgefahr; karte.Platzgefahr = f => lagerFelder.Contains(f) ? -1 : p0?.Invoke(f) ?? 0; sicher = f => lagerFelder.Contains(f) || s0(f); grau = f => !lagerFelder.Contains(f) && g0(f); }          // wo schon feststeht, wo die Zelte hinkommen, fragt er nicht noch einmal (P235)
        var gut = v.GuteZeit(wann, g.Z[linie.Ziel]); var (gt, gu) = Vorausschau.Zeit(gut); var hart = weg.Stellen.Where(s => s.Klettern).ToArray();
        var team = leute.Select(l => new Expeditionsmitglied(l.Jetzt(wann), l.Wer, hochtraeger.Contains(l.Nummer), hart.Length == 0 ? -9 : -hart.Min(s => Unterwegs.Rechnung.Summe(l.Geher, s, gt, gu, false).Summe), l.Ziel, l.Koerper.Obergrenze, Leiter: l.Nummer == leiter, Gast: gaeste?.Contains(l.Nummer) == true)).ToArray();
        // Geplant wird für den Langsamsten. ANNAHME: Gibt es für ihn keinen Weg mit Schlafplätzen, etwa weil er durch einen Eisbruch den ganzen Tag brauchte, zählt der Nächstschnellere, und er selbst trägt nur, so weit er kommt
        // Lager 1 steht so, dass jeder Träger mit Last an einem Tag hin und zurück kommt. Ohne Hochträger tragen alle
        double traeger = leute.Where(l => hochtraeger.Count == 0 || hochtraeger.Contains(l.Nummer)).Select(l => (double)l.Koerper.MitAlter(Faehigkeit.Ausdauer)).DefaultIfEmpty(1).Min(); 
        // Dazu muss auch die Kraft reichen. Über 7.000 m kostet eine Stunde fast das Doppelte, deshalb stehen die Lager dort dichter (EICHEN-B). Gerechnet für den in der Mitte des Teams, ausgeruht
        var mitte = leute.Where(l => hochtraeger.Count == 0 || hochtraeger.Contains(l.Nummer)).OrderBy(l => l.Koerper.MitAlter(Faehigkeit.Ausdauer) + l.Koerper.MitAlter(Faehigkeit.Hoehe)).ElementAt((hochtraeger.Count == 0 ? leute.Count : hochtraeger.Count) / 2);
        double Kostet(double h, double von, double bis, double last) => Koerperregeln.Kosten(mitte.Koerper, new Stueck { Kletterer = mitte.Nummer, Tag = beginn, Uhr = 8, Stunden = h, FeldVon = 0, FeldBis = 0, HoeheVon = von, HoeheBis = bis, Art = Stueckart.Gehen, Schnee = Schneestufe.Knoecheltief, FertigeSpur = true, LastAnteil = last });
        bool Traegt(double auf, double ab, double von, double bis) { double tempo = 400 / (150 + 50.0 * Math.Max(1, mitte.Koerper.MitAlter(Faehigkeit.Ausdauer))); return Leiten.Expedition.TraegtAnEinemTag(Basislagerregeln, traeger, auf, ab) && Kostet(auf * tempo * 1.27, von, bis, .8) + Kostet(ab * tempo, bis, von, 0) <= Leiten.Expedition.VolleKraft - Basislagerregeln.BleibtUebrig; }
        // Zum Gipfel gehen zuerst die Besten. Gerechnet für den Schwächeren von den besten beiden Seilschaften, ausgeruht und mit leichtem Rucksack
        var oben = leute.Where(l => !hochtraeger.Contains(l.Nummer)).OrderByDescending(l => l.Koerper.MitAlter(Faehigkeit.Ausdauer) + l.Koerper.MitAlter(Faehigkeit.Hoehe)).Take(4).LastOrDefault() ?? mitte;
        double tempoOben = 400 / (150 + 50.0 * Math.Max(1, oben.Koerper.MitAlter(Faehigkeit.Ausdauer))); double Kraftoben(double h, bool seil, double last, double von, double bis) => h <= 0 ? 0 : Koerperregeln.Kosten(oben.Koerper, new Stueck { Kletterer = oben.Nummer, Tag = beginn, Uhr = 8, Stunden = h * tempoOben * (1 + .34 * last), FeldVon = 0, FeldBis = 0, HoeheVon = von, HoeheBis = bis, Art = Stueckart.Gehen, Schnee = Schneestufe.Knoecheltief, FertigeSpur = true, AmFixseil = seil, LastAnteil = last }, false);
        double Gipfelkraft(double auf, double steil, double ab, double hoehe) => Kraftoben(auf - steil, false, .3, hoehe, g.Z[linie.Ziel]) + Kraftoben(steil, true, .3, hoehe, g.Z[linie.Ziel]) + Kraftoben(ab, false, .1, hoehe, g.Z[linie.Ziel]);
        Lagerplaner.Angriffsblick Angriff(Func<int, int, (double Auf, double Steil, double Von, double Bis)> weg) => new(Expeditionsplaner.Hoehe.Hoechstens, (a, b) => { var w = weg(a, b); return Kraftoben(w.Auf - w.Steil, false, .5, w.Von, w.Bis) + Kraftoben(w.Steil, true, .5, w.Von, w.Bis); }, z => { var u = karte.Luft(z, beginn, 2); return Koerperregeln.NachtBringt(oben.Koerper, 9, new Rastplatz(Platzart.Zelt), u, false) + Koerperregeln.PauseBringt(oben.Koerper, 6, u, false); });
        // Reicht die Kraft auf keinem Weg für den Gipfel, planen sie trotzdem und sehen, wie weit sie kommen. Ob sie es sich zutrauen, ist nicht Sache des Plans
        // Ist der Gipfeltag sonst nicht zu schaffen, plant er auch über dem letzten Lager feste Seile, so wie in der Rinne am Lhotse (P98, EICHEN-C)
        // Kann das letzte Lager nie stehen, sucht er weiter und nimmt so einen Plan nur, wenn es keinen anderen gibt (EICHEN-D)
        // Gibt es so keine Reihe von Lagern, nimmt er die am wenigsten gefährlichen Plätze, wie es an Annapurna und K2 alle taten (EICHEN-B, Frage im Bericht)
        bool ZuLang(Expeditionsplan p) { karte.Setze(p.Lager.Select(l => karte.Stellen[l.Platz]).ToArray()); var b = karte.Etappe(p.Lager.Count, DateOnly.FromDateTime(gut), alleMit); return b.Steil >= .5 && b.Stunden + b.StundenHinunter > LangerGipfeltag; }
        // In einer großen Wand, in der es oben länger als einen Tag dauern würde, rückt er mit einem Lager mehr näher heran (SPIELTEST-1)
        var plan = Suche(null); if (plan is not null && ZuLang(plan)) plan = Suche(WandtagHoechstens) ?? plan;
        // Ist oben alles unbekannt, etwa an einem unbestiegenen Berg, suchen sie ihre Plätze unterwegs und zelten trotzdem (EICHEN-D, vorher zogen sie ohne Zelt los und erfroren)
        if (plan is null) { auchUnbekannt = true; plan = Suche(null); }
        if (plan is null)
        {
            // Woran es lag, damit es nicht immer heißt, es gebe keinen Platz (FIX-13, Fund 92)
            var wo = karte.Zeltplaetze(); var sonst = sicher; sicher = _ => true; KeinPlan = wo.Length == 0 ? Planhindernis.KeinPlatz : Suche(null) is not null ? Planhindernis.ZuGefaehrlich : Planhindernis.ZuWeit; sicher = sonst; return null;
        }
        // Über dem letzten Lager lässt der Leiter Seile legen, wo sie seinem Team wirklich helfen: Der Gipfeltag wird damit kürzer, oder er bleibt so lang und ist weniger gefährlich. Starke sind ohne oft schneller, wer allein im Alpinstil geht, legt keine (EICHEN-D, ANNAHME)
        if (!plan.Gipfelseile && !karte.Hergerichtet(DateOnly.FromDateTime(gut)) && !(!flaschen && hochtraeger.Count == 0 && leute.Count <= Expeditionsplaner.KleinBis))
        {
            karte.Setze(plan.Lager.Select(l => karte.Stellen[l.Platz]).ToArray()); var am = DateOnly.FromDateTime(gut); var frei = karte.Etappe(plan.Lager.Count, am, alleMit); karte.SeileZumGipfel(true); var mit = karte.Etappe(plan.Lager.Count, am, alleMit); karte.SeileZumGipfel(false);
            double lang = frei.Stunden + frei.StundenHinunter, kurz = mit.Stunden + mit.StundenHinunter;
            if (kurz <= SeileSparen * lang || kurz <= lang && mit.Chance <= SeileSicherer * frei.Chance) plan = plan with { Gipfelseile = true };
        }
        // Wer schnell gehen kann und will, plant sein oberstes Lager ein Stück tiefer und geht den letzten Tag in einem Zug (Punkt 21). Vorsichtige tun das nie
        if (lagerFelder is null && !flaschen && hochtraeger.Count == 0 && leute.Count <= Expeditionsplaner.KleinBis && plan.Lager.Count >= 2 && !chef.Wesen.Hat(Wesen.Vorsichtig)) plan = MitSchnellemZug(plan) ?? plan;
        karte.Setze(plan.Lager.Select(l => karte.Stellen[l.Platz]).ToArray()); karte.Umgangen = linie.Verschoben ? linie.Felder.ToArray() : null; return new(plan, karte, linie);
        Expeditionsplan? MitSchnellemZug(Expeditionsplan voll)
        {
            var am = DateOnly.FromDateTime(gut); karte.Setze(voll.Lager.Select(l => karte.Stellen[l.Platz]).ToArray()); var ueblich = karte.Etappe(voll.Lager.Count, am, false); double deckel = g.Z[karte.Feld(voll.Lager.Count - 1)];
            if (!Reicht(voll.Lager.SkipLast(1).ToArray())) return null;
            var vorher = sicher; sicher = f => vorher(f) && g.Z[f] <= deckel; var neu = Suche(null); sicher = vorher;
            return neu is not null && neu.Lager.Count > 0 && neu.Lager.Count < voll.Lager.Count && Reicht(neu.Lager) ? neu with { Gipfelseile = false } : null;
            // Vom letzten Lager dieses Plans zum Gipfel und zurück: Die Kraft muss reichen. Wer nicht waghalsig ist, verlangt dazu, dass es nicht gefährlicher ist als der übliche letzte Tag
            bool Reicht(IReadOnlyList<Geplant> lager)
            {
                karte.Setze(lager.Select(l => karte.Stellen[l.Platz]).ToArray());
                // Am Gipfeltag sind sie angepasst und ausgeschlafen, so rechnet er auch
                var war = leute.Select(l => (l.Koerper.Anpassung, l.Koerper.Energie)).ToArray(); foreach (var l in leute) (l.Koerper.Anpassung, l.Koerper.Energie) = (Koerperregeln.AngepasstBis, l.Koerper.Obergrenze);
                var z = karte.Schnellzug(lager.Count, leute, am, 2, false); bool ja = z is { } x && leute.Select((l, i) => x.Zug.Kraft[i] <= l.Koerper.Obergrenze - Basislagerregeln.BleibtUebrig).All(b => b) && (chef.Wesen.Hat(Wesen.Waghalsig) || x.Blick.Chance <= ueblich.Chance);
                for (int i = 0; i < war.Length; i++) (leute[i].Koerper.Anpassung, leute[i].Koerper.Energie) = war[i]; return ja;
            }
        }
        Expeditionsplan? Suche(double? gipfeltag) { double ruhigVorher = ruhig; Expeditionsplan? plan = null, nie = null; foreach (bool kraft in new[] { true, false }) { foreach (double notfalls in Lagerplaner.NotfallsGefahr.Prepend(ruhig)) { ruhig = notfalls; foreach (bool seile in gipfeltag is null ? new[] { false, true } : new[] { false }) { foreach (double langsam in leute.Select(l => (double)l.Koerper.MitAlter(Faehigkeit.Ausdauer)).Distinct().Order()) if ((plan = Expeditionsplaner.Plane(chef.Jetzt(wann), team, karte.Profil(langsam, beginn, alleMit, sicher, grau, leute.Where(l => !hochtraeger.Contains(l.Nummer)).Min(l => (double)l.Koerper.MitAlter(Faehigkeit.Ausdauer)), Traegt, kraft ? Gipfelkraft : null, kraft ? Angriff : null, seile) with { GipfeltagHoechstens = gipfeltag, Hergerichtet = karte.Hergerichtet(DateOnly.FromDateTime(gut)) }, beginn.Year, flaschen, zufall: zufall, reserve: reserve, zahl: zahl, mehrRunden: mehrRunden, nurDieExpedition: nurDieExpedition, felderFest: lagerFelder, flascheKg: Welt!.Jahr.SauerstoffflascheKg, ohne: ohne)) is not null) break; if (plan is not null && plan.Aufbau.Mitte >= Aufbauplaner.Nie) { nie ??= plan with { Gipfelseile = seile }; plan = null; } if (plan is not null) { plan = plan with { Gipfelseile = seile }; break; } } if (plan is not null) break; } if (plan is not null) break; } if (plan is null) ruhig = ruhigVorher; return plan ?? nie; }
    }

    /// <summary>Wer beim Umplanen weiter ohne Flasche geht. null, wenn alle gleich gehen.</summary>
    private static IReadOnlyCollection<int>? Ohne(Expedition x) => x.Plan.Ohne.Count > 0 ? x.Plan.Ohne : null;
    private static bool AlleMitFlasche(Expeditionsplan p) => p.Flaschen && p.Ohne.Count == 0;
    /// <summary>
    /// Wer von ihnen ohne Flasche zum Gipfel geht (EICHEN-P). Jeder entscheidet für sich, der Leiter redet mit. Den Spieler überredet keiner, verbieten kann es ihm der Leiter trotzdem. Leitet der Spieler selbst, sagt er von sich aus nichts.
    /// </summary>
    /// <param name="spieler">Will der Spieler ohne gehen?</param>
    /// <param name="muessen">Wem der Spieler als Leiter gesagt hat, dass er eine nehmen soll.</param>
    public int[] WerOhneGeht(int leiter, IReadOnlyList<Mitglied> kletterer, Linie linie, DateOnly tag, bool spieler, IReadOnlyCollection<int>? muessen = null) => WerOhneGeht(leiter, kletterer, linie, tag, spieler, out _, muessen);
    /// <param name="zumSpieler">Was der Leiter dem Spieler sagt, wenn der ohne gehen will.</param>
    public int[] WerOhneGeht(int leiter, IReadOnlyList<Mitglied> kletterer, Linie linie, DateOnly tag, bool spieler, out Flaschenwort zumSpieler, IReadOnlyCollection<int>? muessen = null)
    {
        double gipfel = Gelaende!.Z[linie.Ziel]; var chef = kletterer.First(l => l.Nummer == leiter); var p = kletterer.ToDictionary(l => l.Nummer, l => new Person(Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(f => (double)l.Koerper.MitAlter((Faehigkeit)f)).ToArray()) { Nummer = l.Nummer, Wesen = l.Wesen, Vertraut = l.Vertraut });
        bool geht = !GiltAlsUnmoeglich(linie, tag, true, false, false), glaubt = chef.Spieler || chef.Wesen.Hat(Wesen.Visionaer), er = geht || glaubt; var ich = kletterer.FirstOrDefault(l => l.Spieler)?.Nummer; var sagt = zumSpieler = ich is not { } i || chef.Spieler ? Flaschenwort.Laesst : Flaschenwahl.Wort(p[leiter], p[i], gipfel, er);
        bool Denkbar(Person x) => geht || Glaube.MachtMit(x.Wesen.Hat(Wesen.Visionaer) || x.Nummer == leiter && glaubt, glaubt && x.Nummer != leiter, x.Vertrauen(p[leiter]));
        return Flaschenwahl.Ohne(p[leiter], p.Values, gipfel, Denkbar, x => x.Nummer == ich ? spieler : !Flaschenwahl.Fraglich(gipfel) || Denkbar(x) && Flaschenwahl.WillOhne(x, gipfel, familie: kletterer.First(l => l.Nummer == x.Nummer).Familie),
            x => muessen?.Contains(x.Nummer) == true ? Flaschenwort.RedetEsAus : chef.Spieler ? Flaschenwort.Laesst : x.Nummer != ich ? null : sagt == Flaschenwort.Verbietet ? sagt : Flaschenwort.Laesst);
    }

    /// <summary>Warum es beim letzten Mal keinen Plan mit Lagern gab.</summary>
    public Planhindernis KeinPlan { get; private set; }
    private static readonly Person _gewoehnlich = new(Enumerable.Repeat(5.0, 10).ToArray());
    /// <summary>So gut klettern die Besten im Team, die am Gipfeltag und ohne Seile vorn gehen. Zu viert, im Schnitt und abgerundet. Mit weniger als 5 rechnet der Plan nicht (EICHEN-C, vorher galt immer 5).</summary>
    private static (int Fels, int Eis, int Hoehe) Koennen(IEnumerable<Mitglied> kletterer) { int B(Faehigkeit f) => (int)kletterer.Select(l => l.Koerper.MitAlter(f)).OrderDescending().Take(4).DefaultIfEmpty(5).Average(); return (B(Faehigkeit.Fels), B(Faehigkeit.Eis), B(Faehigkeit.Hoehe)); }
    /// <summary>Zwei gewöhnliche Leute mit Ausdauer 5, die an der schwersten Stelle nicht scheitern und an die Höhe gewöhnt sind, denn die Runden dafür plant der Leiter eigens (P173). Ihre Zeiten sind die der Etappen.</summary>
    private Expeditionskarte Karte(Weg weg, IReadOnlyList<int>? lager = null, Linie? linie = null, (int Fels, int Eis, int Hoehe) koennen = default)
    {
        weg = BisOben(weg); int schwer = Math.Clamp(weg.Stellen.Max(s => s.Wert), 5, 10), fels = Math.Max(schwer, koennen.Fels), eis = Math.Max(schwer, koennen.Eis); var teile = new[] { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, Teil.Trittleitern };
        Mitglied[] Zwei(int ab, bool luft) => Enumerable.Range(ab, 2).Select(i => { var kl = new Kletterer { Nummer = -100 - i, Geburtstag = new DateOnly(Welt!.Jahr.Jahr - 28, 1, 1), Koennen = Enumerable.Range(0, 10).Select(f => (Faehigkeit)f == Faehigkeit.Fels ? (byte)fels : (Faehigkeit)f == Faehigkeit.Eis ? (byte)eis : (Faehigkeit)f == Faehigkeit.Hoehe ? (byte)Math.Max(5, koennen.Hoehe) : (byte)5).ToArray() }; var ko = new Koerper(kl, Koerperregeln) { Anpassung = Koerperregeln.AngepasstBis }; if (luft) { ko.Sauerstoff.Lade(); ko.Flasche = true; } return new Mitglied(new Geher(kl, ko, Ausstattung.Neueste(Welt!.Jahr, teile)) { KenntWeg = true }, Wesen.Keines); }).ToArray();
        return new Expeditionskarte(Vorausschau, weg, Zwei(0, false), Zwei(2, true), lager) { /* ANNAHME: Weicht der Leiter unterwegs ein Stück aus, tun es die Führer der Firma auch, die Seile hängen dann dort */ Firmenweg = linie is { Route: { } rt } && Teamregeln.Firmen.Wege.Any(w => w.Routen.Contains(rt.Id)) ? tag => Teamregeln.Firmen.Hergerichtet(rt.Id, tag) is not null : null, OhneGipfel = GipfelVon(weg) < 0, Koennen = (fels, eis, koennen.Hoehe), RutschtMal = Expeditionsplaner.Aufbau.Rutscht, RutschtVorsprung = Expeditionsplaner.Aufbau.RutschtVorsprung, FixseilSturz = Expeditionsplaner.Aufbau.FixseilSturz, Aufbruch = (h, gefroren) => Math.Max(0, Leiterregeln.Aufbruch(_gewoehnlich, h, gefroren) ?? 0), Buch = () => Lagerbuch, Aussichten = linie is null ? null : (m, tag) => Aussicht(m, linie, linie.Start, tag) };
    }

    // ---- Die laufende Expedition ---------------------------------------------------------------------------------------------------------------------

    private const string ExpeditionImStand = "expedition";
    /// <summary>Die Expedition, die gerade läuft, null ohne.</summary>
    public Expedition? Expedition { get; private set; }
    private Expeditionskarte? _expeditionskarte; private Linie? _expeditionslinie; private Bergtour? _etappe; private Tagesauftrag? _etappenauftrag;

    /// <summary>Sie sind im Basislager und fangen an.</summary>
    public Expedition BeginneExpedition(Expeditionsvorhaben vorhaben, IReadOnlyList<Mitglied> leute, IReadOnlySet<int> hochtraeger, int leiter, DateOnly beginn, int tage, double gehtage = 1, bool nurDieExpedition = false, Traegerschaft gehoert = Traegerschaft.Freunde, IReadOnlySet<int>? gaeste = null, IReadOnlySet<int>? versprochen = null)
    {
        var (plan, karte, linie) = vorhaben; (_expeditionskarte, _expeditionslinie) = (karte, linie); _etappe = null; if (!_nurProbe) foreach (var l in leute) Altere(l.Geher, beginn); var (neu, rekord) = WasNeuWaere(linie, AlleMitFlasche(plan), beginn.AddDays((int)plan.Tage));
        Lernbuch = Karrierewelt is { SpielerAmBerg: not null } kw ? new(new(Karriereregeln.Daten["fern"]), leute.Select(l => l.Nummer).Where(n => !hochtraeger.Contains(n)), linie.Route is { } lr ? lr.WertEis > lr.WertFels : linie.Felder.Max(f => Gelaende!.Eis[f]) > linie.Felder.Max(f => Gelaende!.Fels[f]), Gelaende!.Z[linie.Ziel], plan) : null;
        Expedition = Verbinde(new Expedition(Expeditionsplaner, Koerperregeln, Gemuetsregeln, Basislagerregeln, karte, plan, leute.Select(l => new Expeditionsteilnehmer(l) { Hochtraeger = hochtraeger.Contains(l.Nummer), Gast = gaeste?.Contains(l.Nummer) == true, Versprochen = versprochen?.Contains(l.Nummer) == true }), leiter, beginn, tage, karte.Feld(0), l => FeldVon(karte, l), Wuerfel) { Gelaende = karte.GipfelgelaendeFuer(plan), Gipfelhoehe = Gelaende!.Z[linie.Ziel], Gehtage = gehtage, Gehoert = gehoert, NurDieExpedition = nurDieExpedition || gehoert == Traegerschaft.Auftraggeber, Beziehungen = Beziehungen, Abnutzung = Abnutzung, FunkKommtDurch = Welt!.Jahr.FunkspruchKommtDurch, Neuland = neu, Rekord = rekord }).MitRollen().Geruestet(); if (Gemeinschaft is not null && !_nurProbe) SpielerDazu(); return Expedition;
    }
    /// <summary>
    /// Nur zum Ansehen beim Packen: der Plan, wie er nach dem Losgehen dasteht, mit allem, was die Expedition selbst noch verteilt (mitgenommene Zelte, Flaschen für den Weg und für Notfälle). Es beginnt dabei nichts (RED Prototyp 66).
    /// </summary>
    internal Expeditionsplan PlanNachAufbruch(Expeditionsvorhaben vorhaben, IReadOnlyList<Mitglied> leute, IReadOnlySet<int> hochtraeger, int leiter, DateOnly beginn, int tage, Traegerschaft gehoert)
    {
        var (x, buch, karte, linie, etappe, auftrag) = (Expedition, Lernbuch, _expeditionskarte, _expeditionslinie, _etappe, _etappenauftrag); _nurProbe = true;
        try { return BeginneExpedition(vorhaben, leute, hochtraeger, leiter, beginn, tage, gehoert: gehoert).Plan; }
        finally { (Expedition, Lernbuch, _expeditionskarte, _expeditionslinie, _etappe, _etappenauftrag, _nurProbe) = (x, buch, karte, linie, etappe, auftrag, false); }
    }
    private bool _nurProbe;
    private static int FeldVon(Expeditionskarte k, Geplant l) => l.Platz == 0 ? k.Feld(0) : k.Zeltfeld(k.Stellen[l.Platz]);
    /// <summary>Sie sind fertig. Die Hochträger gehen heim und werden nicht behalten (P164).</summary>
    public void BeendeExpedition() => BeendeExpedition(Expedition?.Lager[0].Rationen ?? 0);
    /// <param name="reste">So viele Rationen bleiben im Lager liegen.</param>
    private void BeendeExpedition(double reste) { if (Expedition is { } alt) { WerNochDraussenIst(alt, reste); Entlasse(alt); } VergissExpedition(); }
    /// <summary>Der Auftrag, mit dem die eigene Figur gerade am Berg ist.</summary>
    internal Tagesauftrag? Etappenauftrag => _etappenauftrag;
    private void VergissExpedition() { Expedition = null; _expeditionskarte = null; _expeditionslinie = null; _etappe = null; _etappenauftrag = null; }

    private Expedition Verbinde(Expedition x) { x.SchreibtAnBuch = n => Karrierewelt?.Ruhm.Vermarktungsarbeiten(n).Any(a => a.Was == Karriere.Vermarktung.Buch && a.Bis is null && a.VertragNr > 0) == true; x.Hakenregeln = Unterwegs.Regeln.Haken; x.AndereRoute = SucheAndereRoute; x.Genau = NimmEtappe; x.Abtransport = (von, mit) => von + 1 < _expeditionskarte!.Lager.Length ? BisInsLagerDarunter(von + 1, mit) : null; x.KleineresZiel = SucheKleineresZiel; return MitUmstaenden(x); }

    /// <summary>Eine andere Linie zum selben Gipfel, gesucht auf der Karte des Leiters (P171, P225). Er nimmt nur, was ihm bekannt genug ist, und keine, die fast dieselbe ist.</summary>
    private Routenplan? SucheAndereRoute(Expedition x)
    {
        if (_expeditionslinie is not { } alt || x.Chef.M.Karte is not { } karte) return null; int tag = Wetter.TagNr(x.Heute); var kopf = Linien.Plankopf.Von(x.Chef.M); var leute = x.Da.Select(l => l.M).ToArray(); var ht = x.Da.Where(l => l.Hochtraeger).Select(l => l.Nummer).ToHashSet(); if (leute.Length == 0 || ht.Count == leute.Length) return null;      // sind nur noch Hochträger da, sucht niemand einen Weg für sie
        foreach (var w in Linienplaner.Vorschlaege(karte, kopf, new[] { alt.Start }, new[] { alt.Ziel }, wieviele: 3, tag: tag))
        {
            if (!w.Meinung.TrautSich || w.Meinung.Zutrauen == Linien.Zutrauen.ZuSchwer || w.Linie.Felder.Count(f => alt.Platz(f) >= 0) > (1 - Linienplaner.Regeln.NeuAb) * w.Linie.Anzahl) continue;
            if (PlaneExpedition(x.Leiter, leute, ht, w.Linie, x.Heute, x.Plan.Flaschen, x.Plan.Reserve, ohne: Ohne(x), gaeste: x.Leute.Where(x.NurGast).Select(l => l.Nummer).ToArray()) is not { } v) continue; var chef = x.Jetzt(x.Chef); double gefahr = 0; for (int i = 0; i < v.Karte.Lager.Length - 1; i++) { var b = v.Karte.Etappe(i, x.Heute, false); gefahr = Math.Max(gefahr, Entscheidung.Gefahr(chef, new Moeglichkeit(Was.Weiter) { Chance = b.Chance, Summe = b.Schwerste >= 3 ? chef[b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels] - b.Schwerste : null })); }
            var (neu, rekord) = WasNeuWaere(v.Linie, AlleMitFlasche(v.Plan), x.Heute.AddDays((int)v.Plan.Tage)); return new Routenplan(v.Plan, v.Karte, l => { (_expeditionskarte, _expeditionslinie) = (v.Karte, v.Linie); return FeldVon(v.Karte, l); }, w.Meinung.Unbekannt > 0 ? 3 : 0, gefahr, neu, rekord);
        }
        return null;
    }

    /// <summary>
    /// Sieht der Leiter auf der Linie eine Gefahr, die sich ein Feld daneben umgehen lässt, geht sein Team dort (EICHEN-I Punkt 10). Nur auf ein Feld, das nicht steiler, nicht schwerer und nicht spaltiger ist.
    /// Er urteilt mit seiner eigenen Karte oder, ohne eine, nach dem, was er der Stelle ansieht. ANNAHME: Mit Karte lohnt es ab einer Stufe weniger, ohne ab einem Drittel weniger Gefahr
    /// </summary>
    private Linie UmGefahrHerum(Linie linie, Mitglied chef, int tag)
    {
        var g = Gelaende!; var felder = linie.Felder.ToArray(); var drauf = felder.ToHashSet(); bool anders = false;
        var bild = chef.Karte is { } k ? Linienplaner.Bild.Lies(k, Linien.Plankopf.Von(chef), tag) : null;
        double Gefahr(int f) => bild is not null ? bild.Gefahr[f] : Vorausschau.U.Gefahren.Platzgefahr(f, chef.Wer.Nummer, chef.Wer[Faehigkeit.Risiko]);
        for (int i = 1; i < felder.Length - 1; i++)
        {
            int alt = felder[i], davor = felder[i - 1], danach = felder[i + 1]; if (!g.SindNachbarn(davor, alt) || !g.SindNachbarn(alt, danach)) continue;
            double am = Gefahr(alt); if (am <= 0) continue; double grenze = bild is not null ? am - 1 : am * 2 / 3; int beste = -1;
            foreach (int n in g.Nachbarn(alt))
            {
                if (drauf.Contains(n) || !g.SindNachbarn(davor, n) || !g.SindNachbarn(n, danach) || bild is not null && bild.Grau[n]) continue;
                if (Math.Abs(g.Z[n] - g.Z[alt]) > 60 || g.Lager[n] < g.Lager[alt] || g.Steil[n] > g.Steil[alt] || g.Fels[n] > g.Fels[alt] || g.Eis[n] > g.Eis[alt] || g.Spalten[n] > g.Spalten[alt]) continue;
                double x = Gefahr(n); if (x <= grenze) { grenze = x; beste = n; }
            }
            if (beste >= 0) { drauf.Remove(alt); drauf.Add(beste); felder[i] = beste; anders = true; }
        }
        return anders ? linie.Versetzt(felder) : linie;
    }

    /// <summary>Der Spieler nimmt eine andere Linie zum selben Berg, während schon etwas steht (P171). Lager, die auch darauf liegen, bleiben. Falsch, wenn dort keine Lager gehen.</summary>
    public bool BaueUm(Expedition x, Linie linie)
    {
        var leute = x.Da.Select(l => l.M).ToArray(); var ht = x.Da.Where(l => l.Hochtraeger).Select(l => l.Nummer).ToHashSet(); if (PlaneExpedition(x.Leiter, leute, ht, linie, x.Heute, x.Plan.Flaschen, x.Plan.Reserve, ohne: Ohne(x), gaeste: x.Leute.Where(x.NurGast).Select(l => l.Nummer).ToArray()) is not { } v) return false; var (neu, rekord) = WasNeuWaere(v.Linie, AlleMitFlasche(v.Plan), x.Heute.AddDays((int)v.Plan.Tage));
        x.Umstellen(new Routenplan(v.Plan, v.Karte, l => { (_expeditionskarte, _expeditionslinie) = (v.Karte, v.Linie); return FeldVon(v.Karte, l); }, 0, 0, neu, rekord)); return true;
    }

    /// <summary>Der Spieler setzt die Lager selbst (SPIELTEST-2, Punkt 7). Was schon steht, bleibt. Falsch, wenn es so keinen Plan gibt.</summary>
    public bool BaueLager(Expedition x, IReadOnlyList<int> felder)
    {
        if (_expeditionslinie is not { } linie) return false; var leute = x.Da.Select(l => l.M).ToArray(); var ht = x.Da.Where(l => l.Hochtraeger).Select(l => l.Nummer).ToHashSet();
        if (PlaneExpedition(x.Leiter, leute, ht, linie, x.Heute, x.Plan.Flaschen, x.Plan.Reserve, lagerFelder: felder, ohne: Ohne(x), gaeste: x.Leute.Where(x.NurGast).Select(l => l.Nummer).ToArray()) is not { } v) return false;
        x.Umstellen(new Routenplan(v.Plan, v.Karte, l => { (_expeditionskarte, _expeditionslinie) = (v.Karte, v.Linie); return FeldVon(v.Karte, l); }, 0, 0, x.Neuland, x.Rekord)); x.Nachfuellen(); return true;
    }
    /// <summary>Wo auf der Linie der Expedition ein Zelt stehen kann, vom Berg aus gesehen der Reihe nach.</summary>
    public IReadOnlyList<int> Zeltplaetze => _expeditionskarte?.Zeltplaetze() ?? (IReadOnlyList<int>)Array.Empty<int>();

    // ---- Wer mit dem Spieler geht, wird Feld für Feld gerechnet (P117, P222) ------------------------------------------------------------------------------------

    /// <summary>
    /// Muss die Gruppe des Spielers heute am Berg etwas gehen, beginnt ihre Etappe hier als normale Tour. Danach laufen lassen und Fragen beantworten wie sonst, und wenn sie fertig ist, <see cref="RechneTag"/>. null heißt, der Spieler bleibt heute, wo er ist.
    /// </summary>
    public Bergtour? BeginneEtappe(IReadOnlyList<Tagesauftrag>? auftraege = null, Func<Weg, Weg, Weg>? abstieg = null)
    {
        var x = Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"); auftraege ??= x.Vorschlag(); _etappe = null; _etappenauftrag = null;
        if (x.Da.FirstOrDefault(l => l.M.Spieler) is not { } ich || auftraege.FirstOrDefault(a => a.Wer == ich.Nummer) is not { Wer: > 0 } a || a.Nach == a.Von) return null; bool zurueck = a.Was is Tagwerk.LastenTragen or Tagwerk.WegVorbereiten or Tagwerk.SeilePruefen or Tagwerk.Suchen or Tagwerk.Gipfelgang; int von = Math.Min(a.Von, a.Nach), bis = Math.Max(a.Von, a.Nach);
        var mit = auftraege.Where(b => b.Was == a.Was && b.Von == a.Von && b.Nach == a.Nach && b.Gruppe == a.Gruppe).Select(b => x.Von(b.Wer)).Where(l => l.Da).ToArray(); bool arbeit = a.Was == Tagwerk.WegVorbereiten; double wegtage = arbeit ? x.P.Aufbau.Wegtage(x.Berg.Etappe(von, x.Heute, false)) : 1; var heute = arbeit ? x.WegHeute(mit, bis) : default;
        var f = _expeditionskarte!.Felder(von, bis, arbeit ? (x.Lager[bis].Weg + heute.Tage) / wegtage : 1); if (f.Length < 2) return null; if (arbeit) _expeditionskarte.HaengeSeile(f, bis, x.Heute); _etappenweg = arbeit ? heute.Tage : 0; var regeln = Unterwegs.Regeln;
        var auf = Weg.Ueber(Gelaende!, f, regeln, Welt!.Jahr.Steht, "expedition"); var ab = auf.HatPendel ? auf.Hinunter("expedition", Unterwegs.Fixseile.Liegt) : Weg.Ueber(Gelaende!, f.Reverse().ToArray(), regeln, Welt.Jahr.Steht, "expedition"); if (a.Was == Tagwerk.Gipfelgang && abstieg is not null) ab = abstieg(auf, ab); var stueck = x.Berg.Etappe(Math.Min(von, x.Letztes), x.Heute, false); bool wand = stueck.Steil >= .5 && !stueck.Eis, tage = a.Was == Tagwerk.Gipfelgang && wand && stueck.Stunden + stueck.StundenHinunter > LangerGipfeltag;
        double los = a.Was == Tagwerk.Gipfelgang ? Math.Max(0, Leiterregeln.Aufbruch(x.Jetzt(mit[0]), auf.Stellen.Sum(s => s.Minuten) / 60) ?? 3) : x.Aufbruch(mit, a.Von, a.Nach, zurueck ? .8 : .5);
        // In einer Felswand klettert keiner im Dunkeln los, sie warten, bis es hell wird. Dauert es länger als einen Tag, biwakieren sie unterwegs, statt am Abend umzukehren (SPIELTEST-1)
        if (wand) los = Math.Max(los, Math.Ceiling((Vorausschau.Hell(x.Heute.ToDateTime(new TimeOnly(12, 0))).Von - x.Heute.ToDateTime(TimeOnly.MinValue)).TotalHours * 2) / 2);
        var t = NeueTour(new Tourverlauf { Gegend = Welt.Gelaende.Ordner, Beginn = x.Heute, BeginnUhr = los, Ausgangspunkt = f[0], Expedition = true }); var fuehrer = Leiterregeln.Gruppenfuehrer(mit.Select(x.Jetzt).ToArray(), auf.Stellen.Max(s => s.Wert), x.Jetzt(x.Chef)).Nummer;
        var g = new Berggruppe { Auf = auf, Ab = ab, Art = Gruppenart.Expedition, Auftrag = true, Leiter = x.Jetzt(x.Chef), Beginn = x.Heute.ToDateTime(TimeOnly.MinValue).AddHours(los), Fuehrer = mit.First(l => l.Nummer == fuehrer).M, Gipfeltag = a.Was == Tagwerk.Gipfelgang, NurHin = !zurueck && a.Nach > a.Von, NurHinunter = a.Nach < a.Von, Neuland = x.Neuland, Frei = x.Frei == true };
        // Funk haben sie, wenn die Expedition welchen hat. ANNAHME: Aus dem Lager nehmen sie je Kopf eine Einheit Medizin mit, der Rest kommt zurück
        g.Funk = x.Funk; g.Medizin = Math.Min(x.Lager[0].Medizin, mit.Length); x.Lager[0].Medizin -= g.Medizin; g.Leute.AddRange(mit.Select(l => l.M)); x.NimmtFlaschenMit(mit, a);
        // Essen nehmen sie aus dem Lager mit, für heute einen Tag, für mehrere Tage in der Wand so viel, wie die dauern, und zwei dazu
        double fuerTage = tage ? Math.Ceiling((stueck.Stunden + stueck.StundenHinunter) / 10) + 2 : 1.5; foreach (var l in mit) { double nimmt = Math.Clamp(fuerTage - l.M.Rationen, 0, x.Lager[a.Von].Rationen / mit.Length); l.M.Rationen += nimmt; x.Lager[a.Von].Rationen -= nimmt; }
        g.MehrStunden = tage ? 0 : x.Restarbeit(a, mit); g.KannBleiben = !tage && a.Nach <= x.Fest && x.Lager[a.Nach].Steht; (t.Rivale, t.Zuschauer) = (x.RivaleDa!(x), x.ZuschauerBei!(x, von)); if (arbeit) LegtSeile(g, von, bis, x.Lager[bis].Weg / wegtage, heute.Stunden); t.Beginne(g);
        // Wer nur für den Tag am Weg arbeitet oder trägt, dreht rechtzeitig um, auch wenn er nicht ganz hinkommt
        if (tage) g.Umkehrzeit = null; else if (zurueck && g.Umkehrzeit is null) { var (_, dunkel) = Vorausschau.Hell(g.Beginn); var spaet = g.Beginn.Date.AddHours(Leiterregeln.Umkehrzeit(x.Jetzt(x.Chef), (dunkel - g.Beginn.Date).TotalHours, g.PlanZurueck!.Stunden)); g.Umkehrzeit = spaet > g.Beginn.AddHours(1) ? spaet : g.Beginn.AddHours(4); }
        _etappe = t; _etappenauftrag = a; return t;
    }

    /// <summary>
    /// Am neuen Stück werden Seile gelegt. ANNAHME: Wie in der groben Rechnung zählt dort die Arbeit und nicht das freie Klettern (P98, P117), und sie dauert so lange, dass der Tag so lang wird, wie es beim Einteilen heißt. Verteilt wird sie auf die neuen Kletterstellen.
    /// </summary>
    private void LegtSeile(Berggruppe g, int von, int bis, double fertig, double stunden)
    {
        var neu = g.Auf.Stellen.Where(s => s.Klettern && _expeditionskarte!.Anteil(von, bis, s.FeldBis) > fertig + 1e-9).ToArray(); double minuten = neu.Sum(s => s.Minuten); if (minuten <= 0) return;
        var zwei = g.Leute.OrderBy(l => l.Koerper.MitAlter(Faehigkeit.Ausdauer)).Take(2).ToArray(); double weg = Vorausschau.Strecke(zwei, g.Auf, g.Beginn, false).Stunden + Vorausschau.Strecke(zwei, g.Ab, g.Beginn, true).Stunden;
        foreach (var s in neu) s.Seilarbeit = Math.Max(0, stunden - weg) * s.Minuten / minuten; Vorausschau.Vergiss();
    }
    /// <summary>ANNAHME: Dauern Hinweg und Rückweg am Gipfeltag länger, planen sie im steilen Fels mit Nächten in der Wand.</summary>
    private const double LangerGipfeltag = 18, WandtagHoechstens = 12;
    /// <summary>Ab hier lohnen sich Seile über dem letzten Lager: ein Zehntel Zeit gespart, oder nur halb so gefährlich.</summary>
    private const double SeileSparen = .9, SeileSicherer = .5;
    private double _etappenweg;
    /// <summary>Welchen Teil vom Stück, das sie sich vorgenommen hatten, sie heute geschafft haben. Wo sie umgekehrt sind, hört das Seil auf.</summary>
    private double Seilstueck(Bergtour t, Expedition x, Tagesauftrag a)
    {
        double tage = x.P.Aufbau.Wegtage(x.Berg.Etappe(a.Von, x.Heute, false)), fertig = x.Lager[a.Nach].Weg / tage, wollten = Math.Min(1, fertig + _etappenweg / tage), da = fertig; var g = t.Gruppen[0]; if (wollten <= fertig) return 1;
        foreach (var h in t.Gruppen) da = Math.Max(da, h.WarOben ? wollten : h.Umgekehrt && h.Weg.Stellen.Count > 0 ? Math.Min(wollten, _expeditionskarte!.Anteil(a.Von, a.Nach, h.Weg.Stellen[0].FeldVon)) : fertig);
        if (da < wollten - 1e-9) { Unterwegs.Fixseile.Loesche(g.Auf.Stellen.Where(s => s.Klettern && _expeditionskarte!.Anteil(a.Von, a.Nach, s.FeldBis) > da + 1e-9).SelectMany(s => s.Glieder).Select(y => y.Feld)); Vorausschau.Vergiss(); }
        return Math.Clamp((da - fertig) / (wollten - fertig), 0, 1);
    }

    /// <summary>Der Spieler nimmt eine Schmerztablette oder ein Aufputschmittel (P121), unterwegs aus der Medizin der Gruppe, sonst aus dem Lager. Falsch, wenn keine da ist.</summary>
    public bool NimmTablette(Tablette was)
    {
        if (Bergtour is { Fertig: false } t) return t.NimmTablette(was); if (Expedition is not { } x || x.Da.FirstOrDefault(l => l.M.Spieler) is not { } ich) return false; bool ok = x.NimmTablette(ich, was, ich.Wo, 8); if (ok) NachEntscheidung(); return ok;
    }

    /// <summary>
    /// Rechnet den Tag für alle. Ist der Spieler mit einer Gruppe unterwegs, muss seine Etappe vorher zu Ende sein. Kam sie erst an einem späteren Tag an, laufen im Rest der Expedition so viele Tage weiter.
    /// </summary>
    public void RechneTag(IReadOnlyList<Tagesauftrag>? auftraege = null) { _speichertDanach = true; try { RechneTagMitNotfall(auftraege); } finally { _speichertDanach = false; } NachEntscheidung(); }
    private bool _speichertDanach;
    /// <summary>Der Tag selbst. Das ruft nur <see cref="RechneTagMitNotfall"/>, das die Liste vorher fertig macht. Über <see cref="RechneTag(IReadOnlyList{Tagesauftrag}?)"/> wird erst danach gespeichert, wenn auch der Notfall fertig ist, sonst hier.</summary>
    private void RechneTag(List<Tagesauftrag> auftraege)
    {
        var x = Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"); if (_etappe is { Fertig: false }) throw new InvalidOperationException("Die Etappe des Spielers ist noch nicht zu Ende"); var ende = _etappe is { } t ? DateOnly.FromDateTime(t.Gruppen.Max(g => g.Jetzt).AddHours(-4)) : x.Heute;
        var mit = _etappe?.Gruppen.SelectMany(g => g.Leute).Select(m => m.Nummer).ToHashSet() ?? new(); var totgeglaubt = Totgeglaubte(_etappe); void Gilt() { foreach (var (nr, tag) in totgeglaubt) if (tag <= x.Heute) x.HaeltFuerTot(nr); }
        if (_etappe is { } such && such.Vermisste.Count > 0) { var da = such.GefundenVonUns.ToHashSet(); mit.RemoveWhere(nr => such.Vermisste.Contains(nr) && !da.Contains(nr)); x.NachDerSuche(da, such.Gruppen.Where(g => g.Stand == Gruppenstand.Gerettet).SelectMany(g => g.Leute).Select(m => m.Nummer).ToArray()); }
        x.StarbAufDerEtappe(mit, _etappe?.Verlauf.Vorfaelle); foreach (int nr in _etappe?.Gruppen.Where(g => g.Stand == Gruppenstand.SitztFest).SelectMany(g => g.Lebende).Select(m => m.Nummer).ToArray() ?? Array.Empty<int>()) x.BliebOben(nr); if (_etappe is { } gegangen) x.Erreicht(gegangen.Verlauf); var heute = x.Heute; x.Tag(auftraege); Berglawinen.AddRange(x.HoleLawinen(heute)); if (_etappe is { } fertig) x.Lager[0].Medizin += fertig.Gruppen.Sum(g => g.Medizin); _etappe = null; _etappenauftrag = null; if (Bergtour is { Fertig: true }) BeendeTour(); while (x.Heute <= ende && x.Stand == Expeditionsstand.Laeuft) { Gilt(); x.Tag(x.Vorschlag().Select(q => mit.Contains(q.Wer) ? q with { Was = Tagwerk.Ruhen, Nach = q.Von, Gruppe = 0 } : q).ToArray()); Berglawinen.AddRange(x.HoleLawinen(x.Heute.AddDays(-1))); }          // wer mit ihm unterwegs war, kommt erst an
        double reste = Math.Max(0, x.Lager[0].Rationen - x.Da.Count() * x.Gehtage); foreach (int nr in totgeglaubt.Keys) if (x.Von(nr).M.Lebt && !x.TrifftSieNoch(nr, ende)) GehtAusDemLeerenLager(x, nr, ende, ref reste);
        if (!_speichertDanach) NachEntscheidung();
    }
    /// <summary>Was an diesem Tag jeder tut, seit der letzten <see cref="BeginneSuche"/>. Damit wird der Tag danach gerechnet.</summary>
    public IReadOnlyList<Tagesauftrag> Suchauftraege { get; private set; } = Array.Empty<Tagesauftrag>();
    /// <summary>
    /// Der Spieler geht selbst suchen (RETTUNG Punkt 4): mit den Besten, die sich trauen, auf dem Weg, auf dem die Vermissten sein müssen. Wo genau sie liegen, weiß vorher niemand. Danach geht es weiter wie nach jeder Etappe.
    /// </summary>
    public Bergtour? BeginneSuche()
    {
        var x = Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"); if (x.Suchfrage is not { } s || !s.Antworten.Contains(Suchantwort.SelbstGehen)) return null; var ich = x.Da.First(l => l.M.Spieler); var fehlen = s.Wer.Select(x.Von).ToArray(); int von = s.Von;
        var mit = x.Da.Where(o => o != ich && Math.Abs(o.Wo - von) <= 1 && Notfall.Lagerhelfer.Taugt(o)).OrderBy(o => Math.Abs(o.Wo - ich.Wo)).ThenByDescending(o => o.M.Koerper.Koennen(Faehigkeit.Orientierung) + o.M.Koerper.Koennen(Faehigkeit.Ueberleben)).Take(3).Prepend(ich).ToArray(); x.AntworteSuche(Suchantwort.SelbstGehen);
        int start = Math.Max(von, ich.Wo); var auftraege = mit.Select(l => new Tagesauftrag(l.Nummer, start > von ? Tagwerk.Hinunter : Tagwerk.Suchen, start, start > von ? von : von + 1, 1)).ToArray(); foreach (var o in mit) o.Wo = start;
        // Von unten geht es bis ins obere Lager und zurück, von oben ins untere. ANNAHME: Wer im anderen Lager war, stößt am Morgen dazu
        Suchauftraege = x.Vorschlag().Where(a => auftraege.All(b => b.Wer != a.Wer)).Concat(auftraege).ToArray(); if (BeginneEtappe(auftraege) is not { } t) return null; var weg = t.Gruppen[0]; foreach (var o in mit) weg.Leute.First(l => l.Nummer == o.Nummer).Rationen = Math.Max(1.5, o.M.Rationen);
        double anteil = new Zufall($"vermisst|{fehlen[0].Nummer}|{fehlen[0].Vermisst!.Seit}").Uniform(.15, .85); t.VerstecktDort(weg, fehlen.Select(l => l.M).ToArray(), start > von ? 1 - anteil : anteil, s.Gefunden); return t;
    }

    private IReadOnlyList<int>? NimmEtappe(Expedition x, IReadOnlyList<Expeditionsteilnehmer> leute, Tagesauftrag a)
    {
        if (_etappe is not { } t || _etappenauftrag is not { } mein || a.Von != mein.Von || a.Nach != mein.Nach || leute.All(l => t.Gruppen.All(g => g.Leute.All(m => m.Nummer != l.Nummer)))) return null;
        foreach (var g in t.Gruppen) foreach (var m in g.Leute) if (leute.FirstOrDefault(l => l.Nummer == m.Nummer) is { } ich) ich.Unterwegs = (g.Jetzt - g.Beginn).TotalHours;
        x.Mehrgemacht = t.Gruppen.Any(g => g.Mehrarbeit); x.Uebernachtet = t.Gruppen.Any(g => g.BleibtOben);
        if (a.Was == Tagwerk.WegVorbereiten) { double teil = Seilstueck(t, x, a); x.WegGeschafft = teil * _etappenweg; return teil <= 0 ? Array.Empty<int>() : t.Gruppen.Where(g => g.WarOben || g.Umgekehrt).SelectMany(g => g.Leute).Where(m => m.Lebt).Select(m => m.Nummer).ToArray(); }
        return t.Gruppen.Where(g => g.WarOben || g.NurHinunter && g.Stand == Gruppenstand.AmZiel).SelectMany(g => g.Leute).Where(m => m.Lebt).Select(m => m.Nummer).ToArray();
    }

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------------------

    private void SpeichereExpedition(JsonObject stand)
    {
        if (Lernbuch is { } lb) stand["expeditionslernen"] = lb.Speichern(); if (Expedition is not { } x) return; var o = x.Speichern(Entscheiden.Bergtour.Speichern); o["linie"] = _expeditionslinie!.Speichern(); if (_expeditionskarte!.Zeltfelder is { Length: > 0 } zl) o["zelte"] = new JsonArray(zl.Select(n => (JsonNode?)n).ToArray()); if (_expeditionskarte.SchonGegangen is { Length: > 0 } sg) o["schon_gegangen"] = new JsonArray(sg.Select(n => (JsonNode?)n).ToArray()); o["stellen"] = new JsonArray(_expeditionskarte!.Lager[1..^1].Select(n => (JsonNode?)n).ToArray()); o["stellenfelder"] = new JsonArray(Enumerable.Range(1, _expeditionskarte.Lager.Length - 2).Select(i => (JsonNode?)_expeditionskarte.Feld(i)).ToArray()); o["koennen"] = new JsonArray(_expeditionskarte.Koennen.Fels, _expeditionskarte.Koennen.Eis, _expeditionskarte.Koennen.Hoehe);
        // Wer unten eine Route nimmt oder wechselt, hat neu gepackt. Die alte Tour steht noch im Spielstand, ihre Leute gelten dann nicht mehr (FIX-12, sonst lagen nach dem Laden die alten Sachen im Rucksack)
        var alte = Bergtour?.Gruppen.SelectMany(g => g.Leute).Where(m => x.Leute.FirstOrDefault(l => l.Nummer == m.Nummer) is { } l && !ReferenceEquals(l.M, m)).Select(m => m.Nummer).Distinct().ToArray(); if (alte is { Length: > 0 }) o["neu_gepackt"] = new JsonArray(alte.Select(n => (JsonNode?)n).ToArray());
        if (_etappenauftrag is { } a) o["etappe"] = new JsonArray(a.Wer, (int)a.Was, a.Von, a.Nach, a.Gruppe, a.Leicht ? 1 : 0, _etappenweg); stand[ExpeditionImStand] = o;
    }
    /// <summary>An welchen Stellen des Wegs die Lager stehen. Läuft die Route auf der Karte seit dem Speichern anders, zählt das Feld, auf dem das Lager steht (in Ständen von vorher das der Zelte), und sonst die nächste Stelle der neuen Linie (FIX-13 E).</summary>
    private int[] Lagerstellen(Bewegung.Weg hinauf, JsonObject o)
    {
        var g = Gelaende!; var stellen = o["stellen"]!.AsArray().Select(n => n!.GetValue<int>()).ToArray(); bool genau = o["stellenfelder"] is JsonArray; var felder = genau ? o["stellenfelder"]!.AsArray().Select(f => f!.GetValue<int>()).ToArray() : o["lager"]!.AsArray().Select(l => l!["feld"]!.GetValue<int>()).ToArray(); if (felder.Length < stellen.Length) return stellen; felder = felder[^stellen.Length..]; int n = hinauf.Stellen.Count;
        bool Passt(int i) => stellen[i] >= 1 && stellen[i] < n && hinauf.Stellen[stellen[i] - 1].FeldBis is var f && (f == felder[i] || !genau && g.SindNachbarn(f, felder[i])); if (Enumerable.Range(0, stellen.Length).All(Passt)) return stellen;
        var neu = new int[stellen.Length]; for (int i = 0; i < neu.Length; i++) neu[i] = Math.Clamp(hinauf.StelleBei(g, felder[i]), i == 0 ? 1 : neu[i - 1] + 1, Math.Max(1, n - neu.Length + i)); return neu;
    }
    /// <summary>Nach der Tour laden, denn die laufende Etappe des Spielers steht dort.</summary>
    private void LadeExpedition(JsonObject stand, Zufall wuerfel)
    {
        VergissExpedition(); Lernbuch = stand["expeditionslernen"] is JsonObject lb ? Karriere.Fern.Expeditionslernen.Laden(lb, new(Karriereregeln.Daten["fern"])) : null; if (stand[ExpeditionImStand] is not JsonObject o) return;
        try
        {
            _expeditionslinie = Linie.Laden(o["linie"]!.AsObject(), Gelaende!); var hinauf = _expeditionslinie.Weg(Gelaende!, Unterwegs.Regeln, false, Welt!.Jahr.Steht); _expeditionskarte = Karte(hinauf, Lagerstellen(hinauf, o), _expeditionslinie, o["koennen"] is JsonArray kn ? (kn[0]!.GetValue<int>(), kn[1]!.GetValue<int>(), kn[2]!.GetValue<int>()) : default); if (o["zelte"] is JsonArray zl) _expeditionskarte.Zeltfelder = zl.Select(n => n!.GetValue<int>()).ToArray(); if (o["schon_gegangen"] is JsonArray sg) _expeditionskarte.SchonGegangen = sg.Select(n => n!.GetValue<int>()).ToArray();
            // Wer gerade auf einer Etappe ist, den gibt es nur einmal: Er kommt aus der Tour
            var unterwegs = Bergtour?.Gruppen.SelectMany(g => g.Leute).GroupBy(m => m.Nummer).ToDictionary(m => m.Key, m => m.First()) ?? new(); if (o["neu_gepackt"] is JsonArray np) foreach (var n in np) unterwegs.Remove(n!.GetValue<int>());
            Expedition = Verbinde(Leiten.Expedition.Laden(o, Expeditionsplaner, Koerperregeln, Gemuetsregeln, Basislagerregeln, _expeditionskarte, wuerfel, m => unterwegs.TryGetValue(m["nr"]!.GetValue<int>(), out var da) ? da : Entscheiden.Bergtour.LadeMitglied(m, (nr, a) => Geher(nr, a), Eigenschaften, Welt), Beziehungen, Abnutzung, Welt!.Jahr.FunkspruchKommtDurch));
            if (o["etappe"] is JsonArray e && Bergtour is not null) { var z = e.Take(6).Select(n => n!.GetValue<int>()).ToArray(); _etappenweg = e.Count > 6 ? e[6]!.GetValue<double>() : 0; _etappenauftrag = new Tagesauftrag(z[0], (Tagwerk)z[1], z[2], z[3], z[4], z[5] == 1); _etappe = Bergtour; foreach (var g in Bergtour.Gruppen.Where(g => g.Auftrag)) g.Leiter ??= Expedition.Jetzt(Expedition.Chef); }
        }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException or System.Text.Json.JsonException)
        { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
