using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Sicht von den Routen, Bilder je Bergseite und die schnelle Rechnung gegen Feld für Feld, wie in verfahren/spiel/wissen_lernen.py (S1.4).</summary>
public sealed class WissenProbe : IProbe
{
    public string Name => "wissen";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Welt/wissen_probe.py";
    public string Referenz => "wissen_referenz.json";
    public bool BrauchtNumpy => true;

    private static string Z(double x) => (x == 0 ? 0 : x).ToString("F9", CultureInfo.InvariantCulture);
    private static byte[] Bytes(IEnumerable<bool> l) => l.Select(x => (byte)(x ? 1 : 0)).ToArray();

    /// <summary>Feld für Feld, genau() in wissen_lernen.py.</summary>
    private static bool[] Genau(Routensicht si, double foto, long[] geh, double a, Zufall wurf, long[] freunde)
    {
        var w = si.Foto(foto);
        foreach (int k in geh)
        {
            var z = wurf.Zahlen(w.Length);
            for (int i = 0; i < w.Length; i++) w[i] |= si.Neben[k][i] || (si.Sieht(k, i) && z[i] < a);
        }
        foreach (int k in freunde) for (int i = 0; i < w.Length; i++) w[i] |= si.Neben[k][i] || si.Sieht(k, i);
        return w;
    }

