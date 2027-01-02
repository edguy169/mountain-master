using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>Woher eine Linie kommt.</summary>
public enum Linienart : byte
{
    /// <summary>Eine Route aus der Karte, die jemand schon geklettert ist.</summary>
    Route,
    /// <summary>Vom Spieler gezogen oder Feld für Feld geklickt (P333, P108).</summary>
    Gezeichnet,
    /// <summary>Vom Kletterer selbst gefunden (P136).</summary>
    Gesucht,
}

/// <summary>Was ein Stück einer Linie besonders macht. Beides kann zusammentreffen.</summary>
[Flags]
public enum Stueckmerkmal : byte
{
    Keines = 0,
    /// <summary>Diese Felder hat er nie gesehen.</summary>
    Unbekannt = 1,
    /// <summary>Hier hatte der Strich eine Lücke, der Kletterer hat sie mit dem gefüllt, was er weiß (P333).</summary>
    Ergaenzt = 2,
}

/// <summary>Aufeinanderfolgende Glieder einer Linie mit demselben Merkmal, <paramref name="Von"/> und <paramref name="Bis"/> eingeschlossen.</summary>
public readonly record struct Linienstueck(int Von, int Bis, Stueckmerkmal Merkmal)
{
    public int Anzahl => Bis - Von + 1;
}

/// <summary>
/// Eine geplante Linie: eine Kette von Feldern, die aneinanderliegen, von unten nach oben in der Reihenfolge des Kletterns (S4.3, P136, P333).
/// Bekannte Route, gezeichnet oder selbst gefunden, alle Rechnungen am Berg behandeln sie gleich. Sie ändert sich nie, ein Umweg gibt eine neue Linie.
/// Was unbekannt ist, hängt an dem, der fragt, und an dem, was er seitdem gesehen hat. Deshalb steht es nicht in der Linie, sondern kommt aus seiner Karte (<see cref="Stuecke"/>).
/// <para>
/// Achtung, <c>Kern.Welt</c> hat auch ein <c>Linie</c>, das rohe Ergebnis der Wegsuche. Wer beide Namensräume benutzt, schreibt oben
/// <c>using Linie = MountainMaster.Kern.Linien.Linie;</c>.
/// </para>
/// </summary>
public sealed class Linie
{
    private readonly int[] _felder;
    private readonly bool[] _ergaenzt;
    private readonly Dictionary<int, int> _platz;

    /// <summary>Kennung der Route, sonst "linie|" und eine Nummer. Damit zählt die Bewegung auch, welche Haken dort stecken bleiben.</summary>
    public string Id { get; }
    public Linienart Art { get; }
    /// <summary>Die Route aus der Karte, der sie ganz folgt, sonst null.</summary>
    public Route? Route { get; }
    /// <summary>Wer sie gezeichnet oder gefunden hat (Nummer in der Kartei), -1 bei einer Route.</summary>
    public int Von { get; }

    public IReadOnlyList<int> Felder => _felder;
    public int Anzahl => _felder.Length;
    public int Start => _felder[0];
    public int Ziel => _felder[^1];

    private Linie(string id, Linienart art, int[] felder, bool[]? ergaenzt, Route? route, int von)
    {
        Id = id; Art = art; _felder = felder; _ergaenzt = ergaenzt ?? new bool[felder.Length]; Route = route; Von = von;
        _platz = new Dictionary<int, int>(felder.Length);
        for (int i = 0; i < felder.Length; i++) _platz.TryAdd(felder[i], i);
    }

    /// <summary>Eine bekannte Route, von unten nach oben.</summary>
    public static Linie Aus(Route route)
    {
        if (route.Felder.Length < 2) throw new ArgumentException("Diese Route hat keinen Verlauf: " + route.Id, nameof(route));
        return new Linie(route.Id, Linienart.Route, (int[])route.Felder.Clone(), null, route, -1);
    }

