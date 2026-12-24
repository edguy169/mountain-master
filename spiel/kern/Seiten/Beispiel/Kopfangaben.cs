using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Beispiel;

/// <summary>
/// Macht aus dem gewählten Aussehen die Angaben für den Zeichner (Form, Haare, Haut, Kleidung). Übertragen aus oberflaeche/gesichter/live/seite.js.
/// Nur für die Beispielwerte, S2.4 löst es ab.
/// </summary>
internal sealed class Kopfangaben
{
    private static readonly Dictionary<string, double> Haartoene = new() { ["BLACK"] = .012, ["DARK_BROWN"] = .03, ["BROWN"] = .07, ["LIGHT_BROWN"] = .15, ["BLOND"] = .32, ["RED"] = .12 };
    private static readonly double[] Kraushaar = { .07, .30, .16, .07, .05, .10 };
    private static readonly double[][] Helme = { new[] { .5, .5, .5 }, new[] { .70, .12, .04 }, new[] { .75, .55, .05 }, new[] { .05, .25, .55 } };

    private readonly Vorgaben _v;
    private GesichterVorgaben? _gesichter;
    private GesichterVorgaben _g => _gesichter ??= Vorgabedatei.Lies<GesichterVorgaben>("gesichter_beispiel.json");
    private readonly Dictionary<string, JsonObject> _fertig = new();

    public Kopfangaben(Vorgaben v) => _v = v;

    /// <summary>Liest die Formen beim Start, damit es kein Klick tun muss.</summary>
    public void Bereite() => _ = _g;

    public static int Jahrzehnt(int jahr) => Math.Clamp(jahr / 10 * 10, 1960, 2010);

