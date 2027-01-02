using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

/// <summary>Ein Punkt, an dem eine Reise beginnt oder endet (P73).</summary>
/// <param name="Land">Auf Deutsch wie in daten/massivliste.json.</param>
public sealed record Reisepunkt(string Name, string Land, double Breite, double Laenge);

/// <summary>
/// Preise, Tempo und Orte für jede Reise (P73, P80, P132), einmal aus daten/reisen.json und daten/orte.json gelesen. Der Rechenweg steht hier, wer was nimmt, entscheidet <see cref="Zeitthema"/>.
/// </summary>
public sealed class Reiseregeln
{
    private readonly JsonElement _d;
    private readonly int[] _jahre;
    private readonly Dictionary<string, Reisepunkt> _orte = new(StringComparer.Ordinal);
    private readonly List<(Reisepunkt Wo, string Seite)> _haefen = new();
    private readonly (string Name, double S, double N, double W, double O)[] _land;
    private readonly Dictionary<string, List<string>> _faehren = new(StringComparer.Ordinal);
    private readonly HashSet<string> _arm, _suedasien;
    private readonly double[] _europa;
    private readonly double _umweg;
    private readonly (int Von, int Bis) _suez;

    public Bergflugregeln Bergflug { get; }
    public int HausbergeKm { get; }
    /// <summary>Mindestens so viel ist jedem ein Reisetag wert, in M.</summary>
    public double TagMindestensWert { get; }
    public double VerspaetungChance { get; }
    /// <summary>Einkaufspreis, Kosten im Monat und Plätze der drei Fahrzeuge (P73).</summary>
    public IReadOnlyDictionary<Fahrzeug, (int Kauf, int ImMonat, int Plaetze)> Fahrzeuge { get; }

