namespace MountainMaster.Kern.Welt;

/// <summary>
/// Feste Würfe für viele Stellen auf einmal (P221): Dieselbe Sache (Kletterer, Tour, Ort, Tag) und dieselbe Stelle ergeben immer dieselbe Zahl,
/// egal in welcher Reihenfolge gefragt wird. Den Anfang gibt der eigene Würfel, danach kostet jede Stelle nur ein paar Rechenschritte.
/// </summary>
public readonly struct FesterWurf
{
    private readonly ulong _start;

    public FesterWurf(string wofuer) => _start = new Zufall(wofuer).GetRandBits(64);

    /// <summary>Zahl von 0 bis unter 1 für die Stelle.</summary>
    public double this[long stelle]
    {
        get
        {
            ulong z = unchecked(_start + (ulong)(stelle + 1) * 0x9E3779B97F4A7C15UL);
            z = unchecked((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL);
            z = unchecked((z ^ (z >> 27)) * 0x94D049BB133111EBUL);
            z ^= z >> 31;
            return (z >> 11) * (1.0 / 9007199254740992.0);
        }
    }
}
