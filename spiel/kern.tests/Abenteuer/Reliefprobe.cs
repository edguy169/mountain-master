using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;

namespace MountainMaster.Tests.Abenteuer;

/// <summary>Zeichnet die Reliefkarten aller Abenteuer in einen Ordner, zum Ansehen (S8.2).</summary>
public static class Reliefprobe
{
    public static int Lauf(string ordner, TextWriter aus)
    {
        Directory.CreateDirectory(ordner); var k = new Spielkern(Ort.Wurzel(), 1); k.Starte();
        foreach (var (ziel, name, _) in k.Abenteuerliste)
        {
            var a = System.Diagnostics.Stopwatch.StartNew(); var karte = k.Abenteuerkarte(ziel); long lesen = a.ElapsedMilliseconds; var p = Enumerable.Range(0, 200).Select(i => karte.Lage(karte.LaengeKm * i / 199)).ToArray();
            foreach (var (wie, px, py) in new[] { ("klein", 716, 720), ("gross", 1000, 980) }) { a.Restart(); var bild = Reliefbild.Png(karte, Kartenausschnitt.Um(p.Min(x => x.X), p.Min(x => x.Y), p.Max(x => x.X), p.Max(x => x.Y), px, py, .12)); aus.WriteLine($"{name}, {wie}: Karte {lesen} ms, Bild {a.ElapsedMilliseconds} ms, {bild.Length / 1024} KB"); File.WriteAllBytes(Path.Combine(ordner, karte.Ordner + "_" + wie + ".png"), bild); }
            // Der weiche Rand liegt als Maske daneben, einmal die ganze Strecke und dreimal die Umgebung
            void Mit(string wie, Kartenausschnitt aus2) { a.Restart(); var rand = Reliefbild.Rand(karte, aus2); aus.WriteLine($"{name}, {wie}: Rand {a.ElapsedMilliseconds} ms, {rand.Length / 1024} KB"); File.WriteAllBytes(Path.Combine(ordner, karte.Ordner + "_" + wie + ".png"), Reliefbild.Png(karte, aus2)); if (rand.Length > 0) File.WriteAllBytes(Path.Combine(ordner, karte.Ordner + "_" + wie + "_rand.png"), rand); }
            Mit("ganz", Kartenausschnitt.Um(p.Min(x => x.X), p.Min(x => x.Y), p.Max(x => x.X), p.Max(x => x.Y), 1000, 980, .12)); foreach (int teil in new[] { 0, 50, 100 }) { var (x, y) = karte.Lage(karte.LaengeKm * teil / 100); double halb = Math.Clamp(karte.LaengeKm * 60, 8000, 90000); Mit("nah" + teil, Kartenausschnitt.Um(x - halb, y - halb, x + halb, y + halb, 1000, 980, 0)); }
        }
        return 0;
    }
}
