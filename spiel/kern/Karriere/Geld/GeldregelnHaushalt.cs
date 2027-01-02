using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Geld;

public sealed partial class Geldregeln
{
    private readonly double[] _miete = new double[4], _halten = new double[4], _erholung = new double[4];
    private readonly (double M, double Erholung, int Arbeitstag, int Frei)[] _food = new (double, double, int, int)[3];
    internal static readonly string[] Wohnungsnamen = { "Camping", "Kleine Wohnung", "Große Wohnung", "Haus" };
    internal static readonly string[] Umzugsnamen = { "camping", "klein", "gross", "haus" };
    private static readonly string[] Fahrzeugnamen = { "", "motorrad", "kleines_auto", "grosses_auto" };
    private HashSet<string> _campingNur = null!, _lebtLieber = null!, _wohnPlus = null!, _wohnMinus = null!;
    private double _kindAnteil;

    partial void LiesHaushalt()
    {
        var l = _r.Daten["lebensstandard"];
        for (int i = 0; i < 4; i++)
        {
            var w = l.GetProperty("wohnen").GetProperty(Wohnungsnamen[i]);
            _miete[i] = w.GetProperty("miete").GetDouble();
            _halten[i] = w.TryGetProperty("instandhaltung", out var h) ? h.GetDouble() : 0;
            _erholung[i] = D.GetProperty("wohnen").GetProperty("erholung").GetProperty(Wohnungsnamen[i]).GetDouble();
        }
        foreach (var a in Enum.GetValues<Lebensart>())
        {
            var f = l.GetProperty("food_und_lifestyle").GetProperty(a.ToString().ToLowerInvariant());
            _food[(int)a] = (f.GetProperty("m").GetDouble(), f.GetProperty("erholung").GetDouble(), f.GetProperty("verfassung_arbeitstag").GetInt32(), f.GetProperty("verfassung_frei").GetInt32());
        }
        _kindAnteil = l.GetProperty("kind_anteil").GetDouble();
        _campingNur = Menge(D.GetProperty("wohnen").GetProperty("camping_nur"));
        _lebtLieber = Menge(l.GetProperty("lebt_lieber")); _wohnPlus = Menge(l.GetProperty("plus")); _wohnMinus = Menge(l.GetProperty("minus"));
    }

    // Miete, Kauf und Essen vor dem Land (P137). Das Land kommt erst dort dazu, wo jemand wohnt
    public double Miete(Wohnung w) => _miete[(int)w];
    public double Instandhaltung(Wohnung w) => _halten[(int)w];
    public double Kaufpreis(Wohnung w) => w == Wohnung.Camping ? 0 : _miete[(int)w] * 12 * D.GetProperty("wohnen").GetProperty("kaufpreis_jahresmieten").GetDouble();
    public double VerkaufAnteil => D.GetProperty("wohnen").GetProperty("verkauf_anteil").GetDouble();
    /// <summary>Food and Lifestyle für alle, die zuhause wohnen, ein Kind zählt halb (P202).</summary>
    public double Leben(Lebensart a, int erwachsene, int kinder) => _food[(int)a].M * (erwachsene + kinder * _kindAnteil);
    /// <summary>Wie viel besser oder schlechter man sich zuhause erholt, 0,05 sind 5 % besser.</summary>
    public double Erholung(Wohnung w, Lebensart a) => _erholung[(int)w] + _food[(int)a].Erholung;
    public double ErholungWohnen(Wohnung w) => _erholung[(int)w];
    public double ErholungEssen(Lebensart a) => _food[(int)a].Erholung;
    /// <summary>Was ein Tag zuhause der Verfassung bringt (P137).</summary>
    public int Verfassung(Lebensart a, bool arbeitstag) => arbeitstag ? _food[(int)a].Arbeitstag : _food[(int)a].Frei;
    public bool CampingGeht(string beruf) => _campingNur.Contains(beruf);
    /// <summary>So viel Platz braucht man mit Kindern mindestens: mit einem oder zwei die große Wohnung, ab drei ein Haus.</summary>
    public Wohnung Mindestens(int kinder) => kinder >= D.GetProperty("wohnen").GetProperty("haus_ab_kindern").GetInt32() ? Wohnung.Haus : kinder >= D.GetProperty("wohnen").GetProperty("gross_ab_kindern").GetInt32() ? Wohnung.Gross : Wohnung.Camping;

    private JsonElement F(Fahrzeug f) => D.GetProperty("fahrzeuge").GetProperty(Fahrzeugnamen[(int)f]);
    public int Fahrzeugpreis(Fahrzeug f) => f == Fahrzeug.Keins ? 0 : F(f).GetProperty("preis").GetInt32();
    public int FahrzeugImMonat(Fahrzeug f) => f == Fahrzeug.Keins ? 0 : F(f).GetProperty("im_monat").GetInt32();
    public int Plaetze(Fahrzeug f) => f == Fahrzeug.Keins ? 0 : F(f).GetProperty("plaetze").GetInt32();
    public double FahrzeugVerkauf => D.GetProperty("fahrzeuge").GetProperty("verkauf_anteil").GetDouble();

