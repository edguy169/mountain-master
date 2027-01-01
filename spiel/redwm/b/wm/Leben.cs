// Wie viele Touren haben die Leute, und wie sieht es beim Spieler aus?
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;

public static class Leben
{
    public static void Lauf(int leute, long saat, int jahre, Art art)
    {
        var (k, ich) = Gleich.Welt(art, leute, saat);
        Gleich.Bis(k, new DateOnly(1963 + jahre, 1, 1));
        var je = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer).Select(p => (p, n: k.Ruhm.TourenVon(p.Nummer).Count)).ToList();
        Console.WriteLine($"Kletterer {je.Count}, Touren je Kopf Mitte {je.Select(x => x.n).Order().ElementAt(je.Count / 2)}, ohne Fahrt {je.Count(x => x.n == 0)}, Höchstzahl {je.Max(x => x.n)}");
        var i = k.Bestand[ich];
        Console.WriteLine($"Ich {i.Name} {i.Kletterer.Land} {i.Kletterer.Alter(k.Heute)} Touren {k.Ruhm.TourenVon(ich).Count}");
        foreach (var g in je.GroupBy(x => x.p.Kletterer.Land).OrderByDescending(g => g.Count()).Take(12)) Console.WriteLine($"  {g.Key}: {g.Count()} Leute, Touren im Schnitt {g.Average(x => x.n):0.0}");
        Console.WriteLine($"  alle Touren: {string.Join(", ", k.Fahrten.Alle.GroupBy(f => (f.Art, f.Stand)).OrderBy(g => g.Key).Select(g => $"{g.Key.Art}/{g.Key.Stand} {g.Count()}"))}");
    }
}
