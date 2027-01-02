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
        using var l = Eiger(35, 2, 1985, Westflanke, .3); Bricht(l, 1, Stufe.Schwer, Zustandsart.Handgelenk); l.Gruppe.Leute[1].Geher.LastKg = 80; Laufe(l);
        Ist.Wahr(l.Gruppe.Leute[1].Geher.LastKg < 60, "er trägt nicht mehr alles"); Ist.Wahr(l.Hat("berg.last_abgenommen") > 0, "der andere nimmt ihm etwas ab: " + Kurz(l)); Ist.Wahr(l.Gruppe.Leute.All(m => m.Lebt), "beide kommen hinunter: " + Kurz(l));
    }

    [Pruefung("test")]
    public static void Der_uebliche_Wind_kommt_aus_dem_Klima_und_verraet_das_echte_Wetter_nicht()
    {
        const string everest = "KHUMBU_MAHALANGUR_HIMAL"; Wetter Neu(long saat) => new(MountainMaster.Tests.Welt.JahrTests.Daten["wetter"], saat); var a = Neu(1); var b = Neu(2); double Mittel(IReadOnlyList<double> x) => x.Select((p, i) => p * i).Sum();
        Ist.Folge(a.Windklima(everest, 8000, 5, false, 1), b.Windklima(everest, 8000, 5, false, 1), "in jeder Welt gleich"); Ist.Wahr(Math.Abs(a.Windklima(everest, 8000, 5, false, 1).Sum() - 1) < 1e-9, "zusammen alles");
        Ist.Wahr(Mittel(a.Windklima(everest, 8000, 12, false, 1)) > Mittel(a.Windklima(everest, 8000, 5, false, 1)), "im Dezember mehr Wind als im Mai"); Ist.Wahr(Mittel(a.Windklima(everest, 8000, 5, true, 1)) <= Mittel(a.Windklima(everest, 8000, 5, false, 1)), "an guten Tagen weniger");
    }
}
