using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>
/// Die Linien, die auf dieser Tour jemand vorhat oder geht, nach Kennung. Neue Linien bekommen hier ihre Nummer. Was niemand mehr braucht, fliegt mit <see cref="Vergiss"/> heraus.
/// </summary>
public sealed class Linienbuch
{
    private readonly Gelaende _g;
    private readonly SortedDictionary<string, Linie> _alle = new(StringComparer.Ordinal);
    private int _nummer;

    public Linienbuch(Gelaende g) => _g = g;

    public IReadOnlyCollection<Linie> Alle => _alle.Values;
    public Linie? Finde(string id) => _alle.GetValueOrDefault(id);

    /// <summary>Kennung für eine neue Linie, keine wird zweimal vergeben.</summary>
    public string NeueId() => "linie|" + (++_nummer).ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Kennung für eine Linie, die jemand nur sucht. Sie kommt aus dem Verlauf selbst: Dieselbe Linie heißt immer gleich, auch wenn nach dem Laden noch einmal gesucht wird, und das Suchen verbraucht keine Nummer.</summary>
    public static string Suchkennung(IReadOnlyList<int> felder, int von)
    {
        ulong h = 14695981039346656037; void Dazu(int x) { for (int i = 0; i < 4; i++) { h ^= (byte)(x >> 8 * i); h *= 1099511628211; } } Dazu(von); foreach (int f in felder) Dazu(f); return "linie|s" + h.ToString("x16", System.Globalization.CultureInfo.InvariantCulture);
    }

    public Linie Merke(Linie l) => _alle[l.Id] = l;
    public void Vergiss(string id) => _alle.Remove(id);

    public JsonObject Speichern() => new() { ["nummer"] = _nummer, ["linien"] = new JsonArray(_alle.Values.Select(l => (JsonNode?)l.Speichern()).ToArray()) };
    public bool Leer => _alle.Count == 0 && _nummer == 0;

    public void Laden(JsonObject o)
    {
        _alle.Clear();
        _nummer = o["nummer"]!.GetValue<int>();
        foreach (var l in o["linien"]!.AsArray()) Merke(Linie.Laden(l!.AsObject(), _g));
    }
}
