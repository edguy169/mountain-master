using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Rechnet eine ferne Fahrt vom Fuß des Bergs bis alle wieder dort sind, mit denselben Regeln wie beim Spieler, nur auf dem Blatt. Alles, was sie braucht, bekommt sie am Anfang, deshalb dürfen mehrere nebeneinander laufen.
/// </summary>
internal sealed class Fernlauf
{
    private Spielkern _k = null!; private readonly Fernfahrt _x; private readonly IReadOnlyList<Kletterer> _leute; private readonly Fernregeln _r; private readonly Zufall _w;
    private readonly IReadOnlyList<(int Wer, int Zu, double Vertrauen, double Sympathie)> _zueinander; private readonly Func<int, bool> _kennt; private readonly Dictionary<int, List<Lernstoff>> _gelernt = new();
    private static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack" };

    public Fernlauf(Fernfahrt x, IReadOnlyList<Kletterer> leute, Fernregeln r, long saat, IReadOnlyList<(int, int, double, double)> zueinander, Func<int, bool> kennt) => (_x, _leute, _r, _w, _zueinander, _jetzt, _kennt) = (x, leute, r, new Zufall($"{saat}/fern/{x.Nr}"), zueinander, zueinander, kennt);
    /// <summary>Auf diesem Kern wird gerechnet.</summary>
    public Fernlauf Auf(Spielkern k) { _k = k; if (k.Karrierewelt is null) k.KriegHier = _x.Krieg ? () => true : null; return this; }

    /// <summary>Was die große Expedition macht, auf deren Genehmigung sie gehen. Sie wird zuerst gerechnet.</summary>
    public Func<Fernausgang>? Dach { get; set; }

    private IReadOnlyList<(int Wer, int Zu, double Vertrauen, double Sympathie)> _jetzt;
    /// <summary>Der Berg ist frisch, nur was sie voneinander halten, nehmen sie vom vorigen Versuch mit.</summary>
    private void Anfang() { _k.Frisch(); _k.GeuebtVon = w => _x.Geuebt.TryGetValue(w, out double tage) ? new[] { (_x.Route, new Einuebung(tage, true)) } : Array.Empty<(string, Einuebung)>(); foreach (var l in _leute) if (_x.Koerper.ContainsKey(l.Nummer)) { _k.Kartei.Leihe(l); _k.SetzeKoerper(l.Nummer, _x.Koerper[l.Nummer]); } foreach (var (wer, zu, v, s) in _jetzt) _k.Beziehungen.Setze(wer, zu, v, s); }
    private void Merke(int wer, IEnumerable<Lernstoff> l) { if (!_gelernt.TryGetValue(wer, out var a)) _gelernt[wer] = a = new(); a.AddRange(l); }
    private void Schluss(Fernausgang a)
    {
        foreach (var (wer, l) in _gelernt.OrderBy(p => p.Key)) a.Gelernt.Add((wer, l.GroupBy(x => (x.Faehigkeit, x.Schwere, x.Hoechstens)).OrderBy(g => g.Key).Select(g => new Lernstoff(g.Key.Faehigkeit, Math.Round(g.Sum(x => x.Punkte), 2), g.Key.Schwere, g.Key.Hoechstens)).ToArray()));
        foreach (var (wer, zu, v, s) in _zueinander) { double dv = _k.Beziehungen.Vertrauen(wer, zu) - v, ds = _k.Beziehungen.Sympathie(wer, zu) - s; if (Math.Abs(dv) >= .05 || Math.Abs(ds) >= .05) a.Folgen.Add((wer, zu, Math.Round(dv, 2), Math.Round(ds, 2))); }
        a.Ereignisse.Sort((p, q) => p.Tag != q.Tag ? p.Tag.CompareTo(q.Tag) : p.Wer.CompareTo(q.Wer));
    }
    private void Koerperlich(Fernausgang a, Mitglied l, DateOnly tag)
    {
        // Was von selbst in ein, zwei Tagen vergeht, erfährt niemand
        foreach (var x in l.Koerper.Leiden) { if (_x.WarSchon(l.Nummer, x)) continue; int tage = (int)Math.Ceiling(x.Heiltage * x.Rest); if (tage >= 3) a.Ereignisse.Add(new(tag, l.Nummer, Fernart.Verletzt, (int)x.Art * 10 + (int)x.Stufe, tage)); }
    }

