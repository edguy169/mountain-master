namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über die Körper hält (S3b).</summary>
public sealed partial class Spielkern
{
    private readonly Dictionary<int, Koerper> _koerper = new();

    /// <summary>Der Körper eines Kletterers aus der Kartei. Wer noch keinen hat, ist gesund und ausgeruht.</summary>
    public Koerper Koerper(int nummer)
    {
        if (!_koerper.TryGetValue(nummer, out var k)) _koerper[nummer] = k = new Koerper(Kartei[nummer]);
        return k;
    }
}
