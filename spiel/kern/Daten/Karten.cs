namespace MountainMaster.Kern;

/// <summary>
/// Wo die Karten liegen. Zuerst zählt massive/ im Spiel, danach das Kartenprojekt mountain-master-maps, wenn es daneben liegt oder MM_KARTEN dorthin zeigt (S6.4).
/// </summary>
public static class Karten
{
    /// <summary>Alle Ordner, in denen Karten liegen können und die es gibt, der wichtigste zuerst.</summary>
    public static IReadOnlyList<string> Ordner(string wurzel) =>
        new[] { Path.Combine(wurzel, "massive"), Environment.GetEnvironmentVariable("MM_KARTEN"), Path.Combine(wurzel, "..", "mountain-master-maps") }.Where(x => !string.IsNullOrEmpty(x) && Directory.Exists(x)).Select(x => Path.GetFullPath(x!)).Distinct(StringComparer.Ordinal).ToArray();

    /// <summary>Der Ordner des Kartenprojekts, null wenn es keins gibt.</summary>
    public static string? Nebenan(string wurzel) => Ordner(wurzel).FirstOrDefault(x => x != Path.GetFullPath(Path.Combine(wurzel, "massive")));
    /// <summary>Kommt diese Karte aus dem Kartenprojekt und nicht aus massive/?</summary>
    public static bool IstNebenan(string wurzel, string ordner) => !File.Exists(Path.Combine(wurzel, "massive", ordner, "massiv.json")) && Nebenan(wurzel) is { } n && File.Exists(Path.Combine(n, ordner, "massiv.json"));

    /// <summary>Der volle Pfad einer Karte. Gibt es sie nirgends, der Platz in massive/, dann meldet das Laden, dass sie fehlt.</summary>
    public static string Pfad(string wurzel, string ordner) => Path.IsPathRooted(ordner) ? ordner : Ordner(wurzel).Select(x => Path.Combine(x, ordner)).FirstOrDefault(x => File.Exists(Path.Combine(x, "massiv.json"))) ?? Path.Combine(wurzel, "massive", ordner);
}
