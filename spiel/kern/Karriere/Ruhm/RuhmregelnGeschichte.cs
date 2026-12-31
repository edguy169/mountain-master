using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MountainMaster.Kern.Karriere.Ruhm;

public sealed partial class Ruhmregeln
{
    private readonly Dictionary<string, double> _versuch = new(StringComparer.Ordinal); private readonly Dictionary<string, int> _abenteuer = new(StringComparer.Ordinal);
    /// <summary>Die 14 Hauptgipfel.</summary>
    public IReadOnlyList<string> Achttausender { get; private set; } = Array.Empty<string>();

    /// <summary>Höchster Punkt in Metern, den bis 1962 ein Versuch an einem noch freien Berg erreichte, soweit ihn die Routenliste nennt.</summary>
    public double? VersuchBis1962(string ziel) => _versuch.TryGetValue(ziel, out double m) ? m : null;
    /// <summary>Ein Abenteuer ohne Klettern hat eine feste Stufe (P344), alles andere nichts.</summary>
    public int? Abenteuerstufe(string ziel) => _abenteuer.TryGetValue(ziel, out int s) ? s : null;

    [GeneratedRegex(@"([\d,\.]{4,7})\s*(m|ft)\b")] private static partial Regex Hoehenangabe();

    partial void LiesGeschichte(Karriereregeln k)
    {
        Achttausender = k.Berge.Alle.Where(b => b.Achttausender).Select(b => b.Id).ToArray();
        foreach (var a in k.Daten["abenteuer"].GetProperty("abenteuer").GetProperty("liste").EnumerateArray()) _abenteuer[a.GetProperty("ziel").GetString()!] = a.GetProperty("stufe").GetInt32();
        foreach (var ziel in k.Daten["routen"].EnumerateObject())
            foreach (var x in ziel.Value.EnumerateArray())
                if (x.TryGetProperty("attempt_high_point", out var h) && h.ValueKind == JsonValueKind.String && Hoehenangabe().Match(h.GetString()!) is { Success: true } m && double.TryParse(m.Groups[1].Value.Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out double z))
                    _versuch[ziel.Name] = Math.Max(_versuch.GetValueOrDefault(ziel.Name), m.Groups[2].Value == "ft" ? z * .3048 : z);
    }
}
