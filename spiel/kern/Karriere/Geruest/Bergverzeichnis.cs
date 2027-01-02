using System.Globalization;
using System.Text.Json;

namespace MountainMaster.Kern.Karriere;

/// <summary>Was über ein Ziel auf der Karte feststeht.</summary>
/// <param name="Laender">Auf Deutsch wie in daten/massivliste.json, der Berg kann auf einer Grenze stehen.</param>
/// <param name="Gebiet">Nummer der Gegend in daten/massivliste.json.</param>
public sealed record Berginfo(string Id, string Name, double Hoehe, double Breite, double Laenge, IReadOnlyList<string> Laender, int Gebiet, string Gebietsname, bool Achttausender, int Routen);

/// <summary>Alle Ziele der Welt zum Nachschlagen, einmal beim Start aus daten/massivliste.json gelesen.</summary>
public sealed class Bergverzeichnis
{
    private readonly Dictionary<string, Berginfo> _nachId = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<Berginfo>> _nachLand = new(StringComparer.Ordinal);

    /// <summary>Alle Ziele mit bekannter Lage, in der Reihenfolge der Liste.</summary>
    public IReadOnlyList<Berginfo> Alle { get; }

    /// <param name="abenteuer">Wie die Abenteuer ohne Klettern im Satz heißen, auf Deutsch und Englisch, etwa Südpol (daten/abenteuer.json).</param>
    public Bergverzeichnis(JsonElement massivliste, JsonElement abenteuer)
    {
        var namen = abenteuer.GetProperty("abenteuer").GetProperty("liste").EnumerateArray().ToDictionary(a => a.GetProperty("ziel").GetString()!, a => a.GetProperty("name") is var n && n[0].GetString()! is var de && n[1].GetString()! is var en && de != en ? Texte.Zweisprachig(de, en) : n[0].GetString()!, StringComparer.Ordinal);
        var alle = new List<Berginfo>();
        foreach (var m in massivliste.EnumerateArray())
        {
            // "Pakistan disputed" ist Pakistan, "Krim (bis 1991 Sowjetunion)" bleibt, wie es ist
            var laender = m.GetProperty("land").GetString()!.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(l => l.Replace(" disputed", "")).Distinct().ToArray();
            int nr = m.GetProperty("nr").GetInt32();
            string gebiet = m.GetProperty("gebiet").GetString()!;
            foreach (var z in m.GetProperty("ziele").EnumerateArray())
            {
                string id = z.GetProperty("id").GetString()!;
                if (_nachId.ContainsKey(id) || Zahl(z, "lat") is not { } breite || Zahl(z, "lon") is not { } laenge) continue;
                var b = new Berginfo(id, namen.GetValueOrDefault(id) ?? z.GetProperty("name").GetString()!, Zahl(z, "hoehe") ?? 0, breite, laenge, laender, nr, gebiet,
                    z.TryGetProperty("hauptgipfel_8000", out var h) && h.ValueKind == JsonValueKind.True, (int)(Zahl(z, "routen") ?? 0));
                alle.Add(b);
                _nachId.Add(id, b);
                if (!Karriereregeln.IstAbenteuer(id)) foreach (string l in laender) { if (!_nachLand.TryGetValue(l, out var x)) _nachLand[l] = x = new(); x.Add(b); }
            }
        }
        Alle = alle;
    }

    private static double? Zahl(JsonElement z, string name) => !z.TryGetProperty(name, out var e) ? null : e.ValueKind == JsonValueKind.Number ? e.GetDouble()
        : e.ValueKind == JsonValueKind.String && double.TryParse(e.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : null;

    public Berginfo this[string id] => _nachId.TryGetValue(id, out var b) ? b : throw new KeyNotFoundException("Dieses Ziel gibt es nicht: " + id);
    public Berginfo? Finde(string id) => _nachId.GetValueOrDefault(id);
    /// <summary>Alle Berge in einem Land, Name auf Deutsch. Die Abenteuer ohne Klettern gehören nicht dazu.</summary>
    public IReadOnlyList<Berginfo> In(string land) => _nachLand.TryGetValue(land, out var l) ? l : Array.Empty<Berginfo>();
}
