using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Karriere.Zeit;

namespace MountainMaster.Kern.Karriere.Planung;

/// <summary>Was jemand schon einmal gemacht hat (P216). Jedes davon zählt beim ersten Mal als ein Schritt.</summary>
[Flags]
public enum Erstmal : ushort { Nichts = 0, Himalaya = 1, Patagonien = 2, Kontinent = 4, Bigwall = 8, Winter = 16, Allein = 32, OhneFlasche = 64, OhneSeil = 128, Tempo = 256 }

/// <summary>Auf welche Art ein Ziel geschafft sein muss.</summary>
[Flags]
public enum Zielart : uint
{
    Egal = 0, Neu = 1, Erste = 2, Winter = 4, ErsteImWinter = 8, Allein = 16, OhneFlasche = 32, Klein = 64, OhneSeil = 128, Frei = 256, Tempo = 512, Leiter = 1024, AlleOben = 2048, Heil = 4096, AlleinOderWinter = 8192,
    ErsteFrau = 1 << 14, Frauenteam = 1 << 15, ErsterAusDemLand = 1 << 16, MitFreund = 1 << 17, MitKind = 1 << 18, MitPartner = 1 << 19, MitGrossem = 1 << 20, MitFrau = 1 << 21, AnderesLand = 1 << 22,
}

/// <summary>Ein Berg, so wie man ihn beim Planen kennt.</summary>
/// <param name="Wert">Bergwert von 5 bis 100 (P127).</param>
public sealed record Bergblick(Berginfo Info, int Nr, int Wert, bool Alpen, bool Himalaya, bool Patagonien, bool Westkueste, string Kontinent, bool Expedition, bool Abenteuer)
{
    public string Id => Info.Id;
    public double Hoehe => Info.Hoehe;
}

/// <summary>Wohin ein Ziel führt und wann es geschafft ist, aus daten/planung.json.</summary>
public sealed record Zielsuche(string[] Berge, bool Alle, string Gegend, string Land, string Gebirge, bool Acht, double HoeheAb, int WertAb, int WertBis, string[] Wand, int StufeAb, int StufeBis, int FelsAb, double HmAb, Zielart Wie, int Zahl, string Zaehlt, int Fenster, bool Einer,
    bool Bekannt, bool AndererWeg, bool Hoechster, bool Dabei, string[] Abenteuer, int[] Kleiner, string Nur, string Sonst, string Besonders)
{
    /// <summary>Lässt es sich an einem Berg schaffen, oder kommt es aus etwas anderem, etwa dem Beruf?</summary>
    public bool AmBerg => Sonst.Length == 0;
}

/// <summary>Ein Ziel aus daten/ziele.json (P216).</summary>
/// <param name="Traum">0 nur als kleineres Ziel, 1 auch als Lebenstraum, 2 nur für Organisatoren.</param>
/// <param name="FesteSchritte">Bei Zielen ohne Berg, sonst 0.</param>
public sealed record Zielangabe(int Nr, string Gruppe, int Traum, UInt128 Mag, UInt128 Charakter, int MagZahl, string Gegend, int Stufe, int Hoehe, Erstmal ErsteMale, bool Niemand, bool Unmoeglich, int FesteSchritte, Zielsuche Suche, string Koennen = "");

/// <summary>Alles, was beim Planen feststeht. Einmal aus den Dateien gelesen und für alle Welten gleich.</summary>
public sealed partial class Planungsregeln
{
    private static readonly ConditionalWeakTable<Datenbestand, Planungsregeln> Da = new();
    public static Planungsregeln Von(Karriereregeln r, Eigenschaften e) => Da.GetValue(r.Daten, _ => new Planungsregeln(r, e));

    public JsonElement D { get; }
    public IReadOnlyList<Zielangabe> Ziele { get; }
    private readonly Dictionary<int, Zielangabe> _ziel; private readonly Dictionary<string, Bergblick> _berg = new(StringComparer.Ordinal); private readonly Bergblick[] _nachNr; private readonly Dictionary<string, UInt128> _wort = new(StringComparer.Ordinal);
    /// <summary>Alle Ziele der Welt.</summary>
    public IReadOnlyList<Bergblick> Berge => _nachNr;
    public Zielangabe Ziel(int nr) => _ziel[nr];
    public bool GibtZiel(int nr) => _ziel.ContainsKey(nr);
    public Bergblick Berg(string id) => _berg[id];
    public Bergblick? Finde(string id) => _berg.GetValueOrDefault(id);
    public Bergblick Berg(int nr) => _nachNr[nr];

