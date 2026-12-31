using System.Text.Json.Nodes;

namespace Red5;

public static class Vergleich
{
    /// <summary>Merkhilfen, die nach dem Laden später gefüllt werden (so nimmt es auch der Zufallslauf heraus).</summary>
    public static string Stand(string s)
    {
        var o = JsonNode.Parse(s); Weg(o); return o.ToJsonString();
    }
    // Packliste vor dem Losgehen wird bei Bedarf neu gepackt (nach dem Laden sofort, sonst erst beim nächsten Schritt), die Tourkennung ist jedes Mal neu
    static void Weg(JsonNode n)
    {
        if (n is JsonObject o) { if (o.ContainsKey("GepacktFuer")) { o.Remove("Packliste"); o.Remove("GepacktFuer"); o.Remove("Naechte"); } o.Remove("tourkennung"); o.Remove("schlafplatz"); foreach (var x in o.ToList()) Weg(x.Value); }
        else if (n is JsonArray a) foreach (var x in a) Weg(x);
    }
    public static string Json(string a, string b)
    {
        static (string, JsonNode) Teil(string s) { int i = s.IndexOfAny(new[] { '{', '[' }); return (s[..Math.Max(0, i)], JsonNode.Parse(s[Math.Max(0, i)..])); }
        try { var (pa, x) = Teil(a); var (pb, y) = Teil(b); if (pa != pb) return $"{pa} / {pb}"; var l = new List<string>(); Geh(x, y, "", l); return string.Join(" || ", l.Take(6)) + (l.Count > 6 ? $" (+{l.Count - 6})" : ""); }
        catch (Exception e) { return "nicht lesbar " + e.Message; }
    }
    public static void Geh(JsonNode a, JsonNode b, string pfad, List<string> l)
    {
        if (a is JsonObject x && b is JsonObject y) { foreach (var k in x.Select(p => p.Key).Union(y.Select(p => p.Key))) Geh(x.ContainsKey(k) ? x[k] : null, y.ContainsKey(k) ? y[k] : null, pfad + "." + k, l); return; }
        if (a is JsonArray u && b is JsonArray v) { if (u.Count != v.Count) l.Add($"{pfad}: Länge {u.Count}/{v.Count} [{Kurz(u)} / {Kurz(v)}]"); for (int i = 0; i < Math.Min(u.Count, v.Count); i++) Geh(u[i], v[i], $"{pfad}[{i}]", l); return; }
        string s = a?.ToJsonString() ?? "fehlt", t = b?.ToJsonString() ?? "fehlt"; if (s != t) l.Add($"{pfad}: {Kurz(s)} / {Kurz(t)}");
    }
    static string Kurz(object o) { var s = o is JsonNode n ? n.ToJsonString() : o.ToString(); return s.Length > 160 ? s[..160] + "…" : s; }
}
