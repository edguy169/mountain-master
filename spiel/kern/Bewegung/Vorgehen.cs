using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Wie eine Seilschaft eine Stelle angeht. Das entscheidet S4, oder der Spieler.</summary>
public sealed record Vorgehen
{
    public Seilart Seil { get; init; } = Seilart.Gesichert;
    public Gangart Gangart { get; init; } = Gangart.Normal;
    /// <summary>Hinunter statt hinauf. Abgeklettert wird ab Wert 3, der Schwächere geht zuerst.</summary>
    public bool Abwaerts { get; init; }
    /// <summary>Mit Haken und Trittleitern statt frei.</summary>
    public bool MitHaken { get; init; }
    /// <summary>Der Vordere zieht den Zweiten, das gibt ihm einen Punkt.</summary>
    public bool Ziehen { get; init; }
    /// <summary>Säcke nachziehen statt tragen, wenn ein Nachzugsystem da ist.</summary>
    public bool Nachziehen { get; init; }
    /// <summary>Am Fixseil, wenn an der ganzen Stelle eins hängt.</summary>
    public bool AmFixseil { get; init; }
    /// <summary>Beim Klettern gleich Fixseile legen. Zwei gehen vorn, alle anderen tragen nach.</summary>
    public bool FixseilLegen { get; init; }
    /// <summary>Wie sie durch einen Lawinenhang gehen. Mit Abstand warten sie, bis alle 50 m auseinander sind, einzeln ist immer nur einer im Hang. Beides dauert länger, dafür erwischt es weniger (P101, LAWINEN L5).</summary>
    public Abstand Abstand { get; init; }
    /// <summary>Niemand war hier je, mit Haken dauert es doppelt so lang.</summary>
    public bool NeueLinie { get; init; }
    /// <summary>Wer vorsteigt, Platz in der Seilschaft. Ohne Angabe der Beste an dieser Stelle.</summary>
    public int? Vorn { get; init; }
    /// <summary>Alte Bohrhaken durch neue ersetzen, dafür braucht man Bohrzeug. Sonst hängt man die alten ein.</summary>
    public bool NeuBohren { get; init; }
    /// <summary>
    /// So viele Stunden haben sie an dieser Stelle noch, bevor sie schlafen müssen. Klettern sie mit Haken und werden nicht fertig, hängen sie im Seil und machen später dort weiter (<see cref="Ausgang.Teilweise"/>).
    /// </summary>
    public double? HoechstensStunden { get; init; }
    /// <summary>So schwer kommt dem Vorsteiger die Stelle vor, als Summe. Wer sich irrt, sichert zu wenig (P124). Ohne Angabe schätzt er richtig.</summary>
    public double? Gefuehlt { get; init; }
}

/// <summary>Warum etwas nicht geht.</summary>
public enum Hindernis : byte { Keins, KannNichtMehr, NichtVorsichtig, KeinSeil, KeineSicherung, KeineHaken, KeinFixseil, NichtGutGenug, ZuVielLast, Abseilen }

/// <summary>Was einer in einer Stelle tut und wie es für ihn steht.</summary>
/// <param name="Wuerfelt">Muss er die Stelle selbst schaffen? Der Zweite an Steigklemmen und alle am Fixseil müssen es nicht.</param>
/// <param name="Klappt">Chance bei einem Versuch.</param>
/// <param name="Sturz">Chance auf einen Sturz bei einem Versuch, der nicht klappt.</param>
/// <param name="Griff">Chance, dass unterwegs ein Griff ausbricht oder ein Fuß abrutscht und er sich nicht hält.</param>
/// <param name="Ausgang">Wie ein Sturz ausgeht.</param>
/// <param name="Mit">Fällt bei einem Absturz die ganze Seilschaft?</param>
public sealed record Kletterplan(Geher Wer, bool Vorn, bool Wuerfelt, Punktstand Punkte, double Klappt, double Sturz, double Griff, Sturzausgang Ausgang, bool Mit, double LastAnteil)
{
    /// <summary>Der Teil von <see cref="Griff"/>, bei dem er ausrutscht (Merkliste 38).</summary>
    public double Rutscht { get; init; }
}

