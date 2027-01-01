using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>
/// Wer an einem Achttausender Flaschen nimmt (EICHEN-N Punkt 9). Es hängt an Berg, Jahr und Ansicht, nach den drei Zeilen aus dem Konzept (P59, P195): Geht es überhaupt? Ist es mir zu riskant? Ist es mir das wert?
/// Ob es denkbar ist, kommt von außen, denn das ändert sich mit dem, was in dieser Welt schon jemand geschafft hat.
/// </summary>
public sealed class Flaschenwahl
{
    private readonly (double Ab, double Hoehe)[] _braucht; private readonly (double Ab, double Dazu)[] _hoehe; private readonly double _ab, _grund, _knapp, _knappUnter, _zuSchwer, _jeHoehe, _vertrauenAb; private readonly Entscheidung _e;
    /// <summary>Dazu kommt, was jeder Achttausender an Gefahr hat, so wie in der Planung zuhause.</summary>
    private const double Achttausender = 8;

    public Flaschenwahl(Datenbestand d, Entscheidung e)
    {
        static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble(); static (double, double)[] T(JsonElement x) => x.EnumerateArray().Select(y => (y[0].GetDouble(), y[1].GetDouble())).ToArray();
        _e = e; var x = d["fern"].GetProperty("expedition"); _ab = Z(x, "flaschen_ab_hoehe"); _braucht = T(x.GetProperty("ohne_flasche_koennen")); var g = d["planung"].GetProperty("gefahr"); (_grund, _knapp, _knappUnter, _zuSchwer, _jeHoehe) = (Z(g, "grund"), Z(g, "je_punkt_knapp"), Z(g, "knapp_unter"), Z(g, "je_punkt_zu_schwer"), Z(g, "je_hoehe_ueber_5")); _hoehe = T(g.GetProperty("hoehe")); _vertrauenAb = d["glaube"].GetProperty("vertrauen_ab").GetDouble();
    }
    /// <summary>Darunter nimmt niemand Flaschen mit.</summary>
    public bool Fraglich(double gipfel) => gipfel >= _ab;

    /// <summary>Ist es ihm das wert? Gerechnet wird wie zuhause beim Planen (P59): was ihm an Höhe fehlt und wie hoch es ist, gegen das, was er mit seinem Charakter für ein großes Ziel in Kauf nimmt.</summary>
    public bool WillOhne(Person p, double gipfel, Zielgewicht ziel = Zielgewicht.Gross)
    {
        double braucht = 0, dazu = 0; foreach (var (ab, h) in _braucht) if (gipfel >= ab) braucht = h; foreach (var (ab, x) in _hoehe) if (gipfel >= ab) dazu = x; double kann = p[Faehigkeit.Hoehe], luft = kann - braucht;
        double g = Achttausender + _grund + _knapp * Math.Clamp(_knappUnter - luft, 0, _knappUnter) + _zuSchwer * Math.Max(0, -luft) + Math.Max(dazu / 3, dazu - _jeHoehe * (kann - 5)); return g <= _e.Grenze(p, new Zielumstand(ziel));
    }

    /// <summary>
    /// Nimmt das Team Flaschen? Ohne geht es nur, wenn der Leiter es für möglich hält und es will, und wenn mindestens die Hälfte es auch will oder ihm genug vertraut (P195). ANNAHME: Im Team haben alle welche oder keiner, denn sie gehen zusammen.
    /// </summary>
    /// <param name="denkbar">Hält er es überhaupt für möglich?</param>
    public bool Nimmt(Person leiter, IReadOnlyCollection<Person> kletterer, double gipfel, Func<Person, bool> denkbar)
    {
        if (!Fraglich(gipfel)) return false; if (!denkbar(leiter) || !WillOhne(leiter, gipfel)) return true;
        return 2 * kletterer.Count(p => p.Nummer == leiter.Nummer || denkbar(p) && WillOhne(p, gipfel) || p.Vertrauen(leiter) >= _vertrauenAb) < kletterer.Count;
    }
}
