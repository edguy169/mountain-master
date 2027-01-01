using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Farben, Maße und Grundformen für den Zeichner (kopfteile.json), einmal beim Start gelesen.</summary>
internal sealed record Kopfteile(List<string> Regler, Dictionary<string, Hautfarbe> Haut, Dictionary<string, List<double[]>> Jacken, Dictionary<string, Dictionary<string, double>> Miene, Dictionary<string, double> Kantig, Dictionary<string, Dictionary<string, double>> Augen)
{
    public static Kopfteile Lies()
    {
        var asm = typeof(Kopfteile).Assembly; using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith(".kopfteile.json", StringComparison.Ordinal)))!;
        return JsonSerializer.Deserialize<Kopfteile>(s, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}
internal sealed record Hautfarbe([property: JsonPropertyName("farbe")] double[] Farbe, [property: JsonPropertyName("ton")] double Ton);

/// <summary>
/// Macht aus dem Bild, das der Kern für jemanden gerechnet hat (<see cref="Spielkern.Bild"/>, P310 bis P314), die Angaben für den Zeichner: Form des Kopfs, Farben und Maße.
/// Übertragen aus oberflaeche/gesichter/leute.py und live/seite.js. Regeln stehen hier keine.
/// </summary>
internal sealed class Kopfangaben
{
    /// <summary>Die Kennungen der Farben in gesicht/licht.js und stil.css, in der Reihenfolge von <see cref="Zustandsfarbe"/>.</summary>
    private static readonly string[] Farben = { "moos", "ocker", "rost", "grau" };
    private static readonly double[] Kraushaar = { .07, .30, .16, .07, .05, .10 };
    private static readonly double[][] Helme = { new[] { .5, .5, .5 }, new[] { .70, .12, .04 }, new[] { .75, .55, .05 }, new[] { .05, .25, .55 } };

    private Kopfteile? _teile;
    private Kopfteile T => _teile ??= Kopfteile.Lies();
    private HashSet<string>? _regler;
    private readonly Dictionary<string, JsonObject> _fertig = new();

    /// <summary>Liest die Formen beim Start, damit es kein Klick tun muss.</summary>
    public void Bereite() { _ = T; _regler ??= T.Regler.ToHashSet(); }

