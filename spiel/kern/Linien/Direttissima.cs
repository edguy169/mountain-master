using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>Geht eine Linie gerade durch die Wand (P193)?</summary>
/// <param name="Wand">Nummer des Wandnetzes, in dem sie vor allem läuft, -1 wenn in keinem.</param>
/// <param name="WandhoeheM">Vom ersten Kletterfeld bis zum Gipfel.</param>
/// <param name="AbweichungM">Größter Abstand zur Senkrechten unter dem Gipfel, von vorn gesehen.</param>
/// <param name="Gerade">Hoch genug, bis zum Gipfel und nie zu weit daneben. Ob zu viel gebohrt wurde, zählt extra.</param>
public readonly record struct Geradheit(int Wand, double WandhoeheM, double AbweichungM, bool Gerade);

public static class Direttissima
{
    public static Geradheit Miss(Gelaende g, IReadOnlyList<int> felder, int gipfel, Linienregeln r)
    {
        int ab = 0;
        while (ab < felder.Count && g.Art[felder[ab]] != Gelaende.Klettern) ab++;
        if (ab >= felder.Count) return new(-1, 0, 0, false);
        var wand = new Dictionary<int, int>();
        double sx = 0, sy = 0;
        for (int i = ab; i < felder.Count; i++)
        {
            int f = felder[i];
            if (g.Art[f] != Gelaende.Klettern) continue;
            if (g.Wand[f] > 0) wand[g.Wand[f] - 1] = wand.GetValueOrDefault(g.Wand[f] - 1) + 1;
            if (g.Richtung[f] != 255) { double a = g.Richtung[f] * Math.PI / 90; sx += Math.Sin(a); sy -= Math.Cos(a); }     // wohin die Wand schaut, y zeigt nach Süden
        }
        int netz = wand.Count == 0 ? -1 : wand.OrderByDescending(p => p.Value).ThenBy(p => p.Key).First().Key;
        double hoch = g.Z[gipfel] - g.Z[felder[ab]], lang = Math.Sqrt(sx * sx + sy * sy), weit = 0;
        if (lang < 1e-9) return new(netz, hoch, double.PositiveInfinity, false);
        for (int i = ab; i < felder.Count; i++)
        {
            double dx = g.X[felder[i]] - g.X[gipfel], dy = g.Y[felder[i]] - g.Y[gipfel];
            weit = Math.Max(weit, Math.Abs(dx * -sy + dy * sx) / lang);                                                    // quer zur Blickrichtung
        }
        return new(netz, hoch, weit, netz >= 0 && hoch >= r.DirektWandAbM && Oben(g, felder, gipfel, r) && weit <= r.DirektAbweichung * hoch);
    }

    private static bool Oben(Gelaende g, IReadOnlyList<int> felder, int gipfel, Linienregeln r)
    {
        if (felder.Contains(gipfel)) return true;
        int e = felder[^1]; double dx = g.X[e] - g.X[gipfel], dy = g.Y[e] - g.Y[gipfel];
        return dx * dx + dy * dy <= r.GipfelNahM * r.GipfelNahM && g.Z[gipfel] - g.Z[e] <= r.GipfelNahTiefer;
    }

    /// <summary>Hat diese Wand in dem Jahr schon jemand gerade durchstiegen? Es zählt, was die Karte an bekannten Routen hat.</summary>
    public static bool SchonGemacht(WeltAmBerg welt, int wand, int gipfel, Linienregeln r) =>
        welt.Gelaende.Routen.Any(x => x.Felder.Length > 1 && !x.Versuch && welt.Jahr.Kennt(x.Nr) && Miss(welt.Gelaende, x.Felder, gipfel, r) is { Gerade: true } m && m.Wand == wand);
}
