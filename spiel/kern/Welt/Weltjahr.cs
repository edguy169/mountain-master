using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Kennt man eine Route in diesem Jahr?</summary>
public enum Routenstand
{
    /// <summary>Es gibt sie noch nicht.</summary>
    NochNicht,
    /// <summary>Sie ist gemacht und bekannt.</summary>
    Bekannt,
    /// <summary>Ein Versuch. Man weiß nur grob, wie weit er kam (P168).</summary>
    Versuch,
    /// <summary>Weder das Jahr noch "vor 1963" ist belegt, und es ist nicht der leichteste Weg oder übliche Abstieg. Sie gilt als unbekannt, bis die Recherche es klärt.</summary>
    Ungeklaert,
}

/// <summary>Wie viele gute Hochträger es in einer Region je Saison gibt (P164). Einfache und solide gibt es dort immer genug.</summary>
public sealed record Hochtraegerstand(string Region, int SehrGute, int Spitze);

/// <summary>Eine Leistung bis Ende 1962 an einem Berg dieser Gegend (daten/erfolge_bis_1962.json).</summary>
public sealed record Erfolg(string Ziel, string? Route, int Jahr, string Rekord);

/// <summary>
/// Das Jahr, in dem die Tour spielt (S1.2, P323): welche Ausrüstung es gibt, ob und wo Hochträger, welche Routen man kennt,
/// was die Medizin kann. Einmal gebaut, danach nur nachgeschlagen.
/// </summary>
public sealed class Weltjahr
{
    public const int Erstes = 1963, Letztes = 2020;

    public int Jahr { get; }
    /// <summary>Alle Teile der Ausrüstung mit den Modellen dieses Jahres. Ein Teil ohne Modell gibt es noch nicht.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<Modell>> Modelle { get; }
    /// <summary>Stand je Route, in der Reihenfolge von <see cref="Gelaende.Routen"/>.</summary>
    public IReadOnlyList<Routenstand> Routen { get; }
    /// <summary>Leistungen bis Ende 1962 an den Bergen dieser Gegend. Was danach geschah, sagt das Jahr der Route.</summary>
    public IReadOnlyList<Erfolg> ErfolgeBis1962 { get; }
    /// <summary>Hilft ein Mittel gegen das Hirnödem oder das Lungenödem (P326)?</summary>
    public bool MittelGegenHirnoedem { get; }
    public bool MittelGegenLungenoedem { get; }
    public double FunkspruchKommtDurch { get; }
    public double FunkstationKg { get; }
    public double HandgeraetKg { get; }
    public double HubschrauberBisM { get; }
    public double SauerstoffflascheKg { get; }

    private readonly Gelaende _gelaende;
    private readonly bool[] _steht;
    private readonly JsonElement _jeSaison;
    private readonly JsonElement _werte;
    private readonly Dictionary<string, string> _land = new(StringComparer.Ordinal);

    /// <summary>Was für alle Gegenden und Jahre gleich ist, einmal aus den Dateien gelesen. Ferne Touren bauen ständig neue Welten (WM-E).</summary>
    private sealed class Listen
    {
        public readonly Erfolg[] Erfolge; public readonly Dictionary<string, string> Land = new(StringComparer.Ordinal); public readonly HashSet<string> Schon1963;
        public Listen(Datenbestand daten)
        {
            Erfolge = daten["erfolge_bis_1962"].GetProperty("leistungen").EnumerateArray().Where(e => Text(e, "ziel_id") is not null)
                .Select(e => new Erfolg(Text(e, "ziel_id")!, Text(e, "route_id"), e.GetProperty("jahr").GetInt32(), Text(e, "rekord") ?? "")).ToArray();
            foreach (var m in daten["massivliste"].EnumerateArray())
                if (Text(m, "land") is string land && m.TryGetProperty("ziele", out var zl))
                    foreach (var z in zl.EnumerateArray()) if (Text(z, "id") is string id) Land.TryAdd(id, land.Split(';')[0].Trim());
            Schon1963 = daten["lager_und_huetten"].EnumerateArray().Where(e => Text(e, "prebuilt_1963") == "YES").Select(e => Text(e, "camp_id") ?? "").ToHashSet(StringComparer.Ordinal);
        }
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Datenbestand, Listen> _listen = new();

