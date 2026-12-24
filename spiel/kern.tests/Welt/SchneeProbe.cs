using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Schnee je Klasse, weich und hart, Spuren: dieselben Regeln in Python unabhängig gerechnet, Nord- und Südhalbkugel (S1.5).</summary>
public sealed class SchneeProbe : IProbe
{
    public string Name => "schnee";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Welt/schnee_probe.py";
    public string Referenz => "schnee_referenz.json";

    private static readonly (string Zone, double Wind, bool Sued, int Stufe, long Saat, DateOnly Tag)[] Faelle =
    {
        ("BERNESE_ALPS", 283, false, 10, 1, new(1963, 1, 1)), ("BERNESE_ALPS", 283, false, 10, 1, new(1963, 1, 20)), ("BERNESE_ALPS", 283, false, 12, 3, new(1964, 5, 12)), ("BERNESE_ALPS", 283, false, 7, 3, new(1964, 8, 3)),
        ("KHUMBU_MAHALANGUR_HIMAL", 280, false, 26, 2, new(1965, 5, 8)), ("CHALTEN_MASSIF", 270, true, 7, 4, new(1964, 1, 15)), ("CHALTEN_MASSIF", 270, true, 4, 4, new(1964, 11, 2)), ("YOSEMITE_VALLEY", 250, false, 8, 5, new(1964, 3, 6)),
    };

    public JsonObject Lauf(bool voll)
    {
        var alle = new JsonArray();
        foreach (var (zone, wind, sued, stufe, saat, tag) in Faelle)
        {
            var s = SchneeTests.Neu(saat, zone, wind, sued);
            int nr = Wetter.TagNr(tag);
            static long Rund(double x) => (long)Math.Round(x * 1e6);        // in Millionstel cm
            var schnee = new JsonArray();
            for (int t = 0; t < 3; t++)
            {
                var w = s.Werte(stufe, nr + t, 24);
                schnee.Add(new JsonArray(Enumerable.Range(0, 3).Select(a => (JsonNode?)Probenhilfe.Liste(Enumerable.Range(0, 9).Select(d => Rund(w[3 * d + a])))).ToArray()));
            }
            var weich = Probenhilfe.Liste(Enumerable.Range(0, 9).Select(r => string.Concat(Enumerable.Range(1, 144).Select(h => s.Weich(stufe, r, nr + (h - 1) / 48, ((h - 1) % 48 + 1) / 2.0) ? 'w' : 'h'))));
            var spur = new JsonArray();
            foreach (int r in new[] { 0, 2, 4, 6, 8 })
                foreach (var n in new[] { Hangneigung.Flach, Hangneigung.Steil })
                {
                    var l = Enumerable.Range(1, s.SpurTage - 1).Select(t => s.InDieSpur(new Schneeklasse(stufe, r, n), nr * 1440 + 600, (nr + t) * 1440 + 600)).TakeWhile(x => x < s.SpurWeg).ToArray();
                    spur.Add(new JsonArray(l.Length, l.Length > 0 ? Rund(l[^1]) : 0));
                }
            alle.Add(new JsonObject { ["schnee"] = schnee, ["weich"] = weich, ["spur"] = spur });
        }
        return new JsonObject { ["faelle"] = alle };
    }
}
