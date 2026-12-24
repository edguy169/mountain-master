using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Welche Geländehöhen das Spiel nimmt (S4.5c).</summary>
public static class HoehenTests
{
    [Pruefung]
    public static void Die_groebste_Stufe_mit_hoechstens_20_Metern_im_Klettergarten_die_feinste()
    {
        Ist.Gleich(2, Massiv.HoehenStufe(new[] { 80.0, 40, 20, 10, 5 }, false), "Eiger und Everest 20 m"); Ist.Gleich(1, Massiv.HoehenStufe(new[] { 32.0, 16, 8, 4 }, false), "Yosemite 16 m"); Ist.Gleich(0, Massiv.HoehenStufe(new[] { 20.0, 10, 5 }, false), "Wadi Rum 20 m");
        Ist.Gleich(5, Massiv.HoehenStufe(new[] { 64.0, 32, 16, 8, 4, 2 }, true), "Fränkische Schweiz 2 m"); Ist.Gleich(1, Massiv.HoehenStufe(new[] { 90.0, 45 }, false), "gibt es nichts Feines, die feinste");
        Ist.Gleich(20.0, Probenhilfe.Gelaende(Ort.Eiger).Hoehen!.Res, "am Eiger wirklich"); Ist.Gleich(16.0, Probenhilfe.Gelaende(Ort.Yosemite).Hoehen!.Res, "in Yosemite wirklich");
    }

    [Pruefung("gegend")]
    public static void In_der_Fraenkischen_Schweiz_zwei_Meter_und_wo_es_die_nicht_gibt_groeber()
    {
        long vorher = GC.GetTotalMemory(true); var uhr = Stopwatch.StartNew(); var g = Probenhilfe.Gelaende(Ort.Fraenkische); double s = uhr.Elapsed.TotalSeconds; var h = g.Hoehen!; long nachher = GC.GetTotalMemory(true); Ist.Gleich(2.0, h.Res, "zwei Meter je Punkt");
        // Das Gitter muss zu den Feldern passen, an den Felsen und auch im Wald, wo es die feine Stufe nicht gibt
        double[] Weg(Func<int, bool> welche) => Enumerable.Range(0, g.N).Where(welche).Select(f => (double)Math.Abs(h.An(g.X[f], g.Y[f]) - (g.ZMin[f] + g.ZMax[f]) / 2)).OrderBy(x => x).ToArray(); var alle = Weg(_ => true);
        Console.WriteLine($"       {g.N} Felder, geladen in {s:0.0} s, {(nachher - vorher) / 1e6:0} MB, Abstand zum Feld in der Mitte {alle[alle.Length / 2]:0.0} m, bei 99 % unter {alle[alle.Length * 99 / 100]:0} m");
        Ist.Wahr(Enumerable.Range(0, g.N).All(f => h.An(g.X[f], g.Y[f]) > 0), "nirgends ein Loch"); Ist.Wahr(alle[alle.Length / 2] < 3, "die Höhen passen zu den Feldern"); Ist.Wahr(h.An((h.Nx + 5) * h.Res, 100) == 0 && h.An(-5, -5) == h.An(0, 0), "daneben ist nichts");
    }
}