    // Schritte und Größe
    private readonly int _jeStufe, _je1000, _jeErstes, _niemand, _unmoeglich; public int TraumVon { get; } public int TraumBis { get; } public int TraumBisEhrgeizig { get; } public int TraumBisOhneEhrgeiz { get; } public int TraumWertAb { get; } public double TraumHoeheAb { get; }
    public double FaktorMag { get; } public double FaktorCharakter { get; } public int Beste { get; } public double FremdeGegend { get; } public int WenigerWennSchneller { get; } public double VerfassungSchneller { get; } public double VerfassungAufgeben { get; } private readonly int _scheitertNormal, _scheitertSchnell;

    private Planungsregeln(Karriereregeln r, Eigenschaften e)
    {
        var d = r.Daten; D = d["planung"]; var z = d["ziele"]; var k = d["kuerzel"];
        foreach (var p in k.GetProperty("eigenschaften").EnumerateObject()) if (e.Finde(p.Value.GetProperty("kuerzel").GetString()!) is { } x) _wort[p.Name.ToLowerInvariant()] = Bit(x.Nr);
        foreach (var p in k.GetProperty("mag").EnumerateObject()) if (e.Finde(p.Value.GetString()!) is { } x) _wort["mag " + p.Name.ToLowerInvariant()] = Bit(x.Nr);
        foreach (var p in k.GetProperty("macht_nie").EnumerateObject()) if (e.Finde(p.Value.GetString()!) is { } x) _wort["nie " + p.Name.ToLowerInvariant()] = Bit(x.Nr);
        var wert = d["bergwerte"].GetProperty("ziele").EnumerateArray().GroupBy(x => x.GetProperty("ziel").GetString()!).ToDictionary(g => g.Key, g => (int)g.First().GetProperty("bergwert").GetDouble(), StringComparer.Ordinal);
        _nachNr = r.Berge.Alle.Select((b, i) => Blick(b, i, wert.GetValueOrDefault(b.Id, 5), r.IstExpedition(b.Id))).ToArray(); foreach (var b in _nachNr) _berg[b.Id] = b;

        var s = z.GetProperty("schritte"); (_jeStufe, _je1000, _jeErstes, _niemand, _unmoeglich) = (I(s, "je_stufe"), I(s, "je_1000_m"), I(s, "je_erstes_mal"), I(s, "noch_niemand"), I(s, "gilt_als_unmoeglich"));
        var t = z.GetProperty("traum"); (TraumVon, TraumBis, TraumBisEhrgeizig, TraumBisOhneEhrgeiz, TraumWertAb, TraumHoeheAb) = (I(t, "von"), I(t, "bis"), I(t, "bis_ehrgeizig"), I(t, "bis_ohne_ehrgeiz"), I(t, "bergwert_mindestens"), Z(t, "oder_hoehe_ab"));
        (FaktorMag, FaktorCharakter) = (Z(z.GetProperty("faktor"), "mag"), Z(z.GetProperty("faktor"), "charakter")); (Beste, FremdeGegend) = (I(z.GetProperty("wahl"), "beste"), Z(z.GetProperty("wahl"), "fremde_gegend"));
        var a = z.GetProperty("ein_anderer_war_schneller"); (WenigerWennSchneller, VerfassungSchneller) = (I(a, "schritte_weniger"), Z(a, "verfassung")); var g = z.GetProperty("aufgeben"); VerfassungAufgeben = Z(g, "verfassung");
        var f = g.GetProperty("fragt_sich_nach_so_vielen_gescheiterten_reisen"); (_scheitertNormal, _scheitertSchnell) = (I(f, "normal"), I(f, "ungeduldig oder leicht entmutigt"));
        var wo = D.GetProperty("ziele"); Ziele = z.GetProperty("ziele").EnumerateArray().Select(x => LiesZiel(x, wo.GetProperty(x.GetProperty("nr").GetInt32().ToString(CultureInfo.InvariantCulture)))).ToArray(); _ziel = Ziele.ToDictionary(x => x.Nr);
        foreach (var x in Ziele) foreach (string b in x.Suche.Berge) if (!_berg.ContainsKey(b)) throw new InvalidDataException("planung.json: diesen Berg gibt es nicht: " + b);
        LiesSaison(d); LiesRoute(d); LiesMitkommen(d); LiesArt();
    }

