using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>Woher ein Team kommt.</summary>
public enum Teamart : byte
{
    Spieler,
    /// <summary>Freizeitleute, die es nur für diese Tour gibt.</summary>
    Hobby,
    /// <summary>Vom Spieler auf der Seite Team dazu angelegt (P328).</summary>
    Eigen,
}

/// <summary>Was ein Team hinter sich gebracht hat, wenn es nur in ganzen Etappen gerechnet wird (P93).</summary>
public enum Etappenausgang : byte { Geschafft, Umgekehrt, Biwak, Verletzt, Tot, BrauchtHilfe, Gipfel, Zurueck }
public sealed record Etappenergebnis(DateTime Wann, int Feld, Etappenausgang Was, int[] Leute);

/// <summary>Etwas ist heruntergekommen oder jemand eingebrochen. Davor kann man andere warnen (P167).</summary>
public sealed record Gefahrenstelle(DateTime Wann, int[] Felder, Abgang Was);

/// <summary>
/// Ein Team am Berg. Alle klettern mit denselben Regeln, jedes hat seine eigene Tour (P93). Ein Team mit Lagern hat stattdessen eine Expedition, die von Lager zu Lager gerechnet wird (P117).
/// </summary>
public sealed class Team
{
    public int Nr { get; internal init; }
    public Teamart Art { get; internal init; }
    public Bergtour? Tour { get; internal init; }
    public Expedition? Expedition { get; internal init; }
    internal Expeditionskarte? Karte; internal Linien.Linie? Linie;
    /// <summary>Kennung des Bergs und der Route.</summary>
    public required string Ziel { get; init; }
    public required string Route { get; init; }
    public Zielart Will { get; init; }
    /// <summary>Weit weg vom Spieler wird in ganzen Etappen gerechnet.</summary>
    public bool Fern { get; internal set; }
    /// <summary>Was in der Ferne herauskam, mit Datum.</summary>
    public List<Etappenergebnis> Ergebnisse { get; } = new();
    public List<Gefahrenstelle> Gefahren { get; } = new();
    /// <summary>Tage, die es höchstens noch hat. Wer am wenigsten hat, geht zuerst (P180).</summary>
    public double TageUebrig { get; init; } = 1;

    public IEnumerable<Mitglied> Leute => Tour is not null ? Tour.Gruppen.SelectMany(g => g.Leute) : Expedition!.Leute.Select(l => l.M);
    public bool AmBerg => Tour is not null ? !Tour.Fertig : Expedition!.Stand == Expeditionsstand.Laeuft;
    /// <summary>Wer für das Team spricht: der Leiter, der Führer oder wer am besten führt.</summary>
    public Mitglied Sprecher(Berggruppe? g = null)
    {
        if (Expedition is { } x) return x.Chef.M; g ??= Tour!.Gruppen.FirstOrDefault(y => y.Lebende.Any()) ?? Tour!.Gruppen[0];
        if (g.Fuehrer is { Lebt: true } f) return f; Mitglied? b = null; foreach (var l in g.Leute) if (l.Lebt && (b is null || l.Wer[Faehigkeit.Fuehrung] > b.Wer[Faehigkeit.Fuehrung])) b = l; return b ?? g.Leute[0];
    }
}

/// <summary>Zwei Gruppen gehen eine Weile zusammen (P170, P285). Lose hat jede ihren eigenen Führer und teilt Spur, Seile und Wissen. Fest gehen sie an einem Seil, dann sind alle in <see cref="A"/>.</summary>
public sealed class Verbund
{
    public required Team TeamA { get; init; } public required Berggruppe A { get; init; }
    public required Team TeamB { get; init; } public required Berggruppe B { get; init; }
    public bool Fest { get; init; }
    /// <summary>Wer aus B gerade bei A mitgeht.</summary>
    internal List<Mitglied> Gaeste { get; init; } = new();
    internal int Stuecke, Gipfel, Vorfaelle, Rasten;       // ab hier gehört, was A aufschreibt, auch zu B
}

/// <summary>Jemand in Not und was man von ihm weiß (P116, P178).</summary>
public enum Notart : byte
{
    /// <summary>Es geht um Minuten, nur wer direkt dabei ist.</summary>
    Verschuettet,
    /// <summary>In der Spalte oder schwer verletzt, es geht um Stunden.</summary>
    Verletzt,
    /// <summary>Oben festgesessen oder vermisst, es geht um Tage.</summary>
    Festgesessen,
}

public enum Hoert : byte { Nichts, Dabei, Rufweite, Sicht, Funk }

/// <param name="Stunden">So lange brauchen sie bis zu ihm.</param>
/// <param name="Wer">Wer von ihnen gehen will.</param>
/// <param name="Aussicht">Ob man noch etwas ausrichten kann.</param>
public sealed record Helfer(Team Team, Berggruppe Gruppe, double Stunden, Hoert Woher, IReadOnlyList<Mitglied> Wer, HilfeAussicht Aussicht, Weg Weg);

/// <summary>Ein Notfall in einem Team. S4c rechnet die Rettung, hier steht, wen es dafür gibt.</summary>
public sealed record Notfall(Team Team, Berggruppe Gruppe, int Wer, Notart Art, int Feld, DateTime Wann);

/// <summary>Andere Teams als Helfer. Das ist die Stelle, an der der Notfall (S4c) sie fragt.</summary>
public interface IAndereHelfer
{
    /// <summary>Notfälle, um die sich noch niemand gekümmert hat.</summary>
    IReadOnlyList<Notfall> Offen { get; }
    /// <summary>Wer rechtzeitig da sein kann, es mitbekommt und helfen will, die Schnellsten zuerst.</summary>
    IReadOnlyList<Helfer> WerHilft(Notfall n);
    /// <summary>Sie geben ihren Plan auf und gehen zu ihm. Danach stehen sie bei ihm, und die Uhr dieser Leute ist so weit wie ihr Weg.</summary>
    Berggruppe Schicke(Helfer h);
    /// <summary>Wer geholfen hat, steigt von dort ab.</summary>
    void GehtHeim(Team team, Berggruppe gruppe);
    /// <summary>Der Notfall ist vorbei, so oder so.</summary>
    void Erledigt(Notfall n);
}