    // ---- Touren --------------------------------------------------------------------------------------------------------------------------------------

    private Wetterquelle Radio(double stunden) => _k.Welt!.Vorhersage.Ausruestung(_leute.Count, _leute.Any(l => Wesenszuege.Von(l, _k.Eigenschaften).Hat(Wesen.Vorsichtig)), stunden);

    /// <summary>Wann das Wetter passt und sie losgehen, null wenn nicht mehr (P98, ANNAHME in daten/fern.json).</summary>
    private DateOnly? Losgehen(DateOnly tag, int tage, double stunden, int gipfel)
    {
        var welt = _k.Welt!; double risiko = _leute.Max(l => l[Faehigkeit.Risiko]);
        for (; tag <= _x.Bis; tag = tag.AddDays(1))
        {
            bool letzte = tag.AddDays(tage) > _x.Bis; var v = welt.VorhersageFuerGipfel(gipfel, tag, letzte ? 1 : Math.Min(tage, Math.Max(1, welt.Vorhersage.Reichweite(welt.Zone, tag.Year, Radio(stunden), risiko))), tage / 2, Radio(stunden), risiko); bool gut = true; foreach (var p in v) if (p != Phase.Gut) gut = false; if (gut) return tag;
        }
        return null;
    }

    /// <param name="bis">Hört auf, sobald die Uhr der Tour bis hierher gelaufen ist. Dann gibt es kein Ergebnis, sondern die laufende Tour in <see cref="Offen"/>.</param>
    public Fernausgang? Tour(DateTime? bis = null)
    {
        var route = _k.Gelaende!.Route(_x.Route)!; var (auf, ab) = _k.Wege(route); double stunden = 0; foreach (var s in auf.Stellen) stunden += s.Minuten; foreach (var s in ab.Stellen) stunden += s.Minuten; int tage = Math.Max(1, (int)Math.Ceiling(stunden / 60 / _r.StundenJeTag));
        var a = new Fernausgang { Ende = _x.Ab }; var tag = _x.Ab; bool kennt = _leute.Any(l => _kennt(l.Nummer)) || _k.Welt!.Jahr.Kennt(route.Nr);
        while (true)
        {
            if (Losgehen(tag, tage, stunden / 60, route.Felder[^1]) is not { } los) { a.Ende = Hoechstens(_x.Bis > a.Ende ? _x.Bis : a.Ende); Anfang(); break; } if (_x.Schluss <= los) { a.Ende = Hoechstens(DateOnly.MaxValue); Anfang(); break; }
            if (bis is { } b0 && los.ToDateTime(TimeOnly.MinValue) >= b0) { Anfang(); return null; }
            Anfang(); Ferngegend.RaeumeAuf(_k, los); a.Versuche++; var t = _k.BeginneFern(_leute, route, los, _x.Gewicht?.Min() ?? Zielgewicht.Normal, _w, _x.Stil != Kletterstil.Ueblich, kennt, _x.Koerper, _x.Gewicht, _x.Stil == Kletterstil.OhneSeil && _leute.Count == 1); int naechte = (int)t.Gruppen[0].Leute[0].Rationen - 1;
            if (bis is { } b) { while (t.Gruppen.Any(g => g.Stand == Gruppenstand.Unterwegs && g.Jetzt < b) && t.Schritt()) { } if (!t.Fertig) { Offen = t; return null; } } else LaufeBis(t, _x.Schluss);
            bool heil = Werte(a, t, naechte, route.Felder[0], route.Felder[^1]); Gerettet(a); foreach (var s in t.Verlauf.Stuecke) a.Hoechster = Math.Max(a.Hoechster, s.HoechsterPunkt); _jetzt = _zueinander.Select(z => (z.Wer, z.Zu, _k.Beziehungen.Vertrauen(z.Wer, z.Zu), _k.Beziehungen.Sympathie(z.Wer, z.Zu))).ToArray(); if (a.Geschafft || !t.Fertig || !heil || a.Versuche >= _r.Versuche) break; tag = a.Ende.AddDays(1 + _r.Ruhetage);
        }
        Schluss(a); _k.BeendeFern(_leute); return a;
    }
    /// <summary>Eine Tour, die auf der Karte zu Ende ging, weil der Spieler dabei war.</summary>
    public Fernausgang VonDerKarte(Bergtour t, int start, int ziel) { var a = new Fernausgang { Versuche = 1 }; Werte(a, t, 0, start, ziel); foreach (var s in t.Verlauf.Stuecke) a.Hoechster = Math.Max(a.Hoechster, s.HoechsterPunkt); Schluss(a); return a; }
    /// <summary>Lässt sie klettern, bis sie fertig sind oder jemand sie wegholt.</summary>
    internal static void LaufeBis(Bergtour t, DateOnly? schluss) { if (schluss is not { } tag) { t.Laufe(); return; } var b = tag.ToDateTime(TimeOnly.MinValue); while (t.Gruppen.Any(g => g.Stand is Gruppenstand.Unterwegs or Gruppenstand.BeiAnderen && g.Jetzt < b) && t.Schritt()) { } }
    private DateOnly Hoechstens(DateOnly tag) => _x.Schluss is { } s && s < tag ? s > _x.Ab ? s : _x.Ab : tag;
    public Zufall Wurf => _w;
    /// <summary>Die Tour, die noch läuft, wenn nur bis zu einem Tag gerechnet wurde.</summary>
    public Bergtour? Offen { get; private set; }

