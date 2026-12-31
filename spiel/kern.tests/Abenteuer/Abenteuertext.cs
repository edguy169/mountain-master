using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;

namespace MountainMaster.Tests.Abenteuer;

/// <summary>Macht aus einem Ereignis einen Satz für den Textlauf: vorläufig der Anlass aus der Liste, bis die Sätze geschrieben sind.</summary>
internal static class Abenteuertext
{
    public static string Satz(Spielkern k, Kern.Abenteuer.Abenteuer t, Abenteuerereignis e)
    {
        string anlass = Abenteuerereignisse.Finde(e.Kennung)?.Anlass ?? Kern.Entscheiden.Bergereignisse.Hole(e.Kennung).Anlass; return "[" + anlass + (e.Beteiligte.Count + e.Werte.Count > 0 ? ": " + string.Join(", ", e.Beteiligte.Select(n => k.Kartei[n].Vorname).Concat(e.Werte.Select(w => w.ToString()))) : "") + "]";
    }
}
