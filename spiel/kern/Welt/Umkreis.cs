namespace MountainMaster.Kern.Welt;

/// <summary>
/// Nachschlagewerk für "was liegt in der Nähe". Die Punkte liegen einmal nach Kästchen sortiert bereit, gefragt wird nur in den Kästchen des Umkreises.
/// </summary>
public sealed class Umkreis
{
    private readonly float[] _x, _y;
    private readonly double _kasten;
    private readonly int _nx, _ny;
    private readonly double _x0, _y0;
    private readonly int[] _von, _nr;

    /// <param name="kasten">Seitenlänge eines Kästchens in Metern, am besten etwa so groß wie der übliche Umkreis.</param>
    public Umkreis(float[] x, float[] y, double kasten)
    {
        _x = x; _y = y; _kasten = kasten;
        int n = x.Length;
        double xa = 0, ya = 0, xb = 0, yb = 0;
        if (n > 0) { xa = xb = x[0]; ya = yb = y[0]; }
        for (int i = 0; i < n; i++) { xa = Math.Min(xa, x[i]); xb = Math.Max(xb, x[i]); ya = Math.Min(ya, y[i]); yb = Math.Max(yb, y[i]); }
        _x0 = xa; _y0 = ya;
        _nx = (int)((xb - xa) / kasten) + 1; _ny = (int)((yb - ya) / kasten) + 1;
        _von = new int[_nx * _ny + 1];
        _nr = new int[n];
        for (int i = 0; i < n; i++) _von[Kasten(x[i], y[i]) + 1]++;
        for (int k = 0; k < _nx * _ny; k++) _von[k + 1] += _von[k];
        var frei = (int[])_von.Clone();
        for (int i = 0; i < n; i++) _nr[frei[Kasten(x[i], y[i])]++] = i;
    }

    private int Kasten(double x, double y) => (int)((y - _y0) / _kasten) * _nx + (int)((x - _x0) / _kasten);

    /// <summary>Nummern aller Punkte höchstens r Meter entfernt (waagrecht gemessen), nach Nummer sortiert.</summary>
    public List<int> Suche(double x, double y, double r)
    {
        var aus = new List<int>();
        int ia = Math.Clamp((int)Math.Floor((x - r - _x0) / _kasten), 0, _nx - 1), ib = Math.Clamp((int)Math.Floor((x + r - _x0) / _kasten), 0, _nx - 1);
        int ja = Math.Clamp((int)Math.Floor((y - r - _y0) / _kasten), 0, _ny - 1), jb = Math.Clamp((int)Math.Floor((y + r - _y0) / _kasten), 0, _ny - 1);
        double r2 = r * r;
        for (int j = ja; j <= jb; j++)
            for (int k = _von[j * _nx + ia]; k < _von[j * _nx + ib + 1]; k++)
            {
                int i = _nr[k];
                double dx = _x[i] - x, dy = _y[i] - y;
                if (dx * dx + dy * dy <= r2) aus.Add(i);
            }
        aus.Sort();
        return aus;
    }
}
