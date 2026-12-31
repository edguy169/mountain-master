using System.Runtime.InteropServices;
using MountainMaster.Kern;

namespace MountainMaster.Fenster;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        string wurzel = Wurzel(args);
        // Spielstände und Einstellungen liegen dort, wo man sie sucht: %APPDATA%\Mountain Master. Der Zwischenspeicher des Fensters bleibt im alten Ordner.
        string zwischenOrdner = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MountainMaster");
        string datenOrdner = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mountain Master");
        var log = new Protokoll(Path.Combine(wurzel, "spiel", "windows_lauf.txt"));
        log.FangeAbstuerzeAb();
        // Fehler im Fenster landen damit bei UnhandledException und nicht in einem Dialog, das Protokoll wird vorher geschrieben
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        log.Zeile($"Fenster gestartet, {RuntimeInformation.OSDescription}, {RuntimeInformation.FrameworkDescription}");
        log.Zeile($"Hauptordner {wurzel}");
        try { Umzug(zwischenOrdner, datenOrdner); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log.Zeile($"Alte Spielstände nicht übernommen: {e.Message}"); }
        log.Zeile($"Spielstände in {datenOrdner}");
        using var kern = new Spielkern(wurzel, null, null, datenOrdner);
        Application.Run(new Hauptfenster(kern, log, wurzel, zwischenOrdner));
        log.Schreibe();
        return 0;
    }

    /// <summary>Beim ersten Start mit dem neuen Ordner kommen alte Spielstände und Einstellungen mit. Die alten Dateien bleiben liegen, überschrieben wird nie etwas.</summary>
    private static void Umzug(string alt, string neu)
    {
        if (Directory.Exists(neu)) return;
        Directory.CreateDirectory(neu);
        if (!Directory.Exists(alt)) return;
        foreach (string datei in Directory.GetFiles(alt)) File.Copy(datei, Path.Combine(neu, Path.GetFileName(datei)), overwrite: false);
        string staende = Path.Combine(alt, "spielstaende"); if (!Directory.Exists(staende)) return;
        string ziel = Path.Combine(neu, "spielstaende"); Directory.CreateDirectory(ziel);
        foreach (string datei in Directory.GetFiles(staende)) File.Copy(datei, Path.Combine(ziel, Path.GetFileName(datei)), overwrite: false);
    }

    /// <summary>Der Hauptordner des Repos (mit daten und massive): --repo PFAD oder von der Programmdatei aus nach oben gesucht.</summary>
    private static string Wurzel(string[] args)
    {
        int i = Array.IndexOf(args, "--repo");
        if (i >= 0 && i + 1 < args.Length) return Path.GetFullPath(args[i + 1]);
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "daten")) && Directory.Exists(Path.Combine(d.FullName, "spiel"))) return d.FullName;
        return Directory.GetCurrentDirectory();
    }
}
