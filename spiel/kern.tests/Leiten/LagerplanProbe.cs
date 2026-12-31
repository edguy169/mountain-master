using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>Wie viele Tage der Aufbau einer Lagerkette dauert (P98, P174), Durchlauf für Durchlauf wie in verfahren/spiel/lagerplan/p98.py.</summary>
public sealed class LagerplanProbe : IProbe
{
    public string Name => "lagerplan";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Leiten/lagerplan_vergleich.py";
    public string Referenz => "lagerplan_referenz.json";
    public bool NurReferenz => true;

    public static readonly Lazy<Aufbauplaner> A = new(() => new Aufbauplaner(JahrTests.Daten["expedition"]));
    private static readonly (double, double)[] Ohne = { (0, 1), (3000, 1), (4000, 1.1), (5000, 1.3), (6000, 1.6), (7000, 2.2), (8000, 3.7), (8500, 4.9), (8850, 5.5) };
    private static double Ip(double x) { for (int i = 0; i + 1 < Ohne.Length; i++) if (Ohne[i].Item1 <= x && x <= Ohne[i + 1].Item1) return Ohne[i].Item2 + (Ohne[i + 1].Item2 - Ohne[i].Item2) * (x - Ohne[i].Item1) / (Ohne[i + 1].Item1 - Ohne[i].Item1); return Ohne[^1].Item2; }
    /// <summary>Stunden bergauf ohne Flasche, wie in planer.py.</summary>
    public static double Stunden(double v, double a, double b, double gelaende) { double t = 0; for (int i = 0; i < 20; i++) t += Math.Abs(b - a) / 20 / (150 + 50 * v) * Ip(a + (b - a) * (i + .5) / 20); return t * gelaende * 1 * 1.15; }

    /// <summary>Der Bedarf aus der Vorlage, 1963 mit 1,3-mal so schwerer Ausrüstung und 30 % Reserve.</summary>
    public static double[] Bedarf(int lager, int a, int team, bool o2, double mal = 1.3, double reserve = 1.3, int gruppe = 0)
    {
        int n2 = team >= 8 ? 4 : 2, helfer = team >= 8 ? 2 : 0, oben = Math.Min(team, Math.Max(n2 + 2, (int)Math.Round(team * .55, MidpointRounding.ToEven))); var r = new double[lager];
        for (int i = 1; i <= lager; i++) r[i - 1] = (i == a ? oben * 19 + 40 : i == lager ? (n2 + helfer) * 7 + (n2 * 3 + (helfer > 0 ? 4 : 0)) * 6 * (o2 ? 1 : 0) + 10 : i < a ? Math.Min(team, 10) * 6 : Math.Min(6, Math.Max(2, team / 4)) * 7 + (o2 ? 12 : 0) + 15) * mal * reserve;
        return r;
    }
    public static Aufbaulage Lage(double basis, double[] lager, int gross, int team, bool o2, int jahr, double gel = 1.3, double tempo = 5, double pech = .1, double mal = 1.3, double reserve = 1.3)
    {
        var h = lager.Prepend(basis).ToArray(); return new Aufbaulage(h, Enumerable.Range(0, lager.Length).Select(i => Stunden(tempo, h[i], h[i + 1], gel)).ToArray(), Bedarf(lager.Length, gross, team, o2, mal, reserve), gross - 1, team, jahr, Pech: pech);
    }

    public JsonObject Lauf(bool voll)
    {
        (double, double[], int)[] plan = { (5300, new double[] { 6400, 7300, 8000 }, 1), (5300, new double[] { 6060, 6400, 7250, 8000 }, 2), (5300, new double[] { 6060, 6400, 6950, 7450, 8000 }, 2), (5300, new double[] { 5900, 6200, 6460, 6750, 7050, 7350, 7650, 8000 }, 3), (4600, new double[] { 5600, 6400 }, 1) };
        var aus = new JsonArray();
        foreach (var (b, l, a) in plan) foreach (int team in new[] { 4, 12, 32 }) foreach (bool o2 in new[] { false, true }) foreach (int jahr in new[] { 1963, 1980 })
            aus.Add(string.Join(" ", Enumerable.Range(0, 20).Select(i => A.Value.Lauf(Lage(b, l, a, team, o2, jahr), new Zufall(i)).Gipfel)));
        return new JsonObject { ["tage"] = aus };
    }
}
