namespace MountainMaster.Kern.Linien;

/// <summary>
/// Viele Suchen von denselben Starts zu denselben Zielen, bei denen es nur immer teurer wird: Graues zählt mehr, und schon gefundene Linien kosten einen Aufschlag. So sucht der Planer verschiedene Linien.
/// Die erste Suche schaut alles an, was näher liegt als das Ziel, und merkt sich, wie weit es von den Starts bis zu jedem Feld mindestens ist. Alle weiteren laufen von den Zielen her und schauen nur noch dort nach,
/// wo sich ein Weg überhaupt lohnen kann. Es kommen dieselben Wege heraus wie bei <see cref="Bergbild.Suche"/>, nur ohne jedes Mal den halben Berg abzusuchen.
/// </summary>
public sealed class Suchreihe
{
    /// <summary>Was mit einem Zuschlag für Graues zuletzt herauskam. Mindestens: so viel kostet es von den Starts (oder von den Zielen) bis zu jedem Feld auf jeden Fall.</summary>
    private sealed class Stand { public double[] Mindestens = null!; public bool VonZielen; public double Kosten; public int[] Weg = null!; public bool Gilt; }

    private readonly Bergbild _bild; private readonly int[] _starts, _ziele; private readonly Func<int, bool>? _darf; private readonly SortedDictionary<double, Stand> _staende = new();

    public Suchreihe(Bergbild bild, int[] starts, int[] ziele, Func<int, bool>? darf) { _bild = bild; _starts = starts; _ziele = ziele; _darf = darf; }

    /// <summary>Der günstigste Weg, wenn Graues so viel mal mehr dazu kostet. null, wenn es keinen gibt.</summary>
    public int[]? Suche(double grauExtra)
    {
        if (_staende.TryGetValue(grauExtra, out var s) && s.Gilt) return s.Weg;           // seitdem ist nur anderes teurer geworden
        // Mit weniger Zuschlag kostet es nie mehr, und früher war alles höchstens so teuer wie jetzt. Alles, was schon bekannt ist, gilt also weiter als Mindestes
        var fuehrt = _staende.Where(x => x.Key <= grauExtra).Select(x => x.Value).MaxBy(x => x.Kosten);
        if (fuehrt is null)
        {
            s = new Stand { Mindestens = _bild.Luftlinie(_ziele), VonZielen = true }; (var erster, s.Kosten) = _bild.SucheGeleitet(_starts, _ziele, grauExtra, _darf, s.Mindestens, ref s.VonZielen, true);
            if (erster is null) return null; (s.Weg, s.Gilt) = (erster, true); _staende[grauExtra] = s; return erster;
        }
        if (s is null) _staende[grauExtra] = s = new Stand { Mindestens = (double[])fuehrt.Mindestens.Clone(), VonZielen = fuehrt.VonZielen };
        else if (fuehrt != s)
        {
            if (s.VonZielen == fuehrt.VonZielen) for (int f = 0; f < s.Mindestens.Length; f++) s.Mindestens[f] = Math.Max(s.Mindestens[f], fuehrt.Mindestens[f]);
            else { fuehrt.Mindestens.CopyTo(s.Mindestens, 0); s.VonZielen = fuehrt.VonZielen; }
        }
        (var weg, s.Kosten) = _bild.SucheGeleitet(_starts, _ziele, grauExtra, _darf, s.Mindestens, ref s.VonZielen); s.Weg = weg!; s.Gilt = true; return s.Weg;
    }

    /// <summary>Diese Linie gibt es schon, die nächste soll woanders durch.</summary>
    public void Verteuere(int[] weg, double mal)
    {
        _bild.Verteuere(weg, mal); var da = weg.ToHashSet(); foreach (var s in _staende.Values) if (s.Gilt && s.Weg.Any(da.Contains)) s.Gilt = false;
    }
}
