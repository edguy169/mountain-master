using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Umziehen und Kinder (P197, P199, P200, P205).</summary>
public static class FamilieTests
{
    private static Karrierewelt Neu(string? ort = null, string land = "GERMAN")
    {
        var k = Weltprobe.Neu(240, 2, Themenwahl.Nur("leute"), true);
        if (ort is not null) { var ich = k.Bestand[k.Spieler].Kletterer; (ich.Land, ich.Heimat) = (land, ort); }
        return k;
    }

    [Pruefung]
    public static void Umziehen_kostet_so_viel_wie_in_der_Vorlage()
    {
        // Vorlage umziehen_probe, die Entfernungen misst das Spiel selbst, deshalb nur ungefähr
        var k = Neu("Berlin"); string Ort(string teil) => k.Leute.Wohnorte.First(o => o.Contains(teil, StringComparison.Ordinal));
        foreach (var (von, nach, wohnung, leute, umzug, fahrt) in new[] { ("Berlin", "München", "klein", 1, 462, 52), ("München", "Innsbruck", "gross", 4, 504, 42), ("München", "Chamonix", "haus", 4, 1272, 179), ("München", "Vancouver", "klein", 1, 1000, 1202) })
        {
            k.Bestand[k.Spieler].Kletterer.Heimat = Ort(von);
            var u = k.Leute.Umzug(k.Spieler, Ort(nach), wohnung, leute);
            Console.WriteLine($"  {von} nach {nach}: {u.Umzug} und {u.Fahrt}, Vorlage {umzug} und {fahrt}");
            Ist.Wahr(u.Geht && Math.Abs(u.Umzug - umzug) <= umzug * .12 + 12 && Math.Abs(u.Fahrt - fahrt) <= fahrt * .25 + 10, $"{von} nach {nach}: {u}");
        }
    }

    [Pruefung]
    public static void Umziehen_geht_am_Monatsanfang_und_nicht_ueber_die_Grenze_im_Osten()
    {
        var k = Neu(); int w = k.Spieler; k.Bestand[w].Kletterer.Heimat = k.Leute.Wohnorte.First(o => o.Contains("München", StringComparison.Ordinal)); k.Bestand[w].Kletterer.Land = "GERMAN";
        string ziel = k.Leute.Wohnorte.First(o => o.Contains("Innsbruck", StringComparison.Ordinal)); DateOnly? am = null;
        k.Verteiler.Hoere<Umgezogen>("pruefung", m => { if (m.Wer == w) am = k.Heute; });
        Ist.Wahr(k.Leute.PlaneUmzug(w, ziel), "nach Österreich darf er");
        Weltprobe.Laufe(k, k.Heute.AddMonths(8));
        Ist.Wahr(am is { Day: 1 }, "er ist an einem Ersten umgezogen"); Ist.Gleich(ziel, k.Bestand[w].Kletterer.Heimat, "Heimat"); Ist.Gleich("AUSTRIAN", k.Leute.Wohnland(w), "Wohnland");
        Ist.Gleich("GERMAN", k.Bestand[w].Kletterer.Land, "die Herkunft bleibt"); Ist.Gleich(am!.Value, k.Leute.WohntDortSeit(w), "seit wann");
        Ist.Wahr(!k.Leute.Umzug(w, k.Kern.Anlage.Namen.Orte("POLISH").First()).Geht, "nach Polen geht es 1963 nicht");
        Ist.Wahr(!k.Leute.Umzug(w, ziel).Geht, "dort wohnt er schon");
    }

    [Pruefung]
    public static void Ein_Kind_lernt_in_Stufen_und_klettert_mit_achtzehn_vielleicht_selbst()
    {
        var k = Weltprobe.Neu(200, 20, Themenwahl.Nur("leute"), true); int w = k.Spieler, klettern = 0, geuebte = 0; const int N = 60;
        k.Verteiler.Hoere<KindKlettert>("pruefung", m => { if (m.Elternteil == w) { klettern++; Ist.Gleich(w, k.Leute.Elternteil(m.Wer), "wessen Kind"); Ist.Gleich(18, k.Bestand.Alter(m.Wer), "Alter"); } });
        for (int nr = 1; nr <= N; nr++) k.Leute.MerkeKind(w, nr, new DateOnly(1950, 5, 5));
        Ist.Wahr(k.Leute.Kind(w, 1) is { Alter: 12, Stufen: 0 }, "zwölf Jahre alt, noch nie mit");
        for (int nr = 1; nr <= N; nr += 2) { for (int i = 0; i < 8; i++) k.Leute.KindMitnehmen(w, nr); if (k.Leute.Kind(w, nr)!.Stufen > 0) geuebte++; }
        Ist.Wahr(geuebte is > N / 4 and < N / 2, $"die meisten haben Lust und lernen etwas, hier {geuebte} von {N / 2}");
        Ist.Gleich(k.Leute.Kind(w, 1), Weltprobe.NachDemLaden(k).Leute.Kind(w, 1), "auch nach dem Laden");
        Weltprobe.Laufe(k, new DateOnly(1968, 5, 10));
        Console.WriteLine($"  Von {N} Kindern, die Hälfte davon oft mitgenommen, klettern {klettern} selbst");
        Ist.Wahr(klettern is > 0 and < N / 2, $"manche klettern selbst, hier {klettern}");
    }
}