    /// <summary>Wen die Bergrettung holte und wer einem anderen Team half. Wer im eigenen Team half, steht bei den Anlässen.</summary>
    internal static Notfall.Berganlass[] Hilfe(Leiten.Tourverlauf v) => v.Vorfaelle.Where(x => x.Art == Vorfallart.Gerettet).Select(x => new Notfall.Berganlass(x.Kletterer, 0, Notfall.Berganlassart.Gerettet)).Concat(v.Geholfen.Select(w => new Notfall.Berganlass(0, w, Notfall.Berganlassart.Gerettet))).ToArray();
    private void Gerettet(Fernausgang a) { a.Anlaesse.AddRange(_k.Berganlaesse.Where(x => x.Wem < 1_000_000 && x.Von < 1_000_000).Distinct()); _k.Berganlaesse.Clear(); foreach (var e in _k.Einsaetze) a.Rettung.Add(((int)Math.Round(e.KostenM), e.Fuer.Where(n => n < 1_000_000).Order().ToArray())); _k.Einsaetze.Clear(); }

    private bool InDerWand(int feld) => _k.EndetInDerWand(feld);

    /// <summary>
    /// Bleibt offen, was mit ihm geschah (P308)? Weit weg nur, wenn er allein war oder seine ganze Seilschaft auf derselben Etappe starb, und wenn dort sonst niemand unterwegs ist. ANNAHME: Dieselbe Etappe heißt am selben Tag oder am selben Ort,
    /// und auf einer Route, auf der jeden Tag eine andere Gruppe geht, sieht es jemand. Ob gerade ein anderes Team der Welt am Berg ist, weiß das Thema.
    /// </summary>
    private static bool NiemandWeiss(Bergtour t, int wer)
    {
        var g = t.Gruppen.LastOrDefault(x => x.Leute.Any(l => l.Nummer == wer)); if (g is null || g.Leute.Any(l => l.Lebt) || g.Suche is { Gefunden: true } || t.AndereJeTag is { } andere && andere(g) >= 1) return false;
        var tote = t.Verlauf.Vorfaelle.Where(x => x.Art == Vorfallart.Tot && g.Leute.Any(l => l.Nummer == x.Kletterer)).ToArray(); return tote.FirstOrDefault(x => x.Kletterer == wer) is not { } er || tote.All(x => x.Tag == er.Tag || x.Feld == er.Feld);
    }

