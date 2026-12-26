using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Anpassung, Höhenkrankheit und Auszehrung wie in verfahren/spiel/akklimatisieren_probe.py, mit denselben Würfen (S3.3). Das Glück der Tour zählt auf beiden Seiten auch beim Anpassen (S3.8).</summary>
public sealed class KoerperProbe : IProbe
{
    public string Name => "koerper";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Koerper/koerper_probe.py";
    public string Referenz => "koerper_referenz.json";
    public bool NurReferenz => true;

    private static string Z(double x) => (x == 0 ? 0 : x).ToString("F6", CultureInfo.InvariantCulture);
    private static List<double> Anmarsch(double bis, int tage) => Enumerable.Range(0, tage).Select(i => 2800 + (bis - 2800) * Math.Min(1, (i + 1.0) / (tage - 1))).ToList();
    private static IEnumerable<double> Mal(int n, params double[] l) => Enumerable.Range(0, n).SelectMany(_ => l);

    internal static readonly (string Name, double[] Vor, double[] Gipfel)[] Echt =
    {
        ("Everest 1953 (Hunt)", Anmarsch(4000, 16).Concat(Mal(3, 5500, 5500, 5500, 4000, 4000, 4000)).Concat(new double[] { 5000, 5460 }).Concat(Mal(4, 5460, 5460, 5900, 6200, 6460, 5460, 5460)).Concat(Mal(3, 5000)).Concat(new double[] { 5460, 6200, 6460 }).ToArray(), new double[] { 7000, 7300, 7900, 8500, 7900 }),
        ("Everest 2024 (IMG)", Anmarsch(5364, 10).Concat(Mal(3, 5364)).Concat(new double[] { 4900, 5300 }).Concat(Mal(5, 5364)).Concat(new double[] { 6065, 6065, 6400, 6400, 6065 }).Concat(Mal(5, 5364)).Concat(new double[] { 6400, 6400, 7200, 6400 }).Concat(Mal(5, 5364)).ToArray(), new double[] { 6400, 6400, 7200, 7900, 7900 }),
        ("Gasherbrum I, drei Runden", Anmarsch(5000, 10).Concat(Mal(3, 5000)).Append(5900).Concat(Mal(3, 5000)).Concat(new double[] { 5900, 6400, 6400 }).Concat(Mal(4, 5000)).Concat(new double[] { 5900, 6400, 7100 }).Concat(Mal(6, 5000)).ToArray(), new double[] { 5900, 6400, 7100, 7100 }),
        ("Everest, nur Basislager", Anmarsch(5364, 14).Concat(Mal(21, 5364)).ToArray(), new double[] { 6065, 6400, 7200, 7900, 7900 }),
    };

    /// <summary>Ein Tag wie P.tag in der Vorlage. Die Krankheiten würfeln mit einem eigenen Würfel, damit die Würfe der Vorlage gleich bleiben. Ein Ödem gibt es in der Vorlage nicht.</summary>
    internal static void Tag(Koerper k, double schlaf, double? hoch = null) => KoerperHilfe.Regeln.TagNurHoehe(k, schlaf, hoch ?? schlaf, false);

    private static Koerper Neu(int h, Zufall r)
    {
        var w = KoerperHilfe.Mensch(5, hoehe: h);
        return KoerperHilfe.Neu(w, ("glueck_hoehe", KoerperHilfe.Regeln.ZieheHoehenGlueck(h, r)));
    }

    public JsonObject Lauf(bool voll)
    {
        var e = new JsonObject();
        foreach (var (name, vor, gipfel) in Echt)
            foreach (int h in new[] { 1, 3, 4, 5, 6, 8, 10 })
            {
                var r = new Zufall(7);
                var s = new double[4]; var n = new int[3];
                for (int i = 0; i < 300; i++)
                {
                    var k = Neu(h, r);
                    double v = 0, g = 0;
                    foreach (double x in vor) { Tag(k, x); v = Math.Max(v, k.Hoehenkrankheit); }
                    double a = k.Anpassung;
                    foreach (double x in gipfel) { Tag(k, x); g = Math.Max(g, k.Hoehenkrankheit); }
                    s[0] += v; s[1] += g; s[2] += a; s[3] += k.Obergrenze;
                    for (int j = 0; j < 3; j++) if (g >= new[] { 24, 46, 72 }[j]) n[j]++;
                }
                e[$"{name}|{h}"] = new JsonArray(Z(s[0] / 300), Z(s[1] / 300), Z(s[2] / 300), Z(s[3] / 300), n[0], n[1], n[2]);
            }
        foreach (int h in new[] { 3, 5, 8 })
        {
            var k = Neu(h, new Zufall(11));
            var l = new JsonArray();
            for (int d = 0; d < 40; d++)
            {
                if (d < 20) Tag(k, 4500, 5600); else if (d < 30) Tag(k, 6900); else Tag(k, 2000);
                l.Add((JsonNode)$"{Z(k.Anpassung)}|{Z(k.Hoehenkrankheit)}|{Z(k.Obergrenze)}");
            }
            e[$"ausfluege|{h}"] = l;
        }
        return e;
    }
}
