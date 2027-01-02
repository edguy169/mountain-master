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
public enum Etappenausgang : byte { Geschafft, Umgekehrt, Biwak, Verletzt, Tot, InNot, Gipfel, Zurueck }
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
    /// <summary>Wer spricht, solange alle bei einem anderen Team mitgehen.</summary>
    internal Mitglied? Vertreter;
    /// <summary>Wer für das Team spricht: der Leiter, der Führer oder wer am besten führt.</summary>
    public Mitglied Sprecher(Berggruppe? g = null)
    {
        if (Expedition is { } x) return x.Chef.M; g ??= Tour!.Gruppen.FirstOrDefault(y => y.Lebende.Any()) ?? (Vertreter is null ? Tour!.Gruppen.First(y => y.Leute.Count > 0) : null); if (g is null) return Vertreter!;
        if (g.Fuehrer is { Lebt: true } f) return f; Mitglied? b = null; foreach (var l in g.Leute) if (l.Lebt && (b is null || l.Wer[Faehigkeit.Fuehrung] > b.Wer[Faehigkeit.Fuehrung])) b = l; return b ?? g.Leute[0];
    }
}

/// <summary>Vorbei: Die vordere Gruppe lässt ihn an der Engstelle vorbei, er kann auch dahinter bleiben. Vorlassen: Hinter ihm kommen Schnellere, er kann sie durchlassen. Bei beiden heißt <c>Seil</c>, was ohne ihn geschähe. Steine: Er hat Steine losgetreten, und sie haben jemanden getroffen. Gibt er es zu? Auch hier heißt <c>Seil</c>, was seine Figur von sich aus täte (P130, P297).</summary>
public enum Teamfragenart : byte { Zusammen, Helfen, Vorbei, Vorlassen, Steine }
/// <summary>Die anderen wollen etwas vom Kletterer des Spielers, und der entscheidet selbst: mit ihnen weitergehen (P285) oder jemandem helfen, der in Not ist (P116).</summary>
/// <param name="Seil">Zusammen gehen heißt hier an einem Seil, sonst nur in Rufweite.</param>
/// <param name="Opfer">Wer Hilfe braucht, 0 wenn es nicht darum geht.</param>
/// <param name="Da">Wann sie bei ihm wären.</param>
public sealed record Teamfrage(Teamfragenart Art, Berggruppe Gruppe, Team Andere, Berggruppe Ihre, bool Seil = false, int Opfer = 0, DateTime Da = default, double Kraft = 0);

/// <summary>Zwei Gruppen gehen eine Weile zusammen (P170, P285). Lose hat jede ihren eigenen Führer und teilt Spur, Seile und Wissen. Fest gehen sie an einem Seil, dann sind alle in <see cref="A"/>.</summary>
public sealed class Verbund
{
    public required Team TeamA { get; init; } public required Berggruppe A { get; init; }
    public required Team TeamB { get; init; } public required Berggruppe B { get; init; }
    public bool Fest { get; init; }
    /// <summary>Sie helfen bei einem Notfall (P116). Ab dann sind sie da, null sobald sie angekommen sind.</summary>
    public bool Hilft { get; init; } public DateTime? KommtUm { get; internal set; }
    /// <summary>Wer aus B gerade bei A mitgeht.</summary>
    internal List<Mitglied> Gaeste { get; init; } = new();
    /// <summary>Gehen sie nur lose zusammen: An dieser Stelle haben sie zuletzt überlegt, ob ein gemeinsames Seil besser ist. Sind sie sich darüber einig geworden, fragen sie nicht noch einmal.</summary>
    internal int GeprueftAn = -1; internal bool Geklaert;
    internal int Stuecke, Gipfel, Vorfaelle, Rasten;       // ab hier gehört, was A aufschreibt, auch zu B
}
