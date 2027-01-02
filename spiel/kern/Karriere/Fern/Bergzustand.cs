using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>Eine Route oder Linie, die in dieser Welt zum ersten Mal jemand geklettert ist.</summary>
/// <param name="Name">So hat sie der Erste genannt.</param>
public sealed record Erstbegehung(string Route, string Ziel, string Name, DateOnly Tag, int[] Leute, string Wer);

/// <summary>
/// Was sich an einer Karte in dieser Welt geändert hat (P345, Zustandsblatt P2). Steht im Spielstand, aber nur das, was vom Blatt abweicht. Schnee und Wetter kommen vom Tag und stehen hier nicht.
/// Solange dort jemand rechnet, hält der <see cref="Bergzustand"/> Haken, Seile und Spur mit den Feldnummern der Karte bereit, damit ein neues Blatt nach einem Update nichts durcheinanderbringt.
/// </summary>
internal sealed class Bergzustand
{
    public SortedDictionary<string, Erstbegehung> Begangen { get; } = new(StringComparer.Ordinal);
    /// <summary>Die Stücke der Routen, die es auf der Karte noch nicht gab, jedes ein kleines Blatt.</summary>
    public List<byte[]> Stuecke { get; } = new();
    /// <summary>Haken, die in dieser Welt dazukamen, wie im Spielstand des Kerns.</summary>
    public JsonObject? Haken; public JsonObject? Seile;
    /// <summary>Bis zu diesem Tag ist nachgeholt, was Lawinen und Steine von den Seilen weggerissen haben.</summary>
    public int SeileBis;
    /// <summary>Verlassene Lager von Expeditionen, die der Spieler finden kann. Ferne Teams benutzen fremde Lager nur, wenn es mit der großen Expedition ausgemacht ist (P235). ANNAHME</summary>
    public JsonArray? Lager;
    public (int Feld, int Minute)[] Spur = Array.Empty<(int, int)>();
    /// <summary>Felder, in denen Bohrhaken für ein Bett in der Wand stecken (P123).</summary>
    public int[] Staende = Array.Empty<int>();
    public bool Leer => Staende.Length == 0 && Begangen.Count == 0 && Stuecke.Count == 0 && Haken is null && Seile is null && Lager is null && Spur.Length == 0;

    public JsonObject Speichern()
    {
        var o = new JsonObject();
        if (Begangen.Count > 0) o["begangen"] = new JsonArray(Begangen.Values.Select(b => (JsonNode?)new JsonArray(b.Route, b.Ziel, b.Name, b.Tag.DayNumber, new JsonArray(b.Leute.Select(l => (JsonNode?)l).ToArray()), b.Wer)).ToArray());
        if (Stuecke.Count > 0) o["stuecke"] = new JsonArray(Stuecke.Select(s => (JsonNode?)Convert.ToBase64String(s)).ToArray());
        if (Haken is not null) o["haken"] = Haken.DeepClone(); if (Seile is not null) { o["seile"] = Seile.DeepClone(); if (SeileBis > 0) o["seile_bis"] = SeileBis; } if (Lager is not null) o["lager"] = Lager.DeepClone();
        if (Spur.Length > 0) o["spur"] = Zahlen(Spur.OrderBy(s => s.Feld).SelectMany(s => new[] { s.Feld, s.Minute })); if (Staende.Length > 0) o["staende"] = Zahlen(Staende); return o;
    }
    public static Bergzustand Laden(JsonObject o)
    {
        var z = new Bergzustand();
        foreach (var n in o["begangen"]?.AsArray() ?? new JsonArray()) { var b = new Erstbegehung(n![0]!.GetValue<string>(), n[1]!.GetValue<string>(), n[2]!.GetValue<string>(), DateOnly.FromDayNumber(n[3]!.GetValue<int>()), n[4]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(), n[5]!.GetValue<string>()); z.Begangen[b.Route] = b; }
        foreach (var n in o["stuecke"]?.AsArray() ?? new JsonArray()) z.Stuecke.Add(Convert.FromBase64String(n!.GetValue<string>()));
        z.Haken = o["haken"]?.DeepClone().AsObject(); z.Seile = o["seile"]?.DeepClone().AsObject(); z.SeileBis = o["seile_bis"]?.GetValue<int>() ?? 0; z.Lager = o["lager"]?.DeepClone().AsArray();
        if (o["spur"] is JsonArray s) z.Spur = Paare(s).ToArray(); if (o["staende"] is JsonArray st) z.Staende = st.Select(x => x!.GetValue<int>()).ToArray(); return z;
    }
    internal static JsonArray Zahlen(IEnumerable<int> x) => new(x.Select(i => (JsonNode?)JsonValue.Create(i)).ToArray());
    internal static IEnumerable<(int, int)> Paare(JsonArray a) { for (int i = 0; i + 1 < a.Count; i += 2) yield return (a[i]!.GetValue<int>(), a[i + 1]!.GetValue<int>()); }