    internal static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
    internal static int I(JsonElement e, string n) => e.GetProperty(n).GetInt32();
    private static UInt128 Bit(int nr) => UInt128.One << nr;
    internal static double Ab((double Ab, double Wert)[] l, double x) { double w = l[0].Wert; foreach (var (ab, v) in l) if (x >= ab) w = v; return w; }
    private static (double, double)[] Paare(JsonElement e) => e.EnumerateArray().Select(p => (p[0].GetDouble(), p[1].GetDouble())).ToArray();

    /// <summary>Der Charakter und was jemand mag, als Bits. Die Wörter sind die deutschen aus den Datendateien, in kleinen Buchstaben.</summary>
    public static UInt128 Wesen(Kletterer k) { UInt128 b = 0; foreach (byte nr in k.Eigenschaften) b |= Bit(nr); return b; }
    public UInt128 Wort(string wort) => _wort.TryGetValue(wort, out var b) ? b : throw new KeyNotFoundException("Diese Eigenschaft gibt es nicht: " + wort);
    public bool Hat(UInt128 wesen, string wort) => (wesen & Wort(wort)) != 0;
    /// <summary>Mehrere Eigenschaften auf einmal. Was eine Lage beschreibt und keine Eigenschaft, prüft der Aufrufer selbst.</summary>
    private UInt128 Woerter(JsonElement e, string davor = "") { UInt128 b = 0; foreach (var x in e.EnumerateArray()) if (!Lage(x.GetString()!)) b |= Wort(davor + x.GetString()!.ToLowerInvariant()); return b; }
    private static bool Lage(string wort) => wort.StartsWith("hat ", StringComparison.Ordinal) || wort.StartsWith("Führung ", StringComparison.Ordinal);
    internal static int Zahl(UInt128 b) => (int)UInt128.PopCount(b);

    // ---- Berge ------------------------------------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Die Gegenden, die jemand mögen kann, sind Kästen auf der Landkarte.</summary>
    private static Bergblick Blick(Berginfo b, int nr, int wert, bool expedition)
    {
        double n = b.Breite, o = b.Laenge; bool Kasten(double s, double nn, double w, double oo) => n >= s && n <= nn && o >= w && o <= oo;
        string kontinent = n < -60 ? "Antarktis" : o is >= -170 and < -30 ? n > 12 ? "Nordamerika" : "Südamerika" : n < 0 && o > 95 || o > 165 ? "Ozeanien" : Kasten(-36, 37.5, -19, 52) && !(n > 12 && o > 43) && !(n > 29 && o > 33) ? "Afrika" : o < 60 && n > 34 && !(o > 45 && n < 41) && !(o > 26 && n < 41) ? "Europa" : "Asien";
        return new Bergblick(b, nr, wert, Kasten(43.5, 48.4, 5, 16.5), Kasten(26, 37.6, 70, 100) && b.Hoehe > 4500, Kasten(-56, -37, -76, -65), Kasten(33, 49.2, -125, -117.5), kontinent, expedition, b.Id.StartsWith("ADV_", StringComparison.Ordinal));
    }

    // ---- Ziele (P216) ---------------------------------------------------------------------------------------------------------------

