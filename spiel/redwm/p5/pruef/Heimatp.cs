using MountainMaster.Kern.Karriere.Zeit;
namespace Pruef;

// Wo wohnen Leute, deren Heimat nicht in daten/orte.json steht (Art 10)?
public static class Heimatp
{
    public static void Lauf()
    {
        var k = Bau.Neu(Start.Zahl("--ab", 1), Start.Zahl("--leute", 1), "jung"); var reisen = new Reiseregeln(k.Regeln.Daten);
        int n = 0; var aus = new Dictionary<string, int>();
        foreach (var m in k.Bestand.Alle) { n++; var p = m.Kletterer; if (reisen.Heimat(p.Heimat) is not null) continue; string land = k.Regeln.LandDeutsch(p.Land); var b = k.Regeln.Berge.In(land); string wo = b.Count > 0 ? $"beim ersten Berg {b[0].Name}" : "47/11 (Alpen, Österreich)"; string key = $"{p.Heimat} | {land} -> {wo}"; aus[key] = aus.GetValueOrDefault(key) + 1; }
        var stufen = System.Text.Json.JsonDocument.Parse(File.ReadAllText("/home/claude/mm-redwm/daten/lohn_und_leben.json")).RootElement.GetProperty("laender").EnumerateObject().Select(x => x.Name).ToHashSet(); var fehlt = k.Bestand.Alle.Select(m => k.Regeln.LandDeutsch(m.Kletterer.Land)).Where(l => !stufen.Contains(l)).GroupBy(l => l).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}").ToArray(); Console.WriteLine($"Laender ohne Lohnstufe (rechnet wie Deutschland): {string.Join(", ", fehlt)}; Laender in der Tabelle: {stufen.Count}"); Console.WriteLine($"{n} Personen, {aus.Values.Sum()} ohne bekannte Heimat"); foreach (var e in aus.OrderByDescending(x => x.Value).Take(40)) Console.WriteLine($"{e.Value} x {e.Key}");
    }
}
