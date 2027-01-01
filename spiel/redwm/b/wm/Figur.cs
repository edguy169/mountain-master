// Eigene Figur nach Land, Alter und Geschlecht, gewählt über WM_LAND, WM_ALTER, WM_FRAU.
using MountainMaster.Kern;
public static class Figur
{
    public static int Neu(Spielkern kern)
    {
        var n = kern.NeuerKletterer();
        string land = Environment.GetEnvironmentVariable("WM_LAND") ?? "GERMAN";
        n.SetzeHeimat(land, kern.Anlage.Namen.Orte(land).First());
        n.Alter = int.Parse(Environment.GetEnvironmentVariable("WM_ALTER") ?? "20");
        n.Frau = Environment.GetEnvironmentVariable("WM_FRAU") == "1";
        if (n.Frau) n.WuerfleAussehen(kern.Wuerfel);
        return n.Fertig(kern.Kartei, kern.Wuerfel).Nummer;
    }
}