    public Reiseregeln(Datenbestand daten)
    {
        _d = daten["reisen"]; _jahre = Jahreswerte.Ganze(_d.GetProperty("jahre")); _umweg = _d.GetProperty("umweg").GetDouble();
        var orte = daten["orte"];
        // Die Heimat eines Kletterers ist der Name einer Stadt oder die Kennung einer Bergregion
        foreach (var o in orte.GetProperty("wohnorte").EnumerateArray()) _orte[o.GetProperty("name").GetString()!] = Punkt(o, o.GetProperty("land").GetString()!);
        var laender = orte.GetProperty("gebirge").EnumerateArray().Where(g => g.GetProperty("massiv").ValueKind == JsonValueKind.Number).GroupBy(g => g.GetProperty("massiv").GetInt32()).ToDictionary(g => g.Key, g => g.First().GetProperty("land").GetString()!.Split(';')[0].Trim());
        foreach (var o in orte.GetProperty("bergregionen").EnumerateArray()) _orte[o.GetProperty("gegend").GetString()!] = Punkt(o, laender.GetValueOrDefault(o.GetProperty("massiv").GetInt32(), ""));
        var suez = _d.GetProperty("suez_seite"); var west = Texte(suez.GetProperty("west")); var ost = Texte(suez.GetProperty("ost")); string Seite(string n) => west.Contains(n) ? "west" : ost.Contains(n) ? "ost" : "";
        foreach (var o in orte.GetProperty("haefen_flugplaetze").EnumerateArray()) if (o.GetProperty("art").GetString() == "Hafen") _haefen.Add((Punkt(o, o.GetProperty("land").GetString()!), Seite(o.GetProperty("name").GetString()!)));
        foreach (var o in _d.GetProperty("haefen_dazu").EnumerateArray()) _haefen.Add((new Reisepunkt(o[0].GetString()!, o[1].GetString()!, o[2].GetDouble(), o[3].GetDouble()), Seite(o[0].GetString()!)));
        var l = _d.GetProperty("landmassen"); _land = l.GetProperty("liste").EnumerateArray().Select(x => (x[0].GetString()!, x[1].GetDouble(), x[2].GetDouble(), x[3].GetDouble(), x[4].GetDouble())).ToArray();
        void Faehre(string a, string b) { if (!_faehren.TryGetValue(a, out var x)) _faehren[a] = x = new(); x.Add(b); }
        foreach (var x in l.GetProperty("faehren").EnumerateArray()) { Faehre(x[0].GetString()!, x[1].GetString()!); Faehre(x[1].GetString()!, x[0].GetString()!); }
        var oe = _d.GetProperty("oeffentlich"); _arm = Texte(oe.GetProperty("arm")); _suedasien = Texte(oe.GetProperty("suedasien")); _europa = Jahreswerte.Zahlen(oe.GetProperty("europa")); _gemischt = oe.GetProperty("gemischt_hoechstens_km").GetDouble();
        _suez = (Monat(_d.GetProperty("suez_zu")[0].GetString()!), Monat(_d.GetProperty("suez_zu")[1].GetString()!));
        Bergflug = new Bergflugregeln(_d.GetProperty("bergflug"), _jahre); HausbergeKm = _d.GetProperty("hausberge_km").GetInt32(); TagMindestensWert = _d.GetProperty("womit").GetProperty("tag_mindestens_wert").GetDouble(); VerspaetungChance = _d.GetProperty("verspaetung").GetProperty("chance").GetDouble();
        Fahrzeuge = new[] { Fahrzeug.Motorrad, Fahrzeug.KleinesAuto, Fahrzeug.GrossesAuto }.ToDictionary(f => f, f => { var x = _d.GetProperty("fahrzeuge").GetProperty(f.ToString()); return (x.GetProperty("kauf").GetInt32(), x.GetProperty("im_monat").GetInt32(), x.GetProperty("plaetze").GetInt32()); });
        var w = _d.GetProperty("wege"); foreach (var a in new[] { "Motorrad", "Auto", "Bahn", "BusArm" }) _tempo[a] = Jahreswerte.Zahlen(w.GetProperty(a).GetProperty("km_am_tag"));
        _flug = w.GetProperty("Flugzeug"); _flugMal = Jahreswerte.Zahlen(_flug.GetProperty("preis_mal")); _selten = Jahreswerte.Tabelle(_flug.GetProperty("selten_mal")); _bus = Jahreswerte.Tabelle(w.GetProperty("Ueberlandbus").GetProperty("je_100_km"));
        double P(string a) => w.GetProperty(a).GetProperty("je_100_km").GetDouble(); (_motorrad, _auto, _bahn, _busArm, _schiff) = (P("Motorrad"), P("Auto"), P("Bahn"), P("BusArm"), P("Schiff"));
        _busKm = w.GetProperty("Ueberlandbus").GetProperty("km_am_tag").GetDouble(); _busBis = w.GetProperty("Ueberlandbus").GetProperty("bis").GetInt32(); _schiffKm = w.GetProperty("Schiff").GetProperty("km_am_tag").GetDouble(); _schiffBis = w.GetProperty("Schiff").GetProperty("bis").GetInt32();
        _trampEuropa = w.GetProperty("Trampen").GetProperty("km_am_tag").GetProperty("europa").GetDouble(); _trampSonst = w.GetProperty("Trampen").GetProperty("km_am_tag").GetProperty("sonst").GetDouble(); _faehre = w.GetProperty("Faehre").GetProperty("preis").GetDouble(); _faehreTage = w.GetProperty("Faehre").GetProperty("tage").GetDouble();
    }
    private readonly Dictionary<string, double[]> _tempo = new(StringComparer.Ordinal); private readonly JsonElement _flug; private readonly double[] _flugMal; private readonly (int[] Jahre, double[] Werte) _selten, _bus;
    private readonly double _motorrad, _auto, _bahn, _busArm, _schiff, _busKm, _schiffKm, _trampEuropa, _trampSonst, _faehre, _faehreTage, _gemischt; private readonly int _busBis, _schiffBis;

