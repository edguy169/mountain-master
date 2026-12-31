using MountainMaster.Kern.Seiten;

namespace Red5;

/// <summary>Ein Begleiter stirbt unterwegs (erzwungen): Was steht am Ende im Bericht?</summary>
public static class Tod
{
    private sealed class Fertig : Exception { }
    public static void Lauf(int ab, int zahl)
    {
        int proben = 0, ohneName = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int saat = ab; saat < ab + zahl && uhr.Elapsed.TotalSeconds < 500; saat++)
        {
            using var t = new Zwilling(saat, false); string name = null; bool expedition = false; int warten = new Random(saat).Next(1, 6), n = 0;
            t.Nach = z =>
            {
                var k = z.Kern;
                if (name is null && (z.Seite == Seitennamen.AmBerg || z.Seite == Seitennamen.Expedition))
                {
                    var leute = k.Expedition is { } x ? x.Da.Where(l => !l.M.Spieler && l.M.Lebt).Select(l => l.M).ToList() : k.Bergtour?.Gruppen.SelectMany(g => g.Leute).Where(m => !m.Spieler && m.Lebt).ToList();
                    if (leute is { Count: > 0 } && ++n >= warten) { expedition = k.Expedition is not null; name = k.Kartei.Finde(leute[0].Nummer)!.Vorname; Wechsel.Toete(leute[0].Koerper, new()); }
                }
                if (name is not null && z.Seite == Seitennamen.Bericht)
                {
                    var zeilen = z.Werte["zeilen"]!.AsArray().Select(q => $"{q!["name"]}: {q["wert"]}").ToList(); proben++;
                    var mit = zeilen.Where(q => q.Contains(name)).ToList(); if (mit.Count == 0) ohneName++;
                    Console.WriteLine($"Saat {saat} {(expedition ? "Expedition" : "Tour")}, {name} tot: {(mit.Count == 0 ? "NICHT im Bericht. " + string.Join(" | ", zeilen) : string.Join(" | ", mit))}");
                    throw new Fertig();
                }
            };
            try { t.Spiele(); } catch (Fertig) { } catch (Exception ex) { Console.WriteLine($"Saat {saat}: {ex.GetType().Name} {ex.Message.Split('\n')[0]}"); }
        }
        Console.WriteLine($"{proben} Berichte nach einem Tod, {ohneName} ohne den Namen");
    }
}