    // ---- Feldnummern umrechnen, zwischen Blatt und Karte ---------------------------------------------------------------------------------------

    /// <summary>Haken stehen je Linie da, Felder nennt nur eine Linie, die es als Route nicht gibt. Kennt die andere Seite eines der Felder nicht, fällt diese Linie weg.</summary>
    internal static JsonObject? HakenUm(JsonObject? o, Func<int, int> um)
    {
        if (o is null) return null; var k = o.DeepClone().AsObject(); if (k["neu"] is not JsonObject neu) return k;
        foreach (var (id, l) in neu.ToArray()) { bool gut = true; foreach (var g in l!.AsArray()) { int f = um(g![0]!.GetValue<int>()); if (f < 0) { gut = false; break; } g[0] = f; } if (!gut) { neu.Remove(id); (k["linien"] as JsonObject)?.Remove(id); } } return k;
    }
    internal static JsonObject? SeileUm(JsonObject? o, Func<int, int> um)
    {
        if (o is null) return null; var k = o.DeepClone().AsObject(); var weg = new HashSet<int>();
        foreach (var (name, stelle) in new[] { ("stuecke", 1), ("felder", 0) }) { var alt = k[name]!.AsArray(); var neu = new JsonArray(); foreach (var e in alt.ToArray()) { int f = um(e![stelle]!.GetValue<int>()); if (f < 0) { if (stelle == 1) weg.Add(e[0]!.GetValue<int>()); continue; } var x = e.DeepClone(); x[stelle] = f; neu.Add(x); } k[name] = neu; }
        // Ein Feld nennt die Stücke, die dort hängen. Fehlt eines, hängt dort nichts mehr
        if (weg.Count > 0) { var gut = new JsonArray(); foreach (var e in k["felder"]!.AsArray()) if (!e!.AsArray().Skip(1).Any(n => weg.Contains(n!.GetValue<int>()))) gut.Add(e.DeepClone()); k["felder"] = gut; }
        return k["stuecke"]!.AsArray().Count == 0 ? null : k;
    }

    // ---- Was eine Expedition dalässt ------------------------------------------------------------------------------------------------------------------

