using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Ein Berg, den man wählen kann, mit allen Routen seiner Karte.</summary>
/// <param name="Id">Kennung wie bei den Routen der Karte.</param>
/// <param name="Name">Eigenname aus der Massivliste.</param>
public sealed record Reiseberg(string Id, string Name, double Hoehe, IReadOnlyList<Route> Routen, bool SchonBis1962);

/// <summary>Eine Gegend des Prototyps (P323).</summary>
public sealed record Reisegebiet(string Karte, string Name, IReadOnlyList<Reiseberg> Berge);

/// <summary>
/// Wohin man im Prototyp kann: die drei Gebiete, jeder Berg darin und die Routen, die es im gewählten Jahr gab (P323). Einmal beim Start aus den Karten gelesen, das Gelände selbst kommt erst beim Betreten.
/// </summary>
public sealed class Reiseziele
{
    private static readonly (string Karte, string Name)[] Prototyp = { ("massiv_09_yosemite", "seite.spiel_gebiet_yosemite"), ("massiv_06_eiger_moench_jungfrau", "seite.spiel_gebiet_eiger"), ("massiv_01_everest", "seite.spiel_gebiet_everest") };

    public IReadOnlyList<Reisegebiet> Gebiete { get; }

    public Reiseziele(string wurzel, Datenbestand daten, LadeBericht bericht)
    {
        var namen = new Dictionary<string, (string Name, double Hoehe)>(StringComparer.Ordinal);
        if (daten.Hat("massivliste")) foreach (var m in daten["massivliste"].EnumerateArray()) if (m.TryGetProperty("ziele", out var zl)) foreach (var z in zl.EnumerateArray()) namen.TryAdd(z.GetProperty("id").GetString()!, (z.GetProperty("name").GetString()!, z.GetProperty("hoehe").GetDouble()));
        var frueh = !daten.Hat("erfolge_bis_1962") ? new HashSet<string>() : daten["erfolge_bis_1962"].GetProperty("leistungen").EnumerateArray().Select(e => e.TryGetProperty("ziel_id", out var z) && z.ValueKind == JsonValueKind.String ? z.GetString()! : "").ToHashSet(StringComparer.Ordinal);
        var l = new List<Reisegebiet>();
        foreach (var (karte, name) in Prototyp)
        {
            string pfad = Karten.Pfad(wurzel, karte); if (!File.Exists(Path.Combine(pfad, "massiv.json"))) continue;      // ohne die Karte gibt es das Gebiet nicht
            var berge = Massiv.LiesNurRouten(pfad, bericht).GroupBy(r => r.Ziel, StringComparer.Ordinal).Where(g => namen.ContainsKey(g.Key)).Select(g => new Reiseberg(g.Key, namen[g.Key].Name, namen[g.Key].Hoehe, g.ToArray(), frueh.Contains(g.Key))).Where(b => Bekannte(b, Weltjahr.Letztes).Count > 0).OrderByDescending(b => Wichtig(b)).ThenByDescending(b => b.Hoehe).ToArray();
            if (berge.Length > 0) l.Add(new(karte, name, berge));
        }
        Gebiete = l;
    }
    private static int Wichtig(Reiseberg b) => b.Routen.Count(r => r.Wichtig == "A");

    /// <summary>Die Routen, die man in diesem Jahr kennt, die älteste zuerst. Dieselbe Regel wie in der 3D-Ansicht (P168, P335).</summary>
    public static IReadOnlyList<Route> Bekannte(Reiseberg b, int jahr)
    {
        bool bestiegen = b.SchonBis1962 || b.Routen.Any(r => Weltjahr.StandVon(r, jahr) == Routenstand.Bekannt);
        return b.Routen.Where(r => Weltjahr.StandVon(r, jahr, bestiegen) == Routenstand.Bekannt && Waehlbar(r)).OrderBy(r => r.Jahr ?? int.MaxValue).ThenBy(r => r.Nr).ToArray();
    }
    /// <summary>Hat sie eine eigene Linie, und geht sie hinauf? Ein üblicher Abstieg wie die East Ledges steht nicht zur Wahl.</summary>
    public static bool Waehlbar(Route r) => !r.OhneLinie && r.GleichWie is null && r.Felder.Length > 1 && (r.Linie.Length < 2 || r.Linie[^1].Z > r.Linie[0].Z);

    /// <summary>Von unten nach oben als Zeichnung: zurückgelegter Weg nach rechts, Höhe nach oben, beides von 0 bis 1.</summary>
    public static IReadOnlyList<(double X, double Y)> Profil(Route r, int punkte = 60)
    {
        if (r.Linie.Length < 2) return Array.Empty<(double, double)>(); var s = new double[r.Linie.Length]; for (int i = 1; i < s.Length; i++) s[i] = s[i - 1] + Math.Sqrt(Math.Pow(r.Linie[i].X - r.Linie[i - 1].X, 2) + Math.Pow(r.Linie[i].Y - r.Linie[i - 1].Y, 2)) + 1e-3;
        double tief = r.Linie.Min(p => p.Z), hoch = Math.Max(tief + 1, r.Linie.Max(p => p.Z)); int schritt = Math.Max(1, s.Length / punkte);
        return Enumerable.Range(0, s.Length).Where(i => i % schritt == 0 || i == s.Length - 1).Select(i => (s[i] / s[^1], (r.Linie[i].Z - tief) / (hoch - tief))).ToArray();
    }
}
