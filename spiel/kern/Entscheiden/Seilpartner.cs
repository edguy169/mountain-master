using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Wer mit wem schon am selben Seil war. Fester Seilpartner wird man frühestens nach drei Touren am selben Seil in zwei Projekten (P130).
/// ANNAHME: Zwei Projekte sind zwei verschiedene Ziele. Die einzelnen Etappen einer Expedition zählen nicht als Touren.
/// </summary>
public sealed class Seilpartner
{
    public const int AbTouren = 3, AbProjekten = 2;
    private readonly SortedDictionary<(int, int), (int Touren, SortedSet<string> Ziele)> _paare = new();
    private static (int, int) Paar(int a, int b) => a < b ? (a, b) : (b, a);

    public bool Fest(int a, int b) => a != b && _paare.TryGetValue(Paar(a, b), out var p) && p.Touren >= AbTouren && p.Ziele.Count >= AbProjekten;
    public int Touren(int a, int b) => _paare.TryGetValue(Paar(a, b), out var p) ? p.Touren : 0;

    /// <summary>Eine Tour ist zu Ende.</summary>
    public void Merke(Tourverlauf v)
    {
        if (v.Expedition) return; var zusammen = new HashSet<(int, int)>();
        foreach (var s in v.Stuecke) if (s.Seil != Seilart.OhneSeil) for (int i = 0; i < s.Leute.Length; i++) for (int j = i + 1; j < s.Leute.Length; j++) if (s.Leute[i] > 0 && s.Leute[j] > 0) zusammen.Add(Paar(s.Leute[i], s.Leute[j]));
        string ziel = v.Ziellinie ?? "gipfel|" + v.Gegend + "|" + v.Zielgipfel;
        foreach (var p in zusammen) { var (n, z) = _paare.TryGetValue(p, out var da) ? da : (0, new SortedSet<string>(StringComparer.Ordinal)); if (z.Count < AbProjekten) z.Add(ziel); _paare[p] = (n + 1, z); }
    }
    /// <summary>Die beiden beginnen das Spiel als feste Partner (P204), sie waren also vorher schon oft genug am selben Seil.</summary>
    public void BeginneFest(int a, int b) { if (a != b) _paare[Paar(a, b)] = (AbTouren, new SortedSet<string>(Enumerable.Range(1, AbProjekten).Select(i => "vorher|" + i), StringComparer.Ordinal)); }
    public void Vergiss(int nummer) { foreach (var p in _paare.Keys.Where(p => p.Item1 == nummer || p.Item2 == nummer).ToArray()) _paare.Remove(p); }

    public bool Leer => _paare.Count == 0;
    public JsonArray Speichern() => new(_paare.Select(p => (JsonNode?)new JsonArray(p.Key.Item1, p.Key.Item2, p.Value.Touren, new JsonArray(p.Value.Ziele.Select(z => (JsonNode?)z).ToArray()))).ToArray());
    public static Seilpartner Laden(JsonArray? l)
    {
        var s = new Seilpartner(); if (l is not null) foreach (var x in l) s._paare[Paar(x![0]!.GetValue<int>(), x[1]!.GetValue<int>())] = (x[2]!.GetValue<int>(), new SortedSet<string>(x[3]!.AsArray().Select(z => z!.GetValue<string>()), StringComparer.Ordinal)); return s;
    }
}
