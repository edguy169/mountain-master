namespace MountainMaster.Kern.Wert;

/// <summary>Geht eine Linie durch eine große Wand? Das sagt die Karte, eine Liste von Bergen gibt es nicht. Dieselbe Grenze für das Bild der Wand und den Namen „in einem Zug“.</summary>
public static class Wandlinie
{
    private const double Anteil = .6, AbM = 250; public const int AbGrad = 60;
    public static bool Ist(Welt.Gelaende g, IReadOnlyList<int> f)
    {
        double ganz = 0, steil = 0; for (int i = 1; i < f.Count; i++) { double auf = Math.Max(0, g.Z[f[i]] - g.Z[f[i - 1]]); ganz += auf; if (Math.Max(g.Steil[f[i]], g.Steil[f[i - 1]]) >= AbGrad) steil += auf; }
        return ganz > AbM && steil >= Anteil * ganz;
    }
}
