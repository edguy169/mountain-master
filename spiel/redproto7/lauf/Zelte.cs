using System.Reflection;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Bleibt die Zahl der brauchbaren Zelte unter dem, was das Material des Lagers hergibt? Nach jedem Tag geprüft.</summary>
public static class Zelte
{
    public static void Lauf(int sekunden)
    {
        var innen = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, lagertage = 0, kaputtTage = 0, mehr = 0, ohneMaterial = 0, neuNachBruch = 0; string bsp = "", bsp2 = ""; var bsp3 = new List<string>();
        for (int nr = 0; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            var vorher = new Dictionary<int, (int Brauchbar, int Kaputt, double Material)>(); int tag = 0;
            try
            {
                Laeufe.Expedition(nr, (k, wo) =>
                {
                    if (wo != "expedition" || k.Expedition is not { } x) return; tag++;
                    var buch = k.GetType().GetField("_lagerbuch", innen)!.GetValue(k); if (buch is null) return;
                    var alle = (System.Collections.IEnumerable)buch.GetType().GetProperty("Alle", innen)!.GetValue(buch)!;
                    var lager = alle.Cast<Lager>().Where(l => l.Besitzer == -1 && l.TourLaeuft && !l.Weg).GroupBy(l => l.Feld).ToDictionary(g => g.Key, g => g.First());
                    for (int i = 1; i < x.Lager.Count; i++)
                    {
                        var e = x.Lager[i]; if (!e.Steht || !lager.TryGetValue(e.Feld, out var l)) continue; lagertage++;
                        int br = l.BrauchbareZelte, ka = l.Zelte.Count - br; int traegt = (int)(e.MaterialKg / 4 + 1e-9);
                        int hier = x.Da.Count(p => p.Wo == i);
                        if (ka > 0) kaputtTage++;
                        if (hier > 0 && br * 2 > traegt + 1) { mehr++; if (bsp3.Count < 8) bsp3.Add($"Spiel {nr} Tag {tag} Lager {i}: {br} brauchbare + {ka} kaputte Zelte, Material {e.MaterialKg:F0} kg, {hier} Leute, Stufe {wo}"); if (traegt == 0) { ohneMaterial++; if (bsp == "") bsp = $"Spiel {nr} Tag {tag} Lager {i}: {br} brauchbare, {ka} kaputte Zelte, Material {e.MaterialKg:F0} kg, {hier} Leute"; } }
                        if (vorher.TryGetValue(i, out var v) && ka > 0 && br >= v.Brauchbar && ka > v.Kaputt && e.MaterialKg < v.Material) { neuNachBruch++; if (bsp2 == "") bsp2 = $"Spiel {nr} Tag {tag} Lager {i}: brauchbar {v.Brauchbar}->{br}, kaputt {v.Kaputt}->{ka}, Material {v.Material:F0}->{e.MaterialKg:F0} kg"; }
                        vorher[i] = (br, ka, e.MaterialKg);
                    }
                });
                spiele++;
            }
            catch (Exception ex) { Console.WriteLine($"{nr}: {Graph.Kurz((ex.InnerException ?? ex).Message, 120)}"); }
        }
        Console.WriteLine($"{spiele} Expeditionen, {lagertage} Lagertage, mit kaputten Zelten {kaputtTage}; bewohnt mit mehr Zeltplätzen als Material {mehr}, davon Material 0: {ohneMaterial}\n{bsp}\nKaputt gegangen und am selben Abend schon ersetzt: {neuNachBruch}\n{bsp2}\n{string.Join("\n", bsp3)}");
    }
}
