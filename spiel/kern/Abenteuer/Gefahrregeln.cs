using System.Text.Json;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Wasser im Weg: Man geht einen Umweg oder hindurch.</summary>
/// <param name="Je100Km">Wie oft es im Weg ist, je Stufe der Karte.</param>
/// <param name="Erwischt">Chance je Person, die hindurchgeht.</param>
/// <param name="Nass">Wird jeder nass, der hindurchgeht, oder nur, wen es erwischt?</param>
/// <param name="RegenTage">Führt nur Wasser, wenn es in so vielen Tagen bis heute geregnet hat (Sturzflut in der Wüste), 0 heißt immer.</param>
public sealed record Wasserregel(double[] Je100Km, double UmwegStunden, double[] Erwischt, bool Nass, double[] Folge, int RegenTage = 0);
/// <summary>Etwas trifft jemanden, oder er rutscht. Ohne Folge gelten die vom Berg.</summary>
public sealed record Trefferregel(double[] Je10Km, double[]? Folge, double? BisGrad);
public sealed record Begegnungsregel(double[] Je100Km, double Ernst, double[] Folge, double Nehmen, double Verletzt);

/// <summary>Die elf Gefahren, für die das Konzept keine Zahlen nennt (S8.1b), aus daten/abenteuer.json, gefahr_regeln. ANNAHME: Alles sind Startwerte.</summary>
public sealed class Gefahrregeln
{
    public double Vermieden { get; } public double GuteStelle { get; } public double RegenMal { get; } public double HindurchStunden { get; } public double BeinaheMal { get; }
    public double NeuschneeMal { get; } public int NeuschneeTage { get; } public double NeuschneeCm { get; } public double LawineJeden { get; }
    public int SchlittenHelfer { get; } public int KamelOhneWasser { get; } public double KamelStirbt { get; } public (double Von, double Bis) HirtenTage { get; }
    private readonly Dictionary<string, Wasserregel> _wasser = new(StringComparer.Ordinal); private readonly Dictionary<string, Trefferregel> _treffer = new(StringComparer.Ordinal); private readonly double[][] _drift; private readonly Dictionary<string, string> _wer; private readonly HashSet<string> _harmlos; private readonly Dictionary<string, int> _rettung;
    public Begegnungsregel Tiere { get; } public Begegnungsregel Menschen { get; }

    public Gefahrregeln(JsonElement d)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble(); static double[] L(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray(); static bool Obj(JsonProperty p) => p.Value.ValueKind == JsonValueKind.Object;
        Vermieden = Z(d, "vermieden"); GuteStelle = Z(d, "gute_stelle"); var w = d.GetProperty("wasser"); RegenMal = Z(w, "regen_mal"); HindurchStunden = Z(w, "hindurch_stunden");
        foreach (var p in w.EnumerateObject().Where(Obj)) _wasser[p.Name] = new(L(p.Value.GetProperty("je_100_km")), Z(p.Value, "umweg_stunden"), L(p.Value.GetProperty("erwischt")), p.Value.GetProperty("nass").GetBoolean(), L(p.Value.GetProperty("folge")), p.Value.TryGetProperty("regen_tage", out var rt) ? rt.GetInt32() : 0);
        var t = d.GetProperty("treffer"); BeinaheMal = Z(t, "beinahe_mal"); foreach (var p in t.EnumerateObject().Where(Obj)) _treffer[p.Name] = new(L(p.Value.GetProperty("je_10_km")), p.Value.TryGetProperty("folge", out var f) ? L(f) : null, p.Value.TryGetProperty("bis_grad", out var g) ? g.GetDouble() : null);
        var la = t.GetProperty("lawinen"); NeuschneeMal = Z(la, "neuschnee_mal"); NeuschneeTage = (int)Z(la, "neuschnee_tage"); NeuschneeCm = Z(la, "neuschnee_cm"); LawineJeden = Z(la, "jeden");
        _drift = d.GetProperty("drift").GetProperty("km_je_nacht").EnumerateArray().Select(L).ToArray(); var b = d.GetProperty("begegnung"); var ti = b.GetProperty("tiere"); Tiere = new(L(ti.GetProperty("je_100_km")), Z(ti, "ernst"), L(ti.GetProperty("folge")), 0, 1); var me = b.GetProperty("menschen"); Menschen = new(L(me.GetProperty("je_100_km")), Z(me, "ernst"), L(me.GetProperty("folge")), Z(me, "nehmen"), Z(me, "verletzt"));
        _wer = b.GetProperty("wer").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal); _harmlos = b.GetProperty("harmlos").EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
        SchlittenHelfer = (int)Z(d, "schlitten_helfer"); KamelOhneWasser = (int)Z(d, "kamel_ohne_wasser_tage"); KamelStirbt = Z(d, "kamel_stirbt_je_tag"); var h = L(d.GetProperty("hirten_tage")); HirtenTage = (h[0], h[1]); _rettung = d.GetProperty("rettung_ab").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetInt32(), StringComparer.Ordinal);
    }

    private static int I(int stufe) => Math.Clamp(stufe, 1, 3) - 1;
    public static double Je(double[] werte, int stufe) => werte[I(stufe)];
    public Wasserregel? Wasser(string gefahr) => _wasser.GetValueOrDefault(gefahr);
    public Trefferregel? Treffer(string gefahr) => _treffer.GetValueOrDefault(gefahr);
    public (double Von, double Bis) Drift(int stufe) => (_drift[I(stufe)][0], _drift[I(stufe)][1]);
    /// <summary>Welche Tiere oder Leute es sind, das Wort steht bei den Sätzen.</summary>
    public string Wer(string text) => _wer.TryGetValue(text, out var w) ? w : throw new InvalidDataException("Begegnung " + text);
    public IReadOnlyCollection<string> AlleWer => _wer.Values.Distinct().ToArray();
    public bool Harmlos(string wer) => _harmlos.Contains(wer);
    /// <summary>Ab diesem Jahr kommt dort selten jemand geflogen, null wenn sonst die Tabelle der Rettung gilt.</summary>
    public int? RettungAb(string ziel) => _rettung.TryGetValue(ziel, out int j) ? j : null;
}
