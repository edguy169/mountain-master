using System.Text.Json.Nodes;
using MountainMaster.Kern.Abenteuer;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Was jeder auf einem Abenteuer lernt (F31): dieselben Punkte wie am Berg für Stunden unterwegs, Last, Höhe, Nächte draußen, Führen und Notlagen (P56, P95).
/// ANNAHME: Den Weg finden sie jede Stunde selbst, und das ist so schwer wie das Abenteuer.
/// </summary>
public sealed class Abenteuerlernen
{
    private readonly Fernregeln _r; private readonly SortedDictionary<int, Fernregeln.Zettel> _zettel = new(); private readonly SortedSet<int> _not = new();
    internal Abenteuerlernen(Fernregeln r) => _r = r;

    internal void Haenge(Abenteuer.Abenteuer t) => t.TagGelebt = g =>
    {
        int n = g.Lebende.Count(); if (n == 0) return; double hoch = t.Karte.Hoehe(g.Km), kg = t.LastKg(g) / n; bool not = g.Lebende.Any(l => l.Koerper.Leiden.Any(x => x.Stufe >= Stufe.SehrSchwer));
        foreach (var l in g.Lebende)
        {
            if (!_zettel.TryGetValue(l.Nummer, out var z)) _zettel[l.Nummer] = z = new(); if (g.HeuteStunden > 0 && !g.Mitgenommen.Contains(l.Nummer)) { _r.Unterwegs(z, g.HeuteStunden, Math.Round(kg)); _r.Wegsuche(z, g.HeuteStunden, t.Angabe.Stufe); }
            _r.Hoehentag(z, hoch, false); _r.Nacht(z, hoch); if (l.Nummer == g.Leiter && n > 1) _r.Leitertag(z, n); if (not && _not.Add(l.Nummer)) _r.Notlage(z, l.Nummer == g.Leiter && n > 1);
        }
    };
    public IEnumerable<(int Wer, Lernstoff[] Was)> Fertig() => _zettel.Select(z => (z.Key, z.Value.Fertig()));

    internal JsonObject Speichern() => new() { ["not"] = Bergzustand.Zahlen(_not), ["zettel"] = new JsonObject(_zettel.Select(z => KeyValuePair.Create(z.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)z.Value.Speichern()))) };
    internal static Abenteuerlernen Laden(JsonObject o, Fernregeln r) { var a = new Abenteuerlernen(r); a._not.UnionWith(o["not"]!.AsArray().Select(x => x!.GetValue<int>())); foreach (var (nr, z) in o["zettel"]!.AsObject()) a._zettel[int.Parse(nr, System.Globalization.CultureInfo.InvariantCulture)] = Fernregeln.Zettel.Laden(z!.AsArray()); return a; }
}
