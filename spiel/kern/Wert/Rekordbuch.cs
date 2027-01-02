using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Wert;

/// <summary>Was es an einem Berg oder auf einer Route schon gab, wie oft jeweils. Zwei heißt zweimal oder öfter, mehr muss niemand wissen (P127).</summary>
public sealed record Bisher
{
    public int Begangen { get; init; }
    /// <summary>Ist sie nur mit Haken gemacht, kann sie noch jemand als Erster frei klettern (P47).</summary>
    public int Frei { get; init; }
    /// <summary>Bei der ersten Begehung zog sich jemand an Haken hoch.</summary>
    public bool ErstMitHaken { get; init; }
    public int Winter { get; init; }
    public int OhneFlasche { get; init; }
    public int HoechsterRang { get; init; }
    public int MitDiesemRang { get; init; }
    /// <summary>Bestzeit in Stunden vom Losgehen bis oben, null wenn man keine kennt.</summary>
    public double? BesteZeit { get; init; }
    /// <summary>Höchster Punkt in Metern, den ein Gescheiterter erreicht hat.</summary>
    public double? HoechsterPunkt { get; init; }

    internal Bisher Dazu(bool frei, bool winter, bool ohneFlasche, int rang, double stunden) => this with
    {
        Begangen = Begangen + 1, ErstMitHaken = ErstMitHaken || (Begangen == 0 && !frei), Frei = Frei + (frei ? 1 : 0), Winter = Winter + (winter ? 1 : 0), OhneFlasche = OhneFlasche + (ohneFlasche ? 1 : 0),
        HoechsterRang = Math.Max(HoechsterRang, rang), MitDiesemRang = rang > HoechsterRang ? 1 : MitDiesemRang + (rang == HoechsterRang ? 1 : 0), BesteZeit = stunden > 0 ? Math.Min(BesteZeit ?? double.PositiveInfinity, stunden) : BesteZeit,
    };
}

/// <summary>Ein Gipfel oder ein Wandende, so wie es ins Rekordbuch kam. Ort ist die Nummer in den Orten der Gegend, -1 ohne Gipfel.</summary>
public sealed record Buchgipfel(int Ort, string Weg, bool NeueRoute, bool Frei, int Stelle, int[] Felder);

/// <summary>Ein Eintrag ins Rekordbuch (F24). Steht im Spielstand, damit er nach dem Laden noch gilt.</summary>
public sealed record Buchung(Buchgipfel[] Gipfel, int Rang, double Stunden, bool Ueberschreitung, string[] Preise, bool Winter, bool OhneFlasche, int Menschen, int[]? Gerade = null, string Gegend = "", string Schluessel = "");

/// <summary>
/// Alles, was vor dieser Tour schon gemacht war, in der Gegend und bei den großen Preisen (S4.5). Bis Ende 1962 kommt es aus Karte und Berghistorie, danach aus dem Jahr der ersten Begehung
/// und der geschätzten Zahl der Seilschaften. Gefragt wird je Berg oder Route, gesucht wird nie. <see cref="Merke"/> trägt eine Tour nach, dann zählt die nächste als Wiederholung.
/// </summary>
public sealed class Rekordbuch
{
    private readonly WeltAmBerg _welt; private readonly Gelaende _g; private readonly Wertregeln _r; private readonly Steckregeln _s; private readonly Linienregeln _l;
    private readonly Dictionary<string, Bisher> _berg = new(StringComparer.Ordinal), _route = new(StringComparer.Ordinal);
    private readonly Dictionary<(string, string), int> _kante = new();
    private readonly Dictionary<string, int> _menschen = new(StringComparer.Ordinal);
    private readonly HashSet<string> _weg = new(StringComparer.Ordinal);
    private readonly Dictionary<(int, int), bool> _gerade = new();
    private readonly Dictionary<int, Bergangabe> _angabe = new();