    // ---- Kredit (P138) --------------------------------------------------------------------------------------------------------------

    private JsonElement Kr => D.GetProperty("kredit");
    public double Zins(int jahre) => Kr.GetProperty("laufzeiten").EnumerateArray().First(l => l.GetProperty("jahre").GetInt32() == jahre).GetProperty("zins").GetDouble();
    public IEnumerable<int> Laufzeiten => Kr.GetProperty("laufzeiten").EnumerateArray().Select(l => l.GetProperty("jahre").GetInt32());
    /// <summary>So viel Kredit trägt eine Rate von 1 M im Monat.</summary>
    public double JeRate(int jahre) { double i = Zins(jahre) / 12; return (1 - Math.Pow(1 + i, -12 * jahre)) / i; }
    public int Rate(int betrag, int jahre) => (int)Math.Ceiling(betrag / JeRate(jahre));
    /// <summary>
    /// Was im Monat Nummer <paramref name="monat"/> (ab 1) fällig ist. Die Rate ist auf ganze M aufgerundet, darum ist die letzte kürzer und danach kommt nichts mehr.
    /// Sonst kostet ein winziger Kredit ein Mehrfaches (WM-FUNDE O F15).
    /// </summary>
    public int Faellig(int betrag, int jahre, int monat)
    {
        double i = Zins(jahre) / 12, q = Math.Pow(1 + i, monat - 1); int rate = Rate(betrag, jahre);
        double offen = betrag * q - rate * (i > 0 ? (q - 1) / i : monat - 1);
        return monat > 12 * jahre || offen <= 0.005 ? 0 : Math.Min(rate, (int)Math.Ceiling(offen * (1 + i) - 0.005));
    }
    /// <summary>Nach so vielen Monaten ist der Kredit weg.</summary>
    public int Laufmonate(int betrag, int jahre) { int m = 12 * jahre; while (m > 1 && Faellig(betrag, jahre, m) == 0) m--; return m; }
    public double Restschuld(int betrag, int jahre, int monate)
    {
        if (monate >= 12 * jahre) return 0;
        double i = Zins(jahre) / 12, q = Math.Pow(1 + i, monate);
        return Math.Max(0, betrag * q - betrag / JeRate(jahre) * (q - 1) / i);
    }
    public double RatenAnteil => Kr.GetProperty("rate_anteil_vom_lohn").GetDouble();
    /// <summary>Was die Bank einem bekannten Namen im Monat zutraut.</summary>
    public int PromiAnteil(double ruhm) { int m = 0; foreach (var p in Kr.GetProperty("promi").EnumerateArray()) if (ruhm >= p[0].GetDouble()) m = p[1].GetInt32(); return m; }
    /// <summary>Welchen Teil vom Kreditrahmen er sich für ein großes Projekt oder seinen Lebenstraum traut (P220). Für Training und normale Touren nimmt niemand einen Kredit.</summary>
    public double TrautSich(Kletterer k, bool traum)
    {
        var t = Kr.GetProperty("traut_sich").GetProperty(traum ? "traum" : "gross");
        return t.GetProperty(Hat(k, "vorsichtig") ? "vorsichtig" : Hat(k, "waghalsig") ? "waghalsig" : "normal").GetDouble();
    }

    // ---- Welchen Lebensstandard ein Partner erwartet (P264), wie in lebensstandard_probe --------------------------------------------

