using System.Text.Json.Nodes;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

// Wer nah und wer fern gerechnet wird, was zwei Teams am selben Berg miteinander zu tun haben, und was eine Tour in der Welt hinterlässt (WM0.2, P91, P93, P115 bis P117, P312)
public sealed partial class Zeitthema
{
    /// <summary>
    /// Ein Team aus der Welt, das auf der Karte des Spielers klettert. Wer beim Betreten schon unterwegs war, kam von den fernen Touren und geht am Ende auch dorthin zurück. Wer später ankommt, beginnt gleich hier.
    /// </summary>
    private sealed class Nah
    {
        public required int Nr; public required bool VonFern; public string Route = ""; public DateOnly Ab, Bis; public int Rueckweg, Versuche, TeamNr;
        public Bergtour? Tour; public Fernausgang? Aus;
        /// <summary>Eine große Expedition mit Lagern (Anfrage 22), und ihr Team auf der Karte, sobald sie begonnen hat.</summary>
        public bool Gross; public Team? Team;
        /// <summary>Wie es ihnen ging, als sie losgingen, damit eine alte Verletzung nicht als neue zählt.</summary>
        public SortedDictionary<int, JsonObject> Koerper = new();
    }
    private readonly SortedDictionary<int, Nah> _nahe = new();
    private readonly SortedDictionary<string, List<int>> _amBerg = new(StringComparer.Ordinal);
    /// <summary>Bis zu welchem Tag eine Karte nachgeholt ist, damit derselbe Stein nicht zweimal fällt.</summary>
    private readonly SortedDictionary<string, DateOnly> _nachgeholt = new(StringComparer.Ordinal);
    /// <summary>Die Karte, auf der der Spieler gerade ist, leer sonst.</summary>
    private string _hier = ""; private long _tick;
    private Kartenlager? _karten; public Kartenlager Karten => _karten ??= new Kartenlager(K.Kern.Wurzel);
    private Blattregal? _regal; private Blattregal Regal => _regal ??= Blattregal.Von(K.Kern);

    private void VerbindeBerg()
    {
        K.Fragen.BeiAntwort("zeit/zusammen", (q, w) => { var nr = q.Angabe.Split(' ').Select(x => int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); if (K.Fahrten.Finde(nr[0]) is { } a && K.Fahrten.Finde(nr[1]) is { } b) Melde(new KonkurrenzAmBerg(a, b, w == 0)); });
        Auf<AmBergAngekommen>(m => { Bei(m.Fahrt.Ziel).Add(m.Fahrt.Nr); SindAndereDa(m.Fahrt); });
        Auf<VomBergZurueck>(m => { if (_amBerg.TryGetValue(m.Fahrt.Ziel, out var l)) { l.Remove(m.Fahrt.Nr); if (l.Count == 0) _amBerg.Remove(m.Fahrt.Ziel); } });
        Auf<FahrtVorbei>(m => { if (K.Spieler != 0 && m.Fahrt.Leute.Contains(K.Spieler) && _hier.Length == 0 && K.Seiten.SpieltAmBerg) { K.Kern.VerlasseBerg(); Karten.VergissAlle(); } });
        VerbindeMitlaufBerg(); Faellig("zeit/tag", _ => NeuerTag()); Faellig("zeit/daheim", v => NahDaheim((int)v.Zahl));
    }

    /// <summary>Spielt der Spieler diese Fahrt selbst am Berg?</summary>
    private bool SpieltSelbst(Fahrt f) => !K.Expeditionen.FirmaVonSelbst(f) && K.Seiten.SpieltAmBerg && K.Spieler != 0 && f.Leute.Contains(K.Spieler);

    private List<int> Bei(string ziel) { if (!_amBerg.TryGetValue(ziel, out var l)) _amBerg[ziel] = l = new(); return l; }
    public override IReadOnlyList<Fahrt> WerIstAm(string ziel) => _amBerg.TryGetValue(ziel, out var l) ? l.Select(K.Fahrten.Finde).OfType<Fahrt>().Where(f => f.Stand == Fahrtstand.AmBerg).ToArray() : Array.Empty<Fahrt>();

    // ---- Nah oder fern ------------------------------------------------------------------------------------------------------------

    public override void RechneBerg(Fahrt f)
    {
        if (K.Expeditionen.RechneFirma(f)) return; if (WartetAufSpieler(f)) return; var schluss = GehtSchief(f);
        // Im selben Stück wie der Spieler klettert man auf seiner Karte. Nachbarstücke rechnen fern, das sind dieselben Regeln und dieselben Würfe (P122). Große Expeditionen kommen mit Lagern und Hochträgern auf die Karte (Anfrage 22)
        if (_hier.Length > 0 && K.Kern.Gemeinschaft is not null && Regal.KarteVon(f.Ziel) == _hier && (f.Art is Fahrtart.Tour or Fahrtart.Klettergarten || f.Art == Fahrtart.Expedition && K.Expeditionen.Von(f.Nr) is not null) && Waehle(f) is { } route)
        {
            double g = K.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage; int zurueck = (int)Math.Ceiling(g * FernR.RueckmarschMal); var ab = f.BergAb.AddDays((int)Math.Ceiling(g) + (K.Expeditionen.Anmarsch(f.Nr)?.Ruhetage ?? 0)); if (ab < K.Heute) ab = K.Heute; var bis = f.BergBis.AddDays(-zurueck);
            _nahe[f.Nr] = new Nah { Nr = f.Nr, VonFern = false, Route = route, Ab = ab, Bis = bis < ab ? ab : bis, Rueckweg = zurueck, Gross = f.Art == Fahrtart.Expedition }; return;
        }
        RechneFern(f);
    }
    private void RechneFern(Fahrt f) { if (_trifftAm.TryGetValue(f.Nr, out var tag)) K.Fern.RechneBis(f, tag); else K.Fern.Rechne(f); }

