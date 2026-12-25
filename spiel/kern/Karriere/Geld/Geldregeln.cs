using System.Globalization;
using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Kennungen der Berufe wie in daten/karriere.json.</summary>
public static class Berufe
{
    public const string Arbeitslos = "UNEMPLOYED", Student = "STUDENT", Lehre = "APPRENTICE", Profi = "PROFESSIONAL_CLIMBER", Hilfsarbeit = "GENERAL_WORKER", Fabrik = "FACTORY_INDUSTRIAL", Buero = "OFFICE_ADMIN",
        Handwerk = "TRADESPERSON", Lehrer = "TEACHER", Ingenieur = "ENGINEER", Kamera = "CAMERA", Arzt = "DOCTOR", Anwalt = "LAWYER", Bau = "CONSTRUCTION", Ski = "SKI_WORK", Wald = "FORESTRY",
        Bergfuehrer = "MOUNTAIN_GUIDE", Teilzeit5 = "PART_TIME_5", Teilzeit11 = "PART_TIME_11", Teilzeit16 = "PART_TIME_16", Staat = "STATE_CLIMBER", Reich = "WEALTHY";

    public static int Teilzeittage(string b) => b switch { Teilzeit5 => 5, Teilzeit11 => 11, Teilzeit16 => 16, _ => 0 };
    public static bool Saison(string b) => b is Ski or Wald or Bau;
    /// <summary>Niemand wartet morgens auf ihn.</summary>
    public static bool OhneDienst(string b) => b is Arbeitslos or Profi or Staat or Reich;
}

/// <summary>Die Zahlen für das Thema Geld, einmal aus daten/ gelesen, und alles, was sich daraus ohne einen bestimmten Menschen rechnen lässt.</summary>
public sealed partial class Geldregeln
{
    public const double TageImMonat = 365.25 / 12;
    internal static readonly CultureInfo I = CultureInfo.InvariantCulture;

    private readonly Karriereregeln _r;
    private readonly Anlage _anlage;
    internal JsonElement D { get; }

    private readonly Dictionary<string, string> _ortLand = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (double Breite, double Laenge)> _ortLage = new(StringComparer.Ordinal);
    private readonly HashSet<string> _ddr;
    private readonly int _ddrBis;
    private readonly int[] _lohnjahre;
    private readonly Dictionary<string, string[]> _stufen = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (double Lohn, double Leben, int Fest)> _stufe = new(StringComparer.Ordinal);
    private readonly int[] _jahre;
    private readonly Dictionary<string, double[]> _urlaub = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _urlaubAnteil = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int[]> _saison = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (int? SkiAb, bool Wald)> _saisonOrt = new(StringComparer.Ordinal);
    private readonly (int M, int T) _ferienVon, _ferienBis;
    private readonly (int Ab, int Lohn)[] _fuehrerstufen;
    private readonly int[] _fuehrertage;
    private readonly Dictionary<Faehigkeit, int> _fuehrerKann;
    private readonly Dictionary<string, byte> _zug = new(StringComparer.OrdinalIgnoreCase);
    internal readonly HashSet<string> Plus267, Minus267;

