using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Alles, was man braucht, um Kletterer zu erzeugen. Einmal aus den geladenen Daten gebaut, danach nur nachgeschlagen.</summary>
public sealed class Anlage
{
    private sealed record Region(string Id, string Name, double Gewicht);

    public Eigenschaften Eigenschaften { get; }
    public Namen Namen { get; }

    public Gesichter Gesichter { get; }
    public Profile Profile { get; }

    /// <summary>Die 35 Länder.</summary>
    public IReadOnlyList<string> Laender { get; }
    public IReadOnlyList<string> Haarfarben { get; }

    private readonly Dictionary<string, List<Region>> _regionen = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _ortsName = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (long Zahl, double Mager)[]> _gesichter = new(StringComparer.Ordinal);
    private readonly Dictionary<(bool Frau, int Jahrzehnt), string[]> _frisuren = new();
    private readonly Dictionary<string, (string[] Farben, double[] Gewichte)> _haarJeListe = new(StringComparer.Ordinal);
    private readonly Dictionary<int, (string[] Was, double[] Gewichte)> _kopf = new();
    private readonly Dictionary<int, double> _bartAnteil = new();
    private readonly (string[] Was, double[] Gewichte) _bartArten, _schnauzArten;
    private readonly double _brilleAnteil;

    /// <summary>Namen der vorgefertigten Figuren, sie sind in jeder Welt schon vergeben.</summary>
    public IReadOnlySet<string> Figurennamen { get; }

    private readonly List<(string Land, (int Jahr, double Anteil)[] Reihe)> _anteile = new();

    /// <summary>Was ab 50 an Knie, Rücken und Fingern bleibt.</summary>
    public Verschleissregeln Verschleiss { get; }
    public Anlage(Datenbestand daten) : this(name => daten[name]) { }

    public Anlage(Func<string, JsonElement> daten)
    {
        Eigenschaften = new Eigenschaften(daten("eigenschaften_verteilung"), daten("kuerzel"));
        var namen = daten("namen");
        var herkunft = daten("herkunft");
        var gesichter = daten("gesichter");
        Namen = new Namen(namen);
        Gesichter = new Gesichter(gesichter, namen, Namen);
        Profile = new Profile(herkunft);
        Verschleiss = new Verschleissregeln(daten("koerper"));
        Laender = Namen.Laender.ToArray();

        foreach (var x in herkunft.GetProperty("anteile_prozent").EnumerateObject())
            _anteile.Add((x.Name, x.Value.EnumerateObject().Where(p => int.TryParse(p.Name, out _))
                .Select(p => (Jahr: int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), Anteil: p.Value.GetDouble()))
                .OrderBy(p => p.Jahr).ToArray()));

        foreach (var x in herkunft.GetProperty("wohnort").GetProperty("liste").EnumerateArray())
        {
            string land = x.GetProperty("herkunft").GetString()!, id = x.GetProperty("gegend").GetString()!, name = x.GetProperty("name").GetString()!;
            if (!_regionen.TryGetValue(land, out var l)) _regionen[land] = l = new();
            l.Add(new Region(id, name, x.GetProperty("wie_oft").GetString() == "häufig" ? 9 : 1));
            _ortsName[id] = name;
        }

        // Orte stehen dort mit ihrem kurzen Namen, "Khumbu" ist die Region "Khumbu / Mahalangur Himal"
        var sherpas = daten("eigenschaften_verteilung").GetProperty("sherpas"); _sherpaAnteil = sherpas.GetProperty("anteil_nepal").GetDouble();
        var orte = sherpas.GetProperty("wohnort_nepal").EnumerateObject().ToArray();
        _sherpaOrte = (orte.Select(o => _regionen["NEPALESE"].FirstOrDefault(x => x.Name.StartsWith(o.Name, StringComparison.Ordinal))?.Id ?? o.Name).ToArray(), orte.Select(o => o.Value.GetDouble()).ToArray());

        foreach (var p in daten("gesichter_auswahl").GetProperty("gesichter").EnumerateObject())
            _gesichter[p.Name] = p.Value.EnumerateArray().Select(g => (g.GetProperty("seed").GetInt64(), g.GetProperty("mager").GetDouble())).ToArray();

        var frisuren = gesichter.GetProperty("frisuren").EnumerateArray()
            .Select(f => (Name: f.GetProperty("name").GetString()!, Frau: f.GetProperty("wer").GetString() == "frau",
                          Jahrzehnte: f.GetProperty("jahrzehnte").EnumerateArray().Select(j => int.Parse(j.GetString()!, System.Globalization.CultureInfo.InvariantCulture)).ToArray()))
            .ToList();
        foreach (bool frau in new[] { false, true })
            for (int j = 1960; j <= 2010; j += 10)
                _frisuren[(frau, j)] = frisuren.Where(f => f.Frau == frau && f.Jahrzehnte.Contains(j)).Select(f => f.Name).ToArray();

