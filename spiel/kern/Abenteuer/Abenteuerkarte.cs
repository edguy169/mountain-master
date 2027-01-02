using System.IO.Compression;
using System.Text.Json;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Eine Gefahr in einem Abschnitt, so wie sie in route.json steht.</summary>
/// <param name="Art">Kürzel, etwa spalten oder wind.</param>
/// <param name="Stufe">1 leicht bis 3 schwer.</param>
/// <param name="Text">Wortlaut der Recherche, etwa Eisbären.</param>
public sealed record Abschnittsgefahr(string Art, int Stufe, string Text);

/// <summary>Ein Abschnitt der Route mit gleichem Boden.</summary>
/// <param name="Boden">Wortlaut der Recherche, danach geht das Tempo.</param>
public sealed record Abschnitt(int Nr, string Name, double Von, double Bis, string Boden, double Aufstieg, double Abstieg, IReadOnlyList<Abschnittsgefahr> Gefahren)
{
    public double Km => Bis - Von;
    public bool Hat(string gefahr) { foreach (var g in Gefahren) if (g.Art == gefahr) return true; return false; }
}

/// <summary>Ein Punkt mit Namen an der Route.</summary>
/// <param name="Art">start, punkt, depot, ziel, station oder ort.</param>
/// <param name="Ab">Erstes Jahr, in dem es ihn gibt, null heißt schon immer.</param>
/// <param name="Bis">Ab diesem Jahr nicht mehr da.</param>
/// <param name="AbstandKm">So weit neben der Linie.</param>
public sealed record Routenort(int Nr, string Name, string Art, double Km, int? Ab, int? Bis, double AbstandKm)
{
    public bool GibtEs(int jahr) => (Ab is not { } a || a <= jahr) && (Bis is not { } b || jahr < b);
}

/// <summary>Wer das Abenteuer zuerst geschafft hat, egal auf welcher Linie (P339).</summary>
public sealed record Ersterfolg(int Jahr, string Wer);

/// <summary>Eine Kachel des groben Geländes, 65 mal 65 Punkte. Die letzte Zeile und Spalte gehört auch der Nachbarkachel.</summary>
public sealed record Gelaendekachel(int Spalte, int Zeile, float[] Hoehen, byte[] Boden, byte[] Spalten);

/// <summary>
/// Eine Karte für ein Abenteuer (FORMAT.md, Abschnitt Abenteuer): Kopf, Linie, Abschnitte, Stationen und das grobe Gelände. Einmal gelesen, danach nur noch nachgeschlagen, das Gelände wird erst entpackt, wenn jemand eine Kachel braucht.
/// </summary>
public sealed class Abenteuerkarte
{
    public string Ordner { get; } public string Ziel { get; } public string Kennung { get; } public string Name { get; } public int Nr { get; }
    /// <summary>Kilometer bis zum Ende der Tour. In Grönland quer hört sie vor der Bootsfahrt auf (P344).</summary>
    public double LaengeKm { get; }
    public Ersterfolg? Erster { get; }
    /// <summary>Warum niemand der Erste sein kann, wenn keiner belegt ist.</summary>
    public string? ErsterVermerk { get; }
    /// <summary>Erst ab diesem Jahr kommt man laut Recherche hin, null wenn keins genannt ist.</summary>
    public int? AnreiseAb { get; }
    public IReadOnlyList<Abschnitt> Abschnitte { get; }
    /// <summary>Alle Punkte mit Namen nach Kilometern, der Start zuerst.</summary>
    public IReadOnlyList<Routenort> Orte { get; }
    public IReadOnlyList<(string Art, int? Jahr, string Wer)> Rekorde { get; }

    // Die Linie, spaltenweise
    private readonly double[] _km, _z, _x, _y; private readonly byte[] _spalten; private readonly int[] _abschnitt;
    public int Punkte { get; }
    public double Breite { get; }

    public double Aufloesung { get; } public int Nx { get; } public int Ny { get; }
    public IReadOnlyList<string> Bodenarten { get; }
    private readonly byte[] _mma; private readonly int _anfang, _kachel; private readonly double _z0, _schritt; private readonly Dictionary<(int, int), (int Ab, int Lang)> _kacheln = new(); private readonly Dictionary<(int, int), Gelaendekachel> _offen = new();