    /// <summary>Steht im Plan keine Route, die es auf dieser Karte gibt, nehmen sie eine bekannte, die zu ihnen passt, nach derselben Regel wie die fernen Teams.</summary>
    private string? Waehle(Fahrt f)
    {
        var g = K.Kern.Gelaende!; if (f.Route.Length > 0) return g.Route(f.Route) is { Felder.Length: > 1 } ? f.Route : null;
        var l = K.Fern.Routen(f.Ziel).Where(r => r.Bekannt && g.Route(r.Id) is { Felder.Length: > 1 }).ToArray(); if (l.Length == 0) return null;
        double Mitte(Faehigkeit x) { var k = f.Leute.Select(w => K.Leute.Koennen(w, x)).ToArray(); return (k.Max() + k.Min()) / 2; } double fels = Mitte(Faehigkeit.Fels), eis = Mitte(Faehigkeit.Eis); double Luft(Fernroute r) => Math.Min(fels - r.Fels, eis - r.Eis);
        var geht = l.Where(r => Luft(r) >= FernR.Reserve).ToArray(); if (geht.Length == 0) return l.MaxBy(Luft)!.Id; double wurf = Fest("route", f.Nr, K.Heute) * geht.Sum(r => 1 / (1 + Luft(r))); foreach (var r in geht) if ((wurf -= 1 / (1 + Luft(r))) < 0) return r.Id; return geht[^1].Id;
    }

    // ---- Der Spieler kommt und geht (P115, P116, Anfragen 2 und 10) -----------------------------------------------------------------

    /// <summary>Der Spieler geht gerade selbst auf ein Abenteuer. Eine Bergkarte braucht es dafür nicht (F31).</summary>
    private bool _abenteuer;
    private bool BetrittAbenteuer(Fahrt f)
    {
        if (!HatKarte(f.Ziel)) return false; var k = K.Kern; var leute = f.Leute.Where(K.Bestand.Lebt).ToArray(); foreach (int a in leute) foreach (int b in leute) if (a != b) k.Beziehungen.Setze(a, b, K.Beziehungen.Vertrauen(a, b), K.Beziehungen.Sympathie(a, b)); k.KoerperAusDerWelt(leute); return _abenteuer = true;
    }

    public override bool BetrittBerg()
    {
        if (K.SpielerAmBerg is { } reise && Karriereregeln.IstAbenteuer(reise.Ziel)) return _abenteuer || BetrittAbenteuer(reise);
        if (K.SpielerAmBerg is not { } f || Regal.KarteVon(f.Ziel) is not { } karte || !Karten.GibtEs(karte)) return false; if (_hier == karte) { Haenge(); return true; } if (_hier.Length > 0) VerlaesstBerg();
        var geladen = Karten.Hole(karte); if (geladen.Gelaende is not { } gelaende) return false; var k = K.Kern; k.Uebernimm(geladen.Massiv!, gelaende.Mit(Geschichte(gelaende.Grund))); int jahr = Math.Clamp(K.Heute.Year, Weltjahr.Erstes, Weltjahr.Letztes); k.BaueWelt(jahr, K.Saat, f.Ziel);
        // Was sie voneinander halten, nehmen sie mit an den Berg (Anfrage 4)
        foreach (int a in f.Leute) foreach (int b in f.Leute) if (a != b) k.Beziehungen.Setze(a, b, K.Beziehungen.Vertrauen(a, b), K.Beziehungen.Sympathie(a, b));
        var da = K.Fern.AufDieKarte(); var letzter = _nachgeholt.TryGetValue(karte, out var n) ? n : DateOnly.MinValue; if (K.Fern.SeileBis(karte) is var sb && sb > letzter) letzter = sb; var frueh = K.Heute.AddDays(-365); k.HoleBergNach(frueh, K.Heute, letzter > frueh ? letzter : frueh); _nachgeholt[karte] = K.Heute;
        _hier = karte; k.BeginneMitAnderen(K.Heute, false); foreach (var (fahrt, tour) in da) { _nahe[fahrt.Nr] = new Nah { Nr = fahrt.Nr, VonFern = true, Tour = tour, Route = fahrt.Route }; } Haenge();
        if (Z.Stueck(f.Ziel) is { } stueck) Karten.Bereite(stueck.Nachbarn.Select(x => Z.StueckNr(x.Stueck)?.Ziele.Select(Regal.KarteVon).FirstOrDefault(y => y is not null)).OfType<string>(), karte);
        KennenDieGegend(f.Leute); _tick = Merke(K.Heute.AddDays(1), "zeit/tag"); Melde(new KarteGewechselt(karte)); HoleWartende(); return true;
    }

    /// <summary>
    /// Was sie von diesen Bergen schon kennen: jede Route, die sie selbst geklettert sind, und an ihren Hausbergen 90 % der Felder aller bekannten Routen. Wer umgezogen ist, kennt die neuen erst nach zwölf Monaten (P82, P205).
    /// </summary>
    private void KennenDieGegend(IEnumerable<int> leute)
    {
        if (K.Kern.Welt is not { } welt || K.Kern.Gelaende is not { } g) return; var seit = K.Heute.AddMonths(-K.Regeln.Daten["umziehen"].GetProperty("hausberge_bekannt_nach_monaten").GetInt32());
        foreach (int w in leute.Where(K.Bestand.Lebt))
        {
            var karte = welt.Karte(w); bool wohnt = K.Leute.WohntDortSeit(w) <= seit; var nah = new Dictionary<string, bool>(StringComparer.Ordinal);
            foreach (var r in g.Routen)
            {
                if (K.Leute.Eingeuebt(w, r.Id).Geklettert) { karte.Geklettert(r.Felder); continue; } if (!wohnt || welt.Jahr.Routen[r.Nr] != Routenstand.Bekannt || K.Regeln.Berge.Finde(r.Ziel) is null) continue;
                if (!nah.TryGetValue(r.Ziel, out bool hier)) nah[r.Ziel] = hier = IstHausberg(w, r.Ziel); if (hier) karte.Geklettert(r.Felder.Where(f => Fest("hausberg", w * 1_000_003 + f) < HausbergKennt));
            }
        }
    }
    private const double HausbergKennt = .9;

    /// <summary>Stellt alle Teams der Welt, die noch klettern, zu den anderen am Berg. Die Seite kann die Gemeinschaft neu begonnen haben, dann kommen sie dort wieder dazu.</summary>
    private void Haenge()
    {
        if (K.Kern.Gemeinschaft is not { } x) return; foreach (var n in _nahe.Values) if (n.Team is { AmBerg: true } g && !x.Teams.Any(y => ReferenceEquals(y.Expedition, g.Expedition))) { n.Team = K.Kern.StelleDazu(g); n.TeamNr = n.Team.Nr; }
        foreach (var n in _nahe.Values) if (n.Tour is { Fertig: false } t && !x.Teams.Any(y => ReferenceEquals(y.Tour, t)) && K.Fahrten.Finde(n.Nr) is { } f) n.TeamNr = K.Kern.StelleDazu(t, f.Ziel, n.Route, WollenSie(f), 1).Nr;
    }