        Haarfarben = gesichter.GetProperty("haartoene").EnumerateObject().Select(p => p.Name).ToArray();
        static (string[], double[]) Gewichtet(JsonElement o)
        {
            var l = o.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number).ToList();
            return (l.Select(p => p.Name).ToArray(), l.Select(p => p.Value.GetDouble()).ToArray());
        }
        foreach (var p in namen.GetProperty("haarfarbe").EnumerateObject()) _haarJeListe[p.Name] = Gewichtet(p.Value);
        foreach (var p in gesichter.GetProperty("auf_dem_kopf").EnumerateObject())
            if (int.TryParse(p.Name, out int j)) _kopf[j] = Gewichtet(p.Value);
        foreach (var p in gesichter.GetProperty("bart_anteil").EnumerateObject())
            _bartAnteil[int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture)] = p.Value.GetDouble();
        _bartArten = Gewichtet(gesichter.GetProperty("bart_arten"));
        _schnauzArten = Gewichtet(gesichter.GetProperty("schnauz_arten"));
        _brilleAnteil = gesichter.GetProperty("brille_anteil").GetDouble();

        Figurennamen = new[] { "figuren_alt", "figuren_neu" }
            .SelectMany(d => daten(d).GetProperty("figuren").EnumerateArray().Select(f => f.GetProperty("name").GetString()!))
            .ToHashSet(StringComparer.Ordinal);
    }


    /// <summary>So heißt der Ort. Städte heißen wie ihre Kennung, Bergregionen haben ihren Namen in daten/herkunft.json.</summary>
    public string OrtsName(string ort) => _ortsName.GetValueOrDefault(ort, ort);

    public IReadOnlyList<string> Frisuren(bool frau, int jahr) => _frisuren[(frau, Gesichter.Jahrzehnt(jahr))];

    public IReadOnlyCollection<string> GesichtsTypen => _gesichter.Keys.Select(k => k[..^1]).Distinct().ToList();

    public bool GibtGesicht(string typ, bool frau, int nr) => _gesichter.TryGetValue(typ + (frau ? "1" : "0"), out var l) && nr >= 0 && nr < l.Length;

    public (long Zahl, double Mager) Gesicht(string typ, bool frau, int nr) => _gesichter[typ + (frau ? "1" : "0")][nr];

    // ---- Würfel -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wie viel Prozent der anderen Kletterer in diesem Jahr aus dem Land kommen (P82, daten/herkunft.json), zwischen
    /// zwei Jahren der Tabelle gleichmäßig. Länder ohne Zeile haben 0.
    /// </summary>
    public double LandAnteil(string land, int jahr)
    {
        var reihe = _anteile.FirstOrDefault(a => a.Land == land).Reihe;
        if (reihe is null) return 0;
        if (jahr <= reihe[0].Jahr) return reihe[0].Anteil;
        for (int i = 1; i < reihe.Length; i++)
            if (jahr <= reihe[i].Jahr)
                return reihe[i - 1].Anteil + (reihe[i].Anteil - reihe[i - 1].Anteil) * (jahr - reihe[i - 1].Jahr) / (reihe[i].Jahr - reihe[i - 1].Jahr);
        return reihe[^1].Anteil;
    }

    public string WuerfleLandNachAnteil(Zufall r, int jahr)
    {
        var laender = Laender.Where(l => Startregeln.Aufnahme(l, jahr)).ToList();
        return r.Choices(laender, laender.Select(l => LandAnteil(l, jahr)).ToList())[0];
    }

    /// <summary>Wohnort im Land (P82), wie in verfahren/spiel/namen.py: meist eine Stadt, sonst eine Bergregion, häufige neunmal so oft wie seltene.</summary>
    public string WuerfleOrt(Zufall r, string land)
    {
        var staedte = Namen.Orte(land).Where(o => !o.StartsWith("SUB_", StringComparison.Ordinal)).ToList();
        var regionen = _regionen.GetValueOrDefault(land);
        bool stadt = r.Random() < (land is "NEPALESE" or "PAKISTANI" ? .1 : .6);
        if (staedte.Count > 0 && (stadt || regionen is null)) return r.Choice(staedte);
        return r.Choices(regionen!, regionen!.Select(x => x.Gewicht).ToList())[0].Id;
    }

    /// <summary>
    /// Wo jemand aus diesem Land herkommt und ob er Sherpa ist (P207). In Nepal steht zuerst fest, ob er Sherpa ist, zwei von drei sind es, und danach der Ort.
    /// In Indien wohnen alle Sherpas in Darjeeling. Null heißt, hier entscheiden die Anteile am Ort.
    /// </summary>
    public (string Ort, bool? Sherpa) WuerfleHeimat(Zufall r, string land)
    {
        if (land == "NEPALESE") return r.Random() < _sherpaAnteil ? (WuerfleSherpaOrt(r), true) : (WuerfleOrt(r, land), false);
        string ort = WuerfleOrt(r, land);
        return (ort, land == "INDIAN" && ort != SherpaOrtIndien ? false : null);
    }
    /// <summary>Wo ein Sherpa aus Nepal wohnt, neun von zehn im Khumbu.</summary>
    public string WuerfleSherpaOrt(Zufall r) => r.Choices(_sherpaOrte.Was, _sherpaOrte.Gewichte)[0];

    private const string SherpaOrtIndien = "Darjeeling";
    private readonly double _sherpaAnteil;
    private readonly (string[] Was, double[] Gewichte) _sherpaOrte;

    /// <summary>Talentstufe (Anteile 40, 30, 20, 9, 1) mit den Ausnahmen aus dem Konzept.</summary>
    public Talentstufe WuerfleTalentstufe(Zufall r, string land, bool sherpa, int alter, int jahr)
    {
        double[] g = { 40, 30, 20, 9, 1 };
        // Mit 18 und 19 hat niemand niedriges Talent, bei Sherpas und Chinesen nie, in der Sowjetunion bis 1989 nicht,
        // in Osteuropa ab 24 nicht.
        if (alter < 20 || sherpa || land == "CHINESE" || (alter >= 24 && Startregeln.TalentRegion(land, "") == "Osteuropa")) g[0] = 0;
        var erlaubt = Enum.GetValues<Talentstufe>();
        return r.Choices(erlaubt, erlaubt.Select(t => Startregeln.TalentErlaubt(land, jahr, t, alter) ? g[(int)t] : 0).ToList())[0];
    }

    /// <summary>Startpunkte nach den Anteilen der Tabelle, nur unter den erlaubten.</summary>
    public int WuerflePunkte(Zufall r, string land, bool sherpa, int alter, int jahr)
    {
        var erlaubt = Startregeln.Punkte(land, sherpa, alter, jahr);
        double Anteil(int p) => alter < 20
            ? p switch { 14 => 17, 20 => 33, 30 => 50, _ => 0 }
            // 65 gibt es in diesem Alter nur bei Sherpas. Annahme: so oft wie sonst mit 24 bis 26 (Spalte der Tabelle, 43, 29, 14 und 9 %)
            : sherpa ? p switch { 30 => 43, 40 => 29, 50 => 14, 65 => 9, _ => 0 }
            : p switch { 20 => 25, 30 => 38, 40 => 25, 50 => 12, _ => 0 };
        return r.Choices(erlaubt, erlaubt.Select(Anteil).ToList())[0];
    }

    /// <summary>Das ganze Aussehen auf einmal (P311, "Random look").</summary>
    public AussehenWahl WuerfleAussehen(Zufall r, string liste, bool frau, int jahr)
    {
        int jz = Gesichter.Jahrzehnt(jahr);
        string typ = Namen.Typ(liste);
        // Außerhalb Europas sind die Haare schwarz (daten/namen.json führt nicht für jede Liste Farben).
        var (farben, gewichte) = typ == "europa" && _haarJeListe.TryGetValue(liste, out var haar) ? haar : (new[] { "BLACK" }, new[] { 1.0 });
        string bart = "";
        if (!frau && r.Random() < _bartAnteil[jz] * (typ is "ostasien" or "zentralasien" or "anden" ? .5 : 1))
        {
            bart = r.Choices(_bartArten.Was, _bartArten.Gewichte)[0];
            if (bart == "schnauz") bart = "schnauz_" + r.Choices(_schnauzArten.Was, _schnauzArten.Gewichte)[0];
        }
        var (was, wie) = _kopf[jz];
        string kopf = r.Choices(was, wie)[0];
        bool brille = r.Random() < _brilleAnteil;
        if (brille && kopf == "stirn") kopf = "nichts";
        return new AussehenWahl
        {
            Typ = typ,
            Gesicht = (int)r.RandRange(AussehenWahl.Gesichter),
            Frisur = r.Choice(Frisuren(frau, jahr)),
            Haarfarbe = r.Choices(farben, gewichte)[0],
            Bart = bart,
            Brille = brille,
            Kopf = kopf == "kapuze" ? "kapuze_fell" : kopf,
        };
    }
}
