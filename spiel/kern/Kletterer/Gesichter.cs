using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Wie es jemandem gerade geht. Alles zusammen nur fürs Bild.</summary>
public sealed record Befinden(int TageUnterwegs = 0, int Energie = 100, int Verfassung = 100, bool SchwerVerletzt = false, int? TageSeitGrossemErfolg = null);

/// <summary>
/// Alle Angaben für den Zeichner (P310, P314, P325), übertragen aus verfahren/spiel/gesichter.py. Die Werte stehen in
/// daten/gesichter.json. Gezeichnet wird in der Oberfläche, hier entstehen nur die Angaben.
/// </summary>
public sealed class Gesichter
{
    private static readonly string[] KopfFormen = { "oval", "round", "square", "rectangular", "triangular", "invertedtriangular", "diamond" };

    private readonly record struct Regler(string Ordner, string Name, string Minus, string Plus, double Staerke);

    private static readonly Regler[] Einzeln =
    {
        new("nose", "nose-hump", "decr", "incr", 1.0), new("nose", "nose-scale-vert", "decr", "incr", .9), new("nose", "nose-scale-horiz", "decr", "incr", .8),
        new("nose", "nose-scale-depth", "decr", "incr", .8), new("nose", "nose-point", "down", "up", .9), new("nose", "nose-volume", "decr", "incr", .7),
        new("nose", "nose-curve", "concave", "convex", .8), new("nose", "nose-width2", "decr", "incr", .7), new("nose", "nose-point-width", "decr", "incr", .8),
        new("chin", "chin-width", "decr", "incr", .7), new("chin", "chin-prominent", "decr", "incr", .8), new("chin", "chin-height", "decr", "incr", .7),
        new("chin", "chin-bones", "decr", "incr", .7), new("mouth", "mouth-scale-horiz", "decr", "incr", .6), new("mouth", "mouth-lowerlip-volume", "decr", "incr", .7),
        new("mouth", "mouth-upperlip-volume", "decr", "incr", .5), new("mouth", "mouth-trans", "down", "up", .5),
        new("forehead", "forehead-scale-vert", "decr", "incr", .5), new("forehead", "forehead-temple", "decr", "incr", .6),
        new("eyebrows", "eyebrows-trans", "down", "up", .6), new("eyebrows", "eyebrows-angle", "down", "up", .7),
        new("head", "head-fat", "decr", "incr", .45), new("neck", "neck-scale-horiz", "decr", "incr", .5),
    };

    private static readonly Regler[] Paare =
    {
        new("cheek", "cheek-bones", "decr", "incr", .8), new("cheek", "cheek-volume", "decr", "incr", .5), new("ears", "ear-scale", "decr", "incr", .8),
        new("ears", "ear-wing", "decr", "incr", .9), new("eyes", "eye-scale", "decr", "incr", .35), new("eyes", "eye-trans", "in", "out", .5),
        new("eyes", "eye-corner2", "down", "up", .6), new("eyes", "eye-eyefold", "down", "up", .6), new("eyes", "eye-bag", "decr", "incr", .5),
    };

    private static readonly string[] Schief =
        { "brown-1", "cheek-1", "ear-1", "ear-2", "eye-1", "eye-3", "eye-5", "jaw-1", "jaw-2", "mouth-1", "mouth-2", "nose-1", "nose-2", "nose-3", "temple-1" };

    private static readonly string[] Mienen = { "laechelt", "grimmig", "skeptisch" };