    /// <summary>Jeden Morgen, solange der Spieler am Berg ist: Wer fertig ist, trägt seine Folgen in die Welt, und wer unten wartet, geht bei gutem Wetter los.</summary>
    private void NeuerTag()
    {
        if (_hier.Length == 0) return; _tick = Merke(K.Heute.AddDays(1), "zeit/tag"); var k = K.Kern; Haenge(); k.AndereBis(K.Heute); foreach (var n in _nahe.Values.ToArray()) Weiter(n, false); KoppleTeams();
    }

    private void Weiter(Nah n, bool zuEnde)
    {
        if (K.Fahrten.Finde(n.Nr) is not { Stand: Fahrtstand.AmBerg } f) { _nahe.Remove(n.Nr); return; } var k = K.Kern;
        if (n.VonFern) { if (n.Tour is { } t0 && (zuEnde || t0.Fertig)) { _nahe.Remove(n.Nr); K.Fern.RechneZuEnde(f, t0); } return; }
        if (n.Aus is not null) return; if (n.Gross) { Grosse(n, f, zuEnde); return; }
        if (n.Tour is { } t)
        {
            if (zuEnde) Fernlauf.LaufeBis(t, _trifftAm.TryGetValue(n.Nr, out var sch) ? sch : null); if (!t.Fertig && !zuEnde) return; var a = Ausgang(n, f, t); n.Tour = null; n.Versuche++; bool heil = a.Ereignisse.Count == 0;
            Folgen(f, a); if (a.Geschafft) Eroeffne(n, f, a); var wieder = a.Ende.AddDays(1 + FernR.Ruhetage);
            if (!a.Geschafft && heil && n.Versuche < FernR.Versuche && wieder <= n.Bis && !zuEnde) { n.Ab = wieder; return; } Fertig(n, a); return;
        }
        if (zuEnde) { _nahe.Remove(n.Nr); RechneFern(f); return; }
        if (K.Heute > n.Bis) { Fertig(n, new Fernausgang { Ende = K.Heute }); return; } if (K.Heute < n.Ab || k.Gemeinschaft is null) return;
        var r = k.Gelaende!.Route(n.Route)!; var (auf, ab) = k.Wege(r); double stunden = auf.Stellen.Sum(s => s.Minuten) / 60 + ab.Stellen.Sum(s => s.Minuten) / 60; int tage = Math.Max(1, (int)Math.Ceiling(stunden / FernR.StundenJeTag)); var w = k.Welt!; bool letzte = K.Heute.AddDays(tage) > n.Bis;
        var leute = f.Leute.Where(K.Bestand.Lebt).ToArray(); if (leute.Length == 0) { Fertig(n, new Fernausgang { Ende = K.Heute }); return; }
        var quelle = w.Vorhersage.Ausruestung(leute.Count(), leute.Any(l => Wesenszuege.Von(K.Bestand[l].Kletterer, K.Kern.Eigenschaften).Hat(Wesen.Vorsichtig)), stunden); double risiko = leute.Max(l => K.Bestand[l].Kletterer[Faehigkeit.Risiko]);
        if (w.VorhersageFuerGipfel(r.Felder[^1], K.Heute, letzte ? 1 : Math.Min(tage, Math.Max(1, w.Vorhersage.Reichweite(w.Zone, K.Heute.Year, quelle, risiko))), tage / 2, quelle, risiko).Any(p => p != Phase.Gut)) return;
        foreach (int a in leute) foreach (int b in leute) if (a != b) k.Beziehungen.Setze(a, b, K.Beziehungen.Vertrauen(a, b), K.Beziehungen.Sympathie(a, b));
        KennenDieGegend(leute); k.KoerperAusDerWelt(leute); n.Koerper = new(leute.Select(w => (w, O: k.Koerper(w).Speichern())).Where(x => x.O.Count > 0).ToDictionary(x => x.w, x => x.O)); var gewicht = Zielwert.Fuer(K, leute, f.Ziel, n.Route);
        var team = k.LegeTeamAn(leute, n.Route, K.Heute, gewicht.Min(), WollenSie(f), false, Math.Max(1, n.Bis.DayNumber - K.Heute.DayNumber)); foreach (var m in team.Leute) m.Ziel = gewicht[Array.IndexOf(leute, m.Nummer)]; (n.Tour, n.TeamNr) = (team.Tour, team.Nr);
    }

