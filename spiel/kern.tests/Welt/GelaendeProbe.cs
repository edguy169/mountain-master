using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Kurze Helfer für die Proben der Welt: Prüfsummen und Kommazahlen, Bit für Bit.</summary>
internal static class Probenhilfe
{
    public static string Summe<T>(T[] a) where T : unmanaged => Convert.ToHexStringLower(SHA256.HashData(MemoryMarshal.AsBytes(a.AsSpan())));
    public static JsonNode Bits(double x) => JsonValue.Create(ZufallProbe.BitsD(x))!;
    public static JsonArray Liste<T>(IEnumerable<T> a) => new(a.Select(x => (JsonNode?)JsonValue.Create(x)).ToArray());

    /// <summary>Lädt eine Gegend für eine Probe, jeder Fehler beim Laden ist rot. Jede Gegend wird nur einmal geladen.</summary>
    public static Gelaende Gelaende(string ordner)
    {
        lock (Geladen)
        {
            if (Geladen.TryGetValue(ordner, out var g)) return g;
            var b = new LadeBericht();
            var m = Massiv.Lade(Ort.Karte(ordner) ?? throw new PruefungFaelltAus($"die Karte {ordner} liegt nur in mountain-master-maps und ist hier nicht da"), b);
            if (m is null || !b.Ok) throw new PruefungFehlt("Laden meldet Fehler: " + b);
            return Geladen[ordner] = new Gelaende(m);
        }
    }
    private static readonly Dictionary<string, Gelaende> Geladen = new();

    /// <summary>Alle Schritte nach Feld und Nachbar sortiert.</summary>
    public static (int[] Von, int[] Nach, int[] Stelle) Schritte(Berg b)
    {
        var von = new int[b.Nachbar.Length]; var nach = (int[])b.Nachbar.Clone(); var st = Enumerable.Range(0, nach.Length).ToArray();
        for (int f = 0; f < b.N; f++)
        {
            int a = b.NachbarVon[f], n = b.NachbarVon[f + 1] - a;
            Array.Fill(von, f, a, n);
            Array.Sort(nach, st, a, n);
        }
        return (von, nach, st);
    }
}

/// <summary>Gelände von Yosemite und Eiger in Python und C#: jedes Feld, jeder Schritt, jedes Wandnetz und das Höhengitter gleich (S1.1).</summary>
public sealed class GelaendeProbe : IProbe
{
    public string Name => "gelaende";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Welt/gelaende_probe.py";
    public string Referenz => "gelaende_referenz.json";
    public bool BrauchtNumpy => true;

    public JsonObject Lauf(bool voll)
    {
        var r = new JsonObject();
        foreach (string name in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var g = Probenhilfe.Gelaende(name);
            var b = g.Berg;
            var (von, nach, st) = Probenhilfe.Schritte(b);
            using var h = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            foreach (var w in g.Wandnetze) h.AppendData(MemoryMarshal.AsBytes(w.FeldJePunkt.AsSpan()));
            r[name] = new JsonObject
            {
                ["felder"] = b.N, ["schritte"] = von.Length, ["von"] = Probenhilfe.Summe(von), ["nach"] = Probenhilfe.Summe(nach),
                ["stunden"] = Probenhilfe.Summe(st.Select(k => b.Stunden[k]).ToArray()), ["laenge"] = Probenhilfe.Summe(st.Select(k => b.Laenge[k]).ToArray()),
                ["schwer"] = Probenhilfe.Summe(b.Schwer), ["gefahr"] = Probenhilfe.Summe(b.Gefahr), ["hoehe"] = Probenhilfe.Summe(b.Hoehe), ["platz"] = Probenhilfe.Summe(b.Platz),
                ["routen"] = new JsonArray(g.Routen.Where(x => x.Felder.Length > 1).Select(x => (JsonNode?)new JsonArray(x.Id, x.Felder.Length, (int)x.Felder.Max(f => b.Schwer[f]))).ToArray()),
                ["gitter"] = Probenhilfe.Summe(g.Hoehen!.Z), ["netze"] = new JsonArray(g.Wandnetze.Count, Convert.ToHexStringLower(h.GetHashAndReset())),
            };
        }
        return r;
    }
}
