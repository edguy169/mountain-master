namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Alle Etappenblätter aus daten/etappen. Die Dateien werden einmal beim Start gelesen und bleiben gepackt im Speicher. Ausgepackt wird ein Blatt erst, wenn dort jemand unterwegs ist, eine Datei braucht es dann nicht mehr.
/// </summary>
public sealed class Blattregal
{
    private const int Offen = 64;
    private static readonly Dictionary<string, Blattregal> _je = new(StringComparer.Ordinal);
    private readonly Dictionary<string, byte[]> _roh = new(StringComparer.Ordinal); private readonly Dictionary<string, Blattdatei.Kopf> _kopf = new(StringComparer.Ordinal); private readonly Dictionary<string, string> _karteVon = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (Etappenblatt Blatt, long Zuletzt)> _offen = new(StringComparer.Ordinal); private readonly object _schloss = new(); private long _uhr;

    /// <summary>Blätter, die sich nicht lesen ließen, mit dem Grund. Die Ziele darauf rechnet die einfache Rechnung ohne Blatt.</summary>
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
            catch (Exception e) when (e is InvalidDataException or IOException) { Kaputt.Add(Path.GetFileName(f) + ": " + e.Message); }
        Ladezeit = uhr.Elapsed.TotalMilliseconds;
    }

    /// <summary>Das Regal eines Ordners. Gelesen wird nur beim ersten Mal, jede weitere Welt benutzt dasselbe.</summary>
    public static Blattregal Aus(string ordner) { ordner = Path.GetFullPath(ordner); lock (_je) return _je.TryGetValue(ordner, out var r) ? r : _je[ordner] = new Blattregal(ordner); }
    public static Blattregal Von(Spielkern k) => Aus(Path.Combine(k.Wurzel, "daten", "etappen"));

    /// <summary>Auf welcher Karte dieses Ziel liegt, null ohne Blatt.</summary>
    public string? KarteVon(string ziel) => _karteVon.GetValueOrDefault(ziel);
    public Blattdatei.Kopf? Kopf(string karte) => _kopf.GetValueOrDefault(karte);

    /// <summary>Das Blatt einer Karte, ausgepackt. Nur die zuletzt gebrauchten bleiben offen.</summary>
    public Etappenblatt Hole(string karte)
    {
        lock (_schloss) if (_offen.TryGetValue(karte, out var x)) { _offen[karte] = (x.Blatt, ++_uhr); return x.Blatt; }
        var b = Blattdatei.Lies(_roh[karte]);
        lock (_schloss)
        {
            _offen[karte] = (b, ++_uhr); if (_offen.Count > Offen) _offen.Remove(_offen.MinBy(p => p.Value.Zuletzt).Key); return b;
        }
    }
}
