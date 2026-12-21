namespace MountainMaster.Tests;

/// <summary>Findet den Hauptordner des Repos (mit daten und massive) und die Ordner darin.</summary>
public static class Ort
{
    public static string Wurzel(string? vorgabe = null)
    {
        if (vorgabe is not null)
        {
            string v = Path.GetFullPath(vorgabe);
            if (IstWurzel(v)) return v;
            throw new DirectoryNotFoundException($"{v} ist nicht der Hauptordner des Repos (daten und massive fehlen)");
        }
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var d = new DirectoryInfo(start); d is not null; d = d.Parent)
                if (IstWurzel(d.FullName)) return d.FullName;
        throw new DirectoryNotFoundException("Der Hauptordner des Repos (mit daten und massive) wurde nicht gefunden. Mit --repo PFAD angeben.");
    }

    private static bool IstWurzel(string d) => Directory.Exists(Path.Combine(d, "daten")) && Directory.Exists(Path.Combine(d, "massive"));

    public static string Spiel(string wurzel) => Path.Combine(wurzel, "spiel");

    /// <summary>Kopie der Dateien, die der Start liest (ohne Gelände und Bilder), zum Kaputtmachen in Tests.</summary>
    public static string Kopie(string wurzel)
    {
        string ziel = Path.Combine(Path.GetTempPath(), "mm_test_" + Guid.NewGuid().ToString("N")[..10]);
        Directory.CreateDirectory(Path.Combine(ziel, "daten"));
        foreach (string f in Directory.GetFiles(Path.Combine(wurzel, "daten"), "*.json"))
            File.Copy(f, Path.Combine(ziel, "daten", Path.GetFileName(f)));
        Directory.CreateDirectory(Path.Combine(ziel, "massive"));
        File.Copy(Path.Combine(wurzel, "massive", "index.json"), Path.Combine(ziel, "massive", "index.json"));
        string quelle = Path.Combine(wurzel, "massive", "massiv_09_yosemite");
        string z2 = Path.Combine(ziel, "massive", "massiv_09_yosemite");
        Directory.CreateDirectory(z2);
        foreach (string n in new[] { "massiv.json", "felder.json", "felder.bin", "nachbarn.json", "nachbarn.bin", "routen.json", "orte.json" })
            File.Copy(Path.Combine(quelle, n), Path.Combine(z2, n));
        string texte = Path.Combine(ziel, "spiel", "texte");
        Directory.CreateDirectory(texte);
        foreach (string f in Directory.GetFiles(Path.Combine(wurzel, "spiel", "texte"), "*.json"))
            File.Copy(f, Path.Combine(texte, Path.GetFileName(f)));
        return ziel;
    }

    public static void Aufraeumen(string ordner)
    {
        try { Directory.Delete(ordner, true); } catch (IOException) { }
    }
}
