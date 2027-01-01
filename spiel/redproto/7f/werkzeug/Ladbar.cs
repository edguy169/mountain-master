using System.Text.Json;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Ohne etwas zu verstellen: an jedem Haltepunkt speichern und in einem anderen Kern laden. Was nicht lädt oder beim zweiten Speichern anders dasteht, wird gemeldet.</summary>
public static class Ladbar
{
    public static void Lauf(string nurArt, int ab, int sekunden, int jeder)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var ziel = Laeufe.Neu(2); int punkte = 0, fehler = 0, anders = 0, spiele = 0;
        var ziele = new List<string>(); using (var k0 = Laeufe.Neu(1)) ziele = k0.Abenteuerliste.Select(x => x.Ziel).ToList();
        var gemeldet = new Dictionary<string, int>(); var arten = nurArt.Split(',');
        for (int i = ab; uhr.Elapsed.TotalSeconds < sekunden && i < ab + 5000; i++)
        {
            string art = arten[(i - ab) % arten.Length]; int n = 0, schritt = 0; spiele++;
            void Melde(string wo, string was) { var key = was.Length > 90 ? was[..90] : was; gemeldet[key] = gemeldet.GetValueOrDefault(key) + 1; if (gemeldet[key] <= 3) Console.WriteLine($"{art} {i} Halt {schritt} {wo}: {was}"); }
            void Halt(Spielkern k, string wo)
            {
                if (uhr.Elapsed.TotalSeconds > sekunden) throw new OperationCanceledException();
                schritt++; if (n++ % jeder != 0 && !wo.EndsWith("frage") && !wo.EndsWith(":ende") && !wo.EndsWith(":not")) return; punkte++;
                string j1; try { j1 = JsonSerializer.Serialize(k.Speicherstand()); } catch (Exception e) { fehler++; Melde(wo, "SPEICHERN " + Kette(e)); return; }
                try { ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(j1)); }
                catch (Exception e) { fehler++; Melde(wo, "LADEN " + Kette(e)); return; }
                string j2 = JsonSerializer.Serialize(ziel.Speicherstand());
                if (j1 != j2) { anders++; int p = 0; while (p < Math.Min(j1.Length, j2.Length) && j1[p] == j2[p]) p++; Melde(wo, "ZWEITES SPEICHERN ANDERS ab " + j1[Math.Max(0, p - 120)..Math.Min(j1.Length, p + 60)] + " <> " + j2[Math.Max(0, p - 20)..Math.Min(j2.Length, p + 60)]); }
            }
            try
            {
                switch (art)
                {
                    case "knopf": Laeufe.Knoepfe(i, i % 4 == 3 ? null : i % 3, Halt); break;
                    case "abenteuer": Laeufe.Abenteuer(i, ziele[i % ziele.Count], Halt); break;
                    case "expedition": Laeufe.Expedition(i, Halt); break;
                    case "szenen": Laeufe.Szenen(i, Halt); break;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Console.WriteLine($"SPIEL {art} {i} abgebrochen nach Halt {schritt}: {Kette(ex)}"); }
        }
        Console.WriteLine($"SUMME {nurArt} ab {ab}: {spiele} Spiele, {punkte} mal gespeichert und geladen, {fehler} Fehler, {anders} anders, {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var (k, v) in gemeldet.OrderByDescending(p => p.Value)) Console.WriteLine($"  {v}x {k}");
    }
    private static string Kette(Exception e)
    {
        var s = ""; for (var x = e; x != null; x = x.InnerException) s += x.GetType().Name + ": " + Graph.Kurz(x.Message, 200) + " @ " + Graph.Kurz(string.Join(" / ", (x.StackTrace ?? "").Split('\n').Take(4).Select(z => z.Trim().Replace("at MountainMaster.Kern.", ""))), 500) + " || "; return s;
    }
}