    /// <summary>Trägt ein, was auf dieser Tour geschah. Gibt ja, wenn alle heil sind.</summary>
    private bool Werte(Fernausgang a, Bergtour t, int naechte, int start, int ziel)
    {
        a.Zelt |= t.Gruppen.Any(g => g.Zelt);
        var v = t.Verlauf; var leute = t.Gruppen.SelectMany(g => g.Leute).DistinctBy(l => l.Nummer).ToArray(); a.Ende = v.Ende?.Tag ?? Hoechstens(DateOnly.FromDateTime(t.Gruppen.Max(q => q.Jetzt))); bool heil = true; var g = _k.Gelaende!;
        a.Lawinen.AddRange(v.Lawinen);
        // Die Rechnung je Etappe weiß nicht immer, welcher Hang es war. Wen die Lawine erwischt hat, weiß sie trotzdem (REDWM 48)
        foreach (var x in v.Vorfaelle.Where(x => x.Ursache == Todesursache.Lawine && !v.Lawinen.Any(l => l.Tag == x.Tag && l.Was.Erfasst.Contains(x.Kletterer))).GroupBy(x => (x.Tag, x.Feld))) a.Lawinen.Add(new(x.Key.Tag, x.First().Uhr, new(Welt.Lawinenstufe.Ruhig, 0, x.Key.Feld, -1, -1, x.Select(y => y.Kletterer).Distinct().Order().ToArray(), Array.Empty<int>(), Abstand.Zusammen, false), Array.Empty<int>()));
        foreach (var x in v.Vorfaelle) if (x.Art == Vorfallart.Tot && a.Ereignisse.All(e => e.Wer != x.Kletterer || e.Art == Fernart.Verletzt)) a.Ereignisse.Add(new(x.Tag, x.Kletterer, NiemandWeiss(t, x.Kletterer) ? Fernart.Verschollen : Fernart.Tot, (int)x.Ursache));
        foreach (var l in leute) if (!l.Lebt) { heil = false; if (a.Ereignisse.All(e => e.Wer != l.Nummer || e.Art == Fernart.Verletzt)) a.Ereignisse.Add(new(a.Ende, l.Nummer, NiemandWeiss(t, l.Nummer) ? Fernart.Verschollen : Fernart.Tot, (int)l.Koerper.Ursache)); } else { Koerperlich(a, l, a.Ende); if (l.Koerper.Leiden.Any(x => x.Stufe >= Stufe.Leicht && !_x.WarSchon(l.Nummer, x))) heil = false; }
        if (v.Vorfaelle.Where(x => x.Art == Vorfallart.Gerettet).Select(x => x.Kletterer).Concat(v.Geholfen).Distinct().Order().ToArray() is { Length: > 0 } entschuldigt) { a.Rettung.Add((0, entschuldigt)); a.Anlaesse.AddRange(Hilfe(v)); }
        var bis = v.Stuecke.Where(s => s.Geschafft && !s.Abwaerts && s.Felder.Length > 0 && s.Felder[^1] == ziel).ToArray();
        if (bis.Length > 0) { a.Geschafft = true; a.Durch = bis.SelectMany(s => s.Leute).Distinct().Order().ToArray(); a.Gipfeltag = bis.Min(s => s.Tag); a.Stunden = v.Stuecke.Where(s => !s.Abwaerts && s.Leute.Contains(a.Durch[0])).Sum(s => s.Stunden); }
        // Hört eine Route knapp neben dem Gipfel auf, gehen sie das Stück noch hinauf. Endet sie weit darunter, zählt nur die Route (FIX-13)
        a.Oben = v.Gipfel.SelectMany(x => x.Leute).Where(n => n < 1_000_000).Distinct().Order().ToArray(); if (a.Oben.Length > 0) a.Gipfeltag ??= v.Gipfel.Min(x => x.Tag); a.Flaschen |= v.Stuecke.Any(s => s.MitFlasche.Length > 0); if (a.Flaschen) a.Ohne = _x.Leute.Where(n => !v.Stuecke.Any(s => s.MitFlasche.Contains(n))).ToArray();
        if (a.Geschafft) a.Stil = Stil(v, a, ziel);
        // Klar genug, um die Wände ringsum zu sehen: der Tag, an dem er am höchsten war, wenn er wenigstens die halbe Route geklettert ist
        double unten = g.Z[start], oben = g.Z[ziel]; var welt = _k.Welt!; var sah = new List<int>(a.SahAlles);
        foreach (var l in leute) if (l.Lebt && v.Stuecke.Where(s => Array.IndexOf(s.Leute, l.Nummer) >= 0).MaxBy(s => s.HoechsterPunkt) is { } s && s.HoechsterPunkt >= (unten + oben) / 2 && welt.Vorhersage.Tagesphase(welt.Zone, s.Tag) == Phase.Gut) sah.Add(l.Nummer); a.SahAlles = sah.ToArray();
        foreach (var (wer, was) in _r.Gelernt(v, g, leute, _x.Leiter, _kennt, naechte)) Merke(wer, was); return heil;
    }