    public int Jahr { get; }
    /// <summary>So viele erste freie Begehungen ab Grad 7 gab es seit 1963 auf der ganzen Welt (P127).</summary>
    public double FreieWeltweit { get; private set; }

    private readonly Func<int, Bergangabe?>? _statt;

    /// <param name="statt">Nur für Prüfungen: ein anderer Berg an dieser Stelle.</param>
    public Rekordbuch(WeltAmBerg welt, Wertregeln regeln, Steckregeln seilschaften, Linienregeln linien, Func<int, Bergangabe?>? statt = null)
    {
        _statt = statt;
        _welt = welt; _g = welt.Gelaende; _r = regeln; _s = seilschaften; _l = linien; Jahr = welt.Jahr.Jahr;
        FreieWeltweit = (Jahr - Weltjahr.Erstes) * regeln.FreieJeJahr;
    }

    // ---- Berge und Routen ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Gipfel zu einer Nummer in den Orten der Gegend.</summary>
    public Bergangabe Gipfel(int ort)
    {
        if (!_angabe.TryGetValue(ort, out var a)) { var o = _g.Orte[ort]; _angabe[ort] = a = _statt?.Invoke(ort) ?? (Zuordnung.TryGetValue(ort, out var ziel) ? _r.AngabeZu(ziel)! with { Hoehe = o.Z } : _r.Angabe(o.Name, o.Z, o.NebengipfelVon)); }
        return a;
    }

    /// <summary>
    /// Manches Ziel findet man über Name und Höhe nicht, weil in der Liste keine oder eine andere Höhe steht oder das Ziel ein Fels mit mehreren Köpfen ist (FIX-13, Fund 15). Dann sagt der Name allein, wer gemeint ist,
    /// sonst der Gipfel gleich neben dem Ende seiner Routen. ANNAHME: Gleich daneben heißt höchstens 300 m.
    /// </summary>
    private Dictionary<int, string> Zuordnung => _zuordnung ??= Ordne();
    private Dictionary<int, string>? _zuordnung;
    private Dictionary<int, string> Ordne()
    {
        var aus = new Dictionary<int, string>(); var frei = new List<int>(); var da = new HashSet<string>(StringComparer.Ordinal); if (_statt is not null) return aus;
        foreach (int o in _g.Gipfel) if (_r.Angabe(_g.Orte[o].Name, _g.Orte[o].Z, _g.Orte[o].NebengipfelVon).Id is { Length: > 0 } id) da.Add(id); else if (_g.Orte[o].Feld >= 0) frei.Add(o);
        var offen = _g.Routen.Where(r => r.Felder.Length > 1 && !da.Contains(r.Ziel)).GroupBy(r => r.Ziel).Select(z => (Ziel: z.Key, Routen: z.ToArray(), Berg: _r.AngabeZu(z.Key))).Where(z => z.Berg is not null).OrderBy(z => z.Ziel, StringComparer.Ordinal).ToArray();
        foreach (var z in offen) foreach (int o in frei) if (_g.Orte[o].Name == z.Berg!.Name) aus.TryAdd(o, z.Ziel);
        foreach (var z in offen) if (!aus.ContainsValue(z.Ziel)) foreach (var r in z.Routen)
        {
            int best = -1; double weit = 300; foreach (int o in frei) { double x = (double)_g.X[r.Felder[^1]] - _g.X[_g.Orte[o].Feld], y = (double)_g.Y[r.Felder[^1]] - _g.Y[_g.Orte[o].Feld], w = Math.Sqrt(x * x + y * y); if (w < weit) (best, weit) = (o, w); }
            if (best >= 0) aus.TryAdd(best, z.Ziel);
        }
        return aus;
    }
    private Dictionary<string, int[]>? _gipfelZu;
    /// <summary>Die Gipfel der Karte, die zu diesem Ziel gehören. Meist einer, bei einem Felsgebiet mehrere, leer, wenn die Karte keinen kennt.</summary>
    public IReadOnlyList<int> GipfelZu(string ziel) => (_gipfelZu ??= _g.Gipfel.Where(o => Gipfel(o).Id.Length > 0).GroupBy(o => Gipfel(o).Id, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.ToArray(), StringComparer.Ordinal)).TryGetValue(ziel, out var l) ? l : Array.Empty<int>();
    /// <summary>Was ein Ziel zählt, so wie es auf dieser Karte steht. Kennt sie keinen Gipfel dazu, zählt die Liste.</summary>
    public Bergangabe? Ziel(string ziel, double hoehe) => GipfelZu(ziel) is { Count: > 0 } l ? Gipfel(l[0]) : _r.AngabeZu(ziel) is { } a ? a.Hoehe > 0 ? a : a with { Hoehe = hoehe } : null;
    private static string Kennung(Bergangabe b) => b.Id.Length > 0 ? b.Id : b.Name;

