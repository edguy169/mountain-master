using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>
/// Der Weg vom Fuß eines Abstiegs zurück zum Ausgangspunkt (P323): zu Fuß unten herum, so leicht und ungefährlich es geht. Je Paar wird er einmal gesucht und dann nachgeschlagen.
/// ANNAHME: Gemieden wird, was gefährlich oder Gletscher ist. Geklettert wird nur, wenn es gar nicht anders geht.
/// </summary>
public static class Fussweg
{
    private static readonly ConditionalWeakTable<Gelaende, ConcurrentDictionary<(int, int), int[]?>> Bekannt = new();
    /// <summary>Tempo in der Ebene samt Reserve nach unten, damit die Suche nie zu viel verspricht.</summary>
    private const double SchnellstensMJeStunde = 6000;

    /// <summary>Die Felder von hier nach dort, null wenn es auf dieser Karte keinen Weg gibt.</summary>
    public static int[]? Suche(Gelaende g, int von, int nach) => Bekannt.GetOrCreateValue(g.Feldgrund).GetOrAdd((von, nach), k => Rechne(g, k.Item1, k.Item2));

    private static int[]? Rechne(Gelaende g, int von, int nach)
    {
        if (von == nach) return new[] { von }; var b = g.Berg; var weit = new double[g.N]; Array.Fill(weit, double.PositiveInfinity); weit[von] = 0; var vor = new int[g.N]; vor[von] = -1; var fertig = new bool[g.N]; var offen = new PriorityQueue<int, double>(); offen.Enqueue(von, 0);
        double Luft(int f) { double x = (double)g.X[f] - g.X[nach], y = (double)g.Y[f] - g.Y[nach]; return Math.Sqrt(x * x + y * y) / SchnellstensMJeStunde; }
        while (offen.TryDequeue(out int f, out _))
        {
            if (fertig[f]) continue; fertig[f] = true;
            if (f == nach) { var l = new List<int>(); for (int x = f; x >= 0; x = vor[x]) l.Add(x); l.Reverse(); return l.ToArray(); }
            double w = weit[f], mf = Mal(g, f);
            for (int s = b.NachbarVon[f]; s < b.NachbarVon[f + 1]; s++) { int n = b.Nachbar[s]; double neu = w + b.Stunden[s] * (mf + Mal(g, n)) / 2; if (!fertig[n] && neu < weit[n]) { weit[n] = neu; vor[n] = f; offen.Enqueue(n, neu + Luft(n)); } }
        }
        return null;
    }

    /// <summary>Dieselben Wege von einem Feld zu vielen auf einmal, für das Werkzeug der Etappenblätter (WM-E).</summary>
    internal static IEnumerable<int[]> Viele(Gelaende g, int von, IEnumerable<int> nach)
    {
        var offenZiele = nach.Where(z => z != von).ToHashSet(); var ziele = offenZiele.ToArray(); if (ziele.Length == 0) return Array.Empty<int[]>(); var b = g.Berg; var weit = new double[g.N]; Array.Fill(weit, double.PositiveInfinity); weit[von] = 0; var vor = new int[g.N]; vor[von] = -1; var fertig = new bool[g.N]; var offen = new PriorityQueue<int, double>(); offen.Enqueue(von, 0);
        while (offenZiele.Count > 0 && offen.TryDequeue(out int f, out _))
        {
            if (fertig[f]) continue; fertig[f] = true; offenZiele.Remove(f); double w = weit[f], mf = Mal(g, f);
            for (int s = b.NachbarVon[f]; s < b.NachbarVon[f + 1]; s++) { int n = b.Nachbar[s]; double neu = w + b.Stunden[s] * (mf + Mal(g, n)) / 2; if (!fertig[n] && neu < weit[n]) { weit[n] = neu; vor[n] = f; offen.Enqueue(n, neu); } }
        }
        return ziele.Where(z => fertig[z]).Select(z => { var l = new List<int>(); for (int x = z; x >= 0; x = vor[x]) l.Add(x); l.Reverse(); return l.ToArray(); });
    }

    /// <summary>
    /// Von einem Feld in der Wand gerade hinunter zum nächsten dieser Ziele (P346). Hinauf geht es dabei nur, wo es gar nicht anders geht. Leer, wenn es keinen Weg gibt.
    /// ANNAHME: Zur Seite kommt man beim Abseilen schlechter, deshalb zählt der Weg quer das Dreifache.
    /// </summary>
    public static int[] Abseilen(Gelaende g, int von, IReadOnlySet<int> ziele)
    {
        var b = g.Berg; var weit = new Dictionary<int, double> { [von] = 0 }; var vor = new Dictionary<int, int> { [von] = -1 }; var fertig = new HashSet<int>(); var offen = new PriorityQueue<int, double>(); offen.Enqueue(von, 0);
        while (offen.TryDequeue(out int f, out _))
        {
            if (!fertig.Add(f)) continue; if (f != von && ziele.Contains(f)) { var l = new List<int>(); for (int x = f; x >= 0; x = vor[x]) l.Add(x); l.Reverse(); return l.ToArray(); }
            for (int s = b.NachbarVon[f]; s < b.NachbarVon[f + 1]; s++)
            {
                int n = b.Nachbar[s]; if (fertig.Contains(n)) continue; double x = (double)g.X[f] - g.X[n], y = (double)g.Y[f] - g.Y[n], dz = (double)g.Z[n] - g.Z[f], quer = Math.Sqrt(x * x + y * y); bool wand = Math.Max(g.Fels[n], g.Eis[n]) >= 3;
                double neu = weit[f] + (dz > 0 ? dz * (wand ? 50 : 5) : -dz) + quer * (wand ? 3 : 1); if (!weit.TryGetValue(n, out double alt) || neu < alt) { weit[n] = neu; vor[n] = f; offen.Enqueue(n, neu); }
            }
        }
        return Array.Empty<int>();
    }

    /// <summary>Wie ungern man dort geht. Eine Kletterstelle zählt so viel, dass man lieber weit außen herum läuft.</summary>
    private static double Mal(Gelaende g, int f)
    {
        int wert = Math.Max(g.Fels[f], g.Eis[f]), droht = Math.Max(g.StufeLawine[f], Math.Max(g.StufeStein[f], g.StufeSerac[f])); return wert >= 3 ? 100 * wert : 1 + droht + (g.Gletscher[f] != 0 ? 2 : 0);
    }
}
