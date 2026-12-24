namespace MountainMaster.Kern.Leiten;

/// <summary>Schlüssel der Texte zum Leiten, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Leitentexte
{
    private static readonly string[] Tagwerks =
    {
        "leiten.auftrag_frei", "leiten.auftrag_ruhen", "leiten.auftrag_weg_vorbereiten", "leiten.auftrag_lasten", "leiten.auftrag_runde", "leiten.auftrag_zum_lager", "leiten.auftrag_gipfelgang", "leiten.auftrag_hinunter", "leiten.auftrag_kranke", "leiten.auftrag_flicken", "leiten.auftrag_fernglas", "leiten.auftrag_seile", "leiten.auftrag_trainieren", "leiten.auftrag_abbauen", "leiten.auftrag_eigene_faust",
    };
    private static readonly string[] Bergaufgabes =
    {
        "leiten.aufgabe_alles", "leiten.aufgabe_weg", "leiten.aufgabe_lasten", "leiten.aufgabe_gipfel", "leiten.aufgabe_helfer", "leiten.aufgabe_reserve",
    };
    private static readonly string[] Expeditionsstands =
    {
        "leiten.stand_laeuft", "leiten.stand_fertig", "leiten.stand_zeit_vorbei", "leiten.stand_nach_unglueck", "leiten.stand_keiner_mehr", "leiten.stand_zu_gefaehrlich", "leiten.stand_ohne_ausweg", "leiten.stand_alle_tot",
    };
    private static readonly string[] Auswegarts =
    {
        "leiten.ausweg_wie_geplant", "leiten.ausweg_reparieren", "leiten.ausweg_weniger_lager", "leiten.ausweg_andere_route", "leiten.ausweg_nachschub", "leiten.ausweg_ein_gipfelteam", "leiten.ausweg_abwarten", "leiten.ausweg_schluss",
    };
    private static readonly string[] Absagegrunds =
    {
        "leiten.absage_keiner", "leiten.absage_nicht_fit", "leiten.absage_zu_schwach", "leiten.absage_andere_besser", "leiten.absage_vertrauen",
    };
    private static readonly string[] Einwands =
    {
        "leiten.einwand_zu_schwer", "leiten.einwand_zu_gefaehrlich", "leiten.einwand_zu_unbekannt",
    };
    private static readonly string[] Heimgrunds =
    {
        "leiten.heim_keiner", "leiten.heim_krank", "leiten.heim_zu_weit", "leiten.heim_essen", "leiten.heim_geld",
    };
    private static readonly string[] Gipfelstarts =
    {
        "leiten.start_los", "leiten.start_warten", "leiten.start_zu_spaet",
    };
    private static readonly string[] Untenbleibens =
    {
        "leiten.unten_hochgehen", "leiten.unten_fernglas", "leiten.unten_zuschauen", "leiten.unten_andere_linie",
    };
    private static readonly string[] Versuchsendes =
    {
        "leiten.versuch_noch_einmal", "leiten.versuch_zeit_um", "leiten.versuch_will_nicht", "leiten.versuch_koerper", "leiten.versuch_zu_schwer",
    };
    private static readonly string[] Zielabsages =
    {
        "leiten.ziel_will_heim", "leiten.ziel_genehmigung", "leiten.ziel_tage", "leiten.ziel_geld", "leiten.ziel_nicht_wert", "leiten.ziel_keine_lust",
    };
    private static readonly string[] Planaenderungs =
    {
        "leiten.aendern_frueher_los", "leiten.aendern_mehr_reserve", "leiten.aendern_mehr_leute", "leiten.aendern_andere_route", "leiten.aendern_anderer_gipfel", "leiten.aendern_verschieben",
    };
    private static readonly string[] Erzaehlts =
    {
        "leiten.erzaehlt_nichts", "leiten.erzaehlt_nur_toedliches", "leiten.erzaehlt_im_tausch", "leiten.erzaehlt_alles",
    };

    public static string Schluessel(Tagwerk x) => Tagwerks[(int)x];
    public static string Schluessel(Bergaufgabe x) => Bergaufgabes[(int)x];
    public static string Schluessel(Expeditionsstand x) => Expeditionsstands[(int)x];
    public static string Schluessel(Auswegart x) => Auswegarts[(int)x];
    public static string Schluessel(Absagegrund x) => Absagegrunds[(int)x];
    public static string Schluessel(Planeinwand x) => Einwands[(int)x];
    public static string Schluessel(Heimgrund x) => Heimgrunds[(int)x];
    public static string Schluessel(Gipfelstart x) => Gipfelstarts[(int)x];
    public static string Schluessel(Untenbleiben x) => Untenbleibens[(int)x];
    public static string Schluessel(Versuchsende x) => Versuchsendes[(int)x];
    public static string Schluessel(Zielabsage x) => Zielabsages[(int)x];
    public static string Schluessel(Planaenderung x) => Planaenderungs[(int)x];
    public static string Schluessel(Erzaehlt x) => Erzaehlts[(int)x];
}
