using System.Diagnostics;
using MountainMaster.Fenster;

namespace MountainMaster.Tests;

/// <summary>S6.0: Das Fensterprotokoll sammelt im Speicher und schreibt einmal, beim Schließen oder nach einem Absturz.</summary>
public static class ProtokollTests
{
    private static string NeuerPfad() => Path.Combine(Path.GetTempPath(), "mm_protokoll_" + Guid.NewGuid().ToString("N")[..8] + ".txt");

    [Pruefung]
    public static void Das_Protokoll_schreibt_erst_beim_Schliessen_und_nur_einmal()
    {
        string pfad = NeuerPfad();
        try
        {
            File.WriteAllText(pfad, "von start.bat\n");
            var log = new Protokoll(pfad);
            for (int i = 0; i < 500; i++) log.Zeile("Klick " + i);
            log.Zeit("Gegend laden", 6, 5);
            Ist.Gleich("von start.bat\n", File.ReadAllText(pfad), "vor dem Schließen steht nichts Neues in der Datei");
            log.Schreibe();
            var zeilen = File.ReadAllLines(pfad);
            Ist.Gleich(502, zeilen.Length, "alle Zeilen stehen hinter dem, was schon da war");
            Ist.Wahr(zeilen[1].EndsWith("Klick 0") && zeilen[500].EndsWith("Klick 499") && zeilen[501].Contains("ROT  Gegend laden"), "in der richtigen Reihenfolge");
            log.Zeile("zu spät");
            log.Schreibe();
            Ist.Gleich(502, File.ReadAllLines(pfad).Length, "ein zweites Mal schreibt es nicht");
        }
        finally { File.Delete(pfad); }
    }

    [Pruefung]
    public static void Ein_langes_Spiel_laesst_das_Protokoll_nicht_wachsen()
    {
        string pfad = NeuerPfad();
        try
        {
            var log = new Protokoll(pfad);
            for (int i = 0; i < 100_000; i++) log.Zeile("Klick " + i);
            log.Schreibe();
            var zeilen = File.ReadAllLines(pfad);
            Ist.Gleich(Protokoll.Anfang + Protokoll.Ende + 1, zeilen.Length, "Anfang, Ende und eine Zeile dazwischen");
            Ist.Wahr(zeilen[^1].EndsWith("Klick 99999"), "das Neueste ist da");
            Ist.Wahr(zeilen[Protokoll.Anfang].Contains("95000 Zeilen weggelassen"), "es steht da, was fehlt: " + zeilen[Protokoll.Anfang]);
        }
        finally { File.Delete(pfad); }
    }

    [Pruefung]
    public static void Nach_einem_Absturz_steht_das_Protokoll_trotzdem_da()
    {
        string pfad = NeuerPfad();
        try
        {
            var start = new ProcessStartInfo("dotnet") { RedirectStandardError = true, RedirectStandardOutput = true, UseShellExecute = false };
            foreach (string a in new[] { typeof(ProtokollTests).Assembly.Location, "protokoll-absturz", "--pfad", pfad }) start.ArgumentList.Add(a);
            using var p = Process.Start(start)!;
            p.StandardError.ReadToEndAsync();
            Ist.Wahr(p.WaitForExit(30_000), "das abstürzende Programm endet");
            Ist.Wahr(p.ExitCode != 0, "es ist wirklich abgestürzt");
            string text = File.Exists(pfad) ? File.ReadAllText(pfad) : "";
            Ist.Enthaelt(text, "Klick 99", "was vor dem Absturz war, steht da");
            Ist.Enthaelt(text, "ROT  ABSTURZ", "der Absturz steht da");
            Ist.Enthaelt(text, "mit Absicht", "und der Grund");
        }
        finally { File.Delete(pfad); }
    }

    /// <summary>Läuft im eigenen Prozess: schreibt Zeilen und stürzt dann in einem anderen Faden ab, wie es im Spiel passieren kann.</summary>
    public static int StuerzeAb(string pfad)
    {
        var log = new Protokoll(pfad);
        log.FangeAbstuerzeAb();
        for (int i = 0; i < 100; i++) log.Zeile("Klick " + i);
        var faden = new Thread(() => throw new InvalidOperationException("mit Absicht"));
        faden.Start();
        faden.Join();
        return 0;
    }
}
