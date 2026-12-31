using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

/// <summary>
/// Hält geladene Karten bereit (WM0.4, P312): das Stück, in dem der Spieler ist, und seine Nachbarn, höchstens drei zugleich. Was am längsten nicht gebraucht wurde, wird vergessen.
/// Die Nachbarn werden nebenher geladen, damit der Weg hinüber nicht warten muss. Auf einer Karte steht nur Gelände, das sich nie ändert, deshalb gehört das Lager nicht in den Spielstand.
/// </summary>
public sealed class Kartenlager
{
    public const int Hoechstens = 3;
    /// <summary>Eine geladene Karte. Ohne Gelände war sie kaputt, der Grund steht im Bericht.</summary>
    public sealed record Karte(string Ordner, Massiv? Massiv, Gelaende? Gelaende, LadeBericht Bericht);

    private readonly string _wurzel; private readonly Dictionary<string, (Task<Karte> Laedt, long Zuletzt)> _da = new(StringComparer.Ordinal); private long _uhr; private readonly object _schloss = new();
    // Immer nur eine Karte zugleich einlesen, sonst bräuchten zwei große kurz doppelt so viel Speicher
    private readonly SemaphoreSlim _eine = new(1);
    public Kartenlager(string wurzel) => _wurzel = wurzel;

    /// <summary>Die Karten, die gerade im Speicher sind oder geladen werden.</summary>
    public IReadOnlyList<string> Geladen { get { lock (_schloss) return _da.OrderBy(x => x.Value.Zuletzt).Select(x => x.Key).ToArray(); } }

    /// <summary>Liegt diese Karte auf diesem Rechner?</summary>
    public bool GibtEs(string ordner) => File.Exists(Path.Combine(Karten.Pfad(_wurzel, ordner), "massiv.json"));

    private Karte Lade(string ordner)
    {
        _eine.Wait();
        try { var b = new LadeBericht(); var m = DatenLader.LadeMassiv(_wurzel, ordner, b); return new Karte(ordner, m, m is not null && b.Ok ? new Gelaende(m) : null, b); }
        finally { _eine.Release(); }
    }

    /// <summary>Die Karte, sofort wenn sie schon da ist, sonst wird sie jetzt geladen.</summary>
    public Karte Hole(string ordner) { var t = Beginne(ordner); return t.GetAwaiter().GetResult(); }

    /// <summary>Lädt die Nachbarn nebenher, so viele wie noch Platz ist.</summary>
    public void Bereite(IEnumerable<string> nachbarn, string hier)
    {
        foreach (string n in nachbarn.Where(n => n != hier && GibtEs(n)).Distinct(StringComparer.Ordinal).Take(Hoechstens - 1).ToArray()) Beginne(n);
        lock (_schloss) if (_da.TryGetValue(hier, out var x)) _da[hier] = (x.Laedt, ++_uhr);        // die eigene bleibt am längsten
    }

    private Task<Karte> Beginne(string ordner)
    {
        lock (_schloss)
        {
            if (_da.TryGetValue(ordner, out var x)) { _da[ordner] = (x.Laedt, ++_uhr); return x.Laedt; }
            while (_da.Count >= Hoechstens) _da.Remove(_da.MinBy(p => p.Value.Zuletzt).Key);
            var t = Task.Run(() => Lade(ordner)); _da[ordner] = (t, ++_uhr); return t;
        }
    }
    /// <summary>Der Spieler ist wieder zuhause, keine Karte wird mehr gebraucht.</summary>
    public void VergissAlle() { lock (_schloss) _da.Clear(); }
}
