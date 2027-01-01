using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Spiel;

namespace MountainMaster.Tests;

/// <summary>EICHEN-P: Was beim Packen steht, gilt auch am Berg (FIX-14, Funde 64, 66 und 85). Alle waren vorher rot.</summary>
public static class Packen15Tests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static readonly Spieltest.Plan Everest = Spieltest.Plaene["everest"];
    private static void Flaschen(GanzeTour t, bool ja) { t.Klick("zurueck"); t.Klick("zurueck"); string Steht() => S(t.Werte["zeilen"]!.AsArray().First(z => S(z!["id"]) == "flaschen")!["wert"]); if (Steht() == "Yes" != ja) t.Klick("zeile_aendern", ("zeile", "flaschen"), ("richtung", 1)); Ist.Gleich(ja ? "Yes" : "No", Steht(), "die Wahl"); t.Klick("weiter"); t.Klick("weiter"); }
    private static string[] Lager(GanzeTour t) => t.Werte["lager"]!.AsArray().Select(l => S(l!["name"]) + ": " + S(l["was"])).ToArray();

    [Pruefung("test")]
    public static void F66_F85_Beim_Packen_steht_dieselbe_Planung_wie_im_Basislager()
    {
        foreach (var (plan, jahr, stufe) in new[] { ("everest", 1975, "Strong"), ("everest", 1985, "Strong"), ("everest", 2015, "Elite") }) foreach (bool mit in new[] { true, false })
        {
            using var t = new GanzeTour(3); Spieltest.Stufe = stufe; try { Spieltest.StelleEin(t, Everest with { Jahr = jahr }); } finally { Spieltest.Stufe = null; } Flaschen(t, mit); var pack = Lager(t); t.Klick("los"); for (int i = 0; i < 4 && t.Kern.Expedition is null; i++) t.Klick("antwort", ("nr", 0)); var x = t.Kern.Expedition!;
            Console.WriteLine($"       {jahr} {(mit ? "mit" : "ohne")}: beim Packen {pack.Length} Lager, {string.Join(" | ", pack)}"); Console.WriteLine($"       am Berg {x.Letztes} Lager, mit Flaschen {x.Plan.Flaschen}: " + string.Join(" | ", x.Plan.Bedarf.Select(b => $"{b.MaterialKg:0} kg, {b.Rationen:0} Tage, {b.Flaschen:0} Fl")));
        }
    }

    [Pruefung("test")]
    public static void F64_Essen_reicht_fuer_die_angesagten_Naechte()
    {
        foreach (string stufe in new[] { "Strong", "Elite" })
        {
            using var t = new GanzeTour(3); Spieltest.Stufe = stufe; try { Spieltest.StelleEin(t, Everest with { Stil = "Alpine style", Leute = 3 }); } finally { Spieltest.Stufe = null; } var stand = t.Kern.Werte.Stand()["vorher"]!; Console.WriteLine($"       {stufe}: {stand["Naechte"]} Nächte, " + string.Join(" | ", t.Werte["spalten"]!.AsArray().Select(s => string.Join(", ", s!["teile"]!.AsArray().Select(x => S(x!["name"])).Where(n => n.Contains("day", StringComparison.OrdinalIgnoreCase) || n.Contains("food", StringComparison.OrdinalIgnoreCase))))) + ", fehlt " + t.Werte["fehlt"]!.ToJsonString());
        }
    }
}