    public Weltjahr(Datenbestand daten, Ausruestung ausruestung, Gelaende gelaende, int jahr)
    {
        if (jahr is < Erstes or > Letztes) throw new ArgumentOutOfRangeException(nameof(jahr), $"{Erstes} bis {Letztes}");
        Jahr = jahr;
        _gelaende = gelaende;
        Modelle = ausruestung.Teile.ToDictionary(t => t.Id, t => (IReadOnlyList<Modell>)t.Modelle.Where(m => m.GibtEs(jahr)).ToArray(), StringComparer.Ordinal);
        var ziele = gelaende.Ziele.ToHashSet(StringComparer.Ordinal);
        var liste = _listen.GetValue(daten, d => new Listen(d)); ErfolgeBis1962 = liste.Erfolge.Where(e => ziele.Contains(e.Ziel)).ToArray();

        // Bestiegen ist ein Berg, sobald eine seiner Routen gemacht ist oder eine Leistung an ihm im Stand von 1962 steht
        var bestiegen = gelaende.Routen.Where(r => StandVon(r, jahr) == Routenstand.Bekannt).Select(r => r.Ziel).Concat(ErfolgeBis1962.Select(e => e.Ziel)).Concat(ziele.Where(z => gelaende.Geschichte?.Bestiegen(z) < jahr)).ToHashSet(StringComparer.Ordinal);
        Routen = gelaende.Routen.Select(r => StandVon(r, jahr, bestiegen.Contains(r.Ziel))).ToArray();

        var medizin = daten["versorgen_am_berg"].GetProperty("hoehenmedizin");
        MittelGegenHirnoedem = jahr >= medizin.GetProperty("hirnoedem_ab_jahr").GetInt32();
        MittelGegenLungenoedem = jahr >= medizin.GetProperty("lungenoedem_ab_jahr").GetInt32();

        _werte = daten["werte_nach_jahr"];
        FunkspruchKommtDurch = Stufe("funkspruch_kommt_durch");
        FunkstationKg = Stufe("funkstation_kg");
        HandgeraetKg = Stufe("handgeraet_kg");
        HubschrauberBisM = Stufe("hubschrauber_rettet_bis_m");
        var (flJahre, flKg) = Jahreswerte.Tabelle(_werte.GetProperty("sauerstoffflasche_voll_kg"));
        SauerstoffflascheKg = Jahreswerte.InStufen(flJahre, flKg, jahr);

        _jeSaison = daten["hochtraeger"].GetProperty("je_saison");
        foreach (string z in ziele) if (liste.Land.TryGetValue(z, out var land)) _land[z] = land;

        // Unterkünfte ohne Baujahr auf der Karte: Die Liste der Lager weiß, ob es sie 1963 schon gab
        _steht = gelaende.Orte.Select(o => o.StehtIm(jahr)).ToArray();
        UnterkunftOhneBaujahr = gelaende.Orte.Where(o => o.Art == "huette" && o.Baujahr is null && !(o.Unterkunft is string u && liste.Schon1963.Contains(u))).Select(o => o.Nr).ToArray();
    }

    /// <summary>
    /// Eine Route kennt man, wenn sie vor dem Jahr der Tour gemacht wurde. Eine neue spricht sich in einem halben Jahr herum (P168), und die Karte nennt nur das Jahr,
    /// deshalb zählt sie ab dem 1. Januar danach (Annahme). Fehlt das Jahr, entscheidet "vor 1963". Ist beides offen, gilt sie als unbekannt.
    /// Nur den leichtesten Weg und den üblichen Abstieg kennt auch ohne Jahr jeder, sobald der Berg bestiegen ist (P335).
    /// </summary>
    public static Routenstand StandVon(Route r, int jahr, bool bergBestiegen = false)
    {
        bool? schon = r.Jahr is int j ? j < jahr : r.Vor1963 is true ? true : r.Vor1963 is null && r.LeichtesterWeg ? bergBestiegen : null;
        if (r.NieBegangen) return Routenstand.NochNicht; if (schon is null) return Routenstand.Ungeklaert;
        if (schon is false) return Routenstand.NochNicht;
        return r.Versuch ? Routenstand.Versuch : Routenstand.Bekannt;
    }

