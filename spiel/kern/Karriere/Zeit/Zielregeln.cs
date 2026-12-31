using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

/// <summary>Ein Stück der Welt aus daten/karten.json mit seinen Nachbarn (P312).</summary>
/// <param name="Nachbarn">Je Nachbarstück die Höhe des Übergangs in Metern.</param>
public sealed record Kartenstueck(string Nr, int Gebiet, string Name, IReadOnlyList<string> Ziele, IReadOnlyList<(string Stueck, double UebergangM)> Nachbarn);

/// <summary>Ein Zwischenfall in einer unsicheren Gegend und wie wahrscheinlich er ist (P76, P131).</summary>
public sealed record Gefahrenregeln(IReadOnlyDictionary<Unsicherheit, double> JeWoche, IReadOnlyDictionary<Unsicherheit, (Zwischenfallart Art, double Anteil)[]> Davon, double UeberfallTot, double Frei, double EntfuehrtTot, int Schutzgeld);

/// <summary>
/// Was über jedes Ziel für das Thema Zeit feststeht: Wetterzone, gute Monate, Anmarsch, Kartenstück und wie sicher es dort ist. Einmal gelesen und für alle Welten gleich, nichts davon ändert sich im Spiel.
/// </summary>
public sealed class Zielregeln
{
    private static readonly ConditionalWeakTable<Datenbestand, Zielregeln> Da = new();
    /// <summary>Für diese Daten nur einmal gebaut.</summary>
    public static Zielregeln Von(Karriereregeln r) => Da.GetValue(r.Daten, _ => new Zielregeln(r));

    public Reiseregeln Reisen { get; }
    public Gefahrenregeln Gefahren { get; }
    private readonly Bergverzeichnis _berge; private readonly Wetter _wetter; private readonly Vorhersage _vorhersage;
    private readonly Dictionary<string, int[]> _prozent = new(StringComparer.Ordinal), _vonHand = new(StringComparer.Ordinal); private readonly int _gutAb;
    private readonly Dictionary<int, List<Berginfo>> _jeGebirge; private readonly Dictionary<int, List<JsonElement>> _lager = new();
    private readonly Dictionary<string, Kartenstueck> _stueck = new(StringComparer.Ordinal), _stueckAn = new(StringComparer.Ordinal);
    private readonly (Unsicherheit Stufe, HashSet<int>? Gebirge, HashSet<int>? NichtGebirge, string? Land, string[] Nicht, int Von, int Bis)[] _unsicher;
    private readonly double _hitze, _heissDazu, _umkreis; private readonly JsonElement _tage;
    // Was einmal ausgerechnet ist, bleibt. Mehrere Welten dürfen zugleich fragen
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _zone = new(StringComparer.Ordinal);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, (int[] Werte, int[] Gut)> _monate = new(StringComparer.Ordinal);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, JsonElement?> _basis = new(StringComparer.Ordinal);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(string Zone, int Tage, string Gut), int> _reserve = new();