    private static HashSet<string> Texte(JsonElement l) => l.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
    private static Reisepunkt Punkt(JsonElement o, string land) => new(o.GetProperty("name").GetString()!, land, o.GetProperty("lage")[0].GetDouble(), o.GetProperty("lage")[1].GetDouble());
    /// <summary>Monate seit dem Jahr 0, aus "1967-06".</summary>
    internal static int Monat(string s) => int.Parse(s.AsSpan(0, 4), System.Globalization.CultureInfo.InvariantCulture) * 12 + int.Parse(s.AsSpan(5, 2), System.Globalization.CultureInfo.InvariantCulture) - 1;
    internal static int Monat(DateOnly t) => t.Year * 12 + t.Month - 1;

    // ---- Orte ------------------------------------------------------------------------------------------------------------------

    /// <summary>Wo jemand mit dieser Heimat wohnt. null, wenn der Ort nicht in daten/orte.json steht.</summary>
    public Reisepunkt? Heimat(string heimat) => _orte.GetValueOrDefault(heimat);

    /// <summary>Luftlinie in Kilometern.</summary>
    public static double Luftlinie(double b1, double l1, double b2, double l2)
    {
        const double g = Math.PI / 180;
        double h = Math.Pow(Math.Sin((b2 - b1) * g / 2), 2) + Math.Cos(b1 * g) * Math.Cos(b2 * g) * Math.Pow(Math.Sin((l2 - l1) * g / 2), 2);
        return 12742 * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }
    public static double Luftlinie(Reisepunkt a, Reisepunkt b) => Luftlinie(a.Breite, a.Laenge, b.Breite, b.Laenge);

    public string Landmasse(double breite, double laenge) { foreach (var x in _land) if (breite >= x.S && breite <= x.N && laenge >= x.W && laenge <= x.O) return x.Name; return "Eurasien"; }
    public string Landmasse(Reisepunkt p) => Landmasse(p.Breite, p.Laenge);
    public bool Europa(Reisepunkt p) => Landmasse(p) is "Eurasien" or "Großbritannien" or "Korsika" or "Lofoten" or "Island" && p.Breite >= _europa[0] && p.Breite <= _europa[1] && p.Laenge >= Math.Min(_europa[2], -25) && p.Laenge <= _europa[3];
    private bool Viel(Reisepunkt p) => Europa(p) || p.Land is "USA" or "Kanada";
    public bool Arm(string land) => _arm.Contains(land);

    /// <summary>Wie viele Fähren man braucht, 0 auf derselben Landmasse, null wenn es nur über das Meer oder durch die Luft geht.</summary>
    public int? Faehren(Reisepunkt a, Reisepunkt b)
    {
        string von = Landmasse(a), nach = Landmasse(b); if (von == nach) return von is "Antarktis" or "Arktis" or "Grönland" ? null : 0;
        var da = new Dictionary<string, int>(StringComparer.Ordinal) { [von] = 0 }; var reihe = new Queue<string>(); reihe.Enqueue(von);
        while (reihe.TryDequeue(out var x)) if (_faehren.TryGetValue(x, out var l)) foreach (var y in l) if (da.TryAdd(y, da[x] + 1)) { if (y == nach) return da[y]; reihe.Enqueue(y); }
        return null;
    }

    /// <summary>So weit ist es auf der Straße, mit dem üblichen Umweg.</summary>
    public double Fahrweg(double luftlinie) => luftlinie * _umweg;

    // ---- Womit man fahren kann --------------------------------------------------------------------------------------------------

