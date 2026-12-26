using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Karriere.Ruhm;

/// <summary>Eine Liste zum Vollmachen (P127). Bei den Nordwänden zählt nur, wer über eine der Routen kam.</summary>
public sealed record Sammelliste(string Id, IReadOnlyList<(string Ziel, HashSet<string>? Routen)> Ziele, int SchonVor1963, IReadOnlyList<double> Preise, double PreisWinter);

/// <summary>Was jemand bis Ende 1962 gemacht hat, mit den Namen aus dem Spiel.</summary>
public sealed record Alteintrag(string Ziel, string Route, int Jahr, string Rekord, IReadOnlyList<string> Wer);

/// <summary>Eine alte Route, wer sie wann als Erster geklettert hat (P211).</summary>
public sealed record Altroute(string Id, string Name, int Jahr, bool Ungefaehr, IReadOnlyList<string> Wer, bool Schwer);

/// <summary>Alle Zahlen und die ganze Geschichte bis Ende 1962 für das Thema Ruhm, einmal gelesen.</summary>
public sealed partial class Ruhmregeln
{
    private static readonly ConditionalWeakTable<Datenbestand, Ruhmregeln> Schon = new();
    public static Ruhmregeln Von(Karriereregeln k, Wertregeln w) { lock (Schon) return Schon.GetValue(k.Daten, _ => new Ruhmregeln(k, w)); }

    public JsonElement D { get; }
    public Wertregeln Wert { get; }
    public double GrundlageAb { get; } public double Grundlage { get; } public double Mit { get; } public double Ohne { get; } public double WegUnter { get; } public double Weitere { get; }
    public IReadOnlyList<int> Bekanntheiten { get; }
    public IReadOnlyList<Sammelliste> Listen { get; }
    /// <summary>In welchen Listen dieser Berg steht.</summary>
    public ILookup<string, Sammelliste> ListenMit { get; }
    public double SammelJeBerg { get; } public double SammelHoechstens { get; } public double[] SammelFaktor { get; } public double[] SammelStil { get; } public double HalbeZeit { get; } public double Schneller { get; } public double SchnellerAb { get; }

    /// <summary>Die 194 bekannten Leute mit allem, was sie gemacht haben (P212).</summary>
    public IReadOnlyDictionary<string, JsonElement> Start { get; }
    public ILookup<string, Alteintrag> ErfolgeAm { get; }
    private readonly Dictionary<(string, int), List<Alteintrag>> _erfolge = new();
    private readonly Dictionary<string, List<Altroute>> _altrouten = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (bool Frei, int? Jahr)> _erst = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _tote = new(StringComparer.Ordinal);
    private readonly (double Berg, double Wie)[] _uebliche;