/// <summary>Ein Versuch an einer Stelle, fertig durchgerechnet und noch nicht gewürfelt. Fragen und Würfeln gehen vom selben Plan aus, deshalb passen Chance und Ergebnis immer zusammen.</summary>
/// <param name="Stunden">So lange dauert es, wenn es klappt.</param>
/// <param name="HakenVerbraucht">So viele Haken bleiben stecken, die Bohrhaken mitgezählt.</param>
/// <param name="NurSicherung">Davon die auf Strecken, die man frei klettert.</param>
/// <param name="GriffGehalten">Chance, dass einem unterwegs ein Griff ausbricht und er sich hält.</param>
/// <param name="Sichert">Was der Vorsteiger zwischen sich und den Stand legt, null wenn er nicht so gesichert wird.</param>
public sealed record Versuchsplan(Hindernis Hindernis, double Stunden, IReadOnlyList<Kletterplan> Leute, double HakenVerbraucht, double Bohrhaken = 0, double NurSicherung = 0, double GriffGehalten = 0, Zwischensicherung? Sichert = null)
{
    public bool Geht => Hindernis == Hindernis.Keins;
    /// <summary>So lange dauert ein Versuch, der nicht klappt, wenn dafür eine eigene Zeit gilt (Pendeln), sonst null.</summary>
    public double? FehlStunden { get; init; }
    /// <summary>Stunden fürs Ablassen vor dem ersten Versuch beim Pendeln. In <see cref="Stunden"/> sind sie schon dabei.</summary>
    public double Ablassen { get; init; }
    /// <summary>Chance je Kletterer, dass unterwegs ein Fuß oder eine Hand abrutscht und nichts Schlimmes daraus wird: Am Seil kostet es Zeit und Kraft, ohne Seil hat er sich gehalten.</summary>
    public double RutschtGehalten { get; init; }
    /// <summary>So viele Stunden davon stecken im Mittel in <see cref="Stunden"/>.</summary>
    public double RutschtStunden { get; init; }
    internal static Versuchsplan Nein(Hindernis h) => new(h, 0, Array.Empty<Kletterplan>(), 0);
}

/// <summary>Was von einem Versuch zum nächsten bleibt, solange die Seilschaft an derselben Stelle ist.</summary>
public sealed class Stellenlauf
{
    /// <summary>Wer schon oben ist.</summary>
    internal HashSet<Geher> Oben { get; } = new();
    public bool IstOben(Geher g) => Oben.Contains(g);
    /// <summary>Haben sie die leichteste Linie verfehlt? Dann ist die Stelle einen Punkt schwerer. null heißt, noch nicht gewürfelt.</summary>
    public bool? Verfehlt { get; set; }
    public int Versuche { get; internal set; }
    /// <summary>So viel der Stelle ist schon geschafft, 0 bis 1. Nur mit Haken bleibt der Fortschritt über Nacht, denn dort können sie im Seil hängen.</summary>
    public double Fortschritt { get; internal set; }
    /// <summary>So viele Höhenmeter liegt die Stelle über dem letzten Platz, an dem man stehen bleibt. Zählt nur ohne Seil.</summary>
    public double UeberBoden { get; init; } = 1000;
    internal static Stellenlauf Mit(Stellenlauf? l, bool verfehlt)
    {
        var n = new Stellenlauf { UeberBoden = l?.UeberBoden ?? 1000, Verfehlt = verfehlt, Versuche = l?.Versuche ?? 0, Fortschritt = l?.Fortschritt ?? 0 };
        if (l is not null) n.Oben.UnionWith(l.Oben);
        return n;
    }
}

public enum Ausgang : byte
{
    Geschafft,
    /// <summary>Es klappte nicht, sie stehen noch da, wo sie waren.</summary>
    Fehlversuch,
    /// <summary>Einer ist gestürzt.</summary>
    Sturz,
    /// <summary>Eine Gefahr hat sie aufgehalten: jemand ist schwer verletzt, tot, verschüttet oder in einer Spalte.</summary>
    Unfall,
    NichtMoeglich,
    /// <summary>Die Zeit reichte nicht für die ganze Stelle. Sie hängen mittendrin im Seil, der Fortschritt bleibt.</summary>
    Teilweise,
}

