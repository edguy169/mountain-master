using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>
/// Die Regeln für den Start ohne Kindheit (P186), die Sonderfälle und wohin die Punkte gehen (Kapitel "Wie viel Können
/// jemand bekommt"). Gilt für den neuen Kletterer des Spielers und für die gewürfelten.
/// </summary>
public static class Startregeln
{
    public const int ErstesJahr = 1963;
    public const int AlterVon = 18, AlterBis = 23;
    /// <summary>Leute aus Vorlagen und gewürfelten Teams (P334, Startwerte).</summary>
    public const int VorlageAlterVon = 20, VorlageEliteAlterVon = 25, VorlageAlterBis = 40;
    /// <summary>So alt kann man in einer einzelnen Tour oder Expedition jemanden machen. Dort enden die Tabellen in daten/koerper.json. Gewürfelt wird nur bis <see cref="VorlageAlterBis"/>.</summary>
    public const int WahlAlterBis = 80;
    public const int KoerperHoechstens = 2, CharakterVon = 3, CharakterBis = 6;
    /// <summary>Wie viele Vorlieben die anderen höchstens bekommen (daten/eigenschaften_verteilung.json "anzahl").</summary>
    public const int MagHoechstens = 4, MachtNieHoechstens = 2, GegendHoechstens = 2;

    private static readonly HashSet<string> Sowjetunion = new(StringComparer.Ordinal) { "RUSSIAN", "KAZAKH", "GEORGIAN", "KYRGYZ" };

    /// <summary>Staatskader: in China immer, in der Sowjetunion bis Ende 1989. Anders kann man dort nicht klettern.</summary>
    public static bool Staatskader(string land, int jahr) => land == "CHINESE" || (Sowjetunion.Contains(land) && jahr <= 1989);

    /// <summary>China nimmt von 1966 bis 1972 niemanden auf.</summary>
    public static bool Aufnahme(string land, int jahr) => !(land == "CHINESE" && jahr is >= 1966 and <= 1972);

    public static IReadOnlyList<int> Alter(string land, int jahr) =>
        !Aufnahme(land, jahr) ? Array.Empty<int>() : Staatskader(land, jahr) ? new[] { 20, 21, 22, 23 } : new[] { 18, 19, 20, 21, 22, 23 };

    /// <summary>Bei einer einzelnen Tour geht das Alter bis 80.</summary>
    public static IReadOnlyList<int> AlterEinzeltour(string land, int jahr) => Alter(land, jahr) is { Count: > 0 } a ? Enumerable.Range(a[0], WahlAlterBis - a[0] + 1).ToArray() : Array.Empty<int>();

    // „Wie viel Können jemand bekommt“, Spalten 24 bis 26 und ab 27: 30 solide, 40 erfahren, 50 Könner, 65 Elite, 80 Weltklasse, 100 Legende, je in Prozent
    private static readonly (int Punkte, double Bis26, double Ab27)[] Aeltere = { (30, 43, 43), (40, 29, 28), (50, 14, 14), (65, 9, 9), (80, 5, 5), (100, 0, 1) };
    public static double AnteilAeltere(int punkte, int alter) => Aeltere.First(x => x.Punkte == punkte) is var a && alter < 27 ? a.Bis26 : a.Ab27;
    public static IReadOnlyList<int> PunkteAeltere(int alter) => Aeltere.Where(x => AnteilAeltere(x.Punkte, alter) > 0).Select(x => x.Punkte).ToArray();

    public static IReadOnlyList<int> AlterNachVorlage(string land, int jahr, Vorlagenstufe stufe)
    {
        if (!Aufnahme(land, jahr)) return Array.Empty<int>();
        int von = stufe == Vorlagenstufe.Elite ? VorlageEliteAlterVon : VorlageAlterVon;
        return Enumerable.Range(von, WahlAlterBis - von + 1).ToArray();
    }

    /// <summary>Welche Punkte man in diesem Alter wählen kann.</summary>
    public static IReadOnlyList<int> Punkte(string land, bool sherpa, int alter, int jahr)
    {
        if (Staatskader(land, jahr)) return new[] { 30, 40, 50 };
        if (sherpa) return alter < 20 ? new[] { 20, 30 } : new[] { 20, 30, 40, 50, 65 };
        return alter < 20 ? new[] { 14, 20, 30 } : new[] { 20, 30, 40, 50 };
    }

    /// <summary>
    /// Im Staatskader kein niedriges und normales Talent. Aus der Sowjetunion gilt das nur bis 23, darüber nur
    /// kein niedriges; aus China immer (Konzept "Vorher ausgesiebt").
    /// </summary>
    public static bool TalentErlaubt(string land, int jahr, Talentstufe t, int alter = AlterVon) =>
        !Staatskader(land, jahr) || (t != Talentstufe.Niedrig && (t != Talentstufe.Normal || (land != "CHINESE" && alter > AlterBis)));

