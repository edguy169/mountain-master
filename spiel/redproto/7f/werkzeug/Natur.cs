using System.Text.Json;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Liste 1, Teil a: in echten Spielen an vielen Stellen speichern, laden und alles vergleichen (ohne etwas zu verstellen).</summary>
public static class Natur
{
    private sealed class Treffer { public int Zahl; public string Beispiel; public string Wo; }
    public static void Lauf(string art, int ab, int zahl, int jeder, string datei, int sekunden)
    {
        var alle = new SortedDictionary<string, Treffer>(); var fehler = new List<string>(); int punkte = 0, spiele = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        var ziel = Laeufe.Neu(2);
        var ziele = new List<string>(); using (var k0 = Laeufe.Neu(1)) ziele = k0.Abenteuerliste.Select(x => x.Ziel).ToList();
        for (int i = ab; i < ab + zahl && uhr.Elapsed.TotalSeconds < sekunden; i++)
        {
            int n = 0; spiele++;
            void Halt(Spielkern k, string wo)
            {
                if (uhr.Elapsed.TotalSeconds > sekunden) return;
                if (n++ % jeder != 0 && !wo.EndsWith(":ende") && !wo.EndsWith(":danach") && !wo.EndsWith("frage") && !wo.EndsWith(":not")) return;
                punkte++; Graph.Grenze = 3000;
                try
                {
                    var j = JsonSerializer.Serialize(k.Speicherstand()); ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(j));
                    foreach (var u in Graph.Vergleiche(k, ziel))
                    {
                        if (!alle.TryGetValue(u.Feld, out var t)) alle[u.Feld] = t = new Treffer { Beispiel = $"{u.Pfad}: {u.Vorher}  ->  {u.Nachher}", Wo = $"{art} {i}, Haltepunkt {n} ({wo})" };
                        t.Zahl++;
                    }
                    if (punkte % 4 == 0) Schreibe();
                }
                catch (Exception e) { Schreibe(); fehler.Add($"{art} {i}, Haltepunkt {n} ({wo}): {e.GetType().Name}: {Graph.Kurz(e.Message, 300)} {Graph.Kurz((e.InnerException ?? e).StackTrace, 600)}"); }
            }
            try
            {
                switch (art)
                {
                    case "knopf": Laeufe.Knoepfe(i, i % 4 == 3 ? null : i % 3, Halt); break;
                    case "abenteuer": Laeufe.Abenteuer(i, ziele[i % ziele.Count], Halt); break;
                    case "expedition": Laeufe.Expedition(i, Halt); break;
                    case "szenen": Laeufe.Szenen(i, Halt); break;
                    case "kindheit": Laeufe.Kindheit(i, Halt); break;
                }
            }
            catch (Exception e) { fehler.Add($"Spiel {art} {i} abgebrochen: {e.GetType().Name}: {Graph.Kurz(e.Message, 300)} {Graph.Kurz((e.InnerException ?? e).StackTrace, 600)}"); }
            Schreibe();
        }
        void Schreibe()
        {
        using var w = new StreamWriter(datei);
        w.WriteLine($"# {art}: Spiele {ab} bis {ab + spiele - 1} ({spiele}), {punkte} Haltepunkte, {uhr.Elapsed.TotalSeconds:0} s, {alle.Count} Felder mit Unterschied, {fehler.Count} Fehler");
        foreach (var (f, t) in alle) w.WriteLine($"{f}\t{t.Zahl}\t{t.Wo}\t{t.Beispiel.Replace('\n', ' ')}");
        foreach (var f in fehler) w.WriteLine("FEHLER\t" + f.Replace('\n', ' '));
        }
        Schreibe();
    }
}
