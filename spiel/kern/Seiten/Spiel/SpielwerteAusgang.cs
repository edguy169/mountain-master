namespace MountainMaster.Kern.Seiten.Spiel;

public sealed partial class Spielwerte
{
    /// <summary>Von wo man losgeht, für die 3D-Ansicht (SPIELTEST-2, Punkt 6). Vor der Tour ist es der Anfang der geplanten Linie, den kennt die Ansicht selbst.</summary>
    public (int Feld, string Name) Ausgang
    {
        get
        {
            if (_kern.Gelaende is not { } g || g.Ordner != _z.Gebiet) return (-1, "");
            int f = !_t.Laeuft ? -1 : Ex is { } x ? x.Lager[0].Feld : Gruppe is { Auf.Stellen: { Count: > 0 } s } ? s[0].Glieder[0].Feld : -1; return (f, Startort);
        }
    }
}
