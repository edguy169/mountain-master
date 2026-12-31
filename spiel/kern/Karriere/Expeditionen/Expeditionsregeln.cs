using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Expeditionen;

/// <summary>Die festen Werte des Themas aus daten/expeditionen.json, organisieren.json, mitkommen.json und einlagern.json. Einmal gelesen und für alle Welten gleich.</summary>
internal sealed partial class Expeditionsregeln
{
    private static readonly ConditionalWeakTable<Datenbestand, Expeditionsregeln> Da = new();
    public static Expeditionsregeln Von(Karriereregeln r) => Da.GetValue(r.Daten, _ => new Expeditionsregeln(r));

    private readonly int[] _spalten; private readonly SortedDictionary<int, int[]> _ab8000, _darunter;
    private readonly Dictionary<Expeditionsart, (int Von, int Bis, int HtVon, int HtBis)> _grenzen = new();
    public double LaengerHoechstens { get; } public double ReserveSonst { get; } public double ReserveMutig { get; } public double ReserveVorsichtig { get; }
    public int UnterstuetztLeute { get; } public int Posten { get; } public int BelagerungBis { get; } public double FreundAb { get; }
    private readonly int _flaschenLeute, _flaschenZahl; public int GipfelplaetzeBelagerung { get; } public int HochtraegerAusruestung { get; } public double HochWie { get; }
    public double KgKlein { get; } public double KgBelagerung { get; } public int ErinnerungTage { get; } public int LeuteMonate { get; } public int SchiffTage { get; } public int GenehmigungVorLeuten { get; }
    private readonly int[] _flaschenJahre; private readonly double[] _flaschenM;
    // P245
    public double ZimmerM { get; } public double ZimmerKg { get; } public double SchiffM { get; } public int LagernJahre => 3;
    // P149, P234
    public int ProMindestens { get; } public int ProHoechstens { get; } public int GastHoechstens { get; } public int GaesteHoechstens { get; } public double GrundAbSympathie { get; } public double VersprechenVertrauen { get; } public double VersprechenHalb { get; }
    private readonly Karriereregeln _r;