    /// <summary>So viele Seilschaften waren bis Ende des Vorjahres auf einer Route.</summary>
    private double Seilschaften(Route r) { double n = 0; if (r.Jahr is int j) for (int y = j; y < Jahr; y++) n += _s.Seilschaften(r, y); return n; }

    /// <summary>Bei einer Tour auf Zeit die beste bekannte Zeit einer Route (SPIELTEST-2, Punkt 18). In der Karriere kommt sie aus der Welt.</summary>
    public Func<string, double?>? Zeiten { get; set; }

    public Bisher AnRoute(string id)
    {
        if (!_route.TryGetValue(id, out var b)) _route[id] = b = _g.Route(id) is { } r ? Aus(r) : new Bisher(); return b.BesteZeit is null && Zeiten?.Invoke(id) is { } h ? b with { BesteZeit = h } : b;
    }

    private Bisher Aus(Route r)
    {
        // In der Karriere zählt, was in dieser Welt geschah. Eine Route aus demselben Jahr kennt die Szene noch nicht, gemacht ist sie trotzdem
        if (Welt?.Route(r.Id) is { } hier) return Neu(r, Math.Max(1, hier.Jahr < Jahr ? Seilschaften(r) : 1)) with { BesteZeit = Welt.Bestzeit(r.Id) };
        var stand = _welt.Jahr.Routen[r.Nr];
        if (stand is Routenstand.NochNicht or Routenstand.Versuch) return new Bisher();
        // Solange der Berg frei ist, hat auch keine Route ohne Jahr und kein Versuch hinaufgeführt
        if (_r.AngabeZu(r.Ziel) is { } berg && NochFrei(berg)) return new Bisher();
        // Fehlt das Jahr, bekommt niemand die erste Begehung geschenkt. Sie zählt wie oft gemacht
        double n = r.Jahr is null || stand == Routenstand.Ungeklaert ? _r.Viele : Math.Max(1, Seilschaften(r));
        var erfolge = _welt.Jahr.ErfolgeBis1962.Where(e => e.Route == r.Id).ToArray();
        bool viele = n >= _r.Viele, allein = viele || erfolge.Any(e => e.Rekord == "Erste allein"), winter = erfolge.Any(e => e.Rekord == "Erste im Winter");
        int rang = Math.Max(r.RangBis1962 ?? 0, n < 1.5 ? _r.RangNeu : _r.RangWiederholt), zahl = n < 1.5 ? 1 : 2;
        // Was leichter als 7 ist, klettert jeder frei, der es kann. Nach der zweiten Begehung gilt so eine Route als frei gemacht, auch wenn die Ersten Haken nahmen (Annahme)
        bool haken = r.FreiBis1962 is null ? MitHaken(r) : !r.FreiBis1962.Value && !(r.WertFels < 7 && zahl > 1);
        return new Bisher
        {
            Begangen = zahl, Frei = haken ? 0 : zahl, ErstMitHaken = haken, Winter = viele ? 2 : winter ? 1 : 0, HoechsterRang = allein ? 5 : rang, MitDiesemRang = allein ? viele ? 2 : 1 : zahl, BesteZeit = Welt?.Bestzeit(r.Id),
        };
    }
    /// <summary>Eine Route, die in dieser Welt seit 1963 dazukam, mit so vielen Seilschaften seitdem.</summary>
    private Bisher Neu(Route r, double n)
    {
        int zahl = n < 1.5 ? 1 : 2; bool viele = n >= _r.Viele, haken = MitHaken(r) && !(r.WertFels < 7 && zahl > 1);
        return new Bisher { Begangen = zahl, Frei = haken ? 0 : zahl, ErstMitHaken = haken, Winter = viele ? 2 : 0, HoechsterRang = viele ? 5 : zahl == 1 ? _r.RangNeu : _r.RangWiederholt, MitDiesemRang = viele ? 2 : zahl };
    }

