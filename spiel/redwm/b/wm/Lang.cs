// Lange Welt: zählt alle geworfenen Fehler (auch gefangene) und vergleicht Gruppen.
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;
public static class Lang
{
    public static void Lauf(int leute, long saat, int bisJahr)
    {
        var fehler = new Dictionary<string, int>();
        AppDomain.CurrentDomain.FirstChanceException += (_, a) =>
        {
            var wo = new System.Diagnostics.StackTrace(a.Exception, false).GetFrame(0)?.GetMethod();
            string s = $"{a.Exception.GetType().Name} in {wo?.DeclaringType?.Name}.{wo?.Name}: {a.Exception.Message}";
            lock (fehler) fehler[s] = fehler.GetValueOrDefault(s) + 1;
        };
        var k = Weltprobe.Neu(leute, saat, mitSpieler: true);
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int j = 1964; j <= bisJahr; j++)
        {
            try { Weltprobe.Laufe(k, new DateOnly(j, 1, 1)); } catch (Exception e) { Console.WriteLine($"ABBRUCH {j}: {e}"); break; }
            var erw = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && k.Bestand.Lebt(p.Nummer) && k.Bestand.Alter(p.Nummer) >= 20).ToList();
            if (j % 5 == 0 || j == 1964) Console.WriteLine($"{j}: {uhr.Elapsed.TotalSeconds:0}s, Lebende {k.Bestand.AnzahlLebende}, erwachsene Kletterer {erw.Count}, mit Partner {erw.Count(p => k.Beziehungen.HatPartner(p.Nummer))}, Konto im Minus {erw.Count(p => k.Geld.Konto(p.Nummer) < 0)}, Fehler bisher {fehler.Values.Sum()}");
            if (uhr.Elapsed.TotalMinutes > 18) break;
        }
        Console.WriteLine("Geworfene Fehler: " + (fehler.Count == 0 ? "keine" : ""));
        foreach (var f in fehler.OrderByDescending(x => x.Value)) Console.WriteLine($"  {f.Value}x {f.Key}");
        // Reihenfolge: die Anfangsleute nach Nummer in drei Dritteln, Touren je Lebensjahr seit 1963
        var anfang = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Nummer != k.Spieler).OrderBy(p => p.Nummer).Take(leute - 1).ToList();
        for (int d = 0; d < 3; d++)
        {
            var g = anfang.Skip(d * anfang.Count / 3).Take(anfang.Count / 3).ToList();
            Console.WriteLine($"Drittel {d + 1}: {g.Count} Leute, Touren Mitte {g.Select(p => k.Ruhm.TourenVon(p.Nummer).Count).Order().ElementAt(g.Count / 2)}, Schnitt {g.Average(p => k.Ruhm.TourenVon(p.Nummer).Count):0.0}, tot {g.Count(p => !k.Bestand.Lebt(p.Nummer))}");
        }
        // Prüfsteine: Tote in Fahrten
        int toteFahren = k.Fahrten.Alle.Where(f => f.Stand != Fahrtstand.Vorbei).Sum(f => f.Leute.Count(w => !k.Bestand.Lebt(w)));
        var doppelt = k.Fahrten.Alle.Where(f => f.Stand is Fahrtstand.Hinreise or Fahrtstand.AmBerg or Fahrtstand.Rueckreise).SelectMany(f => f.Leute).GroupBy(x => x).Count(g => g.Count() > 1);
        Console.WriteLine($"Tote in offenen Fahrten {toteFahren}, Leute in zwei laufenden Fahrten {doppelt}");
    }
}
