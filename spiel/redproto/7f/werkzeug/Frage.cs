using System.Reflection;
using MountainMaster.Tests;
namespace Red5F;

/// <summary>Auf jeder Rückfrage speichern und laden und sehen, ob dieselbe Frage dasteht.</summary>
static class Frage
{
    public static void Lauf(string art, int ab, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var lade = typeof(GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var gesehen = new HashSet<string>(); int spiele = 0, fragen = 0, schlecht = 0;
        for (int nr = ab; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            Laeufe.Haken = t =>
            {
                if (t.Drueber != "frage" || uhr.Elapsed.TotalSeconds >= sekunden) return;
                fragen++; string titel = t.Werte["titel"]?.ToString() ?? "";
                try { lade.Invoke(t, null); }
                catch (TargetInvocationException e) { schlecht++; var m = e.InnerException!.Message; if (gesehen.Add(titel[..Math.Min(40, titel.Length)])) Console.WriteLine($"FRAGE {art} {nr}: '{titel}' -> {m[..Math.Min(260, m.Length)]}"); }
            };
            try { Gleich.Spiele(art, nr); } catch (Exception) { }
            spiele++;
        }
        Console.WriteLine($"FERTIG {art}: {spiele} Spiele, {fragen} Rückfragen geladen, {schlecht} abweichend, verschiedene {gesehen.Count}");
    }
}
