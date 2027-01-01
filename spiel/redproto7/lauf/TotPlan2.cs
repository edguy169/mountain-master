using System.Reflection;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Einer stirbt, danach wird normal weitergespielt: Rechnet das Spiel selbst irgendwann neu, und steht der Tote im neuen Plan?</summary>
public static class TotPlan2
{
    private static object Lies(object o, string n) { var I = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; var f = o.GetType().GetField(n, I); return f is not null ? f.GetValue(o) : o.GetType().GetProperty(n, I)!.GetValue(o); }
    public static void Lauf(int bis, string art)
    {
        var I = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; int faelle = 0, neu = 0, mitTotem = 0; var bsp = new List<string>();
        for (int nr = 0; nr < bis; nr++)
        {
            var alt = new Dictionary<string, object>(); var felder = new[] { "PlanAuf", "PlanAb", "PlanZurueck" }; int tot = 0; object gruppe = null;
            void Halt(Spielkern k, string wo)
            {
                if (k.Bergtour is not { } t || k.Expedition is not null) return;
                if (tot == 0)
                {
                    var g = t.Gruppen.FirstOrDefault(x => x.Lebende.Count() >= 2); var o = g?.Leute.FirstOrDefault(l => l.Lebt && !l.Spieler); if (o is null) return;
                    k.Koerperregeln.Verunglueckt(o.Koerper, new MountainMaster.Kern.Bewegung.Unfall(MountainMaster.Kern.Bewegung.Unfallursache.Sturz, MountainMaster.Kern.Bewegung.Unfallfolge.Tot, 100, false), new Zufall(nr));
                    tot = o.Nummer; gruppe = g; foreach (var n in felder) alt[n] = Lies(g, n); faelle++; return;
                }
                foreach (var g in t.Gruppen.Where(x => ReferenceEquals(x, gruppe) && x.Leute.Any(l => l.Nummer == tot))) foreach (var n in felder)
                {
                    var p = (MountainMaster.Kern.Entscheiden.Streckenplan)Lies(g, n);
                    if (p is not null && !ReferenceEquals(p, alt[n])) { neu++; alt[n] = p; if (p.Wer.Contains(tot)) { mitTotem++; if (bsp.Count < 8) bsp.Add($"{art} {nr} bei {wo}: neuer {n} enthält den Toten {tot} (Plan für {string.Join(",", p.Wer)})"); } }
                }
            }
            try { if (art == "knopf") Laeufe.Knoepfe(nr, nr % 3, Halt); else Laeufe.Szenen(nr, Halt); } catch (Exception ex) { Console.WriteLine($"Spiel {nr}: {ex.GetType().Name} {ex.Message}"); }
        }
        Console.WriteLine($"{faelle} Gruppen mit einem Toten weitergespielt, vom Spiel neu gerechnete Pläne: {neu}, davon mit dem Toten darin: {mitTotem}"); foreach (var b in bsp) Console.WriteLine("  " + b);
    }
}
