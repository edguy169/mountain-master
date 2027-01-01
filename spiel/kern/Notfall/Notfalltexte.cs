using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Notfall;

/// <summary>Schlüssel der Texte zum Notfall, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Notfalltexte
{
    private static readonly string[] Handlungen = { "notfall.was_hinunterbringen", "notfall.was_dableiben", "notfall.was_hilfe_holen", "notfall.was_weggehen", "notfall.was_sauerstoff", "notfall.was_signale", "notfall.was_schutz", "notfall.was_riskieren", "notfall.was_zurueck", "notfall.was_graben", "notfall.was_erst_schauen", "notfall.was_hilfe_rufen", "notfall.was_in_sicherheit", "notfall.was_herausziehen", "notfall.was_zu_ihm", "notfall.was_hingehen", "notfall.was_nicht_helfen", "notfall.was_melde_weiter", "notfall.was_alle_gehen", "notfall.was_zu_zweit", "notfall.was_mit_allem", "notfall.was_leicht", "notfall.was_versorgen", "notfall.was_ohne_versorgen", "notfall.was_abbrechen" };
    private static readonly string[] Aussichten = { "notfall.aussicht_gut", "notfall.aussicht_gering", "notfall.aussicht_keine" };
    private static readonly string[] Stufen = { "notfall.stufe_niemand", "notfall.stufe_zu_fuss", "notfall.stufe_selten", "notfall.stufe_schnell", "notfall.stufe_bergrettung" };
    public static string Schluessel(Nothandlung w) => Handlungen[(int)w];
    public static string Schluessel(HilfeAussicht a) => Aussichten[(int)a];
    private static readonly string[] Ziele = { "notfall.ziel_lage", "notfall.ziel_trupp", "notfall.ziel_ausruestung", "notfall.ziel_hinkommen", "notfall.ziel_finden", "notfall.ziel_versorgen", "notfall.ziel_hinunterbringen", "notfall.ziel_hubschrauber", "notfall.ziel_warten", "notfall.ziel_selbst", "notfall.ziel_herausholen" };
    private static readonly string[] Unfallorte = { "notfall.liegt_lawine", "notfall.liegt_spalte", "notfall.liegt_absturz" }, Unfallkurz = { "notfall.kurz_lawine", "notfall.kurz_spalte", "notfall.kurz_absturz" };
    /// <summary>Wo er nach dem Unglück ist, solange noch keiner entschieden hat, als Satz und kurz neben dem Namen.</summary>
    public static string Schluessel(Unglueckart a) => Unfallorte[(int)a]; public static string Kurz(Unglueckart a) => Unfallkurz[(int)a];
    /// <summary>Das Ziel dieses Schritts, für die Zeile oben auf der Seite.</summary>
    public static string Schluessel(Einsatzschritt s) => Ziele[(int)s];
    public static string Schluessel(Rettungsstufe s) => Stufen[(int)s];
}