    /// <summary>
    /// Wie sie geklettert sind, mit denselben Maßen wie bei der Wertung am Berg (P47, P126, P193, P316). ANNAHME: Es zählt der Zug dessen, der als Erster oben war.
    /// </summary>
    private Tourstil Stil(Leiten.Tourverlauf v, Fernausgang a, int ziel)
    {
        var g = _k.Gelaende!; int k = a.Oben.Length > 0 ? a.Oben[0] : a.Durch[0]; var zug = v.Stuecke.Where(s => s.Leute.Contains(k)).ToArray(); int oben = Array.FindLastIndex(zug, s => !s.Abwaerts && s.Geschafft && s.Felder.Length > 0 && s.Felder[^1] == ziel); var auf = zug.Take(oben + 1).Where(s => !s.Abwaerts).ToArray();
        bool Haken(Leiten.Tourstueck s) => s.Art is Leiten.Fortbewegung.MitHaken or Leiten.Fortbewegung.Pendeln; bool frei = !auf.Any(Haken), ohneSeil = auf.Length > 0 && auf.All(s => s.Leute.Length == 1 && (s.Art == Leiten.Fortbewegung.Gehen || s.Art == Leiten.Fortbewegung.Frei && s.Seil == Seilart.OhneSeil)) && auf.Any(s => s.Art == Leiten.Fortbewegung.Frei);
        // Andere Gipfel im selben Zug: der Weg führt über sie hinweg, meist hinauf, manchmal erst beim Abstieg. Im Verlauf steht nur das Ziel, deshalb zählt, wo er wirklich war
        string Id(int ort) { var o = g.Orte[ort]; return o.Art != "gipfel" ? "" : _k.Tourwertung.Buch.Gipfel(ort).Id; }
        var ab = zug.Skip(oben + 1).Where(s => s.Abwaerts).ToArray(); (List<string> Wer, int Schwer) Ueber(Leiten.Tourstueck[] l, bool vorZiel)
        {
            var wer = new List<string>(); int schwer = 0, wert = 0; foreach (var s in l) { if (vorZiel ? wer.Count > 0 : true) wert = Math.Max(wert, s.Wert); foreach (int f in s.Felder) if (f != ziel) foreach (int o in g.OrteAmFeld(f)) if (Id(o) is { Length: > 0 } id && id != _x.Ziel && !wer.Contains(id)) { wer.Add(id); if (!vorZiel) schwer = wert; } }
            return (wer, vorZiel ? wert : schwer);
        }
        var (weitere, schwer) = Ueber(auf, true); if (weitere.Count == 0) { (weitere, schwer) = Ueber(ab, false); weitere.Reverse(); }
        var hinauf = auf.SelectMany(s => s.Felder).ToHashSet(); var hinab = zug.Skip(oben + 1).SelectMany(s => s.Felder).ToHashSet(); var linien = _r.Linien(_k.Daten!); bool andere = hinab.Count > 0 && hinab.Count(hinauf.Contains) <= linien.NeuAb * hinab.Count;
        // Die erste gerade Linie durch eine Wand, die schon gemachten der Karte zählen nicht. Was in dieser Welt schon war, weiß die Chronik
        double bohr = v.Stuecke.Where(s => s.Felder.Any(hinauf.Contains)).Sum(s => s.Bohrhaken); bool gerade = g.Route(_x.Route) is { } r && r.Vor1963 != true && !InDerWand(ziel) && Linien.Direttissima.Miss(g, r.Felder, ziel, linien) is { Gerade: true } d && bohr / d.WandhoeheM * 100 <= linien.DirektBohrhaken && !Linien.Direttissima.SchonGemacht(_k.Welt!, d.Wand, ziel, linien);
        return new Tourstil(frei, ohneSeil, Math.Round(bohr + v.Stuecke.Where(s => s.Felder.Any(hinauf.Contains)).Sum(s => s.BohrhakenAmStand), 1), weitere, schwer, andere, gerade);
    }