    // ---- Diese Welt oder die echte Geschichte (FIX-9) ------------------------------------------------------------------------------------------

    /// <summary>In der Karriere, was seit 1963 in dieser Welt geschah. Bei einer einzelnen Tour nichts, dann gelten die echten Jahre.</summary>
    private Weltgeschichte? Welt => _g.Geschichte;
    /// <summary>Hat das vor diesem Jahr schon jemand geschafft? In der Karriere zählt die echte Geschichte nur bis Ende 1962.</summary>
    private bool Schon(string preis, int? inEcht) => Welt is { } w ? inEcht < Weltjahr.Erstes || w.Weg(preis) : inEcht < Jahr;
    /// <summary>Eine erste Frau am Gipfel, in der Wand oder ein anderes erstes Mal mit eigenem Jahr.</summary>
    public bool SchonGemacht(string was, int? inEcht) => _weg.Contains(was) || Schon(was, inEcht);
    /// <summary>Die höchste Stufe, die es in diesem Stil auf der Welt schon gab.</summary>
    public int Weltgrenze(string stil)
    {
        if (Welt is not { } w) return _r.Weltgrenze(stil, Jahr); int s = _r.Weltgrenze(stil, Weltjahr.Erstes); string vorn = "weltgrenze|" + stil + "|";
        foreach (string p in w.Preise.Concat(_weg)) if (p.StartsWith(vorn, StringComparison.Ordinal)) s = Math.Max(s, int.Parse(p.AsSpan(vorn.Length), System.Globalization.CultureInfo.InvariantCulture)); return s;
    }
    /// <summary>Während der Spieler am Berg ist, war dort jemand anderes oben oder hat eine neue Route gemacht. Das Buch schlägt beides neu nach.</summary>
    public void Neues(string ziel, string route) { _berg.Remove(ziel); _route.Remove(route); }

    /// <summary>Neue Linien, die auf keiner Karte stehen und seit dem Anfang dieses Jahres jemand geklettert hat. Wer sie später wiederholt oder verlängert, hat keine ganz neue Route (P340).</summary>
    public IReadOnlyList<(string Id, int[] Felder)> Eigene => _eigene;
    private readonly List<(string Id, int[] Felder)> _eigene = new(); private readonly HashSet<int> _eigeneFelder = new();
    /// <summary>Geht über dieses Feld schon so eine Linie?</summary>
    public bool Eigenes(int feld) => _eigeneFelder.Contains(feld);

    /// <summary>Hat man sich auf dieser Route bei der ersten Begehung an Haken hochgezogen? Die Karte sagt es bis 1962, sonst zählt eine schwere Stelle mit Rissen oder Bohrhaken.</summary>
    private static bool MitHaken(Route r) => r.Abschnitte.Any(a => a.Haken > 0 && a.Fels >= 7) || (r.Abschnitte.Length == 0 && r.WertFels >= 7);

