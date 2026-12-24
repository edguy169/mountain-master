namespace MountainMaster.Kern.Entscheiden;

/// <summary>Charakter und Vorlieben, die am Berg beim Entscheiden zählen (P170, P175 bis P178, P297). Einmal aus den Eigenschaften gelesen, danach nur noch nachgesehen.</summary>
[Flags]
public enum Wesen : ulong
{
    Keines = 0,
    Waghalsig = 1UL << 0, Vorsichtig = 1UL << 1, Furchtlos = 1UL << 2, Aengstlich = 1UL << 3, Stur = 1UL << 4, Geduldig = 1UL << 5, Ungeduldig = 1UL << 6, Wetteifernd = 1UL << 7,
    Unabhaengig = 1UL << 8, Teamspieler = 1UL << 9, Egoistisch = 1UL << 10, Abgebrueht = 1UL << 11, GeborenerAnfuehrer = 1UL << 12, Konfliktscheu = 1UL << 13, Streitlustig = 1UL << 14, Treu = 1UL << 15,
    RuhigUnterDruck = 1UL << 16, NeigtZuPanik = 1UL << 17, Optimistisch = 1UL << 18, Pessimistisch = 1UL << 19, Selbstsicher = 1UL << 20, Unsicher = 1UL << 21, Diszipliniert = 1UL << 22, Undiszipliniert = 1UL << 23,
    Starr = 1UL << 24, Mitfuehlend = 1UL << 25, Gefuehlskalt = 1UL << 26, Verantwortungsbewusst = 1UL << 27, Verantwortungslos = 1UL << 28, Ehrgeizig = 1UL << 29, OhneEhrgeiz = 1UL << 30, Stolz = 1UL << 31,
    Bescheiden = 1UL << 32, Entschlossen = 1UL << 33, Unentschlossen = 1UL << 34, Kontrollierend = 1UL << 35, Gelassen = 1UL << 36, Gesellig = 1UL << 37, Verschlossen = 1UL << 38, Misstrauisch = 1UL << 39,
    Aufopfernd = 1UL << 40, Widerstandsfaehig = 1UL << 41, LeichtEntmutigt = 1UL << 42, Abenteuerlustig = 1UL << 43, Anpassungsfaehig = 1UL << 44, Vertrauensvoll = 1UL << 45, Visionaer = 1UL << 46,
    /// <summary>Geht nie allein, auch wenn es sein müsste (P150).</summary>
    NieAllein = 1UL << 48,
    NieFreiAllein = 1UL << 49,
}

public static class Wesenszuege
{
    private static readonly (string Code, string Programm, Wesen W)[] Liste =
    {
        ("RECKLESS", "waghalsig", Wesen.Waghalsig), ("CAUTIOUS", "vorsichtig", Wesen.Vorsichtig), ("FEARLESS", "furchtlos", Wesen.Furchtlos), ("NERVOUS", "aengstlich", Wesen.Aengstlich), ("STUBBORN", "stur", Wesen.Stur),
        ("PATIENT", "geduldig", Wesen.Geduldig), ("IMPATIENT", "ungeduldig", Wesen.Ungeduldig), ("COMPETITIVE", "wetteifernd", Wesen.Wetteifernd), ("INDEPENDENT", "unabhaengig", Wesen.Unabhaengig), ("TEAM_PLAYER", "teamspieler", Wesen.Teamspieler),
        ("SELFISH", "egoistisch", Wesen.Egoistisch), ("COLD_BLOODED", "abgebrueht", Wesen.Abgebrueht), ("NATURAL_LEADER", "geborener_anfuehrer", Wesen.GeborenerAnfuehrer), ("CONFLICT_AVERSE", "konfliktscheu", Wesen.Konfliktscheu),
        ("CONFRONTATIONAL", "streitlustig", Wesen.Streitlustig), ("LOYAL", "treu", Wesen.Treu), ("CALM_UNDER_PRESSURE", "ruhig", Wesen.RuhigUnterDruck), ("PANIC_PRONE", "panik", Wesen.NeigtZuPanik), ("OPTIMISTIC", "optimistisch", Wesen.Optimistisch),
        ("PESSIMISTIC", "pessimistisch", Wesen.Pessimistisch), ("CONFIDENT", "selbstsicher", Wesen.Selbstsicher), ("INSECURE", "unsicher", Wesen.Unsicher), ("DISCIPLINED", "diszipliniert", Wesen.Diszipliniert), ("UNDISCIPLINED", "undiszipliniert", Wesen.Undiszipliniert),
        ("RIGID", "starr", Wesen.Starr), ("EMPATHETIC", "mitfuehlend", Wesen.Mitfuehlend), ("CALLOUS", "gefuehlskalt", Wesen.Gefuehlskalt), ("RESPONSIBLE", "verantwortungsbewusst", Wesen.Verantwortungsbewusst), ("IRRESPONSIBLE", "verantwortungslos", Wesen.Verantwortungslos),
        ("AMBITIOUS", "ehrgeizig", Wesen.Ehrgeizig), ("UNAMBITIOUS", "ohne_ehrgeiz", Wesen.OhneEhrgeiz), ("PROUD", "stolz", Wesen.Stolz), ("HUMBLE", "bescheiden", Wesen.Bescheiden), ("DECISIVE", "entschlossen", Wesen.Entschlossen), ("INDECISIVE", "unentschlossen", Wesen.Unentschlossen),
        ("CONTROLLING", "kontrollierend", Wesen.Kontrollierend), ("EASYGOING", "gelassen", Wesen.Gelassen), ("SOCIABLE", "gesellig", Wesen.Gesellig), ("RESERVED", "verschlossen", Wesen.Verschlossen), ("SUSPICIOUS", "misstrauisch", Wesen.Misstrauisch), ("TRUSTING", "vertrauensvoll", Wesen.Vertrauensvoll), ("VISIONARY", "visionaer", Wesen.Visionaer),
        ("SELF_SACRIFICING", "aufopfernd", Wesen.Aufopfernd), ("RESILIENT", "widerstandsfaehig", Wesen.Widerstandsfaehig), ("DEMORALIZED_EASILY", "leicht_entmutigt", Wesen.LeichtEntmutigt), ("ADVENTUROUS", "abenteuerlustig", Wesen.Abenteuerlustig), ("ADAPTABLE", "anpassungsfaehig", Wesen.Anpassungsfaehig),
        ("NO_SOLO", "nie_allein", Wesen.NieAllein), ("NO_FREE_SOLO", "nie_frei_allein", Wesen.NieFreiAllein),
    };
    private static readonly Dictionary<string, Wesen> NachCode = Liste.ToDictionary(x => x.Code, x => x.W, StringComparer.Ordinal), NachProgramm = Liste.ToDictionary(x => x.Programm, x => x.W, StringComparer.Ordinal);

    public static Wesen Von(Kletterer k, Eigenschaften alle)
    {
        var w = Wesen.Keines;
        foreach (byte nr in k.Eigenschaften) if (NachCode.TryGetValue(alle[nr].Code, out var x)) w |= x;
        return w;
    }
    /// <summary>Nach dem Namen, den die Datendateien benutzen (etwa ohne_ehrgeiz). Keines, wenn er am Berg nicht zählt.</summary>
    public static Wesen NachName(string programm) => NachProgramm.GetValueOrDefault(programm);
    public static bool Hat(this Wesen w, Wesen eines) => (w & eines) != 0;
}
