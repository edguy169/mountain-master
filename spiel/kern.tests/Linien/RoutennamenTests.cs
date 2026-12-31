using MountainMaster.Kern.Linien;

namespace MountainMaster.Tests;

/// <summary>Wie neue Routen heißen (SPIELTEST-2, Punkt 16).</summary>
public static class RoutennamenTests
{
    private static Namenslage Lage(string land = "GERMAN", int jahr = 1965, bool wand = false, params string[] eig) => new(land, jahr, "sued", "grat", wand, "Huber", new[] { "Lang" }, Array.Empty<string>(), "München", Sturm: true, Eigenschaften: eig);
    private static HashSet<string> Alle(Namenslage x, int zahl = 1) => Enumerable.Range(0, 300).SelectMany(i => Routennamen.Vorschlaege(x, i, zahl, _ => false)).ToHashSet();

    [Pruefung]
    public static void Zeit_Gelaende_und_Charakter_entscheiden()
    {
        var alt = Alle(Lage()); Console.WriteLine("       1965 am Berg: " + string.Join(", ", alt)); Ist.Wahr(alt.IsSubsetOf(new[] { "Südgrat", "Südroute", "Lang-Route", "Huber-Lang-Route", "Huber-Route" }), "am Berg nur Lage und Person");
        var neu = Alle(Lage(jahr: 1985)); Console.WriteLine($"       1985: {neu.Count} verschiedene, " + string.Join(", ", neu.Take(12))); Ist.Wahr(neu.Count > 15 && neu.Contains("Nasse Socken") && neu.Contains("Südgrat") && neu.Any(n => n is "Sturmroute" or "Vier Winde" or "Warten auf Blau") && neu.Contains("München-Route"), "ab 1980 alles"); Ist.Wahr(Alle(Lage(wand: true)).Contains("Nasse Socken"), "an steilen Wänden schon früher");
        Ist.Wahr(Alle(Lage(eig: "AMBITIOUS")).SetEquals(new[] { "Huber-Route" }), "Ehrgeizige nehmen den eigenen Namen"); Ist.Wahr(Alle(Lage(eig: "RESERVED")).SetEquals(new[] { "Südgrat" }), "Zurückhaltende die Lage"); Ist.Wahr(!Alle(Lage(jahr: 1990, eig: "EASYGOING")).Contains("Südgrat"), "Gelassene einen freien Namen");
    }

    [Pruefung]
    public static void Kein_Name_zweimal_und_die_Sprache_passt()
    {
        var x = Lage("ITALIAN", 1990); var da = new HashSet<string>(); for (int i = 0; i < 40; i++) if (Routennamen.Vorschlaege(x, i, 1, da.Contains) is { Count: 1 } l) Ist.Wahr(da.Add(l[0]), "jeder Name nur einmal"); Console.WriteLine("       Italien: " + string.Join(", ", da.Take(10))); Ist.Wahr(da.Contains("Cresta sud") && da.Any(n => n.StartsWith("Via ")), "auf Italienisch");
        var drei = Routennamen.Vorschlaege(Lage("JAPANESE", 1990), 5, 3, _ => false); Ist.Gleich(3, drei.Distinct().Count(), "drei verschiedene"); Ist.Gleich(string.Join('|', drei), string.Join('|', Routennamen.Vorschlaege(Lage("JAPANESE", 1990), 5, 3, _ => false)), "dieselbe Zahl gibt dieselben");
        Ist.Wahr(!Alle(x with { Seite = "" }, 3).Any(n => n.Contains('{')), "keine Lücke bleibt offen");
    }
}
