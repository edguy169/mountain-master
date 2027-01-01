using System.Reflection;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Einer in der Gruppe ist tot: Rechnet die Planung der Gehzeiten ihn noch mit?</summary>
public static class TotPlan
{
    public static void Lauf(int bis)
    {
        var I = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; int faelle = 0, anders = 0; var schon = new HashSet<int>(); var bsp = new List<string>();
        for (int nr = 0; nr < bis && faelle < 60; nr++)
        {
            void Halt(Spielkern k, string wo)
            {
                if (schon.Contains(nr) || k.Bergtour is not { } t || k.Expedition is not null) return;
                var g = t.Gruppen.FirstOrDefault(x => x.Lebende.Count() >= 2); if (g is null || !wo.EndsWith(":start") && nr % 2 == 0) return;
                var opfer = g.Leute.Where(l => l.Lebt && !l.Spieler).OrderBy(l => l.Koerper.MitAlter(Faehigkeit.Ausdauer)).FirstOrDefault(); if (opfer is null) return; schon.Add(nr);
                k.Koerperregeln.Verunglueckt(opfer.Koerper, new MountainMaster.Kern.Bewegung.Unfall(MountainMaster.Kern.Bewegung.Unfallursache.Sturz, MountainMaster.Kern.Bewegung.Unfallfolge.Tot, 100, false), new Zufall(nr));
                var plane = t.GetType().GetMethod("Plane", I)!; var p = g.GetType().GetField("PlanAuf", I)!; var q = g.GetType().GetField("PlanAb", I)!;
                double[] Rechne() { p.SetValue(g, null); q.SetValue(g, null); plane.Invoke(t, new object[] { g, g.GetType().GetField("Gut", I)!.GetValue(g)! }); var a = p.GetValue(g)!; var b = q.GetValue(g)!; double H(object plan) => ((double[])(plan.GetType().GetProperty("StundenAb", I)?.GetValue(plan) ?? plan.GetType().GetField("StundenAb", I)!.GetValue(plan))!)[0]; return new[] { H(a), H(b) }; }
                var mit = Rechne(); int i = g.Leute.IndexOf(opfer); g.Leute.RemoveAt(i); var ohne = Rechne(); g.Leute.Insert(i, opfer); faelle++;
                Console.WriteLine($"Fall {faelle} Spiel {nr} {g.Leute.Count} Leute: {mit[0]:0.00}/{ohne[0]:0.00} {mit[1]:0.00}/{ohne[1]:0.00}"); if (Math.Abs(mit[0] - ohne[0]) > .01 || Math.Abs(mit[1] - ohne[1]) > .01) { anders++; if (bsp.Count < 6) bsp.Add($"Spiel {nr} ({wo}), {g.Leute.Count} Leute: hinauf {mit[0]:0.0} h mit Totem / {ohne[0]:0.0} h ohne, hinunter {mit[1]:0.0} / {ohne[1]:0.0}"); }
            }
            try { Laeufe.Szenen(nr, Halt); } catch (Exception ex) { Console.WriteLine($"Spiel {nr}: {ex.GetType().Name} {ex.Message} {Graph.Kurz((ex.InnerException ?? ex).StackTrace, 400)}"); }
        }
        Console.WriteLine($"{faelle} Fälle mit einem Toten, Planung anders als ohne ihn: {anders}"); foreach (var b in bsp) Console.WriteLine("  " + b);
    }
}
