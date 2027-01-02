using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Welt;

/// <summary>Eine Route, die in dieser Welt seit 1963 zum ersten Mal jemand geklettert ist.</summary>
/// <param name="Felder">Ihre Felder auf der Karte, nur wenn die Karte sie nicht als Route kennt, sonst leer.</param>
public sealed record Neuroute(string Id, string Ziel, string Name, int Jahr, string Wer, int[] Felder);

/// <summary>
/// Was seit dem 1. Januar 1963 in der Karriere geschah und auf der Karte des Spielers gilt (P6, FIX-9): Routen, erste Besteigungen, vergebene Preise und Bestzeiten. Eine einzelne Tour hat keine, dort gilt die echte Geschichte.
/// Sie hängt am Gelände (<see cref="Gelaende.Geschichte"/>), damit jede Stelle, die nach einer Route fragt, dieselbe Antwort bekommt, und steht im Spielstand bei der Welt am Berg.
/// </summary>
public sealed class Weltgeschichte
{
    private readonly SortedDictionary<string, Neuroute> _routen = new(StringComparer.Ordinal); private readonly SortedDictionary<string, int> _gipfel = new(StringComparer.Ordinal), _menschen = new(StringComparer.Ordinal);
    private readonly SortedSet<string> _preise = new(StringComparer.Ordinal); private readonly SortedDictionary<string, double> _zeiten = new(StringComparer.Ordinal);

    public IReadOnlyCollection<Neuroute> Routen => _routen.Values;
    /// <summary>Wie Stellen am Berg hier heißen, nach der Nummer des Orts auf der Karte (Merkliste 54).</summary>
    public IReadOnlyDictionary<int, Ortsname> Stellen { get; set; } = new Dictionary<int, Ortsname>();
    public Neuroute? Route(string id) => _routen.GetValueOrDefault(id);
    /// <summary>Das Jahr der ersten Besteigung seit 1963, null wenn dort seitdem niemand der Erste war.</summary>
    public int? Bestiegen(string ziel) => _gipfel.TryGetValue(ziel, out int j) ? j : null;
    /// <summary>So viele verschiedene Leute standen seit 1963 auf diesem Achttausender.</summary>
    public int Menschen(string ziel) => _menschen.GetValueOrDefault(ziel);
    /// <summary>Preise und erste Male, die in dieser Welt schon jemand hat, mit denselben Namen wie im Rekordbuch.</summary>
    public bool Weg(string preis) => _preise.Contains(preis);
    public IReadOnlyCollection<string> Preise => _preise;
    public double? Bestzeit(string route) => _zeiten.TryGetValue(route, out double h) ? h : null;

    public void Dazu(Neuroute r) => _routen.TryAdd(r.Id, r);
    public void Bestieg(string ziel, int jahr) { if (!_gipfel.TryGetValue(ziel, out int j) || jahr < j) _gipfel[ziel] = jahr; }
    public void Oben(string ziel, int menschen) => _menschen[ziel] = menschen;
    public void Vergeben(string preis) => _preise.Add(preis);
    public void Zeit(string route, double stunden) { if (stunden > 0 && (!_zeiten.TryGetValue(route, out double h) || stunden < h)) _zeiten[route] = stunden; }

    /// <summary>Kannte man sie schon am 1. Januar 1963? Ohne Jahr gilt das nur für den leichtesten Weg.</summary>
    public static bool VonFrueher(Route r) => !r.Versuch && (r.Vor1963 == true || r.Jahr < Startregeln.ErstesJahr || r.Vor1963 is null && r.Jahr is null && r.LeichtesterWeg);

