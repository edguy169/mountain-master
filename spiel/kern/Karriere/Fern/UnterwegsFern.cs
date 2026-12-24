namespace MountainMaster.Kern.Bewegung;

public sealed partial class Unterwegs
{
    /// <summary>Wie <see cref="VerfehltChance"/>, wenn die beste Orientierung schon bekannt ist (WM-E).</summary>
    internal double VerfehltBei(double orientierung, bool dunkel, Gangart gang)
    {
        double o = orientierung - 5; return Math.Min(1, _verfehlt * Math.Pow(o < 0 ? _verfehltWeniger : _verfehltMehr, Math.Abs(o)) * (dunkel ? _verfehltNacht : 1) * (gang == Gangart.Schnell ? _verfehltSchnell : 1));
    }
}
