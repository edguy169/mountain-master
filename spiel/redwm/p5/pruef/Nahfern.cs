using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Tests.Karriere.Fern;
namespace Pruef;

// Dieselben Leute, dieselbe Route, dieselbe Tour: einmal auf der Karte (wie beim Spieler), einmal auf dem Blatt (wie bei allen anderen). Nutzt Vergleich.Beginne aus kern.tests.
public static class Nahfern
{
    public static void Lauf()
    {
        string gegend = Start.Opt("--gegend", "massiv_07_matterhorn"), auf = Start.Opt("--auf", "ROUTE_MATTERHORN_H_RNLI_RIDGE"), ab = Start.Opt("--ab", "MM_NEU_MATTERHORN_ABSTIEG"); int zahl = Start.Zahl("--zahl", 100);
        using var haupt = Vergleich.Karte(gegend); var blatt = Etappenblaetter.Baue(haupt);
        foreach (int stufe in Start.Opt("--stufen", "5,6").Split(',').Select(int.Parse))
        foreach (bool fern in new[] { false, true })
        {
            var t = new Vergleich.Fall("p5" + stufe, gegend, auf, ab, 1966, 8, 4, Schwerpunkt.Allrounder, stufe, false, 4, true);
            int oben = 0, tote = 0; double std = 0; var k = haupt;
            for (int i = 0; i < zahl; i++)
            {
                if (i % 10 == 0) { long saat = 5000 + i / 10; if (fern) k = Vergleich.FuerBlatt(haupt, blatt, 1966, saat); else k.BaueWelt(1966, saat); _ = k.Vorausschau; }
                k.VergissKoerper(); var tour = Vergleich.Beginne(k, haupt, t, i); tour.Laufe(); var a = Vergleich.Werte(tour); if (a.Oben) oben++; tote += a.Tote; std += a.Stunden;
            }
            Console.WriteLine($"{(fern ? "FERN" : "NAH ")} {auf} stufe {stufe}: oben {100.0 * oben / zahl:0} von 100, Tote {tote}, Stunden {std / zahl:0.0}");
        }
    }
}