    /// <summary>Die Routen einer Karte, so wie sie in dieser Welt sind: Was in Wirklichkeit erst später dazukam, ist offen, und was hier jemand geklettert ist, trägt sein Jahr und seinen Namen.</summary>
    internal Route[] Anwenden(IReadOnlyList<Route> karte)
    {
        var aus = new List<Route>(karte.Count + _routen.Count); var da = new HashSet<string>(StringComparer.Ordinal);
        foreach (var r in karte)
        {
            da.Add(r.Id); if (VonFrueher(r)) { aus.Add(r); continue; } var b = Route(r.Id) ?? (r.Folgt ?? r.GleichWie) switch { { } q => Route(q), _ => null };
            aus.Add(b is not null ? r.Begangen(b.Jahr, b.Wer, r.Id == b.Id && b.Name.Length > 0 ? b.Name : null) : r.OffenAmAnfang ? r.NochOffen() : r);
        }
        foreach (var b in _routen.Values) if (!da.Contains(b.Id) && b.Felder.Length > 1) aus.Add(NurFelder(aus.Count, b));
        return aus.ToArray();
    }
    /// <summary>Eine Route, die es nur in dieser Welt gibt. Was sie wert ist, sagen ihre Felder, das trägt das Gelände nach.</summary>
    private static Route NurFelder(int nr, Neuroute b) => new()
    {
        Nr = nr, Id = b.Id, Ziel = b.Ziel, Name = b.Name, Jahr = b.Jahr, Vor1963 = false, Erstbegeher = b.Wer, Versuch = false, LeichtesterWeg = false, Grad = null, WertFels = 0, WertEis = 0, Stufe = "", Wand = null, LaengeM = 0, Hoehenmeter = 0,
        OhneLinie = false, GleichWie = null, Folgt = null, RangBis1962 = null, FreiBis1962 = null, Felder = b.Felder, Abschnitte = Array.Empty<Abschnitt>(), Linie = Array.Empty<(double, double, double)>(), NurHier = true,
    };

    public JsonObject Speichern() => new()
    {
        ["routen"] = new JsonArray(_routen.Values.Select(r => (JsonNode?)new JsonArray(r.Id, r.Ziel, r.Name, r.Jahr, r.Wer, new JsonArray(r.Felder.Select(f => (JsonNode?)f).ToArray()))).ToArray()),
        ["gipfel"] = Paare(_gipfel), ["menschen"] = Paare(_menschen), ["preise"] = new JsonArray(_preise.Select(p => (JsonNode?)p).ToArray()), ["zeiten"] = Paare(_zeiten),
        ["stellen"] = new JsonArray(Stellen.OrderBy(s => s.Key).Select(s => (JsonNode?)new JsonArray(s.Key, s.Value.De, s.Value.En, s.Value.Wo, s.Value.WoEn)).ToArray()),
    };
    private static JsonObject Paare<T>(IEnumerable<KeyValuePair<string, T>> x) => new(x.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)JsonValue.Create(p.Value))));

    public static Weltgeschichte Laden(JsonObject o)
    {
        var g = new Weltgeschichte(); foreach (var r in o["routen"]!.AsArray()) g.Dazu(new(r![0]!.GetValue<string>(), r[1]!.GetValue<string>(), r[2]!.GetValue<string>(), r[3]!.GetValue<int>(), r[4]!.GetValue<string>(), r[5]!.AsArray().Select(f => f!.GetValue<int>()).ToArray()));
        foreach (var (z, j) in o["gipfel"]!.AsObject()) g._gipfel[z] = j!.GetValue<int>(); foreach (var (z, n) in o["menschen"]!.AsObject()) g._menschen[z] = n!.GetValue<int>(); foreach (var p in o["preise"]!.AsArray()) g._preise.Add(p!.GetValue<string>()); foreach (var (r, h) in o["zeiten"]!.AsObject()) g._zeiten[r] = h!.GetValue<double>();
        g.Stellen = (o["stellen"]?.AsArray() ?? new JsonArray()).ToDictionary(s => s![0]!.GetValue<int>(), s => new Ortsname(s![1]!.GetValue<string>(), s[2]!.GetValue<string>(), s[3]?.GetValue<string>(), s[4]?.GetValue<string>())); return g;
    }
}
