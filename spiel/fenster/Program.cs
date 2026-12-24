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
        string datenOrdner = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MountainMaster");
        var log = new Protokoll(Path.Combine(wurzel, "spiel", "windows_lauf.txt"));
        log.FangeAbstuerzeAb();
        // Fehler im Fenster landen damit bei UnhandledException und nicht in einem Dialog, das Protokoll wird vorher geschrieben
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        log.Zeile($"Fenster gestartet, {RuntimeInformation.OSDescription}, {RuntimeInformation.FrameworkDescription}");
        log.Zeile($"Hauptordner {wurzel}");
        using var kern = new Spielkern(wurzel, null, null, datenOrdner);
        string oberflaeche = Path.Combine(wurzel, "spiel", "oberflaeche");
        Application.Run(new Hauptfenster(kern, log, oberflaeche, datenOrdner));
        log.Schreibe();
        return 0;
    }

    /// <summary>Der Hauptordner des Repos (mit daten und massive): --repo PFAD oder von der Programmdatei aus nach oben gesucht.</summary>
    private static string Wurzel(string[] args)
    {
        int i = Array.IndexOf(args, "--repo");
        if (i >= 0 && i + 1 < args.Length) return Path.GetFullPath(args[i + 1]);
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "daten")) && Directory.Exists(Path.Combine(d.FullName, "massive"))) return d.FullName;
        return Directory.GetCurrentDirectory();
    }
}
