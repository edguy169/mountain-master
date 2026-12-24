namespace MountainMaster.Kern.Welt;

/// <summary>
/// Was man von einem Punkt aus sieht (P104): Ein Feld ist zu sehen, wenn es einem zugewandt ist, höchstens 5 km weg liegt und kein Grat im Weg steht.
/// Gerechnet wie in verfahren/spiel/wissen_lernen.py, mit 260 Proben entlang der Blicklinie im Höhengitter der Gegend.
/// </summary>
public sealed class Sicht
{
    private const int Proben = 260;
    private const double Bogen = Math.PI / 180.0;

    private readonly Gelaende _g;
    private readonly Hoehengitter _h;
    private readonly double _weit; internal double Weit => _weit;
    private static readonly double[] T = Anteile();

    public Sicht(Gelaende g, Wissensregeln regeln)
    {
        _g = g;
        _h = g.Hoehen ?? new Hoehengitter(1, 1, 1, new float[1]);
        _weit = regeln.SichtHoechstensM;
    }

    private static readonly double[] Sin = Enumerable.Range(0, 512).Select(g => Math.Sin(g * Bogen)).ToArray(), Cos = Enumerable.Range(0, 512).Select(g => Math.Cos(g * Bogen)).ToArray();      // Richtung und Neigung stehen in ganzen Grad da

    private static double[] Anteile()
    {
        var t = new double[Proben];
        for (int i = 0; i < Proben; i++) t[i] = i * (1.0 / (Proben - 1));
        t[Proben - 1] = 1;
        return t;
    }

    /// <summary>Sieht man das Feld von diesem Punkt aus? Gibt die Entfernung in Metern oder -1.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]      // beim Betreten einer Gegend sofort schnell, nicht erst nach einer Sekunde
    public double Entfernung((double X, double Y, double Z) von, int feld)
    {
        double nx = 0, ny = 0, nz = 1;                                  // Richtung, in die das Feld schaut
        if (_g.Richtung[feld] != 255)
        {
            int a = _g.Richtung[feld] * 2, b = _g.Steil[feld];
            nx = Sin[a] * Sin[b]; ny = -Cos[a] * Sin[b]; nz = Cos[b];
        }
        double dx = _g.X[feld] + nx * 8 - von.X, dy = _g.Y[feld] + ny * 8 - von.Y, dz = _g.Z[feld] + nz * 8 - von.Z;
        double q = dx * dx + dy * dy + dz * dz; if (q > _weit * _weit * 1.001) return -1; double e = Math.Sqrt(q);
        if (!(e < _weit) || !(-(dx * nx + dy * ny + dz * nz) > .05 * e)) return -1;
        // Es zählen die Proben, die weiter als 50 m von beiden Enden weg sind. Erst grob, dann fein: ein Grat im Weg fällt so nach wenigen Proben auf, das Ergebnis ist dasselbe
        int ab = 0, bis = Proben; while (ab < Proben && !(e * T[ab] > 50)) ab++; for (int i = ab; i < Proben; i++) if (!(e * T[i] < e - 50)) { bis = i; break; }
        for (int schritt = 32; schritt > 0; schritt >>= 1)
            for (int i = ab + (schritt == 32 ? 0 : schritt), weiter = schritt == 32 ? 32 : 2 * schritt; i < bis; i += weiter)
                if (_h.An(von.X + dx * T[i], von.Y + dy * T[i]) > von.Z + dz * T[i] + 6) return -1;
        return e;
    }

    /// <summary>Augen zwei Meter über einem Punkt.</summary>
    public static (double X, double Y, double Z) Augen((double X, double Y, double Z) p) => (p.X, p.Y, p.Z + 2);
    public (double X, double Y, double Z) AugenAuf(int feld) => (_g.X[feld], _g.Y[feld], _g.Z[feld] + 2.0);

    /// <summary>Alle Felder, die man von hier aus sieht, mit Entfernung, nach Nummer sortiert.</summary>
    public List<(int Feld, double Entfernung)> Sichtbar((double X, double Y, double Z) von, double hoechstens = double.PositiveInfinity)
    {
        double r = Math.Min(_weit, hoechstens);
        var nah = _g.FelderInDerNaehe(von.X, von.Y, r + 10);
        var teile = new List<(int, double)>[Math.Max(1, nah.Count / 4096 + 1)];
        Parallel.For(0, teile.Length, t =>
        {
            var l = teile[t] = new List<(int, double)>();
            for (int i = t * 4096; i < Math.Min(nah.Count, (t + 1) * 4096); i++)
                if (Entfernung(von, nah[i]) is var e && e >= 0 && e <= r) l.Add((nah[i], e));
        });
        return teile.SelectMany(x => x).ToList();
    }
}
