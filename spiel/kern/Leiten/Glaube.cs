using System.Text.Json;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was man 1963 für unmöglich hielt (P195, P242). Alles andere schätzt jeder nur nach Können und Risiko ein.</summary>
public enum Unmoegliches : byte { OhneFlasche, Frei, AchttausenderImWinter, Alpinstil }

/// <summary>
/// Der Block im Kopf (P195, P242, Vorlage glaube_probe.py). Denkbar ist nur einen Schritt mehr, als schon jemand geschafft hat. Weiter denken nur Visionäre und der Spieler, und wer ihnen genug vertraut, geht mit. Wie schwer etwas ist, ändert das nie.
/// </summary>
public sealed class Glaube
{
    private readonly (int Jahr, double Wert)[][] _geschafft; private readonly double _schrittM, _schrittWert; private readonly int _winter;
    /// <summary>Ab diesem Vertrauen zu dem, der die Idee hat, genügt ihnen dessen Glaube.</summary>
    public double VertrauenAb { get; }
    public const double Achttausender = 8000;

    public Glaube(JsonElement d)
    {
        (int, double)[] L(string n) => d.GetProperty(n).EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetDouble())).ToArray();
        _geschafft = new[] { L("ohne_flasche_m"), L("frei_wert"), Array.Empty<(int, double)>(), L("alpinstil_m") }; _schrittM = d.GetProperty("schritt_m").GetDouble(); _schrittWert = d.GetProperty("schritt_wert").GetDouble(); _winter = d.GetProperty("achttausender_im_winter").GetInt32(); VertrauenAb = d.GetProperty("vertrauen_ab").GetDouble();
    }

    /// <summary>Bis zu welcher Höhe oder welchem Wert man es in diesem Jahr für möglich hält.</summary>
    /// <param name="geschafft">Das Höchste oder Schwerste, das im Spiel schon jemand so gemacht hat.</param>
    public double DenkbarBis(Unmoegliches was, int jahr, double geschafft = 0)
    {
        if (was == Unmoegliches.AchttausenderImWinter) return jahr > _winter || geschafft >= Achttausender ? double.PositiveInfinity : Achttausender - 1;
        double w = geschafft; foreach (var (j, x) in _geschafft[(int)was]) if (j < jahr) w = Math.Max(w, x); return w + (was == Unmoegliches.Frei ? _schrittWert : _schrittM);
    }
    public bool GiltAlsUnmoeglich(Unmoegliches was, int jahr, double hoeheOderWert, double geschafft = 0) => hoeheOderWert > DenkbarBis(was, jahr, geschafft) + 1e-9;

    /// <summary>Macht er bei etwas mit, das als unmöglich gilt? Können und Gefahr zählen danach trotzdem noch.</summary>
    /// <param name="selbst">Er ist visionär oder der Spieler.</param>
    /// <param name="ideeVonVisionaer">Wer die Idee hat, ist es. Ist er es selbst, zählt nur <paramref name="selbst"/>.</param>
    public bool MachtMit(bool selbst, bool ideeVonVisionaer, double vertrauen) => selbst || ideeVonVisionaer && vertrauen >= VertrauenAb;
}
