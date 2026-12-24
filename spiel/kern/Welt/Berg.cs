namespace MountainMaster.Kern.Welt;

/// <summary>
/// Der echte Berg, so wie ihn die Wegsuche braucht (verfahren/spiel/karte.py, Klasse Berg): Felder mit Schwierigkeit, Gefahr, Höhe und Lagerplatz
/// und zu jedem Feld seine Nachbarn mit Weg und Stunden. Was jemand davon weiß, steht in <see cref="EigeneKarte"/>.
/// </summary>
public sealed class Berg
{
    public int N { get; }
    /// <summary>Die Nachbarn von Feld f stehen an den Stellen NachbarVon[f] bis NachbarVon[f + 1] - 1.</summary>
    public int[] NachbarVon { get; }
    public int[] Nachbar { get; }
    /// <summary>Stunden je Schritt in dieser Richtung, noch ohne Können und Last (die kommen mit S3.1).</summary>
    public double[] Stunden { get; }
    /// <summary>Länge je Schritt in Metern.</summary>
    public float[] Laenge { get; }
    /// <summary>Schwierigkeit 1 bis 10, Wasser zählt 10.</summary>
    public byte[] Schwer { get; }
    /// <summary>Gefahr 0 bis 8, grob aus den drei Anzeigestufen. Die genaue Chance je Feld rechnet S3.5 (P101 bis P104).</summary>
    public float[] Gefahr { get; }
    public float[] Hoehe { get; }
    /// <summary>Platz für ein Lager.</summary>
    public bool[] Platz { get; }

    public Berg(int[] nachbarVon, int[] nachbar, double[] stunden, float[] laenge, byte[] schwer, float[] gefahr, float[] hoehe, bool[] platz)
    {
        N = schwer.Length;
        if (nachbarVon.Length != N + 1 || nachbar.Length != stunden.Length || nachbar.Length != laenge.Length || nachbarVon[N] != nachbar.Length)
            throw new ArgumentException("Nachbarn passen nicht zu den Feldern");
        NachbarVon = nachbarVon; Nachbar = nachbar; Stunden = stunden; Laenge = laenge; Schwer = schwer; Gefahr = gefahr; Hoehe = hoehe; Platz = platz;
    }

    public ReadOnlySpan<int> NachbarnVon(int feld) => Nachbar.AsSpan(NachbarVon[feld], NachbarVon[feld + 1] - NachbarVon[feld]);

    /// <summary>Stelle des Schritts von a nach b in den Listen, -1 wenn die beiden keine Nachbarn sind.</summary>
    public int Schritt(int a, int b)
    {
        for (int k = NachbarVon[a]; k < NachbarVon[a + 1]; k++) if (Nachbar[k] == b) return k;
        return -1;
    }

    /// <summary>Baut die Nachbarliste aus lauter einzelnen Schritten (von, nach). Je Feld bleiben sie in der Reihenfolge der Liste.</summary>
    public static Berg AusSchritten(int[] von, int[] nach, double[] stunden, double[] laenge, byte[] schwer, float[] gefahr, float[] hoehe, bool[] platz)
    {
        int n = schwer.Length;
        var ab = new int[n + 1];
        foreach (int v in von) ab[v + 1]++;
        for (int i = 0; i < n; i++) ab[i + 1] += ab[i];
        var frei = (int[])ab.Clone();
        var ziel = new int[von.Length]; var st = new double[von.Length]; var la = new float[von.Length];
        for (int k = 0; k < von.Length; k++)
        {
            int p = frei[von[k]]++;
            ziel[p] = nach[k]; st[p] = stunden[k]; la[p] = (float)laenge[k];
        }
        return new Berg(ab, ziel, st, la, schwer, gefahr, hoehe, platz);
    }
}
