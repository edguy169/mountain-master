using System.Diagnostics;
using MountainMaster.Kern;
namespace Red5F;
public static class Probe0
{
    public static void Lauf()
    {
        var u = Stopwatch.StartNew(); var k = Laeufe.Neu(1); Console.WriteLine($"Starte {u.ElapsedMilliseconds} ms"); u.Restart(); var k2 = Laeufe.Neu(2); Console.WriteLine($"Starte 2 {u.ElapsedMilliseconds} ms");
        foreach (var (was, a) in new (string, Action<Action<Spielkern, string>>)[] { ("knopf", h => Laeufe.Knoepfe(3, null, h)), ("abenteuer", h => Laeufe.Abenteuer(1, null, h)), ("exp", h => Laeufe.Expedition(1, h)), ("everest", h => Laeufe.Expedition(3, h)), ("szenen", h => Laeufe.Szenen(1, h)) })
        {
            u.Restart(); int n = 0; var arten = new SortedDictionary<string, int>(); Spielkern letzter = null; var zeiten = new List<double>(); var vorher = 0.0;
            try
            {
                a((kern, art) => { n++; arten[art] = arten.GetValueOrDefault(art) + 1; if (n % 20 == 1) { var s = Stopwatch.StartNew(); var st = kern.Speicherstand(); var t1 = s.Elapsed.TotalMilliseconds; s.Restart(); var j = System.Text.Json.JsonSerializer.Serialize(st); k2.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(j)); Console.WriteLine($"  {art} speichern {t1:0} ms, laden {s.Elapsed.TotalMilliseconds:0} ms, {j.Length / 1024} KB"); } });
            }
            catch (Exception e) { Console.WriteLine("  FEHLER " + e); }
            Console.WriteLine($"{was}: {n} Haltepunkte in {u.Elapsed.TotalSeconds:0.0} s: {string.Join(", ", arten.Select(x => x.Key + " " + x.Value))}");
        }
    }
}
