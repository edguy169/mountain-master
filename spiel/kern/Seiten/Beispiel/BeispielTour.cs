namespace MountainMaster.Kern.Seiten.Beispiel;

/// <summary>Was auf der Tour schon passiert ist. Steht so im Spielstand.</summary>
public sealed class Tourstand
{
    public bool Laeuft { get; set; }
}

public sealed partial class Beispielwerte
{
    private Tourstand _t = new();
    public bool TourLaeuft => _t.Laeuft;

    private Person ProfilPerson(out int jahr) { jahr = _z.Jahr; return Gezeigt.Leute.ElementAtOrDefault(_z.ProfilNummer) ?? _z.Teams[0].Leute[0]; }
}
