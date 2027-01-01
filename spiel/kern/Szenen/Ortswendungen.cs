using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Wie ein Ort in einem Satz steht (TEXTWERTE Punkt 3, Merkliste 48). Die Wendungen stehen in daten/orte_am_berg.json, in beiden Sprachen.
/// Die beste vorhandene Stufe gewinnt: erstens der Name, wenn es für diesen Ort eine Wendung gibt und sie dort oder gleich daneben sind, zweitens die Geländeart, drittens die Höhe.
/// Je Ort reichen zwei Angaben, der Name mit seinem Artikel und das Wort für wo. Die sechs Formen setzt das Programm daraus zusammen, Ausnahmen stehen ausgeschrieben da.
/// </summary>
public sealed class Ortswendungen
{
    /// <summary>Die Formen: der Name selbst, der Name als Ziel einer Handlung (den), wo, wohin, von wo, darüber und darunter.</summary>
    public static readonly string[] Formen = { "name", "den", "wo", "wohin", "von_wo", "darueber", "darunter" };
    // Zu jeder Lücke, welcher Ort gemeint ist und welche Form
    private static readonly Dictionary<string, (string Wert, string Form)> Luecken = BaueLuecken();
    private static Dictionary<string, (string, string)> BaueLuecken()
    {
        var d = new Dictionary<string, (string, string)>(StringComparer.Ordinal); foreach (string f in Formen) { if (f != "name" && f != "den") d[f] = ("", f); d["hier_" + f] = ("", f); d["naechster_" + f] = ("naechster_ort", f); d["letzter_" + f] = ("letzter_ort", f); d["ziel_" + f] = ("ziel_ort", f); d["gegenueber_" + f] = ("gegenueber", f); d["wohin_ort_" + f] = ("wohin_ort", f); d["von_ort_" + f] = ("von_ort", f); }
        return d;
    }
    public static bool Ist(string luecke) => Luecken.ContainsKey(luecke);
    /// <summary>Welchen Wert diese Lücke braucht, leer, wenn es sie immer gibt, null, wenn sie nichts mit Orten zu tun hat.</summary>
    public static string? Lueckenwert(string luecke) => Luecken.TryGetValue(luecke, out var x) ? x.Wert : null;
    public static string Form(string luecke) => Luecken[luecke].Form;
    public static IEnumerable<string> AlleLuecken => Luecken.Keys;

    private sealed record Wendung(string Name, string Wo, bool Mehrzahl, IReadOnlyDictionary<string, string> Fest);
    private readonly Dictionary<string, (Wendung De, Wendung En)> _gelaende = new(StringComparer.Ordinal); private readonly Dictionary<(string Karte, string Name), (Wendung De, Wendung En)> _orte = new(); private readonly Dictionary<string, (string De, string En)> _mass = new(StringComparer.Ordinal);
    /// <summary>So viele Höhenmeter über oder unter einem Ort heißt es noch „über dem Sattel“. ANNAHME, nur für Texte.</summary>
    public double NahM { get; private set; } = 60;
    public IReadOnlyCollection<string> Gelaendearten => _gelaende.Keys; public IReadOnlyCollection<(string Karte, string Name)> Orte => _orte.Keys; public IReadOnlyDictionary<string, (string De, string En)> Masse => _mass;

