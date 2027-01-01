using System.Reflection;
using MountainMaster.Tests;
namespace Red5F;

/// <summary>Alt 56: Hat eine Gruppe nach dem Laden noch ihren Anführer?</summary>
static class Anfuehrer
{
    public static void Lauf(string art, int ab, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var lade = typeof(GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance)!;
        int spiele = 0, geprueft = 0, weg = 0, fehler = 0; string bsp = "";
        for (int nr = ab; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            bool fertig = false; int klick = 0;
            Laeufe.Haken = t =>
            {
                klick++;
                if (fertig || t.Drueber is not null || t.Kern.Bergtour is not { } b || !b.Gruppen.Any(g => g.Leiter is not null)) return;
                fertig = true; int vorher = b.Gruppen.Count(g => g.Leiter is not null);
                try { lade.Invoke(t, null); } catch (TargetInvocationException) { fehler++; return; }
                geprueft++; if ((t.Kern.Bergtour?.Gruppen.Count(g => g.Leiter is not null) ?? 0) < vorher) { weg++; if (bsp == "") bsp = $"{art} {nr}, Halt {klick}"; }
            };
            try { Gleich.Spiele(art, nr); } catch (Exception) { }
            spiele++;
        }
        Console.WriteLine($"FERTIG {art}: {spiele} Spiele, {geprueft} mal mit Anführer geladen, {weg} mal danach ohne, {fehler} Ladefehler, Beispiel {bsp}");
    }
}