    private Zielregeln(Karriereregeln r)
    {
        var d = r.Daten; _berge = r.Berge; Reisen = new Reiseregeln(d); _wetter = Wetter.Aus(d, 1); _vorhersage = new Vorhersage(_wetter, d["werte_nach_jahr"]);
        _jeGebirge = _berge.Alle.GroupBy(b => b.Gebiet).ToDictionary(g => g.Key, g => g.ToList());
        var z = d["reisezeit"]; _gutAb = z.GetProperty("gut_ab").GetInt32();
        foreach (var k in z.GetProperty("von_hand").GetProperty("zonen").EnumerateObject()) _vonHand[k.Name] = Jahreswerte.Ganze(k.Value);
        foreach (var k in z.GetProperty("klima").EnumerateObject()) { var p = Jahreswerte.Ganze(k.Value.GetProperty("prozent_je_monat")); foreach (var x in k.Value.GetProperty("zonen").EnumerateArray()) _prozent[x.GetString()!] = p; }
        foreach (var b in d["anmarsch"].GetProperty("basislager").EnumerateArray()) { int nr = b.GetProperty("massiv").GetInt32(); if (!_lager.TryGetValue(nr, out var l)) _lager[nr] = l = new(); l.Add(b); }
        foreach (var g in d["karten"].GetProperty("gebiete").EnumerateArray()) foreach (var s in g.GetProperty("stuecke").EnumerateArray())
        {
            var k = new Kartenstueck(s.GetProperty("nr").GetString()!, g.GetProperty("nr").GetInt32(), s.GetProperty("name").GetString()!, s.GetProperty("ziele").EnumerateArray().Select(x => x.GetString()!).ToArray(),
                s.GetProperty("nachbarn").EnumerateArray().Select(n => (n.GetProperty("stueck").GetString()!, n.GetProperty("uebergang_m").ValueKind == JsonValueKind.Number ? n.GetProperty("uebergang_m").GetDouble() : 0)).ToArray());
            _stueck[k.Nr] = k; foreach (string q in k.Ziele) _stueckAn[q] = k;
        }
        var e = d["reisen"]; _hitze = e.GetProperty("hitze").GetProperty("ab_grad").GetDouble(); _heissDazu = e.GetProperty("hitze").GetProperty("guter_tag_dazu").GetDouble(); _umkreis = e.GetProperty("anmarsch").GetProperty("umkreis_km").GetDouble(); _tage = e.GetProperty("bergtage");
        var u = e.GetProperty("unsicher"); static HashSet<int>? Nummern(JsonElement x, string n) => x.TryGetProperty(n, out var l) ? l.EnumerateArray().Select(i => i.GetInt32()).ToHashSet() : null;
        _unsicher = u.GetProperty("gegenden").EnumerateArray().Select(x => (Enum.Parse<Unsicherheit>(x.GetProperty("stufe").GetString()!), Nummern(x, "gebirge"), Nummern(x, "nicht_gebirge"), x.TryGetProperty("land", out var l) ? l.GetString() : null,
            x.TryGetProperty("nicht", out var n) ? n.EnumerateArray().Select(i => i.GetString()!).ToArray() : Array.Empty<string>(), Reiseregeln.Monat(x.GetProperty("von").GetString()!), x.TryGetProperty("bis", out var b) ? Reiseregeln.Monat(b.GetString()!) : int.MaxValue)).ToArray();
        var ent = u.GetProperty("entfuehrt_je_woche");
        Gefahren = new(u.GetProperty("je_woche").EnumerateObject().ToDictionary(p => Enum.Parse<Unsicherheit>(p.Name), p => p.Value.GetDouble()), u.GetProperty("davon").EnumerateObject().ToDictionary(p => Enum.Parse<Unsicherheit>(p.Name), p => p.Value.EnumerateObject().Select(a => (Enum.Parse<Zwischenfallart>(a.Name), a.Value.GetDouble())).ToArray()),
            u.GetProperty("ueberfall_tot").GetDouble(), ent.GetProperty("frei").GetDouble(), ent.GetProperty("tot").GetDouble(), u.GetProperty("schutzgeld").GetInt32());
    }

    // ---- Wetter und gute Monate (P244) ------------------------------------------------------------------------------------------

    /// <summary>Die Wetterzone eines Ziels. Kleine Gipfel ohne eigene nehmen die des nächsten Bergs im selben Gebirge, der eine hat. ANNAHME</summary>
    public string Zone(string ziel) => _zone.GetOrAdd(ziel, id =>
    {
        if (_wetter.ZoneAmBerg(id) is { } z) return z; var b = _berge[id];
        return _jeGebirge[b.Gebiet].Where(x => _wetter.ZoneAmBerg(x.Id) is not null).OrderBy(x => Weit(b, x)).ThenBy(x => x.Id, StringComparer.Ordinal).Select(x => _wetter.ZoneAmBerg(x.Id)).FirstOrDefault()
            ?? _berge.Alle.Where(x => _wetter.ZoneAmBerg(x.Id) is not null).OrderBy(x => Weit(b, x)).ThenBy(x => x.Id, StringComparer.Ordinal).Select(x => _wetter.ZoneAmBerg(x.Id)!).First();
    });
    public string Lage(string ziel) => _wetter.Zone(Zone(ziel)).Lage;
    private static double Weit(Berginfo a, Berginfo b) => Reiseregeln.Luftlinie(a.Breite, a.Laenge, b.Breite, b.Laenge);

