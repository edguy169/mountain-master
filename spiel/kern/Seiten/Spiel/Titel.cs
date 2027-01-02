using System.Text.Json;
using System.Text.RegularExpressions;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>
/// Englische Titel für Routen und Orte der Karten, die selbst nur deutsche Namen haben. Übersetzt wird mit titel.json: zuerst feste Wendungen, dann Wort für Wort.
/// Eigennamen kennt die Liste nicht, sie bleiben stehen. Sobald daten/namen_am_berg.json oder die Karte einen Namen hat, gilt der.
/// </summary>
public static class Titel
{
    private sealed record Liste((Regex Was, string Wird)[] Wendungen, Dictionary<string, string> Woerter, (string Kopf, string Wird)[] Anfang, Dictionary<string, string> Ende, HashSet<string> Allein);
    private static readonly Lazy<Liste> L = new(Lies);
    private static readonly Dictionary<(string, bool), string> Schon = new();
    private static readonly Regex Wort = new(@"(-?)(\p{L}+)", RegexOptions.Compiled | RegexOptions.CultureInvariant), Leer = new(@"\s+", RegexOptions.Compiled);
    private static readonly Regex Doppelt = new(@"^(.+?): \1(?=$|\b)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    /// <summary>Eigennamen, die Wort für Wort falsch herauskommen (WM-NACHFIX, 5I N23).</summary>
    private static readonly (string, string)[] Eigennamen = { ("Beautiful Fleck", "Schöner Fleck"), ("High Torstein", "Hoher Torstein"), ("Straight Geiereck", "Gerades Geiereck") };
    private static readonly string[] Endungen = { "", "s", "es", "n", "en" };
    private static readonly HashSet<string> Himmel = new(StringComparer.Ordinal) { "Nord", "Süd", "Ost", "Nordwest", "Nordost", "Südwest", "Südost" };

    private static Liste Lies()
    {
        var asm = typeof(Titel).Assembly; using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith(".titel.json", StringComparison.Ordinal)))!; using var d = JsonDocument.Parse(s); var r = d.RootElement;
        Dictionary<string, string> D(string n) => r.GetProperty(n).EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal);
        return new(r.GetProperty("wendungen").EnumerateArray().Select(x => (new Regex(x[0].GetString()!, RegexOptions.CultureInvariant), x[1].GetString()!)).ToArray(), D("woerter"), D("anfang").Select(x => (x.Key, x.Value)).OrderByDescending(x => x.Key.Length).ToArray(), D("ende"), r.GetProperty("allein").EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal));
    }

    /// <param name="ort">Bei Orten und Bergen bleibt mehr stehen: Der Große Priel heißt auch auf Englisch so, nur „und“, „am“ oder Westgipfel werden übersetzt.</param>
    public static string Englisch(string name, bool ort = false)
    {
        lock (Schon) if (Schon.TryGetValue((name, ort), out var da)) return da;
        string t = name; if (!ort) foreach (var (was, wird) in L.Value.Wendungen) t = was.Replace(t, wird);
        t = Wort.Replace(t, m => Eins(m.Groups[2].Value, ort) is { } x ? (m.Groups[1].Length > 0 && char.IsUpper(x[0]) ? " " : m.Groups[1].Value) + x : m.Value); t = Leer.Replace(t, " ").Trim(' ', ','); if (t.Length > 0) t = char.ToUpperInvariant(t[0]) + t[1..];
        if (!ort) foreach (var (falsch, richtig) in Eigennamen) t = t.Replace(falsch, richtig, StringComparison.Ordinal);
        t = Doppelt.Replace(t, "$1");         // „Leichtester Weg: Normalweg“ wird nicht zu „Normal Route: Normal Route“ (FIX-14, Fund 59)
        lock (Schon) Schon[(name, ort)] = t; return t;
    }

    private static string? Eins(string wort, bool ort)
    {
        var l = L.Value; if (l.Woerter.TryGetValue(wort, out var x) && (!ort || char.IsLower(wort[0]) && wort is not ("des" or "die"))) return x; if (!ort && char.IsUpper(wort[0]) && Ende(wort.ToLowerInvariant()) is { } e && l.Allein.Contains(e)) return l.Ende[e];
        foreach (var (kopf, wird) in l.Anfang)
        {
            if (!wort.StartsWith(kopf, StringComparison.Ordinal)) continue; string rest = wort[kopf.Length..]; if (rest.Length == 0) return !ort && Himmel.Contains(kopf) ? wird : null;
            if ((Ende(rest) ?? (rest[0] == 's' ? Ende(rest[1..]) : null)) is { } y) return wird + " " + l.Ende[y];
        }
        return null;
    }
    private static string? Ende(string rest) { foreach (string s in Endungen) if (rest.Length > s.Length && rest.EndsWith(s, StringComparison.Ordinal) && rest[..^s.Length] is var x && L.Value.Ende.ContainsKey(x)) return x; return null; }
}
