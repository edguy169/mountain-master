using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>
/// Weniger Wind tief im Tal (EICHEN Everest, zweiter Teil). Steigt das Gelände ringsum in den meisten Richtungen hoch auf, liegt ein Feld im Windschatten, in jedem Tal und Becken der Welt. Auf Graten, Gipfeln und in freien Wänden bleibt der Wind, wie er gemessen ist.
/// </summary>
/// ANNAHME: Die Zahlen in daten/lager.json, Abschnitt windschutz, tal.
public sealed class Talwind
{
    private readonly double _umkreis, _hoeher, _mal; private readonly int _richtungen; private const double Schritt = 50;

    public Talwind(JsonElement lager) { var t = lager.GetProperty("windschutz").GetProperty("tal"); double Z(string n) => t.GetProperty(n).GetDouble(); _umkreis = Z("umkreis_m"); _hoeher = Z("hoeher_m"); _richtungen = (int)Z("richtungen_von_acht"); _mal = Z("wind_mal"); var s = lager.GetProperty("windschutz"); _meter = s.GetProperty("meter").GetDouble(); _hoehe = s.GetProperty("hoehe_m").GetDouble(); _seite = s.GetProperty("geschuetzte_seite_wind_mal").GetDouble(); }

    private readonly double _seite, _meter, _hoehe;
    /// <summary>So viel vom Wind trifft einen, der hier klettert oder geht: weniger im Tal und auf der Seite, die das Gelände schützt. Beides zusammen zählt nur einmal (WETTER Punkt 1).</summary>
    public double AmKletterer(Gelaende g, int feld) => Math.Min(Mal(g, feld), Seite(g, feld) < 0 ? _seite : 1);
    /// <summary>-1 geschützte Seite, 1 ausgesetzt (Grat, Sattel, freie Windseite), sonst 0. Dieselbe Regel wie beim Lagerplatz.</summary>
    public int Seite(Gelaende g, int feld)
    {
        ref byte m = ref g.Windseite[feld]; if (m == 0) m = (byte)(2 + Sieh()); return m - 2;
        int Sieh()
        {
            if (g.Grat[feld] != 0) return 1; foreach (int o in g.OrteAmFeld(feld)) if (g.Orte[o].Art == "scharte") return 1;
            if (g.Schutz is { } blatt) return (blatt[feld] & ~(Gelaende.TalImBlatt | Gelaende.TalortImBlatt)) - 1;
            if (g.Hoehen is not { } h) return 0; var (hoch, tief) = Gegen(h, g.HauptwindGrad, g.X[feld], g.Y[feld], _meter); return hoch > _hoehe ? -1 : tief < -_hoehe ? 1 : 0;
        }
    }
    /// <summary>Wie viel höher und tiefer es gegen den Wind bis zu dieser Entfernung wird. <paramref name="windGrad"/> ist, woher er kommt, 0 heißt Norden. In der Karte läuft y nach Süden.</summary>
    public static (double Hoch, double Tief) Gegen(Hoehengitter h, double windGrad, double feldX, double feldY, double meter)
    {
        double a = windGrad * Math.PI / 180, dx = Math.Sin(a), dy = -Math.Cos(a), z = h.An(feldX, feldY), hoch = 0, tief = 0;
        for (double m = Math.Max(h.Res, 25); m <= meter + 1e-9; m += Math.Max(h.Res, 25))
        {
            double x = feldX + dx * m, y = feldY + dy * m;
            if (x < 0 || y < 0 || x > (h.Nx - 1) * h.Res || y > (h.Ny - 1) * h.Res) break;
            double d = h.An(x, y) - z;
            hoch = Math.Max(hoch, d); tief = Math.Min(tief, d);
        }
        return (hoch, tief);
    }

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
