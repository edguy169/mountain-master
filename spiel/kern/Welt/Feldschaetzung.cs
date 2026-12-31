namespace MountainMaster.Kern.Welt;

/// <summary>
/// Was man einem Feld aus der Ferne ansieht (P224), einmal je Gegend gerechnet und für alle Kletterer gleich: die Mitte der Schätzung vom Bild und mit dem Fernglas.
/// </summary>
public sealed class Feldschaetzung
{
    private readonly float[] _bild, _glas;
    private readonly Gelaende _g;

    public Feldschaetzung(Gelaende g, Wissensregeln regeln)
    {
        _g = g;
        _bild = new float[g.N]; _glas = new float[g.N];
        for (int f = 0; f < g.N; f++)
        {
            _bild[f] = _glas[f] = g.Berg.Schwer[f];
            if (g.Art[f] != Gelaende.Klettern || g.Fels[f] < 6) continue;           // nur schwerer Fels hängt an den Griffen
            string form = g.Bausteine[g.Baustein[f]];
            double Mit(Sehweise w) => Math.Max(g.Eis[f], regeln.SchaetztSchwere(g.Fels[f], g.Steil[f], form, g.Haken[f], w));
            _bild[f] = (float)Mit(Sehweise.Bild);
            _glas[f] = (float)Mit(Sehweise.Fernglas);
        }
    }

    public double Mitte(int feld, Sehweise woher) => woher switch { Sehweise.Bild => _bild[feld], Sehweise.Fernglas => _glas[feld], _ => _g.Berg.Schwer[feld] };

    /// <summary>Gefahr des Felds ohne das, was er übersehen hat.</summary>
    public double GefahrOhne(int f, Gefahrenart u) => Math.Min(8,
        ((u & Gefahrenart.Lawine) != 0 ? 0 : 2.0 * _g.StufeLawine[f]) + ((u & Gefahrenart.Steinschlag) != 0 ? 0 : 1.5 * _g.StufeStein[f]) + ((u & Gefahrenart.Serac) != 0 ? 0 : 2.5 * _g.StufeSerac[f]));
}
