namespace MountainMaster.Kern.Welt;

/// <summary>Eigenschaften, die beim Lesen der eigenen Karte zählen (P168, P179, P221).</summary>
[Flags]
public enum Zug { Keiner = 0, Vorsichtig = 1, Waghalsig = 2, Abenteuerlustig = 4, Pessimistisch = 8, Optimistisch = 16 }

/// <summary>Wie sehr jemand nebenbei nach neuen Linien schaut (P219).</summary>
public enum Neugier { Andere, MagNeueRouten, Sucher }

/// <summary>
/// Wer auf die Karte schaut, nur das, was dafür zählt: Können, Orientierung, Risikoeinschätzung und ein paar Eigenschaften.
/// So hängt die Welt nicht am Aufbau der Kletterer und umgekehrt.
/// </summary>
public readonly record struct Blick(double Fels = 5, double Eis = 5, double Orientierung = 5, double Risiko = 5, Zug Zuege = Zug.Keiner, Neugier Neugier = Neugier.Andere)
{
    public Blick() : this(5) { }
    /// <summary>Was er auf leichten Stellen noch kann, unter <see cref="SteilAb"/>. Dort zählen Alter und verlorene Finger nicht (§ 10.6).</summary>
    public double FelsLeicht { get; init; } = Fels;
    public double EisLeicht { get; init; } = Eis;
    public double SteilAb { get; init; }
    /// <summary>Sein Können für eine Stelle, die ihm so schwer vorkommt.</summary>
    public double Fuer(bool eis, double schwer) => schwer < SteilAb ? eis ? EisLeicht : FelsLeicht : eis ? Eis : Fels;
    public bool Hat(Zug z) => (Zuege & z) != 0;

    /// <summary>Wer älter wird, sieht eine Wand mit dem, was er dort noch kann.</summary>
    public Blick MitAlter(Kletterer k, Koerperregeln regeln, DateOnly tag) => this with { Fels = regeln.MitAlter(k, Faehigkeit.Fels, tag), Eis = regeln.MitAlter(k, Faehigkeit.Eis, tag), SteilAb = regeln.SteilAb };
    public Blick MitAlter(Koerper k) => this with { Fels = k.MitAlter(Faehigkeit.Fels), Eis = k.MitAlter(Faehigkeit.Eis), SteilAb = k.Regeln.SteilAb };

    public static Blick Von(Kletterer k, Eigenschaften alle)
    {
        bool Hat(string code) => alle.Finde(code) is { } e && k.Hat(e);
        var z = Zug.Keiner;
        if (Hat("CAUTIOUS")) z |= Zug.Vorsichtig;
        if (Hat("RECKLESS")) z |= Zug.Waghalsig;
        if (Hat("ADVENTUROUS")) z |= Zug.Abenteuerlustig;
        if (Hat("PESSIMISTIC")) z |= Zug.Pessimistisch;
        if (Hat("OPTIMISTIC")) z |= Zug.Optimistisch;
        var n = !Hat("NEW_ROUTES") ? Neugier.Andere : Hat("ADVENTUROUS") || Hat("VISIONARY") ? Neugier.Sucher : Neugier.MagNeueRouten;
        return new Blick(k[Faehigkeit.Fels], k[Faehigkeit.Eis], k[Faehigkeit.Orientierung], k[Faehigkeit.Risiko], z, n);
    }
}