    /// <summary>Höchster Wert je Punktzahl. Ab 65 entscheidet allein das Talent.</summary>
    public static int HoechstwertDurchPunkte(int punkte) => punkte switch { <= 14 => 3, <= 20 => 4, <= 30 => 5, <= 40 => 6, <= 50 => 7, _ => 10 };

    public static int Hoechstwert(int punkte, Talentstufe t, Schwerpunkt s, Faehigkeit f) => Math.Min(HoechstwertDurchPunkte(punkte), Hoechstwerte.Fuer(t, s, f));

    // Was ein Wert zusammen kostet, Stelle 0 ist Wert 1.
    private static readonly int[] KostenBis = { 1, 2, 3, 4, 5, 6, 8, 10, 13, 16 };
    public static int Kosten(int wert) => KostenBis[wert - 1];
    public static int Kosten(IEnumerable<byte> werte) => werte.Sum(w => KostenBis[w - 1]);

    /// <summary>Region für Talent und Eigenschaften (daten/eigenschaften_verteilung.json).</summary>
    public static string TalentRegion(string land, string liste) => liste == Namen.Sherpa ? "Sherpas" : land switch
    {
        "GERMAN" or "AUSTRIAN" or "SWISS" or "BRITISH" or "SPANISH" or "FRENCH" or "ITALIAN" or "NORWEGIAN" or "SWEDISH" => "Westeuropa",
        "SLOVAK" or "SLOVENIAN" or "POLISH" or "CZECH" => "Osteuropa",
        "RUSSIAN" or "KAZAKH" or "GEORGIAN" or "KYRGYZ" => "Sowjetunion",
        "CHINESE" => "China",
        "NEPALESE" or "INDIAN" => "Nepal, Indien",
        "PAKISTANI" => "Pakistan",
        "JAPANESE" or "SOUTH_KOREAN" => "Japan, Südkorea",
        "AUSTRALIAN" or "NEW_ZEALANDER" => "Australien, Neuseeland",
        "AMERICAN" or "CANADIAN" => "USA, Kanada",
        "ARGENTINIAN" or "CHILEAN" or "PERUVIAN" or "BOLIVIAN" or "ECUADORIAN" or "COLOMBIAN" => "Südamerika",
        "KENYAN" or "SOUTH_AFRICAN" => "Afrika",
        _ => throw new ArgumentException("Land ohne Region: " + land, nameof(land)),
    };

    /// <summary>Region für das Profil (daten/herkunft.json).</summary>
    public static string ProfilRegion(string land, string ort) => land switch
    {
        "PAKISTANI" => ort.Contains("HINDU", StringComparison.Ordinal) ? "HINDU_KUSH" : ort.Contains("HIMALAYA", StringComparison.Ordinal) ? "HIMALAYA" : "KARAKORAM",
        "NEPALESE" or "INDIAN" => "HIMALAYA",
        _ => TalentRegion(land, "") switch
        {
            "Westeuropa" => "EUROPE", "Osteuropa" => "EASTERN_EUROPE", "Sowjetunion" => "USSR", "China" => "CHINA",
            "Japan, Südkorea" => "JAPAN", "Australien, Neuseeland" => "OCEANIA", "USA, Kanada" => "NORTH_AMERICA",
            "Südamerika" => "SOUTH_AMERICA", _ => "AFRICA",
        },
    };
}

/// <summary>Wohin die Punkte gehen: Profile mit mehr und weniger Gewicht, und wie oft welches Profil zu Region und Talent passt.</summary>
public sealed class Profile
{
    public const string BigWall = "BIG_WALL";

    private readonly string[] _namen;
    private readonly Dictionary<string, double[]> _jeRegion = new(StringComparer.Ordinal);
    private readonly double[][] _jeTalent;

    public Profile(JsonElement herkunft)
    {
        var p = herkunft.GetProperty("profil_und_talent_je_region");
        _namen = p.GetProperty("skill_distribution_profiles").EnumerateArray().Select(x => x.GetString()!).ToArray();
        double Mal(JsonElement zeichen) => zeichen.GetString() switch { "++" => 2, "+" => 1.4, "=" => 1, "-" => 0.6, "--" => 0.2, "Ø" => 0, var z => throw new InvalidDataException("Zeichen " + z) };
        foreach (var r in p.GetProperty("skill_profile_region_bias").EnumerateObject())
            _jeRegion[r.Name] = _namen.Select(n => Mal(r.Value.GetProperty(n))).ToArray();
        var talent = p.GetProperty("talent_template_to_skill_profile_bias");
        _jeTalent = Begriffe.SchwerpunktCodes.Select(s => _namen.Select(n => Mal(talent.GetProperty(s).GetProperty(n))).ToArray()).ToArray();
    }

    public IReadOnlyList<string> Alle => _namen;