    public bool Kennt(int route) => Routen[route] == Routenstand.Bekannt;
    /// <summary>Nummern der bekannten Routen an einem Berg.</summary>
    public IEnumerable<int> BekannteRouten(string ziel) => _gelaende.RoutenAmZiel(ziel).Where(Kennt);
    /// <summary>Nummern der Routen, bei denen die Recherche weder das Jahr noch "vor 1963" kennt.</summary>
    public IEnumerable<int> UngeklaerteRouten => Enumerable.Range(0, Routen.Count).Where(i => Routen[i] == Routenstand.Ungeklaert);

    /// <summary>Steht dieser Ort in diesem Jahr (Hütte, Zeltplatz, Bahnhof)? Ohne Baujahr heißt es ja, nach dem Abriss nein.</summary>
    public bool Steht(int ort) => _steht[ort];
    /// <summary>Hütten, bei denen niemand weiß, seit wann es sie gibt.</summary>
    public IReadOnlyList<int> UnterkunftOhneBaujahr { get; }

    /// <summary>Das neueste Modell, das es in diesem Jahr gibt, null wenn es das Teil noch nicht gibt.</summary>
    public Modell? Neuestes(string teil) => Modelle[teil].Count > 0 ? Modelle[teil][^1] : null;

    /// <summary>
    /// Hochträger an diesem Berg, null wo es keine gibt. Es gibt sie nur im Himalaya, im Karakorum, in China und in Südamerika. Entscheidend ist das Land,
    /// von dem aus man den Berg angeht (P165), ohne Angabe das erste Land der Karte.
    /// </summary>
    public Hochtraegerstand? Hochtraeger(string ziel, string? landDerSeite = null)
    {
        string? region = Hochtraegerregion(ziel, landDerSeite ?? _land.GetValueOrDefault(ziel) ?? "");
        if (region is null) return null;
        int Zahl(string stufe)
        {
            var paare = _jeSaison.GetProperty(region).EnumerateObject().Select(p => (Jahr: int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), Wert: p.Value.GetProperty(stufe).GetDouble())).OrderBy(p => p.Jahr).ToArray();
            return (int)Math.Floor(Jahreswerte.Gleitend(paare.Select(p => p.Jahr).ToArray(), paare.Select(p => p.Wert).ToArray(), Jahr) + 1e-9);
        }
        return new Hochtraegerstand(region, Zahl("sehr_gut"), Zahl("spitze"));
    }

    /// <summary>Region der Hochträger nach der Kennung des Bergs, null wo es keine gibt.</summary>
    public static string? Hochtraegerregion(string ziel, string land)
    {
        if (land == "China") return "China";
        if (ziel.StartsWith("OBJ_HIMALAYA_", StringComparison.Ordinal)) return "Himalaya";
        if (ziel.StartsWith("OBJ_KARAKORAM_", StringComparison.Ordinal)) return "Karakorum";
        return ziel.StartsWith("OBJ_ANDES_", StringComparison.Ordinal) || ziel.StartsWith("OBJ_PATAGONIA_", StringComparison.Ordinal) || ziel.StartsWith("OBJ_SOUTH_AMERICA_", StringComparison.Ordinal) ? "Suedamerika" : null;
    }

    /// <summary>Von welchem Anteil der Bergseiten es in diesem Jahr Bilder zu kaufen gibt (P223).</summary>
    public double AnteilBilder(string ziel)
    {
        string reihe = ziel.StartsWith("OBJ_ALPS_", StringComparison.Ordinal) || _land.GetValueOrDefault(ziel) == "USA" ? "bilder_alpen_usa"
            : ziel.StartsWith("OBJ_HIMALAYA_", StringComparison.Ordinal) ? "bilder_himalaya" : "bilder_sonst";
        return Jahreswerte.Gleitend(Jahreswerte.Ganze(_werte.GetProperty("jahre")), Jahreswerte.Zahlen(_werte.GetProperty("gleitend").GetProperty(reihe)), Jahr);
    }

    private double Stufe(string name) => Jahreswerte.InStufen(Jahreswerte.Ganze(_werte.GetProperty("jahre")), Jahreswerte.Zahlen(_werte.GetProperty("in_stufen").GetProperty(name)), Jahr);

    private static string? Text(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