    /// <summary>
    /// Stand Anfang dieses Jahres noch niemand auf diesem Gipfel? Das sagt die Liste der Erstbesteigungen. Kennt sie das Jahr nicht, zählt eine Route der Karte, die seit 1963 bis dahin jemand gemacht hat.
    /// Eine Route ohne Jahr macht einen freien Gipfel nicht bestiegen.
    /// </summary>
    private bool NochFrei(Bergangabe a) => Welt is { } w ? a.FreiEnde1962 == true && w.Bestiegen(Kennung(a)) is null && !w.Routen.Any(r => r.Ziel == Kennung(a)) : a.FreiEnde1962 == true && (a.Erstbestiegen is int j ? j >= Jahr : !_g.RoutenAmZiel(Kennung(a)).Select(nr => _g.Routen[nr]).Any(r => !r.Versuch && r.Jahr >= Weltjahr.Erstes && r.Jahr < Jahr));

    /// <summary>Was es auf dem Berg mit dieser Kennung schon gab, null wenn sie niemand kennt.</summary>
    public Bisher? AmZiel(string ziel) => _r.AngabeZu(ziel) is { } a ? AmBerg(a) : null;
    public Bisher AmBerg(int ort) => AmBerg(Gipfel(ort));

    public Bisher AmBerg(Bergangabe a)
    {
        string id = Kennung(a);
        if (_berg.TryGetValue(id, out var b)) return b;
        // In erschlossenen Gebirgen war auf jedem Gipfel schon alles da, auch jemand allein und im Winter (P215). Nur ohne Seil und ganz frei ist etwas Eigenes
        if (a.Erschlossen) return _berg[id] = new Bisher { Begangen = 2, Frei = 2, Winter = 2, HoechsterRang = 5, MitDiesemRang = 2 };
        var routen = _g.RoutenAmZiel(id).Select(nr => AnRoute(_g.Routen[nr].Id)).Where(x => x.Begangen > 0).ToArray();
        // Nach der Liste bestiegen, auch wenn keine Route davon weiß: Mit Jahr war es mindestens einmal, ohne Jahr zählt es wie oft gemacht
        bool frei = NochFrei(a); int mindestens = frei || a.FreiEnde1962 is null ? 0 : a.Erstbestiegen is null && Welt is null ? 2 : 1;
        int n = frei ? 0 : Math.Clamp(routen.Sum(x => x.Begangen), mindestens, 2), rang = routen.Select(x => x.HoechsterRang).DefaultIfEmpty(0).Max(), menschen = a.Hauptgipfel8000 ? Oben(a) : 0;
        if (a.Hauptgipfel8000 && menschen > 0) n = Math.Max(n, menschen > 4 ? 2 : 1);
        int Seit(string preis, int sonst) => _r.PreisGibtEs(preis, a.Name) ? Schon(preis + "|" + a.Name, _r.Preis(preis, a.Name).InEcht) ? Welt is null ? 2 : 1 : 0 : sonst;
        int ohne = a.Hauptgipfel8000 ? a.Name switch { "Mount Everest" => Schon("everest_ohne_flasche", _r.Preis("everest_ohne_flasche").InEcht) ? Welt is null ? 2 : 1 : 0, "K2" => Schon("k2_ohne_flasche", _r.Preis("k2_ohne_flasche").InEcht) ? Welt is null ? 2 : 1 : 0, _ => Seit("achttausender_ohne_flasche", 2) } : n;
        double? hoch = _g.RoutenAmZiel(id).Select(nr => _g.Routen[nr]).Where(r => (r.Versuch || frei) && r.Felder.Length > 0 && r.Jahr < Jahr).Select(r => (double?)r.Felder.Max(f => _g.Z[f])).DefaultIfEmpty(null).Max();
        return _berg[id] = new Bisher { Begangen = n, Frei = routen.Any(x => x.Frei > 0) ? 2 : 0, Winter = a.Hauptgipfel8000 ? Seit("achttausender_winter", 0) : 0, OhneFlasche = ohne, HoechsterRang = rang, MitDiesemRang = n, HoechsterPunkt = hoch };
    }

