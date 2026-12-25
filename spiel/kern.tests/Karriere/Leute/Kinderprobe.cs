using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere.Leute;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Zum Ansehen: die festen Touren der Kindheit auf unseren Karten (WM-KIND).</summary>
public static class Kinderprobe
{
    public static void Zeige(string datei, TextWriter aus)
    {
        var kern = new Spielkern(Ort.Wurzel(), 1); kern.Starte();
        foreach (string z in File.ReadLines(datei))
        {
            using var d = JsonDocument.Parse(z); var t = Kindertouren.Lies(d.RootElement); if (kern.Gelaende?.Ordner != t.Karte) kern.Betrete(t.Karte); if (kern.Gelaende is not { } g) { aus.WriteLine("keine Karte " + t.Karte); continue; }
            var uhr = System.Diagnostics.Stopwatch.StartNew(); var f = Kindertouren.Felder(g, t); if (f is null || f.Length < 2) { aus.WriteLine($"KEIN WEG {t}"); continue; }
            kern.BaueWelt(1963, 1); var w = Weg.Ueber(g, f, kern.Unterwegs.Regeln, null, "x"); string Ort(int x) => string.Join("/", g.OrteAmFeld(x).Select(o => g.Orte[o].Art + ":" + g.Orte[o].Name)); var st = w.Stellen;
            aus.WriteLine($"{t.Karte[7..Math.Min(27, t.Karte.Length)]} {t.Ziel}{t.Route} | {g.Z[f[0]]:0} {Ort(f[0])} -> {g.Z[f[^1]]:0} {Ort(f[^1])} | {f.Length} Felder, {st.Count} Stellen, {w.LaengeM:0} m, +{w.Aufstieg:0} -{w.Abstieg:0} | Werte {string.Join("", st.Select(s => s.Wert))} | Gletscher {f.Count(x => g.Gletscher[x] != 0)} von {g.Gletscher.Count(x => x != 0)}, Eis {f.Count(x => g.Eis[x] > 0)}, Lawine {f.Count(x => g.StufeLawine[x] > 0)}, Stein {f.Count(x => g.StufeStein[x] > 0)} | min {st.Sum(s => s.Minuten):0} | {uhr.ElapsedMilliseconds} ms");
        }
    }
}