    public Geldregeln(Karriereregeln r, Anlage anlage)
    {
        (_r, _anlage) = (r, anlage);
        D = r.Daten["geld"];
        foreach (var e in anlage.Eigenschaften.Alle) _zug.TryAdd(e.NameInDaten, e.Nr);

        var orte = r.Daten["orte"];
        var massive = new Dictionary<int, string>();
        foreach (var g in orte.GetProperty("gebirge").EnumerateArray()) if (g.TryGetProperty("massiv", out var m) && m.ValueKind == JsonValueKind.Number) massive.TryAdd(m.GetInt32(), g.GetProperty("land").GetString()!.Split(';')[0].Trim());
        foreach (var w in orte.GetProperty("wohnorte").EnumerateArray()) { string n = w.GetProperty("name").GetString()!; _ortLand[n] = w.GetProperty("land").GetString()!; _ortLage[n] = Lage(w); }
        foreach (var b in orte.GetProperty("bergregionen").EnumerateArray())
        {
            string n = b.GetProperty("gegend").GetString()!;
            _ortLage[n] = Lage(b);
            if (b.TryGetProperty("massiv", out var m) && m.ValueKind == JsonValueKind.Number && massive.TryGetValue(m.GetInt32(), out string? land)) _ortLand[n] = land;
        }
        static (double, double) Lage(JsonElement e) => (e.GetProperty("lage")[0].GetDouble(), e.GetProperty("lage")[1].GetDouble());
        _ddr = Menge(D.GetProperty("ddr").GetProperty("orte")); _ddrBis = D.GetProperty("ddr").GetProperty("bis").GetInt32();

        var l = r.Daten["lohn_und_leben"];
        _lohnjahre = l.GetProperty("jahre").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        foreach (var p in l.GetProperty("laender").EnumerateObject()) _stufen[p.Name] = p.Value.EnumerateArray().Select(x => x.GetString()!).ToArray();
        foreach (var p in l.GetProperty("stufen").EnumerateObject())
            _stufe[p.Name] = (p.Value.TryGetProperty("lohn", out var x) ? x.GetDouble() : 1, p.Value.GetProperty("leben").GetDouble(), p.Value.TryGetProperty("gehalt_m_im_monat", out var f) ? f.GetInt32() : 0);

        var u = D.GetProperty("urlaub");
        _jahre = u.GetProperty("jahre").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        foreach (var p in u.GetProperty("laender").EnumerateObject()) _urlaub[p.Name] = Reihe(p.Value);
        foreach (var p in u.GetProperty("anteil").EnumerateObject()) _urlaubAnteil[p.Name] = p.Value.GetDouble();
        foreach (var b in u.GetProperty("voll").EnumerateArray()) _urlaubAnteil[b.GetString()!] = 1;
        foreach (var p in D.GetProperty("saison").EnumerateObject()) _saison[p.Name] = p.Value.EnumerateArray().Select(x => x.GetInt32()).ToArray();
        foreach (var p in r.Daten["saisonarbeit"].GetProperty("gebirge").EnumerateObject())
            _saisonOrt["SUB_" + p.Name] = (p.Value.GetProperty("ski_ab") is { ValueKind: JsonValueKind.Number } s ? s.GetInt32() : null, p.Value.GetProperty("wald").GetBoolean());
        _ferienVon = MonatTag(D.GetProperty("sommerferien")[0].GetString()!); _ferienBis = MonatTag(D.GetProperty("sommerferien")[1].GetString()!);
        static (int, int) MonatTag(string s) => (int.Parse(s[..2], I), int.Parse(s[3..], I));

        var g2 = D.GetProperty("bergfuehrer");
        _fuehrerstufen = g2.GetProperty("stufen").EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetInt32())).ToArray();
        _fuehrertage = Enumerable.Range(0, 13).Select(m => m == 0 ? 0 : g2.GetProperty("tage_im_monat").GetProperty(m.ToString(I)).GetInt32()).ToArray();
        _fuehrerKann = g2.GetProperty("koennen").EnumerateObject().ToDictionary(p => (Faehigkeit)Begriffe.FaehigkeitCodes.ToList().IndexOf(p.Name), p => p.Value.GetInt32());

        var bed = r.Daten["bedeutung_des_kletterns"].GetProperty("bedeutung");
        Plus267 = Menge(bed.GetProperty("plus")); Minus267 = Menge(bed.GetProperty("minus"));
        LiesHaushalt(); LiesAusruestung(); LiesGeber();
    }

    partial void LiesHaushalt();
    partial void LiesAusruestung();
    partial void LiesGeber();

    internal static HashSet<string> Menge(JsonElement l) => l.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.OrdinalIgnoreCase);
    internal static double[] Reihe(JsonElement l) => l.EnumerateArray().Select(x => x.GetDouble()).ToArray();
    internal Karriereregeln Welt => _r;

    // ---- Charakter --------------------------------------------------------------------------------------------------------------

    /// <summary>Hat er diese Eigenschaft? Der deutsche Name wie in den Dateien, groß oder klein.</summary>
    public bool Hat(Kletterer k, string zug) => k.Eigenschaften.Contains(_zug.TryGetValue(zug, out byte nr) ? nr : throw new KeyNotFoundException("Diese Eigenschaft gibt es nicht: " + zug));
    public int Zahl(Kletterer k, IEnumerable<string> zuege) { int n = 0; foreach (string z in zuege) if (Hat(k, z)) n++; return n; }

    /// <summary>Wie viel ihm das Klettern vom Charakter her bedeutet, in Punkten (P267). Ab 0 sehr wichtig, ab 2 Lebensinhalt, ab 3 ein echter Aussteiger (P321).</summary>
    public int Kletterpunkte(Kletterer k)
    {
        int n = Zahl(k, Plus267) - Zahl(k, Minus267) + (k.Talent == Talentstufe.Aussergewoehnlich ? 2 : k.Talent == Talentstufe.Elite ? 1 : 0);
        return k.Talent >= Talentstufe.Elite ? Math.Max(0, n) : n;
    }

    // ---- Orte und Länder --------------------------------------------------------------------------------------------------------

    /// <summary>Das Land, in dem dieser Ort liegt, auf Deutsch. Es entscheidet über Lohn, Leben und Urlaub (P82), nicht die Herkunft.</summary>
    public string Land(string herkunft, string ort, int jahr)
    {
        if (jahr <= _ddrBis && _ddr.Contains(ort)) return "DDR";
        if (_anlage.Namen.GibtOrt(herkunft, ort) || !_ortLand.TryGetValue(ort, out string? l)) return _r.LandDeutsch(herkunft);
        return l;
    }
    public string Land(Kletterer k, int jahr) => Land(k.Land, k.Heimat, jahr);

    public (double Breite, double Laenge)? Lage(string ort) => _ortLage.TryGetValue(ort, out var l) ? l : null;
    public bool ImSueden(string ort) => Lage(ort) is { Breite: < 0 };

    /// <summary>Luftlinie in km.</summary>
    public static double Km((double Breite, double Laenge) a, (double Breite, double Laenge) b)
    {
        const double g = Math.PI / 180;
        double h = Math.Pow(Math.Sin((b.Breite - a.Breite) * g / 2), 2) + Math.Cos(a.Breite * g) * Math.Cos(b.Breite * g) * Math.Pow(Math.Sin((b.Laenge - a.Laenge) * g / 2), 2);
        return 12742 * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }

    private (double Lohn, double Leben, int Fest) Stufe(string land, int jahr)
    {
        if (!_stufen.TryGetValue(land, out var s)) s = _stufen["Deutschland"];
        int i = Math.Max(0, Array.FindLastIndex(_lohnjahre, j => j <= jahr));
        return _stufe[s[Math.Min(i, s.Length - 1)]];
    }
    /// <summary>Zahlt hier der Staat jedem Kletterer dasselbe Gehalt (P160)?</summary>
    public bool Staatsland(string land, int jahr) => Stufe(land, jahr).Fest > 0;
    public double Lohnstufe(string land, int jahr) => Stufe(land, jahr).Lohn;
    public double Lebenskosten(string land, int jahr) => Stufe(land, jahr).Leben;
    /// <summary>Das nächste Jahr, in dem sich hier die Stufe ändert, oder nichts.</summary>
    public int? NaechsteAenderung(string land, int jahr) { foreach (int j in _lohnjahre) if (j > jahr && Stufe(land, j) != Stufe(land, jahr)) return j; return null; }

    // ---- Lohn -------------------------------------------------------------------------------------------------------------------

    /// <summary>Was ein Bergführer mit diesem Lebenswerk am Tag bekommt, bevor das Land zählt (P89).</summary>
    public int Fuehrerlohn(double lebenswerk) { int l = 0; foreach (var (ab, m) in _fuehrerstufen) if (lebenswerk >= ab) l = m; return l; }
    /// <summary>So viele Tage gibt es in diesem Monat höchstens zu führen.</summary>
    public int Fuehrertage(int monat, bool sueden) => _fuehrertage[Dreh(monat, sueden)];
    public int FuehrertageImJahr => _fuehrertage.Sum();
    public IReadOnlyDictionary<Faehigkeit, int> FuehrerKann => _fuehrerKann;
    private static int Dreh(int monat, bool sueden) => sueden ? (monat + 5) % 12 + 1 : monat;

    /// <summary>In welchen Monaten es diese Saisonarbeit gibt, im Süden um ein halbes Jahr verschoben (P79).</summary>
    public bool InSaison(string beruf, int monat, bool sueden) => !_saison.TryGetValue(beruf, out var m) || m.Contains(Dreh(monat, sueden));
    public int Saisonmonate(string beruf) => _saison.TryGetValue(beruf, out var m) ? m.Length : 12;

    /// <summary>Der volle Lohn in einem Monat, in dem gearbeitet wird, ohne Führen.</summary>
    public double Monatslohn(string beruf, string land, int jahr)
    {
        var s = Stufe(land, jahr);
        if (beruf == Berufe.Staat) return s.Fest;
        if (beruf == Berufe.Reich) return D.GetProperty("reich_im_monat").GetDouble();        // P160: rund 3.000 M, überall gleich
        return _r.Beruf(beruf).Lohn * s.Lohn;
    }

    /// <summary>Der Lohn im Monat, gleichmäßig aufs Jahr verteilt.</summary>
    public double Durchschnittslohn(string beruf, string land, int jahr, double lebenswerk) =>
        beruf == Berufe.Bergfuehrer ? Fuehrerlohn(lebenswerk) * Stufe(land, jahr).Lohn * FuehrertageImJahr / 12 : Monatslohn(beruf, land, jahr) * Saisonmonate(beruf) / 12;

    /// <summary>Was ein versäumter Arbeitstag kostet (P79).</summary>
    public double Tageslohn(string beruf, string land, int jahr, double lebenswerk)
    {
        if (beruf == Berufe.Bergfuehrer) return Fuehrerlohn(lebenswerk) * Stufe(land, jahr).Lohn;
        var t = D.GetProperty("arbeitstage_im_monat");
        // ANNAHME: Wer sechs Tage arbeitet oder in Teilzeit, dessen Monatslohn wird durch seine eigenen Arbeitstage geteilt, sonst kostete ein ganzer Monat mehr als ein Monatslohn
        double tage = Berufe.Teilzeittage(beruf) is > 0 and var n ? n : beruf is Berufe.Ski or Berufe.Wald ? t.GetProperty("sechs_tage").GetDouble() : t.GetProperty("fuenf_tage").GetDouble();
        return Monatslohn(beruf, land, jahr) / tage;
    }

    // ---- Urlaub und Ferien -------------------------------------------------------------------------------------------------------

    /// <summary>Bezahlte Urlaubstage im ganzen Jahr bei voller Stelle, zwischen den Jahren der Tabelle gleichmäßig und gerundet (P79).</summary>
    public int Urlaubstage(string land, int jahr) => (int)Math.Round(Gleitend(_jahre, _urlaub.TryGetValue(land, out var w) ? w : _urlaub["Deutschland"], jahr), MidpointRounding.AwayFromZero);
    public double Urlaubsanteil(string beruf) => _urlaubAnteil.GetValueOrDefault(beruf);

    internal static double Gleitend(int[] jahre, double[] werte, int jahr)
    {
        if (jahr <= jahre[0]) return werte[0];
        for (int i = 1; i < jahre.Length; i++) if (jahr <= jahre[i]) return werte[i - 1] + (werte[i] - werte[i - 1]) * (jahr - jahre[i - 1]) / (jahre[i] - jahre[i - 1]);
        return werte[^1];
    }
    /// <summary>Ein Preis aus der Tabelle Werte nach Jahr, der in Stufen springt (P80).</summary>
    public double InStufen(string preis, int jahr) => InStufen(_jahre, Reihe(D.GetProperty("fahrt").GetProperty(preis)), jahr);
    internal static double InStufen(int[] jahre, double[] werte, int jahr) => werte[Math.Max(0, Array.FindLastIndex(jahre, j => j <= jahr))];

    /// <summary>ANNAHME: Die Sommerferien gehen vom 11. Juli bis 31. August, im Süden ein halbes Jahr später (P79: rund sechs Wochen, P218: ab September wieder im Dienst).</summary>
    public (DateOnly Von, DateOnly Bis) Ferien(int jahr, bool sueden)
    {
        if (!sueden) return (new DateOnly(jahr, _ferienVon.M, _ferienVon.T), new DateOnly(jahr, _ferienBis.M, _ferienBis.T));
        return (new DateOnly(jahr, _ferienVon.M - 6, _ferienVon.T), new DateOnly(jahr, _ferienBis.M - 5, 1).AddDays(-1));
    }
    public bool SindFerien(DateOnly tag, bool sueden) { var (von, bis) = Ferien(tag.Year, sueden); return tag >= von && tag <= bis; }
    /// <summary>Der erste Schultag nach den nächsten Sommerferien, die nach diesem Tag enden.</summary>
    public DateOnly NachDenFerien(DateOnly tag, bool sueden) { var bis = Ferien(tag.Year, sueden).Bis; return (bis >= tag ? bis : Ferien(tag.Year + 1, sueden).Bis).AddDays(1); }

    // ---- Wo es welche Arbeit gibt -------------------------------------------------------------------------------------------------

    private readonly Dictionary<string, List<string>> _nah = new(StringComparer.Ordinal);
    /// <summary>Gibt es dort Ski- oder Waldarbeit (P158)? ANNAHME: In einer Stadt gibt es sie, wenn eine Bergregion mit solcher Arbeit höchstens 60 km weg ist.</summary>
    public bool GibtArbeit(string ort, string beruf, int jahr)
    {
        if (beruf is not (Berufe.Ski or Berufe.Wald)) return true;
        if (!_nah.TryGetValue(ort, out var regionen))
        {
            regionen = _saisonOrt.ContainsKey(ort) ? new() { ort } : Lage(ort) is { } hier ? _saisonOrt.Keys.Where(o => Lage(o) is { } dort && Km(hier, dort) <= 60).Order(StringComparer.Ordinal).ToList() : new();
            _nah[ort] = regionen;
        }
        foreach (string o in regionen) { var (ski, wald) = _saisonOrt[o]; if (beruf == Berufe.Wald ? wald : ski <= jahr) return true; }
        return false;
    }

    // ---- Wer welchen Beruf hat (P159, P267) -----------------------------------------------------------------------------------------

    /// <summary>Die Gewichte der Berufsgruppen für einen gewürfelten Kletterer: seine Gruppe nach P267, das Jahr, sein Land und ob er zum Studieren neigt.</summary>
    public (string[] Gruppe, double[] Gewicht) Berufswuerfel(Kletterer k, int jahr)
    {
        var b = _r.Daten["bedeutung_des_kletterns"].GetProperty("bedeutung").GetProperty("berufe");
        int punkte = Kletterpunkte(k);
        string stufe = punkte >= 2 ? "lebensinhalt" : punkte >= 0 ? "sehr_wichtig" : "hobby";
        var alt = b.GetProperty("je_100").GetProperty("1963").GetProperty(stufe);
        var neu = b.GetProperty("je_100").GetProperty("2020").GetProperty(stufe);
        double t = Math.Clamp((jahr - 1963) / 57.0, 0, 1);
        var gruppen = alt.EnumerateObject().Select(p => p.Name).ToArray();
        var w = gruppen.Select(g => alt.GetProperty(g).GetDouble() * (1 - t) + neu.GetProperty(g).GetDouble() * t).ToArray();
        var studiert = Menge(b.GetProperty("studiert"));
        foreach (var p in b.GetProperty("studiert_mal").EnumerateObject()) if (Hat(k, p.Name)) for (int i = 0; i < w.Length; i++) if (studiert.Contains(gruppen[i])) w[i] *= p.Value.GetDouble();
        string land = Land(k, jahr);
        var j = D.GetProperty("beruf_je_land");
        if (j.GetProperty("arm").EnumerateArray().Any(x => x.GetString() == land))
            foreach (var p in j.GetProperty("arm_mal").EnumerateObject()) w[Array.IndexOf(gruppen, p.Name)] *= p.Value.GetDouble();
        if (land == "Nepal" && jahr >= j.GetProperty("nepal").GetProperty("ab").GetInt32())
        {
            int f = Array.IndexOf(gruppen, "Bergführer");
            w[f] = 0;
            w[f] = w.Sum();     // jeder Zweite (P159)
        }
        return (gruppen, w);
    }

    /// <summary>Womit das Ersparte malgenommen wird, bis zu diesem Alter (P158).</summary>
    public double SparfaktorAlter(int alter) { foreach (var x in D.GetProperty("erspartes_nach_alter").EnumerateArray()) if (alter <= x[0].GetInt32()) return x[1].GetDouble(); return 1; }
    public (int Von, int Bis) Erspartes(string beruf) { var e = D.GetProperty("erspartes").GetProperty(beruf); return (e[0].GetInt32(), e[1].GetInt32()); }
    /// <summary>So viele Jahre dauert das Studium oder die Ausbildung zu diesem Beruf, 0 wenn man keins braucht (P228, P300).</summary>
    public int Studienjahre(string beruf) => D.GetProperty("ausbildung").GetProperty("studium").TryGetProperty(beruf, out var j) ? j.GetInt32() : 0;
    public int Lehrjahre => D.GetProperty("ausbildung").GetProperty("APPRENTICE").GetProperty("jahre").GetInt32();
    public static bool BrauchtLehre(string beruf) => beruf is Berufe.Buero or Berufe.Handwerk;
    /// <summary>So alt ist ein gewürfelter Kletterer mindestens, wenn er diesen Beruf schon hat, sonst studiert oder lernt er noch (P159).</summary>
    public int FertigMit(string beruf) => D.GetProperty("ausbildung").GetProperty("student_bis_alter").TryGetProperty(beruf, out var a) ? a.GetInt32() : BrauchtLehre(beruf) ? 18 : 0;
}