    private sealed record Gewichtet(string[] Was, double[] Wie)
    {
        public string Zieh(Zufall r) => r.Choices(Was, Wie)[0];
        public static Gewichtet Aus(JsonElement o)
        {
            var l = o.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number).ToList();
            return new(l.Select(p => p.Name).ToArray(), l.Select(p => p.Value.GetDouble()).ToArray());
        }
    }

    private sealed record Art(Gewichtet Koepfe, string Haut, bool Kraus);
    private sealed record Frisur(string Name, bool Frau, int[] Jahrzehnte, JsonObject Form, string? NeuesTeil);

    private readonly Namen _namen;
    private readonly Dictionary<string, Gewichtet> _haarJeListe = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Art> _typen = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _haartoene = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _miene = new(StringComparer.Ordinal);
    private readonly Dictionary<int, Gewichtet> _kopf = new();
    private readonly Dictionary<int, double> _bartAnteil = new();
    private readonly Dictionary<int, (double Von, double Bis)> _haarLaenge = new();
    private readonly Gewichtet _bartArten, _schnauzArten;
    private readonly (double Von, double Bis) _grauAb, _kahlAb;
    private readonly double _weissNach, _kahlAnteil, _brilleAnteil, _passtNicht;
    private readonly string _mieneSonst;
    private readonly (int AbTag, string Bart)[] _bartUnterwegs;
    private readonly Dictionary<string, double> _bartLaenge = new(StringComparer.Ordinal);
    private readonly double _haarJeMonat, _wirrJeMonat, _haarHoechstens, _wirrHoechstens;
    private readonly List<Frisur> _frisuren = new();
    private readonly Dictionary<(bool, int), Frisur[]> _frisurenJe = new();

    public Gesichter(JsonElement g, JsonElement namen, Namen leser)
    {
        _namen = leser;
        static (double, double) Spanne(JsonElement a) => (a[0].GetDouble(), a[1].GetDouble());
        static int Zahl(string s) => int.Parse(s, CultureInfo.InvariantCulture);

        foreach (var p in namen.GetProperty("haarfarbe").EnumerateObject()) _haarJeListe[p.Name] = Gewichtet.Aus(p.Value);
        foreach (var p in g.GetProperty("typen").EnumerateObject())
            _typen[p.Name] = new(Gewichtet.Aus(p.Value.GetProperty("kopf")), p.Value.GetProperty("haut").GetString()!,
                p.Value.TryGetProperty("haar", out var h) && h.GetString() == "kraus");
        foreach (var p in g.GetProperty("haartoene").EnumerateObject()) _haartoene[p.Name] = p.Value.GetDouble();
        var miene = g.GetProperty("miene");
        foreach (string m in Mienen) _miene[m] = miene.GetProperty(m).EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
        _mieneSonst = miene.GetProperty("sonst").GetString()!;
        _passtNicht = miene.GetProperty("passt_nicht").GetDouble();
        foreach (var p in g.GetProperty("auf_dem_kopf").EnumerateObject())
            if (int.TryParse(p.Name, out int j)) _kopf[j] = Gewichtet.Aus(p.Value);
        foreach (var p in g.GetProperty("bart_anteil").EnumerateObject()) _bartAnteil[Zahl(p.Name)] = p.Value.GetDouble();
        foreach (var p in g.GetProperty("haar_laenge").EnumerateObject()) _haarLaenge[Zahl(p.Name)] = Spanne(p.Value);
        _bartArten = Gewichtet.Aus(g.GetProperty("bart_arten"));
        _schnauzArten = Gewichtet.Aus(g.GetProperty("schnauz_arten"));
        _grauAb = Spanne(g.GetProperty("grau_ab_jahre"));
        _kahlAb = Spanne(g.GetProperty("kahl_ab_jahre"));
        _weissNach = g.GetProperty("weiss_nach_jahren").GetDouble();
        _kahlAnteil = g.GetProperty("kahl_anteil_maenner").GetDouble();
        _brilleAnteil = g.GetProperty("brille_anteil").GetDouble();
        var bart = g.GetProperty("bart_unterwegs");
        _bartUnterwegs = bart.GetProperty("ab_tag").EnumerateArray().Select(a => (a[0].GetInt32(), a[1].GetString()!)).ToArray();
        foreach (var p in bart.GetProperty("laenge").EnumerateObject()) _bartLaenge[p.Name] = p.Value.GetDouble();
        var haar = g.GetProperty("haar_unterwegs");
        _haarJeMonat = haar.GetProperty("je_monat").GetProperty("haar").GetDouble();
        _wirrJeMonat = haar.GetProperty("je_monat").GetProperty("wirr").GetDouble();
        _haarHoechstens = haar.GetProperty("hoechstens").GetProperty("haar").GetDouble();
        _wirrHoechstens = haar.GetProperty("hoechstens").GetProperty("wirr").GetDouble();

        foreach (var f in g.GetProperty("frisuren").EnumerateArray())
            _frisuren.Add(new(f.GetProperty("name").GetString()!, f.GetProperty("wer").GetString() == "frau",
                f.GetProperty("jahrzehnte").EnumerateArray().Select(j => Zahl(j.GetString()!)).ToArray(),
                (JsonObject)JsonNode.Parse(f.GetProperty("form").GetRawText())!,
                f.TryGetProperty("neues_teil", out var t) ? t.GetString() : null));
        foreach (bool frau in new[] { false, true })
            for (int j = 1960; j <= 2010; j += 10)
                _frisurenJe[(frau, j)] = _frisuren.Where(f => f.Frau == frau && f.Jahrzehnte.Contains(j)).ToArray();
    }

    // ---- wie die Vorlage ----------------------------------------------------------------------------------------------

    public static int Jahrzehnt(int jahr) => Math.Min(2010, Math.Max(1960, (int)Math.Floor(jahr / 10.0) * 10));

    /// <summary>Runden wie in Python (auf den genauen Binärwert gerechnet).</summary>
    public static double Rund(double x, int stellen) => double.Parse(x.ToString(stellen == 2 ? "F2" : "F3", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>Kopf ohne Alter, immer gleich.</summary>
    public static List<KeyValuePair<string, double>> Form(long zahl, bool frau = false)
    {
        var r = new Zufall(zahl * 7919 + 1);
        double G(double s) => Math.Max(-1, Math.Min(1, r.Gauss(0, .48))) * s;
        var f = new List<KeyValuePair<string, double>>(48);
        void Setze(string k, double w) => f.Add(new(k, w));
        string kopf = r.Choice(KopfFormen);
        Setze($"head/head-{kopf}", r.Uniform(.25, .7));
        foreach (var x in Einzeln)
        {
            double v = G(x.Staerke * (frau ? .75 : 1));
            Setze($"{x.Ordner}/{x.Name}-{(v > 0 ? x.Plus : x.Minus)}", Math.Abs(v));
        }
        foreach (var x in Paare)
        {
            double v = G(x.Staerke * (frau ? .75 : 1));
            foreach (char seite in "lr")
                Setze($"{x.Ordner}/{seite}-{x.Name}-{(v > 0 ? x.Plus : x.Minus)}", Math.Max(0, Math.Abs(v) + r.Uniform(-.06, .06)));
        }
        foreach (string n in r.Sample(Schief, 3))
        {
            double wie = r.Uniform(.25, .6);          // Python rechnet erst den Wert, dann den Namen
            Setze($"asym/asym-{n}-{r.Choice(new[] { "l", "r" })}", wie);
        }
        return f;
    }

    /// <summary>Die Miene, die aus dem Charakter kommt. Bei jedem Dritten passt sie nicht.</summary>
    public string Miene(long zahl, IReadOnlyCollection<string> eigenschaften, int jahrzehnt)
    {
        var r = new Zufall(zahl * 31 + jahrzehnt);
        var z = Mienen.Select(m => eigenschaften.Count(_miene[m].Contains)).ToArray();
        int b = z.Max();
        var beste = Mienen.Where((_, i) => z[i] == b).ToList();
        string miene = b > 0 && beste.Count == 1 ? beste[0] : _mieneSonst;
        return r.Random() < _passtNicht ? r.Choice(Mienen.Append("ruhig").Where(x => x != miene).ToList()) : miene;
    }

    /// <summary>So schaut jemand gerade.</summary>
    public static string MieneJetzt(string vomCharakter, Befinden b)
    {
        if (b.Energie < 30 || b.SchwerVerletzt || b.Verfassung < 40) return "muede";
        if (b.TageSeitGrossemErfolg is <= 7) return "laechelt";
        return vomCharakter;
    }

    /// <summary>Alles, was die Vorlage liefert. <paramref name="jahr"/> ist das Jahr, in dem das Bild entsteht.</summary>
    public JsonObject Aussehen(long zahl, int geboren, int jahr, string liste, bool frau, IReadOnlyCollection<string> eigenschaften)
    {
        int jz = Jahrzehnt(jahr);
        var f = new Zufall(zahl * 104729 + 5);
        var r = new Zufall(zahl * 13 + jz * 101);
        int alter = jahr - geboren;
        string ty = _namen.Typ(liste);
        var y = _typen[ty];
        bool dunkles = ty != "europa";

        double grau = f.Uniform(_grauAb.Von, _grauAb.Bis);
        string? hf = dunkles ? null : _haarJeListe[liste].Zieh(f);
        double haar0 = hf is null ? .012 : _haartoene[hf];
        double weiss = Math.Max(0, Math.Min(1, (alter - grau) / _weissNach));
        double kahl = 0;
        if (!frau && f.Random() < _kahlAnteil) kahl = Math.Max(0, Math.Min(1, (alter - f.Uniform(_kahlAb.Von, _kahlAb.Bis)) / 25));
        else f.Random();
        bool brille = f.Random() < _brilleAnteil;
        string kopf = _kopf[jz].Zieh(r);
        if (brille && kopf == "stirn") kopf = "nichts";
        var (lo, hi) = _haarLaenge[jz];
        bool mitBart = !frau && alter >= 18 && r.Random() < _bartAnteil[jz] * (ty is "ostasien" or "zentralasien" or "anden" ? .5 : 1);
        string? art = mitBart ? _bartArten.Zieh(r) : null;
        if (art == "schnauz") art = "schnauz_" + _schnauzArten.Zieh(f);

        var form = new JsonObject();
        foreach (var (k, w) in Form(zahl, frau)) form[k] = w;
        var herkunft = new JsonObject();
        for (int i = 0; i < y.Koepfe.Was.Length; i++) herkunft[y.Koepfe.Was[i]] = y.Koepfe.Wie[i];

        double haar = Rund(r.Uniform(lo, hi) * (frau ? 1.5 : 1), 2);
        bool zurueck = frau && r.Random() < .6;
        double seite = f.Choice(new[] { -1, 1 });
        double scheitel = seite * f.Uniform(.15, .4);
        var o = new JsonObject
        {
            ["zahl"] = zahl, ["jahrzehnt"] = jz.ToString(CultureInfo.InvariantCulture), ["alter"] = alter, ["frau"] = frau, ["typ"] = ty,
            ["herkunft"] = herkunft, ["haut"] = y.Haut, ["kraus"] = y.Kraus, ["form"] = form, ["rot"] = hf == "RED",
            ["haarton"] = Rund(haar0 + (.36 - haar0) * weiss, 3), ["haar"] = haar, ["zurueck"] = zurueck, ["scheitel"] = scheitel,
            ["kahl"] = Rund(kahl, 2), ["bart"] = art, ["brille"] = brille, ["kopf"] = kopf, ["miene"] = Miene(zahl, eigenschaften, jz),
        };
        double richtung = r.Choice(new[] { -1, 1 });
        o["dreh"] = richtung * r.Uniform(8, 32);
        o["kipp"] = r.Uniform(-4, 4);
        o["kragen"] = r.Choice(new[] { "roll", "jacke", "jacke" });
        return o;
    }

    /// <summary>Bart nach so vielen Tagen seit dem Aufbruch von zu Hause (P314). Null ist glatt.</summary>
    public string? BartJetzt(string? bart, int tage, bool frau = false, int alter = 30)
    {
        if (frau || alter < 18) return bart;
        string? neu = _bartUnterwegs.Reverse().Where(x => tage >= x.AbTag).Select(x => x.Bart).FirstOrDefault();
        static int Rang(string? b) => b is null ? 0 : b == "stoppeln" ? 1 : b.StartsWith("schnauz", StringComparison.Ordinal) ? 2 : b == "kurz" ? 3 : 4;
        return Rang(neu) > Rang(bart) ? neu : bart;
    }

    /// <summary>Haare wachsen unterwegs und werden wirrer (P314).</summary>
    public (double Haar, double Wirr) HaarJetzt(double haar, double wirr, int tage)
    {
        double m = tage / 30.0;
        return (Rund(haar + Math.Min(_haarHoechstens, _haarJeMonat * m), 3), Rund(wirr + Math.Min(_wirrHoechstens, _wirrJeMonat * m), 3));
    }

    // ---- das fertige Bild eines Kletterers -----------------------------------------------------------------------------

    /// <summary>
    /// Aus welchem Jahr das gültige Bild ist: eines beim Entstehen, dann ein neues am 1. Januar jedes neuen Jahrzehnts.
    /// </summary>
    public static int BildJahr(int entstanden, int heute) => Math.Max(entstanden, heute / 10 * 10);

    private const int Erwachsen = 18;
    private Frisur? FindeFrisur(string name, bool frau) => _frisuren.FirstOrDefault(f => f.Name == name && f.Frau == frau);

    /// <summary>
    /// Alle Angaben für den Zeichner. Zuerst gilt die Vorlage aus der Zahl, darüber die Frisur, darüber die eigene Wahl
    /// (sie geht immer vor, P325), darüber der Zustand unterwegs. <paramref name="mager"/> gehört zu den fertigen Gesichtern.
    /// </summary>
    public JsonObject Bild(Kletterer k, int heute, IReadOnlyCollection<string> eigenschaften, Befinden? befinden = null, double? mager = null)
    {
        var b = befinden ?? new Befinden();
        int jahr = BildJahr(k.Entstanden, heute), geboren = k.Geburtstag.Year, alter = jahr - geboren;
        var o = Aussehen(k.Zahl, geboren, jahr, k.Namensliste, k.Frau, eigenschaften);
        if (heute - geboren < Erwachsen || alter < Erwachsen) o["alter"] = Math.Min(heute - geboren, Erwachsen);      // ein Kind wird mit jedem Jahr älter, nicht erst im nächsten Jahrzehnt (P313)
        int jz = Jahrzehnt(jahr);

        string? bart = (string?)o["bart"];
        string kopf = (string)o["kopf"]!;
        if (kopf == "kapuze") kopf = "kapuze_fell";          // gesichter.json: die gewürfelte Kapuze hat Fell
        Frisur? frisur;
        if (k.Wahl is { } w)
        {
            var y = _typen[w.Typ];
            var herkunft = new JsonObject();
            for (int i = 0; i < y.Koepfe.Was.Length; i++) herkunft[y.Koepfe.Was[i]] = y.Koepfe.Wie[i];
            o["typ"] = w.Typ; o["herkunft"] = herkunft; o["haut"] = y.Haut; o["kraus"] = y.Kraus;
            // Die gewählte Farbe wird mit dem Alter genauso grau wie die gewürfelte.
            double grau = new Zufall(k.Zahl * 104729 + 5).Uniform(_grauAb.Von, _grauAb.Bis);
            double haar0 = _haartoene[w.Haarfarbe];
            o["haarton"] = Rund(haar0 + (.36 - haar0) * Math.Max(0, Math.Min(1, (alter - grau) / _weissNach)), 3);
            o["rot"] = w.Haarfarbe == "RED";
            bart = w.Bart.Length == 0 ? null : w.Bart;
            kopf = w.Kopf;
            o["brille"] = w.Brille;
            frisur = FindeFrisur(w.Frisur, k.Frau);
        }
        else
        {
            var wahl = _frisurenJe[(k.Frau, jz)];
            frisur = new Zufall(k.Zahl * 6007 + jz).Choice(wahl);
        }

        double haar = (double)o["haar"]!, wirr = .06;
        if (frisur is not null)
        {
            var f = frisur.Form;
            double Von(string name, double sonst) => f[name] is { } v ? v.GetValue<double>() : sonst;
            o["frisur"] = frisur.Name;
            if (frisur.NeuesTeil is not null) o["frisurTeil"] = frisur.NeuesTeil;
            haar = Von("haar", haar);
            wirr = Von("wirr", wirr);
            o["zurueck"] = Von("zurueck", 0) > 0;
            o["scheitel"] = Von("scheitel", (double)o["scheitel"]!);
            foreach (string name in new[] { "seiten", "nachvorn", "schwere" })
                if (f[name] is { } v) o[name] = v.GetValue<double>();
            o["kahl"] = Math.Max((double)o["kahl"]!, Von("kahl", 0));
        }
        if (b.TageUnterwegs > 0)
        {
            (haar, wirr) = HaarJetzt(haar, wirr, b.TageUnterwegs);
            string? neu = BartJetzt(bart, b.TageUnterwegs, k.Frau, heute - geboren);
            if (neu != bart && neu is not null) o["bartLaenge"] = _bartLaenge[neu];
            bart = neu;
        }
        o["haar"] = haar;
        o["wirr"] = wirr;
        o["bart"] = bart;
        o["kopf"] = kopf;
        o["miene"] = MieneJetzt(k.Miene, b);
        o["helmart"] = jahr <= 1989 ? "schale" : "modern";
        o["kind"] = alter < 18;
        if (mager is not null) o["mager"] = mager;
        return o;
    }
}
