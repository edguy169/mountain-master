using System.Globalization;
using System.Text.Json;

namespace MountainMaster.Kern.Karriere;

public enum Jahreszeit : byte { Fruehjahr, Sommer, Herbst, Winter }
public enum Erdteil : byte { Norden, Sueden, Tropen }

/// <summary>
/// Welche Jahreszeit wo ist und was als Winterbegehung zählt (P246, daten/jahreszeiten.json). Probe: verfahren/spiel/jahreszeit_probe.py.
/// Ob das Wetter gut ist, steht nicht hier, das sagt <see cref="IZeit.GuteMonate"/>.
/// </summary>
public sealed class Jahreszeiten
{
    private readonly double _tropenBis;
    private readonly Dictionary<Erdteil, Jahreszeit[]> _monate = new();
    private readonly Dictionary<Erdteil, (int Von, int Bis)?> _winter = new();

    public Jahreszeiten(JsonElement d)
    {
        _tropenBis = d.GetProperty("tropen_bis_breite").GetDouble();
        foreach (var (teil, name) in new[] { (Erdteil.Norden, "norden"), (Erdteil.Sueden, "sueden") })
        {
            var m = new Jahreszeit[13];
            foreach (var z in Enum.GetValues<Jahreszeit>())
                foreach (var x in d.GetProperty("jahreszeiten").GetProperty(name).GetProperty(z.ToString().ToLowerInvariant()).EnumerateArray()) m[x.GetInt32()] = z;
            _monate[teil] = m;
        }
        foreach (var (teil, name) in new[] { (Erdteil.Norden, "norden"), (Erdteil.Sueden, "sueden"), (Erdteil.Tropen, "tropen") })
        {
            var w = d.GetProperty("winterbegehung").GetProperty(name);
            _winter[teil] = w.ValueKind == JsonValueKind.Null ? null : (Zahl(w[0].GetString()!), Zahl(w[1].GetString()!));
        }
        static int Zahl(string monatTag) => int.Parse(monatTag.Replace("-", ""), CultureInfo.InvariantCulture);
    }

    public Erdteil Teil(double breite) => Math.Abs(breite) <= _tropenBis ? Erdteil.Tropen : breite > 0 ? Erdteil.Norden : Erdteil.Sueden;

    /// <summary>Die Jahreszeit für Genehmigungen und Pläne. In den Tropen gibt es keine.</summary>
    public Jahreszeit? Am(double breite, DateOnly tag) => Teil(breite) is var t && t == Erdteil.Tropen ? null : _monate[t][tag.Month];

    /// <summary>Zählt ein Gipfel an diesem Tag als Winterbegehung?</summary>
    public bool Winterbegehung(double breite, DateOnly tag)
    {
        if (_winter[Teil(breite)] is not var (von, bis)) return false;
        int t = tag.Month * 100 + tag.Day;
        return von < bis ? t >= von && t <= bis : t >= von || t <= bis;
    }
}