    // ---- Expeditionen --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die feste Liste der Expedition hat keine Trittleitern. Sie kommen dazu, wenn auf dem Weg Kletterfels liegt.</summary>
    private void Leitern(IReadOnlyList<Mitglied> l, Weg auf, DateOnly tag)
    {
        if (!_k.Unterwegs.Rechnung.BrauchtHaken(auf) || _k.Welt!.Jahr.Neuestes(Teil.Trittleitern) is not { } g) return;
        foreach (var m in l) m.Geher.Ausstattung[Teil.Trittleitern] = new Geraet(g) { Gekauft = tag.Year };
    }

    /// <summary>Der grobe Plan von zuhause (P172), mit denselben Schritten wie vor Ort. 0, wenn er keinen findet, nichts, wenn sie ohne Lager gehen, dann bleibt es bei den üblichen Tagen.</summary>
    public int? TageNachPlan()
    {
        Anfang(); _k.SetzeWuerfel(_w); var g = _k.Gelaende!; var route = g.Route(_x.Route)!; var linie = Linien.Linie.Aus(route); double basis = g.Z[linie.Start], gipfel = g.Z[linie.Ziel]; var l = Team(basis, route); var ht = Traeger(basis); var plan = _k.PlaneExpedition(_x.Leiter, l.Concat(ht).ToArray(), ht.Select(h => h.Nummer).ToHashSet(), linie, _x.Ab, _x.Flaschen, nurDieExpedition: _x.Gehoert == Leiten.Traegerschaft.Auftraggeber, ohne: _x.Flaschen && _x.Ohne.Length > 0 ? _x.Ohne : null); _k.Frisch();
        return plan is { } p ? p.Plan.Lager.Count == 0 ? null : p.Plan.Aufbau.Mitte >= Leiten.Aufbauplaner.Nie ? 0 : (int)Math.Ceiling(p.Plan.Tage) : gipfel < _r.OhnePlanBis ? null : 0;
    }
    private List<Mitglied> Team(double basis, Route route)
    {
        var welt = _k.Welt!; var l = new List<Mitglied>(); foreach (var k in _leute) { _k.Kartei.Leihe(k); _k.Koerperregeln.BeginneTour(_k.Koerper(k.Nummer), _w, _x.Ab, basis); var m = _k.Mitglied(k.Nummer, Ausstattung.Neueste(welt.Jahr, Teile), 6); m.Ziel = _x.Gewicht?[Array.IndexOf(_x.Leute, k.Nummer)] == Zielgewicht.Traum ? Zielgewicht.Traum : Zielgewicht.Gross; m.Geher.KenntWeg = _kennt(k.Nummer) || welt.Jahr.Kennt(route.Nr); l.Add(m); } return l;
    }
    // Zu manchen Ländern, etwa Bhutan, steht noch nicht in den Daten, woher Hochträger kommen. Dann gehen sie ohne. ANNAHME
    private List<Mitglied> Traeger(double basis) { try { return _k.StelleHochtraeger(_x.Ziel, Spielkern.Hochtraegerwunsch((int)Math.Round(_leute.Count * _r.HochtraegerJe)), basis, _x.Ab); } catch (ArgumentException) { return new(); } }