    /// <summary>Eine große fremde Expedition auf der Karte des Spielers: Sie baut dort ihre Lager und läuft Tag für Tag nach denselben Regeln wie seine.</summary>
    private void Grosse(Nah n, Fahrt f, bool zuEnde)
    {
        var k = K.Kern; if (n.Team is null)
        {
            if (zuEnde) { _nahe.Remove(n.Nr); RechneFern(f); return; } if (K.Heute > n.Bis) { Fertig(n, new Fernausgang { Ende = K.Heute }); return; } if (K.Heute < n.Ab || k.Gemeinschaft is null) return; var leute = f.Leute.Where(K.Bestand.Lebt).ToArray(); if (leute.Length == 0) { Fertig(n, new Fernausgang { Ende = K.Heute }); return; }
            foreach (int a in leute) foreach (int b in leute) if (a != b) k.Beziehungen.Setze(a, b, K.Beziehungen.Vertrauen(a, b), K.Beziehungen.Sympathie(a, b)); KennenDieGegend(leute); k.KoerperAusDerWelt(leute); var plan = K.Expeditionen.Von(f.Nr)!; var ziele = Zielwert.Fuer(K, leute, f.Ziel, n.Route); var mit = leute.Select((w, i) => { var m = k.Mitglied(w, K.Geld.FuerDenBerg(w, f.Leute), 6); m.Ziel = ziele[i]; return m; }).ToList(); List<Mitglied> traeger;
            try { traeger = plan.HochtraegerZahl > 0 ? k.StelleHochtraeger(f.Ziel, plan.Hochtraeger, k.Gelaende!.Z[k.Gelaende.Route(n.Route)!.Felder[0]], K.Heute, K.Expeditionen.SeiteVon(f) is { Length: > 0 } seite ? seite : null) : new(); } catch (ArgumentException) { traeger = new(); }
            int leiter = K.Bestand.Lebt(f.Leiter) ? f.Leiter : leute.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(); n.Team = k.LegeExpeditionAn(leiter, mit.Concat(traeger).ToArray(), traeger.Select(t => t.Nummer).ToHashSet(), n.Route, K.Heute, Math.Max(10, n.Bis.DayNumber - K.Heute.DayNumber + 1), plan.Flaschen > 0, WollenSie(f), K.Expeditionen.GehoertWem(f.Nr), K.Expeditionen.MitGipfelplatz(f), plan.Flaschen > 0 ? K.Expeditionen.WerOhneGeht(leiter, leute, f.Ziel) : null);
            if (n.Team is null) { foreach (var t in traeger) if (k.Kartei.Finde(t.Nummer) is { } h) k.Kartei.Entferne(h); _nahe.Remove(n.Nr); RechneFern(f); return; } n.Team.Expedition!.GiltBis = K.Expeditionen.GiltBis(f.Nr); n.TeamNr = n.Team.Nr; return;
        }
        var e = n.Team.Expedition!; if (zuEnde) for (int i = 0; e.Stand == Expeditionsstand.Laeuft && i < 400 && !(_trifftAm.TryGetValue(n.Nr, out var schluss) && e.Heute >= schluss); i++) e.Tag(); if (e.Stand == Expeditionsstand.Laeuft && !zuEnde) return; GrosseFertig(n, f);
    }
    /// <summary>Was aus ihr geworden ist, geht in die Welt: Tote, Verletzte, was sie voneinander halten, der Gipfel und die Familien der toten Hochträger. ANNAHME: Gelernt haben sie dabei nichts, das Lernbuch am Berg gibt es nur für das Team des Spielers.</summary>
    private void GrosseFertig(Nah n, Fahrt f)
    {
        Abrechnen(n.Nr, true); var k = K.Kern; var e = n.Team!.Expedition!; var oben = e.Leute.Where(t => t.WarOben && !t.Hochtraeger).Select(t => t.Nummer).Order().ToArray(); var a = new Fernausgang { Ende = e.Heute, Oben = e.Berg.OhneGipfel ? Array.Empty<int>() : oben, Durch = oben, Geschafft = oben.Length > 0, Versuche = Math.Max(1, e.Versuche), Flaschen = e.Plan.Flaschen, Ohne = e.Plan.Ohne.ToArray(), Gipfeltag = oben.Length > 0 && e.Gipfel.Count > 0 ? e.Gipfel.Min(x => x.Tag) : null };
        a.Hoechster = a.Geschafft && !e.Berg.OhneGipfel ? K.Regeln.Berge[f.Ziel].Hoehe : e.Lager.Where(x => x.Steht).Max(x => x.Hoehe); foreach (var t in e.Leute.Where(t => !t.Hochtraeger)) { if (!K.Bestand.Lebt(t.Nummer)) continue; if (!t.M.Lebt) K.Leute.Stirbt(t.Nummer, t.Vermisst is null ? Todesart.AmBerg : Todesart.Verschollen, f.Ziel, t.M.Koerper.Ursache, t.Tod?.Tag); else { K.Leute.VomBerg(t.Nummer, t.M.Koerper, f.Ziel); K.Geld.NachDerTour(t.Nummer, t.M.Geher.Ausstattung); } }
        foreach (int x in f.Leute) foreach (int y in f.Leute) if (x != y && K.Bestand.Lebt(x) && K.Bestand.Lebt(y)) { double v = k.Beziehungen.Vertrauen(x, y) - K.Beziehungen.Vertrauen(x, y), s = k.Beziehungen.Sympathie(x, y) - K.Beziehungen.Sympathie(x, y); if (Math.Abs(v) >= .05 || Math.Abs(s) >= .05) K.Beziehungen.Aendere(x, y, Math.Round(v, 2), Math.Round(s, 2)); }
        Melde(new FerneTourVorbei(f, a.Hoechster, 0, a.Versuche, true, e.Leute.Count(t => t.Hochtraeger && !t.M.Lebt))); if (a.Geschafft) Eroeffne(n, f, a); K.Expeditionen.HochtraegerAmBerg(f, e.Leute.Where(t => t.Hochtraeger && t.M.Lebt).Select(t => t.M.Wer).ToArray()); k.RaeumeExpedition(e); n.Team = null; Fertig(n, a);
    }

    /// <summary>Was auf der Karte geschah, in derselben Form wie bei einer fernen Tour.</summary>
    private Fernausgang Ausgang(Nah n, Fahrt f, Bergtour t)
    {
        var leute = f.Leute.ToArray(); var r = K.Kern.Gelaende!.Route(n.Route)!; var paare = new List<(int, int, double, double)>(); foreach (int a in leute) foreach (int b in leute) if (a != b && K.Bestand.Lebt(a) && K.Bestand.Lebt(b)) paare.Add((a, b, K.Beziehungen.Vertrauen(a, b), K.Beziehungen.Sympathie(a, b)));
        var x = new Fernfahrt { Nr = f.Nr, Karte = _hier, Route = n.Route, Ziel = f.Ziel, Leiter = f.Leiter, Leute = leute, Ab = n.Ab, Bis = n.Bis, Rueckweg = n.Rueckweg, Expedition = false, Koerper = n.Koerper };
        return new Fernlauf(x, leute.Select(w => K.Bestand[w].Kletterer).ToArray(), FernR, K.Saat, paare, _ => false).Auf(K.Kern).VonDerKarte(t, r.Felder[0], r.Felder[^1]);
    }