    public string Wuerfle(Zufall r, string region, Schwerpunkt s) =>
        r.Choices(_namen, _namen.Select((_, i) => _jeRegion[region][i] * _jeTalent[(int)s][i]).ToList())[0];

    /// <summary>Gewicht jeder Fähigkeit: 10, dazu der Wert aus der Tabelle im Konzept.</summary>
    public static int[] Gewichte(string profil)
    {
        var g = Enumerable.Repeat(10, Begriffe.AnzahlFaehigkeiten).ToArray();
        void P(Faehigkeit f, int um) => g[(int)f] += um;
        switch (profil)
        {
            case "ALL_ROUNDER": break;
            case "ROCK_CLIMBER": P(Faehigkeit.Fels, 2); P(Faehigkeit.Kraft, 1); P(Faehigkeit.Nerven, 1); P(Faehigkeit.Hoehe, -1); break;
            case "BIG_WALL": P(Faehigkeit.Fels, 2); P(Faehigkeit.Kraft, 1); P(Faehigkeit.Ueberleben, 1); P(Faehigkeit.Fuehrung, -1); break;
            case "ICE_MIXED": P(Faehigkeit.Eis, 2); P(Faehigkeit.Risiko, 1); P(Faehigkeit.Ueberleben, 1); P(Faehigkeit.Fels, -1); break;
            case "HIGH_ALTITUDE": P(Faehigkeit.Hoehe, 2); P(Faehigkeit.Ausdauer, 2); P(Faehigkeit.Ueberleben, 1); P(Faehigkeit.Fels, -1); break;
            case "ENDURANCE_SPEED": P(Faehigkeit.Ausdauer, 2); P(Faehigkeit.Nerven, 1); P(Faehigkeit.Orientierung, 1); P(Faehigkeit.Kraft, -1); break;
            case "SURVIVAL_EXPLORER": P(Faehigkeit.Ueberleben, 2); P(Faehigkeit.Orientierung, 2); P(Faehigkeit.Risiko, 1); P(Faehigkeit.Fels, -1); break;
            case "EXPEDITION_LEADER": P(Faehigkeit.Fuehrung, 2); P(Faehigkeit.Risiko, 1); P(Faehigkeit.Nerven, 1); P(Faehigkeit.Orientierung, 1); P(Faehigkeit.Kraft, -1); break;
            default: throw new ArgumentException("unbekanntes Profil " + profil);
        }
        return g;
    }

    /// <summary>
    /// Verteilt die Punkte genau: die Summe aus Gewicht mal Wert minus 0,55 mal Wert mal Wert ist am größten. Gehen mehrere
    /// Verteilungen gleich gut auf, entscheidet das Los (jede mit gleicher Chance).
    /// </summary>
    public static byte[] Verteile(Zufall r, int punkte, IReadOnlyList<int> gewichte, IReadOnlyList<int> hoechstens, IReadOnlyList<int>? mindestens = null)
    {
        int n = gewichte.Count;
        // In ganzen Zahlen rechnen (mal 100), damit "gleich gut" genau ist.
        var best = new long[n + 1][];
        var wege = new double[n + 1][];
        for (int i = 0; i <= n; i++) { best[i] = new long[punkte + 1]; wege[i] = new double[punkte + 1]; Array.Fill(best[i], long.MinValue); }
        best[n][0] = 0; wege[n][0] = 1;
        for (int i = n - 1; i >= 0; i--)
            for (int p = 0; p <= punkte; p++)
                for (int w = mindestens?[i] ?? 1; w <= hoechstens[i] && Startregeln.Kosten(w) <= p; w++)
                {
                    long rest = best[i + 1][p - Startregeln.Kosten(w)];
                    if (rest == long.MinValue) continue;
                    long gut = rest + 100L * gewichte[i] * w - 55L * w * w;
                    if (gut > best[i][p]) { best[i][p] = gut; wege[i][p] = wege[i + 1][p - Startregeln.Kosten(w)]; }
                    else if (gut == best[i][p]) wege[i][p] += wege[i + 1][p - Startregeln.Kosten(w)];
                }
        if (best[0][punkte] == long.MinValue) throw new ArgumentException($"{punkte} Punkte gehen mit diesen Grenzen nicht auf");
        var werte = new byte[n];
        int offen = punkte;
        for (int i = 0; i < n; i++)
        {
            double los = r.Random() * wege[i][offen];
            for (int w = mindestens?[i] ?? 1; w <= hoechstens[i] && Startregeln.Kosten(w) <= offen; w++)
            {
                int danach = offen - Startregeln.Kosten(w);
                if (best[i + 1][danach] == long.MinValue || best[i + 1][danach] + 100L * gewichte[i] * w - 55L * w * w != best[i][offen]) continue;
                werte[i] = (byte)w;
                los -= wege[i + 1][danach];
                if (los < 0) break;
            }
            offen -= Startregeln.Kosten(werte[i]);
        }
        return werte;
    }
}
