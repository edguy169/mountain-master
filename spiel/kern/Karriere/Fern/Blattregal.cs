namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Alle Etappenblätter aus daten/etappen. Die Dateien werden einmal beim Start gelesen und bleiben gepackt im Speicher. Ausgepackt wird ein Blatt erst, wenn dort jemand unterwegs ist, eine Datei braucht es dann nicht mehr.
/// </summary>
public sealed class Blattregal
{
    /// <summary>So viele Felder bleiben ausgepackt, zusammen rund 200 MB. Das Auspacken ist das Langsamste daran, ein Blatt aufzuschlagen. ANNAHME</summary>
    private const long OffeneFelder = 1_500_000;
    private static readonly Dictionary<string, Blattregal> _je = new(StringComparer.Ordinal);
    private readonly Dictionary<string, byte[]> _roh = new(StringComparer.Ordinal); private readonly Dictionary<string, Blattdatei.Kopf> _kopf = new(StringComparer.Ordinal); private readonly Dictionary<string, string> _karteVon = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (Etappenblatt Blatt, long Zuletzt)> _offen = new(StringComparer.Ordinal); private readonly object _schloss = new(); private long _uhr;

    /// <summary>Blätter, die sich nicht lesen ließen. Beim Start steht es in den Meldungen. Die Ziele darauf rechnet die einfache Rechnung ohne Blatt.</summary>
    public List<string> Kaputt { get; } = new();
    public IReadOnlyCollection<Blattdatei.Kopf> Karten => _kopf.Values;
    public long Bytes { get; }
    /// <summary>So lange hat das Lesen aller Dateien gedauert, in Millisekunden.</summary>
    public double Ladezeit { get; }

    private Blattregal(string ordner)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); if (!Directory.Exists(ordner)) return;
        foreach (string f in Directory.GetFiles(ordner, "*" + Blattdatei.Endung).OrderBy(f => f, StringComparer.Ordinal))
            try
            {
                byte[] b = Dateizugriff.LiesAlles(f); var k = Blattdatei.LiesKopf(b); _roh[k.Ordner] = b; _kopf[k.Ordner] = k; Bytes += b.Length;
                foreach (string z in k.Ziele) _karteVon.TryAdd(z, k.Ordner);
            }
            catch (Exception e) when (e is InvalidDataException or IOException) { Kaputt.Add(Path.GetFileName(f)); }
        Ladezeit = uhr.Elapsed.TotalMilliseconds;
    }

    /// <summary>Das Regal eines Ordners. Gelesen wird nur beim ersten Mal, jede weitere Welt benutzt dasselbe.</summary>
    public static Blattregal Aus(string ordner) { ordner = Path.GetFullPath(ordner); lock (_je) return _je.TryGetValue(ordner, out var r) ? r : _je[ordner] = new Blattregal(ordner); }
    public static Blattregal Von(Spielkern k) => Aus(Path.Combine(k.Wurzel, "daten", "etappen"));

    /// <summary>Auf welcher Karte dieses Ziel liegt, null ohne Blatt.</summary>
    public string? KarteVon(string ziel) => _karteVon.GetValueOrDefault(ziel);
    public Blattdatei.Kopf? Kopf(string karte) => _kopf.GetValueOrDefault(karte);

    /// <summary>Das Blatt einer Karte, ausgepackt. Bleibt zu wenig Platz, wird das am längsten nicht gebrauchte wieder weggelegt.</summary>
    public Etappenblatt Hole(string karte)
    {
        lock (_schloss) if (_offen.TryGetValue(karte, out var x)) { _offen[karte] = (x.Blatt, ++_uhr); return x.Blatt; }
        var b = Blattdatei.Lies(_roh[karte]);
        lock (_schloss)
        {
            _offen[karte] = (b, ++_uhr); long felder = 0; foreach (var o in _offen.Values) felder += o.Blatt.N; while (felder > OffeneFelder && _offen.Count > 1) { var alt = _offen.MinBy(p => p.Value.Zuletzt); felder -= alt.Value.Blatt.N; _offen.Remove(alt.Key); } return b;
        }
    }
}
