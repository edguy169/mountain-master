using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fern;

namespace MountainMaster.Tests.Eichen;

/// <summary>
/// Schnee und Lawinen über einer Route, ohne dass jemand unterwegs ist (LAWINEN, Vergleich vorher und nachher). Gezählt werden die Hänge, deren Lawinen die Route erreichen können, je mit ihrem eigenen Schnee, in der Saison des Bergs. Befehl: lawinenlage.
/// </summary>
public static class Lawinenlage
{
    public static void Lauf(string nur, int welten, TextWriter aus)
    {
        using var haupt = Bergmessung.Haupt(); aus.WriteLine("Berg        Hänge | Hangtage in % ruhig, mäßig, groß, sehr groß | Lawinen von selbst in 30 Tagen je Stufe | gute Tage oben %, Tage mit Schnee oben %, Schnee cm im Monat, längste Pause im Mittel | Tage, an denen jeder Hang höchstens mäßig ist %");
        foreach (string name in nur.Split(','))
        {
            var b = Messberge.Alle(name).First(); var blatt = MountainMaster.Kern.Karriere.Fern.Blattregal.Von(haupt).Hole(b.Karte); double[] stufen = new double[4], ab = new double[4]; double tage = 0, gut = 0, schnee = 0, cm = 0, pausen = 0, pausenzahl = 0, ruhig = 0; int haenge = 0;
            for (int w = 0; w < welten; w++)
            {
                var k = Vergleich.FuerBlatt(haupt, blatt, b.Jahr, 9000 + w); var g = k.Gelaende!; var welt = k.Welt!; var gef = k.Unterwegs.Gefahren; var r = g.Route(b.Route)!; var h = r.Felder.Distinct().SelectMany(gef.Haenge.Ueber).Distinct().ToArray(); haenge = h.Length;
                int bis = b.Monate.Bis < b.Monate.Von ? b.Monate.Bis + 12 : b.Monate.Bis; if (b.Expedition is not null) bis = Math.Max(bis, b.Monate.Von + 2); var von = new DateOnly(b.Jahr, b.Monate.Von, 1); var ende = von.AddMonths(bis - b.Monate.Von + 1); double oben = g.Z[r.Felder[^1]]; int pause = 0;
                for (var t = von; t < ende; t = t.AddDays(1))
                {
                    tage++; var wetter = welt.Wetter.Tag(welt.Zone, oben, t); if (Wetter.GuterTag(wetter)) gut++; int s = wetter.Sum(x => x.SchneeCm); cm += s; if (s > 0) { schnee++; if (pause > 0) { pausen += pause; pausenzahl++; } pause = 0; } else pause++;
                    var lage = welt.Schnee.Lage(t, 12); int hoechste = 0; foreach (uint x in h) { var st = lage.Lawinenstufe(gef.Haenge.Feld(x)); stufen[(int)st]++; ab[(int)st] += gef.R.VonSelbst(st); hoechste = Math.Max(hoechste, (int)st); } if (hoechste <= 1) ruhig++;
                }
            }
            double alle = Math.Max(1, stufen.Sum()); aus.WriteLine($"{name,-11} {haenge,5} | {string.Join(", ", stufen.Select(x => (100 * x / alle).ToString("0.0")))} | {string.Join(", ", ab.Select(x => (30 * x / tage).ToString("0.000")))} | {100 * gut / tage:0}, {100 * schnee / tage:0}, {30 * cm / tage:0}, {pausen / Math.Max(1, pausenzahl):0.0} | {100 * ruhig / tage:0}");
        }
    }
}