    /// <summary>Haken, die zwischen zwei Ständen dazukamen. Je Linie und Jahrzehnt steht die Zahl.</summary>
    internal static JsonObject? HakenDazu(JsonObject vorher, JsonObject nachher) => Haken2(nachher, vorher, (n, v) => n - v);
    internal static JsonObject? HakenPlus(JsonObject? a, JsonObject? b) { if (a is null) return b?.DeepClone().AsObject(); if (b is null) return a; var m = Haken2(a, b, (x, y) => x + y) ?? a; foreach (var (id, l) in b["linien"]!.AsObject()) if (m["linien"]![id] is null) m["linien"]![id] = l!.DeepClone(); return m; }
    private static JsonObject? Haken2(JsonObject a, JsonObject b, Func<double, double, double> um)
    {
        var aus = new JsonObject(); var lb = b["linien"]!.AsObject();
        foreach (var (id, l) in a["linien"]!.AsObject())
        {
            if (a["neu"]?[id] is not null) continue; var je = new SortedDictionary<int, double[]>(); double[] W(JsonNode n) => new[] { n[1]!.GetValue<double>(), n[2]!.GetValue<double>(), n.AsArray().Count > 3 ? n[3]!.GetValue<double>() : 0 }; foreach (var d in l!.AsArray()) je[d![0]!.GetValue<int>()] = W(d);
            foreach (var d in lb[id]?.AsArray() ?? new JsonArray()) { int zehn = d![0]!.GetValue<int>(); var y = W(d); var x = je.GetValueOrDefault(zehn) ?? new double[3]; je[zehn] = x.Select((v, i) => um(v, y[i])).ToArray(); }
            var neu = new JsonArray(); foreach (var (zehn, x) in je) if (x.Any(v => v > 1e-9)) neu.Add(x[2] > 0 ? new JsonArray(zehn, x[0], x[1], x[2]) : new JsonArray(zehn, x[0], x[1])); if (neu.Count > 0) aus[id] = neu;
        }
        return aus.Count == 0 ? null : new JsonObject { ["seit"] = a["seit"]!.DeepClone(), ["linien"] = aus, ["neu"] = new JsonObject() };
    }
    /// <summary>Die Lager, die noch stehen. Sie gehören keiner laufenden Tour mehr, der Besitzer ist die Fahrt als negative Zahl.</summary>
    internal static JsonArray? LagerUm(JsonNode? liste, Func<int, int> um, int? fahrt, int abTag)
    {
        var aus = new JsonArray(); foreach (var e in liste?.AsArray() ?? new JsonArray()) { if (e!["weg"] is not null || e["zelte"] is null && e["vorrat"] is null || e["zuletzt"]!.GetValue<int>() < abTag) continue; int f = um(e["feld"]!.GetValue<int>()); if (f < 0) continue; var x = e.DeepClone().AsObject(); x["feld"] = f; x["vorbei"] = true; x.Remove("leute"); x.Remove("ueberleben"); if (fahrt is int nr) x["wem"] = -1000 - nr; aus.Add(x); }
        for (int i = 0; i < aus.Count; i++) aus[i]!["nr"] = i + 1; return aus.Count == 0 ? null : aus;
    }
    internal static JsonArray? LagerPlus(JsonArray? a, JsonArray? b, int abTag) => LagerUm(new JsonArray((a ?? new()).Concat(b ?? new()).Select(e => e!.DeepClone()).ToArray()), f => f, null, abTag);
    /// <summary>Nur die Stücke Seil ab dieser Nummer.</summary>
    internal static JsonObject? SeileAb(JsonObject seile, int ab)
    {
        var k = seile.DeepClone().AsObject(); var st = new JsonArray(); foreach (var e in k["stuecke"]!.AsArray()) if (e![0]!.GetValue<int>() >= ab) st.Add(e.DeepClone()); if (st.Count == 0) return null;
        var fe = new JsonArray(); foreach (var e in k["felder"]!.AsArray()) if (e!.AsArray().Skip(1).All(n => n!.GetValue<int>() >= ab)) fe.Add(e.DeepClone()); (k["stuecke"], k["felder"]) = (st, fe); return k;
    }
    /// <summary>Legt neue Seile zu denen, die schon hängen. Am selben Feld gilt das neue. Was älter als so viele Tage ist, trägt niemanden mehr und fällt weg.</summary>
    internal static JsonObject? SeilePlus(JsonObject? alt, JsonObject? neu, int abTag)
    {
        var st = new JsonArray(); var fe = new JsonArray(); int naechste = 0; var schon = new HashSet<int>();
        foreach (var k in new[] { neu, alt })
        {
            if (k is null) continue; int um = naechste, hoch = -1; var da = new HashSet<int>();
            foreach (var e in k["felder"]!.AsArray()) { int f = e![0]!.GetValue<int>(); var teile = e.AsArray().Skip(1).Select(n => n!.GetValue<int>()).ToArray(); if (schon.Contains(f)) continue; if (teile.Any(t => k["stuecke"]!.AsArray().FirstOrDefault(s => s![0]!.GetValue<int>() == t) is not { } s || s[2]!.GetValue<int>() < abTag)) continue; schon.Add(f); da.UnionWith(teile); fe.Add(new JsonArray(teile.Select(t => t + um).Prepend(f).Select(i => (JsonNode?)i).ToArray())); }
            foreach (var e in k["stuecke"]!.AsArray()) { int nr = e![0]!.GetValue<int>(); if (!da.Contains(nr)) continue; var x = e.DeepClone(); x[0] = nr + um; st.Add(x); hoch = Math.Max(hoch, nr + um); } naechste = Math.Max(naechste, hoch + 1);
        }
        return st.Count == 0 ? null : new JsonObject { ["naechste"] = naechste, ["stuecke"] = st, ["felder"] = fe };
    }
}
