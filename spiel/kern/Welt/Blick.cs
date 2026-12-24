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
    public bool Hat(Zug z) => (Zuege & z) != 0;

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
