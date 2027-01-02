using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Eichen;

namespace MountainMaster.Tests;

/// <summary>EICHEN-O Punkt 4: Beim Packen und vor dem Losgehen fragt sich jeder, ob das Schlafzeug für die Nächte auf der Route reicht. Vorher gingen alle mit Schlafsack und Biwaksack, egal wie kalt es dort wird.</summary>
public static class Schlafzeug15Tests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static readonly Spieltest.Plan Cassin = new("massiv_14_denali", "OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI", "Caselli", 1978, 6, "Alpine style", false, 2);
    private static string[][] Spalten(GanzeTour t) => t.Werte["spalten"]!.AsArray().Select(s => s!["teile"]!.AsArray().Select(x => S(x!["name"])).ToArray()).ToArray();

    /// <summary>Am Cassin liegt ein Zelt im Rucksack. Bleibt es unten, sagt die Figur es auf der Packseite und noch einmal vor dem Losgehen.</summary>
    [Pruefung("test")]
    public static void Der_Spieler_packt_ein_Zelt_und_wird_ohne_gewarnt()
    {
        foreach (bool mit in new[] { true, false })
        {
            using var t = new GanzeTour(1); Spieltest.StelleEin(t, Cassin); var s = Spalten(t); Console.WriteLine($"       {t.Kern.Werte.Stand()["vorher"]!["Naechte"]} Nächte, {string.Join(", ", s[0])} | {string.Join(", ", s[1])} | {S(t.Werte["gepackt"])}"); int wer = Array.FindIndex(s, x => x.Contains("Tent for two")); Ist.Wahr(wer is 0 or 1, "das Zelt ist gepackt"); string gut = S(t.Werte["gepackt"]); Ist.Wahr(!gut.Contains("warm enough", StringComparison.Ordinal), "damit reicht es: " + gut); Ist.Gleich(0, t.Werte["fehlt"]!.AsArray().Count, "nichts fehlt");
            if (!mit) { t.Klick("verschieben", ("von", wer), ("teil", Array.IndexOf(s[wer], "Tent for two")), ("nach", 2)); Ist.Wahr(t.Werte["fehlt"]!.AsArray().Any(f => S(f!["name"]) == "Tent for two" && S(f["grund"]).Contains("too cold", StringComparison.Ordinal)), "es fehlt, und warum"); Ist.Wahr(S(t.Werte["gepackt"]).Contains("isn't warm enough", StringComparison.Ordinal), "die Figur warnt: " + S(t.Werte["gepackt"])); }
            t.Klick("los"); for (int i = 0; i < 4 && t.Kern.Bergtour is null; i++) t.Klick("antwort", ("nr", 0)); var g = t.Kern.Bergtour!.Gruppen[0]; Ist.Gleich(mit, g.Zelt, "so gehen sie los"); string jetzt = Spieltest.Jetzt(t); Console.WriteLine("       " + jetzt); if (!mit) Ist.Wahr(jetzt.Contains("isn't warm enough", StringComparison.Ordinal), "auch vor dem Losgehen: " + jetzt); t.Lade(); Ist.Gleich(mit, t.Kern.Bergtour!.Gruppen[0].Zelt, "nach dem Laden");
        }
    }

    /// <summary>Auch andere Teams packen so, weit weg genauso. Zu zweit am Cassin starben vorher 36 von 100. Wo die Nächte warm genug sind, bleibt alles, wie es war.</summary>
    [Pruefung("test")]
    public static void Andere_Teams_erfrieren_am_Cassin_nicht_mehr_reihenweise()
    {
        using var haupt = Bergmessung.Haupt(); var l = Bergmessung.Miss(haupt, Messberge.Alle("cassin_1978").First(), 150).ToArray(); int leute = l.Where(t => t.Los).Sum(t => t.Leute), tot = l.Sum(t => t.Tote.Count), oben = l.Sum(t => t.LeuteOben); Console.WriteLine($"       {l.Count(t => t.Los)} von {l.Length} Teams gehen los, {oben} von {leute} oben, {tot} tot"); Ist.Wahr(tot < leute * .2, $"{tot} von {leute} tot"); Ist.Wahr(oben > leute * .2, "sie kommen trotzdem hinauf");
    }
}
