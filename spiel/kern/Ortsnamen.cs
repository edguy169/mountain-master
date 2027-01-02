namespace MountainMaster.Kern;

/// <summary>
/// Ein Wohnort in der Sprache des Spielers. In den Daten heißen Städte deutsch und Gebirge englisch (TEXTE 3).
/// </summary>
public static class Ortsnamen
{
    private static readonly Dictionary<string, string> Staedte = new(StringComparer.Ordinal)
    {
        ["München"] = "seite.ort_muenchen", ["Köln"] = "seite.ort_koeln", ["Wien"] = "seite.ort_wien", ["Zürich"] = "seite.ort_zuerich", ["Genf"] = "seite.ort_genf", ["Mailand"] = "seite.ort_mailand", ["Turin"] = "seite.ort_turin",
        ["Bozen"] = "seite.ort_bozen", ["Krakau"] = "seite.ort_krakau", ["Warschau"] = "seite.ort_warschau", ["Prag"] = "seite.ort_prag", ["Brünn"] = "seite.ort_bruenn", ["Moskau"] = "seite.ort_moskau", ["Peking"] = "seite.ort_peking",
        ["Tiflis"] = "seite.ort_tiflis", ["Kapstadt"] = "seite.ort_kapstadt", ["Tokio"] = "seite.ort_tokio", ["Frunse"] = "seite.ort_frunse",
    };

    /// <summary>Der Textschlüssel zu einem Ort, der in beiden Sprachen anders heißt, sonst nichts.</summary>
    private static string? Schluessel(Spielkern kern, string ort) =>
        Staedte.TryGetValue(ort, out var s) ? s : ort.StartsWith("SUB_", StringComparison.Ordinal) && "seite.ort_" + ort.ToLowerInvariant().Replace("__", "_", StringComparison.Ordinal) is var k && kern.Texte.Gibt(k) ? k : null;

    /// <summary>Der Name, wie er jetzt dasteht.</summary>
    public static string Jetzt(Spielkern kern, string ort) => Schluessel(kern, ort) is { } k ? kern.Texte.Hole(k) : kern.Anlage.OrtsName(ort);

    /// <summary>Der Name für einen Satz, der gespeichert wird und später in jeder Sprache stimmen muss.</summary>
    public static string ImSatz(Spielkern kern, string ort) => Schluessel(kern, ort) is { } k ? "@" + k : kern.Anlage.OrtsName(ort);
}
