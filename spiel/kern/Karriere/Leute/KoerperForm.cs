namespace MountainMaster.Kern;

// Was der Körper aus der Welt mitbringt (WM1.3). Bis der Abzug am Berg es mitzählt (WM_ANFRAGEN), steht es hier nur bereit.
public sealed partial class Koerper
{
    /// <summary>So viele Punkte fehlen ihm durch fehlende Form in Fels, Eis, Ausdauer und Kraft (P62), null bei voller Form.</summary>
    public double[]? FormFehlt { get; internal set; }
}
