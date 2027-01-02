using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.Notfall.NotfalltourTests;

namespace MountainMaster.Tests.Notfall;

/// <summary>FIX-16: Kranke in geführten Gruppen, der zu schwere Rucksack und der Wind im Plan einer Expedition.</summary>
public static class Fix16Tests
{
    [Pruefung("test")]
    public static void Mit_einem_Fuehrer_von_dort_geht_nur_der_Kranke_hinunter()
    {
        foreach (bool traegt in new[] { false, true })
        {
            using var l = Eiger(33, 3, 1995, Westflanke, .3); l.Gruppe.Ortsfuehrer = true; var krank = l.Gruppe.Leute[2];
            if (traegt) Bricht(l, 2); else Bricht(l, 2, Stufe.Schwer, Zustandsart.Handgelenk); int vorher = l.Tour.Gruppen.Count; for (int i = 0; i < 4 && l.Tour.Gruppen.Count == vorher; i++) l.Tour.Schritt();
            Ist.Gleich(vorher + 1, l.Tour.Gruppen.Count, "die Gruppe teilt sich: " + Kurz(l)); var seine = l.Tour.Gruppen.First(g => g.Leute.Contains(krank)); var andere = l.Tour.Gruppen.First(g => g.Leute.Count == 2);
            Ist.Gleich(1, seine.Leute.Count, "keiner der Gäste muss mit"); Ist.Wahr(seine.Abwaerts && !andere.Abwaerts, "er geht hinunter, die anderen nicht"); Ist.Wahr(seine.Ortsfuehrer && andere.Ortsfuehrer, "bei beiden ist jemand dabei");
            if (traegt) Ist.Gleich(1, l.Hat("berg.wird_getragen"), "die Helfer tragen ihn: " + Kurz(l)); using (var s = JsonDocument.Parse(JsonSerializer.Serialize(l.Kern.Speicherstand()))) Ist.Wahr(s.RootElement.GetRawText().Contains("ortsfuehrer"), "der Führer wird gespeichert");
            Laufe(l); Ist.Wahr(krank.Lebt, "er kommt hinunter: " + Kurz(l));
        }
        using (var l = Eiger(33, 3, 1995, Westflanke, .3)) { Bricht(l, 2, Stufe.Schwer, Zustandsart.Handgelenk); l.Tour.Schritt(); Ist.Wahr(l.Tour.Gruppen.All(g => g.Abwaerts), "ohne Führer kehren zu dritt alle um: " + Kurz(l)); }
    }

    [Pruefung("test")]
    public static void Ein_zu_schwerer_Rucksack_haelt_einen_Kranken_nicht_fest()
    {
        using var l = Eiger(35, 2, 1985, Westflanke, .3); var beide = l.Gruppe.Leute.ToArray(); var krank = beide[1]; Bricht(l, 1, Stufe.Schwer, Zustandsart.Handgelenk); krank.Geher.LastKg = 80; Laufe(l);
        Ist.Wahr(krank.Geher.LastKg < 60, "er trägt nicht mehr alles"); Ist.Wahr(l.Hat("berg.last_abgenommen") > 0, "der andere nimmt ihm etwas ab: " + Kurz(l)); Ist.Wahr(beide.All(m => m.Lebt), "beide kommen hinunter: " + Kurz(l));
    }