    /// <param name="bild">Was der Kern gerechnet hat.</param>
    /// <param name="zustand">Farbe hinter dem Kopf, sie zeigt, wie es ihm geht (Merkliste 56). Entschieden wird sie in <see cref="Zustandsbild"/>.</param>
    public JsonObject Kopf(JsonObject bild, Zustandsfarbe zustand)
    {
        string farbe = Farben[(int)zustand], id = bild.ToJsonString() + farbe;
        if (_fertig.TryGetValue(id, out var da)) return (JsonObject)da.DeepClone();
        var angaben = Angaben(bild); var o = new JsonObject { ["schluessel"] = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(angaben.ToJsonString() + farbe)))[..16], ["angaben"] = angaben, ["ton"] = T.Haut[(string)bild["haut"]!].Ton, ["farbe"] = farbe };
        if (_fertig.Count > 300) _fertig.Clear(); _fertig[id] = o; return (JsonObject)o.DeepClone();
    }

    private JsonObject Angaben(JsonObject b)
    {
        Bereite(); bool frau = (bool)b["frau"]!, kraus = (bool)b["kraus"]!; long zahl = (long)b["zahl"]!; int s = (int)(zahl % 9973); string jz = (string)b["jahrzehnt"]!; double al = (int)b["alter"]!, alt = Math.Clamp((al - 24) / 54, 0, 1);
        double mager = b["mager"]?.GetValue<double>() ?? new Zufall(zahl * 17 + 3).Uniform(0, .35);
        var f = Grundform(frau, b["herkunft"]!.AsObject().ToDictionary(x => x.Key, x => x.Value!.GetValue<double>()), mager);
        void Plus(string k, double w) => f[k] = f.GetValueOrDefault(k) + w;
        foreach (var (k, w) in b["form"]!.AsObject()) Plus(k, w!.GetValue<double>());
        foreach (string q in new[] { "l", "r" }) foreach (int n in new[] { 2, 3 }) f[$"eyes/{q}-eye-height{n}-incr"] = frau ? .6 : .38;
        foreach (string k in f.Keys.Where(k => k.StartsWith("macro", StringComparison.Ordinal) && k.Contains("-young")).ToList()) { f[k.Replace("-young", "-old")] = f[k] * alt; f[k] *= 1 - alt; }
        if (al < Erwachsen) VerjuengeZum(f, al);
        foreach (var (k, w) in T.Miene[(string)b["miene"]!]) f[k] = w;
        if (alt > 0)
        {
            foreach (string q in new[] { "l", "r" })
            {
                Plus($"eyes/{q}-eye-bag-incr", .9 * alt); Plus($"eyes/{q}-eye-bag-height-incr", .3 * alt); Plus($"eyes/{q}-eye-height2-decr", .35 * alt);
                Plus($"cheek/{q}-cheek-volume-decr", .55 * alt); Plus($"cheek/{q}-cheek-trans-down", .5 * alt); Plus($"ears/{q}-ear-scale-incr", .35 * alt);
            }
            Plus("mouth/mouth-laugh-lines-in", .8 * alt); Plus("mouth/mouth-angles-down", .45 * alt); Plus("mouth/mouth-upperlip-volume-decr", .5 * alt); Plus("nose/nose-scale-vert-incr", .25 * alt); Plus("head/head-age-incr", .6 * alt);
        }
        double h = b["haarton"]!.GetValue<double>(), w0 = Math.Min(1, h / .62);
        double[] haar = ((bool)b["rot"]! ? new[] { 2.6, .75, .25 } : h > .015 ? new[] { 1.35, .85, .5 } : new[] { 1.0, 1, 1 }).Select(q => h * (q * (1 - w0) + w0)).ToArray(); var jacken = T.Jacken[jz];
        double Z(string n, double sonst) => b[n] is JsonValue v ? v.GetValueKind() == JsonValueKind.Number ? v.GetValue<double>() : v.GetValueKind() == JsonValueKind.True ? 1 : 0 : sonst;
        var o = new JsonObject
        {
            ["seed"] = s, ["form"] = Zahlen(f), ["frau"] = frau, ["haut"] = Liste(T.Haut[(string)b["haut"]!].Farbe), ["haarton"] = Liste(haar), ["bartton"] = Liste(kraus ? haar.Select(q => Math.Min(q, h * .4 + .01)).ToArray() : haar),
            ["ansatz"] = R(frau ? .04 * alt : new[] { .06, .16, .30, .22, .10 }[s % 5] * Math.Min(1, alt * 1.3)), ["kahl"] = R(Z("kahl", 0)), ["furchen"] = Math.Round(Math.Clamp((al - 24) / 52, 0, 1) * 50) / 50,
            ["dreh"] = 17, ["licht"] = new JsonObject { ["himmel"] = .24, ["sonne"] = 7, ["von"] = new JsonArray(-36, 38) },
            ["kragen"] = "roll", ["jacke"] = Liste(jacken[s % jacken.Count]), ["pulli"] = Liste(jacken[(s + 1) % jacken.Count]), ["hutton"] = Liste(jacken[(s + 2) % jacken.Count]),
            ["iris"] = (string)b["typ"]! == "europa" ? new[] { .05, .08, .2 }[s % 3] : new JsonArray(.035, .018, .01), ["dichte"] = 15000,
            ["haar"] = R(Z("haar", .4)), ["wirr"] = R(Z("wirr", .06)), ["zurueck"] = Z("zurueck", 0) > 0 ? 1 : 0, ["scheitel"] = R(Z("scheitel", .3)),
        };
        foreach (string n in new[] { "seiten", "nachvorn", "schwere" }) if (b[n] is JsonValue) o[n] = R(Z(n, 0));
        switch (al < BartAb ? null : (string?)b["bart"])
        {
            case null or "": break;
            case "stoppeln": o["bart"] = .028; o["bartdichte"] = 15000; break;
            case "vollbart": o["bart"] = .14; break;
            case "kurz": o["bart"] = .07; break;
            case var x when x.StartsWith("schnauz_", StringComparison.Ordinal): string art = x["schnauz_".Length..]; o["bartart"] = art; o["bart"] = art == "schmal" ? .03 : art == "fett" ? .1 : .05; o["bartdichte"] = art == "schmal" ? 2600 : art == "fett" ? 9000 : 5000; break;
        }
        if (al >= BartAb && b["bartLaenge"] is JsonValue) o["bart"] = R(Z("bartLaenge", .07));
        if ((bool)b["brille"]!) o["brille"] = "duenn";
        string kopf = (string)b["kopf"]!; if (frau && kopf == "hut") kopf = "muetze";      // der Hut ist ein Männerhut (Nacharbeit zu WM-SEITEN D)
        if (kopf == "stirn") o["brille"] = "stirn"; else if (kopf == "kapuze_fell") { o["kopfbedeckung"] = "kapuze"; o["fell"] = 1; } else if (kopf != "nichts") o["kopfbedeckung"] = kopf;
        if (kraus) { double l = Z("haar", .3); o["kraus"] = true; o["dichte"] = 30000; o["zurueck"] = 0; o["haar"] = R(Kraushaar[(int.Parse(jz, System.Globalization.CultureInfo.InvariantCulture) - 1960) / 10] * (l > .5 ? 1.5 : l < .2 ? .7 : 1.1)); }
        if (kopf == "helm") { o["helmart"] = b["helmart"]!.DeepClone(); o["hutton"] = Liste(Helme[s % 4]); }
        if (kopf is "hut" or "helm" or "kapuze" or "kapuze_fell") o["kragen"] = "jacke";
        return o;
    }

    private const double Erwachsen = 18, Kind = 10, Klein = 1, BartAb = 17;
    /// <summary>
    /// Dasselbe Gesicht als Kind (P313): Der Zeichner hat jeden Grundkopf auch als Kind mit rund zehn und als Kleinkind, dazwischen wird gemischt. So wird es mit jedem Jahr älter und mit 18 zu dem, das man gewählt hat.
    /// Kantig ist ein Kind noch nicht, was sein Gesicht besonders macht, sieht man aber schon.
    /// </summary>
    private void VerjuengeZum(Dictionary<string, double> f, double alter)
    {
        double jung = Math.Clamp((Erwachsen - alter) / (Erwachsen - Kind), 0, 1), klein = Math.Clamp((Kind - alter) / (Kind - Klein), 0, 1);
        foreach (string k in f.Keys.Where(k => !k.StartsWith("macro", StringComparison.Ordinal)).ToList()) f[k] *= 1 - (T.Kantig.ContainsKey(k) ? .9 : .35) * jung;
        foreach (string k in f.Keys.Where(k => k.StartsWith("macro", StringComparison.Ordinal) && k.Contains("-young")).ToList())
        {
            double w = f[k]; f[k] = w * (1 - jung); foreach (var (wie, teil) in new[] { ("-child", jung * (1 - klein)), ("-baby", jung * klein) }) { string neu = k.Replace("-young", wie).Replace("maxmuscle", "averagemuscle"); f[neu] = f.GetValueOrDefault(neu) + w * teil; }
        }
    }

    /// <summary>Der Grundkopf nach Geschlecht und Herkunft, wie mk() in leute.py.</summary>
    private Dictionary<string, double> Grundform(bool frau, Dictionary<string, double> herkunft, double mager)
    {
        string g = frau ? "female" : "male"; const string m = "macrodetails/"; var w = new Dictionary<string, double>(StringComparer.Ordinal); foreach (var (q, t) in herkunft) w[$"{m}{q}-{g}-young"] = t;
        double asien = herkunft.GetValueOrDefault("asian"), afrika = herkunft.GetValueOrDefault("african"); w[$"{m}universal-{g}-young-averagemuscle-minweight"] = mager; w[$"{m}universal-{g}-young-averagemuscle-averageweight"] = 1 - mager;
        if (!frau)
        {
            foreach (string q in new[] { "minweight", "averageweight" }) { string k = $"{m}universal-male-young-averagemuscle-{q}"; w[$"{m}universal-male-young-maxmuscle-{q}"] = w[k] * .55; w[k] *= .45; }
            foreach (var (k, v) in T.Kantig) w[k] = v * (1 - (k.Contains("brow") || k.Contains("nose") || k.Contains("bones") ? .55 * asien : 0) - (k.Contains("lip-volume") || k.Contains("nose") ? afrika : 0));
        }
        foreach (var (q, l) in T.Augen) foreach (var (k, v) in l) w[k] = w.GetValueOrDefault(k) + v * herkunft.GetValueOrDefault(q); return w;
    }

    private static double R(double x) => Math.Round(x, 3);
    private static JsonArray Liste(double[] x) => new(x.Select(q => (JsonNode)JsonValue.Create(R(q))!).ToArray());
    private JsonObject Zahlen(Dictionary<string, double> f) { var o = new JsonObject(); foreach (var (k, w) in f) if (Math.Abs(w) > .0005 && _regler!.Contains(k)) o[k] = R(w); return o; }
}
