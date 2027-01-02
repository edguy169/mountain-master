using System.Reflection;

namespace MountainMaster.Tests;

/// <summary>
/// Der ganze Lauf in Stücken von höchstens 20 Minuten (STABIL): <c>tests --stueck 3</c> läuft eines, <c>stuecke</c> zeigt alle.
/// Die Klassen werden nach ihrer zuletzt gemessenen Dauer verteilt (<c>kern.tests/dauer.txt</c>, je Zeile "Klasse Sekunden"), neue Klassen zählen mit 30 Sekunden.
/// </summary>
public static class Stuecke
{
    /// <summary>So voll wird ein Stück, auf zwei Kernen. Der Rest bis 20 Minuten ist Luft für langsamere Rechner.</summary>
    private const double SekundenJeStueck = 13 * 60;

    public static List<List<string>> Alle()
    {
        var klassen = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static).Any(m => m.GetCustomAttribute<PruefungAttribute>() is not null))
            .Select(t => t.Name).Distinct().ToList();
        string datei = Path.Combine(Ort.Wurzel(), "spiel", "kern.tests", "dauer.txt");
        var dauer = (File.Exists(datei) ? File.ReadAllLines(datei) : []).Select(z => z.Split(' ')).Where(z => z.Length == 2)
            .ToDictionary(z => z[0], z => double.Parse(z[1], System.Globalization.CultureInfo.InvariantCulture));
        var stuecke = new List<(double Dauer, List<string> Klassen)>();
        foreach (var k in klassen.OrderByDescending(k => dauer.GetValueOrDefault(k, 30)).ThenBy(k => k, StringComparer.Ordinal))
        {
            double d = dauer.GetValueOrDefault(k, 30);
            int i = stuecke.FindIndex(s => s.Dauer + d <= SekundenJeStueck);
            if (i < 0) stuecke.Add((d, [k])); else { stuecke[i].Klassen.Add(k); stuecke[i] = (stuecke[i].Dauer + d, stuecke[i].Klassen); }
        }
        return stuecke.Select(s => s.Klassen).ToList();
    }

    /// <summary>Die Klassen eines Stücks, gezählt ab 1.</summary>
    public static List<string> Stueck(int nr)
    {
        var alle = Alle();
        return nr >= 1 && nr <= alle.Count ? alle[nr - 1] : throw new ArgumentException($"es gibt die Stücke 1 bis {alle.Count}");
    }

    public static void Zeige(TextWriter aus)
    {
        var alle = Alle();
        for (int i = 0; i < alle.Count; i++) aus.WriteLine($"Stück {i + 1}: {string.Join(", ", alle[i])}");
        aus.WriteLine($"{alle.Count} Stücke, je eines mit: dotnet run -c Release --project kern.tests -- tests --stueck N");
    }
}
