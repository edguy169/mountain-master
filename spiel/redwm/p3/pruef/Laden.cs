using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;
using System.Text.Json.Nodes;
namespace Pruef;

// Speichern und laden, dann beide Welten gleich bespielen und vergleichen.
public static class Laden
{
    static string Unterschied(JsonNode? a, JsonNode? b, string pfad)
    {
        if (a is JsonObject ao && b is JsonObject bo) { foreach (var key in ao.Select(x => x.Key).Union(bo.Select(x => x.Key))) { var u = Unterschied(ao[key], bo[key], pfad + "." + key); if (u != null) return u; } return null; }
        if (a is JsonArray aa && b is JsonArray ba) { if (aa.Count != ba.Count) return $"{pfad} Laenge {aa.Count}/{ba.Count}"; for (int i = 0; i < aa.Count; i++) { var u = Unterschied(aa[i], ba[i], pfad + $"[{i}]"); if (u != null) return u; } return null; }
        var (x, y) = (a?.ToJsonString() ?? "null", b?.ToJsonString() ?? "null"); return x == y ? null : $"{pfad}: {x[..Math.Min(80, x.Length)]} / {y[..Math.Min(80, y.Length)]}";
    }
    static string Diff(Karrierewelt a, Karrierewelt b) => Unterschied(a.Speichern(), b.Speichern(), "");
    public static void Lauf()
    {
        int punkte = 0, gleichSofort = 0, gleichDanach = 0, wochen = Start.Zahl("--wochen", 20); var lagen = new SortedDictionary<string, int>(); var uhr = System.Diagnostics.Stopwatch.StartNew();
        string[] leben = { "profi", "leiter", "familie", "reich" };
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 4) && uhr.Elapsed.TotalMinutes < 8; saat++)
        {
            var l = leben[saat % 4]; var k = Bau.Neu(saat, 120, l); var r = new Random((int)saat);
            try
            {
                for (int runde = 0; runde < Start.Zahl("--runden", 5) && k.SpielerLebt && uhr.Elapsed.TotalMinutes < 8; runde++)
                {
                    int vor = 5 + r.Next(30); for (int w = 0; w < vor && k.SpielerLebt; w++) { Affe.Woche(k, r, l); k.Weiter(7); }
                    // an einem beliebigen Tag mit offenen Fragen oder unterwegs speichern
                    for (int t = 0; t < 40 && k.SpielerLebt && k.Fragen.Offen.Count == 0 && k.Lage == Lebenslage.Zuhause; t++) k.Weiter(1);
                    var b = Bau.NachDemLaden(k); punkte++; string lage = k.Lage + (k.Fragen.Offen.Count > 0 ? " offene Fragen" : ""); lagen[lage] = lagen.GetValueOrDefault(lage) + 1;
                    var d = Diff(k, b); if (d == null) gleichSofort++; else { Console.WriteLine($"SOFORT ungleich saat {saat} {k.Heute:yyyy-MM-dd} {d}"); break; }
                    int s = r.Next(); var (ra, rb) = (new Random(s), new Random(s)); bool gleich = true;
                    for (int w = 0; w < wochen && gleich && k.SpielerLebt; w++)
                    {
                        Affe.Woche(k, ra, l); Affe.Woche(b, rb, l);
                        for (int t = 0; t < 7 && gleich; t++) { k.Weiter(1); b.Weiter(1); if (Weltprobe.Stand(k) != Weltprobe.Stand(b)) { gleich = false; Console.WriteLine($"DANACH ungleich saat {saat} {l} gespeichert {lage}, {w * 7 + t} Tage spaeter {k.Heute:yyyy-MM-dd}: {Diff(k, b)}"); } }
                    }
                    if (gleich) gleichDanach++; else break;
                }
            }
            catch (Exception e) { Affe.Fehler("laden saat " + saat, e); Console.WriteLine($"ABSTURZ bei saat {saat} {k.Heute:yyyy-MM-dd}"); }
        }
        Console.WriteLine($"speicherpunkte {punkte} sofort gleich {gleichSofort} danach gleich {gleichDanach} " + string.Join(", ", lagen.Select(x => x.Key + "=" + x.Value)));
        foreach (var (w, (n, d)) in Affe.Abstuerze) Console.WriteLine($"{n}x ABSTURZ {w}\n{d[..Math.Min(1400, d.Length)]}");
    }
}