    /// <summary>So viele Menschen waren vor dieser Tour auf einem der 14 Hauptgipfel (P318).</summary>
    public int Menschen(Bergangabe b) => Oben(b) is var n && n == int.MaxValue ? n : n + _menschen.GetValueOrDefault(Kennung(b));

    private int Oben(Bergangabe b) => Welt is not { } w ? _r.MenschenOben(b.Name, Jahr - 1) : _r.MenschenOben(b.Name, Weltjahr.Erstes - 1) is var n && n == int.MaxValue ? n : n + w.Menschen(Kennung(b));

    /// <summary>
    /// Wie viele an einer Linie schon scheiterten, bevor sie jemand schaffte: Versuche in der Karte, die zu mehr als 70 % auf ihr liegen.
    /// </summary>
    public int Gescheitert(string ziel, HashSet<int> felder) => _g.RoutenAmZiel(ziel).Select(nr => _g.Routen[nr]).Count(r => r.Versuch && r.Jahr < Jahr && r.Felder.Length > 0 && Neuheit.Neu(Neuheit.Zaehlt(_g, r.Felder), felder) < _l.NeuAb);

    // ---- Überschreitungen (P316) -----------------------------------------------------------------------------------------------------------------

    private (string, string) Kante(int a, int b) { string x = Kennung(Gipfel(a)), y = Kennung(Gipfel(b)); return string.CompareOrdinal(x, y) <= 0 ? (x, y) : (y, x); }

    /// <summary>Wie oft schon jemand in einem Zug von einem Gipfel zum anderen kam, egal in welcher Richtung.</summary>
    /// <param name="schwerste">Schwerste Stelle der Verbindung. In erschlossenen Gebirgen gilt sie bis Wert 6 als gemacht.</param>
    public int Verbindung(int a, int b, int schwerste) => _kante.TryGetValue(Kante(a, b), out int n) ? n : Gipfel(a).Erschlossen && Gipfel(b).Erschlossen && schwerste <= _r.VerbindungBis ? 2 : 0;
    /// <summary>Wie oft ein einzelner Berg ab 7.000 m schon überschritten wurde.</summary>
    public int Ueberschritten(int ort) => _kante.TryGetValue((Kennung(Gipfel(ort)), ""), out int n) ? n : Gipfel(ort).Hauptgipfel8000 && Gipfel(ort).Name == "Mount Everest" && Schon("ueberschreitung_achttausender", _r.Preis("ueberschreitung_achttausender").InEcht) ? 1 : 0;

    /// <summary>Neu ist sie, wenn mindestens die Hälfte der Verbindungen noch niemand in einem Zug gemacht hat.</summary>
    public (Rekordstufe Stufe, double Mal) Ueberschreitung(IReadOnlyList<int> wieOft)
    {
        double ab = _r.UeberNeuAb * wieOft.Count;
        return wieOft.Count(n => n == 0) >= ab ? (Rekordstufe.Erster, _r.UeberErster) : wieOft.Count(n => n <= 1) >= ab ? (Rekordstufe.Wiederholung, _r.UeberWieder) : (Rekordstufe.Danach, _r.UeberDanach);
    }

    // ---- Wände und Preise ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Gibt es durch diese Wand schon eine Direttissima (P193)?</summary>
    public bool GeradeGemacht(int wand, int gipfel) { if (!_gerade.TryGetValue((wand, gipfel), out bool x)) _gerade[(wand, gipfel)] = x = Direttissima.SchonGemacht(_welt, wand, gipfel, _l); return x; }

    /// <summary>Ist ein großer Preis noch zu haben? In Klammern steht bei manchen der Berg.</summary>
    public bool NochDa(string name, int? inEcht) => !_weg.Contains(name) && !Schon(name, inEcht);

