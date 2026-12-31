using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace MountainMaster.Tests.Karriere.Expeditionen;
/// <summary>Sucht den ersten Tag, an dem eine Welt nach dem Laden anders weitergeht, und nennt, was anders ist. Nur mit MM_ZWILLING.</summary>
public static class Zwilling
{
    private static string Ohne(Karrierewelt k) { var n = JsonNode.Parse(Weltprobe.Stand(k))!.AsObject(); n.Remove("halte"); var o = new System.Text.Json.JsonSerializerOptions { IncludeFields = true, ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles }; var l = new JsonArray(); foreach (var p in k.Bestand.Alle) l.Add(JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(p.Kletterer, o))); n["leute_echt"] = l; n["wuerfel_kern"] = System.Text.Json.JsonSerializer.Serialize(k.Heute); return n.ToJsonString(); }
    [Pruefung]
    public static void Erster_Unterschied()
    {
        if (Environment.GetEnvironmentVariable("MM_ZWILLING") is null) throw new PruefungFaelltAus("nur zum Suchen");
        var t = typeof(MountainMaster.Tests.Karriere.Planung.PlanungTests); var ms = t.GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var m = ms.First(x => x.Name == "MitSpieler"); var a = (Karrierewelt)m.Invoke(null, m.GetParameters().Select((p, i) => i == 0 ? (object?)80 : p.DefaultValue).ToArray())!; var b = (Karrierewelt)m.Invoke(null, m.GetParameters().Select((p, i) => i == 0 ? (object?)80 : p.DefaultValue).ToArray())!; var fragen = MountainMaster.Tests.Karriere.Fix11.WeiterspielenTests.MitFragen;
        for (var bis = new DateOnly(1963, 2, 1); bis < new DateOnly(1964, 7, 1); bis = bis.AddMonths(1))
        {
            while (a.Heute < bis) { var ziel = a.Heute.AddDays(1); while (a.Heute < ziel) a.Weiter(1); while (b.Heute < ziel) b.Weiter(1); string x = Ohne(a), y = Ohne(b); if (x != y) { int n = 0; void W(JsonNode? p, JsonNode? q, string w) { if (n > 14) return; if (p is JsonObject o && q is JsonObject r) foreach (string k in o.Select(z => z.Key).Union(r.Select(z => z.Key))) W(o[k], r[k], w + "/" + k); else if (p is JsonArray c && q is JsonArray d) { if (c.Count != d.Count) { Console.WriteLine($"  {w} Länge {c.Count} {d.Count}"); n++; } for (int i = 0; i < Math.Min(c.Count, d.Count); i++) W(c[i], d[i], w + "[" + i + "]"); } else if (p?.ToJsonString() != q?.ToJsonString()) { Console.WriteLine($"  {w}: {p?.ToJsonString()} | {q?.ToJsonString()}"); n++; } } Console.WriteLine("  am " + a.Heute); W(JsonNode.Parse(x), JsonNode.Parse(y), ""); Console.WriteLine("  A " + JsonNode.Parse(x)!["themen"]!["fern"]!["fahrten"]!.AsArray()[1]!.ToJsonString()); Console.WriteLine("  B " + JsonNode.Parse(y)!["themen"]!["fern"]!["fahrten"]!.AsArray()[1]!.ToJsonString()); foreach (var f in a.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.AmBerg)) Console.WriteLine($"  {f.Nr} {f.Ziel} {f.Route} {f.Abreise} {f.BergAb} {f.BergBis} {string.Join(",", f.Leute)} {f.Art} von {f.Von} Beben {a.Expeditionen.Bebenschluss(f)} {b.Expeditionen.Bebenschluss(f)}"); return; } }
            if (bis.Month % 2 == 0) b = Weltprobe.NeuGeladen(b, fragen); foreach (var k in new[] { a, b }) foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.Vorschlag);
        }
        Console.WriteLine("  kein Unterschied");
    }
}