    /// <summary>
    /// Wie gut jeder Monat ist und welche gut sind. Zu heiße fallen weg, und der beste der übrigen hat 100. Klettergärten stehen ohne Höhe in der Liste, dort gilt die der Wettermessung. Hat eine Zone in daten/reisezeit.json noch kein Klima, wird es mit derselben Formel aus dem Wetter gerechnet: wie lange gutes Wetter hält, mal wie warm es ist. ANNAHME
    /// </summary>
    public (int[] Werte, int[] Gut) Monate(string ziel) => _monate.GetOrAdd(ziel, id =>
    {
        string zone = Zone(id); double hoehe = _berge[id].Hoehe is > 0 and var h ? h : _wetter.Zone(zone).Boden?.Hoehen[0] ?? 500; var p = (_prozent.TryGetValue(zone, out var fertig) ? fertig.Select(x => (double)x) : AusWetter(zone)).ToArray();
        for (int m = 1; m <= 12; m++) if (_wetter.Monatsmittel(zone, hoehe, m) + _heissDazu > _hitze) p[m - 1] = 0;
        double best = p.Max(); if (best <= 0) { int kuehl = Enumerable.Range(1, 12).MinBy(m => _wetter.Monatsmittel(zone, hoehe, m)); p[kuehl - 1] = best = 100; }
        var w = p.Select(x => (int)Math.Round(x / best * 100)).ToArray();
        // In heißen Felsgebieten sind Frühjahr und Herbst besser als der Sommer, das gibt die Formel nicht her
        if (_vonHand.TryGetValue(zone, out var hand)) for (int m = 1; m <= 12; m++) w[m - 1] = hand.Contains(m) ? 100 : Math.Min(w[m - 1], _gutAb - 10);
        return (w, Enumerable.Range(1, 12).Where(m => w[m - 1] >= _gutAb).ToArray());
    });
    /// <summary>Wärme von 0 bei -40 Grad bis 1 bei 15 Grad im Mittel auf 3.000 m. ANNAHME, das Konzept nennt für die 1,05 minus Kälte keine Grade.</summary>
    private IEnumerable<double> AusWetter(string zone) { var z = _wetter.Zone(zone); return Enumerable.Range(1, 12).Select(m => z.FensterTage[m - 1] * Math.Clamp((_wetter.Monatsmittel(zone, 1000, m) + 25) / 40, .05, 1.05)); }

    // ---- Anmarsch (P74, P171) ----------------------------------------------------------------------------------------------------

