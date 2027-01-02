using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Alle vorhandenen Regeln des Kerns, mit denen ein Abenteuer rechnet. Es sind dieselben wie am Berg (P46), hier steht nur, woher sie kommen.</summary>
public sealed class Abenteuerumfeld
{
    public required Abenteuerregeln R { get; init; }
    public required Koerperregeln K { get; init; }
    public required Gemuetsregeln G { get; init; }
    public required Entscheidung E { get; init; }
    public required Leiterregeln L { get; init; }
    public required Bewegungsregeln Bw { get; init; }
    public required Gefahrenregeln Gefahr { get; init; }
    public required Wissensregeln Wissen { get; init; }
    public required Lagerregeln Lager { get; init; }
    public required Lagerplaner Planer { get; init; }
    public required Notfallregeln Not { get; init; }
    public required Ausruestung Markt { get; init; }
    public required Func<double, double> MutMachen { get; init; }
    /// <summary>Kilo der Funkstation und wie hoch ein Hubschrauber holt, nach dem Jahr.</summary>
    public required Func<int, double> FunkKg { get; init; }
    private Treffer? _treffer; private Spaltenbergung? _bergung; public Treffer Treffer => _treffer ??= new(Gefahr); public Spaltenbergung Bergung => _bergung ??= new(Gefahr, Bw);

    // ---- Wie oft es stürmt -----------------------------------------------------------------------------------------------------------------------------
    private readonly Dictionary<(string, int), double> _klima = new(); private Wetter? _frueher; private readonly System.Text.Json.JsonElement _wetterdaten;
    public Abenteuerumfeld(System.Text.Json.JsonElement wetter) { _wetterdaten = wetter; }
    /// <summary>Anteil der Tage in diesem Monat, an denen man wegen Sturm liegen bleibt. So viel weiß jeder, der sich vorher erkundigt. ANNAHME: Gezählt wird in einer anderen Welt mit demselben Klima, das echte Wetter verrät es nicht.</summary>
    public double Sturmanteil(string zone, int monat)
    {
        if (_klima.TryGetValue((zone, monat), out double x)) return x; _frueher ??= new Wetter(_wetterdaten, 19630101); int n = 0, s = 0;
        for (int j = 0; j < R.KlimaJahre; j++) for (var t = new DateOnly(1963 + j, monat, 1); t.Month == monat; t = t.AddDays(1)) { n++; if (_frueher.PhaseAn(zone, t, 1).Art == Phase.Sturm) s++; } return _klima[(zone, monat)] = (double)s / n;
    }
    private readonly Dictionary<(string, int, int), double> _windmal = new();
    /// <summary>So viel länger sind sie in diesem Monat auf dieser Höhe im Mittel wegen Gegenwind unterwegs, ohne die Sturmtage, an denen sie liegen bleiben (WETTER Punkt 1). Wie bei <see cref="Sturmanteil"/> aus einer anderen Welt mit demselben Klima.</summary>
    public double WindMal(string zone, double hoehe, int monat)
    {
        int h = (int)Math.Round(hoehe / 500); if (_windmal.TryGetValue((zone, h, monat), out double x)) return x; _frueher ??= new Wetter(_wetterdaten, 19630101); int n = 0; double s = 0;
        for (int j = 0; j < R.KlimaJahre; j++) for (var t = new DateOnly(1963 + j, monat, 1); t.Month == monat; t = t.AddDays(1)) { if (_frueher.PhaseAn(zone, t, 1).Art == Phase.Sturm) continue; var w = _frueher.Schritt(zone, h * 500, t, 1).Wind; if (w >= Windstufe.Sturm) continue; n++; s += Bw.WindGehen(w); } return _windmal[(zone, h, monat)] = n == 0 ? 1 : s / n;
    }
}

/// <summary>Das Wetter eines Tages, wie es die Gruppe erlebt: Nacht, Tag und Abend.</summary>
public sealed class Tageswetter
{
    public required DateOnly Tag { get; init; } public required double Hoehe { get; init; } public required Wetterschritt[] Schritte { get; init; } public required Umgebung[] Luft { get; init; } public required Phase Phase { get; init; }
    /// <summary>Es ist Nacht am Tag, wie im Polarwinter.</summary>
    public required bool Dunkel { get; init; }
    /// <summary>Das Wetter am Tag, von 8 bis 16 Uhr.</summary>
    public Wetterschritt Tags => Schritte[1];
    /// <summary>Sturmtage sitzt man aus (Auftrag S8.1). Es zählt, was tagsüber ist, wie beim Anmarsch (P171), oder Wind ab der Stufe Sturm.</summary>
    public bool Sturm => !NurRegen && (Phase == Phase.Sturm || Tags.Wind >= Windstufe.Sturm);
    /// <summary>Im Dschungel ist Sturm nur Regen, unter den Bäumen geht man weiter (Frage 13).</summary>
    public bool NurRegen { get; init; }
    /// <summary>Der Wind, der am Zelt ankommt.</summary>
    public Windstufe WindAmZelt => (Windstufe)Math.Min(NurRegen ? (int)Windstufe.Kraeftig : 99, Math.Max((int)Schritte[1].Wind, (int)Schritte[2].Wind));
    public bool SchlechteSicht => Dunkel || (NurRegen ? Tags.Nebel : Tags.SchlechteSicht);
    public double GradMax => Tags.Grad;
    public Bergwetter Grob => Sturm ? Bergwetter.Sturm : Tags.RegenMm + Tags.SchneeCm > 0 ? Tags.Wind >= Windstufe.Kraeftig ? Bergwetter.WindSchnee : Bergwetter.Schnee : Tags.Nebel ? Bergwetter.Nebel : Tags.Wind >= Windstufe.Kraeftig ? Bergwetter.Wind : Bergwetter.Gut;
}

/// <summary>Schlägt das Wetter der Welt nach und merkt sich die letzten Tage.</summary>
public sealed class Abenteuerwetter
{
    public Wetter W { get; } public string Zone { get; } private readonly Dictionary<(int, int, bool), Tageswetter> _da = new(); private static readonly double[] Uhr = { 4, 12, 20 };
    public Abenteuerwetter(Wetter w, string zone) { W = w; Zone = zone; }
    public Tageswetter Am(DateOnly tag, double hoehe, bool dschungel = false)
    {
        int h = (int)Math.Round(hoehe / 100); if (_da.TryGetValue((tag.DayNumber, h, dschungel), out var t)) return t; if (_da.Count > 32) _da.Clear(); var s = W.Tag(Zone, h * 100, tag);
        return _da[(tag.DayNumber, h, dschungel)] = new() { NurRegen = dschungel, Tag = tag, Hoehe = h * 100, Schritte = s, Luft = s.Select((x, i) => Umgebung.Von(W, x, Zone, h * 100, tag, Uhr[i])).ToArray(), Phase = W.PhaseAn(Zone, tag, 1).Art, Dunkel = W.Dunkel(Zone, tag, 12) };
    }
}