    /// <param name="frisur">Form der Frisur aus daten/gesichter.json, leer wenn die Daten fehlen.</param>
    public JsonObject Kopf(Person p, int jahr, JsonElement? frisur)
    {
        string id = JsonSerializer.Serialize(new object[] { p.Aussehen, p.Frau, p.Alter, p.Farbe, Jahrzehnt(jahr), jahr < 1990 });
        if (_fertig.TryGetValue(id, out var da)) return (JsonObject)da.DeepClone();
        var angaben = Angaben(p, jahr, frisur, out double ton);
        var o = new JsonObject
        {
            ["schluessel"] = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(angaben.ToJsonString() + p.Farbe)))[..16],
            ["angaben"] = angaben,
            ["ton"] = ton,
            ["farbe"] = p.Farbe,
        };
        if (_fertig.Count > 200) _fertig.Clear();
        _fertig[id] = o;
        return (JsonObject)o.DeepClone();
    }

    private JsonObject Angaben(Person p, int jahr, JsonElement? frisur, out double ton)
    {
        var a = p.Aussehen;
        string typ = _v.Typen[a.Typ].Id;
        var t = _g.Typen[typ];
        ton = t.Ton;
        double al = p.Alter, alt = Math.Clamp((al - 24) / 54, 0, 1);
        int s = a.Gesicht * 7 + a.Typ * 31 + 3, jz = Jahrzehnt(jahr);

        var f = new Dictionary<string, double>(StringComparer.Ordinal);
        double[] roh = _g.Gesichter[typ + (p.Frau ? "1" : "0")][a.Gesicht];
        for (int i = 0; i < roh.Length; i += 2) f[_g.Regler[(int)roh[i]]] = roh[i + 1];
        foreach (string k in f.Keys.Where(k => k.StartsWith("macro", StringComparison.Ordinal) && k.Contains("-young")).ToList())
        {
            f[k.Replace("-young", "-old")] = f[k] * alt;
            f[k] *= 1 - alt;
        }
        foreach (var (k, w) in _g.Miene[a.Miene]) f[k] = w;
        if (alt > 0)
        {
            void Plus(string k, double w) => f[k] = f.GetValueOrDefault(k) + w * alt;
            foreach (string q in new[] { "l", "r" })
            {
                Plus($"eyes/{q}-eye-bag-incr", .9); Plus($"eyes/{q}-eye-bag-height-incr", .3); Plus($"eyes/{q}-eye-height2-decr", .35);
                Plus($"cheek/{q}-cheek-volume-decr", .55); Plus($"cheek/{q}-cheek-trans-down", .5); Plus($"ears/{q}-ear-scale-incr", .35);
            }
            Plus("mouth/mouth-laugh-lines-in", .8); Plus("mouth/mouth-angles-down", .45); Plus("mouth/mouth-upperlip-volume-decr", .5); Plus("nose/nose-scale-vert-incr", .25); Plus("head/head-age-incr", .6);
        }

        string farbe = _v.Haarfarben[a.Haarfarbe].Id;
        double h0 = Haartoene[farbe], w0 = Math.Clamp((al - 40) / 26, 0, 1), h = h0 + (.36 - h0) * w0;
        double[] haar = (farbe == "RED" ? new[] { 2.6, .75, .25 } : h > .015 ? new[] { 1.35, .85, .5 } : new[] { 1.0, 1, 1 }).Select(q => h * (q * (1 - w0) + w0)).ToArray();
        var jacken = _g.Jacken[jz.ToString()];

        var o = new JsonObject
        {
            ["seed"] = s, ["form"] = Zahlen(f), ["frau"] = p.Frau, ["haut"] = Liste(t.Haut), ["haarton"] = Liste(haar),
            ["bartton"] = Liste(t.Kraus ? haar.Select(q => h0 + (q - h0) * .22).ToArray() : haar),
            ["ansatz"] = R(p.Frau ? .04 * alt : new[] { .06, .16, .30, .22, .10 }[s % 5] * Math.Min(1, alt * 1.3)),
            ["kahl"] = R(p.Frau ? 0 : new[] { 0, 0, 0, .95, .6 }[s % 5] * Math.Clamp((al - 30) / 28, 0, 1)),
            ["furchen"] = Math.Round(Math.Clamp((al - 24) / 52, 0, 1) * 50) / 50,
            ["dreh"] = 17, ["licht"] = new JsonObject { ["himmel"] = .24, ["sonne"] = 7, ["von"] = new JsonArray(-36, 38) },
            ["kragen"] = "roll", ["jacke"] = Liste(jacken[s % jacken.Count]), ["pulli"] = Liste(jacken[(s + 1) % jacken.Count]), ["hutton"] = Liste(jacken[(s + 2) % jacken.Count]),
            ["iris"] = typ == "europa" ? new[] { .05, .08, .2 }[a.Gesicht % 3] : new JsonArray(.035, .018, .01),
            ["dichte"] = 15000,
        };
        if (frisur is JsonElement fr) foreach (var x in fr.EnumerateObject()) o[x.Name] = JsonNode.Parse(x.Value.GetRawText());
        if (!p.Frau) Lege(o, _v.Baerte[a.Bart].Angaben);
        Lege(o, _v.Brillen[a.Brille].Angaben);
        Lege(o, _v.Kopf[a.Kopf].Angaben);
        if (a.DunkleBrille) o["brille"] = "auf";
        if (t.Kraus)
        {
            double laenge = frisur?.TryGetProperty("haar", out var hl) == true ? hl.GetDouble() : .3;
            o["kraus"] = true; o["dichte"] = 30000; o["zurueck"] = 0;
            o["haar"] = R(Kraushaar[(jz - 1960) / 10] * (laenge > .5 ? 1.5 : laenge < .2 ? .7 : 1.1));
        }
        if (o["kopfbedeckung"]?.GetValue<string>() is string kb)
        {
            if (kb == "helm") { o["helmart"] = jahr < 1990 ? "schale" : "modern"; o["hutton"] = Liste(Helme[s % 4]); }
            if (kb is not ("muetze" or "stirnband")) o["kragen"] = "jacke";
        }
        return o;
    }

    private static void Lege(JsonObject o, Dictionary<string, JsonElement> mehr)
    {
        foreach (var (k, w) in mehr) o[k] = JsonNode.Parse(w.GetRawText());
    }

    private static double R(double x) => Math.Round(x, 3);
    private static JsonArray Liste(double[] x) => new(x.Select(q => (JsonNode)JsonValue.Create(R(q))!).ToArray());
    private static JsonObject Zahlen(Dictionary<string, double> f)
    {
        var o = new JsonObject();
        foreach (var (k, w) in f) if (Math.Abs(w) > .0005) o[k] = R(w);
        return o;
    }
}