    // ---- Nachtragen -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Trägt eine fertige Tour ein. Die nächste Tour ist dann eine Wiederholung.</summary>
    /// <param name="menschen">Wie viele verschiedene Leute dabei oben standen.</param>
    public void Merke(Leistung l, bool winter, bool ohneFlasche, int menschen, (int Wand, int Gipfel)? gerade = null, string schluessel = "") =>
        Trage(new Buchung(l.Gipfel.Select(g => new Buchgipfel(g.Ort, g.Weg, g.NeueRoute, g.Frei, g.Rechnung.Stelle, g.NeueRoute ? g.Felder.ToArray() : Array.Empty<int>())).ToArray(), l.Rang, l.Stunden,
            l.UeberschreitungStufe is not null, l.Preise.Select(p => p.Name).ToArray(), winter, ohneFlasche, menschen, gerade is var (w, o) ? new[] { w, o } : null, _g.Ordner, schluessel));

    /// <summary>Bekommt jeden neuen Eintrag, damit er in den Spielstand kommt.</summary>
    public Action<Buchung>? Gebucht { get; set; }

    /// <summary>Trägt einen Eintrag ein. Er muss zu diesem Gebiet gehören.</summary>
    public void Trage(Buchung l)
    {
        for (int i = 0; i < l.Gipfel.Length; i++)
        {
            var g = l.Gipfel[i];
            bool warNurHaken = g.Frei && !g.NeueRoute && AnRoute(g.Weg).Frei == 0 && g.Stelle >= 7;
            _route[g.Weg] = AnRoute(g.Weg).Dazu(g.Frei, l.Winter, l.OhneFlasche, l.Rang, l.Stunden);
            if (warNurHaken) FreieWeltweit++;
            if (g.NeueRoute && i == 0 && g.Felder.Length > 1 && _g.Route(g.Weg) is null && _eigene.All(x => x.Id != g.Weg)) { _eigene.Add((g.Weg, g.Felder)); _eigeneFelder.UnionWith(g.Felder); }
            if (g.Ort < 0) continue;
            var berg = Gipfel(g.Ort); string kennung = Kennung(berg);
            _berg[kennung] = AmBerg(berg).Dazu(g.Frei, l.Winter, l.OhneFlasche, l.Rang, 0);
            _menschen[kennung] = _menschen.GetValueOrDefault(kennung) + l.Menschen;
            if (i > 0 && l.Ueberschreitung && l.Gipfel[i - 1].Ort >= 0) _kante[Kante(l.Gipfel[i - 1].Ort, g.Ort)] = Verbindung(l.Gipfel[i - 1].Ort, g.Ort, g.Stelle) + 1;
            if (l.Gipfel.Length == 1 && l.Ueberschreitung) _kante[(kennung, "")] = Ueberschritten(g.Ort) + 1;
        }
        var berge = l.Gipfel.Where(g => g.Ort >= 0).Select(g => Gipfel(g.Ort)).ToArray();
        foreach (var name in l.Preise)
        {
            _weg.Add(name);
            // Manche Preise nehmen einen anderen mit: Ist der erste von beiden Bergen ohne Flasche gefallen, gibt es dort keinen zweiten, und die erste große Wand ohne Seil gibt es weltweit einmal
            if (name == "erster_achttausender_ohne_flasche_everest_k2") foreach (var b in berge) if (b.Name is "Mount Everest" or "K2") _weg.Add(b.Name == "K2" ? "k2_ohne_flasche" : "everest_ohne_flasche");
            if (name.StartsWith("wand_ohne_seil|", StringComparison.Ordinal) && berge.Any(b => b.Ruhm >= 100)) _weg.Add("wand_ohne_seil_erste");
        }
        if (l.Gerade is { Length: 2 } d) MerkeGerade(d[0], d[1]);
        Gebucht?.Invoke(l);
    }
    /// <summary>Durch diese Wand geht jetzt eine Direttissima.</summary>
    public void MerkeGerade(int wand, int gipfel) => _gerade[(wand, gipfel)] = true;
}
