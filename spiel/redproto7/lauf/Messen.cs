using System.Diagnostics;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Viele Spiele nacheinander, nur um Grenzen zu treffen und Abstürze zu sehen. messen art von sekunden</summary>
public static class Messen
{
    public static void Lauf(string art, int von, int sekunden)
    {
        var uhr = Stopwatch.StartNew(); int spiele = 0, fehler = 0; var gesehen = new HashSet<string>();
        string[] ziele = { null, "wadi_rum", "fraenkische", null };
        for (int nr = von; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            try
            {
                switch (art)
                {
                    case "knopf": { int n = MountainMaster.Tests.GanzeTour.Gebiete.Length; Laeufe.Knoepfe(nr, nr % (n + 1) == 0 ? null : nr % (n + 1) - 1, (k, w) => { }); } break;
                    case "expedition": Laeufe.Expedition(nr, (k, w) => { }); break;
                    case "abenteuer": Laeufe.Abenteuer(nr, null, (k, w) => { }); break;
                    case "szenen": Laeufe.Szenen(nr, (k, w) => { }); break;
                }
                spiele++;
            }
            catch (Exception e)
            {
                fehler++; var t = e; while (t.InnerException is not null) t = t.InnerException;
                string wo = string.Join(" < ", (t.StackTrace ?? "").Split('\n').Take(3).Select(x => x.Trim()));
                if (gesehen.Add(t.GetType().Name + wo)) Console.WriteLine($"FEHLER {art} {nr}: {t.GetType().Name}: {t.Message.Replace('\n', ' ')} | {wo}");
            }
            if ((spiele + fehler) % 20 == 0) Console.WriteLine($"{art} bis {nr}: {spiele} Spiele, {fehler} Fehler, {uhr.Elapsed.TotalSeconds:0} s");
        }
        Console.WriteLine($"ENDE {art} von {von}: {spiele} Spiele, {fehler} Fehler, {uhr.Elapsed.TotalSeconds:0} s");
    }
}
