using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>
/// Vom Ende einer Route bis auf den Gipfel (FIX-13, Funde 14 und 15). Endet sie knapp neben ihm, gehen sie das Stück hinauf und waren oben. Endet sie weit darunter, zählt die Route und nicht der Gipfel.
/// </summary>
/// <param name="Ort">Der Gipfel, auf dem sie danach stehen.</param>
/// <param name="Felder">Vom Ende der Route bis zum Gipfel, leer, wenn sie schon oben sind.</param>
public sealed record Gipfelstueck(int Ort, int[] Felder)
{
    /// <summary>ANNAHMEN: Knapp ist zu Fuß höchstens 250 m höher und 1 km weit, kletternd höchstens eine Seillänge höher und 300 m weit und nicht schwerer als die Route. Ist das letzte Stück auf der Karte schwerer als die Route und beginnt keine 100 m neben dem Gipfel, ist das eine Ungenauigkeit der Karte, dann waren sie mit der Route schon oben. Wer mindestens so hoch steht wie der eingetragene Gipfelpunkt und höchstens 200 m daneben, steht auf dem Gipfel.</summary>
    private const double HoeherZuFuss = 250, WeitZuFuss = 1000, Seillaenge = 60, WeitKletternd = 300, Obenauf = 200, Ungenau = 100;

    /// <summary>Der Gipfel, auf dem man an diesem Feld steht, sonst -1.</summary>
    public static int Hier(Gelaende g, int feld)
    {
        foreach (int o in g.OrteAmFeld(feld)) if (g.Orte[o].Art == "gipfel") return o;
        int da = -1; double weit = Obenauf; foreach (int o in g.Gipfel) if (g.Orte[o].Feld is >= 0 and var f && g.Z[feld] >= g.Z[f] && Luft(g, feld, f) is var w && w <= weit) (da, weit) = (o, w); return da;
    }

    /// <param name="gipfel">Die Gipfel, die zu dieser Route gehören. Leer heißt jeder in der Nähe.</param>
    /// <param name="wert">Wie schwer die Route ist.</param>
    public static Gipfelstueck? Von(Gelaende g, int ende, IReadOnlyCollection<int> gipfel, int wert)
    {
        int hier = Hier(g, ende); if (hier >= 0 && (gipfel.Count == 0 || gipfel.Contains(hier))) return new(hier, Array.Empty<int>());
        Gipfelstueck? best = null; double kurz = double.PositiveInfinity;
        foreach (int o in (gipfel.Count > 0 ? gipfel : g.Gipfel).Where(o => g.Orte[o].Feld >= 0 && Luft(g, ende, g.Orte[o].Feld) <= WeitZuFuss && g.Z[g.Orte[o].Feld] - (double)g.Z[ende] <= HoeherZuFuss).OrderBy(o => Luft(g, ende, g.Orte[o].Feld)).Take(4))
        {
            if (Fussweg.Suche(g, ende, g.Orte[o].Feld) is not { Length: > 1 } w) continue; double lang = 0; int schwer = 0; for (int i = 1; i < w.Length; i++) { lang += Luft(g, w[i - 1], w[i]); schwer = Math.Max(schwer, Math.Max(g.Fels[w[i]], g.Eis[w[i]])); }
            double hoeher = w.Max(f => (double)g.Z[f]) - g.Z[ende]; if ((schwer < 3 ? hoeher <= HoeherZuFuss && lang <= WeitZuFuss : hoeher <= Seillaenge && lang <= WeitKletternd && schwer <= wert) && lang < kurz) (best, kurz) = (new(o, w), lang);
        }
        if (best is null && gipfel.Count > 0) foreach (int o in gipfel) if (Gleich(g, ende, o)) return new(o, Array.Empty<int>());
        return best ?? (hier >= 0 ? new(hier, Array.Empty<int>()) : null);
    }
    /// <summary>Ist dieses Feld auf der Karte so gut wie der Gipfel, bis auf eine Seillänge?</summary>
    public static bool Gleich(Gelaende g, int feld, int ort) => g.Orte[ort].Feld is >= 0 and var f && Luft(g, feld, f) <= Ungenau && g.Z[f] - (double)g.Z[feld] <= Seillaenge;
    private static double Luft(Gelaende g, int a, int b) { double x = (double)g.X[a] - g.X[b], y = (double)g.Y[a] - g.Y[b]; return Math.Sqrt(x * x + y * y); }
}
