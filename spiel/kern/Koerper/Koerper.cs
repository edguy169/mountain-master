namespace MountainMaster.Kern;

/// <summary>
/// Der Körper eines Kletterers, nur der Stand von jetzt (P63 bis P65, P322). Alles am Berg fragt hier, wie viel schlechter und langsamer jemand gerade ist.
/// Verändert wird er nur von den Regeln in spiel/kern/Koerper.
/// </summary>
public sealed partial class Koerper
{
    /// <summary>Wem er gehört. Die gelernten Werte stehen dort und ändern sich hier nie.</summary>
    public Kletterer Wer { get; }

    /// <summary>Kondition im Moment, 0 bis <see cref="Obergrenze"/>.</summary>
    public double Energie { get; internal set; } = 100;
    /// <summary>So voll kann die Energie noch werden. Sinkt durch die Auszehrung (P60), nie unter 30.</summary>
    public double Obergrenze { get; internal set; } = 100;
    /// <summary>Reserve für den Kopf, 0 bis 100.</summary>
    public double Verfassung { get; internal set; } = 100;

    /// <summary>Fehlende Tagesrationen.</summary>
    public double Hunger { get; internal set; }
    /// <summary>Tage ohne Wasser.</summary>
    public double Durst { get; internal set; }

    /// <summary>Unterkühlung von 0 bis 100 (P63).</summary>
    public double Unterkuehlung { get; internal set; }
    /// <summary>Frostpunkte der Füße (P63).</summary>
    public double FrostFuesse { get; internal set; }
    /// <summary>Frostpunkte der Hände (P63).</summary>
    public double FrostHaende { get; internal set; }

    /// <summary>Auf diese Höhe ist er angepasst, in Metern (P64).</summary>
    public double Anpassung { get; internal set; } = 2500;
    /// <summary>Höhenkrankheit von 0 bis 100 (P64).</summary>
    public double Hoehenkrankheit { get; internal set; }

    /// <summary>Atmet er gerade aus der Flasche?</summary>
    public bool Flasche { get; set; }
    public bool Tot { get; internal set; }

    public Koerper(Kletterer wer) => Wer = wer;
}