    [Pruefung("test")]
    public static void Der_uebliche_Wind_kommt_aus_dem_Klima_und_verraet_das_echte_Wetter_nicht()
    {
        const string everest = "KHUMBU_MAHALANGUR_HIMAL"; Wetter Neu(long saat) => new(MountainMaster.Tests.Welt.JahrTests.Daten["wetter"], saat); var a = Neu(1); var b = Neu(2); double Mittel(IReadOnlyList<double> x) => x.Select((p, i) => p * i).Sum();
        Ist.Folge(a.Windklima(everest, 8000, 5, false, 1), b.Windklima(everest, 8000, 5, false, 1), "in jeder Welt gleich"); Ist.Wahr(Math.Abs(a.Windklima(everest, 8000, 5, false, 1).Sum() - 1) < 1e-9, "zusammen alles");
        Ist.Wahr(Mittel(a.Windklima(everest, 8000, 12, false, 1)) > Mittel(a.Windklima(everest, 8000, 5, false, 1)), "im Dezember mehr Wind als im Mai"); Ist.Wahr(Mittel(a.Windklima(everest, 8000, 5, true, 1)) <= Mittel(a.Windklima(everest, 8000, 5, false, 1)), "an guten Tagen weniger");
    }

    [Pruefung("test")]
    public static void Haken_zum_Eiszeug_dazu_sichern_nie_schlechter()
    {
        using var l = Eiger(36, 2, 1985, Westflanke, .1); var k = l.Kern; var s = k.Unterwegs.Sicherung; var seil = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil).Alle.First().Geraet; double n = k.Unterwegs.Regeln.Sichern.Normal;
        double Schlimm((double H, double M, double St) x) => s.Faellt(new Zwischensicherung((int)Math.Floor(n / x.M + 1e-9), x.H, 1 - Math.Pow(1 - x.St, 2), 0), seil, 0).Schlimm;
        foreach (double an in new[] { .1, .3, .5, .7, .9 }) foreach (double hf in new[] { .2, .5, .8 }) foreach (double he in new[] { .3, .6, .9 }) foreach (double mf in new[] { 2.0, 5 })
        {
            var beides = s.Gemischt(hf, mf, he, 4, an, n, seil); Ist.Wahr(Schlimm(beides) <= Schlimm(s.Gemischt(0, 0, he, 4, an, n, seil)) + 1e-12, $"nicht schlechter als nur Eis {an} {hf} {he}"); Ist.Wahr(Schlimm(beides) <= Schlimm(s.Gemischt(hf, mf, 0, 0, an, n, seil)) + 1e-12, $"nicht schlechter als nur Fels {an} {hf} {he}");
        }
        Ist.Wahr(s.Gemischt(0, 0, .6, 4, .5, n, seil).Minuten > 4, "wer nur Eisschrauben hat, findet im Fels seltener einen Platz");
    }

    [Pruefung("test")]
    public static void Firmen_richten_die_Normalwege_aus_dem_Konzept_her()
    {
        var f = KletterHilfe.Kern.Teamregeln.Firmen; bool Da(string route, int jahr, int monat) => f.Hergerichtet(route, new DateOnly(jahr, monat, 10)) is not null;
        Ist.Wahr(!Da("ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", 1994, 5) && Da("ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", 1995, 5), "Everest ab 1995"); Ist.Wahr(Da("ROUTE_CHO_OYU_NORTHWEST_RIDGE_NORMAL_ROUTE", 1998, 9) && !Da("ROUTE_CHO_OYU_NORTHWEST_RIDGE_NORMAL_ROUTE", 1998, 5), "Cho Oyu nur im Herbst");
        Ist.Wahr(!Da("ROUTE_MANASLU_NORTHEAST_FACE_JAPANESE_NORMAL_ROUTE", 2009, 10) && Da("ROUTE_MANASLU_NORTHEAST_FACE_JAPANESE_NORMAL_ROUTE", 2010, 10), "Manaslu ab 2010"); Ist.Wahr(Da("MM_NEU_K2_LEICHTESTER_WEG", 2015, 7) && !Da("MM_NEU_K2_LEICHTESTER_WEG", 2014, 7), "K2 ab 2015");
        Ist.Wahr(Da("ROUTE_ANNAPURNA_I_NORTH_NORTHWEST_FACE_1950_FRENCH_ROUTE", 2015, 4) && !Da("ROUTE_ANNAPURNA_I_SOUTH_FACE_BRITISH_ROUTE", 2015, 4), "an der Annapurna nur der Normalweg");
    }
}