    /// <summary>Tote, Verletzte, was sie gelernt haben und was sie jetzt voneinander halten (Anfragen 2 und 8).</summary>
    private void Folgen(Fahrt f, Fernausgang a)
    {
        foreach (var e in a.Ereignisse) if (e.Art != Fernart.Verletzt) K.Leute.Stirbt(e.Wer, e.Art == Fernart.Tot ? Todesart.AmBerg : Todesart.Verschollen, f.Ziel, (Todesursache)e.Zahl, e.Tag); else if (K.Bestand.Lebt(e.Wer)) Verletze(e.Wer, (Zustandsart)(e.Zahl / 10), (Stufe)(e.Zahl % 10), e.Tage);
        Einsaetze(f); foreach (var (kosten, fuer) in a.Rettung) Gerettet(f, fuer, kosten); Anlaesse(f, a.Anlaesse.Concat(VomKern(f)).ToArray()); Lawinen(f, a.Lawinen);
        foreach (var (wer, was) in a.Gelernt) if (was.Length > 0 && K.Bestand.Lebt(wer)) Melde(new AmBergGelernt(wer, was)); foreach (var (wer, zu, v, s) in a.Folgen) if (K.Bestand.Lebt(wer) && K.Bestand.Lebt(zu)) K.Beziehungen.Aendere(wer, zu, v, s);
    }
    public void Gerettet(Fahrt f, IReadOnlyList<int> leute, int kosten)
    {
        var da = leute.Where(w => f.Leute.Contains(w) && K.Bestand.Lebt(w)).ToArray(); if (da.Length == 0) return;
        if (kosten > 0) K.Geld.BezahleRettung(da, f.Ziel, kosten); foreach (int w in da) K.Geld.Entschuldige(w, f.Nr);
    }
    /// <summary>Was auf der Karte des Spielers zwischen den Leuten dieser Fahrt geschah.</summary>
    private Notfall.Berganlass[] VomKern(Fahrt f) { var l = K.Kern.Berganlaesse; var aus = l.Where(a => f.Leute.Contains(a.Wem) || f.Leute.Contains(a.Von)).ToArray(); l.RemoveAll(aus.Contains); return aus; }
    /// <summary>Welche Lawinen jemanden dieser Fahrt erfasst haben, von der Karte und aus der Ferne (Anfrage 80). Nummer 0 heißt niemand.</summary>
    public void Lawinen(Fahrt f, IReadOnlyList<Tourlawine> fern) { foreach (var x in Lawinen(f, K.Kern.Berglawinen, fern)) Melde(x); }
    /// <param name="l">Was auf der Karte geschah. Was zu dieser Fahrt gehört, wird herausgenommen.</param>
    private static LawineAmBerg[] Lawinen(Fahrt f, List<Tourlawine> l, IReadOnlyList<Tourlawine> fern)
    {
        var hier = l.Where(x => x.Was.Erfasst.Concat(x.Was.Daneben).Any(f.Leute.Contains)).ToArray(); l.RemoveAll(hier.Contains); int[] Nur(int[] wer) => wer.Where(f.Leute.Contains).ToArray();
        return fern.Concat(hier).Where(x => Nur(x.Was.Erfasst).Length > 0).Select(x => new LawineAmBerg(f, x.Tag, (int)x.Was.Stufe, Math.Max(0, x.Was.Vorn), Math.Max(0, x.Was.Ausgeloest), Nur(x.Was.Erfasst), Nur(x.Was.Daneben), x.Gewarnt, x.Was.Gang switch { Bewegung.Abstand.Einzeln => "einzeln", Bewegung.Abstand.MitAbstand => "abstand", _ => x.Was.AmSeil ? "seil" : "zusammen" })).ToArray();
    }
    public void Anlaesse(Fahrt f, IReadOnlyList<Notfall.Berganlass> anlaesse)
    {
        if (anlaesse.Count == 0) return; Melde(new AnlaesseAmBerg(f, anlaesse)); var hilfe = anlaesse.Where(a => a.Art == Notfall.Berganlassart.Gerettet).ToArray();
        int[] gerettet = hilfe.Select(a => a.Wem).Where(w => w > 0 && f.Leute.Contains(w) && K.Bestand.Lebt(w)).Distinct().Order().ToArray(), retter = hilfe.Select(a => a.Von).Where(w => w > 0 && K.Bestand.Finde(w) is not null && K.Bestand.Lebt(w) && !gerettet.Contains(w)).Distinct().Order().ToArray();
        if (gerettet.Length + retter.Length > 0) Melde(new RettungAmBerg(f, gerettet, retter));
    }
    /// <summary>Die Einsätze auf der Karte des Spielers, die dieser Fahrt galten (Anfrage 37).</summary>
    private void Einsaetze(Fahrt f)
    {
        var l = K.Kern.Einsaetze; for (int i = 0; i < l.Count; i++) if (l[i].Fuer.Any(f.Leute.Contains)) { Gerettet(f, l[i].Fuer, (int)Math.Round(l[i].KostenM)); l.RemoveAt(i--); }
    }

    private void Verletze(int wer, Zustandsart art, Stufe stufe, int tage) { Melde(new AmBergVerletzt(wer, art, stufe, tage)); if (stufe >= Stufe.Mittel) K.Leute.Verletze(wer, K.Heute.AddDays(tage), (int)stufe); }

    private void Eroeffne(Nah n, Fahrt f, Fernausgang a)
    {
        if (K.Fern.Routen(f.Ziel).FirstOrDefault(r => r.Id == n.Route) is not { Bekannt: false } || !a.Durch.Any(K.Bestand.Lebt)) return;
        K.Fern.NeueRoute(n.Route, f.Ziel, "", K.Kern.Gelaende!.Route(n.Route)!.Felder, a.Durch, a.Gipfeltag ?? K.Heute); _neu.Add(n.Route);
    }

    /// <summary>Jemand holt sie heute weg, mitten in der Tour oder auf dem Weg. Was bis heute geschah, gilt (FIX-9, Anfrage 24).</summary>
    private bool HoltSieWeg(Fahrt f)
    {
        if (!_nahe.TryGetValue(f.Nr, out var n)) return K.Fern.BrichAb(f); if (n.Team is not null) { GrosseFertig(n, f); NahDaheim(f.Nr); return true; } if (n.Tour is { } t) K.Kern.Gemeinschaft?.Entlasse(t);
        if (n.VonFern) { _nahe.Remove(f.Nr); if (n.Tour is { } t0) K.Fern.RechneZuEnde(f, t0); return K.Fern.BrichAb(f); }
        if (n.Tour is { } t1) { n.Aus = Ausgang(n, f, t1); n.Tour = null; Folgen(f, n.Aus); if (n.Aus.Geschafft) Eroeffne(n, f, n.Aus); } if (n.Aus is null) { _nahe.Remove(f.Nr); return false; } NahDaheim(f.Nr); return true;
    }

