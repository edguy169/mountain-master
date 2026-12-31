using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Wetter und Tageslicht wie in verfahren/spiel/wetter.py, jeder Schritt gleich (S1.3).</summary>
public sealed class WetterProbe : IProbe
{
    public string Name => "wetter";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Welt/wetter_probe.py";
    public string Referenz => "wetter_referenz.json";

    private static readonly (string Zone, double Hoehe)[] Orte = { ("KHUMBU_MAHALANGUR_HIMAL", 8849), ("BALTORO_MUZTAGH", 8611), ("BERNESE_ALPS", 3967), ("CHALTEN_MASSIF", 3128), ("ALASKA_RANGE", 6190), ("YOSEMITE_VALLEY", 2300) };

    private static string Text(Wetterschritt x)
    {
        static int Z(double v) => (int)Math.Round(v * 10, MidpointRounding.ToEven);
        return $"{Z(x.Grad)}|{x.WindKmh}|{(int)x.Wind}|{Z(x.Gefuehlt)}|{x.RegenMm}|{x.SchneeCm}|{(x.Gewitter ? 1 : 0)}|{(x.Nebel ? 1 : 0)}|{(int)x.Phase}|{x.NassVon}|{x.NassBis}|{(x.Bewoelkt ? 1 : 0)}";
    }

    private static string Summe(IEnumerable<string> l) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", l))));

    public JsonObject Lauf(bool voll)
    {
        var daten = JahrTests.Daten["wetter"];
        var start = Wetter.Weltbeginn;
        var zwoelf = new JsonObject(); var alle = new JsonObject(); var spaet = new JsonObject(); var hell = new JsonObject();
        var w = new Wetter(daten, 1);
        foreach (var (zone, h) in Orte)
        {
            var tage = Enumerable.Range(0, 365 * 12).Select(d => w.Tag(zone, h, start.AddDays(d))).ToArray();
            zwoelf[zone] = new JsonArray(Summe(tage.SelectMany(t => t).Select(Text)), tage.Count(Wetter.GuterTag), Text(tage[0][0]), Text(tage[^1][2]));
        }
        w = new Wetter(daten, 77);
        int i = 0;
        foreach (string zone in w.Zonen) { double h = 500 + 43 * i++; alle[zone] = Summe(Enumerable.Range(0, 100).SelectMany(d => w.Tag(zone, h, start.AddDays(d))).Select(Text)); }
        w = new Wetter(daten, 5);
        var mai = new DateOnly(2020, 5, 1);
        foreach (var (zone, h) in Orte)
        {
            var l = Enumerable.Range(0, 30).SelectMany(d => w.Tag(zone, h, mai.AddDays(d))).Select(Text).ToArray();
            spaet[zone] = new JsonArray(Summe(l), l[0], Math.Round(w.PhaseAn(zone, mai.AddDays(29), 2).Von, 6));
        }
        foreach (double b in new[] { 28, 36, 46.6, 63, 37.7, -49.3, 0, 89 })
            hell[b.ToString(CultureInfo.InvariantCulture)] = Probenhilfe.Liste(Enumerable.Range(0, 37).Select(n => Tageslicht.Hell(b, start.AddDays(n * 10), 6) is var (a, e) ? $"{Math.Round(a * 60)}-{Math.Round(e * 60)}" : "nie"));
        return new JsonObject { ["zwoelf_jahre"] = zwoelf, ["alle_zonen"] = alle, ["im_jahr_2020"] = spaet, ["hell"] = hell };
    }
}
