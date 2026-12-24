namespace MountainMaster.Kern;

/// <summary>
/// Unter welchem Schlüssel in spiel/texte/ die Namen der Fähigkeiten, Talente und Eigenschaften stehen. Die Oberfläche
/// bekommt die Schlüssel vom Kern, im Code steht kein Text.
/// </summary>
public static class Bezeichnungen
{
    /// <summary>Nach Kennung: Fähigkeiten, Talentstufen und Eigenschaften.</summary>
    public static readonly IReadOnlyDictionary<string, string> Nach = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["COLD_RESISTANT"] = "kletterer.eig_cold_resistant", ["COLD_SENSITIVE"] = "kletterer.eig_cold_sensitive", ["HEAT_TOLERANT"] = "kletterer.eig_heat_tolerant",
        ["HEAT_SENSITIVE"] = "kletterer.eig_heat_sensitive", ["DEEP_RESERVES"] = "kletterer.eig_deep_reserves", ["SHALLOW_RESERVES"] = "kletterer.eig_shallow_reserves",
        ["FAST_RECOVERY"] = "kletterer.eig_fast_recovery", ["SLOW_RECOVERY"] = "kletterer.eig_slow_recovery", ["INJURY_RESISTANT"] = "kletterer.eig_injury_resistant",
        ["FRAGILE"] = "kletterer.eig_fragile", ["STRONG_STOMACH"] = "kletterer.eig_strong_stomach", ["WEAK_STOMACH"] = "kletterer.eig_weak_stomach",
        ["ALTITUDE_APPETITE"] = "kletterer.eig_altitude_appetite", ["LOW_APPETITE_AT_ALTITUDE"] = "kletterer.eig_low_appetite_at_altitude", ["LIGHT_SLEEPER"] = "kletterer.eig_light_sleeper",
        ["HEAVY_SLEEPER"] = "kletterer.eig_heavy_sleeper", ["RECKLESS"] = "kletterer.eig_reckless", ["CAUTIOUS"] = "kletterer.eig_cautious",
        ["FEARLESS"] = "kletterer.eig_fearless", ["NERVOUS"] = "kletterer.eig_nervous", ["STUBBORN"] = "kletterer.eig_stubborn",
        ["PATIENT"] = "kletterer.eig_patient", ["IMPATIENT"] = "kletterer.eig_impatient", ["COMPETITIVE"] = "kletterer.eig_competitive",
        ["INDEPENDENT"] = "kletterer.eig_independent", ["TEAM_PLAYER"] = "kletterer.eig_team_player", ["SELFISH"] = "kletterer.eig_selfish",
        ["COLD_BLOODED"] = "kletterer.eig_cold_blooded", ["NATURAL_LEADER"] = "kletterer.eig_natural_leader", ["CONFLICT_AVERSE"] = "kletterer.eig_conflict_averse",
        ["CONFRONTATIONAL"] = "kletterer.eig_confrontational", ["LOYAL"] = "kletterer.eig_loyal", ["CALM_UNDER_PRESSURE"] = "kletterer.eig_calm_under_pressure",
        ["PANIC_PRONE"] = "kletterer.eig_panic_prone", ["OPTIMISTIC"] = "kletterer.eig_optimistic", ["PESSIMISTIC"] = "kletterer.eig_pessimistic",
        ["CONFIDENT"] = "kletterer.eig_confident", ["INSECURE"] = "kletterer.eig_insecure", ["DISCIPLINED"] = "kletterer.eig_disciplined",
        ["UNDISCIPLINED"] = "kletterer.eig_undisciplined", ["ADAPTABLE"] = "kletterer.eig_adaptable", ["RIGID"] = "kletterer.eig_rigid",
        ["EMPATHETIC"] = "kletterer.eig_empathetic", ["CALLOUS"] = "kletterer.eig_callous", ["RESPONSIBLE"] = "kletterer.eig_responsible",
        ["IRRESPONSIBLE"] = "kletterer.eig_irresponsible", ["AMBITIOUS"] = "kletterer.eig_ambitious", ["UNAMBITIOUS"] = "kletterer.eig_unambitious",
        ["PROUD"] = "kletterer.eig_proud", ["HUMBLE"] = "kletterer.eig_humble", ["DECISIVE"] = "kletterer.eig_decisive",
        ["INDECISIVE"] = "kletterer.eig_indecisive", ["CONTROLLING"] = "kletterer.eig_controlling", ["EASYGOING"] = "kletterer.eig_easygoing",
        ["SOCIABLE"] = "kletterer.eig_sociable", ["RESERVED"] = "kletterer.eig_reserved", ["TRUSTING"] = "kletterer.eig_trusting",
        ["SUSPICIOUS"] = "kletterer.eig_suspicious", ["SELF_SACRIFICING"] = "kletterer.eig_self_sacrificing", ["RESILIENT"] = "kletterer.eig_resilient",
        ["DEMORALIZED_EASILY"] = "kletterer.eig_demoralized_easily", ["ADVENTUROUS"] = "kletterer.eig_adventurous", ["VISIONARY"] = "kletterer.eig_visionary",
        ["FEMINIST"] = "kletterer.eig_feminist", ["ROCK_CLIMBER"] = "kletterer.eig_rock_climber", ["ROCK_PURIST"] = "kletterer.eig_rock_purist",
        ["NEW_ROUTES"] = "kletterer.eig_new_routes", ["FIRST_ASCENTS"] = "kletterer.eig_first_ascents", ["ALPINE_STYLE"] = "kletterer.eig_alpine_style",
        ["SIEGE_STYLE"] = "kletterer.eig_siege_style", ["WINTER"] = "kletterer.eig_winter", ["BIG_WALL"] = "kletterer.eig_big_wall",
        ["HIGH_ALTITUDE"] = "kletterer.eig_high_altitude", ["HIGH_PRESTIGE"] = "kletterer.eig_high_prestige", ["HIGH_FAME"] = "kletterer.eig_high_fame",
        ["SOLO"] = "kletterer.eig_solo", ["FREE_SOLO"] = "kletterer.eig_free_solo", ["SPEED"] = "kletterer.eig_speed",
        ["NO_WINTER"] = "kletterer.eig_no_winter", ["NO_BIG_WALL"] = "kletterer.eig_no_big_wall", ["NO_SOLO"] = "kletterer.eig_no_solo",
        ["NO_FREE_SOLO"] = "kletterer.eig_no_free_solo", ["ALPS"] = "kletterer.eig_alps", ["PATAGONIA"] = "kletterer.eig_patagonia",
        ["HIMALAYA"] = "kletterer.eig_himalaya", ["WEST_COAST_USA"] = "kletterer.eig_west_coast_usa", ["NO_CLIMBING"] = "kletterer.eig_no_climbing",
        ["rock_climbing"] = "kletterer.rock_climbing", ["ice_climbing"] = "kletterer.ice_climbing", ["endurance"] = "kletterer.endurance",
        ["strength"] = "kletterer.strength", ["altitude"] = "kletterer.altitude", ["survival"] = "kletterer.survival",
        ["navigation"] = "kletterer.navigation", ["risk_assessment"] = "kletterer.risk_assessment", ["mental"] = "kletterer.mental",
        ["leadership"] = "kletterer.leadership", ["LOW"] = "kletterer.talent_low", ["NORMAL"] = "kletterer.talent_normal",
        ["GOOD"] = "kletterer.talent_good", ["ELITE"] = "kletterer.talent_elite", ["EXCEPTIONAL"] = "kletterer.talent_exceptional"
    };

    /// <summary>Nach Kennung des Schwerpunkts (eigene Liste, weil HIGH_ALTITUDE auch eine Vorliebe ist).</summary>
    public static readonly IReadOnlyDictionary<string, string> Schwerpunkte = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["ALPINE_ALL_ROUNDER"] = "kletterer.feld_alpine_all_rounder", ["ROCK_BIG_WALL"] = "kletterer.feld_rock_big_wall", ["ICE_MIXED"] = "kletterer.feld_ice_mixed",
        ["HIGH_ALTITUDE"] = "kletterer.feld_high_altitude", ["ENDURANCE_SPEED"] = "kletterer.feld_endurance_speed", ["SURVIVAL_EXPLORER"] = "kletterer.feld_survival_explorer",
        ["EXPEDITION_LEADER"] = "kletterer.feld_expedition_leader"
    };

    /// <summary>Nach Kennung des Landes.</summary>
    public static readonly IReadOnlyDictionary<string, string> Laender = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["GERMAN"] = "kletterer.land_german", ["AUSTRIAN"] = "kletterer.land_austrian", ["SWISS"] = "kletterer.land_swiss",
        ["BRITISH"] = "kletterer.land_british", ["SPANISH"] = "kletterer.land_spanish", ["FRENCH"] = "kletterer.land_french",
        ["ITALIAN"] = "kletterer.land_italian", ["NORWEGIAN"] = "kletterer.land_norwegian", ["SWEDISH"] = "kletterer.land_swedish",
        ["SLOVAK"] = "kletterer.land_slovak", ["SLOVENIAN"] = "kletterer.land_slovenian", ["POLISH"] = "kletterer.land_polish",
        ["CZECH"] = "kletterer.land_czech", ["RUSSIAN"] = "kletterer.land_russian", ["KAZAKH"] = "kletterer.land_kazakh",
        ["GEORGIAN"] = "kletterer.land_georgian", ["KYRGYZ"] = "kletterer.land_kyrgyz", ["CHINESE"] = "kletterer.land_chinese",
        ["NEPALESE"] = "kletterer.land_nepalese", ["PAKISTANI"] = "kletterer.land_pakistani", ["INDIAN"] = "kletterer.land_indian",
        ["JAPANESE"] = "kletterer.land_japanese", ["AUSTRALIAN"] = "kletterer.land_australian", ["NEW_ZEALANDER"] = "kletterer.land_new_zealander",
        ["AMERICAN"] = "kletterer.land_american", ["CANADIAN"] = "kletterer.land_canadian", ["ARGENTINIAN"] = "kletterer.land_argentinian",
        ["CHILEAN"] = "kletterer.land_chilean", ["PERUVIAN"] = "kletterer.land_peruvian", ["BOLIVIAN"] = "kletterer.land_bolivian",
        ["ECUADORIAN"] = "kletterer.land_ecuadorian", ["COLOMBIAN"] = "kletterer.land_colombian", ["KENYAN"] = "kletterer.land_kenyan",
        ["SOUTH_AFRICAN"] = "kletterer.land_south_african", ["SOUTH_KOREAN"] = "kletterer.land_south_korean"
    };

    public static readonly IReadOnlyDictionary<Vorlagenstufe, string> Stufen = new Dictionary<Vorlagenstufe, string>
    {
        [Vorlagenstufe.Amateur] = "kletterer.vorlage_amateur", [Vorlagenstufe.GuterAmateur] = "kletterer.vorlage_guter_amateur",
        [Vorlagenstufe.SehrGut] = "kletterer.vorlage_sehr_gut", [Vorlagenstufe.ImLandVorn] = "kletterer.vorlage_im_land_vorn",
        [Vorlagenstufe.Elite] = "kletterer.vorlage_elite",
    };

    /// <summary>Nach dem Namen in daten/gesichter.json.</summary>
    public static readonly IReadOnlyDictionary<string, string> Frisuren = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Side parting"] = "kletterer.frisur_side_parting", ["Parting left"] = "kletterer.frisur_parting_left", ["Swept back"] = "kletterer.frisur_swept_back",
        ["Crew cut"] = "kletterer.frisur_crew_cut", ["Tousled"] = "kletterer.frisur_tousled", ["Long"] = "kletterer.frisur_long",
        ["Middle parting"] = "kletterer.frisur_middle_parting", ["Buzz cut"] = "kletterer.frisur_buzz_cut", ["Shaved"] = "kletterer.frisur_shaved",
        ["Undercut"] = "kletterer.frisur_undercut", ["Man bun"] = "kletterer.frisur_man_bun", ["Receding"] = "kletterer.frisur_receding",
        ["Shoulder length"] = "kletterer.frisur_shoulder_length", ["Tied back"] = "kletterer.frisur_tied_back", ["Braid"] = "kletterer.frisur_braid",
        ["Short"] = "kletterer.frisur_short", ["Very short"] = "kletterer.frisur_very_short", ["Bob"] = "kletterer.frisur_bob",
        ["Curly perm"] = "kletterer.frisur_curly_perm", ["Bun"] = "kletterer.frisur_bun",
    };

    /// <summary>Nach Kennung der Haarfarbe.</summary>
    public static readonly IReadOnlyDictionary<string, string> Haarfarben = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["BLACK"] = "kletterer.haar_black", ["DARK_BROWN"] = "kletterer.haar_dark_brown", ["BROWN"] = "kletterer.haar_brown",
        ["LIGHT_BROWN"] = "kletterer.haar_light_brown", ["BLOND"] = "kletterer.haar_blond", ["RED"] = "kletterer.haar_red",
    };

    /// <summary>Nach Kennung des Barts, "" ist glatt.</summary>
    public static readonly IReadOnlyDictionary<string, string> Baerte = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [""] = "kletterer.bart_glatt", ["stoppeln"] = "kletterer.bart_stoppeln", ["schnauz_schmal"] = "kletterer.bart_schnauz_schmal",
        ["schnauz_normal"] = "kletterer.bart_schnauz_normal", ["schnauz_fett"] = "kletterer.bart_schnauz_fett", ["vollbart"] = "kletterer.bart_vollbart",
    };

    /// <summary>Was man auf dem Kopf trägt.</summary>
    public static readonly IReadOnlyDictionary<string, string> Koepfe = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["nichts"] = "kletterer.kopf_nichts", ["muetze"] = "kletterer.kopf_muetze", ["hut"] = "kletterer.kopf_hut",
        ["stirnband"] = "kletterer.kopf_stirnband", ["stirn"] = "kletterer.kopf_stirn", ["helm"] = "kletterer.kopf_helm",
        ["kapuze"] = "kletterer.kopf_kapuze", ["kapuze_fell"] = "kletterer.kopf_kapuze_fell",
    };

    /// <summary>Die sieben Aussehen (Herkunft des Gesichts).</summary>
    public static readonly IReadOnlyDictionary<string, string> Typen = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["europa"] = "kletterer.typ_europa", ["afrika"] = "kletterer.typ_afrika", ["ostasien"] = "kletterer.typ_ostasien",
        ["suedasien"] = "kletterer.typ_suedasien", ["zentralasien"] = "kletterer.typ_zentralasien", ["anden"] = "kletterer.typ_anden",
        ["gemischt"] = "kletterer.typ_gemischt",
    };

    private static readonly string[] Hochtraeger = { "kletterer.hochtraeger_einfach", "kletterer.hochtraeger_solide", "kletterer.hochtraeger_sehr_gut", "kletterer.hochtraeger_spitze" };
    public static string Schluessel(Hochtraegerstufe s) => Hochtraeger[(int)s];
    public static string Schluessel(Faehigkeit f) => Nach[f.Code()];
    public static string Schluessel(Vorlagenstufe s) => Stufen[s];
    public static string Schluessel(Talentstufe t) => Nach[t.Code()];
    public static string Schluessel(Schwerpunkt s) => Schwerpunkte[s.Code()];
    public static string Schluessel(Eigenschaft e) => Nach[e.Code];
}
