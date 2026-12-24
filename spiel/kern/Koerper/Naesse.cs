using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Nass werden und trocknen (P338). Durchnässt zählt die Kälte doppelt, das steht in Kaelte.cs.
public sealed partial class Koerperregeln
{
    private double _nassNach;
    private Tabelle _trockenSonne = null!, _trockenHuette = null!, _trockenZelt = null!;

    private void LiesNaesse(JsonElement d)
    {
        _nassNach = d.GetProperty("nach_stunden_regen").GetDouble();
        var t = d.GetProperty("trocken_nach_stunden");
        _trockenSonne = new Tabelle(t.GetProperty("sonne")); _trockenHuette = new Tabelle(t.GetProperty("huette_oder_tal")); _trockenZelt = new Tabelle(t.GetProperty("zelt_oder_schneehoehle"));
    }

    /// <summary>Wie viele Stunden es hier dauert, bis ein völlig Durchnässter trocken ist. Unendlich heißt, hier trocknet nichts.</summary>
    /// <param name="platz">Wo er rastet oder schläft, null unterwegs.</param>
    public double TrockenNach(Koerper k, Rastplatz? platz, in Umgebung u)
    {
        double ue = k.Koennen(Faehigkeit.Ueberleben);
        if (platz is { ImFreien: false } p) return (p.Kaelte == Kaelteort.Warm ? _trockenHuette : _trockenZelt)[ue];
        if (u.Himmel is Himmel.Regen or Himmel.Schnee || u.Grad < 0) return double.PositiveInfinity;
        // Annahme: draußen ohne Frost und ohne Sonne, also bei Wolken oder in der Nacht, geht es so langsam wie im Zelt
        return (u.Himmel == Himmel.Sonne ? _trockenSonne : _trockenZelt)[ue];
    }

    /// <summary>
    /// Rechnet die Nässe über diese Stunden und sagt, nach wie vielen er durchnässt oder wieder trocken ist, sonst null. Das Umschalten macht <see cref="Friere"/>.
    /// Wer nur halb nass wurde, ist in der halben Zeit wieder trocken (Annahme).
    /// </summary>
    private double? WirdNass(Koerper k, double stunden, Rastplatz? platz, in Umgebung u, List<Koerpermeldung>? m)
    {
        if (u.Nass)
        {
            k.Naesse = 1;
            if (!k.Durchnaesst) { k.Durchnaesst = true; m?.Add(new(k.Wer.Nummer, Koerperereignis.Durchnaesst)); }
            return null;
        }
        bool regnet = u.Himmel == Himmel.Regen && (platz?.RegnetHinein ?? true);
        if (!regnet && k.Naesse <= 0) return null;
        double je = regnet ? 1 / _nassNach : -1 / TrockenNach(k, platz, u), vor = k.Naesse;
        k.Naesse = Math.Clamp(vor + je * stunden, 0, 1);
        if (k.Naesse > 1 - 1e-9) k.Naesse = 1; else if (k.Naesse < 1e-9) k.Naesse = 0;
        if (regnet) return !k.Durchnaesst && k.Naesse >= 1 ? Math.Min(stunden, (1 - vor) / je) : null;
        return k.Durchnaesst && k.Naesse <= 0 ? Math.Min(stunden, vor / -je) : null;
    }
}
