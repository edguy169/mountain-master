using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Bewegung;

/// <summary>Stellen und Etappen (etappen_probe.py), Seilschaften, allein losgehen und Fixseile legen (nicht_allein.py), S3.1 und S3.2.</summary>
public sealed class BewegungProbe : IProbe
{
    public string Name => "bewegung";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Bewegung/bewegung_probe.py";
    public string Referenz => "bewegung_referenz.json";
    public bool BrauchtNumpy => true;

    private static string Z(double x) => (Math.Abs(x) < 5e-7 ? 0 : x).ToString("F6", CultureInfo.InvariantCulture);
    private static JsonArray Kurz(IEnumerable<Etappe> l) => new(l.Select(e => (JsonNode?)new JsonArray(e.Stellen, Z(e.LaengeM), Z(e.Hoehenmeter), e.Wert, e.Gefahr, e.Ort >= 0, Z(e.Minuten))).ToArray());

    /// <summary>Die drei Routen von Hand aus der Vorlage: Länge, Höhenmeter, Wert, Gefahr, endet an einem Platz.</summary>
    private static readonly (string Name, (double L, double H, int W, int G, bool P)[] Teile)[] Hand =
    {
        ("Matterhorn, Hörnligrat", new[] { (400.0, 250.0, 3, 1, false), (450, 300, 3, 1, false), (200, 140, 3, 1, true), (120, 80, 4, 1, false), (300, 180, 3, 1, false), (100, 70, 3, 1, false), (120, 80, 4, 1, false), (250, 130, 3, 1, true) }),
        ("Eiger, Heckmair-Route", new[] { (900.0, 600.0, 3, 2, false), (40, 35, 5, 1, false), (80, 30, 4, 1, false), (40, 5, 5, 1, true), (120, 90, 4, 2, false), (70, 60, 5, 2, false), (400, 250, 4, 2, false), (120, 90, 5, 1, true), (80, 40, 4, 2, false), (200, 160, 5, 1, false),
            (50, 45, 6, 1, true), (80, 30, 4, 1, false), (40, 35, 6, 1, false), (140, 10, 4, 1, false), (130, 100, 4, 2, false), (250, 200, 6, 2, false), (200, 130, 4, 1, false), (250, 80, 3, 1, true) }),
        ("Everest, Südsattel", new[] { (2500.0, 600.0, 2, 3, true), (3500, 400, 1, 1, true), (1500, 300, 2, 1, false), (900, 600, 3, 2, true), (900, 450, 3, 1, false), (500, 250, 3, 1, true), (800, 450, 3, 1, false), (600, 350, 3, 1, false), (60, 10, 3, 1, false), (20, 12, 4, 1, false), (200, 60, 3, 1, true) }),
    };

    public JsonObject Lauf(bool voll)
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite); var r = BewegungHilfe.Regeln; var et = r.Etappen;
        var routen = new JsonObject();
        foreach (var x in g.Routen.Where(x => x.Felder.Length >= 2 && x.Pendel.Length == 0))          // das Pendeln (P346) kennt die Vorlage nicht
        {
            double summe = Weg.Glieder(g, x.Felder, 1).Sum(y => y.LaengeM);
            var roh = Weg.Glieder(g, x.Felder, x.LaengeM / Math.Max(1, summe)).Select(y => new Rohglied(y.LaengeM, y.Hoehenmeter, Math.Max(g.Fels[y.Feld], g.Eis[y.Feld]), Math.Max(g.StufeStein[y.Feld], Math.Max(g.StufeLawine[y.Feld], g.StufeSerac[y.Feld])),
                g.OrteAmFeld(y.Feld).Any(o => g.Orte[o].Art is "lager" or "gipfel" or "huette") ? 1 : -1)).ToList();
            var st = Weg.InStellen(roh, et);
            routen[x.Id] = new JsonArray(st.Count, Z(st.Sum(s => s.Minuten)), Kurz(Weg.InEtappen(st, et)));
        }
        var hand = new JsonObject();
        foreach (var (name, teile) in Hand)
        {
            var roh = new List<Rohglied>();
            foreach (var t in teile) { int n = Math.Max(1, (int)Math.Round(t.L / 100, MidpointRounding.ToEven)); for (int i = 0; i < n; i++) roh.Add(new Rohglied(t.L / n, t.H / n, t.W, t.G, t.P && i == n - 1 ? 1 : -1)); }
            hand[name] = Kurz(Weg.InEtappen(Weg.InStellen(roh, et), et));
        }
        var s2 = new Seilschaften(r);
        JsonArray Seile(IEnumerable<int[]> l) => new(l.Select(x => (JsonNode?)Probenhilfe.Liste(x)).ToArray());
        var darf = new JsonArray();
        foreach (int n in new[] { 1, 2 }) for (int k = 0; k < 512; k++) { bool B(int i) => (k >> (8 - i) & 1) != 0; darf.Add(Seilschaften.DarfLos(n, B(0), B(1), B(2), B(3), B(4), B(5), B(6), B(7), B(8)).Darf); }
        var legen = new JsonArray();
        foreach (int l in new[] { 2, 3, 4, 6 }) foreach (int m in new[] { 100, 300, 500, 900 }) foreach (int k in new[] { 3, 6, 9 }) legen.Add(s2.LastBeimSeillegen(l, m, k, 6500, 4) is double x ? Z(x) : null);
        return new JsonObject
        {
            ["routen"] = routen, ["hand"] = hand,
            ["seilschaften"] = new JsonArray(new[] { Seilgelaende.Gletscher, Seilgelaende.Fels, Seilgelaende.Firn }.Select(w => (JsonNode?)Seile(Enumerable.Range(0, 41).Select(n => s2.Groessen(n, w)))).ToArray()),
            ["firn_bleibt"] = Seile(new[] { new[] { 4 }, new[] { 2, 2 }, new[] { 3, 2, 4 }, new[] { 5 }, new[] { 1, 3 }, new[] { 6, 2 } }.Select(j => s2.Groessen(j.Sum(), Seilgelaende.Firn, j))),
            ["darf_los"] = darf, ["seile_legen"] = legen,
        };
    }
}
