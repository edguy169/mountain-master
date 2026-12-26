using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>
/// Wer frei klettern will, geht an einem Pendel außen herum, statt sich am Seil hinüberzuschwingen (SPIELTEST-1, P346: „Wer pendelt, hat die Route nicht frei geklettert“). So wurde The Nose 1993 frei geklettert.
/// Zuerst zählt eine andere Route der Karte, die unten und oben auf dieselbe Linie trifft und selbst nicht pendelt, sonst ein kletterbares Stück gleich daneben.
/// </summary>
public static class Umgehung
{
    /// <summary>ANNAHME: So schwer darf ein Stück neben dem Pendel höchstens sein. Ganz glatter Fels (10) zählt nicht als kletterbar.</summary>
    private const int Hoechstens = 9;
    /// <summary>ANNAHME: So weit neben dem Pendel wird gesucht, in Metern, und so viele Felder der Linie davor und danach dürfen wegfallen.</summary>
    private const double Umkreis = 130; private const int Davor = 3, Danach = 5, Laengstens = 8;

    /// <summary>Die Linie ohne Pendel, null, wenn es an einem davon keinen Weg außen herum gibt. Ohne Pendel ist es die Linie selbst.</summary>
    /// <param name="pendel">Die Glieder der Linie, nach denen gependelt wird: von Feld i zu Feld i + 1.</param>
    /// <param name="kennt">Welche Routen man in diesem Jahr kennt.</param>
    /// <param name="geht">Lässt sich dieses Feld neben der Linie überhaupt klettern? Ohne Angabe sagt es die Karte.</param>
    public static int[]? Suche(Gelaende g, IReadOnlyList<int> felder, IReadOnlyList<int> pendel, IEnumerable<Route> kennt, Func<int, bool>? geht = null)
    {
        var neu = felder.ToList(); var routen = kennt.Where(r => r.Pendel.Length == 0 && r.Felder.Length > 1).ToArray();
        foreach (int glied in pendel.OrderDescending())
        {
            if (glied < 0 || glied + 1 >= neu.Count) return null; if ((AufRoute(neu, glied, routen, g) ?? Daneben(g, neu, glied, geht)) is not { } stueck) return null;
            int von = neu.IndexOf(stueck[0]), bis = neu.IndexOf(stueck[^1]); neu.RemoveRange(von, bis - von + 1); neu.InsertRange(von, stueck);
        }
        return neu.ToArray();
    }
    /// <summary>Welche Glieder einer Linie ein Pendel sind: die Felder liegen nicht nebeneinander.</summary>
    public static int[] Pendel(Gelaende g, IReadOnlyList<int> felder) => Enumerable.Range(0, Math.Max(0, felder.Count - 1)).Where(i => !g.SindNachbarn(felder[i], felder[i + 1])).ToArray();

    private static List<int>? AufRoute(List<int> l, int glied, Route[] routen, Gelaende g)
    {
        List<int>? beste = null;
        foreach (var r in routen)
        {
            int ab = -1; for (int i = glied; i >= 0 && ab < 0; i--) ab = Array.IndexOf(r.Felder, l[i]) >= 0 ? i : -1; if (ab < 0) continue; int bis = -1; for (int i = glied + 1; i < l.Count && bis < 0; i++) bis = Array.IndexOf(r.Felder, l[i]) >= 0 ? i : -1; if (bis < 0 || bis - ab > Laengstens) continue;
            int a = Array.IndexOf(r.Felder, l[ab]), b = Array.IndexOf(r.Felder, l[bis]); if (b <= a) continue; var s = r.Felder[a..(b + 1)].ToList(); if (Pendel(g, s).Length > 0 || s.Distinct().Count() < s.Count) continue; if (beste is null || s.Count < beste.Count) beste = s;
        }
        return beste;
    }

    /// <summary>Der leichteste Weg über Nachbarfelder in der Nähe. Schweres kostet viel mehr als ein Umweg. Geradewegs hinüber zählt nicht, dort ist der Fels glatt, sonst müsste keiner pendeln.</summary>
    private static List<int>? Daneben(Gelaende g, List<int> l, int glied, Func<int, bool>? geht)
    {
        int a = l[glied], z = l[glied + 1]; double mx = (g.X[a] + g.X[z]) / 2, my = (g.Y[a] + g.Y[z]) / 2, mz = (g.Z[a] + g.Z[z]) / 2; bool Nah(int f) => Math.Pow(g.X[f] - mx, 2) + Math.Pow(g.Y[f] - my, 2) + Math.Pow(g.Z[f] - mz, 2) <= Umkreis * Umkreis;
        double Weit(int p, int q) => Math.Sqrt(Math.Pow(g.X[p] - g.X[q], 2) + Math.Pow(g.Y[p] - g.Y[q], 2) + Math.Pow(g.Z[p] - g.Z[q], 2));
        var gesperrt = l.Take(Math.Max(0, glied - Davor + 1)).Concat(l.Skip(glied + 1 + Danach)).ToHashSet(); var ziele = l.Skip(glied + 1).Take(Danach).ToHashSet(); var starts = l.Take(glied + 1).TakeLast(Davor).ToHashSet();
        var weg = new Dictionary<int, (double Kosten, int Vorher)>(); var offen = new PriorityQueue<int, double>(); int k = 0; foreach (int s in l.Take(glied + 1).TakeLast(Davor).Reverse()) { double strafe = 15 * k++; weg[s] = (strafe, -1); offen.Enqueue(s, strafe); }
        var fertig = new HashSet<int>();
        while (offen.TryDequeue(out int f, out double kosten))
        {
            if (!fertig.Add(f)) continue; if (ziele.Contains(f)) { var r = new List<int>(); for (int x = f; x >= 0; x = weg[x].Vorher) r.Add(x); r.Reverse(); return r; }
            foreach (int n in g.Nachbarn(f))
            {
                if (starts.Contains(f) && ziele.Contains(n) || fertig.Contains(n) || starts.Contains(n) || gesperrt.Contains(n) || !Nah(n) || geht?.Invoke(n) == false && !ziele.Contains(n) || Math.Max(g.Fels[n], g.Eis[n]) > Hoechstens) continue; double neu = kosten + Weit(f, n) * (1 + Math.Pow(Math.Max(g.Fels[n], g.Eis[n]) / 4.0, 3)) + (ziele.Contains(n) ? 15 * l.Skip(glied + 1).TakeWhile(x => x != n).Count() : 0);
                if (!weg.TryGetValue(n, out var da) || neu < da.Kosten) { weg[n] = (neu, f); offen.Enqueue(n, neu); }
            }
        }
        return null;
    }
}