    private double Tempo(string art, int jahr) => Jahreswerte.Gleitend(_jahre, _tempo[art], jahr);
    private static double Halbe(double tage) => Math.Max(.5, Math.Ceiling(tage * 2 - 1e-6) / 2);
    private static int Rund(double m) => (int)Math.Round(m, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Alle Arten, einmal von hier nach dort zu kommen, das Billigste zuerst. Preise für eine Person, beim eigenen Auto geteilt durch alle, die mitfahren. Zu Trampen, Bahn und Bus kommt die Fähre dazu, wenn Wasser dazwischen liegt.
    /// </summary>
    /// <param name="fahrzeug">Das eigene, wenn man eins hat.</param>
    /// <param name="leute">So viele fahren zusammen.</param>
    public IReadOnlyList<Reiseangebot> Angebote(Reisepunkt a, Reisepunkt b, DateOnly tag, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1)
    {
        var l = new List<Reiseangebot>(); double luft = Luftlinie(a, b), km = Fahrweg(luft); int jahr = tag.Year;
        void Land(Reiseart art, double preis, double kmAmTag, int faehren) => l.Add(new(art, Rund(preis + faehren * _faehre), Halbe(km / kmAmTag + faehren * _faehreTage), a.Name, b.Name));
        if (Faehren(a, b) is { } f)
        {
            Land(Reiseart.Trampen, 0, Europa(a) && Europa(b) ? _trampEuropa : _trampSonst, f);
            if (Oeffentlich(a, b, km, jahr) is { } o) Land(o.Art, km / 100 * o.Preis, o.Km, f);
            if (fahrzeug == Fahrzeug.Motorrad) Land(Reiseart.Motorrad, km / 100 * _motorrad, Tempo("Motorrad", jahr), f);
            else if (fahrzeug != Fahrzeug.Keins) { int plaetze = Fahrzeuge[fahrzeug].Plaetze; Land(Reiseart.Auto, km / 100 * _auto / Math.Clamp(leute, 1, plaetze), Tempo("Auto", jahr), f); }
        }
        if (Flug(a, b, luft, jahr) is { } flug) l.Add(flug);
        if (Schiff(a, b, tag) is { } schiff) l.Add(schiff);
        // Wer schon dort wohnt, muss nicht reisen, auch nicht in der Antarktis, wo es weder Straße noch Hafen gibt
        if (l.Count == 0 && luft < 1) l.Add(new(Reiseart.Trampen, 0, 0, a.Name, b.Name));
        // Kurze Strecken fährt man sonst. Wo keine Straße ist, wie zwischen zwei Bergen in der Antarktis, fliegt man auch sie
        if (l.Count == 0 && Flug(a, b, luft, jahr, true) is { } kurz) l.Add(kurz);
        return l.OrderBy(x => x.Preis).ThenBy(x => x.Tage).ToArray();
    }

    private (Reiseart Art, double Preis, double Km)? Oeffentlich(Reisepunkt a, Reisepunkt b, double km, int jahr)
    {
        bool aArm = Arm(a.Land), bArm = Arm(b.Land);
        if (!aArm && !bArm) return (Reiseart.Bahn, _bahn, Tempo("Bahn", jahr));
        if (aArm && bArm) return (Reiseart.Bus, _busArm, Tempo("BusArm", jahr));
        if (Europa(a) && _suedasien.Contains(b.Land) || Europa(b) && _suedasien.Contains(a.Land)) return jahr <= _busBis ? (Reiseart.Ueberlandbus, Jahreswerte.InStufen(_bus.Jahre, _bus.Werte, jahr), _busKm) : null;
        return km <= _gemischt ? (Reiseart.Bahn, _bahn, Tempo("BusArm", jahr)) : null;
    }

    private Reiseangebot? Flug(Reisepunkt a, Reisepunkt b, double luft, int jahr, bool auchKurz = false)
    {
        if (!auchKurz && luft < _flug.GetProperty("mindestens_km").GetDouble()) return null; double ab = _flug.GetProperty("ab_km").GetDouble();
        double preis = _flug.GetProperty("fest").GetDouble() + Math.Min(luft, ab) / 100 * _flug.GetProperty("je_100_km").GetDouble() + Math.Max(0, luft - ab) / 100 * _flug.GetProperty("danach_je_100_km").GetDouble();
        preis *= Jahreswerte.Gleitend(_jahre, _flugMal, jahr) * (Viel(a) && Viel(b) ? 1 : Jahreswerte.InStufen(_selten.Jahre, _selten.Werte, jahr));
        int tage = 1; foreach (var x in _flug.GetProperty("tage_1963").EnumerateArray()) if (luft <= x[0].GetDouble()) { tage = x[1].GetInt32(); break; }
        if (jahr >= 1970) tage = Math.Max(1, tage - _flug.GetProperty("weniger_ab_1970").GetInt32()); if (jahr >= _flug.GetProperty("ein_tag_ab").GetInt32()) tage = 1;
        return new(Reiseart.Flugzeug, Rund(preis), tage, a.Name, b.Name);
    }

    /// <summary>Über Land zum Hafen, mit dem Schiff hinüber und wieder über Land. Genommen wird das Paar von Häfen, das am wenigsten kostet.</summary>
    private Reiseangebot? Schiff(Reisepunkt a, Reisepunkt b, DateOnly tag)
    {
        if (tag.Year > _schiffBis) return null; bool suezZu = Monat(tag) >= _suez.Von && Monat(tag) <= _suez.Bis; Reiseangebot? best = null; double bestM = double.PositiveInfinity;
        var ab = _haefen.Select(h => (h.Wo, h.Seite, Weg: Zubringer(a, h.Wo, tag.Year))).Where(h => h.Weg is not null).ToArray(); if (ab.Length == 0) return null;
        var an = _haefen.Select(h => (h.Wo, h.Seite, Weg: Zubringer(h.Wo, b, tag.Year))).Where(h => h.Weg is not null).ToArray();
        double landweg = Faehren(a, b) is null ? double.PositiveInfinity : Fahrweg(Luftlinie(a, b));
        foreach (var x in ab) foreach (var y in an)
        {
            if (x.Wo == y.Wo) continue; double km = Fahrweg(Luftlinie(x.Wo, y.Wo)); if (km < 1500) continue;
            // Der Umweg um Afrika kostet nur Zeit, der Fahrpreis bleibt. ANNAHME
            // Ist es zu den Häfen schon weiter als auf der Straße ans Ziel, nimmt niemand ein Schiff (WM-NACHFIX, 5E N13)
            if (landweg < Fahrweg(Luftlinie(a, x.Wo)) + Fahrweg(Luftlinie(y.Wo, b))) continue;
            double see = km / _schiffKm * (suezZu && x.Seite.Length > 0 && y.Seite.Length > 0 && x.Seite != y.Seite && (Europa(x.Wo) || Europa(y.Wo)) ? 2 : 1), preis = km / 100 * _schiff + x.Weg!.Value.Preis + y.Weg!.Value.Preis, tage = see + x.Weg.Value.Tage + y.Weg.Value.Tage, m = preis + tage * Hafentag;
            if (m < bestM) (bestM, best) = (m, new(Reiseart.Schiff, Rund(preis), Halbe(tage), a.Name, b.Name, x.Wo.Name, y.Wo.Name));
        }
        return best;
    }
    /// <summary>Beim Aussuchen der Häfen zählt ein Reisetag so viel, etwa ein Tageslohn. ANNAHME</summary>
    private const double Hafentag = 30;
    private (double Preis, double Tage)? Zubringer(Reisepunkt a, Reisepunkt b, int jahr)
    {
        if (Faehren(a, b) is not { } f) return null; double km = Fahrweg(Luftlinie(a, b)); if (km < 1) return (0, 0); if (km > 6000) return null;
        if (Oeffentlich(a, b, km, jahr) is not { Art: not Reiseart.Ueberlandbus } o) return null; return (km / 100 * o.Preis + f * _faehre, km / o.Km + f * _faehreTage);
    }

    // ---- Gepäck und Fracht (P132, P139) ------------------------------------------------------------------------------------------

    /// <summary>So viel darf jeder ohne Aufpreis mitnehmen, in kg. Bei Bahn, Bus und Trampen das, was er tragen kann.</summary>
    /// <param name="kannTragen">Aus der Kraft, mit Kraft 5 sind es 32 kg.</param>
    public double Freigepaeck(Reiseart art, double kannTragen, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1)
    {
        var g = _d.GetProperty("gepaeck"); double Z(string n) => g.GetProperty(n).GetDouble();
        if (art == Reiseart.Auto) { int plaetze = Fahrzeuge[fahrzeug].Plaetze; return (Z(fahrzeug.ToString()) + Math.Max(0, plaetze - leute) * Z("je_leerem_platz")) / Math.Max(1, Math.Min(leute, plaetze)); }
        return art switch { Reiseart.Motorrad => Z("Motorrad"), Reiseart.Flugzeug => Z("Flugzeug"), Reiseart.Schiff => Z("Schiff"), _ => kannTragen };
    }
    /// <summary>Was ein Kilo kostet und wann es da ist (P73, P139). Frachtschiffe fahren auch nach 1975 noch.</summary>
    public Frachtauskunft Fracht(DateOnly tag, bool perSchiff, bool durchSuez)
    {
        var f = _d.GetProperty("fracht"); if (!perSchiff) return new(Jahreswerte.Gleitend(_jahre, Jahreswerte.Zahlen(f.GetProperty("flug_je_kg")), tag.Year), 0, 0);
        int mal = durchSuez && Monat(tag) >= _suez.Von && Monat(tag) <= _suez.Bis ? 2 : 1; var w = f.GetProperty("schiff_wochen"); return new(f.GetProperty("schiff_je_kg").GetDouble(), w[0].GetInt32() * 7 * mal, w[1].GetInt32() * 7 * mal);
    }
    /// <summary>Geht Fracht zwischen diesen beiden durch den Suezkanal? Von Europa nach Asien oder Ostafrika und zurück.</summary>
    public bool DurchSuez(Reisepunkt a, Reisepunkt b) { bool Osten(Reisepunkt p) => Landmasse(p) switch { "Eurasien" => !Europa(p) && p.Laenge > 45, "Afrika" => p.Laenge > 28, "Japan" or "Südkorea" or "Australien" or "Neuguinea" => true, _ => false }; return Europa(a) && Osten(b) || Europa(b) && Osten(a); }
}

/// <summary>Mit dem Kleinflugzeug oder Hubschrauber zum Berg (P73, P80). Der Preis gilt für den ganzen Flug.</summary>
public sealed class Bergflugregeln
{
    private readonly int[] _jahre; private readonly double[] _klein, _hub, _antarktis; public int Plaetze { get; } public int AntarktisTage { get; }
    private readonly double _kg, _jePlatz;
    internal Bergflugregeln(JsonElement d, int[] jahre) { _jahre = jahre; double[] Z(string n) => Jahreswerte.Zahlen(d.GetProperty(n)); (_klein, _hub, _antarktis) = (Z("kleinflugzeug"), Z("hubschrauber"), Z("antarktis")); Plaetze = d.GetProperty("plaetze").GetInt32(); AntarktisTage = d.GetProperty("antarktis_tage").GetInt32(); _kg = d.GetProperty("material_kg").GetDouble(); _jePlatz = d.GetProperty("je_leerem_platz_kg").GetDouble(); }
    public int Preis(bool hubschrauber, int jahr) => (int)Jahreswerte.InStufen(_jahre, hubschrauber ? _hub : _klein, jahr);
    public int Antarktis(int jahr) => (int)Jahreswerte.InStufen(_jahre, _antarktis, jahr);
    /// <summary>So viel Material passt neben diese Leute, ohne Leute 400 kg.</summary>
    public double MaterialKg(int leute) => leute == 0 ? _kg : Math.Max(0, Plaetze - leute) * _jePlatz;
}
