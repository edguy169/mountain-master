using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere;

/// <summary>
/// Eines der Themen des World Mode. Es hält seine eigenen Angaben, hört Meldungen, merkt sich Tage vor und speichert seinen eigenen Teil.
/// Wie man eines baut, steht in spiel/WM_GERUEST.md, ein fertiges kleines ist <see cref="Beispiel.Postkarten"/>.
/// </summary>
public abstract class Thema
{
    /// <summary>Name im Spielstand und vor jeder eigenen Vormerkung, zum Beispiel geld. Ändert sich nie.</summary>
    public abstract string Kennung { get; }

    /// <summary>Die Version des eigenen Teils im Spielstand. 0 heißt Platzhalter, sein Teil wird nie übernommen, sobald es ein echtes Thema gibt.</summary>
    public virtual int Version => 0;

    /// <summary>Die Welt mit allem, was zum Gerüst gehört, und den Anschlüssen der anderen.</summary>
    protected Karrierewelt K { get; private set; } = null!;

    /// <summary>
    /// Der eigene Würfel. Nur benutzen, wenn wirklich etwas passiert, nie beim Beantworten einer Frage. Dafür gibt es <see cref="Fest"/>.
    /// </summary>
    protected Zufall Wuerfel => _wuerfel ??= new Zufall($"{K.Saat}/{Kennung}");
    private Zufall? _wuerfel;

    private readonly Dictionary<string, FesterWurf> _fest = new(StringComparer.Ordinal);
    private readonly List<IAngaben> _angaben = new();

    // ---- Was ein Thema ausfüllt ---------------------------------------------------------------------------------------------

    /// <summary>Einmal beim Bauen der Welt, auch nach dem Laden: eigene Angaben anlegen, sagen was man hören will und was an eigenen Vormerkungen zu tun ist. Hier noch nichts rechnen.</summary>
    protected virtual void Verbinde() { }
    /// <summary>Ein neues Spiel beginnt. Danach kommt <see cref="Kommt"/> für jeden.</summary>
    protected virtual void NeueWelt() { }
    /// <summary>Diese Person gibt es ab jetzt. Läuft beim Start für alle und später für jeden Neuen, in allen Themen, bevor <see cref="PersonDazu"/> gemeldet wird.</summary>
    protected virtual void Kommt(Mensch p) { }
    /// <summary>
    /// Nach dem Tod oder dem Aufhören spielt ab jetzt jemand anderes weiter (P22, P199). Was nur dem alten Spieler gehörte, kommt weg, und für den neuen fängt an, was sonst beim Start für den Spieler anfängt.
    /// </summary>
    /// <param name="alt">Der Spieler bis eben.</param>
    /// <param name="kannteWelt">Er war schon in der Welt und hat darin gelebt wie jeder andere. Sonst ist er eben erst dazugekommen, dann lief <see cref="Kommt"/> schon mit ihm als Spieler.</param>
    protected virtual void SpielerWechselt(int alt, bool kannteWelt) { }
    /// <summary>Ein alter Spielstand kennt dieses Thema noch nicht. Ohne eigenen Weg fängt es für die laufende Welt so an wie bei einem neuen Spiel.</summary>
    protected virtual void Nachtragen() { NeueWelt(); foreach (var p in K.Bestand.Lebende) Kommt(p); }
    /// <summary>Bringt den eigenen Teil eines älteren Spielstands von einer Version zur nächsten.</summary>
    protected virtual JsonObject Hebe(JsonObject teil, int von) =>
        throw new SpielstandException("spielstand.schritt_fehlt", ("version", von), ("ziel", Version), ("ab", von), ("bis", von + 1), ("sicherung", Kennung));
    /// <summary>Was außer den Angaben je Person noch in den Spielstand gehört. Nur, was später jemand liest.</summary>
    protected virtual void Schreibe(JsonObject teil) { }
    protected virtual void Lies(JsonObject teil) { }

    // ---- Was ein Thema benutzt ----------------------------------------------------------------------------------------------

    /// <summary>Hört eine Art von Meldung. Mit <see cref="Meldung"/> selbst hört man alle.</summary>
    protected void Auf<T>(Action<T> tun) where T : Meldung => K.Verteiler.Hoere(Kennung, tun);

    /// <summary>Was zu tun ist, wenn eine eigene Vormerkung fällig ist.</summary>
    protected void Faellig(string art, Action<Vormerkung> tun) => K.Vormerkliste.Tue(Kennung, art, tun);

    protected long Merke(DateOnly tag, string art, int wer = 0, long zahl = 0, string angabe = "", bool auchTot = false) => K.Vormerkliste.Merke(tag, art, wer, zahl, angabe, auchTot);

    protected void Melde(Meldung m) => K.Verteiler.Melde(m);

    /// <summary>Eigene Werte je Person. Sie stehen von selbst im Spielstand, niemand sonst sieht sie.</summary>
    protected Angaben<T> NeueAngaben<T>(string name, Func<T, JsonNode?> schreibe, Func<JsonNode, T> lies) where T : class
    {
        if (_angaben.Any(a => a.Name == name)) throw new InvalidOperationException($"{Kennung} hat schon Angaben mit dem Namen {name}");
        var a = new Angaben<T>(name, schreibe, lies);
        _angaben.Add(a);
        return a;
    }

