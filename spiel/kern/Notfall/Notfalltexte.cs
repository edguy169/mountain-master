using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Notfall;

/// <summary>Schlüssel der Texte zum Notfall, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Notfalltexte
{
    private static readonly string[] Handlungen = { "notfall.was_hinunterbringen", "notfall.was_dableiben", "notfall.was_hilfe_holen", "notfall.was_weggehen", "notfall.was_sauerstoff", "notfall.was_signale", "notfall.was_schutz", "notfall.was_riskieren", "notfall.was_zurueck", "notfall.was_graben", "notfall.was_erst_schauen", "notfall.was_hilfe_rufen", "notfall.was_in_sicherheit", "notfall.was_herausziehen", "notfall.was_zu_ihm" };
    private static readonly string[] Aussichten = { "notfall.aussicht_gut", "notfall.aussicht_gering", "notfall.aussicht_keine" };
    private static readonly string[] Stufen = { "notfall.stufe_niemand", "notfall.stufe_zu_fuss", "notfall.stufe_selten", "notfall.stufe_schnell", "notfall.stufe_bergrettung" };
    public static string Schluessel(Nothandlung w) => Handlungen[(int)w];
    public static string Schluessel(HilfeAussicht a) => Aussichten[(int)a];
    public static string Schluessel(Rettungsstufe s) => Stufen[(int)s];
}