    private void Fertig(Nah n, Fernausgang a) { n.Aus = a; Merke(K.Heute.AddDays(n.Rueckweg), "zeit/daheim", 0, n.Nr); }
    private void NahDaheim(int nr)
    {
        if (!_nahe.Remove(nr, out var n) || n.Aus is not { } a || K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.AmBerg } f) return; if (a.Zelt) K.Geld.ZahlenZelt(f); bool neu = a.Geschafft && _neu.Remove(n.Route);
        BeendeBerg(f, new Bergergebnis(a.Oben.Where(f.Leute.Contains).ToArray(), a.Oben.Length > 0 || a.Geschafft ? a.Gipfeltag : null, n.Route, neu, a.Flaschen) { Ohne = a.Ohne });
    }
    /// <summary>Routen, die ein Team auf der Karte des Spielers als Erstes geklettert hat und mit denen es noch nicht zurück ist.</summary>
    private readonly SortedSet<string> _neu = new(StringComparer.Ordinal);

    public override void VerlaesstBerg()
    {
        if (_hier.Length == 0) return; foreach (var n in _nahe.Values.ToArray()) if (n.Aus is null) Weiter(n, true);
        if (K.Kern.Gelaende is not null && K.Kern.Welt is not null) K.Fern.VonDerKarte(); K.Vormerkliste.Streiche(_tick); _nachgeholt[_hier] = K.Heute; _hier = ""; K.Kern.BeendeMitAnderen();
    }

    // ---- Eine Tour ist zu Ende ------------------------------------------------------------------------------------------------------

    public override void BeendeBerg(Fahrt f, Bergergebnis ergebnis)
    {
        if (_hier.Length > 0 && SpieltSelbst(f)) Abrechnen(f.Nr, true); _trifft.Remove(f.Nr); _trifftAm.Remove(f.Nr); if (_hier.Length > 0 && SpieltSelbst(f)) { SpielerFolgen(f, ergebnis); VerlaesstBerg(); } if (_abenteuer && SpieltSelbst(f)) { _abenteuer = false; SpielerFolgen(f, ergebnis); K.Kern.Abenteuerlernbuch = null; }
        if (ergebnis.Oben.Count > 0 && !K.Ruhm.SchonGeschafft(f.Ziel)) foreach (var g in WerIstAm(f.Ziel)) if (g != f && _nahe.GetValueOrDefault(g.Nr)?.Aus is null && WollenSie(g) == Zielart.AlsErster) Melde(new WarSchonJemandOben(g, f));
        f.TageZurueck += NochGefangen(f); base.BeendeBerg(f, ergebnis);
    }

    private void Lernen(Fahrt f, Bergtour t) { var k = K.Kern; foreach (var (wer, was) in FernR.Gelernt(t.Verlauf, k.Gelaende!, t.Gruppen.SelectMany(g => g.Leute).DistinctBy(l => l.Nummer).ToArray(), f.Leiter)) if (was.Length > 0 && f.Leute.Contains(wer) && K.Bestand.Lebt(wer) && !k.Koerper(wer).Tot) Melde(new AmBergGelernt(wer, was)); }
    public void NachVersuch() { if (_hier.Length > 0 && K.SpielerAmBerg is { } f && K.Kern.Bergtour is { Verlauf.Stuecke.Count: > 0, Verlauf.Expedition: false } t) K.Verteiler.Schritt(() => { Lernen(f, t); Einsaetze(f); Anlaesse(f, VomKern(f).Concat(Fernlauf.Hilfe(t.Verlauf)).ToArray()); Lawinen(f, Array.Empty<Tourlawine>()); }); }

    /// <summary>Was die Tour des Spielers mit ihm und seinen Leuten gemacht hat. Es steht in ihren Körpern und in dem, was sie voneinander halten, egal ob es eine Tour oder eine Expedition war (Anfrage 2).</summary>
    private void SpielerFolgen(Fahrt f, Bergergebnis e)
    {
        var k = K.Kern; var leute = f.Leute.Where(K.Bestand.Lebt).ToArray(); if (k.Expedition is null && k.Bergtour is { } zelttour && zelttour.Gruppen.Any(g => g.Zelt)) K.Geld.ZahlenZelt(f);
        if (k.Lernbuch is { } lb) foreach (var (wer, was) in lb.Fertig()) { if (was.Length > 0 && leute.Contains(wer) && !k.Koerper(wer).Tot) Melde(new AmBergGelernt(wer, was)); }
        else if (k.Abenteuerlernbuch is { } al) { foreach (var (wer, was) in al.Fertig()) if (was.Length > 0 && leute.Contains(wer) && !k.Koerper(wer).Tot) Melde(new AmBergGelernt(wer, was)); }
        else if (k.Bergtour is { Fertig: true, Verlauf.Expedition: false } t) Lernen(f, t);
        foreach (int w in leute)
        {
            var x = k.Koerper(w); if (x.Tot) { K.Leute.Stirbt(w, k.Verschollene.Verschwunden.Any(v => v.Nummer == w) ? Todesart.Verschollen : Todesart.AmBerg, f.Ziel, x.Ursache, k.TodestagAmBerg(w)); continue; }
            _verletztSeit[w] = x.Leiden.Where(l => l.Stufe >= Stufe.SehrSchwer).Select(l => l.Tage).DefaultIfEmpty(0).Max(); K.Leute.VomBerg(w, x, f.Ziel);      // Verletzungen, bleibende Schäden, Verfassung und was die Höhe gekostet hat (Anfrage 30)
        }
        if (k.Expedition is { } ex) K.Expeditionen.HochtraegerAmBerg(f, ex.Leute.Where(t => t.Hochtraeger && t.M.Lebt).Select(t => t.M.Wer).ToArray()); if (k.Expedition?.Leute.FirstOrDefault(x => x.Nummer == K.Spieler) is { } ich) Melde(new ImBasislager(f, K.Spieler, ich.Schreibtage, ich.Trainingstage));
        // Die Rechnung der Rettung, wer entschuldigt ist, und was von der Ausrüstung heil geblieben ist (Anfragen 36 und 37)
        Einsaetze(f); if (k.Bergtour is { } tour) Gerettet(f, tour.Verlauf.Vorfaelle.Where(x => x.Art == Vorfallart.Gerettet).Select(x => x.Kletterer).Concat(tour.Verlauf.Geholfen).Distinct().ToArray(), 0);
        Anlaesse(f, VomKern(f).Concat(k.Bergtour is { } bt ? Fernlauf.Hilfe(bt.Verlauf) : Array.Empty<Notfall.Berganlass>()).ToArray()); Lawinen(f, Array.Empty<Tourlawine>());
        // Hat ein Beben sie heimgeschickt, gibt es die Genehmigung im nächsten Jahr zur halben Gebühr (Anfrage 89)
        if (k.Expedition is { NachBebenHeim: true } || k.Bergtour is { Verlauf.NachBebenHeim: true }) K.Expeditionen.BebenBeendet(f);
        var gepaeck = k.Bergtour is { } t1 ? t1.Gruppen.SelectMany(g => g.Leute) : k.Expedition?.Leute.Select(x => x.M) ?? Array.Empty<Mitglied>(); foreach (var m in gepaeck.DistinctBy(l => l.Nummer).Where(m => leute.Contains(m.Nummer) && K.Bestand.Lebt(m.Nummer))) K.Geld.NachDerTour(m.Nummer, m.Geher.Ausstattung);
        foreach (int a in leute) foreach (int b in leute) if (a != b && K.Bestand.Lebt(a) && K.Bestand.Lebt(b)) { double v = k.Beziehungen.Vertrauen(a, b) - K.Beziehungen.Vertrauen(a, b), s = k.Beziehungen.Sympathie(a, b) - K.Beziehungen.Sympathie(a, b); if (Math.Abs(v) >= .05 || Math.Abs(s) >= .05) K.Beziehungen.Aendere(a, b, Math.Round(v, 2), Math.Round(s, 2)); }
        // Eine Wand ohne Gipfel, oder wer oben starb: dann zählt, wer die Linie geklettert ist (WM-NACHFIX, 5B N2)
        var zuerst = e.Oben.Count > 0 ? e.Oben : e.Durch.Count > 0 ? e.Durch : f.Leute;
        if (e.NeueRoute && e.Route.Length > 0 && k.Gelaende!.Route(e.Route) is null && k.Linienbuch.Finde(e.Route) is { } linie) K.Fern.NeueRoute(e.Route, f.Ziel, "", linie.Felder, zuerst, e.Gipfeltag ?? K.Heute);
        else if (e.NeueRoute && k.Gelaende!.Route(e.Route) is { } r) K.Fern.NeueRoute(e.Route, f.Ziel, "", r.Felder, zuerst, e.Gipfeltag ?? K.Heute);
    }

    // ---- Zwei Teams am selben Berg (P116, P285) ----------------------------------------------------------------------------------------

    private Zielart WollenSie(Fahrt f) => K.Planung.WasWillTeam(f);
    private Zielgewicht Wichtig(int wer, Fahrt f) => Zielwert.Von(K, wer, f.Ziel, f.Route);

    /// <summary>Sind schon andere da, die dasselbe als Erste wollen? Dann entscheidet jeder Leiter mit denselben Punkten wie am Berg, ob er teilt.</summary>
    private void SindAndereDa(Fahrt f)
    {
        var andere = WerIstAm(f.Ziel); if (andere.Count < 2) return; var will = WollenSie(f); if (will == Zielart.Hinauf) return; var r = K.Kern.Teamregeln.Konkurrenz;
        foreach (var g in andere) if (g != f && (!_trifft.ContainsKey(g.Nr) || _trifftAm.ContainsKey(g.Nr)) && K.Bestand.Lebt(f.Leiter) && K.Bestand.Lebt(g.Leiter))
        {
            var ihres = WollenSie(g); // An einem Berg, auf dem schon jemand war, nehmen sie sich nur auf derselben Route etwas weg
            if (K.Ruhm.SchonGeschafft(f.Ziel) && will != Zielart.ErsterDesLandes && (f.Route.Length == 0 || f.Route != g.Route)) continue;
            bool land = K.Bestand[f.Leiter].Kletterer.Land == K.Bestand[g.Leiter].Kletterer.Land; double P(Fahrt x, Fahrt y) => r.Punkte(Wesenszuege.Von(K.Bestand[x.Leiter].Kletterer, K.Kern.Eigenschaften), Wichtig(x.Leiter, x), K.Beziehungen.Sympathie(x.Leiter, y.Leiter), AlleinZuSchwer(x) ? Konkurrenz.Lage.AlleinZuSchwer : Konkurrenz.Lage.Keine);
            if (!Konkurrenz.Konkurrenten(will, ihres, land)) continue; double meine = P(f, g), deren = P(g, f); var wie = r.TunSichZusammen(ihres, will, deren, meine, land);
            // Der Spieler entscheidet selbst, seine Figur sagt dazu, was sie täte (P285). Wollen die anderen nicht, gibt es nichts zu fragen
            var ich = f.Leiter == K.Spieler ? f : g.Leiter == K.Spieler ? g : null; if (ich is not null && K.SpielerLebt && K.Seiten.FragtSpieler && will != Zielart.AlleinOderSchneller && ihres != Zielart.AlleinOderSchneller && r.Ja(ich == f ? deren : meine))
            {
                var sie = ich == f ? g : f; bool ja = r.Ja(ich == f ? meine : deren); K.Fragen.Stelle("zeit/zusammen", TextRef.Von("karriere_planung.frage_zusammen", ("wer", K.Bestand[sie.Leiter].Name), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("leute", sie.Leute.Count), ("ja", ja ? 1 : 0)), new[] { TextRef.Von("karriere_planung.zusammen_ja"), TextRef.Von("karriere_planung.zusammen_nein") }, ja ? 0 : 1, ja ? 0 : 1, K.Heute.AddDays(1), sie.Leiter, ich.Nr, string.Join(' ', g.Nr, f.Nr)); continue;
            }
            Melde(new KonkurrenzAmBerg(g, f, wie == Konkurrenz.Zusammen.Geteilt));
        }
    }
    /// <summary>Schafft keiner von ihnen die leichteste Linie sicher, brauchen sie die anderen.</summary>
    private bool AlleinZuSchwer(Fahrt f)
    {
        if (!K.Fern.HatBlatt(f.Ziel)) return false; double fels = f.Leute.Max(w => K.Leute.Koennen(w, Faehigkeit.Fels)), eis = f.Leute.Max(w => K.Leute.Koennen(w, Faehigkeit.Eis)); var l = K.Fern.Routen(f.Ziel).Where(r => !r.InDerWand).ToArray(); return l.Length > 0 && l.All(r => r.Fels > fels || r.Eis > eis);
    }

    public override IReadOnlyList<TeamInDerNaehe> InDerNaehe()
    {
        if (K.SpielerAmBerg is not { } ich || Z.Stueck(ich.Ziel) is not { } hier) return Array.Empty<TeamInDerNaehe>(); var aus = new List<TeamInDerNaehe>();
        foreach (string z in hier.Ziele) foreach (var f in WerIstAm(z)) if (f != ich) aus.Add(new(f, _nahe.GetValueOrDefault(f.Nr)?.Tour is { Fertig: false }, 0));
        foreach (var (nr, hoch) in hier.Nachbarn) if (Z.StueckNr(nr) is { } s) foreach (string z in s.Ziele) foreach (var f in WerIstAm(z)) aus.Add(new(f, false, Math.Round(Z.Hilfsweg(z, ich.Ziel, hoch), 1)));
        return aus;
    }

    public IReadOnlyList<(int Wer, Fuehrung Tour)> FuehrerInDerNaehe()
    {
        if (K.SpielerAmBerg is not { } ich || Z.Stueck(ich.Ziel) is not { } hier) return Array.Empty<(int, Fuehrung)>(); var ziele = hier.Ziele.Concat(hier.Nachbarn.SelectMany(n => Z.StueckNr(n.Stueck)?.Ziele ?? Array.Empty<string>())).ToHashSet(StringComparer.Ordinal); var aus = new List<(int, Fuehrung)>();
        foreach (var p in K.Bestand.Lebende) if (p.Nummer != K.Spieler && K.Geld.Fuehrt(p.Nummer, K.Heute) is { } t && ziele.Contains(t.Ziel) && K.Fahrten.Laufende(p.Nummer) is null) aus.Add((p.Nummer, t)); return aus;
    }

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------------------

    private void SchreibeBerg(JsonObject teil)
    {
        if (_warten.Count > 0) teil["warten"] = Bergzustand.Zahlen(_warten); if (_amBerg.Count > 0) teil["am_berg"] = new JsonObject(_amBerg.Select(x => KeyValuePair.Create(x.Key, (JsonNode?)Bergzustand.Zahlen(x.Value)))); if (_nachgeholt.Count > 0) teil["nachgeholt"] = new JsonObject(_nachgeholt.Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value.DayNumber)));
        if (_abenteuer) teil["abenteuer"] = true; if (_hier.Length > 0) { teil["hier"] = _hier; teil["tick"] = _tick; }
        if (_nahe.Count > 0) teil["nahe"] = new JsonArray(_nahe.Values.Select(n =>
        {
            // Ein Team, das nicht mehr in der Gemeinschaft steht, ist nur dort schon fertig. Seine Tour muss dann hier stehen
            var o = new JsonObject { ["nr"] = n.Nr, ["fern"] = n.VonFern, ["route"] = n.Route, ["zahlen"] = Bergzustand.Zahlen(new[] { n.Ab.DayNumber, n.Bis.DayNumber, n.Rueckweg, n.Versuche, n.TeamNr }) }; if (n.Aus is { } a) o["aus"] = a.Speichern(); if (n.Koerper.Count > 0) o["koerper"] = new JsonObject(n.Koerper.Select(k => KeyValuePair.Create(k.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)k.Value.DeepClone())));
            if (n.Tour is { } t && K.Kern.Gemeinschaft?.Teams.Any(x => ReferenceEquals(x.Tour, t)) != true) o["tour"] = t.Speichern(); else if (n.Tour is not null) o["team"] = true; if (n.Gross) o["gross"] = n.Team is not null ? 1 : 0; return (JsonNode?)o;
        }).ToArray());
        if (_neu.Count > 0) teil["neu"] = new JsonArray(_neu.Select(x => (JsonNode?)x).ToArray());
    }

    private void LiesBerg(JsonObject teil)
    {
        _warten.Clear(); foreach (var x in teil["warten"]?.AsArray() ?? new JsonArray()) _warten.Add(x!.GetValue<int>()); _amBerg.Clear(); foreach (var (z, l) in teil["am_berg"]?.AsObject() ?? new JsonObject()) _amBerg[z] = l!.AsArray().Select(x => x!.GetValue<int>()).ToList(); _nachgeholt.Clear(); foreach (var (z, t) in teil["nachgeholt"]?.AsObject() ?? new JsonObject()) _nachgeholt[z] = DateOnly.FromDayNumber(t!.GetValue<int>());
        _abenteuer = teil["abenteuer"] is not null; _hier = teil["hier"]?.GetValue<string>() ?? ""; _tick = teil["tick"]?.GetValue<long>() ?? 0; _neu.Clear(); foreach (var x in teil["neu"]?.AsArray() ?? new JsonArray()) _neu.Add(x!.GetValue<string>()); _nahe.Clear();
        foreach (var x in teil["nahe"]?.AsArray() ?? new JsonArray())
        {
            var o = x!.AsObject(); var z = o["zahlen"]!.AsArray().Select(i => i!.GetValue<int>()).ToArray(); var n = new Nah { Nr = o["nr"]!.GetValue<int>(), VonFern = o["fern"]!.GetValue<bool>(), Route = o["route"]!.GetValue<string>(), Ab = DateOnly.FromDayNumber(z[0]), Bis = DateOnly.FromDayNumber(z[1]), Rueckweg = z[2], Versuche = z[3], TeamNr = z[4], Aus = o["aus"] is JsonObject a ? Fernausgang.Laden(a) : null, Koerper = Fernfahrt.KoerperAus(o["koerper"]) };
            if (o["tour"] is JsonObject t) n.Tour = K.Kern.LadeNahe(t); else if (o["team"] is not null) n.Tour = K.Kern.Gemeinschaft?.Teams.FirstOrDefault(y => y.Nr == n.TeamNr)?.Tour ?? throw new FormatException("team " + n.TeamNr); if (o["gross"] is { } gr) { n.Gross = true; if (gr.GetValue<int>() == 1) n.Team = K.Kern.Gemeinschaft?.Teams.FirstOrDefault(y => y.Nr == n.TeamNr && y.Expedition is not null) ?? throw new FormatException("team " + n.TeamNr); } _nahe[n.Nr] = n;
        }
    }
}