    private Expeditionsregeln(Karriereregeln r)
    {
        _r = r; var d = r.Daten; var x = d["expeditionen"]; var b = x.GetProperty("bedarf"); _spalten = Ganze(b.GetProperty("hochtraeger")); _ab8000 = Zeilen(b.GetProperty("ab_8000")); _darunter = Zeilen(b.GetProperty("darunter"));
        var t = d["organisieren"].GetProperty("team"); LaengerHoechstens = Z(t, "laenger_hoechstens"); var g = t.GetProperty("grenzen");
        foreach (var (art, name) in new[] { (Expeditionsart.Allein, "allein"), (Expeditionsart.Alpinstil, "alpinstil"), (Expeditionsart.Selbststaendig, "selbstständig"), (Expeditionsart.Unterstuetzt, "unterstützt"), (Expeditionsart.Belagerung, "belagerung") }) { var a = Ganze(g.GetProperty(name)); _grenzen[art] = (a[0], a[1], a[2], a[3]); }
        _grenzen[Expeditionsart.AlleinOhneSeil] = _grenzen[Expeditionsart.Allein]; var re = t.GetProperty("reserve_anteil"); (ReserveMutig, ReserveSonst, ReserveVorsichtig) = (Z(re, "waghalsig"), Z(re, "sonst"), Z(re, "vorsichtig"));
        Posten = t.GetProperty("posten_im_basislager").GetProperty("posten").EnumerateObject().Count(); BelagerungBis = I(t.GetProperty("belagerung_fuellt_auf_bis"), "kletterer"); FreundAb = 68; UnterstuetztLeute = I(x, "unterstuetzt_leute");
        (_flaschenLeute, _flaschenZahl) = (I(x.GetProperty("flaschen"), "gipfelleute"), I(x.GetProperty("flaschen"), "zahl")); GipfelplaetzeBelagerung = I(x.GetProperty("gipfelplaetze"), "belagerung"); HochtraegerAusruestung = I(x.GetProperty("hochtraeger_ausruestung"), "m"); HochWie = Z(x.GetProperty("hoch_wie"), "m");
        var f = x.GetProperty("flasche_m"); _flaschenJahre = Ganze(f.GetProperty("jahre")); _flaschenM = f.GetProperty("m").EnumerateArray().Select(e => e.GetDouble()).ToArray(); var kg = x.GetProperty("material_kg"); (KgKlein, KgBelagerung) = (Z(kg, "klein_je_kopf"), Z(kg, "belagerung_je_kopf"));
        var l = x.GetProperty("liste"); (ErinnerungTage, LeuteMonate, SchiffTage, GenehmigungVorLeuten) = (I(l, "erinnerung_tage"), I(l, "leute_fragen_monate"), I(l, "schiff_tage"), I(l, "genehmigung_vor_leuten_monate"));
        var e = d["einlagern"]; (ZimmerM, ZimmerKg, SchiffM) = (Z(e, "zimmer_m_im_monat_deutschland"), Z(e, "zimmer_fasst_kg"), Z(e, "schiff_m_je_kg_und_weg"));
        var m = d["mitkommen"]; var ga = m.GetProperty("arten").GetProperty("gast"); (GastHoechstens, GaesteHoechstens) = (I(ga, "x_hoechstens_m"), I(ga, "hoechstens_gaeste")); GrundAbSympathie = Z(m, "grund_erzaehlen_ab_sympathie"); var v = m.GetProperty("versprechen_brechen"); (VersprechenVertrauen, VersprechenHalb) = (Z(v, "vertrauen_ab"), Z(v, "mit_grund_aber_uneinsichtig_mal"));
        var pro = Ganze(d["geld"].GetProperty("fahrt").GetProperty("pro")); (ProMindestens, ProHoechstens) = (pro[0], pro[1]); _jeSaison = d["hochtraeger"].GetProperty("je_saison");
        LiesGenehmigungen(d); LiesVereine(d); LiesHochtraeger(d);
    }
    partial void LiesGenehmigungen(Datenbestand d); partial void LiesVereine(Datenbestand d); partial void LiesHochtraeger(Datenbestand d);

    private static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble(); private static int I(JsonElement e, string n) => e.GetProperty(n).GetInt32();
    private static int[] Ganze(JsonElement e) => e.EnumerateArray().Select(x => x.GetInt32()).ToArray();
    private static SortedDictionary<int, int[]> Zeilen(JsonElement e) => new(e.EnumerateObject().ToDictionary(p => int.Parse(p.Name, CultureInfo.InvariantCulture), p => Ganze(p.Value)));

    public double Flasche(int jahr) => _flaschenM[Math.Max(0, Array.FindLastIndex(_flaschenJahre, j => j <= jahr))];
    public int Flaschen(int gipfelleute) => (gipfelleute + _flaschenLeute - 1) / _flaschenLeute * _flaschenZahl;
    public (int Von, int Bis, int HtVon, int HtBis) Grenzen(Expeditionsart art) => _grenzen[art];

    // ---- Wie viele Leute man braucht (P243, Vorlage teamgroesse_probe) -------------------------------------------------------------------------------