    /// <summary>Dieselbe Linie, an einzelnen Stellen ein Feld daneben, um eine erkannte Gefahr herum (EICHEN-I Punkt 10). Anzahl und Ziel bleiben, eine Route bleibt dieselbe Route.</summary>
    public Linie Versetzt(int[] felder)
    {
        if (felder.Length != _felder.Length) throw new ArgumentException("Gleich viele Felder", nameof(felder));
        return new Linie(Id, Art, (int[])felder.Clone(), _ergaenzt, Route, Von);
    }
    /// <summary>Aus dem Spielstand. Läuft die Route auf der Karte seit dem Speichern anders, passt der alte Umweg nicht mehr, dann gilt die Route, wie sie jetzt ist (WM-NACHFIX, 5B N1).</summary>
    internal Linie VersetztAusStand(JsonArray alt) { var v = alt.Select(x => x!.GetValue<int>()).ToArray(); return v.Length == _felder.Length && v[0] == Start && v[^1] == Ziel ? Versetzt(v) : this; }
    internal bool Verschoben => Route is not null && !_felder.AsSpan().SequenceEqual(Route.Felder);

    /// <summary>Eine neue Linie über diese Felder. Jedes muss Nachbar des vorigen sein oder sich von dort mit einem Pendel erreichen lassen (P346).</summary>
    /// <param name="ergaenzt">Je Feld, ob der Kletterer es in eine Lücke gesetzt hat. Ohne Angabe keines.</param>
    /// <param name="auchZurueck">Auch am hängenden Seil über ein Pendel zurück, für den Weg, den man auf dem Rückzug geht.</param>
    public static Linie Neu(Gelaende g, string id, Linienart art, IReadOnlyList<int> felder, IReadOnlyList<bool>? ergaenzt = null, int von = -1, bool auchZurueck = false)
    {
        if (art == Linienart.Route) throw new ArgumentException("Eine Route kommt aus der Karte", nameof(art));
        if (felder.Count < 2) throw new ArgumentException("Eine Linie braucht mindestens zwei Felder", nameof(felder));
        if (ergaenzt is not null && ergaenzt.Count != felder.Count) throw new ArgumentException("Je Feld eine Angabe", nameof(ergaenzt));
        for (int i = 0; i < felder.Count; i++)
        {
            if (felder[i] < 0 || felder[i] >= g.N) throw new ArgumentException($"Feld {felder[i]} gibt es hier nicht", nameof(felder));
            if (i > 0 && !g.SindNachbarn(felder[i - 1], felder[i]) && g.PendelVon(felder[i - 1], felder[i]) is null && !(auchZurueck && g.PendelVon(felder[i], felder[i - 1]) is not null)) throw new ArgumentException($"Feld {felder[i]} liegt nicht neben Feld {felder[i - 1]}", nameof(felder));
        }
        return new Linie(id, art, felder.ToArray(), ergaenzt?.ToArray(), null, von);
    }

    /// <summary>Das wievielte Glied dieses Feld ist (beim ersten Mal), -1 wenn die Linie dort nicht läuft.</summary>
    public int Platz(int feld) => _platz.GetValueOrDefault(feld, -1);
    public bool Ergaenzt(int glied) => _ergaenzt[glied];
    /// <summary>Die Felder ab einem Glied, etwa ab dem Feld, auf dem jemand gerade steht.</summary>
    public int[] Ab(int glied) => _felder[glied..];
    /// <summary>Die Felder von einem Glied zurück zum Einstieg, das ist der Rückweg auf derselben Linie.</summary>
    public int[] Zurueck(int glied) { var r = _felder[..(glied + 1)]; Array.Reverse(r); return r; }

