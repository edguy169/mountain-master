using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Tests.Eichen;

/// <summary>Ein Team, wie es an einem Berg unterwegs ist: wie oft es vorkommt und was jeder kann.</summary>
public sealed record Mischteam(double Anteil, params int[] Koennen);

/// <summary>Ein Berg zum Messen (EICHEN-B).</summary>
/// <param name="Oben">Echter Anteil der Leute oder Teams, die hinaufkommen, in Prozent. null, wenn es keine Zahl gibt.</param>
/// <param name="Tote">Echte Tote von 100 Leuten, die losgehen.</param>
/// <param name="Warum">Warum diese Mischung.</param>
public sealed record Messberg(string Name, string Karte, string Route, int Jahr, (int Von, int Bis) Monate, Schwerpunkt Wer, Mischteam[] Teams, double? Oben, double? Tote, string Woran, string Warum)
{
    public (int Kletterer, int Traeger)[]? Expedition { get; init; }
    public string Ziel { get; init; } = "";
    public int Tage { get; init; } = 60;
    /// <summary>Wie wichtig ihnen die Tour ist. An der Eiger-Nordwand der 1960er war sie für jeden ein großes Projekt.</summary>
    public Zielgewicht Gewicht { get; init; } = Zielgewicht.Normal;
    public string Ab { get; init; } = "";
    /// <summary>Für die Tafel Charakter (EICHEN-D, Punkt 18): "waghalsig", "gewoehnlich" oder "vorsichtig" für alle, null lässt es ausgelost.</summary>
    public string? Art { get; init; }
    /// <summary>Wie gut alle die Gefahr einschätzen, 0 lässt es wie das übrige Können.</summary>
    public int Risiko { get; init; }
}

