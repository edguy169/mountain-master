using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Fern;

/// <summary>Das Werkzeug: schreibt zu fertigen Karten ihr Etappenblatt nach daten/etappen. Ein Befehl für eine Karte oder für alle, siehe spiel/BERICHT_WM_E.md.</summary>
public static class Blattschreiber
{
    /// <param name="karte">Ordner der Karte, "alle" oder ein Teil des Namens.</param>
    public static int Lauf(string karte, string? ziel, bool ohneLinien, TextWriter aus, bool nurNeue = false, bool nurBlicke = false, bool nurWege = false, bool nurStand = false, bool nurRichtung = false)
    {
        string wurzel = Ort.Wurzel(); ziel ??= Path.Combine(wurzel, "daten", "etappen"); Directory.CreateDirectory(ziel); var orte = new[] { Path.Combine(wurzel, "massive"), Environment.GetEnvironmentVariable("MM_KARTEN") ?? "", Path.Combine(wurzel, "..", "mountain-master-maps"), Path.Combine(wurzel, "..", "edguy169", "mountain-master-maps") };
        var alle = File.Exists(Path.Combine(karte, "massiv.json")) ? new[] { Path.GetFullPath(karte) } : orte.Where(Directory.Exists).SelectMany(o => Directory.GetDirectories(o)).Where(d => File.Exists(Path.Combine(d, "massiv.json")) && File.Exists(Path.Combine(d, "routen.json")) && (karte == "alle" || Path.GetFileName(d).Contains(karte))).GroupBy(d => Path.GetFileName(d)).Select(g => Path.GetFullPath(g.First())).OrderBy(d => d, StringComparer.Ordinal).ToArray();
        if (alle.Length == 0) { aus.WriteLine($"Keine Karte gefunden: {karte}"); return 2; } int schlecht = 0; long summe = 0; var ganz = Stopwatch.StartNew(); using var k = new Spielkern(wurzel, 1); k.Starte();
        foreach (string d in alle)
        {
            // Schon da und aus dieser Fassung der Karte? Dann muss es nicht noch einmal sein
            string datei = Path.Combine(ziel, Path.GetFileName(d) + Blattdatei.Endung); string stand = Etappenblaetter.Kartenstand(d); if (nurNeue && File.Exists(datei) && Blattdatei.LiesKopf(File.ReadAllBytes(datei)).Kartenstand == stand) { summe += new FileInfo(datei).Length; continue; }
            // Auf der Karte haben sich nur Namen geändert: dasselbe Blatt mit der neuen Prüfzahl. Wer das nimmt, hat vorher verglichen, dass sonst alles gleich ist (KARTEN-S 7)
            if (nurStand) { byte[] neu = Blattdatei.Schreibe(Blattdatei.Lies(File.ReadAllBytes(datei)).MitStand(stand)); File.WriteAllBytes(datei, neu); summe += neu.Length; aus.WriteLine($"{Path.GetFileName(d)}: nur die Prüfzahl"); continue; }
            var uhr = Stopwatch.StartNew(); var b = k.Betrete(d); double laden = uhr.Elapsed.TotalSeconds; if (k.Gelaende is null) { aus.WriteLine($"{Path.GetFileName(d)}: lädt nicht, {string.Join("; ", b.Meldungen.Take(3).Select(m => m.Schluessel))}"); schlecht++; continue; }
            if (nurRichtung) { byte[] neu = Blattdatei.Schreibe(Blattdatei.Lies(File.ReadAllBytes(datei)).MitRichtung(k.Gelaende.LawinenRichtung)); File.WriteAllBytes(datei, neu); summe += neu.Length; continue; }
            Etappenblatt blatt; try { blatt = (nurWege ? Etappenblaetter.BaueMitWegen(k, Blattdatei.Lies(File.ReadAllBytes(datei))) : nurBlicke ? Etappenblaetter.BaueMitLinienAus(k, Blattdatei.Lies(File.ReadAllBytes(datei)), t => aus.WriteLine("   " + t)) : Etappenblaetter.Baue(k, !ohneLinien, t => aus.WriteLine("   " + t))).MitStand(stand); } catch (InvalidDataException e) { aus.WriteLine($"{Path.GetFileName(d)}: KEIN BLATT, {e.Message}"); schlecht++; continue; } byte[] roh = Blattdatei.Schreibe(blatt); File.WriteAllBytes(datei, roh); summe += roh.Length;
            var hk = (byte[])blatt.Spalten["haken"]; if (hk.Any(x => x > 4)) aus.WriteLine($"   Haken über 4: {string.Join(", ", hk.Where(x => x > 4).GroupBy(x => x).Select(g => $"{g.Count()} mal {g.Key}"))}");
            aus.WriteLine($"{Path.GetFileName(d)}: {blatt.Routen.Count(r => r.Felder.Length > 1)} Routen, {blatt.Linien.Length} Linien, {blatt.N} von {blatt.KartenN} Feldern, {roh.Length / 1024.0:0} KB, {uhr.Elapsed.TotalSeconds:0.0} s (davon Karte laden {laden:0.0})");
        }
        aus.WriteLine($"{alle.Length - schlecht} Blätter, zusammen {summe / 1024.0 / 1024:0.0} MB, {ganz.Elapsed.TotalSeconds:0} s"); return schlecht == 0 ? 0 : 1;
    }

    /// <summary>Was in einem Blatt steht, zum Nachsehen.</summary>
    public static void Zeige(string datei, TextWriter aus)
    {
        var b = Blattdatei.Lies(File.ReadAllBytes(datei)); aus.WriteLine($"{b.Name}: {b.Routen.Length} Routen, {b.Linien.Length} Linien, {b.Einblicke.Length} Einblicke, {b.N} Felder");
        foreach (var z in b.Linien.GroupBy(l => l.Ziel).OrderBy(z => z.Key, StringComparer.Ordinal))
            aus.WriteLine($"  {z.Key}: {z.Count()} Linien, Fels {string.Join(" ", z.GroupBy(l => Math.Max(l.Fels, l.Eis)).OrderBy(x => x.Key).Select(x => $"{x.Key}:{x.Count()}"))}, Gefahr {string.Join(" ", z.GroupBy(l => l.Gefahr).OrderBy(x => x.Key).Select(x => $"{x.Key}:{x.Count()}"))}, Höhenmeter {z.Min(l => l.Hoehenmeter):0} bis {z.Max(l => l.Hoehenmeter):0}, Stunden {z.Min(l => l.Stunden):0} bis {z.Max(l => l.Stunden):0}, in der Wand {z.Count(l => l.InDerWand)}");
    }
}