    /// <summary>Die ganze Linie in Stücken, je Stück was es besonders macht für den, dem diese Karte gehört. Ohne Karte nur, was ergänzt ist.</summary>
    public IReadOnlyList<Linienstueck> Stuecke(EigeneKarte? karte = null)
    {
        var aus = new List<Linienstueck>();
        int ab = 0; var art = Merkmal(0, karte);
        for (int i = 1; i <= _felder.Length; i++)
        {
            var m = i < _felder.Length ? Merkmal(i, karte) : (Stueckmerkmal)255;
            if (m == art) continue;
            aus.Add(new Linienstueck(ab, i - 1, art));
            ab = i; art = m;
        }
        return aus;
    }
    private Stueckmerkmal Merkmal(int i, EigeneKarte? karte) => (karte is not null && karte.Grau(_felder[i]) ? Stueckmerkmal.Unbekannt : 0) | (_ergaenzt[i] ? Stueckmerkmal.Ergaenzt : 0);

    /// <summary>So viele Felder hat er nie gesehen.</summary>
    public int Unbekannte(EigeneKarte karte) { int n = 0; foreach (int f in _felder) if (karte.Grau(f)) n++; return n; }
    /// <summary>Anteil der Felder, die er nie gesehen hat, 0 bis 1 (P168: 5, 15 oder 30 % nimmt er hin).</summary>
    public double AnteilUnbekannt(EigeneKarte karte) => (double)Unbekannte(karte) / _felder.Length;

    /// <summary>Der Weg zum Klettern, eingeteilt in Stellen und Etappen. Bei einer Route gelten ihre eigenen Angaben zu Länge und Abseilen.</summary>
    public Weg Weg(Gelaende g, Bewegungsregeln regeln, bool abwaerts = false, Func<int, bool>? steht = null) =>
        Route is not null ? Bewegung.Weg.Auf(g, Route, regeln, abwaerts, steht, Verschoben ? _felder : null) : abwaerts && Pendelt(g) ? Bewegung.Weg.Ueber(g, _felder, regeln, steht, Id).Hinunter(Id) : Bewegung.Weg.Ueber(g, abwaerts ? Zurueck(_felder.Length - 1) : _felder, regeln, steht, Id);

    /// <summary>Kommt in dieser Linie ein Pendel vor?</summary>
    public bool Pendelt(Gelaende g) { if (Route is { Pendel.Length: > 0 }) return true; for (int i = 1; i < _felder.Length; i++) if (!g.SindNachbarn(_felder[i - 1], _felder[i])) return true; return false; }

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------------

    /// <summary>Von einer Route steht nur die Kennung da.</summary>
    public JsonObject Speichern()
    {
        if (Route is not null) return Verschoben ? new JsonObject { ["id"] = Id, ["versetzt"] = new JsonArray(_felder.Select(f => (JsonNode?)f).ToArray()) } : new JsonObject { ["id"] = Id };
        var o = new JsonObject { ["id"] = Id, ["art"] = (int)Art, ["von"] = Von, ["felder"] = new JsonArray(_felder.Select(f => (JsonNode?)f).ToArray()) };
        var e = Stuecke().Where(s => s.Merkmal != 0).SelectMany(s => new JsonNode?[] { s.Von, s.Bis }).ToArray();
        if (e.Length > 0) o["ergaenzt"] = new JsonArray(e);
        return o;
    }

    public static Linie Laden(JsonObject o, Gelaende g)
    {
        string id = o["id"]!.GetValue<string>();
        if (o["felder"] is not JsonArray f) { var route = Aus(g.Route(id) ?? throw new InvalidDataException("Route " + id)); return o["versetzt"] is JsonArray v ? route.VersetztAusStand(v) : route; }
        var felder = f.Select(x => x!.GetValue<int>()).ToArray();
        var ergaenzt = new bool[felder.Length];
        if (o["ergaenzt"] is JsonArray e) for (int k = 0; k + 1 < e.Count; k += 2) for (int i = e[k]!.GetValue<int>(); i <= e[k + 1]!.GetValue<int>(); i++) ergaenzt[i] = true;
        return Neu(g, id, (Linienart)o["art"]!.GetValue<int>(), felder, ergaenzt, o["von"]!.GetValue<int>());
    }
}