    public JsonObject Lauf(bool voll)
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        var regeln = KarteProbe.Regeln.Value;
        var si = new Routensicht(g, new Sicht(g, regeln));
        var r = new Zufall(5);
        int nR = si.Linien.Length;
        var e = new JsonObject
        {
            ["sicht"] = new JsonObject
            {
                ["routen"] = nR, ["felder"] = new JsonArray(si.Felder.Length, Probenhilfe.Summe(si.Felder)), ["zahl"] = Probenhilfe.Summe(si.Zahl.SelectMany(x => x).ToArray()), ["neben"] = Probenhilfe.Summe(Bytes(si.Neben.SelectMany(x => x))),
                ["linien"] = Probenhilfe.Summe(si.Linien.SelectMany(x => x).ToArray()), ["stein"] = si.Steinschlag.Count(x => x), ["seite"] = Probenhilfe.Summe(si.Seite), ["reihe"] = Probenhilfe.Liste(si.Reihe),
                ["bilder"] = new JsonArray(si.Reihe.Select(q => (JsonNode?)new JsonArray(q, Z(si.Sichtbarkeit(q)), si.Bild(q).Count(x => x))).ToArray()),
            },
        };
        var arten = new[] { ("sucher", Neugier.Sucher), ("mag_neue_routen", Neugier.MagNeueRouten), ("andere", Neugier.Andere) };
        var vergleich = new JsonObject();
        foreach (double fa in new[] { .8, .4, .2 })
        {
            var v = new Vorrat(si, fa, regeln);
            var x = arten.Select(_ => new List<(double Genau, double Schnell, double Grenze)>()).ToArray();
            for (int i = 0; i < 4500; i++)
            {
                var geh = r.Ganze(0, nR - 1, (int)r.RandInt(0, 8));
                double grenze = r.Choice(new[] { .05, .15, .15, .15, .3 });
                var fr = r.Ganze(0, nR - 1, r.Choice(new[] { 0, 0, 0, 1, 2 }));
                var art = arten[i % 3].Item2;
                var w = Genau(si, fa, geh, regeln.Nebenbei(art), new Zufall(i), fr);
                var chronik = geh.GroupBy(k => (int)k).OrderBy(k => k.Key).Select(k => (k.Key, k.Count())).ToArray();
                foreach (int j in r.Ganze(0, nR - 1, 6))
                    if (!geh.Contains(j) && !fr.Contains(j))
                        x[i % 3].Add((1 - (double)si.Linien[j].Count(k => w[k]) / si.Linien[j].Length, v.Unbekannt(j, chronik, art, freunde: fr.Select(k => (int)k).ToArray()), grenze));
            }
            for (int k = 0; k < 3; k++)
            {
                double a = x[k].Count(t => t.Genau <= t.Grenze + 1e-9) / (double)x[k].Count, b = x[k].Count(t => t.Schnell <= t.Grenze + 1e-9) / (double)x[k].Count;
                if (Math.Abs(a - b) > .05 * a) throw new PruefungFehlt("genau und schnell liegen mehr als 5 % auseinander");
                vergleich[$"{fa.ToString(CultureInfo.InvariantCulture)}|{arten[k].Item1}"] = new JsonArray(x[k].Count, Z(a), Z(b), Z(x[k].Average(t => t.Genau)), Z(x[k].Average(t => t.Schnell)));
            }
            vergleich[fa.ToString(CultureInfo.InvariantCulture)] = new JsonArray(si.Foto(fa).Count(b => b), Z(v.Offen.Sum()), Z(v.Daneben.Sum(b => b.Sum())), Z(v.Sichtbar.Sum(b => b.Sum())));
        }
        e["vergleich"] = vergleich;
        var st = Enumerable.Range(0, si.Felder.Length).Where(i => si.Steinschlag[i]).ToArray();
        var gefahr = new JsonObject();
        foreach (int ri in new[] { 3, 5, 8 })
        {
            double a = regeln.GefahrOhneFernglas * regeln.Erkennt(ri), genau = 0, schnell = 0;
            for (int i = 0; i < 1500; i++)
            {
                var geh = r.Ganze(0, nR - 1, (int)r.RandInt(0, 8));
                var k = st.Select(f => geh.Sum(o => si.Zahl[o][f])).ToArray();
                int m = Math.Max(1, k.Max()), hat = 0;
                var z = r.Zahlen(st.Length * m);
                for (int s = 0; s < st.Length; s++) for (int t = 0; t < k[s]; t++) if (z[s * m + t] < a) { hat++; break; }
                genau += (double)hat / st.Length;
                schnell += k.Sum(n => 1 - Math.Pow(1 - a, n)) / st.Length;
            }
            gefahr[ri.ToString()] = new JsonArray(Z(a), Z(genau / 1500), Z(schnell / 1500));
        }
        e["gefahr"] = gefahr;
        var zehn = Enumerable.Range(1, 10).ToArray();
        e["regeln"] = new JsonObject
        {
            ["spanne"] = Probenhilfe.Liste(zehn.Select(x => Z(regeln.Spanne(1, x)))),
            ["haeufigkeit"] = new JsonArray(new[] { 1, 2, 3 }.Select(s => (JsonNode?)Probenhilfe.Liste(zehn.Select(x => Z(regeln.SpanneHaeufigkeit(s, x))))).ToArray()),
            ["zuschauen"] = Probenhilfe.Liste(new[] { 0, 1, 2, 13, 14, 30 }.Select(regeln.Zuschauen)), ["erkennt"] = Probenhilfe.Liste(zehn.Select(x => Z(regeln.Erkennt(x)))),
        };
        var kl = Enumerable.Range(0, g.N).Where(f => g.Art[f] == Gelaende.Klettern).ToArray();
        var griffe = new JsonObject();
        foreach (var (n, wo) in new[] { ("bild", Sehweise.Bild), ("fernglas", Sehweise.Fernglas), ("daneben", Sehweise.Daneben) })
            griffe[n] = new JsonArray(kl.Length, Probenhilfe.Summe(kl.Select(f => (int)Math.Round(regeln.SchaetztSchwere(g.Fels[f], g.Steil[f], g.Bausteine[g.Baustein[f]], g.Haken[f], wo) * 1e6)).ToArray()),
                kl.Count(f => regeln.SiehtGriffe(g.Bausteine[g.Baustein[f]], g.Haken[f], wo)));
        e["griffe"] = griffe;
        return e;
    }
}