    private Zielangabe LiesZiel(JsonElement x, JsonElement w)
    {
        string T(string n) => w.TryGetProperty(n, out var e) && e.ValueKind == JsonValueKind.String ? e.GetString()! : ""; bool J(string n) => w.TryGetProperty(n, out var e) && e.ValueKind == JsonValueKind.True; double N(string n, double sonst = 0) => w.TryGetProperty(n, out var e) && e.ValueKind == JsonValueKind.Number ? e.GetDouble() : sonst;
        string[] L(string n) => w.TryGetProperty(n, out var e) ? e.EnumerateArray().Select(i => i.GetString()!).ToArray() : Array.Empty<string>();
        var wie = Zielart.Egal; foreach (string s in L("wie")) wie |= s switch
        {
            "neu" => Zielart.Neu, "erste" => Zielart.Erste, "winter" => Zielart.Winter, "erste_winter" => Zielart.ErsteImWinter, "allein" => Zielart.Allein, "ohne" => Zielart.OhneFlasche, "klein" => Zielart.Klein, "ohne_seil" => Zielart.OhneSeil, "frei" => Zielart.Frei, "tempo" => Zielart.Tempo, "leiter" => Zielart.Leiter,
            "alle_oben" => Zielart.AlleOben, "heil" => Zielart.Heil, "allein_oder_winter" => Zielart.AlleinOderWinter, "erste_frau" => Zielart.ErsteFrau, "frauenteam" => Zielart.Frauenteam, "erster_aus_dem_land" => Zielart.ErsterAusDemLand, "mit_freund" => Zielart.MitFreund, "mit_kind" => Zielart.MitKind,
            "mit_partner" => Zielart.MitPartner, "mit_grossem" => Zielart.MitGrossem, "mit_frau" => Zielart.MitFrau, "anderes_land" => Zielart.AnderesLand, _ => throw new InvalidDataException("planung.json: " + s),
        };
        string sonst = ""; foreach (string n in new[] { "ansehen", "ehrung", "beruf", "nur_sonst" }) if (T(n).Length > 0) sonst = n + ":" + T(n); foreach (string n in new[] { "buch", "umzug", "rettung", "genesen" }) if (J(n)) sonst = n; if (N("ruhm_ab") > 0) sonst = "ruhm:" + N("ruhm_ab").ToString(CultureInfo.InvariantCulture); if (N("alter") > 0) sonst = "alter:" + N("alter").ToString(CultureInfo.InvariantCulture);
        if (J("projekt")) sonst = "projekt"; if (J("verein")) sonst = "verein"; if (N("jahre") > 0) sonst += ":" + N("jahre").ToString(CultureInfo.InvariantCulture);
        string besonders = ""; foreach (string n in new[] { "schwerer", "weggeschnappt", "gescheitert", "zurueck" }) if (J(n)) besonders = n;
        var suche = new Zielsuche(L("berge"), J("alle"), T("gegend"), T("land"), T("gebirge"), J("acht"), N("hoehe_ab"), (int)N("wert_ab"), (int)N("wert_bis", 1000), T("wand").Split('|', StringSplitOptions.RemoveEmptyEntries), (int)N("stufe_ab"), (int)N("stufe_bis", 99), (int)N("fels_ab"), N("hm_ab"), wie, (int)N("zahl", 1), T("zaehlt"), (int)N("fenster_tage"),
            J("einer"), J("bekannt"), J("anderer_weg"), J("hoechster") || J("bester") || J("schwerste"), J("dabei"), L("abenteuer"), w.TryGetProperty("kleiner", out var kl) ? kl.EnumerateArray().Select(i => i.GetInt32()).ToArray() : Array.Empty<int>(), T("nur"), sonst, besonders);
        var c = x.TryGetProperty("schwere", out var sw) ? sw : default; int fest = c.ValueKind == JsonValueKind.Object && c.TryGetProperty("schritte", out var fs) ? fs.GetInt32() : 0; bool da = c.ValueKind == JsonValueKind.Object && fest == 0; var erste = Erstmal.Nichts;
        if (da) foreach (var m in c.GetProperty("erstes_mal").EnumerateArray()) erste |= m.GetString() switch { "himalaya" => Erstmal.Himalaya, "patagonien" => Erstmal.Patagonien, "kontinent" => Erstmal.Kontinent, "bigwall" => Erstmal.Bigwall, "winter" => Erstmal.Winter, "allein" => Erstmal.Allein, "ohne O2" => Erstmal.OhneFlasche, "ohne Seil" => Erstmal.OhneSeil, "tempo" => Erstmal.Tempo, var y => throw new InvalidDataException("ziele.json: " + y) };
        var mag = Woerter(x.GetProperty("mag"), "mag "); string traum = x.GetProperty("traum").GetString()!; int nr = x.GetProperty("nr").GetInt32();
        return new Zielangabe(nr, x.GetProperty("gruppe").GetString()!, traum == "Ja" ? 1 : traum.StartsWith("Ja", StringComparison.Ordinal) ? 2 : 0, mag, Woerter(x.GetProperty("charakter")), Zahl(mag), x.TryGetProperty("gegend", out var gg) && gg.ValueKind == JsonValueKind.String ? gg.GetString()! : "",
            da ? I(c, "stufe") : 0, da ? I(c, "hoehe") : 0, erste, da && c.GetProperty("noch_niemand").GetBoolean(), da && c.GetProperty("gilt_als_unmoeglich").GetBoolean(), fest, suche, da && c.GetProperty("koennen").ValueKind == JsonValueKind.String ? c.GetProperty("koennen").GetString()! : "");
    }

    /// <summary>Schritte über das hinaus, was er schon geschafft hat (P216, Vorlage ziele_probe).</summary>
    public int Schritte(int kannStufe, double warHoch, int stufe, double hoehe, int ersteMale, bool niemand, bool unmoeglich) =>
        Math.Max(0, stufe - kannStufe) * _jeStufe + Math.Max(0, (int)Math.Floor((hoehe - warHoch) / 1000)) * _je1000 + ersteMale * _jeErstes + (unmoeglich ? _unmoeglich : niemand ? _niemand : 0);