public static class Messberge
{
    private static Mischteam T(double a, params int[] k) => new(a, k);
    /// <summary>Daran wird eingestellt.</summary>
    public static readonly Messberg[] Einstellen =
    {
        new("denali", "massiv_14_denali", "ROUTE_DENALI_WEST_BUTTRESS", 1995, (5, 7), Schwerpunkt.Hoehe, new[] { T(.35, 5), T(.45, 5), T(.2, 6) }, 52, .3, "Absturz, meist im Abstieg", "Gute Amateure zu viert bis sechst mit Lagern, ohne Träger. Sehr gemischte Teams kann die Messung bei Expeditionen nicht") { Expedition = new[] { (4, 0), (6, 0) }, Tage = 28 },
        new("matterhorn", "massiv_07_matterhorn", "ROUTE_MATTERHORN_H_RNLI_RIDGE", 2005, (7, 9), Schwerpunkt.Allrounder, new[] { T(.45, 7, 4), T(.2, 5, 5), T(.2, 5, 4), T(.1, 4, 4), T(.05, 6, 6) }, 50, .2, "Absturz, dann Steine", "Knapp die Hälfte geht mit Bergführer, ein Gast je Führer, die anderen sind Amateure zu zweit"),
        new("westflanke", "massiv_06_eiger_moench_jungfrau", "ROUTE_EIGER_WEST_FLANK", 1966, (7, 9), Schwerpunkt.Allrounder, new[] { T(.3, 7, 4), T(.25, 5, 5), T(.25, 5, 4), T(.2, 4, 4) }, 50, .2, "Absturz", "Wie am Matterhorn, etwas weniger mit Führer"),
        new("mittellegi", "massiv_06_eiger_moench_jungfrau", "ROUTE_EIGER_MITTELLEGI_RIDGE_EIGER_TRAVERSE", 1990, (7, 9), Schwerpunkt.Allrounder, new[] { T(.45, 7, 5), T(.35, 5, 5), T(.2, 6, 5) }, 50, .2, "Absturz", "Wie am Matterhorn, aber niemand mit weniger als 5, denn der Grat ist schwerer"),
        new("nordwand6", "massiv_06_eiger_moench_jungfrau", "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", 1965, (7, 8), Schwerpunkt.EisMixed, new[] { T(1, 6, 6) }, 35, 3, "Steine", "Nur Können 6, zum Vergleich der Stufen") { Ab = "MM_NEU_EIGER_ABSTIEG", Gewicht = Zielgewicht.Gross },
        new("nordwand7", "massiv_06_eiger_moench_jungfrau", "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", 1965, (7, 8), Schwerpunkt.EisMixed, new[] { T(1, 7, 7) }, 60, 3, "Steine", "Nur Können 7") { Gewicht = Zielgewicht.Gross },
        new("nordwand8", "massiv_06_eiger_moench_jungfrau", "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", 1965, (7, 8), Schwerpunkt.EisMixed, new[] { T(1, 8, 8) }, 85, 3, "Steine", "Nur Können 8") { Gewicht = Zielgewicht.Gross },
        new("nose", "massiv_09_yosemite", "ROUTE_EL_CAPITAN_THE_NOSE", 2015, (5, 10), Schwerpunkt.FelsBigWall, new[] { T(.25, 4, 4), T(.35, 5, 5), T(.25, 6, 5), T(.1, 6, 6), T(.05, 8, 8) }, 55, .1, "selten, Absturz", "Heute versuchen es viele, denen die Übung fehlt, dazu ein paar sehr gute"),
        new("montblanc", "massiv_05_mont_blanc", "MM_NEU_MONT_BLANC_LEICHTESTER_WEG", 2015, (6, 9), Schwerpunkt.Allrounder, new[] { T(.4, 7, 3, 3), T(.25, 5, 4), T(.2, 4, 4, 3), T(.15, 3, 3) }, 50, .04, "Steine und Absturz im Couloir", "Viele mit Führer und zwei Gästen, viele Anfänger"),
        new("everest", "massiv_01_everest", "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", 1970, (3, 3), Schwerpunkt.Hoehe, new[] { T(.5, 8), T(.5, 7) }, 22, 2.2, "Absturz und Lawine", "Ausgesuchte Leute, je Team im Schnitt 7 oder 8") { Expedition = new[] { (12, 20), (19, 37) }, Ziel = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", Tage = 75 },
    };

    /// <summary>Daran wird nie gedreht.</summary>
    public static readonly Messberg[] Gegenprobe =
    {
        new("annapurna", "massiv_11_annapurna", "ROUTE_ANNAPURNA_I_NORTH_NORTHWEST_FACE_1950_FRENCH_ROUTE", 1985, (3, 4), Schwerpunkt.Hoehe, new[] { T(.4, 7), T(.4, 6), T(.2, 8) }, 24, 4.0, "Lawine", "Mittlere Expeditionen der 1980er, sechs bis zehn Leute mit wenigen Hochträgern") { Expedition = new[] { (8, 5) }, Tage = 70 },
        new("manaslu", "massiv_101_manaslu", "ROUTE_MANASLU_NORTHEAST_FACE_JAPANESE_NORMAL_ROUTE", 1985, (3, 4), Schwerpunkt.Hoehe, new[] { T(.4, 7), T(.4, 6), T(.2, 8) }, 24, 2.9, "Lawine und Absturz", "Wie an der Annapurna") { Expedition = new[] { (8, 5) }, Tage = 70 },
        new("dhaulagiri", "massiv_12_dhaulagiri", "ROUTE_DHAULAGIRI_I_NORTHEAST_RIDGE_NORMAL_ROUTE", 1985, (3, 4), Schwerpunkt.Hoehe, new[] { T(.4, 7), T(.4, 6), T(.2, 8) }, 24, 2.7, "Lawine und Absturz", "Wie an der Annapurna") { Expedition = new[] { (8, 5) }, Tage = 70 },
        new("chooyu", "massiv_02_rolwaling_cho_oyu", "ROUTE_CHO_OYU_NORTHWEST_RIDGE_NORMAL_ROUTE", 1998, (8, 9), Schwerpunkt.Hoehe, new[] { T(.4, 6), T(.4, 5), T(.2, 7) }, 40, .5, "Absturz und Höhe", "Der leichteste Achttausender, viele mit Firma und weniger Erfahrung") { Expedition = new[] { (8, 5) }, Tage = 70 },
        new("rainier", "massiv_100_southern_washington_cascades_mount_rainier", "MM_NEU_MOUNT_RAINIER_LEICHTESTER_WEG", 2005, (6, 8), Schwerpunkt.Allrounder, new[] { T(.45, 7, 3, 3), T(.3, 4, 4, 4), T(.15, 5, 5), T(.1, 3, 3) }, 50, .03, "Absturz, umgekehrt aus Erschöpfung", "Knapp die Hälfte mit Führer und Anfängern am Seil"),
        new("mountcook", "massiv_56_neuseelaendische_alpen_aoraki_mount_cook", "ROUTE_AORAKI_MOUNT_COOK_LINDA_GLACIER_NORMAL_ROUTE", 1990, (12, 1), Schwerpunkt.EisMixed, new[] { T(.3, 7, 4), T(.35, 5, 5), T(.2, 5, 4), T(.15, 6, 6) }, null, .4, "Absturz und Lawine", "Meist gute Amateure zu zweit. 0,19 % je Tag, eine Tour hat rund zwei Klettertage"),
        new("kilimandscharo", "massiv_171_kilimanjaro", "MM_NEU_KILIMANJARO_LEICHTESTER_WEG", 2005, (6, 10), Schwerpunkt.Allrounder, new[] { T(.6, 6, 3, 2, 2), T(.4, 6, 3, 3) }, 61, .014, "Höhe", "Fast nur Wanderer mit einheimischem Führer, 4 bis 5 Tage"),
    };

    /// <summary>Quer durch alles, nur zum Suchen nach Mustern. Wo keine echte Zahl belegt ist, steht keine. Die Teams sind geschätzt: zwei Fünftel einen Punkt über der Route, drei Zehntel so gut wie die Route verlangt, drei Zehntel mit einem, der zwei Punkte mehr kann.</summary>
    public static readonly Messberg[] Quer =
    {
        Q("walker", "massiv_05_mont_blanc", "ROUTE_GRANDES_JORASSES_NORTH_FACE_WALKER_SPUR_CASSIN", 6, 1975, (7, 8), Schwerpunkt.EisMixed),
        Q("tacul", "massiv_05_mont_blanc", "MM_NEU_MONT_BLANC_DU_TACUL_LEICHTESTER_WEG", 3, 2010, (6, 9), Schwerpunkt.Allrounder),
        Q("verte", "massiv_05_mont_blanc", "MM_NEU_AIGUILLE_VERTE_LEICHTESTER_WEG", 3, 1975, (6, 8), Schwerpunkt.EisMixed),
        Q("jorasses", "massiv_05_mont_blanc", "MM_NEU_GRANDES_JORASSES_LEICHTESTER_WEG", 3, 1985, (7, 8), Schwerpunkt.Allrounder),
        Q("ortler", "massiv_27_ortler_adamello_brenta", "MM_NEU_ORTLER_LEICHTESTER_WEG", 3, 1995, (7, 9), Schwerpunkt.Allrounder),
        Q("bernina", "massiv_29_bernina_bergell", "MM_NEU_PIZ_BERNINA_LEICHTESTER_WEG", 4, 1995, (7, 9), Schwerpunkt.Allrounder),
        Q("badile", "massiv_29_bernina_bergell", "ROUTE_PIZ_BADILE_NORTHEAST_FACE_CASSIN_ROUTE", 6, 1985, (7, 9), Schwerpunkt.Allrounder),
        Q("civetta", "massiv_08_tre_cime", "ROUTE_MONTE_CIVETTA_NORTHWEST_FACE_COMICI_BENEDETTI", 6, 1985, (7, 9), Schwerpunkt.FelsBigWall),
        Q("zinnen", "massiv_08_tre_cime", "ROUTE_TRE_CIME_DI_LAVAREDO_CIMA_GRANDE_NORTH_FACE_COMICI_DIMAI", 7, 1985, (7, 9), Schwerpunkt.FelsBigWall),
        Q("glockner", "massiv_24_grossglockner_zillertal", "MM_NEU_GROSSGLOCKNER_LEICHTESTER_WEG", 3, 2000, (6, 9), Schwerpunkt.Allrounder),
        Q("pallavicini", "massiv_24_grossglockner_zillertal", "ROUTE_GROSSGLOCKNER_PALLAVICINI_COULOIR", 4, 1985, (5, 6), Schwerpunkt.EisMixed),
        Q("ecrins", "massiv_33_ecrins", "MM_NEU_BARRE_DES_ECRINS_LEICHTESTER_WEG", 3, 1995, (6, 8), Schwerpunkt.Allrounder),
        Q("meije", "massiv_33_ecrins", "MM_NEU_LA_MEIJE_LEICHTESTER_WEG", 4, 1995, (7, 8), Schwerpunkt.Allrounder),
        Q("monterosa", "massiv_07_matterhorn", "MM_NEU_DUFOURSPITZE_MONTE_ROSA_LEICHTESTER_WEG", 3, 1995, (7, 8), Schwerpunkt.Allrounder),
        Q("weisshorn", "massiv_07_matterhorn", "MM_NEU_WEISSHORN_LEICHTESTER_WEG", 3, 1995, (7, 8), Schwerpunkt.Allrounder),
        Q("matterhornnord", "massiv_07_matterhorn", "ROUTE_MATTERHORN_NORTH_FACE_SCHMID_ROUTE", 6, 1985, (7, 9), Schwerpunkt.EisMixed),
        Q("granparadiso", "massiv_35_gran_paradiso", "MM_NEU_GRAN_PARADISO_LEICHTESTER_WEG", 3, 1995, (6, 9), Schwerpunkt.Allrounder),
        Q("watzmannost", "massiv_19_berchtesgadener_alpen", "ROUTE_WATZMANN_EAST_FACE_BERCHTESGADENER_WEG", 3, 1990, (7, 9), Schwerpunkt.Allrounder),
        Q("towerridge", "massiv_60_ben_nevis_und_glencoe", "ROUTE_BEN_NEVIS_TOWER_RIDGE", 3, 1990, (5, 9), Schwerpunkt.Allrounder),
        Q("pointfive", "massiv_60_ben_nevis_und_glencoe", "ROUTE_BEN_NEVIS_POINT_FIVE_GULLY", 5, 1985, (2, 3), Schwerpunkt.EisMixed),
        Q("gerlach", "massiv_68_hohe_tatra", "MM_NEU_GERLACHOVSKY_STIT_LEICHTESTER_WEG", 3, 1995, (7, 9), Schwerpunkt.Allrounder),
        Q("triglav", "massiv_69_julische_alpen", "MM_NEU_TRIGLAV_LEICHTESTER_WEG", 2, 1995, (7, 9), Schwerpunkt.Allrounder),
        Q("aneto", "massiv_71_pyrenaeen_aneto", "MM_NEU_ANETO_LEICHTESTER_WEG", 2, 1995, (7, 9), Schwerpunkt.Allrounder),
        Q("elbrus", "massiv_74_kaukasus_mount_elbrus", "MM_NEU_MOUNT_ELBRUS_LEICHTESTER_WEG", 3, 2000, (7, 8), Schwerpunkt.Allrounder),
        Q("toubkal", "massiv_200_high_atlas_jebel_toubkal", "MM_NEU_JEBEL_TOUBKAL_LEICHTESTER_WEG", 3, 2000, (5, 9), Schwerpunkt.Allrounder),
        Q("mountkenya", "massiv_89_mount_kenya", "MM_NEU_NELION_LEICHTESTER_WEG", 4, 1985, (7, 9), Schwerpunkt.Allrounder),
        Q("grandteton", "massiv_77_teton_range", "MM_NEU_GRAND_TETON_LEICHTESTER_WEG", 4, 1995, (7, 8), Schwerpunkt.Allrounder),
        Q("robson", "massiv_78_kanadische_rockies_mount_robson", "ROUTE_MOUNT_ROBSON_KAIN_FACE", 4, 1985, (7, 8), Schwerpunkt.EisMixed),
        Q("assiniboine", "massiv_78_kanadische_rockies_mount_assiniboine", "MM_NEU_MOUNT_ASSINIBOINE_LEICHTESTER_WEG", 3, 1995, (7, 8), Schwerpunkt.Allrounder),
        Q("bugaboo", "massiv_164_bugaboos", "MM_NEU_BUGABOO_SPIRE_LEICHTESTER_WEG", 5, 1990, (7, 8), Schwerpunkt.Allrounder),
        Q("hood", "massiv_111_oregon_cascades_mount_hood", "MM_NEU_MOUNT_HOOD_LEICHTESTER_WEG", 3, 2000, (5, 6), Schwerpunkt.Allrounder),
        Q("snakedike", "massiv_09_yosemite", "ROUTE_HALF_DOME_SNAKE_DIKE", 5, 1995, (5, 9), Schwerpunkt.FelsBigWall),
        Q("halfdome", "massiv_09_yosemite", "ROUTE_HALF_DOME_REGULAR_NORTHWEST_FACE", 8, 1990, (6, 9), Schwerpunkt.FelsBigWall),
        Q("orizaba", "massiv_185_central_mexican_volcanoes_pico_de_orizaba", "MM_NEU_ORIZABA_LEICHTESTER_WEG", 2, 2000, (11, 2), Schwerpunkt.Allrounder),
        Q("cotopaxi", "massiv_96_cotopaxi", "MM_NEU_COTOPAXI_LEICHTESTER_WEG", 3, 2000, (6, 8), Schwerpunkt.Allrounder),
        Q("chimborazo", "massiv_96_ecuadorian_andes_chimborazo", "MM_NEU_CHIMBORAZO_LEICHTESTER_WEG", 4, 1990, (12, 1), Schwerpunkt.Allrounder),
        Q("huayna", "massiv_97_cordillera_real_huayna_potosi", "MM_NEU_HUAYNA_POTOSI_LEICHTESTER_WEG", 3, 2000, (6, 8), Schwerpunkt.Allrounder),
        Q("fitzroy", "massiv_10_fitz_roy_cerro_torre", "MM_NEU_FITZ_ROY_LEICHTESTER_WEG", 7, 2005, (12, 1), Schwerpunkt.EisMixed),
        Q("fuji", "massiv_54_fuji", "MM_NEU_MOUNT_FUJI_LEICHTESTER_WEG", 2, 2000, (7, 8), Schwerpunkt.Allrounder),
        Q("wadirum", "massiv_128_wadi_rum", "MM_NEU_JEBEL_RUM_LEICHTESTER_WEG", 3, 1995, (10, 11), Schwerpunkt.Allrounder),
        // Neue Gegenprobe für EICHEN-C, daran wird nie etwas eingestellt
        E("gasherbrum2", "massiv_03_broad_peak", "MM_NEU_GASHERBRUM_II_LEICHTESTER_WEG", (6, 6, 7), 1990, 6, 8, 0, 60),
        E("piklenin", "massiv_215_trans_alay_range", "MM_NEU_LENIN_PEAK_LEICHTESTER_WEG", (5, 5, 6), 1990, 7, 8, 0, 35),
        E("vinson", "massiv_169_sentinel_range", "MM_NEU_VINSON_LEICHTESTER_WEG", (5, 4, 6), 2000, 12, 6, 0, 20),
        E("logan", "massiv_166_saint_elias_mountains_mount_logan", "MM_NEU_LOGAN_LEICHTESTER_WEG", (5, 5, 6), 1995, 5, 6, 0, 26),
        E("aconcagua", "massiv_98_principal_cordillera_aconcagua", "MM_NEU_ACONCAGUA_LEICHTESTER_WEG", (5, 6, 7), 1995, 1, 6, 0, 40),
        E("huascaran", "massiv_88_cordillera_blanca_huascaran_sur", "MM_NEU_HUASCARAN_SUR_LEICHTESTER_WEG", (5, 6, 7), 1990, 6, 6, 0, 40),
        E("muztagh", "massiv_201_kongur_shan_muztagh_ata", "MM_NEU_MUZTAGH_ATA_LEICHTESTER_WEG", (5, 6, 7), 2000, 7, 8, 0, 50),
        E("amadablam", "massiv_01_everest", "MM_NEU_AMA_DABLAM_LEICHTESTER_WEG", (6, 7, 7), 1995, 3, 6, 4, 40),
        E("lhotse", "massiv_01_everest", "MM_NEU_LHOTSE_LEICHTESTER_WEG", (6, 7, 8), 1985, 3, 8, 10, 75),
        E("kangch", "massiv_95_kangchenjunga", "MM_NEU_KANGCHENJUNGA_LEICHTESTER_WEG", (6, 7, 8), 1985, 3, 8, 10, 75),
        E("k2", "massiv_03_k2", "MM_NEU_K2_LEICHTESTER_WEG", (6, 7, 8), 1985, 5, 10, 10, 75),
        E("broadpeak", "massiv_03_broad_peak", "MM_NEU_BROAD_PEAK_LEICHTESTER_WEG", (6, 7, 8), 1985, 5, 8, 0, 75),
        E("nanga", "massiv_13_nanga_parbat", "MM_NEU_NANGA_PARBAT_LEICHTESTER_WEG", (6, 7, 8), 1985, 5, 8, 0, 75),
    };
    /// <summary>Weitere Routen an denselben Bergen (EICHEN-G). Je Berg die übliche und schwerere Routen, je Route Teams zwei Punkte unter, auf und zwei über ihrem Niveau.
    /// Das Niveau ist das der geeichten Teams an der üblichen Route, plus so viele Punkte, wie die Route schwerer ist (höchster Wert in Fels oder Eis aus der Karte).
    /// Eingestellt wird an den üblichen Routen, die anderen sind nur Gegenprobe.</summary>
    private static readonly (string Basis, string Kurz, string Route, int Niveau)[] RoutenPlan =
    {
        ("everest", "ueblich", "", 7), ("everest", "westgrat", "ROUTE_MOUNT_EVEREST_WEST_RIDGE_HORNBEIN_COULOIR", 7), ("everest", "suedwest", "ROUTE_MOUNT_EVEREST_SOUTHWEST_FACE", 8), ("everest", "nord", "ROUTE_MOUNT_EVEREST_NORTHEAST_RIDGE_NORTH_COL", 7),   // FIX-20
        ("k2", "ueblich", "", 7), ("k2", "nordost", "ROUTE_K2_NORTHEAST_RIDGE", 6), ("k2", "polen", "ROUTE_K2_POLISH_LINE_SOUTH_FACE", 7),
        ("annapurna", "ueblich", "", 7), ("annapurna", "sued", "ROUTE_ANNAPURNA_I_SOUTH_FACE_BRITISH_ROUTE", 8),
        ("manaslu", "ueblich", "", 7), ("manaslu", "nordwest", "ROUTE_MANASLU_NORTHWEST_FACE_WEST_ROUTE", 9),
        ("dhaulagiri", "ueblich", "", 7), ("dhaulagiri", "ost", "ROUTE_DHAULAGIRI_I_EAST_FACE", 8),
        ("chooyu", "ueblich", "", 6), ("chooyu", "suedost", "ROUTE_CHO_OYU_SOUTHEAST_RIDGE", 8),
        ("denali", "ueblich", "", 5), ("denali", "westrippe", "ROUTE_DENALI_WEST_RIB", 7), ("denali", "cassin", "ROUTE_DENALI_CASSIN_RIDGE", 8),
        ("matterhorn", "ueblich", "", 5), ("matterhorn", "zmutt", "ROUTE_MATTERHORN_ZMUTT_RIDGE", 6), ("matterhorn", "nordwand", "ROUTE_MATTERHORN_NORTH_FACE_SCHMID_ROUTE", 8),
        ("westflanke", "ueblich", "", 5), ("mittellegi", "ueblich", "", 6), ("nordwand6", "ueblich", "", 8),
        ("nose", "ueblich", "", 5), ("nose", "salathe", "ROUTE_EL_CAPITAN_SALATH_WALL", 5), ("nose", "halfdome", "ROUTE_HALF_DOME_REGULAR_NORTHWEST_FACE", 5),
        ("montblanc", "ueblich", "", 4), ("montblanc", "brenva", "ROUTE_MONT_BLANC_BRENVA_SPUR", 6), ("montblanc", "major", "ROUTE_MONT_BLANC_ROUTE_MAJOR", 6),
        ("rainier", "ueblich", "", 4), ("rainier", "liberty", "ROUTE_MOUNT_RAINIER_LIBERTY_RIDGE", 7),
        ("mountcook", "ueblich", "", 5), ("mountcook", "caroline", "ROUTE_AORAKI_MOUNT_COOK_CAROLINE_FACE_CLIT_ROUTE", 6),
    };
    public static readonly Messberg[] Routen = new[] { Q("cassin", "massiv_14_denali", "ROUTE_DENALI_CASSIN_RIDGE", 6, 1965, (6, 7), Schwerpunkt.EisMixed),
        // EICHEN-K, Nachtrag: dieselbe Route als Expedition (1961 ging eine große Mannschaft) und zu zweit Ende der 70er. Nur Messung, keine eigene Regel
        Q("cassin_exp", "massiv_14_denali", "ROUTE_DENALI_CASSIN_RIDGE", 6, 1965, (6, 7), Schwerpunkt.EisMixed) with { Teams = new[] { T(.4, 7), T(.3, 7), T(.3, 8) }, Expedition = new[] { (6, 0) }, Tage = 40 },
        Q("cassin_1978", "massiv_14_denali", "ROUTE_DENALI_CASSIN_RIDGE", 6, 1978, (6, 7), Schwerpunkt.EisMixed) }.Concat(RoutenPlan.SelectMany(p =>
    {
        var b = Einstellen.Concat(Gegenprobe).Concat(Quer).First(x => x.Name == p.Basis);
        return new[] { ("u", -2), ("a", 0), ("o", 2) }.Select(s => { int k = Math.Clamp(p.Niveau + s.Item2, 1, 10); return b with { Name = $"r_{p.Basis}_{p.Kurz}_{s.Item1}", Route = p.Route.Length > 0 ? p.Route : b.Route, Teams = new[] { b.Expedition is null ? T(1, k, k) : T(1, k) }, Oben = null, Tote = null }; });
    })).ToArray();
    private static Messberg Q(string name, string karte, string route, int schwer, int jahr, (int, int) monate, Schwerpunkt wer) => new(name, karte, route, jahr, monate, wer, new[] { T(.4, schwer + 1, schwer + 1), T(.3, schwer + 1, schwer), T(.3, schwer + 2, schwer) }, null, null, "", "Geschätzt nach der Schwere der Route");
    private static Messberg E(string name, string karte, string route, (int A, int B, int C) k, int jahr, int monat, int leute, int traeger, int tage) => new(name, karte, route, jahr, (monat, monat), Schwerpunkt.Hoehe, new[] { T(.4, k.A), T(.4, k.B), T(.2, k.C) }, null, null, "", "Mittlere Expedition, geschätzt") { Expedition = new[] { (leute, traeger) }, Tage = tage };

    public static IEnumerable<Messberg> Alle(string nur) => nur switch { "" or "einstellen" => Einstellen, "gegenprobe" => Gegenprobe, "quer" => Quer, "routen" => Routen, _ => Einstellen.Concat(Gegenprobe).Concat(Quer).Concat(Routen).Where(b => nur.Split(',').Any(n => b.Name.StartsWith(n, StringComparison.Ordinal))) };
}
