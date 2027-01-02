namespace MountainMaster.Kern.Entscheiden;

/// <summary>Schlüssel der Texte zum Entscheiden am Berg, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Entscheidungstexte
{
    private static readonly string[] Dinge =
    {
        "entscheiden.was_weiter", "entscheiden.was_schnell", "entscheiden.was_seil", "entscheiden.was_haken", "entscheiden.was_umweg", "entscheiden.was_warten", "entscheiden.was_biwak", "entscheiden.was_pause", "entscheiden.was_umkehren", "entscheiden.was_allein",
        "entscheiden.was_abstieg", "entscheiden.was_abseilen", "entscheiden.was_flasche", "entscheiden.was_suchen", "entscheiden.was_flicken", "entscheiden.was_nach_oben_heraus", "entscheiden.was_bleiben", "entscheiden.was_weiterarbeiten", "entscheiden.was_hier_schlafen", "entscheiden.was_rufen", "entscheiden.was_mit_den_anderen", "entscheiden.was_trennen", "entscheiden.was_noch_hinauf", "entscheiden.was_kappen", "entscheiden.was_graben", "entscheiden.was_nicht_graben",
    };
    private static readonly string[] Lagen =
    {
        "entscheiden.lage_neue_stelle", "entscheiden.lage_gescheitert", "entscheiden.lage_gefahr_voraus", "entscheiden.lage_wetter", "entscheiden.lage_koerper", "entscheiden.lage_ausruestung", "entscheiden.lage_verirrt", "entscheiden.lage_not", "entscheiden.lage_planen",
        "entscheiden.lage_gipfel", "entscheiden.lage_umkehrzeit", "entscheiden.lage_abstieg", "entscheiden.lage_beben", "entscheiden.lage_uneinig", "entscheiden.lage_zwischenfall",
    };
    private static readonly string[] Meinungen = { "entscheiden.meinung_wohl", "entscheiden.meinung_zu_heiss", "entscheiden.meinung_zu_gefaehrlich", "entscheiden.meinung_niemals" };

    public static string Schluessel(Was w) => Dinge[(int)w];
    public static string Schluessel(Lagenart l) => Lagen[(int)l];
    /// <summary>Was jemand zu einer Möglichkeit sagt: Er fühlt sich wohl, es wird ihm zu heiß, es ist ihm zu gefährlich, oder er macht es auf keinen Fall.</summary>
    public static string Meinung(Entscheidung e, Person p, Moeglichkeit m, double gefahr, double grenze) => Meinungen[e.Verboten(p, m) ? 3 : gefahr <= grenze - e.Abstand(p) ? 0 : gefahr <= grenze ? 1 : 2];
    /// <summary>Eine Stufe bedenklicher. Weiter als „zu gefährlich" geht es damit nicht.</summary>
    public static string Bedenklicher(string meinung) => Array.IndexOf(Meinungen, meinung) is >= 0 and < 2 and var i ? Meinungen[i + 1] : meinung;
}