    public Zielgroesse Groesse(int schritte, int kannStufe, double warHoch, int stufe, double hoehe) =>
        schritte == 0 ? kannStufe - stufe >= 2 || warHoch - hoehe >= 1000 ? Zielgroesse.Locker : Zielgroesse.Normal : schritte < TraumVon ? Zielgroesse.Gross : Zielgroesse.Traum;

    public bool AlsTraum(int schritte, UInt128 wesen) => schritte >= TraumVon && schritte <= (Hat(wesen, "ehrgeizig") ? TraumBisEhrgeizig : Hat(wesen, "ohne ehrgeiz") ? TraumBisOhneEhrgeiz : TraumBis);
    public double Gewicht(Zielangabe z, UInt128 wesen) => Math.Pow(FaktorMag, Zahl(z.Mag & wesen)) * Math.Pow(FaktorCharakter, Zahl(z.Charakter & wesen));
    /// <summary>Nach so vielen gescheiterten Reisen fragt er sich, ob er noch will, Sture nie.</summary>
    public int? FragtSichNach(UInt128 w) => Hat(w, "stur") ? null : Hat(w, "ungeduldig") || Hat(w, "leicht entmutigt") ? _scheitertSchnell : _scheitertNormal;

    /// <summary>Was aus dem Traum wird, wenn ein anderer schneller war (P280, Vorlage traum_weg_probe).</summary>
    /// <param name="offen">Irgendwo der Erste sein, egal wo.</param>
    /// <param name="eigeneArtGeht">Eine neue Route oder der Winter ist dort noch frei, und er hält es für möglich.</param>
    public (Traumweg Weg, double Verfassung, int Schritte) WarSchneller(int schritte, UInt128 wesen, bool offen, bool alsErster, bool eigeneArtGeht)
    {
        if (!alsErster) return (Traumweg.NichtsAendertSich, 0, schritte); if (offen) return (Traumweg.NaechsterFreierBerg, 0, schritte);
        int n = Math.Max(0, schritte - WenigerWennSchneller); if (Hat(wesen, "leicht entmutigt")) return (Traumweg.LaesstEs, VerfassungSchneller, 0);
        bool eigen = (Hat(wesen, "wetteifernd") || Hat(wesen, "ehrgeizig")) && eigeneArtGeht; if (eigen) n++;
        return (n == 0 ? Traumweg.NurNochNormal : n < TraumVon ? eigen ? Traumweg.GrossesProjektEigeneArt : Traumweg.GrossesProjekt : eigen ? Traumweg.BleibtEigeneArt : Traumweg.Bleibt, VerfassungSchneller, n);
    }

    // ---- Was jemandem das Klettern bedeutet (P267, P269, P270) -----------------------------------------------------------------------

    private UInt128 _bedPlus, _bedMinus, _famPlus, _famMinus; private int _abLeben, _abWichtig, _talentElite, _talentAusser, _famHobby, _famLeben; private double[] _famWeniger = null!; private double _nurPartner, _knappMal;
    public int Bedeutungspunkte(UInt128 wesen, Talentstufe talent)
    {
        int p = Zahl(wesen & _bedPlus) - Zahl(wesen & _bedMinus) + (talent == Talentstufe.Aussergewoehnlich ? _talentAusser : talent == Talentstufe.Elite ? _talentElite : 0); return talent >= Talentstufe.Elite ? Math.Max(0, p) : p;
    }
    public Bedeutung Bedeutung(UInt128 wesen, Talentstufe talent) { int p = Bedeutungspunkte(wesen, talent); return p >= _abLeben ? Karriere.Bedeutung.Lebensinhalt : p >= _abWichtig ? Karriere.Bedeutung.SehrWichtig : Karriere.Bedeutung.Hobby; }
    /// <summary>Damit wird seine Grenze malgenommen, wenn er Familie hat (P269). Ist das Geld knapp und er muss davon leben, zählt sie nur halb (P270).</summary>
    public double Familie(UInt128 wesen, Bedeutung b, bool kinder, bool partner, bool geldKnapp)
    {
        if (!kinder && !partner) return 1; int p = Zahl(wesen & _famPlus) - Zahl(wesen & _famMinus) + (b == Karriere.Bedeutung.Hobby ? _famHobby : b == Karriere.Bedeutung.Lebensinhalt ? _famLeben : 0); if (p < 0) return 1;
        return 1 - _famWeniger[Math.Min(2, p)] * (kinder ? 1 : _nurPartner) * (geldKnapp ? _knappMal : 1);
    }
}
