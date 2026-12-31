using System.Diagnostics;

namespace MountainMaster.Kern.Karriere;

/// <summary>Misst, welches Thema wie viel Zeit braucht. Ausgeschaltet kostet es nichts, im Spiel ist es immer aus.</summary>
public sealed class Messung
{
    private readonly Dictionary<(string Thema, string Was), (long Takte, long Mal)> _zeit = new();

    public bool An { get; set; }

    internal void Miss(string thema, string was, Action tun)
    {
        if (!An) { tun(); return; }
        long ab = Stopwatch.GetTimestamp();
        tun();
        var z = _zeit.GetValueOrDefault((thema, was));
        _zeit[(thema, was)] = (z.Takte + Stopwatch.GetTimestamp() - ab, z.Mal + 1);
    }

    public void Leeren() => _zeit.Clear();

    /// <summary>Je Thema und Anlass die Millisekunden und wie oft es vorkam, das Langsamste zuerst.</summary>
    public IReadOnlyList<(string Thema, string Was, double Ms, long Mal)> Zeiten =>
        _zeit.Select(z => (z.Key.Thema, z.Key.Was, z.Value.Takte * 1000.0 / Stopwatch.Frequency, z.Value.Mal)).OrderByDescending(z => z.Item3).ToList();
}