    public Ortswendungen(JsonElement d)
    {
        static (Wendung, Wendung) Beide(JsonElement e) => (Lies(e.GetProperty("de")), Lies(e.GetProperty("en")));
        static Wendung Lies(JsonElement e) => new(e.GetProperty("name").GetString()!, e.GetProperty("wo").GetString()!, e.TryGetProperty("mehrzahl", out var m) && m.GetBoolean(), Formen.Where(f => f is not ("name" or "wo") && e.TryGetProperty(f, out _) || f == "wo" && e.TryGetProperty("wo_ganz", out _)).ToDictionary(f => f, f => e.GetProperty(f == "wo" ? "wo_ganz" : f).GetString()!, StringComparer.Ordinal));
        NahM = d.GetProperty("nah_m").GetDouble(); foreach (var g in d.GetProperty("gelaende").EnumerateObject()) _gelaende[g.Name] = Beide(g.Value); foreach (var k in d.GetProperty("orte").EnumerateObject()) foreach (var o in k.Value.EnumerateObject()) _orte[(k.Name, o.Name)] = Beide(o.Value);
        foreach (var g in d.GetProperty("gemessen").EnumerateObject()) _mass[g.Name] = (g.Value.GetProperty("de").GetString()!, g.Value.GetProperty("en").GetString()!);
    }
    public bool Kennt(string karte, string name) => _orte.ContainsKey((karte, name));
    public string? Ort(string karte, string name, string form, bool englisch) => _orte.TryGetValue((karte, name), out var w) ? Setze(englisch ? w.En : w.De, form, englisch) : null;
    public string? Gelaende(string? baustein, string form, bool englisch) => baustein is not null && _gelaende.TryGetValue(baustein, out var w) ? Setze(englisch ? w.En : w.De, form, englisch) : null;
    /// <summary>Etwas Gemessenes: hoehe, darueber, darunter, weiter_oben, weiter_unten, gegenueber.</summary>
    public string Mass(string was, string wert, bool englisch) { var (de, en) = _mass[was]; return (englisch ? en : de).Replace("{wert}", wert, StringComparison.Ordinal); }

    private static string Setze(Wendung w, string form, bool englisch)
    {
        if (w.Fest.TryGetValue(form, out string? fest)) return fest; if (form == "name") return w.Name;
        if (englisch) return form switch { "den" => w.Name, "wo" => w.Wo + " " + w.Name, "wohin" => "to " + w.Name, "von_wo" => "from " + w.Name, "darueber" => "above " + w.Name, _ => "below " + w.Name };
        return form switch { "den" => Fall(w, false), "wo" => Mit(w.Wo, Fall(w, true)), "wohin" => Mit("zu", Fall(w, true)), "von_wo" => Mit("von", Fall(w, true)), "darueber" => "über " + Fall(w, true), _ => "unter " + Fall(w, true) };
    }
    /// <summary>Für einen Ort ohne eigene Wendung, etwa ein Lager oder einen Gipfel. Ohne Artikel bleibt der Name, wie er ist.</summary>
    internal static string Frei(string name, string wo, string form, bool englisch) => Setze(new(name, wo, name.StartsWith("die Grandes", StringComparison.Ordinal), new Dictionary<string, string>()), form, englisch);
    /// <summary>„der Große Turm“ wird zu „dem Großen Turm“ oder „den Großen Turm“. Ohne Artikel bleibt der Name, wie er ist.</summary>
    private static string Fall(Wendung w, bool dativ)
    {
        int i = w.Name.IndexOf(' '); string artikel = i < 0 ? "" : w.Name[..i], rest = i < 0 ? w.Name : w.Name[(i + 1)..]; if (artikel is not ("der" or "die" or "das")) return w.Name;
        string neu = w.Mehrzahl ? dativ ? "den" : "die" : artikel switch { "die" => dativ ? "der" : "die", "der" => dativ ? "dem" : "den", _ => dativ ? "dem" : "das" };
        // Steht vor dem Hauptwort noch eine Eigenschaft, beugt sie sich mit: Große, Zweite, Kleine
        int j = rest.IndexOf(' '); if (j > 1 && rest[j - 1] == 'e' && (dativ || artikel == "der")) rest = rest[..j] + "n" + rest[j..]; return neu + " " + rest;
    }
    private static string Mit(string wort, string was) => (wort, was.Split(' ')[0]) switch { ("an", "dem") => "am" + was[3..], ("in", "dem") => "im" + was[3..], ("zu", "dem") => "zum" + was[3..], ("zu", "der") => "zur" + was[3..], ("von", "dem") => "vom" + was[3..], _ => wort + " " + was };
}