    private static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
    private static double[] L(JsonElement e, string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray();

    private Ruhmregeln(Karriereregeln k, Wertregeln w)
    {
        Wert = w; var d = D = k.Daten["ruhm"];
        var r = d.GetProperty("rueckgang"); (GrundlageAb, Grundlage, Mit, Ohne, WegUnter, Weitere) = (Z(r, "grundlage_ab"), Z(r, "grundlage"), Z(r, "mit_grundlage"), Z(r, "ohne_grundlage"), Z(r, "weg_unter"), Z(r, "weitere_mal"));
        var s = d.GetProperty("ruhm_stufen"); Bekanntheiten = new[] { "ort", "land", "welt", "legende" }.Select(n => s.GetProperty(n).GetInt32()).ToArray();
        var g = d.GetProperty("sammelziele"); (SammelJeBerg, SammelHoechstens, HalbeZeit, Schneller, SchnellerAb) = (Z(g, "je_berg"), Z(g, "hoechstens"), Z(g, "halbe_zeit"), Z(g, "schneller"), Z(g, "schneller_ab")); SammelFaktor = L(g, "liste"); SammelStil = L(g, "stil");
        Listen = g.GetProperty("listen").EnumerateArray().Select(l => new Sammelliste(l.GetProperty("id").GetString()!,
            l.GetProperty("ziele").EnumerateArray().Select(z => (z.GetProperty("ziel").GetString()!, z.TryGetProperty("routen", out var ro) ? ro.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal) : null)).ToArray(),
            l.TryGetProperty("schon", out var sch) ? sch.GetInt32() : 0, l.TryGetProperty("preis", out _) ? L(l, "preis") : Array.Empty<double>(), l.TryGetProperty("preis_winter", out _) ? Z(l, "preis_winter") : 0)).ToArray();
        ListenMit = Listen.SelectMany(l => l.Ziele.Select(z => (z.Ziel, l))).ToLookup(x => x.Ziel, x => x.l, StringComparer.Ordinal);
        _uebliche = d.GetProperty("uebliche_tour").GetProperty("berge").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();

        Start = k.Daten["startansehen_1963"].GetProperty("leute").EnumerateArray().ToDictionary(x => x.GetProperty("name").GetString()!, StringComparer.Ordinal);
        var erfolge = new List<Alteintrag>();
        foreach (var e in k.Daten["erfolge_bis_1962"].GetProperty("leistungen").EnumerateArray().Concat(k.Daten["erfolge_bis_1962"].GetProperty("andere_rekorde").ValueKind == JsonValueKind.Array ? k.Daten["erfolge_bis_1962"].GetProperty("andere_rekorde").EnumerateArray() : Enumerable.Empty<JsonElement>()))
        {
            if (!e.TryGetProperty("ziel_id", out var zi) || zi.ValueKind != JsonValueKind.String || !e.TryGetProperty("jahr", out var ja) || ja.ValueKind != JsonValueKind.Number) continue;
            var wer = e.TryGetProperty("wer", out var we) && we.ValueKind == JsonValueKind.Object ? we.EnumerateObject().Select(p => p.Name).ToArray() : Array.Empty<string>();
            var a = new Alteintrag(zi.GetString()!, e.TryGetProperty("route_id", out var ri) && ri.ValueKind == JsonValueKind.String ? ri.GetString()! : "", ja.GetInt32(), e.TryGetProperty("rekord", out var re) ? re.GetString() ?? "" : "", wer);
            erfolge.Add(a); foreach (string n in wer) { if (!_erfolge.TryGetValue((n, a.Jahr), out var l)) _erfolge[(n, a.Jahr)] = l = new(); l.Add(a); }
        }
        ErfolgeAm = erfolge.ToLookup(e => e.Ziel, StringComparer.Ordinal);
        foreach (var e in k.Daten["erstbesteigungen"].GetProperty("ziele").EnumerateArray()) _erst[e.GetProperty("ziel").GetString()!] = (e.GetProperty("frei_ende_1962").GetBoolean(), e.GetProperty("jahr") is { ValueKind: JsonValueKind.Number } j ? j.GetInt32() : null);
        foreach (var e in k.Daten["tote_bis_1962"].GetProperty("liste").EnumerateArray()) { string z = e.GetProperty("ziel").GetString()!; int n = e.GetProperty("tote_bis_1962").GetInt32(); _tote[z] = Math.Max(_tote.GetValueOrDefault(z), n); }
        double schwer = Z(d.GetProperty("geschichte"), "schwer_ab");
        foreach (var ziel in k.Daten["routen"].EnumerateObject())
        {
            var l = new List<Altroute>();
            foreach (var x in ziel.Value.EnumerateArray())
            {
                if (x.GetProperty("entry_type").GetString() != "ROUTE" || x.GetProperty("route_status_1963").GetString() != "EXISTING_BY_1963") continue;
                int jahr = 0; bool um = false; var wer = new List<string>();
                if (x.TryGetProperty("erste", out var er) && er.TryGetProperty("jahr", out var ej)) { jahr = ej.GetInt32(); um = er.GetProperty("jahr_art").GetString() != "genau"; foreach (var p in er.GetProperty("wer").EnumerateArray()) wer.Add(p.GetProperty("name").GetString()!); }
                double stelle = x.TryGetProperty("abschnitte", out var ab) ? ab.EnumerateArray().Select(a => Math.Max(a.GetProperty("fels").GetDouble(), a.GetProperty("eis").GetDouble())).DefaultIfEmpty(0).Max() : 0;
                l.Add(new Altroute(x.GetProperty("id").GetString()!, x.TryGetProperty("name_spiel", out var ns) ? ns.GetString()! : x.GetProperty("name").GetString()!, jahr, um, wer, stelle >= schwer));
            }
            if (l.Count > 0) _altrouten[ziel.Name] = l;
        }
        LiesGeschichte(k);
    }
    partial void LiesGeschichte(Karriereregeln k);

