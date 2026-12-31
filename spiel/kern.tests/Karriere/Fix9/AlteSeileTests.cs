using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Fix9;

/// <summary>Anfrage 68: Alte Fixseile bremsen die Welt nicht mehr.</summary>
public static class AlteSeileTests
{
    /// <summary>Einschläge werden nur dort genau gerechnet, wo der Wurf unter dieser Grenze liegt. Deshalb darf nie etwas darüber liegen, auch nicht unter Hängen, die gerade abgegangen sind.</summary>
    [Pruefung]
    public static void Nie_droht_mehr_als_die_Grenze()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); using var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "die Karte"); k.BaueWelt(1963, 1); var g = k.Gelaende!; var u = k.Unterwegs.Gefahren; var arten = Enum.GetValues<Einschlag>().Where(a => a != Einschlag.Klein).ToArray();      // kleine Lawinen haben ihren eigenen Wurf je Flanke und brauchen diese Grenze nicht (LAWINEN L4)
         var z = new Kern.Zufall(3); int da = 0;
        for (int i = 0; i < 60000; i++)
        {
            int f = (int)z.RandInt(0, g.N - 1); var tag = new DateOnly(1963, 1, 1).AddDays((int)z.RandInt(0, 700)); double uhr = z.RandInt(0, 23); if (i % 50 == 0 && g.LawinenHang[f] != 0) u.GehtAb(g.LawinenHang[f], tag, uhr);
            var e = u.Echt(f, tag, uhr); foreach (var a in arten) { double p = e.Von(a); if (p > 0) da++; if (p > u.Hoechstens(f, a)) throw new PruefungFehlt($"{a} auf Feld {f}: {p} über {u.Hoechstens(f, a)}"); }
        }
        Console.WriteLine($"       {da} mal drohte etwas, nie mehr als die Grenze"); Ist.Wahr(da > 5000, "es drohte oft genug etwas");
    }

    /// <summary>Zehn Jahre ohne Spieler: Das zehnte Jahr rechnet je Fahrt nicht länger als die ersten.</summary>
    [Pruefung]
    public static void Nach_zehn_Jahren_laeuft_die_Welt_so_schnell_wie_am_Anfang()
    {
        var k = Weltprobe.Neu(500); var zeit = new List<double>(); for (int j = 1963; j < 1973; j++) { var uhr = Stopwatch.StartNew(); Weltprobe.Laufe(k, new DateOnly(j + 1, 1, 1)); zeit.Add(uhr.Elapsed.TotalSeconds); Console.WriteLine($"       {j}: {uhr.Elapsed.TotalSeconds:0.0} s"); }
        double anfang = zeit.Take(3).Average(), ende = zeit.TakeLast(3).Average(); Ist.Wahr(ende <= anfang * 1.25 + .5, $"am Ende {ende:0.0} s je Jahr, am Anfang {anfang:0.0}");
    }
}
