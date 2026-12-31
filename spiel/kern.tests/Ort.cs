using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Findet den Hauptordner des Repos (mit daten und massive) und die Ordner darin.</summary>
public static class Ort
{
    public const string Yosemite = "massiv_09_yosemite";
    public const string Eiger = "massiv_06_eiger_moench_jungfrau";
    /// <summary>Liegt nur im Kartenprojekt.</summary>
    public const string WadiRum = "massiv_128_wadi_rum", Fraenkische = "massiv_48_fraenkische_schweiz", Everest = "massiv_01_everest";

    /// <summary>
    /// Der Hauptordner, unter dem diese Karte liegt: hier im Projekt oder im Kartenprojekt mountain-master-maps, wenn es daneben liegt oder MM_KARTEN dorthin zeigt. null, wenn sie fehlt.
    /// </summary>
    public static string? Karte(string ordner)
    {
        string w = Wurzel(); var neben = new[] { Environment.GetEnvironmentVariable("MM_KARTEN"), Path.Combine(w, "..", "mountain-master-maps"), Path.Combine(w, "..", "edguy169", "mountain-master-maps") };
        return new[] { Path.Combine(w, "massive") }.Concat(neben.Where(x => !string.IsNullOrEmpty(x))).Select(x => Path.GetFullPath(Path.Combine(x!, ordner))).FirstOrDefault(x => File.Exists(Path.Combine(x, "massiv.json")));
    }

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
        // nur Yosemite kommt mit, also steht auch nur Yosemite in der Liste (seit Schritt 4 steht der Eiger davor)
        using (var ix = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(wurzel, "massive", "index.json"))))
            File.WriteAllText(Path.Combine(ziel, "massive", "index.json"), "[" + string.Join(",", ix.RootElement.EnumerateArray().Where(e => e.GetProperty("ordner").GetString() == "massiv_09_yosemite").Select(e => e.GetRawText())) + "]");
        string quelle = Path.Combine(wurzel, "massive", "massiv_09_yosemite");
        string z2 = Path.Combine(ziel, "massive", "massiv_09_yosemite");
        Directory.CreateDirectory(z2);
        // seit Schritt 4c gepackt (.mmf, .mmn), die Höhen einer Stufe brauchen auch die Stufen darüber
        foreach (string n in new[] { "massiv.json", "felder.json", "felder.bin", "felder.mmf", "nachbarn.json", "nachbarn.bin", "nachbarn.mmn", "routen.json", "orte.json", "waende/netze.mmw" }
                     .Where(n => File.Exists(Path.Combine(quelle, n)))
                     .Concat(Directory.GetFiles(Path.Combine(quelle, "waende"), "netze_*.mmw").Select(f => Path.Combine("waende", Path.GetFileName(f))))
                     .Concat(Directory.GetFiles(Path.Combine(quelle, "gelaende"), "*.mmk").Where(f => Path.GetFileName(f)[0] - '0' <= 2).Select(f => Path.Combine("gelaende", Path.GetFileName(f)))))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(z2, n))!);
            File.Copy(Path.Combine(quelle, n), Path.Combine(z2, n));
        }
        string texte = Path.Combine(ziel, "spiel", "texte");
        Directory.CreateDirectory(texte);
        foreach (string f in Directory.GetFiles(Path.Combine(wurzel, "spiel", "texte"), "*.json"))
            File.Copy(f, Path.Combine(texte, Path.GetFileName(f)));
        return ziel;
    }

    /// <summary>Ein Hauptordner mit genau einer Karte aus dem Kartenprojekt, damit ein ganzer Kern dort spielen kann. Danach <see cref="Aufraeumen"/>.</summary>
    public static string MitKarte(string ordner)
    {
        string karte = Karte(ordner) ?? throw new PruefungFaelltAus($"die Karte {ordner} liegt nur in mountain-master-maps und ist hier nicht da"), w = Wurzel(), ziel = Path.Combine(Path.GetTempPath(), "mm_test_" + Guid.NewGuid().ToString("N")[..10]);
        void Kopiere(string von, string nach) { Directory.CreateDirectory(nach); foreach (string f in Directory.GetFiles(von)) File.Copy(f, Path.Combine(nach, Path.GetFileName(f))); foreach (string d in Directory.GetDirectories(von)) if (Path.GetFileName(d) != "bilder") Kopiere(d, Path.Combine(nach, Path.GetFileName(d))); }
        Directory.CreateDirectory(Path.Combine(ziel, "daten")); foreach (string f in Directory.GetFiles(Path.Combine(w, "daten"), "*.json")) File.Copy(f, Path.Combine(ziel, "daten", Path.GetFileName(f)));
        Kopiere(karte, Path.Combine(ziel, "massive", ordner)); Kopiere(Path.Combine(w, "spiel", "texte"), Path.Combine(ziel, "spiel", "texte"));
        using var ix = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(karte, "..", "index.json"))); File.WriteAllText(Path.Combine(ziel, "massive", "index.json"), "[" + string.Join(",", ix.RootElement.EnumerateArray().Where(e => e.GetProperty("ordner").GetString() == ordner).Select(e => e.GetRawText())) + "]");
        return ziel;
    }

    public static void Aufraeumen(string ordner)
    {
        try { Directory.Delete(ordner, true); } catch (IOException) { }
    }
}
