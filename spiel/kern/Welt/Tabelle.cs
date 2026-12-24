using System.Globalization;
using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Gleitende Tabelle: zwischen den Stützstellen gerade Linien, außerhalb bleibt der Randwert (wie numpy.interp).</summary>
public sealed class Tabelle
{
    private readonly double[] _x, _y;

    public Tabelle(double[] x, double[] y) { _x = x; _y = y; }

    /// <summary>Aus einem Objekt wie {"3": 0.5, "5": 0.6667}. Einträge, die keine Zahl als Namen haben, sind Bemerkungen.</summary>
    public Tabelle(JsonElement objekt)
    {
        var p = objekt.EnumerateObject().Where(e => e.Name != "_")
            .Select(e => (X: double.Parse(e.Name, CultureInfo.InvariantCulture), Y: e.Value.GetDouble())).OrderBy(e => e.X).ToArray();
        _x = p.Select(e => e.X).ToArray();
        _y = p.Select(e => e.Y).ToArray();
    }

    public double this[double x] => Zwischen(_x, _y, x);

    public static double Zwischen(double[] xs, double[] ys, double x)
    {
        int n = xs.Length;
        if (x <= xs[0]) return ys[0];
        if (x >= xs[n - 1]) return ys[n - 1];
        int j = 0;
        while (x >= xs[j + 1]) j++;
        return (ys[j + 1] - ys[j]) / (xs[j + 1] - xs[j]) * (x - xs[j]) + ys[j];
    }
}