    /// <summary>Lebt er lieber, statt schön zu wohnen? Alle anderen sind häuslich.</summary>
    public bool LebtLieber(IReadOnlyCollection<string> zuege) => zuege.Any(_lebtLieber.Contains);
    public int Wohnpunkte(IReadOnlyCollection<string> zuege, bool sympathieAb80, bool imEigenen) =>
        zuege.Count(_wohnPlus.Contains) - zuege.Count(_wohnMinus.Contains) + (sympathieAb80 ? 1 : 0) + (imEigenen && !LebtLieber(zuege) ? 1 : 0);
    public int ZeltAb => _r.Daten["lebensstandard"].GetProperty("zelt_ab_punkten").GetInt32();
    /// <summary>Welcher Teil vom Einkommen ins Leben fließen soll.</summary>
    public double SollAnteil(int punkte) => _r.Daten["lebensstandard"].GetProperty("anteil_ins_leben_nach_punkten").GetProperty(Math.Clamp(punkte, -2, 2).ToString(I)).GetDouble();
    /// <summary>Welcher Teil wirklich ins Leben fließt, so wie es dieser Partner sieht.</summary>
    public double IstAnteil(double lohn, Wohnung w, Lebensart a, bool lebtLieber, int kinder = 0, double auto = 0, bool imEigenen = false, double rate = 0, double sparen = 0)
    {
        if (a == Lebensart.Gut && w == Wohnung.Klein && !lebtLieber) a = Lebensart.Normal;
        double wohnen = imEigenen ? Math.Max(Miete(w), rate + Instandhaltung(w)) : Miete(w);
        return lohn <= 0 ? 1 : (wohnen + Leben(a, 2, kinder) + auto + sparen) / lohn;
    }
    /// <summary>Für jede vollen 15 Prozentpunkte, die fehlen, eine Stufe. Jede kostet im halben Jahr 5 Sympathie.</summary>
    public int FehlendeStufen(int punkte, double istAnteil, Wohnung w, Lebensart a) =>
        w == Wohnung.Haus && a == Lebensart.Gut ? 0 : (int)(Math.Max(0, SollAnteil(punkte) - istAnteil) / _r.Daten["lebensstandard"].GetProperty("je_prozentpunkte").GetDouble() + 1e-9);

    // ---- Umziehen (P205) ------------------------------------------------------------------------------------------------------------

    /// <summary>Was der Umzug der Sachen kostet. Über See immer der Höchstbetrag.</summary>
    public int Umzug(Wohnung alt, double strassenKm, bool ueberSee, double lebenskostenAlt)
    {
        var u = _r.Daten["umziehen"].GetProperty("wohnung").GetProperty(Umzugsnamen[(int)alt]);
        double hoechstens = u.GetProperty("hoechstens").GetDouble();
        return (int)Math.Round(ueberSee ? hoechstens : Math.Min(hoechstens, (u.GetProperty("fest").GetDouble() + u.GetProperty("je_100_km").GetDouble() * strassenKm / 100) * lebenskostenAlt));
    }
    public int UmzugImOrt(Wohnung alt, double lebenskosten) => (int)Math.Round(_r.Daten["umziehen"].GetProperty("wohnung").GetProperty(Umzugsnamen[(int)alt]).GetProperty("fest").GetDouble() * lebenskosten);

    /// <summary>Flugpreis gegenüber 1963 (P80).</summary>
    public double Flugpreis(int jahr) => Gleitend(_jahre, Reihe(D.GetProperty("fahrt").GetProperty("flugpreis")), jahr);

    private Dictionary<int, double>? _ortsfaktor;
    /// <summary>Was die Abgelegenheit eines Gebiets an der Versicherung ausmacht (P151).</summary>
    public double Ortsfaktor(int gebiet)
    {
        if (_ortsfaktor is null)
        {
            _ortsfaktor = new();
            var a = _r.Daten["abgelegenheit"].GetProperty("gegenden");
            var f = _r.Daten["rettung_regionen"].GetProperty("versicherung").GetProperty("ort_nach_abgelegenheit_nur_preis");
            // Die Gegend steckt im Namen des Ziels, etwa KHUMBU_MAHALANGUR_HIMAL. Für jedes Gebiet zählt sein wichtigster Berg
            var gegenden = a.EnumerateObject().Select(p => (Name: "_" + p.Name[(p.Name.LastIndexOf("__", StringComparison.Ordinal) + 2)..] + "_", Wert: p.Value.GetInt32())).OrderByDescending(x => x.Name.Length).ThenBy(x => x.Name, StringComparer.Ordinal).ToArray();
            foreach (var b in _r.Berge.Alle)
            {
                if (_ortsfaktor.ContainsKey(b.Gebiet)) continue;
                foreach (var (name, x) in gegenden)
                    if ((b.Id + "_").Contains(name, StringComparison.Ordinal)) { _ortsfaktor[b.Gebiet] = f.GetProperty(x <= 3 ? "1_bis_3" : x <= 6 ? "4_bis_6" : x <= 8 ? "7_bis_8" : "9_bis_10").GetDouble(); break; }
            }
        }
        return _ortsfaktor.GetValueOrDefault(gebiet, 2);       // ANNAHME: Wo die Abgelegenheit fehlt, zählt der mittlere Preis
    }

    /// <summary>In der Sowjetunion bis 1989 und in China gehört man zum Staatskader (P83).</summary>
    public bool Kader(string land, int jahr)
    {
        foreach (var g in D.GetProperty("geber").EnumerateArray())
            if (g.GetProperty("art").GetString() == "staat" && (g.GetProperty("bis").ValueKind == JsonValueKind.Null || jahr <= g.GetProperty("bis").GetInt32()) && g.GetProperty("laender").EnumerateArray().Any(l => l.GetString() == land)) return true;
        return false;
    }
}