    /// <summary>Das Basislager eines Ziels: zuerst das, in dessen Liste der Berg steht, sonst das nächste bis 15 km. Ohne liegt der Berg höchstens einen Tag von der Straße.</summary>
    private JsonElement? Basislager(Berginfo b) => _basis.GetOrAdd(b.Id, _ =>
    {
        if (!_lager.TryGetValue(b.Gebiet, out var l)) return null; string name = Glatt(b.Name);
        foreach (var x in l) foreach (string n in x.GetProperty("berge").GetString()!.Split(',', StringSplitOptions.TrimEntries)) { string g = Glatt(n.Split(" von ")[0]); if (g.Length > 2 && (" " + name + " ").Contains(" " + g + " ", StringComparison.Ordinal)) return x; }
        JsonElement? best = null; double weit = _umkreis; foreach (var x in l) { var p = x.GetProperty("lage"); double km = Reiseregeln.Luftlinie(b.Breite, b.Laenge, p[0].GetDouble(), p[1].GetDouble()); if (km < weit) (best, weit) = (x, km); }
        return best;
    });
    private static string Glatt(string s) => new string(s.Normalize(System.Text.NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).Select(c => char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ').ToArray()).Trim();

    private static JsonElement? Letzter(JsonElement liste, int jahr) { JsonElement? s = null; foreach (var x in liste.EnumerateArray()) if (x.GetProperty("ab").GetInt32() <= jahr) s = x; return s; }

    /// <summary>Der Weg zum Basislager in diesem Jahr und wo die Reise dorthin endet. Gibt es einen Weg erst später, gilt der erste, denn wer dort hin darf, entscheidet das Thema Expeditionen. ANNAHME</summary>
    public (Anmarschauskunft Weg, Reisepunkt Start) Anmarsch(string ziel, int jahr, bool fliegen, Leiten.Marschregeln regeln)
    {
        var b = _berge[ziel]; string land = b.Laender.Count > 0 ? b.Laender[0] : ""; if (Basislager(b) is not { } l) return (new("", "", 0, b.Hoehe, 0, 0), new Reisepunkt(b.Name, land, b.Breite, b.Laenge));
        string name = l.GetProperty("basislager").GetString()!; double hoehe = l.GetProperty("hoehe_m").GetDouble(); var starts = l.GetProperty("start"); var start = Letzter(starts, jahr) ?? (starts.GetArrayLength() > 0 ? starts[0] : null); JsonElement? flug = Letzter(l.GetProperty("flug"), jahr);
        var wo = start is { } s0 && s0.TryGetProperty("lage", out var p) ? p : l.GetProperty("lage"); var ende = new Reisepunkt(start is { } s1 ? s1.GetProperty("ort").GetString()! : name, land, wo[0].GetDouble(), wo[1].GetDouble());
        if (flug is { } f && (fliegen || start is null))
        {
            string nach = f.GetProperty("ziel").GetString()!; bool hub = nach.Contains("Hubschrauber", StringComparison.Ordinal), basis = hub && nach.Contains("Basislager", StringComparison.Ordinal) || nach.Contains("Landung", StringComparison.Ordinal);
            double t = f.GetProperty("gehtage").GetDouble(), h0 = basis ? hoehe : Math.Min(2800, hoehe); return (new(name, nach, h0, hoehe, t, regeln.Ruhetage(new Leiten.Marschweg(name, nach, basis ? 0 : h0, hoehe, t), Kern.Reserve.Normal), Reisen.Bergflug.Preis(hub, jahr), basis, basis ? Leiten.Tragtier.Keins : Leiten.Marschregeln.Tier(l)), ende);
        }
        if (start is not { } s) return (new(name, name, hoehe, hoehe, 0, 0), ende); double tage = s.GetProperty("gehtage").GetDouble(), von = s.GetProperty("hoehe_m").GetDouble();
        return (new(name, s.GetProperty("ort").GetString()!, von, hoehe, tage, regeln.Ruhetage(new Leiten.Marschweg(name, "", von, hoehe, tage), Kern.Reserve.Normal), Tier: Leiten.Marschregeln.Tier(l)), ende);
    }

    // ---- Wie lange man dort braucht (P92, Anfrage 11) ----------------------------------------------------------------------------

    /// <summary>Tage am Berg ohne den Weg zum Basislager.</summary>
    /// <param name="hoehenmeter">Der gewöhnlichen Route, 0 wenn man es nicht weiß.</param>
    public int TageAmBerg(string ziel, bool expedition, double hoehenmeter)
    {
        double Z(string n) => _tage.GetProperty(n).GetDouble(); double h = _berge[ziel].Hoehe;
        if (expedition) { var a = _tage.GetProperty("achttausender"); double sieben = Z("siebentausender"); return (int)Math.Round(Math.Max(sieben * .8, sieben + (a[0].GetDouble() - sieben) * (h - 7000) / (a[1].GetDouble() - 7000))); }
        double hm = hoehenmeter > 0 ? hoehenmeter : Math.Clamp(h * .3, 200, 1500); int tour = Math.Clamp((int)Math.Ceiling(hm * 1.5 / Z("hm_je_stunde") / Z("stunden_je_tag")), 1, (int)Z("tour_hoechstens")), hoch = (int)Math.Max(0, Math.Round((h - 1500 - Z("eingewoehnen_je_500_m_ueber")) / 500));
        return tour + hoch + Reserve(ziel, tour);
    }

    /// <summary>So viele Tage muss man warten können, damit in acht von zehn Fällen in der guten Zeit ein Morgen dabei ist, an dem der Himmel für die ganze Tour gut aussieht. Gerechnet aus dem Wetter der Zone und wie oft man sich dabei irrt, ohne einen Wurf.</summary>
    public int Reserve(string ziel, int tour)
    {
        var gut = Monate(ziel).Gut; tour = Math.Min(tour, _tage.GetProperty("fenster_hoechstens").GetInt32());
        return _reserve.GetOrAdd((Zone(ziel), tour, string.Join(",", gut)), k =>
        {
            int hoechstens = _tage.GetProperty("reserve_hoechstens").GetInt32(); var nie = new double[hoechstens + 1]; int n = 0; var treffer = Enumerable.Range(1, k.Tage).Select(i => _vorhersage.Trefferchance(k.Zone, 1970, i, Wetterquelle.NurHimmel, 5)).ToArray();
            lock (_wetter)
                for (int jahr = 1963; jahr < 1983; jahr++) foreach (int m in gut) foreach (int tag in new[] { 1, 16 })
                {
                    var ab = new DateOnly(jahr, m, tag); var phase = Enumerable.Range(0, hoechstens + k.Tage + 1).Select(i => _wetter.PhaseAn(k.Zone, ab.AddDays(i), 1).Art).ToArray(); double keins = 1; n++;
                    for (int t = 0; t <= hoechstens; t++)
                    {
                        double p = phase[t] == Phase.Gut ? 1 : 0; for (int i = 1; i <= k.Tage && p > 0; i++) p *= phase[t + i] switch { Phase.Gut => treffer[i - 1], Phase.Schlecht => (1 - treffer[i - 1]) / 2, _ => 0 };
                        keins *= 1 - p; nie[t] += keins;
                    }
                }
            double soll = _tage.GetProperty("reserve_chance").GetDouble(); for (int t = 0; t < hoechstens; t++) if (1 - nie[t] / n >= soll) return t; return hoechstens;
        });
    }

    // ---- Gebiete und Stücke (P312) -----------------------------------------------------------------------------------------------

    /// <summary>Das Kartenstück, in dem dieses Ziel liegt. null bei Durchquerungen und kleinen Gipfeln, die auf keiner Liste stehen.</summary>
    public Kartenstueck? Stueck(string ziel) => _stueckAn.GetValueOrDefault(ziel);
    public Kartenstueck? StueckNr(string nr) => _stueck.GetValueOrDefault(nr);
    public IEnumerable<Kartenstueck> Stuecke => _stueck.Values;

    /// <summary>Gehstunden von einem Berg zum anderen über diesen Übergang, 3 km und 300 Höhenmeter in der Stunde, beides zusammengezählt. ANNAHME</summary>
    public double Hilfsweg(string von, string nach, double uebergangM) { var (a, b) = (_berge[von], _berge[nach]); double tal = Math.Min(a.Hoehe, b.Hoehe) * .7; return Reisen.Fahrweg(Weit(a, b)) / 3 + Math.Max(0, uebergangM - tal) / 300; }

    // ---- Wie sicher es ist (P76) -------------------------------------------------------------------------------------------------

    public Unsicherheit Sicherheit(string ziel, DateOnly tag)
    {
        var b = _berge[ziel]; int m = Reiseregeln.Monat(tag);
        foreach (var u in _unsicher) if (m >= u.Von && m <= u.Bis && (u.Gebirge?.Contains(b.Gebiet) ?? true) && u.NichtGebirge?.Contains(b.Gebiet) != true && (u.Land is null || b.Laender.Contains(u.Land)) && !u.Nicht.Any(n => ziel.EndsWith(n, StringComparison.Ordinal))) return u.Stufe;
        return Unsicherheit.Sicher;
    }
}