    /// <summary>Eine feste Zahl von 0 bis unter 1. Dieselbe Frage gibt in dieser Welt immer dieselbe Zahl, egal wer wann fragt.</summary>
    protected double Fest(string anlass, int person = 0, DateOnly tag = default)
    {
        if (!_fest.TryGetValue(anlass, out var w)) _fest[anlass] = w = new FesterWurf($"{K.Saat}/{Kennung}/{anlass}");
        return w[person * 10_000_000L + tag.DayNumber];
    }

    // ---- Nur für das Gerüst -------------------------------------------------------------------------------------------------

    internal void Verbinde(Karrierewelt k) { K = k; Verbinde(); }
    internal void BeginneNeu() => NeueWelt();
    internal void NimmAuf(Mensch p) => Kommt(p);
    internal void Uebernimmt(int alt, bool kannteWelt) => SpielerWechselt(alt, kannteWelt);

    internal JsonObject Speichern()
    {
        var teil = new JsonObject { ["v"] = Version };
        if (_wuerfel is not null) teil["wuerfel"] = Wuerfelstand.Schreibe(_wuerfel);
        if (_angaben.Count > 0)
        {
            var a = new JsonObject();
            foreach (var x in _angaben) a[x.Name] = x.Speichern();
            teil["angaben"] = a;
        }
        Schreibe(teil);
        return teil;
    }

    internal void Laden(JsonObject? teil)
    {
        int v = teil?["v"]?.GetValue<int>() ?? 0;
        if (v > Version) throw new SpielstandException("spielstand.zu_neu", ("version", v), ("ziel", Version));
        if (teil is null || v == 0 && Version > 0)
        {
            K.Vormerkliste.Vergiss(Kennung);
            Nachtragen();
            return;
        }
        for (; v < Version; v++) { teil = Hebe(teil, v); teil["v"] = v + 1; }
        if (teil["wuerfel"] is JsonNode w) _wuerfel = Wuerfelstand.Lies(w.GetValue<string>());
        foreach (var x in _angaben) x.Laden(teil["angaben"]?[x.Name]?.AsArray() ?? new JsonArray());
        Lies(teil);
    }
}

internal interface IAngaben
{
    string Name { get; }
    JsonArray Speichern();
    void Laden(JsonArray l);
}

/// <summary>Die Werte eines Themas je Person. Nachschlagen geht über die Nummer.</summary>
public sealed class Angaben<T> : IAngaben where T : class
{
    private readonly Dictionary<int, T> _werte = new();
    private readonly Func<T, JsonNode?> _schreibe;
    private readonly Func<JsonNode, T> _lies;

    public string Name { get; }
    public int Anzahl => _werte.Count;

    internal Angaben(string name, Func<T, JsonNode?> schreibe, Func<JsonNode, T> lies) => (Name, _schreibe, _lies) = (name, schreibe, lies);

    /// <summary>Die Angaben dieser Person. Es muss sie geben, sonst <see cref="Finde"/>.</summary>
    public T this[int wer]
    {
        get => _werte.TryGetValue(wer, out var w) ? w : throw new KeyNotFoundException($"Für Person {wer} gibt es keine Angaben mit dem Namen {Name}");
        set => _werte[wer] = value;
    }
    public T? Finde(int wer) => _werte.GetValueOrDefault(wer);
    /// <summary>Braucht man die Angaben einer Person nicht mehr, etwa nach ihrem Tod, spart das Platz im Spielstand.</summary>
    public bool Entferne(int wer) => _werte.Remove(wer);

    JsonArray IAngaben.Speichern()
    {
        // Immer nach der Nummer, sonst wäre derselbe Stand nicht dieselbe Datei
        var l = new JsonArray();
        foreach (var (wer, w) in _werte.OrderBy(x => x.Key)) l.Add((JsonNode)new JsonArray(wer, _schreibe(w)));
        return l;
    }

    void IAngaben.Laden(JsonArray l)
    {
        _werte.Clear();
        foreach (var n in l) _werte.Add(n![0]!.GetValue<int>(), _lies(n[1]!));
    }
}

/// <summary>Der Stand eines Würfels in kurz: Stelle, der Rest vom letzten Wurf und die 624 Zahlen.</summary>
internal static class Wuerfelstand
{
    public static string Schreibe(Zufall z)
    {
        var d = z.Zustand;
        var b = new byte[d.Z.Length * 4];
        Buffer.BlockCopy(d.Z, 0, b, 0, b.Length);
        return string.Join("|", d.Pos.ToString(System.Globalization.CultureInfo.InvariantCulture), d.Gauss is { } g ? BitConverter.DoubleToInt64Bits(g).ToString("x", System.Globalization.CultureInfo.InvariantCulture) : "", Convert.ToBase64String(b));
    }

    public static Zufall Lies(string s)
    {
        var t = s.Split('|');
        var b = Convert.FromBase64String(t[2]);
        if (b.Length != 624 * 4) throw new FormatException("wuerfel");
        var z = new uint[624];
        Buffer.BlockCopy(b, 0, z, 0, b.Length);
        var w = new Zufall(0);
        w.SetzeZustand(new Zufall.ZustandsDaten("mt19937", int.Parse(t[0], System.Globalization.CultureInfo.InvariantCulture), z,
            t[1].Length == 0 ? null : BitConverter.Int64BitsToDouble(long.Parse(t[1], System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture))));
        return w;
    }
}
