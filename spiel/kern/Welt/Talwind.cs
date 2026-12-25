using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>
/// Weniger Wind tief im Tal (EICHEN Everest, zweiter Teil). Steigt das Gelände ringsum in den meisten Richtungen hoch auf, liegt ein Feld im Windschatten, in jedem Tal und Becken der Welt. Auf Graten, Gipfeln und in freien Wänden bleibt der Wind, wie er gemessen ist.
/// </summary>
/// ANNAHME: Die Zahlen in daten/lager.json, Abschnitt windschutz, tal.
public sealed class Talwind
{
    private readonly double _umkreis, _hoeher, _mal; private readonly int _richtungen; private const double Schritt = 50;

    public Talwind(JsonElement lager) { var t = lager.GetProperty("windschutz").GetProperty("tal"); double Z(string n) => t.GetProperty(n).GetDouble(); _umkreis = Z("umkreis_m"); _hoeher = Z("hoeher_m"); _richtungen = (int)Z("richtungen_von_acht"); _mal = Z("wind_mal"); }

    /// <summary>So viel vom Wind kommt an diesem Feld an.</summary>
    public double Mal(Gelaende g, int feld) => ImTal(g, feld) ? _mal : 1;

    /// <summary>Liegt das Feld tief in einem Tal oder Becken?</summary>
    public bool ImTal(Gelaende g, int feld)
    {
        if (g.Schutz is { } blatt) return (blatt[feld] & Gelaende.TalImBlatt) != 0;
        if (g.Hoehen is not { } h) return false;
        ref byte m = ref g.ImTal[feld]; if (m == 0) m = (byte)(ImTal(h, g.X[feld], g.Y[feld], g.Z[feld]) ? 2 : 1); return m == 2;
    }

    /// <summary>Nur nach den Höhen. Was jenseits der Karte liegt, zählt nicht als höher.</summary>
    public bool ImTal(Hoehengitter h, double x, double y, double z)
    {
        int hoch = 0;
        for (int k = 0; k < 8 && hoch + 8 - k >= _richtungen; k++)
        {
            double dx = Math.Sin(k * Math.PI / 4), dy = -Math.Cos(k * Math.PI / 4);
            for (double m = Schritt; m <= _umkreis; m += Schritt)
            {
                double px = x + dx * m, py = y + dy * m; if (px < 0 || py < 0 || px > (h.Nx - 1) * h.Res || py > (h.Ny - 1) * h.Res) break;
                if (h.An(px, py) - z >= _hoeher) { hoch++; break; }
            }
        }
        return hoch >= _richtungen;
    }
}
