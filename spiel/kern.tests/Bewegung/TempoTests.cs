using System.Diagnostics;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests.Bewegung;

/// <summary>Tempo aus dem Auftrag S3: ein Tag am Eiger für 2, 20 und 100 Leute. Die Zeit darf nur mit der Zahl der Leute wachsen, und während der Rechnung wird keine Datei angefasst.</summary>
public static class TempoTests
{
    /// <summary>Lauter Seilschaften zu zweit am selben Tag am selben Berg, zwei Drittel an der Westflanke, ein Drittel in der Nordwand, jede mit Wetter, Gefahren und Körper.</summary>
    private static void Tag(Unterwegs u, int leute)
    {
        for (int i = 0; i < leute / 2; i++) Probetouren.Lauf(Probetouren.Alle[i % 3 == 0 ? 1 : 2], 50000 + i, true, null, true, null, true, u, new DateOnly(1966, 8, 10), 24);
    }

    [Pruefung("gegend")]
    public static void Ein_Tag_am_Eiger()
    {
        // Vorweg alles einmal, damit Übersetzen und Einlesen nicht mitzählen
        Tag(BewegungHilfe.Unterwegs(Ort.Eiger, 1966), 12);
        var zeit = new Dictionary<int, double>();
        foreach (int n in new[] { 2, 20, 100 })
        {
            double beste = double.PositiveInfinity;
            for (int mal = 0; mal < 3; mal++) { var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 100 + mal); Tag(u, 6); var uhr = Stopwatch.StartNew(); Tag(u, n); beste = Math.Min(beste, uhr.Elapsed.TotalMilliseconds); }
            zeit[n] = beste;
        }
        Console.WriteLine("       ein Tag am Eiger: " + string.Join(", ", zeit.Select(z => $"{z.Key} Leute {z.Value:0.0} ms ({z.Value / z.Key:0.00} je Kopf)")));
        Ist.Wahr(zeit[100] < zeit[20] * 5 * 1.6 + 5, "die Zeit wächst nur mit der Zahl der Leute");
        Ist.Wahr(zeit[100] < 2000, "hundert Leute brauchen weniger als zwei Sekunden");
        var v = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 7);
        GelaendeTests.OhneDateien("ein Tag am Eiger", () => Tag(v, 20));
        // Der Spielstand wächst nicht mit den Touren, sondern nur mit dem, was am Berg liegt
        int Groesse() => v.Fixseile.Speichern().ToJsonString().Length + v.Gefahren.Wechten.Speichern().ToJsonString().Length;
        int vorher = Groesse(); Tag(v, 100); int nachher = Groesse(); Console.WriteLine($"       Spielstand für Seile und Wechten: {vorher} und nach 50 weiteren Seilschaften {nachher} Zeichen"); Ist.Wahr(nachher < vorher + 5000, "der Spielstand bleibt klein");
    }
}