    /// <summary>Das kleinste Team in dieser Art, das höchstens ein Zehntel länger braucht als das beste.</summary>
    public (int Kletterer, int Hochtraeger, int Tage) Bedarf(double hoehe, Expeditionsart art)
    {
        var (a, b, c, d) = _grenzen[art]; var m = new List<(int Tage, int Koepfe, int K, int H)>(); foreach (var (k, zeile) in Tafel(hoehe)) if (k >= a && k <= b) for (int i = 0; i < zeile.Length; i++) if (_spalten[i] >= c && _spalten[i] <= d) m.Add((zeile[i], k + _spalten[i], k, _spalten[i])); if (m.Count == 0) return (a, 0, 0);
        double g = m.Min().Tage * LaengerHoechstens; var x = m.Where(y => y.Tage <= g).OrderBy(y => y.Koepfe).ThenBy(y => y.Tage).First(); return (x.K, x.H, x.Tage);
    }
    private SortedDictionary<int, int[]> Tafel(double hoehe) => hoehe >= 8000 ? _ab8000 : _darunter;
    /// <summary>Unterstützt stehen erst die Leute fest, dann kommen so viele Hochträger dazu, wie noch fehlen.</summary>
    public int HochtraegerFuer(double hoehe, int kletterer, int hoechstens)
    {
        var t = Tafel(hoehe); var zeile = t[t.Keys.OrderBy(k => Math.Abs(k - kletterer)).ThenBy(k => k).First()]; int n = Enumerable.Range(0, zeile.Length).Count(i => _spalten[i] <= hoechstens); double g = zeile.Take(n).Min() * LaengerHoechstens; return _spalten[Array.FindIndex(zeile, 0, n, x => x <= g)];
    }
    /// <summary>Bei einer Belagerung kommt noch einmal die Hälfte dazu, bei Vorsichtigen drei Viertel, bei Waghalsigen ein Viertel.</summary>
    public int Reserve(int kletterer, bool mutig, bool vorsichtig) => (int)(kletterer * (mutig ? ReserveMutig : vorsichtig ? ReserveVorsichtig : ReserveSonst));

    private readonly JsonElement _jeSaison; private readonly Dictionary<(string, int), Hochtraegerstand> _stand = new();
    /// <summary>Wie viele Gute es in dieser Region in einer Saison gibt (P164). Nichts, wo es keine Hochträger gibt.</summary>
    public Hochtraegerstand? HochtraegerDa(string ziel, string land, int jahr)
    {
        if (Weltjahr.Hochtraegerregion(ziel, land) is not { } region) return null; lock (_stand)
        {
            if (_stand.TryGetValue((region, jahr), out var da)) return da; int Zahl(string stufe) { var p = _jeSaison.GetProperty(region).EnumerateObject().Select(x => (Jahr: int.Parse(x.Name, CultureInfo.InvariantCulture), Wert: x.Value.GetProperty(stufe).GetDouble())).OrderBy(x => x.Jahr).ToArray(); return (int)Math.Floor(Jahreswerte.Gleitend(p.Select(x => x.Jahr).ToArray(), p.Select(x => x.Wert).ToArray(), jahr) + 1e-9); }
            return _stand[(region, jahr)] = new Hochtraegerstand(region, Zahl("sehr_gut"), Zahl("spitze"));
        }
    }

    // ---- Vereine und Staaten (P83, P161, P250, P275 bis P279) ---------------------------------------------------------------------------------------------