    /// <summary>Lager und Dauer plant der Leiter am Anfang, danach läuft sie Tag für Tag von Lager zu Lager (P345). null, wenn es auf dieser Route keine Schlafplätze gibt, dann gehen sie als einfaches Team.</summary>
    public Fernausgang? Expedition(double gehtage)
    {
        Anfang(); _k.SetzeWuerfel(_w); var g = _k.Gelaende!; var route = g.Route(_x.Route)!; var linie = Linien.Linie.Aus(route); double basis = g.Z[linie.Start], gipfel = g.Z[linie.Ziel]; var l = Team(basis, route); var ht = Traeger(basis); var nr = ht.Select(h => h.Nummer).ToHashSet(); Leitern(l, _k.Wege(route).Auf, _x.Ab); var alle = l.Concat(ht).ToArray(); bool flaschen = _x.Flaschen;
        if (_k.PlaneExpedition(_x.Leiter, alle, nr, linie, _x.Ab, flaschen, nurDieExpedition: _x.Gehoert == Leiten.Traegerschaft.Auftraggeber, ohne: flaschen && _x.Ohne.Length > 0 ? _x.Ohne : null) is not { } plan)
        {
            // So hoch geht niemand als einfaches Team los, ohne Lager und ohne sich an die Höhe zu gewöhnen. Sie sehen sich den Berg an und reisen wieder ab (EICHEN-B)
            _k.Frisch(); if (gipfel < _r.OhnePlanBis) return null; Anfang(); var nichts = new Fernausgang { Ende = _x.Bis > _x.Ab ? _x.Bis : _x.Ab }; Schluss(nichts); return nichts;
        }
        var hakenVorher = _k.Unterwegs.Rechnung.Stecken!.Speichern(); int seilVorher = _k.Unterwegs.Fixseile.Naechste; var e = _k.BeginneExpedition(plan, alle, nr, _x.Leiter, _x.Ab, Math.Max(10, _x.Bis.DayNumber - _x.Ab.DayNumber + 1), gehtage, gehoert: _x.Gehoert, versprochen: _x.Versprochen.ToHashSet()); if (_x.Wetter is { } wetter) e.Quelle = wetter;
        var a = new Fernausgang { Ende = _x.Ab, Versuche = 1, Flaschen = plan.Plan.Flaschen, Ohne = plan.Plan.Ohne.ToArray() }; var lernt = new Expeditionslernen(_r, l.Select(m => m.Nummer), route.WertEis > route.WertFels, gipfel, plan.Plan); var lebte = new HashSet<int>();
        void Anlaesse() { foreach (var f in e.Folgen) if (f.Wer < 1_000_000 && f.Zu < 1_000_000 && f.Art is Folgeart.PlatzBekommen or Folgeart.AbspracheGebrochen) a.Anlaesse.Add(f.Art == Folgeart.PlatzBekommen ? new(f.Wer, f.Zu, Notfall.Berganlassart.PlatzUnfair) : new(f.Zu, f.Wer, Notfall.Berganlassart.AbspracheGebrochen)); }
        // ANNAHME: Die große Expedition rechnet zuerst und weiß nichts von der Hilfe. Das Team benutzt an jedem Tag, was bei ihr dann steht
        var dach = _x.Ausgemacht is not null ? Dach?.Invoke() : null; if (dach?.StandAm(e.Heute) is { } anfang)
        {
            var felder = anfang.Lager.Select(x => x.Feld).ToArray(); if ((_x.Ausgemacht!.Was != Mitbenutzt.NurBasislager || _x.Ausgemacht.HilfeBis > 0) && felder.Length > 0 && felder.All(linie.Felder.Contains) && !e.Lager.Skip(1).Select(x => x.Feld).SequenceEqual(felder)) _k.BaueLager(e, felder);
            e.Mitlauf = new Mitlauf { Was = _x.Ausgemacht, IstTeam = true, Andere = 0, LeiterZuerst = _x.LeiterZuerst }; e.Uebernimm(anfang); e.NachDemTag = () => { e.ZaehleHilfe(); e.Uebernimm(dach.StandAm(e.Heute)!); };
        }
        else if (_x.HatTeam) { void Schreibe() { var n = e.FuerAndere(); if (a.Stand.Count == 0 || a.Stand[^1].Was is var v && (v.Vorbei != n.Vorbei || v.Versucht != n.Versucht || !v.Lager.SequenceEqual(n.Lager))) a.Stand.Add((e.Heute, n)); } Schreibe(); e.NachDemTag = Schreibe; }
        while (e.Stand == Expeditionsstand.Laeuft && !(_x.Schluss <= e.Heute))
        {
            Anlaesse();      // was am Vortag war, der Tag räumt die Liste selbst auf
            lebte.Clear(); foreach (var t in e.Leute) if (t.M.Lebt) lebte.Add(t.Nummer); var tag = e.Heute; lernt.Morgens(e); _k.RechneTag(); lernt.Abends(e);
            foreach (var t in e.Leute) if (!t.M.Lebt && lebte.Contains(t.Nummer)) { if (t.Hochtraeger) a.Hochtraegertote++; else a.Ereignisse.Add(new(tag, t.Nummer, t.Vermisst is null ? Fernart.Tot : Fernart.Verschollen, (int)t.M.Koerper.Ursache)); }
            a.Versuche = Math.Max(a.Versuche, e.Versuche);
        }
        if (_x.HatTeam && a.Stand.Count > 0) a.Stand.Add((e.Heute, e.FuerAndere())); if (e.Mitlauf is { } wort) a.Wort = wort.Gebrochen ? 2 : wort.Was.HilfeBis == 0 || wort.Erfuellt ? 1 : 0;
        Anlaesse(); a.Lawinen.AddRange(_k.Berglawinen); _k.Berglawinen.Clear(); Gerettet(a); foreach (int w in a.Rettung.SelectMany(x => x.Fuer).Distinct()) if (a.Anlaesse.All(x => x.Wem != w || x.Art != Notfall.Berganlassart.Gerettet)) a.Anlaesse.Add(new(w, 0, Notfall.Berganlassart.Gerettet));
        a.Ende = e.Heute; a.Oben = e.Leute.Where(t => t.WarOben && !t.Hochtraeger).Select(t => t.Nummer).Order().ToArray(); a.Durch = a.Oben; if (e.Berg.OhneGipfel) a.Oben = Array.Empty<int>(); a.Geschafft = e.Leute.Any(t => t.WarOben); if (e.Gipfel.Count > 0) a.Gipfeltag = e.Gipfel.Min(x => x.Tag); a.Hoechster = a.Geschafft ? gipfel : e.Lager.Max(x => x.Hoehe);
        if (a.Durch.Length == 0) a.Geschafft = false; if (!a.Geschafft) { a.Gipfeltag = null; a.Grund = e.Umgekehrt.LastOrDefault(); }
        foreach (var t in e.Leute) if (!t.Hochtraeger && t.M.Lebt) { Koerperlich(a, t.M, a.Ende); } foreach (var (wer, was) in lernt.Fertig()) if (e.Leute.Any(t => t.Nummer == wer && t.M.Lebt)) Merke(wer, was); a.SahAlles = e.Leute.Where(t => !t.Hochtraeger && t.M.Lebt && t.WarOben).Select(t => t.Nummer).ToArray();
        // Was sie am Berg lassen, kommt erst dazu, wenn sie fertig sind, denn sie rechnen neben den anderen her
        var b = _k.Blatt!; int Um(int f) => b.AufKarte[f]; a.Haken = Bergzustand.HakenDazu(hakenVorher, _k.Unterwegs.Rechnung.Stecken.Speichern()); a.Seile = Bergzustand.SeileUm(Bergzustand.SeileAb(_k.Unterwegs.Fixseile.Speichern(), seilVorher), Um);
        a.Lager = Bergzustand.LagerUm(_k.Lagerbuch.Speichern()["liste"], Um, _x.Nr, int.MinValue); Schluss(a); _k.BeendeExpedition(); _k.Frisch(); return a;
    }
}
