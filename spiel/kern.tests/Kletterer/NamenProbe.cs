using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>S2.2: Namen, gleich wie verfahren/spiel/namen.py (P310).</summary>
public sealed class NamenProbe : IProbe
{
    private static readonly string[] Echte = { "Reinhold Messner", "Hermann Buhl", "Edmund Hillary", "Toni Kurz", "Toni Berger", "Wanda Rutkiewicz", "Jerzy Kukuczka", "Peter Habeler", "Müller Jürgen", "Šime Žagar" };

    public string Name => "namen";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Kletterer/namen_vergleich.py";
    public string Referenz => "namen_referenz.json";

    private static string H(List<string> zeilen) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", zeilen))));

    public JsonObject Lauf(bool voll)
    {
        using var daten = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Ort.Wurzel(), "daten", "namen.json")));
        var p = new Namen(daten.RootElement);
        var anteile = new List<string>();
        var kulturen = new List<string>();
        var namen = new List<string>();
        var erste = new JsonArray();
        var vergeben = new HashSet<string>(StringComparer.Ordinal);
        long z = 0;
        foreach (var land in p.Laender)
        {
            foreach (var ort in p.Orte(land))
            {
                foreach (int jahr in new[] { 1963, 1975, 1993, 2020 })
                {
                    var a = p.Anteile(land, ort, jahr);
                    anteile.Add($"{land}|{ort}|{jahr}|" + string.Join(",", a.Keys.OrderBy(k => k, StringComparer.Ordinal).Select(k => $"{k}={(long)Math.Floor(a[k] * 1000000 + 0.5)}")));
                }
                for (int i = 0; i < 30; i++)
                {
                    z++;
                    int geboren = 1925 + (i * 3) % 70;
                    string k = p.Kultur(z, land, ort, geboren);
                    string n = p.Wuerfle(z, k, i % 6 == 5, geboren, land, vergeben.Contains).Ganz;
                    vergeben.Add(n);
                    kulturen.Add(k);
                    namen.Add(n);
                }
            }
            if (voll) foreach (var n in namen.TakeLast(3)) erste.Add((JsonNode)n);
        }
        for (int i = 0; i < 1200; i++)
        {
            string n = p.Wuerfle(100000 + i, "SHERPA", i % 5 == 0, 1945, "NEPALESE", vergeben.Contains).Ganz;
            vergeben.Add(n);
            namen.Add(n);
        }
        for (int i = 0; i < 300; i++) namen.Add(p.Wuerfle(200000 + i, "DEUTSCH", i % 2 == 0, 1970, "GERMAN", null, "Berger").Ganz);
        var echt = new JsonArray();
        foreach (var x in Echte) echt.Add((JsonNode)p.Echt(x));
        var erg = new JsonObject { ["anteile"] = H(anteile), ["kulturen"] = H(kulturen), ["namen"] = H(namen), ["anzahl"] = namen.Count, ["echt"] = echt };
        if (voll) erg["erste"] = erste;
        return erg;
    }
}