/// <summary>Was bei einer Stelle herauskam. Zu jedem, der dabei war, gibt es ein Stück.</summary>
public sealed record Ergebnis(Ausgang Ausgang, Hindernis Hindernis, double Stunden, IReadOnlyList<Stueck> Stuecke)
{
    /// <summary>Wer gescheitert oder gestürzt ist.</summary>
    public Geher? Wer { get; init; }
    /// <summary>Haken, die stecken blieben oder verloren gingen.</summary>
    public double Haken { get; init; }
    /// <summary>Beim Abseilen ließ sich das Seil nicht abziehen. Dann klettert man noch einmal hinauf oder schneidet es ab und hat nur noch das halbe Seil (P125). Das entscheidet S4.</summary>
    public bool SeilKlemmt { get; init; }
    /// <summary>Verbrauchte Stücke Fixseil.</summary>
    public int FixseilStuecke { get; init; }
    /// <summary>Wer vorstieg, null wenn sie nicht einer nach dem anderen klettern.</summary>
    public int? Vorn { get; init; }
    /// <summary>So viele Bohrhaken haben sie gesetzt, im Mittel gerechnet.</summary>
    public double Bohrhaken { get; init; }
    /// <summary>Kam dabei eine Lawine auf sie herunter: was für eine und wen sie erfasste.</summary>
    public Lawinenhergang? Lawine { get; init; }
    /// <summary>Wem ein Griff ausbrach, ohne dass er stürzte (P71).</summary>
    public IReadOnlyList<int> Griffe { get; init; } = Array.Empty<int>();
    /// <summary>Wem ein Fuß oder eine Hand abrutschte, ohne dass er stürzte (Merkliste 38).</summary>
    public IReadOnlyList<int> Ausgerutscht { get; init; } = Array.Empty<int>();
}

/// <summary>Was jemandem an einer Stelle droht, als Chance und ohne Wurf. Jede Zahl heißt schwer verletzt oder tot, so zählt es beim Entscheiden (P170).</summary>
public readonly record struct Bedrohung(double Sturz, double Stein, double Lawine, double Serac, double Spalte, double Wechte, double Fixseil, double Blitz, double Tot)
{
    /// <summary>Alles zusammen.</summary>
    public double Schlimm => 1 - (1 - Sturz) * (1 - Stein) * (1 - Lawine) * (1 - Serac) * (1 - Spalte) * (1 - Wechte) * (1 - Fixseil) * (1 - Blitz);
    /// <summary>Die eine oder mit Chance v die andere Aussicht.</summary>
    internal Bedrohung Gemischt(Bedrohung b, double v)
    {
        double M(double x, double y) => (1 - v) * x + v * y;
        return new(M(Sturz, b.Sturz), M(Stein, b.Stein), M(Lawine, b.Lawine), M(Serac, b.Serac), M(Spalte, b.Spalte), M(Wechte, b.Wechte), M(Fixseil, b.Fixseil), M(Blitz, b.Blitz), M(Tot, b.Tot));
    }
    /// <summary>Zwei Stellen hintereinander.</summary>
    public Bedrohung Dann(Bedrohung b)
    {
        static double U(double x, double y) => 1 - (1 - x) * (1 - y);
        return new(U(Sturz, b.Sturz), U(Stein, b.Stein), U(Lawine, b.Lawine), U(Serac, b.Serac), U(Spalte, b.Spalte), U(Wechte, b.Wechte), U(Fixseil, b.Fixseil), U(Blitz, b.Blitz), U(Tot, b.Tot));
    }
}

/// <summary>Die Aussicht an einer Stelle für eine Seilschaft.</summary>
/// <param name="Stunden">Im Mittel, samt Fehlversuchen.</param>
/// <param name="Klappt">Chance beim nächsten Versuch.</param>
/// <param name="AmEnde">Chance nach so vielen Versuchen, wie man höchstens macht.</param>
/// <param name="JeKletterer">Was jedem droht, in der Reihenfolge der Seilschaft.</param>
public sealed record Aussicht(Hindernis Hindernis, double Stunden, double Klappt, double AmEnde, double Fehlversuche, IReadOnlyList<Bedrohung> JeKletterer)
{
    internal static Aussicht Nein(Hindernis h) => new(h, 0, 0, 0, 0, Array.Empty<Bedrohung>());
}
