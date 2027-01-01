using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;

namespace Red5F;

/// <summary>Medizin beim Teilen für einen Hilfsgang: Gruppe hat N Einheiten, ein Teil geht helfen. Vorher und nachher zählen.</summary>
public static class Medizin
{
    public static void Lauf(int hoechstens)
    {
        var innen = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        var faelle = new SortedDictionary<(int Vorrat, bool Leicht), (int Zahl, int Mehr, int Weniger, string Bsp)>();
        int gefunden = 0;
        for (int nr = 0; nr < 4000 && gefunden < hoechstens; nr++)
            foreach (int vorrat in new[] { 0, 1, 2 }) foreach (bool leicht in new[] { false, true })
            {
                bool fertig = false;
                try
                {
                    Laeufe.Szenen(nr, (k, wo) =>
                    {
                        if (fertig || k.Bergtour is not { } t || k.Expedition is not null) return;
                        var g = t.Gruppen.FirstOrDefault(x => x.Stand == Gruppenstand.Unterwegs && x.Lebende.Count() >= 3 && x.Stelle > 0); if (g is null) return;
                        fertig = true; gefunden++;
                        var spalte = t.GetType().GetMethod("Spalte", innen)!; var ziel = (Berggruppe)spalte.Invoke(t, new object[] { g, new List<Mitglied> { g.Lebende.Last() } })!;
                        var gehHin = t.GetType().GetMethod("GehHin", innen)!;
                        var typ = gehHin.GetParameters()[3].ParameterType; var h = Activator.CreateInstance(typ)!; void S(string n, object w) { var p = typ.GetProperty(n, innen); if (p is not null) p.SetValue(h, w); else typ.GetField(n, innen)!.SetValue(h, w); }
                        S("Ziel", ziel.Nr); S("Wem", ziel.Leute[0].Nummer); S("Leicht", leicht);
                        foreach (var x in t.Gruppen) x.GetType().GetProperty("Medizin", innen)!.SetValue(x, 0); g.GetType().GetProperty("Medizin", innen)!.SetValue(g, vorrat);
                        int vorher = t.Gruppen.Sum(x => x.Medizin), zahlVor = t.Gruppen.Count;
                        gehHin.Invoke(t, new object?[] { g, null, ziel, h, new List<Mitglied> { g.Lebende.Last() } });
                        int nachher = t.Gruppen.Sum(x => x.Medizin);
                        var e = faelle.GetValueOrDefault((vorrat, leicht));
                        faelle[(vorrat, leicht)] = (e.Zahl + 1, e.Mehr + (nachher > vorher ? 1 : 0), e.Weniger + (nachher < vorher ? 1 : 0), e.Bsp ?? (nachher != vorher ? $"Spiel {nr}: vorher {vorher}, nachher {nachher} ({t.Gruppen.Count - zahlVor} neue Gruppe)" : null));
                        Console.WriteLine($"Spiel {nr} Vorrat {vorrat} leicht={leicht}: vorher {vorher}, nachher {nachher}"); Console.Out.Flush();
                        throw new OperationCanceledException();
                    });
                }
                catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; if (i is not OperationCanceledException) Console.WriteLine($"{nr}: {i.GetType().Name} {Graph.Kurz(i.Message, 120)} {string.Join(" < ", new System.Diagnostics.StackTrace(i, true).GetFrames().Take(5).Select(f => f.GetMethod()?.Name + ":" + f.GetFileLineNumber()))}"); }
            }
        foreach (var (s, v) in faelle) Console.WriteLine($"Vorrat {s.Vorrat} leicht={s.Leicht}: {v.Zahl} Fälle, danach mehr {v.Mehr}, weniger {v.Weniger}  {v.Bsp}");
    }
}
