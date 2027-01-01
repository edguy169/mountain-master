namespace MountainMaster.Kern.Leiten;

/// <summary>Schlüssel der Texte zum Leiten, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Leitentexte
{
    private static readonly string[] Tagwerks =
    {
        "leiten.auftrag_frei", "leiten.auftrag_ruhen", "leiten.auftrag_weg_vorbereiten", "leiten.auftrag_lasten", "leiten.auftrag_runde", "leiten.auftrag_zum_lager", "leiten.auftrag_gipfelgang", "leiten.auftrag_hinunter", "leiten.auftrag_kranke", "leiten.auftrag_flicken", "leiten.auftrag_fernglas", "leiten.auftrag_seile", "leiten.auftrag_trainieren", "leiten.auftrag_abbauen", "leiten.auftrag_eigene_faust", "expedition.tag_kleine_tour", "expedition.tag_reden", "expedition.tag_mut_machen", "expedition.tag_streit_klaeren", "expedition.tag_besuchen", "expedition.tag_schreiben", "expedition.tag_zuschauen", "expedition.tag_erkunden", "expedition.tag_suchen",
    };
    private static readonly string[] Bergaufgabes =
    {
        "leiten.aufgabe_alles", "leiten.aufgabe_weg", "leiten.aufgabe_lasten", "leiten.aufgabe_gipfel", "leiten.aufgabe_helfer", "leiten.aufgabe_reserve",
    };
    private static readonly string[] Expeditionsstands =
    {
        "leiten.stand_laeuft", "leiten.stand_fertig", "leiten.stand_zeit_vorbei", "leiten.stand_nach_unglueck", "leiten.stand_keiner_mehr", "leiten.stand_zu_gefaehrlich", "leiten.stand_ohne_ausweg", "leiten.stand_alle_tot", "expedition.stand_zeit_reicht_nicht", "expedition.stand_kleineres_ziel", "expedition.stand_abgebrochen",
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
        "leiten.einwand_zu_schwer", "leiten.einwand_zu_gefaehrlich", "leiten.einwand_zu_unbekannt", "leiten.einwand_unmoeglich",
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

    private static readonly string[] Lagergrunds =
    {
        "expedition.grund_geht", "expedition.grund_nicht_unten", "expedition.grund_zu_hoch", "expedition.grund_keine_kraft", "expedition.grund_krank", "expedition.grund_nichts_angeschlagen", "expedition.grund_niemand_krank", "expedition.grund_schlechte_sicht", "expedition.grund_schon_geredet", "expedition.grund_kein_streit", "expedition.grund_niemand_da", "expedition.grund_sturm", "expedition.grund_unterwegs", "expedition.grund_nichts_neues",
    };
    private static readonly string[] Haltegrunds =
    {
        "expedition.halt_gutes_wetter", "expedition.halt_gruppe_zurueck", "expedition.halt_auftrag", "expedition.halt_jemand_krank", "expedition.halt_notruf", "expedition.halt_essen_knapp", "expedition.halt_frage", "expedition.halt_todesfall", "expedition.halt_lager_weg", "expedition.halt_ende", "expedition.halt_zeit_reicht_nicht", "expedition.halt_gipfel",
    };
    private static readonly string[] Marschtags =
    {
        "expedition.marsch_gehen", "expedition.marsch_ruhen", "expedition.marsch_zwei_etappen",
    };
    private static readonly string[] Marschereignisse =
    {
        "expedition.marsch_streik", "expedition.marsch_weg_kaputt", "expedition.marsch_sturm_am_pass", "expedition.marsch_krank", "expedition.marsch_kopfweh", "expedition.marsch_last_weg", "expedition.marsch_bleibt_zurueck", "expedition.marsch_wieder_da", "expedition.marsch_zum_arzt", "expedition.marsch_verunglueckt", "expedition.marsch_gestorben", "expedition.marsch_essen_aus", "expedition.marsch_angekommen", "expedition.marsch_auf_tier",
    };
    private static readonly string[] Marschwahlen =
    {
        "expedition.wahl_mehr_zahlen", "expedition.wahl_verhandeln", "expedition.wahl_warten", "expedition.wahl_umweg", "expedition.wahl_hinueber", "expedition.wahl_weitergehen", "expedition.wahl_ohne_last", "expedition.wahl_alle_pause", "expedition.wahl_zurueckbleiben", "expedition.wahl_zum_arzt",
    };

    private static readonly string[] Rolles = { "expedition.rolle_stellvertreter", "expedition.rolle_kletterchef", "expedition.rolle_seilchef", "expedition.rolle_materialchef", "expedition.rolle_verbindung", "expedition.rolle_arzt" };
    public static string Schluessel(Teamrolle x) => Rolles[(int)x];
    /// <summary>Was der Spieler tut, wenn jemand fehlt (RETTUNG Punkt 4). Ist er schon gefunden, heißt die erste Antwort anders.</summary>
    public static string Schluessel(Suchantwort a, bool gefunden) => a switch { Suchantwort.SelbstGehen => gefunden ? "expedition.such_holen" : "expedition.such_selbst", Suchantwort.AndereSuchen => "expedition.such_andere", Suchantwort.HeuteNicht => "expedition.such_heute_nicht", _ => "expedition.such_aufhoeren" };

    /// <summary>Im Sturm im Zelt: die Frage und die beiden Antworten, hinausgehen oder abwarten (P118).</summary>
    public static readonly (string Frage, string Hinaus, string Drinnen) Sturm = ("expedition.sturm_frage", "expedition.sturm_hinaus", "expedition.sturm_drinnen");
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
    public static string Schluessel(Lagergrund x) => Lagergrunds[(int)x];
    public static string Schluessel(Haltegrund x) => Haltegrunds[(int)x];
    public static string Schluessel(Marschtag x) => Marschtags[(int)x];
    public static string Schluessel(Marschereignis x) => Marschereignisse[(int)x];
    public static string Schluessel(Marschwahl x) => Marschwahlen[(int)x];
}
