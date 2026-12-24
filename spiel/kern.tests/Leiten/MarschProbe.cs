using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>Der grobe Anmarsch aus verfahren/spiel/anmarsch_probe.py (S4.7): 400 Durchläufe auf neun Wegen, mit Streik, kaputten Wegen, verlorenen Lasten, Kranken und Sturm am Pass.</summary>
public sealed class MarschProbe : IProbe
{
    public string Name => "anmarsch";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Leiten/anmarsch_vergleich.py";
    public string Referenz => "anmarsch_referenz.json";
    public static readonly Lazy<Marschregeln> Regeln = new(() => new Marschregeln(JahrTests.Daten["expedition"], JahrTests.Daten["anmarsch"]));
    public static readonly (string Name, int Jahr, bool Flug, int Traeger, bool Unruhig, bool Nass)[] Wege =
    {
        ("Everest Süd", 1963, false, 200, false, false), ("Everest Süd", 1975, true, 60, false, false), ("Everest Süd", 2010, true, 20, false, false), ("K2", 1963, false, 150, true, false), ("K2", 2000, false, 100, true, false),
        ("Masherbrum und Hushe-Tal", 1963, false, 80, true, false), ("Nanga Parbat Diamir", 1963, false, 60, true, false), ("Makalu", 1963, false, 150, false, true), ("Cordillera Blanca", 1963, false, 0, false, false),
    };

    public JsonObject Lauf(bool voll)
    {
        const int n = 400; var r = new Zufall("anmarsch"); var m = Regeln.Value; var aus = new JsonArray();
        foreach (var (name, jahr, flug, traeger, unruhig, nass) in Wege)
        {
            var w = m.Weg(name, jahr, flug, unruhig)!; var tage = new List<int>(); var z = new int[6];
            for (int i = 0; i < n; i++)
            {
                var e = m.Grob(w.Gehtage, m.Ruhetage(w, (Reserve)(i % 3 == 0 ? Reserve.Knapp : i % 3 == 1 ? Reserve.Normal : Reserve.MitSpielraum)), w.Hoehe, traeger, unruhig, nass, r, 2 + i % 9);
                tage.Add(e.Tage); z[0] += e.Tage; z[1] += e.Streiks; z[2] += e.WegeWeg; z[3] += e.LastenWeg; z[4] += e.Krank; z[5] += e.Stuerme;
            }
            tage.Sort(); aus.Add((JsonNode?)$"{name} {jahr}: {w.Gehtage:0} Gehtage, {string.Join(" ", z)}, {string.Join(" ", tage.Where((_, i) => i % (n / 20) == 0))}");
        }
        return new JsonObject { ["wege"] = aus };
    }
}
