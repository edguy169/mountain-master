using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>Wo eine Linie aufhört (P340).</summary>
public enum Linienende : byte
{
    Gipfel,
    /// <summary>Kein Gipfel, aber auch keine Wand mehr darüber, wie am oberen Rand des El Capitan.</summary>
    Oben,
    /// <summary>Mitten in der Wand. Einen Gipfel gibt es nicht, am Ende seilt man ab.</summary>
    InDerWand,
}

/// <summary>Wo Linien aufhören dürfen (P340): Das Ende steht vor dem Losgehen fest und liegt dort, wo man abseilen kann.</summary>
public static class Wandende
{
    /// <summary>
    /// Mitten in der Wand hört sie auf, wenn dort dieselbe Wand noch ein gutes Stück weitergeht und man nicht gleich daneben oben herauskommt (Annahme). Viele echte Routen enden in der Karte ein paar Meter unter dem Rand, die zählen als oben.
    /// </summary>
    public static Linienende Von(Gelaende g, int feld, Linienregeln r)
    {
        foreach (int o in g.OrteAmFeld(feld)) if (g.Orte[o].Art == "gipfel") return Linienende.Gipfel;
        int wand = g.Wand[feld];
        if (wand == 0 || g.Art[feld] != Gelaende.Klettern) return Linienende.Oben;
        foreach (int n in g.Nachbarn(feld)) if (g.Wand[n] != wand && g.Z[n] > g.Z[feld]) return Linienende.Oben;
        foreach (int f in g.FelderInDerNaehe(g.X[feld], g.Y[feld], r.EndeUmkreisM)) if (g.Wand[f] == wand && g.Z[f] - g.Z[feld] >= r.EndeDarueberM) return Linienende.InDerWand;
        return Linienende.Oben;
    }

    /// <summary>
    /// Kann man von hier abseilen? In Rissen halten Haken, im Eis auch, sonst braucht es einen Stand, der schon steckt, oder Bohrhaken. Dieselbe Grenze wie beim Schlafplatz in der Wand (P123). Wo man nicht klettert, geht man einfach hinunter.
    /// </summary>
    /// <param name="riss">1 gute, 2 dünne, 3 kaum Risse, 4 keine.</param>
    public static bool KannAbseilen(Gelaende g, int feld, int riss, bool bohrhaken, bool standSteckt, Linienregeln r) =>
        g.Art[feld] != Gelaende.Klettern || bohrhaken || standSteckt || riss <= r.AbseilenRissBis || g.Eis[feld] > g.Fels[feld];

    /// <summary>Hier hört eine Route der Karte auf oder läuft durch. Von ihr stecken Stände.</summary>
    public static bool StehtStand(Gelaende g, int feld, Func<Route, bool> bekannt) { foreach (int nr in g.RoutenAmFeld(feld)) if (!g.Routen[nr].Versuch && bekannt(g.Routen[nr])) return true; return false; }

    /// <summary>
    /// Höhenmeter vom Einstieg bis zum Ende. Auf einen Gipfel ist der Einstieg die erste Stelle, an der man klettert, sonst der Fuß der Wand, durch die es geht (Annahme). Der Weg dorthin zählt nicht mit. Klettert man nirgends, zählt alles.
    /// </summary>
    public static double Hoehenmeter(Gelaende g, IReadOnlyList<int> felder, bool gipfel) => felder.Count == 0 ? 0 : Math.Max(0, (double)g.Z[felder[^1]] - g.Z[felder[Einstieg(g, felder, gipfel)]]);

    /// <summary>Das Glied, mit dem das Klettern anfängt.</summary>
    public static int Einstieg(Gelaende g, IReadOnlyList<int> felder, bool gipfel)
    {
        int i = 0;
        if (!gipfel && felder.Where(f => g.Wand[f] > 0).GroupBy(f => g.Wand[f]).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).FirstOrDefault() is { } wand)
        {
            while (g.Wand[felder[i]] != wand.Key) i++;
            while (i > 0 && g.Art[felder[i - 1]] == Gelaende.Klettern) i--;                   // der Vorbau gehört dazu
            return i;
        }
        while (i < felder.Count && g.Art[felder[i]] != Gelaende.Klettern) i++;
        return i < felder.Count ? i : 0;
    }

    /// <summary>Dasselbe für eine Route der Karte. Dort steht genauer, wie hoch sie ist, davon geht nur der Zustieg ab.</summary>
    public static double Hoehenmeter(Gelaende g, Route r)
    {
        int ein = Array.FindIndex(r.Felder, f => g.Art[f] == Gelaende.Klettern);
        return Math.Max(0, r.Hoehenmeter - (ein > 0 ? g.Z[r.Felder[ein]] - g.Z[r.Felder[0]] : 0));
    }
}