    public int BilanzTouren { get; private set; } public int BilanzGeschafft { get; private set; } public int BilanzTeil { get; private set; } public int BilanzNichts { get; private set; } public int BilanzTot { get; private set; } public int BilanzSchlecht { get; private set; } public int BilanzAbgesagt { get; private set; }
    /// <summary>Ab dieser Bilanz bleibt er, bis zu jener muss er gehen.</summary>
    public int BilanzBleibt { get; private set; } public int BilanzRaus { get; private set; } public int VereinVersuche { get; private set; }
    public int StelleFuehrung { get; private set; } public int StelleAlter { get; private set; } public int StelleFragen { get; private set; } public int TypBraucht { get; private set; } public string[] TypPlus2 { get; private set; } = null!; public string[] TypPlus { get; private set; } = null!; public string[] TypMinus { get; private set; } = null!; public string[] TypNie { get; private set; } = null!;
    public IReadOnlyList<(string Name, bool Gross, Foerderziel Ziele, string Land)> Vorgefertigt { get; private set; } = null!; public IReadOnlyList<string> Laender { get; private set; } = null!;
    public double RekordUnbestiegen { get; private set; } public double RekordNeueLinie { get; private set; } public double RekordZweite { get; private set; } public double RekordOft { get; private set; } public int BezahlbarJahre { get; private set; } public int BesteZiele { get; private set; }
    public JsonElement Staat { get; private set; } public JsonElement Annahmen { get; private set; } public JsonElement Start { get; private set; } public JsonElement Firmen { get; private set; } public JsonElement Beben { get; private set; } public Foerderziel Schwerpunkt(string s) => s switch { "Höhe" => Foerderziel.Hoehe, "Neues" => Foerderziel.Neues, "Alpen" => Foerderziel.Alpen, "Große Wände" => Foerderziel.GrosseWaende, "Sauberer Stil" => Foerderziel.SaubererStil, "Talente" => Foerderziel.Talente, _ => throw new InvalidDataException("Schwerpunkt " + s) };
    partial void LiesVereine(Datenbestand d)
    {
        var v = d["vereine_und_leiter"]; var b = v.GetProperty("bilanz"); var p = b.GetProperty("punkte"); BilanzTouren = I(b, "letzte_touren"); (BilanzGeschafft, BilanzTeil, BilanzNichts, BilanzTot, BilanzSchlecht, BilanzAbgesagt) = (I(p, "vorgabe_geschafft"), I(p, "anderer_gipfel_oder_nur_ein_teil"), I(p, "ohne_gipfel"), I(p, "toter_ohne_schuld"), I(p, "toter_schlecht_gefuehrt"), I(p, "ohne_guten_grund_abgesagt"));
        var t = v.GetProperty("verein_tauscht_aus"); (BilanzBleibt, BilanzRaus) = (I(t, "bleibt_ab"), I(v.GetProperty("staat"), "muss_gehen_ab")); var k = v.GetProperty("kletterer_wird_organisator"); var ge = k.GetProperty("gefragt_wird"); (StelleFuehrung, StelleAlter, StelleFragen, TypBraucht) = (I(ge, "fuehrung_ab"), I(ge, "alter_hoechstens"), I(k, "hoechstens_gefragt"), I(k, "braucht")); string[] W(string n) => k.GetProperty(n).EnumerateArray().Select(x => x.GetString()!).ToArray(); (TypPlus2, TypPlus, TypMinus, TypNie) = (W("plus_2"), W("plus"), W("minus"), W("nie"));
        VereinVersuche = 3; Laender = d["karriere"].GetProperty("laender").EnumerateObject().Select(x => x.Name).ToArray(); Vorgefertigt = d["organisatoren_und_gaeste"].GetProperty("organisatoren").GetProperty("vorgefertigt").EnumerateArray().Select(o => (Name: o.GetProperty("name").GetString()!, Stelle: o.GetProperty("stelle").GetString()!, Land: o.GetProperty("land").GetString()!)).Where(o => o.Stelle.StartsWith("groß", StringComparison.Ordinal) || o.Stelle.StartsWith("klein", StringComparison.Ordinal)).Select(o => (o.Name, o.Stelle[0] == 'g', o.Stelle[(o.Stelle.IndexOf(',') + 2)..].Split(" und ").Aggregate(Foerderziel.Keins, (a, s) => a | Schwerpunkt(s)), o.Land)).ToArray();
        var z = d["geld_auftreiben"].GetProperty("verein_vorgabe"); var r = z.GetProperty("rekord"); (RekordUnbestiegen, RekordNeueLinie, RekordZweite, RekordOft) = (Z(r, "unbestiegen"), Z(r, "neue Linie"), Z(r, "erste Wiederholung"), Z(r, "schon oft gemacht")); (BezahlbarJahre, BesteZiele) = (I(z, "bezahlbar_in_jahren"), I(z, "gewaehlt_unter_den_besten")); var x = d["expeditionen"]; Beben = x.GetProperty("beben"); (Staat, Annahmen, Start, Firmen) = (x.GetProperty("staat_plant"), x.GetProperty("vereine_annahmen"), d["expeditionen_zum_start"].GetProperty("expeditionen"), d["firmen_am_berg"]);
    }

    public double Miete(double kg, double land) => kg / ZimmerKg * ZimmerM * land;
}