    /// <summary>War der Gipfel am 1. Januar 1963 noch unbestiegen?</summary>
    public bool Unbestiegen(string ziel) => _erst.TryGetValue(ziel, out var e) && e.Frei;
    public int? Erstbestiegen(string ziel) => _erst.TryGetValue(ziel, out var e) ? e.Jahr : null;
    public IReadOnlyList<Altroute> Altrouten(string ziel) => _altrouten.TryGetValue(ziel, out var l) ? l : Array.Empty<Altroute>();
    /// <summary>Zu welchem Berg eine alte Route gehört.</summary>
    public string? ZielVon(string route) { _zielVon ??= _altrouten.SelectMany(z => z.Value.Select(r => (r.Id, z.Key))).GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First().Key, StringComparer.Ordinal); return _zielVon.GetValueOrDefault(route); }
    private Dictionary<string, string>? _zielVon;
    public int ToteBis1962(string ziel) => _tote.GetValueOrDefault(ziel);
    /// <summary>Was dieser Mensch in diesem Jahr laut Geschichte gemacht hat.</summary>
    public IReadOnlyList<Alteintrag> Erfolge(string wer, int jahr) => _erfolge.TryGetValue((wer, jahr), out var l) ? l : Array.Empty<Alteintrag>();

    /// <summary>Alles, was er bis Ende 1962 laut Geschichte gemacht hat.</summary>
    public IEnumerable<Alteintrag> ErfolgeVon(string wer) => _erfolge.Where(e => e.Key.Item1 == wer).SelectMany(e => e.Value);

    /// <summary>Summe aller Touren, die beste voll, jede weitere 5 % weniger als die davor (P86).</summary>
    public double Werk(IEnumerable<double> werte) { double s = 0, mal = 1; foreach (double v in werte.OrderByDescending(x => x)) { if (v <= 0) break; s += v * mal; mal *= Weitere; } return s; }

    /// <summary>Der 1. Januar (P86, P88). Dieselbe Regel für Ansehen und Ruhm.</summary>
    public double NachEinemJahr(double wert, double werk)
    {
        if (werk >= GrundlageAb) return wert > werk * Grundlage ? werk * Grundlage + (wert - werk * Grundlage) * (1 - Mit) : wert;
        return wert * (1 - Ohne) is var x && x < WegUnter ? 0 : x;
    }
    /// <summary>Eine neue Tour: Ihr voller Wert kommt dazu, höchstens bis zum Lebenswerk, und tiefer als die Grundlage geht es nie.</summary>
    public double MitNeuem(double wert, double dazu, double werk) { double x = Math.Min(werk, wert + dazu); return werk >= GrundlageAb ? Math.Max(x, werk * Grundlage) : x; }

    /// <summary>Was eine gewöhnliche Tour aus der Zeit vor dem Spiel wert war (P212).</summary>
    public double Ueblich(int stufe, double wurf) { double berg = _uebliche[^1].Berg; foreach (var (b, wie) in _uebliche) { if ((wurf -= wie) < 0) { berg = b; break; } } return berg * Wert.StufeMal(stufe); }

    public Szenestufe InDerSzene(double ansehen) => (Szenestufe)D.GetProperty("szene_stufen").GetProperty("ab").EnumerateArray().Count(x => ansehen >= x.GetInt32());
    public Bekanntheit Bekannt(double ruhm) => (Bekanntheit)Bekanntheiten.Count(x => ruhm >= x);
}
