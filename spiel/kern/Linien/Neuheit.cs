using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>
/// Wie viel an einer Linie neu ist (P136): ab 30 % neuen Feldern ist sie eine neue Route. Neu ist ein Feld, über das noch keine bekannte Route geht.
/// Wer zwei bekannte Routen verbindet, hat also keine neue gemacht. Dieselbe wie eine bestimmte Route ist sie, wenn weniger als 30 % der Felder anders sind.
/// </summary>
public static class Neuheit
{
    /// <summary>
    /// Die Felder, die beim Vergleichen zählen: nur wo man klettert. Sonst wäre jede Linie neu, die im Tal woanders losgeht (Annahme). Hat sie kaum Kletterfelder, zählen alle.
    /// </summary>
    public static HashSet<int> Zaehlt(Gelaende g, IEnumerable<int> felder)
    {
        var alle = felder.ToHashSet();
        var k = alle.Where(f => g.Art[f] == Gelaende.Klettern).ToHashSet();
        return k.Count >= 3 ? k : alle;
    }

    /// <summary>Klettert man irgendwo (ab Wert 3)? Ein Weg ohne Klettern ist nie eine neue Route, auch wenn ihn noch niemand ging (Annahme).</summary>
    public static bool Klettert(Gelaende g, IEnumerable<int> felder, double abWert = 3) => felder.Any(f => Math.Max(g.Fels[f], g.Eis[f]) >= abWert);

    /// <summary>Welcher Anteil von a in b nicht vorkommt.</summary>
    public static double Neu(HashSet<int> a, ICollection<int> b) { int n = 0; foreach (int f in a) if (!b.Contains(f)) n++; return a.Count == 0 ? 0 : (double)n / a.Count; }

    /// <summary>Anteil der Felder, über die noch keine dieser Routen geht.</summary>
    /// <param name="auchSchon">Felder, die sonst noch jemand kennt, etwa von einer eigenen Linie aus diesem Spiel.</param>
    public static double NeueFelder(Gelaende g, IEnumerable<int> felder, Func<Route, bool> welche, Func<int, bool>? auchSchon = null)
    {
        var z = Zaehlt(g, felder); int n = 0;
        foreach (int f in z) if (!g.RoutenAmFeld(f).Any(r => welche(g.Routen[r])) && auchSchon?.Invoke(f) != true) n++;
        return z.Count == 0 ? 0 : (double)n / z.Count;
    }

    /// <summary>Die Route der Karte, der die Felder am ähnlichsten sind, mit dem Anteil neuer Felder. Ohne gemeinsames Feld gibt es keine. Passen zwei gleich gut, zählt die, von der am wenigsten fehlt, sonst wäre eine kurze Route dieselbe wie die lange, in der sie steckt (P340).</summary>
    public static (Route? Route, double Neu) Aehnlichste(Gelaende g, IEnumerable<int> felder, Func<Route, bool>? welche = null)
    {
        var z = Zaehlt(g, felder);
        Route? beste = null; double neu = 1, fehlt = 1;
        foreach (int nr in z.SelectMany(f => g.RoutenAmFeld(f)).Distinct().OrderBy(n => n))
        {
            var r = g.Routen[nr];
            if (r.GleichWie is not null || (welche is not null && !welche(r))) continue;
            double a = Neu(z, r.Felder.ToHashSet());
            if (a > neu || a >= 1) continue;
            double b = Neu(Zaehlt(g, r.Felder), z);
            if (a < neu || b < fehlt) (beste, neu, fehlt) = (r, a, b);
        }
        return (beste, neu);
    }
}
