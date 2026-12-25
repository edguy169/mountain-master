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
    public Fernlauf Auf(Spielkern k) { _k = k; return this; }

    private IReadOnlyList<(int Wer, int Zu, double Vertrauen, double Sympathie)> _jetzt;
    /// <summary>Der Berg ist frisch, nur was sie voneinander halten, nehmen sie vom vorigen Versuch mit.</summary>
    private void Anfang() { _k.Frisch(); foreach (var (wer, zu, v, s) in _jetzt) _k.Beziehungen.Setze(wer, zu, v, s); }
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
        foreach (var x in l.Koerper.Leiden) { int tage = (int)Math.Ceiling(x.Heiltage * x.Rest); if (tage >= 3) a.Ereignisse.Add(new(tag, l.Nummer, Fernart.Verletzt, (int)x.Art * 10 + (int)x.Stufe, tage)); }
    }

    // ---- Touren --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wann das Wetter passt und sie losgehen, null wenn nicht mehr (P98, ANNAHME in daten/fern.json).</summary>
    private DateOnly? Losgehen(DateOnly tag, int tage)
    {
        var welt = _k.Welt!; double risiko = _leute.Max(l => l[Faehigkeit.Risiko]);
        for (; tag <= _x.Bis; tag = tag.AddDays(1))
        {
            bool letzte = tag.AddDays(tage) > _x.Bis; var v = welt.Vorhersage.Fuer(welt.Zone, tag, letzte ? 1 : Math.Min(tage, _r.TageVoraus), Wetterquelle.NurHimmel, risiko); bool gut = true; foreach (var p in v) if (p != Phase.Gut) gut = false; if (gut) return tag;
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
            if (Losgehen(tag, tage) is not { } los) { a.Ende = _x.Bis > a.Ende ? _x.Bis : a.Ende; Anfang(); break; }
            if (bis is { } b0 && los.ToDateTime(TimeOnly.MinValue) >= b0) { Anfang(); return null; }
            Anfang(); Ferngegend.RaeumeAuf(_k, los); a.Versuche++; var t = _k.BeginneFern(_leute, route, los, Zielgewicht.Normal, _w, false, kennt); int naechte = (int)t.Gruppen[0].Leute[0].Rationen - 1;
            if (bis is { } b) { while (t.Gruppen.Any(g => g.Stand == Gruppenstand.Unterwegs && g.Jetzt < b) && t.Schritt()) { } if (!t.Fertig) { Offen = t; return null; } } else t.Laufe();
            bool heil = Werte(a, t, naechte, route.Felder[0], route.Felder[^1]); Gerettet(a); foreach (var s in t.Verlauf.Stuecke) a.Hoechster = Math.Max(a.Hoechster, s.HoechsterPunkt); _jetzt = _zueinander.Select(z => (z.Wer, z.Zu, _k.Beziehungen.Vertrauen(z.Wer, z.Zu), _k.Beziehungen.Sympathie(z.Wer, z.Zu))).ToArray(); if (a.Geschafft || !heil || a.Versuche >= _r.Versuche) break; tag = a.Ende.AddDays(1 + _r.Ruhetage);
        }
        Schluss(a); _k.BeendeFern(_leute); return a;
    }
    /// <summary>Eine Tour, die auf der Karte zu Ende ging, weil der Spieler dabei war.</summary>
    public Fernausgang VonDerKarte(Bergtour t, int start, int ziel) { var a = new Fernausgang { Versuche = 1 }; Werte(a, t, 0, start, ziel); foreach (var s in t.Verlauf.Stuecke) a.Hoechster = Math.Max(a.Hoechster, s.HoechsterPunkt); Schluss(a); return a; }
    public Zufall Wurf => _w;
    /// <summary>Die Tour, die noch läuft, wenn nur bis zu einem Tag gerechnet wurde.</summary>
    public Bergtour? Offen { get; private set; }

    private void Gerettet(Fernausgang a) { foreach (var e in _k.Einsaetze) a.Rettung.Add(((int)Math.Round(e.KostenM), e.Fuer.Where(n => n < 1_000_000).Order().ToArray())); _k.Einsaetze.Clear(); }

    private bool InDerWand(int feld) => _k.EndetInDerWand(feld);

    /// <summary>Trägt ein, was auf dieser Tour geschah. Gibt ja, wenn alle heil sind.</summary>
    private bool Werte(Fernausgang a, Bergtour t, int naechte, int start, int ziel)
    {
        var v = t.Verlauf; var leute = t.Gruppen.SelectMany(g => g.Leute).DistinctBy(l => l.Nummer).ToArray(); a.Ende = v.Ende!.Value.Tag; bool heil = true; var g = _k.Gelaende!;
        foreach (var x in v.Vorfaelle) if (x.Art == Vorfallart.Tot && a.Ereignisse.All(e => e.Wer != x.Kletterer || e.Art == Fernart.Verletzt)) a.Ereignisse.Add(new(x.Tag, x.Kletterer, v.Vorfaelle.Any(y => y.Kletterer == x.Kletterer && y.Art == Vorfallart.Vermisst) ? Fernart.Verschollen : Fernart.Tot, (int)x.Ursache));
        foreach (var l in leute) if (!l.Lebt) { heil = false; if (a.Ereignisse.All(e => e.Wer != l.Nummer || e.Art == Fernart.Verletzt)) a.Ereignisse.Add(new(a.Ende, l.Nummer, Fernart.Verschollen, (int)l.Koerper.Ursache)); } else { Koerperlich(a, l, a.Ende); if (l.Koerper.Leiden.Any(x => x.Stufe >= Stufe.Leicht)) heil = false; }
        if (v.Vorfaelle.Where(x => x.Art == Vorfallart.Gerettet).Select(x => x.Kletterer).Concat(v.Geholfen).Distinct().Order().ToArray() is { Length: > 0 } entschuldigt) a.Rettung.Add((0, entschuldigt));
        var bis = v.Stuecke.Where(s => s.Geschafft && !s.Abwaerts && s.Felder.Length > 0 && s.Felder[^1] == ziel).ToArray();
        if (bis.Length > 0) { a.Geschafft = true; a.Durch = bis.SelectMany(s => s.Leute).Distinct().Order().ToArray(); a.Gipfeltag = bis.Min(s => s.Tag); a.Stunden = v.Stuecke.Where(s => !s.Abwaerts && s.Leute.Contains(a.Durch[0])).Sum(s => s.Stunden); }
        // Manche Route hört in der Karte ein paar Meter neben dem Gipfel auf. Wer sie ganz geklettert ist, war oben, nur nicht bei einer, die in der Wand endet. ANNAHME
        a.Oben = v.Gipfel.SelectMany(x => x.Leute).Concat(a.Geschafft && !InDerWand(ziel) ? a.Durch : Array.Empty<int>()).Where(n => n < 1_000_000).Distinct().Order().ToArray(); if (a.Oben.Length > 0) a.Gipfeltag ??= v.Gipfel.Min(x => x.Tag); a.Flaschen |= v.Stuecke.Any(s => s.MitFlasche.Length > 0);
        // Klar genug, um die Wände ringsum zu sehen: der Tag, an dem er am höchsten war, wenn er wenigstens die halbe Route geklettert ist
        double unten = g.Z[start], oben = g.Z[ziel]; var welt = _k.Welt!; var sah = new List<int>(a.SahAlles);
        foreach (var l in leute) if (l.Lebt && v.Stuecke.Where(s => Array.IndexOf(s.Leute, l.Nummer) >= 0).MaxBy(s => s.HoechsterPunkt) is { } s && s.HoechsterPunkt >= (unten + oben) / 2 && welt.Vorhersage.Tagesphase(welt.Zone, s.Tag) == Phase.Gut) sah.Add(l.Nummer); a.SahAlles = sah.ToArray();
        foreach (var (wer, was) in _r.Gelernt(v, g, leute, _x.Leiter, _kennt, naechte)) Merke(wer, was); return heil;
    }

    // ---- Expeditionen --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Lager und Dauer plant der Leiter am Anfang, danach läuft sie Tag für Tag von Lager zu Lager (P345). null, wenn es auf dieser Route keine Schlafplätze gibt, dann gehen sie als einfaches Team.</summary>
    public Fernausgang? Expedition(double gehtage)
    {
        Anfang(); _k.SetzeWuerfel(_w); var g = _k.Gelaende!; var route = g.Route(_x.Route)!; var linie = Linien.Linie.Aus(route); double basis = g.Z[linie.Start], gipfel = g.Z[linie.Ziel]; var welt = _k.Welt!; int jahr = welt.Jahr.Jahr; var l = new List<Mitglied>();
        foreach (var k in _leute) { _k.Kartei.Leihe(k); _k.Koerperregeln.BeginneTour(_k.Koerper(k.Nummer), _w, _x.Ab, basis); var m = _k.Mitglied(k.Nummer, Ausstattung.Neueste(welt.Jahr, Teile), 6); m.Ziel = Zielgewicht.Gross; m.Geher.KenntWeg = _kennt(k.Nummer) || welt.Jahr.Kennt(route.Nr); l.Add(m); }
        List<Mitglied> ht;
        // Zu manchen Ländern, etwa Bhutan, steht noch nicht in den Daten, woher Hochträger kommen. Dann gehen sie ohne. ANNAHME
        try { ht = _k.StelleHochtraeger(_x.Ziel, Spielkern.Hochtraegerwunsch((int)Math.Round(_leute.Count * _r.HochtraegerJe)), basis, _x.Ab); } catch (ArgumentException) { ht = new(); } var nr = ht.Select(h => h.Nummer).ToHashSet(); var alle = l.Concat(ht).ToArray(); bool flaschen = gipfel >= (jahr >= 1978 ? _r.FlaschenSeit78 : _r.Flaschen);
        if (_k.PlaneExpedition(_x.Leiter, alle, nr, linie, _x.Ab, flaschen) is not { } plan)
        {
            // So hoch geht niemand als einfaches Team los, ohne Lager und ohne sich an die Höhe zu gewöhnen. Sie sehen sich den Berg an und reisen wieder ab (EICHEN-B)
            _k.Frisch(); if (gipfel < _r.OhnePlanBis) return null; Anfang(); var nichts = new Fernausgang { Ende = _x.Bis > _x.Ab ? _x.Bis : _x.Ab }; Schluss(nichts); return nichts;
        }
        var hakenVorher = _k.Unterwegs.Rechnung.Stecken!.Speichern(); int seilVorher = _k.Unterwegs.Fixseile.Naechste; var e = _k.BeginneExpedition(plan, alle, nr, _x.Leiter, _x.Ab, Math.Max(10, _x.Bis.DayNumber - _x.Ab.DayNumber + 1), gehtage);
        var a = new Fernausgang { Ende = _x.Ab, Versuche = 1, Flaschen = plan.Plan.Flaschen }; var zettel = l.ToDictionary(m => m.Nummer, _ => new Fernregeln.Zettel()); bool eis = route.WertEis > route.WertFels; var vorher = new Dictionary<int, (int Wo, bool Oben, bool Lebt)>(); double Hoch(int wo) => wo < e.Lager.Count ? e.Lager[wo].Hoehe : gipfel;
        var not = new HashSet<int>(); var durch = new HashSet<int>(); bool gefuehrt = false; bool Schwer(Mitglied m) => m.Koerper.Leiden.Any(q => q.Stufe >= Stufe.SehrSchwer);
        while (e.Stand == Expeditionsstand.Laeuft)
        {
            foreach (var t in e.Leute) vorher[t.Nummer] = (t.Wo, t.WarOben, t.M.Lebt); var tag = e.Heute; int angriffe = e.Versuche; _k.RechneTag();
            foreach (var t in e.Leute)
            {
                var (wo, oben, lebte) = vorher[t.Nummer]; if (!lebte) continue; if (!t.M.Lebt) { if (t.Hochtraeger) a.Hochtraegertote++; else a.Ereignisse.Add(new(tag, t.Nummer, t.Vermisst is null ? Fernart.Tot : Fernart.Verschollen, (int)t.M.Koerper.Ursache)); continue; }
                if (t.Hochtraeger || t.Heim || !zettel.TryGetValue(t.Nummer, out var z)) continue; bool heuteOben = t.WarOben && !oben; double hoch = Math.Max(Hoch(wo), Hoch(t.Wo)); if (heuteOben) hoch = gipfel;
                void Geht(int von, bool hinunter) { var b = e.Berg.Etappe(Math.Min(von, e.Lager.Count - 1), tag, false); double h = hinunter ? b.StundenHinunter : b.Stunden; _r.Unterwegs(z, h, t.M.Geher.LastKg); if (b.Steil > 0) _r.Klettern(z, h * b.Steil, (int)Math.Round((double)b.Schwerste), eis); _r.Gefahr(z, h, (int)Math.Round((double)b.Schwerste), b.Steil > 0); }
                if (heuteOben) { Geht(e.Lager.Count - 1, false); Geht(e.Lager.Count - 1, true); } else if (wo != t.Wo) for (int s = Math.Min(wo, t.Wo); s < Math.Max(wo, t.Wo); s++) Geht(s, t.Wo < wo);
                _r.Hoehentag(z, hoch, plan.Plan.Flaschen && hoch > e.Basislager.FlascheAb); _r.Nacht(z, Hoch(t.Wo)); if (t.Nummer == e.Leiter) _r.Leitertag(z, alle.Length);
            }
            // Eine schwere Notlage: Jemand ist verschwunden oder sehr schwer verletzt oder krank. ANNAHME: Es trifft ihn selbst und alle, die höchstens ein Lager weit weg sind, jeden einmal auf der Fahrt
            foreach (var t in e.Leute)
            {
                if (t.Vermisst is null && !Schwer(t.M) || !not.Add(t.Nummer)) continue;
                foreach (var o in e.Leute) if (o.M.Lebt && !o.Hochtraeger && !o.Heim && (o == t || Math.Abs(o.Wo - t.Wo) <= 1) && zettel.TryGetValue(o.Nummer, out var z) && durch.Add(o.Nummer)) _r.Notlage(z, false);
                if (!gefuehrt && e.Leute.Any(o => o.Nummer == e.Leiter && o.M.Lebt) && zettel.TryGetValue(e.Leiter, out var chef)) { gefuehrt = true; _r.DurchNot(chef); }
                if (t.Vermisst is not null && zettel.TryGetValue(t.Nummer, out var er)) _r.Biwak(er);       // eine Nacht draußen, die niemand geplant hat
            }
            a.Versuche = Math.Max(a.Versuche, e.Versuche);
        }
        Gerettet(a);
        a.Ende = e.Heute; a.Oben = e.Leute.Where(t => t.WarOben && !t.Hochtraeger).Select(t => t.Nummer).Order().ToArray(); a.Durch = a.Oben; a.Geschafft = e.Leute.Any(t => t.WarOben); if (e.Gipfel.Count > 0) a.Gipfeltag = e.Gipfel.Min(x => x.Tag); a.Hoechster = a.Geschafft ? gipfel : e.Lager.Max(x => x.Hoehe);
        if (a.Durch.Length == 0) a.Geschafft = false; if (!a.Geschafft) a.Gipfeltag = null;
        foreach (var t in e.Leute) if (!t.Hochtraeger && t.M.Lebt) { Koerperlich(a, t.M, a.Ende); if (zettel.TryGetValue(t.Nummer, out var z)) Merke(t.Nummer, z.Fertig()); } a.SahAlles = e.Leute.Where(t => !t.Hochtraeger && t.M.Lebt && t.WarOben).Select(t => t.Nummer).ToArray();
        // Was sie am Berg lassen, kommt erst dazu, wenn sie fertig sind, denn sie rechnen neben den anderen her
        var b = _k.Blatt!; int Um(int f) => b.AufKarte[f]; a.Haken = Bergzustand.HakenDazu(hakenVorher, _k.Unterwegs.Rechnung.Stecken.Speichern()); a.Seile = Bergzustand.SeileUm(Bergzustand.SeileAb(_k.Unterwegs.Fixseile.Speichern(), seilVorher), Um);
        a.Lager = Bergzustand.LagerUm(_k.Lagerbuch.Speichern()["liste"], Um, _x.Nr, int.MinValue); Schluss(a); _k.BeendeExpedition(); _k.Frisch(); return a;
    }
}
