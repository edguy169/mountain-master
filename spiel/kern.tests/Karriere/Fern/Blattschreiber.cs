using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Fern;

/// <summary>Das Werkzeug: schreibt zu fertigen Karten ihr Etappenblatt nach daten/etappen. Ein Befehl für eine Karte oder für alle, siehe spiel/BERICHT_WM_E.md.</summary>
public static class Blattschreiber
{
    /// <param name="karte">Ordner der Karte, "alle" oder ein Teil des Namens.</param>
    public static int Lauf(string karte, string? ziel, bool ohneLinien, TextWriter aus)
    {
        string wurzel = Ort.Wurzel(); ziel ??= Path.Combine(wurzel, "daten", "etappen"); Directory.CreateDirectory(ziel); var orte = new[] { Path.Combine(wurzel, "massive"), Environment.GetEnvironmentVariable("MM_KARTEN") ?? "", Path.Combine(wurzel, "..", "mountain-master-maps"), Path.Combine(wurzel, "..", "edguy169", "mountain-master-maps") };
        var alle = File.Exists(Path.Combine(karte, "massiv.json")) ? new[] { Path.GetFullPath(karte) } : orte.Where(Directory.Exists).SelectMany(o => Directory.GetDirectories(o)).Where(d => File.Exists(Path.Combine(d, "massiv.json")) && File.Exists(Path.Combine(d, "routen.json")) && (karte == "alle" || Path.GetFileName(d).Contains(karte))).GroupBy(d => Path.GetFileName(d)).Select(g => Path.GetFullPath(g.First())).OrderBy(d => d, StringComparer.Ordinal).ToArray();
        if (alle.Length == 0) { aus.WriteLine($"Keine Karte gefunden: {karte}"); return 2; } int schlecht = 0; long summe = 0; var ganz = Stopwatch.StartNew(); using var k = new Spielkern(wurzel, 1); k.Starte();
        foreach (string d in alle)
        {
            var uhr = Stopwatch.StartNew(); var b = k.Betrete(d); double laden = uhr.Elapsed.TotalSeconds; if (k.Gelaende is null) { aus.WriteLine($"{Path.GetFileName(d)}: lädt nicht, {string.Join("; ", b.Meldungen.Take(3).Select(m => m.Schluessel))}"); schlecht++; continue; }
            var blatt = Etappenblaetter.Baue(k, !ohneLinien); byte[] roh = Blattdatei.Schreibe(blatt); File.WriteAllBytes(Path.Combine(ziel, Path.GetFileName(d) + Blattdatei.Endung), roh); summe += roh.Length;
            var hk = (byte[])blatt.Spalten["haken"]; if (hk.Any(x => x > 4)) aus.WriteLine($"   Haken über 4: {string.Join(", ", hk.Where(x => x > 4).GroupBy(x => x).Select(g => $"{g.Count()} mal {g.Key}"))}");
            aus.WriteLine($"{Path.GetFileName(d)}: {blatt.Routen.Count(r => r.Felder.Length > 1)} Routen, {blatt.Linien.Length} Linien, {blatt.N} von {blatt.KartenN} Feldern, {roh.Length / 1024.0:0} KB, {uhr.Elapsed.TotalSeconds:0.0} s (davon Karte laden {laden:0.0})");
        }
        aus.WriteLine($"{alle.Length - schlecht} Blätter, zusammen {summe / 1024.0 / 1024:0.0} MB, {ganz.Elapsed.TotalSeconds:0} s"); return schlecht == 0 ? 0 : 1;
    }
}
