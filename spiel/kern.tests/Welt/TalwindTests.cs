using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Leiten;

namespace MountainMaster.Tests.Welt;

/// <summary>EICHEN Everest, zweiter Teil: tief im Tal weht halb so viel Wind, auf Graten und in freien Wänden bleibt er.</summary>
public static class TalwindTests
{
    private static Talwind T => KletterHilfe.Kern.Lagerregeln.Tal;

    [Pruefung]
    public static void Nur_tief_im_Tal_weht_weniger()
    {
        // Ein Tal von West nach Ost, 1 km breit, beide Seiten 1.000 m hoch. Dazu ein Becken, das nach Westen offen ist, eine freie Wand und eine Ebene
        Hoehengitter Gitter(Func<double, double, double> z) { var a = new float[401 * 401]; for (int j = 0; j < 401; j++) for (int i = 0; i < 401; i++) a[j * 401 + i] = (float)z(i * 20 - 4000, j * 20 - 4000); return new Hoehengitter(20, 401, 401, a); }
        bool An(Hoehengitter h, double x, double y) => T.ImTal(h, x + 4000, y + 4000, h.An(x + 4000, y + 4000));
        var tal = Gitter((_, y) => 3000 + Math.Clamp(Math.Abs(y) - 500, 0, 1000)); Ist.Wahr(An(tal, 0, 0), "im Talgrund"); Ist.Wahr(!An(tal, 0, 1600), "nicht oben am Rand");
        var becken = Gitter((x, y) => 6000 + (x < 0 ? Math.Clamp(Math.Abs(y) - 500, 0, 1500) : Math.Clamp(Math.Sqrt(x * x + y * y) - 500, 0, 1500))); Ist.Wahr(An(becken, 300, 0), "in einem Becken, das nach einer Seite offen ist");
        var wand = Gitter((_, y) => 2000 + Math.Clamp(y * 2, 0, 1800)); Ist.Wahr(!An(wand, 0, 0) && !An(wand, 0, 400), "nicht am Fuß und nicht mitten in einer freien Wand"); Ist.Wahr(!An(Gitter((_, _) => 1000), 0, 0), "nicht in der Ebene");
        // Halb so viel Wind, sonst dasselbe Wetter
        var w = JahrTests.Daten is var d ? Wetter.Aus(d, 5) : null!; int sturm = 0; for (int t = 0; t < 400; t++) { var s = w.Schritt("KHUMBU_MAHALANGUR_HIMAL", 5400, new DateOnly(1963, 1, 1).AddDays(t), 1); var l = w.Weniger(s, .5); Ist.Wahr(Math.Abs(l.WindKmh - s.WindKmh / 2.0) <= .5 && l.Wind <= s.Wind && l.Gefuehlt >= s.Gefuehlt && l.Grad == s.Grad && l.SchneeCm == s.SchneeCm && l.Phase == s.Phase, "nur der Wind ist anders"); Ist.Gleich(s, w.Weniger(s, 1), "ohne Abzug dasselbe"); if (s.Wind == Windstufe.Sturm) { sturm++; Ist.Gleich(Windstufe.Kraeftig, l.Wind, "aus Sturm wird kräftiger Wind"); } }
        Ist.Wahr(sturm > 20, "Stürme gab es genug");
    }

    /// <summary>Am Everest liegen Basislager, Eisbruch und das Tal darüber geschützt, Südsattel und Grat nicht. Am Eiger bleibt es auf Westflanke und Nordwand, wie es war.</summary>
    [Pruefung]
    public static void Everest_im_Tal_und_Eiger_frei()
    {
        var eiger = Probenhilfe.Gelaende(Ort.Eiger); foreach (string r in new[] { "ROUTE_EIGER_WEST_FLANK", "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE" }) Ist.Gleich(0, eiger.Route(r)!.Felder.Count(f => f >= 0 && T.ImTal(eiger, f)), r + " bleibt im Wind");
        if (Ort.Karte(Ort.Everest) is null) { Console.WriteLine("       ohne die Karte vom Everest"); return; }
        using var k = EverestKarte.Kern()!; var g = k.Gelaende!; var weg = g.Route(EverestKarte.Sued)!.Felder.Where(f => f >= 0).ToArray(); double Anteil(double von, double bis) { var l = weg.Where(f => g.Z[f] >= von && g.Z[f] < bis).ToArray(); return l.Count(f => T.ImTal(g, f)) / (double)l.Length; }
        Console.WriteLine($"       Everest Süd, so viel vom Weg liegt geschützt: Eisbruch {100 * Anteil(5300, 6000):0} %, Tal darüber {100 * Anteil(6000, 6700):0} %, Lhotseflanke {100 * Anteil(6700, 7600):0} %, ab dem Südsattel {100 * Anteil(7850, 9000):0} %");
        Ist.Wahr(Anteil(5300, 6000) > .9 && Anteil(6000, 6700) > .9, "Eisbruch und Tal"); Ist.Gleich(0.0, Anteil(7850, 9000), "Südsattel und Grat");
        k.BaueWelt(1963, 4); int nah = 0, frei = 0; for (int t = 0; t < 60; t++) { var tag = new DateOnly(1963, 3, 10).AddDays(t); if (k.Unterwegs.Rechnung.V.Um(weg[0], tag, 12).Sturm) nah++; if (k.Welt!.Wetter.Um(k.Welt.Zone, g.Z[weg[0]], tag, 12).Wind >= Windstufe.Sturm) frei++; }
        Console.WriteLine($"       Sturmtage im Basislager, 60 Tage ab 10. März: {nah}, ohne den Schutz {frei}"); Ist.Wahr(nah < frei, "weniger Sturm im Basislager");
    }
}
