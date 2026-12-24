using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>S2.4: die Angaben für den Zeichner, gleich wie verfahren/spiel/gesichter.py (P310, P314).</summary>
public sealed class GesichterProbe : IProbe
{
    public string Name => "gesichter";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Kletterer/gesichter_vergleich.py";
    public string Referenz => "gesichter_referenz.json";

    private static string H(List<string> zeilen) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", zeilen))));

    private static string Kanon(JsonNode? x)
    {
        if (x is null) return "n";
        if (x is JsonObject o) return "{" + string.Join(";", o.Select(p => p.Key).OrderBy(k => k, StringComparer.Ordinal).Select(k => k + "=" + Kanon(o[k]))) + "}";
        if (x is JsonArray a) return "[" + string.Join(";", a.Select(Kanon)) + "]";
        var v = JsonDocument.Parse(x.ToJsonString()).RootElement;
        return v.ValueKind switch
        {
            JsonValueKind.True => "t",
            JsonValueKind.False => "f",
            JsonValueKind.Number => v.GetDouble().ToString("F9", CultureInfo.InvariantCulture),
            _ => v.GetString()!,
        };
    }

    public JsonObject Lauf(bool voll)
    {
        JsonDocument Lies(string n) => JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Ort.Wurzel(), "daten", n + ".json")));
        using var namen = Lies("namen");
        using var daten = Lies("gesichter");
        var g = new Gesichter(daten.RootElement, namen.RootElement, new Namen(namen.RootElement));

        var listen = namen.RootElement.GetProperty("listen").EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToList();
        var miene = daten.RootElement.GetProperty("miene");
        var codes = new[] { "laechelt", "grimmig", "skeptisch" }.SelectMany(m => miene.GetProperty(m).EnumerateArray().Select(x => x.GetString()!))
            .Append("COLD_RESISTANT").Append("ADVENTUROUS").Distinct().OrderBy(c => c, StringComparer.Ordinal).ToList();

        var bilder = new List<string>();
        var mienen = new List<string>();
        var erste = new JsonArray();
        for (int i = 0; i < 3000; i++)
        {
            var eig = Enumerable.Range(0, i % 5).Select(j => codes[(i * 7 + j * 5) % codes.Count]).ToList();
            var a = g.Aussehen(i * 1009 + 3, 1915 + i % 90, 1960 + i * 3 % 75, listen[i % listen.Count], i % 4 == 1, eig);
            bilder.Add(Kanon(a));
            if (i < 3) erste.Add(a["haarton"]!.DeepClone());
            mienen.Add(g.Miene(i, eig, 1960 + i % 6 * 10));
        }
        var unterwegs = new List<string>();
        foreach (var bart in new[] { null, "stoppeln", "schnauz_schmal", "schnauz_normal", "schnauz_fett", "kurz", "vollbart" })
            foreach (int tage in new[] { 0, 1, 3, 4, 13, 14, 39, 40, 200 })
                foreach (var (frau, alter) in new[] { (false, 30), (false, 16), (true, 30) })
                    unterwegs.Add(g.BartJetzt(bart, tage, frau, alter) ?? "n");
        for (int k = 0; k < 400; k++)
        {
            var (haar, wirr) = g.HaarJetzt(k % 13 * 0.09, 0.04 + k % 7 * 0.01, k);
            unterwegs.Add(Kanon(new JsonArray(haar, wirr)));
        }
        var jetzt = new List<string>();
        foreach (int energie in new[] { 0, 29, 30, 100 })
            foreach (int verfassung in new[] { 0, 39, 40, 100 })
                foreach (bool schwer in new[] { false, true })
                    foreach (int? tage in new int?[] { null, 0, 7, 8 })
                        jetzt.Add(Gesichter.MieneJetzt("grimmig", new Befinden(0, energie, verfassung, schwer, tage)));

        var e = new JsonObject
        {
            ["bilder"] = H(bilder), ["mienen"] = H(mienen), ["unterwegs"] = H(unterwegs), ["jetzt"] = H(jetzt),
            ["anzahl"] = bilder.Count + unterwegs.Count + jetzt.Count,
        };
        if (voll) e["erste"] = erste;
        return e;
    }
}
