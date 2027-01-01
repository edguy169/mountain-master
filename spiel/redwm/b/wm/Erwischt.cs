using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MountainMaster.Kern.Karriere;

// Angezeigte Gefahr, erwischt zu werden (Frage "ohne Genehmigung gehen") gegen 1000 Würfe derselben Fahrt.
// Gesucht wird ein Berg, an dem gerade mindestens zwei Expeditionen sind. Die eine Fahrt wird nur für die Messung als heimlich eingetragen.
static class Erwischtprobe
{
    const BindingFlags B = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    public static void Zeige(int leute, int saat)
    {
        var (k, x) = Gleich.Welt(Art.Spieler, leute, saat);
        var fragen = new Dictionary<string, int>();
        for (var t = new DateOnly(1963, 4, 1); t < new DateOnly(1975, 1, 1); t = t.AddMonths(1))
        {
            Gleich.Bis(k, t, fragen);
            var g = k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.AmBerg && f.Art == Fahrtart.Expedition).GroupBy(f => f.Ziel).Where(a => a.Count() >= 2).OrderByDescending(a => a.Count()).FirstOrDefault();
            if (g is null || k.Zeit.WerIstAm(g.Key).Count(y => y.Art == Fahrtart.Expedition) < 2) continue;
            var f0 = g.First(); var exp = k.Expeditionen; var typ = exp.GetType();
            int andere = k.Zeit.WerIstAm(f0.Ziel).Count(y => y.Nr != f0.Nr && y.Art == Fahrtart.Expedition);
            var karte = (System.Collections.IDictionary)typ.GetField("_heimlich", B)!.GetValue(exp)!;
            var ht = typ.GetNestedType("Heimlichfahrt", B)!; var wot = ht.GetProperty("Wo")!.PropertyType;
            var r = typ.GetProperty("R", B)?.GetValue(exp) ?? typ.GetField("R", B)!.GetValue(exp)!;
            var erwischt = r.GetType().GetMethod("Erwischt", B)!;
            var wurf = typ.GetMethod("FliegtAuf", B)!;
            foreach (var wo in new[] { "Abgelegen", "Bekannt" })
            {
                var w = Enum.Parse(wot, wo);
                double gezeigt = (double)erwischt.Invoke(r, new object[] { w, 0, false })!;
                int n = 0;
                for (int i = 0; i < 2000; i++)
                {
                    karte[f0.Nr] = Activator.CreateInstance(ht, w, 0, "", false);
                    if (wurf.Invoke(exp, new object[] { f0 }) is not null) n++;
                }
                karte.Remove(f0.Nr);
                Console.WriteLine($"{k.Heute}: {k.Regeln.Berge[f0.Ziel].Name}, weitere Expeditionen {andere}, {wo}: angezeigt {Math.Round(100 * gezeigt)} %, gewürfelt {n / 20.0} % (2000 Würfe)");
            }
            return;
        }
        Console.WriteLine("bis 1975 nie zwei Expeditionen gleichzeitig am selben Berg");
    }
}
