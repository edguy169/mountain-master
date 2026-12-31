using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>S2.1: Talent, Körper, Charakter und Vorlieben würfeln, gleich wie verfahren/spiel/eigenschaften_probe.py (P206).</summary>
public sealed class EigenschaftenProbe : IProbe
{
    private const int N = 2000;

    public string Name => "eigenschaften";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Kletterer/eigenschaften_vergleich.py";
    public string Referenz => "eigenschaften_referenz.json";

    public JsonObject Lauf(bool voll)
    {
        using var verteilung = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Ort.Wurzel(), "daten", "eigenschaften_verteilung.json")));
        using var kuerzel = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Ort.Wurzel(), "daten", "kuerzel.json")));
        var e = new Eigenschaften(verteilung.RootElement, kuerzel.RootElement);
        var r = new Zufall(1);
        var gruppen = new JsonObject();
        var erste = new JsonArray();

        void Gruppe(string name, string region, Schwerpunkt? talent, bool bigWall)
        {
            var zeilen = new List<string>(N);
            for (int i = 0; i < N; i++)
            {
                var t = talent ?? e.WuerfleSchwerpunkt(r, region);
                var hat = e.Wuerfle(r, region, t, bigWall);
                zeilen.Add(Begriffe.SchwerpunktInDaten[(int)t] + "|" + string.Join(",", hat.Select(h => e[h].NameInDaten)));
            }
            gruppen[name] = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", zeilen))));
            if (voll) foreach (var z in zeilen.Take(2)) erste.Add((JsonNode)z);
        }

        foreach (var p in verteilung.RootElement.GetProperty("talent_wirkt").EnumerateObject())
            Gruppe("talent " + p.Name, "Westeuropa", (Schwerpunkt)Begriffe.SchwerpunktInDaten.ToList().IndexOf(p.Name), false);
        foreach (var p in verteilung.RootElement.GetProperty("talent_je_region").EnumerateObject())
            Gruppe("region " + p.Name, p.Name, null, false);
        Gruppe("profil big wall", "Westeuropa", Schwerpunkt.Hoehe, true);

        var erg = new JsonObject { ["gruppen"] = gruppen, ["danach"] = r.Random() };
        if (voll) erg["erste"] = erste;
        return erg;
    }
}