    /// <param name="endeKm">Aus daten/abenteuer.json, wenn die Tour vor dem Ende der Karte aufhört.</param>
    private Abenteuerkarte(string ordner, JsonElement k, JsonElement r, byte[] mma, double? endeKm)
    {
        static double[] L(JsonElement e, string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray(); static int? J(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : null; static string? T(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        Ordner = ordner; Ziel = k.GetProperty("ziel").GetString()!; Name = k.GetProperty("name").GetString()!; Nr = k.GetProperty("nr").GetInt32(); Kennung = r.GetProperty("kennung").GetString()!;
        var p = r.GetProperty("punkte"); _km = L(p, "km"); _z = L(p, "z"); _x = L(p, "x"); _y = L(p, "y"); _spalten = L(p, "spalten").Select(x => (byte)x).ToArray(); int n = _km.Length; if (n < 2 || _z.Length != n || _spalten.Length != n || _x.Length != n || _y.Length != n) throw new InvalidDataException("punkte");
        for (int i = 1; i < n; i++) if (_km[i] <= _km[i - 1]) throw new InvalidDataException("km"); LaengeKm = Math.Min(endeKm ?? double.MaxValue, _km[^1]); Punkte = endeKm is null ? n : Array.FindLastIndex(_km, x => x <= LaengeKm + 1e-6) + 1; Breite = L(p, "lat")[Punkte - 1];
        var l = new List<Abschnitt>(); foreach (var a in r.GetProperty("abschnitte").EnumerateArray())
        {
            double von = a.GetProperty("von_km").GetDouble(), bis = a.GetProperty("bis_km").GetDouble(); if (von >= LaengeKm - 1e-6) break;
            l.Add(new(l.Count, a.GetProperty("name").GetString()!, von, Math.Min(bis, LaengeKm), a.GetProperty("boden").GetString()!, a.GetProperty("aufstieg_m").GetDouble(), a.GetProperty("abstieg_m").GetDouble(), a.GetProperty("gefahren").EnumerateArray().Select(g => new Abschnittsgefahr(g.GetProperty("art").GetString()!, g.GetProperty("stufe").GetInt32(), T(g, "text") ?? "")).ToArray()));
        }
        Abschnitte = l; if (l.Count == 0 || l[0].Von != 0 || Math.Abs(l[^1].Bis - LaengeKm) > .6) throw new InvalidDataException("abschnitte"); _abschnitt = new int[n]; for (int i = 0, a = 0; i < n; i++) { while (a < l.Count - 1 && _km[i] >= l[a].Bis - 1e-9) a++; _abschnitt[i] = a; }
        var o = new List<(string Name, string Art, double Km, int? Ab, int? Bis, double Abstand)>(); foreach (var w in r.GetProperty("wegpunkte").EnumerateArray()) o.Add((w.GetProperty("name").GetString()!, w.GetProperty("art").GetString()!, w.GetProperty("km").GetDouble(), J(w, "ab_jahr"), null, 0));
        foreach (var s in r.GetProperty("stationen").EnumerateArray()) if (s.GetProperty("an_der_route").GetBoolean()) o.Add((s.GetProperty("name").GetString()!, "station", s.GetProperty("km").GetDouble(), J(s, "baujahr"), J(s, "abriss"), s.GetProperty("abstand_m").GetDouble() / 1000));
        o.RemoveAll(x => x.Km > LaengeKm + 1e-6); if (o.All(x => x.Art != "ziel")) { int i = o.FindLastIndex(x => x.Art == "punkt" && Math.Abs(x.Km - LaengeKm) < .6); if (i < 0) throw new InvalidDataException("ziel"); o[i] = o[i] with { Art = "ziel" }; }
        Orte = o.OrderBy(x => x.Km).Select((x, i) => new Routenort(i, x.Name, x.Art, x.Km, x.Ab, x.Bis, x.Abstand)).ToArray();
        if (r.TryGetProperty("erste", out var e) && e.ValueKind == JsonValueKind.Object) Erster = new(e.GetProperty("jahr").GetInt32(), e.GetProperty("wer").GetString()!); ErsterVermerk = T(r, "erste_vermerk"); if (r.TryGetProperty("anreise", out var an) && an.ValueKind == JsonValueKind.Object) AnreiseAb = J(an, "ab_jahr");
        Rekorde = r.GetProperty("rekorde").EnumerateArray().Select(x => (x.GetProperty("art").GetString()!, J(x, "jahr"), T(x, "wer") ?? "")).ToArray();
        var ra = k.GetProperty("raster"); Aufloesung = ra.GetProperty("res").GetDouble(); Nx = ra.GetProperty("nx").GetInt32(); Ny = ra.GetProperty("ny").GetInt32(); Bodenarten = k.GetProperty("verzeichnis").GetProperty("boden").EnumerateArray().Select(x => x.GetString()!).ToArray();
        if (mma.Length == 0) { _mma = mma; return; }       // nur der Weg, ohne Gelände: So rechnet die Karriere, auch wenn die Karte nicht auf dem Rechner liegt (F31)
        if (mma.Length < 8 || !mma.AsSpan(0, 4).SequenceEqual("MMA2"u8)) throw new InvalidDataException("MMA2"); int kopf = (int)BitConverter.ToUInt32(mma, 4); using var d = JsonDocument.Parse(mma.AsMemory(8, kopf)); var m = d.RootElement; _mma = mma; _anfang = 8 + kopf; _kachel = m.GetProperty("kachel").GetInt32(); _z0 = m.GetProperty("z0").GetDouble(); _schritt = m.GetProperty("zschritt").GetDouble();
        foreach (var x in m.GetProperty("kacheln").EnumerateArray()) { var t = (x[2].GetInt32(), x[3].GetInt32()); if (t.Item1 < 0 || t.Item2 < 0 || _anfang + (long)t.Item1 + t.Item2 > mma.Length) throw new InvalidDataException("kacheln"); _kacheln[(x[0].GetInt32(), x[1].GetInt32())] = t; }
    }

    // ---- Laden --------------------------------------------------------------------------------------------------------------------------------------

    /// <param name="pfad">Der Ordner abenteuer_KURZ.</param>
    public static Abenteuerkarte Lade(string pfad, Abenteuerregeln regeln)
    {
        using var k = JsonDocument.Parse(Dateizugriff.LiesAlles(Path.Combine(pfad, "karte.json"))); using var r = JsonDocument.Parse(Dateizugriff.LiesAlles(Path.Combine(pfad, k.RootElement.GetProperty("route").GetString()!))); string ziel = k.RootElement.GetProperty("ziel").GetString()!;
        return new(Path.GetFileName(Path.TrimEndingDirectorySeparator(pfad)), k.RootElement, r.RootElement, Dateizugriff.LiesAlles(Path.Combine(pfad, k.RootElement.GetProperty("gelaende").GetProperty("datei").GetString()!)), regeln.Angabe(ziel).EndeKm);
    }

    /// <summary>Nur der Weg, ohne Gelände zum Ansehen (daten/etappen/abenteuer, gebaut von verfahren/abenteuer_wege.py). Rechnen kann man damit genauso.</summary>
    public static Abenteuerkarte LadeWeg(string datei, Abenteuerregeln regeln)
    {
        using var s = new GZipStream(new MemoryStream(Dateizugriff.LiesAlles(datei)), CompressionMode.Decompress); using var d = JsonDocument.Parse(s); var k = d.RootElement.GetProperty("karte");
        return new(k.GetProperty("ordner").GetString()!, k, d.RootElement.GetProperty("route"), Array.Empty<byte>(), regeln.Angabe(k.GetProperty("ziel").GetString()!).EndeKm);
    }

    /// <summary>Kilometer und ab wann man hinkommt, ohne das Gelände zu lesen. Für die Liste, in der man wählt (S8.2).</summary>
    public static (string Ordner, double LaengeKm, int? AnreiseAb) LiesKopf(string pfad)
    {
        using var k = JsonDocument.Parse(Dateizugriff.LiesAlles(Path.Combine(pfad, "karte.json"))); using var r = JsonDocument.Parse(Dateizugriff.LiesAlles(Path.Combine(pfad, k.RootElement.GetProperty("route").GetString()!)));
        return (Path.GetFileName(Path.TrimEndingDirectorySeparator(pfad)), k.RootElement.GetProperty("laenge_km").GetDouble(), r.RootElement.TryGetProperty("anreise", out var a) && a.ValueKind == JsonValueKind.Object && a.TryGetProperty("ab_jahr", out var j) && j.ValueKind == JsonValueKind.Number ? j.GetInt32() : null);
    }

    internal static bool Lesefehler(Exception e) => e is JsonException or IOException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException or FormatException or ArgumentException or InvalidDataException;
    internal static void Warne(LadeBericht? b, string datei, Exception e) { var (k, w) = e is JsonException j ? Texte.KaputtArt("laden.kaputt", "laden.kaputt_stelle", j) : e is KeyNotFoundException ? ("laden.unvollstaendig", Array.Empty<(string, object)>()) : ("laden.nicht_lesbar", new (string, object)[] { ("grund", e.Message) }); b?.Warnung(datei, k, w); }

    /// <summary>Alle Abenteuerkarten, die es auf diesem Rechner gibt. Was in daten/abenteuer.json gestrichen ist oder dort fehlt, gibt es nicht.</summary>
    /// <returns>Kennung des Ziels und Pfad des Ordners.</returns>
    public static IReadOnlyList<(string Ziel, string Name, string Pfad)> Liste(IEnumerable<string> kartenordner, Abenteuerregeln regeln, LadeBericht? bericht = null)
    {
        var aus = new List<(string, string, string)>();
        foreach (string o in kartenordner)
        {
            string datei = Path.Combine(o, "index.json"); if (!File.Exists(datei)) continue; JsonElement ix; try { using var d = JsonDocument.Parse(Dateizugriff.LiesAlles(datei)); ix = d.RootElement.Clone(); } catch (Exception e) when (Lesefehler(e)) { Warne(bericht, Path.GetFileName(o) + "/index.json", e); continue; } if (ix.ValueKind != JsonValueKind.Array) continue;
            foreach (var e in ix.EnumerateArray()) try
            {
                if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("art", out var art) || art.GetString() != "Abenteuer" || e.GetProperty("ordner").GetString() is not { } ordner) continue; string pfad = Path.Combine(o, ordner), kopf = Path.Combine(pfad, "karte.json"); if (!File.Exists(kopf)) { if (Directory.Exists(pfad)) bericht?.Warnung(ordner + "/karte.json", "laden.fehlt"); continue; }
                using var k = JsonDocument.Parse(Dateizugriff.LiesAlles(kopf)); string ziel = k.RootElement.GetProperty("ziel").GetString()!; if (regeln.Gibt(ziel) && aus.All(x => x.Item1 != ziel)) aus.Add((ziel, k.RootElement.GetProperty("name").GetString()!, pfad));
            }
            catch (Exception x) when (Lesefehler(x)) { Warne(bericht, (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("ordner", out var wo) ? wo.ToString() : Path.GetFileName(o)) + "/karte.json", x); }          // Eine kaputte Karte fehlt in der Auswahl, das Spiel startet trotzdem (FIX-13, Fund 20)
        }
        return aus;
    }

    // ---- Die Linie ----------------------------------------------------------------------------------------------------------------------------------

    public Abschnitt AbschnittBei(double km) => Abschnitte[_abschnitt[PunktBei(km)]];
    /// <summary>Der letzte Punkt der Linie, den man bei diesem Kilometer erreicht hat.</summary>
    public int PunktBei(double km) { int i = Array.BinarySearch(_km, 0, Punkte, km); return i >= 0 ? i : Math.Clamp(~i - 1, 0, Punkte - 1); }
    public double KmVon(int punkt) => _km[punkt];
    public double Hoehe(double km) { int i = PunktBei(km); return i >= Punkte - 1 ? _z[Punkte - 1] : _z[i] + (_z[i + 1] - _z[i]) * Math.Clamp((km - _km[i]) / (_km[i + 1] - _km[i]), 0, 1); }
    /// <summary>Wo auf der Karte dieser Kilometer liegt, in Metern von der Ecke links oben.</summary>
    public (double X, double Y) Lage(double km) { int i = PunktBei(km); if (i >= Punkte - 1) return (_x[Punkte - 1], _y[Punkte - 1]); double t = Math.Clamp((km - _km[i]) / (_km[i + 1] - _km[i]), 0, 1); return (_x[i] + (_x[i + 1] - _x[i]) * t, _y[i] + (_y[i + 1] - _y[i]) * t); }
    /// <summary>Spalten auf dem Stück nach diesem Punkt, 0 keine bis 3 sehr viele.</summary>
    public int Spalten(int punkt) => _spalten[punkt];

    // ---- Das Gelände, für die Ansicht ------------------------------------------------------------------------------------------------------------------

    public int Kacheln => _kacheln.Count; public int Kachelpunkte => _kachel;
    /// <summary>null, wenn es dort keine gibt, denn die Karte reicht nur ein Stück neben die Route.</summary>
    /// <summary>Gibt es dort Gelände? Entpackt nichts.</summary>
    public bool HatKachel(int spalte, int zeile) => _kacheln.ContainsKey((spalte, zeile));
    public Gelaendekachel? Kachel(int spalte, int zeile)
    {
        if (_offen.TryGetValue((spalte, zeile), out var schon)) return schon; if (!_kacheln.TryGetValue((spalte, zeile), out var wo)) return null;
        int n = _kachel + 1, m = n * n; var roh = new byte[m * 4]; using (var strom = new GZipStream(new MemoryStream(_mma, _anfang + wo.Ab, wo.Lang, false), CompressionMode.Decompress)) strom.ReadExactly(roh);
        var h = new float[m]; ushort sp = 0; for (int j = 0; j < n; j++) { ushort w = 0; for (int i = 0; i < n; i++) { ushort d = (ushort)(roh[j * n + i] | roh[m + j * n + i] << 8); w = unchecked((ushort)(i == 0 ? sp += d : w + d)); h[j * n + i] = (float)(_z0 + w * _schritt); } }
        return _offen[(spalte, zeile)] = new(spalte, zeile, h, roh.AsSpan(2 * m, m).ToArray(), roh.AsSpan(3 * m, m).ToArray().Select(b => (byte)(b & 15)).ToArray());
    }
}
