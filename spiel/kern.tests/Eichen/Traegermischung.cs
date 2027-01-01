using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Karriere;

namespace MountainMaster.Tests.Eichen;

/// <summary>
/// Wem die Expeditionen an Achttausendern gehören, gezählt in der Welt ohne Spieler und nicht von Hand gewählt (EICHEN-O Punkt 5). <see cref="Zaehle"/> lässt die Welt in Stücken laufen, damit kein Lauf über 20 Minuten dauert, <see cref="Lose"/> nimmt das Ergebnis für die Messung.
/// </summary>
public static class Traegermischung
{
    private static readonly string Tabelle = Path.Combine("spiel", "kern.tests", "Eichen", "traegerschaft.json");
    private static readonly Lazy<(int Jahr, double[] Anteil)[]> Gezaehlt = new(() => { using var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(Ort.Wurzel(), Tabelle))); return d.RootElement.GetProperty("je_jahr").EnumerateObject().Select(j => (int.Parse(j.Name, CultureInfo.InvariantCulture), j.Value.EnumerateArray().Select(x => x.GetDouble()).ToArray())).ToArray(); });
    /// <summary>Die Anteile fünf Jahre davor bis fünf danach, in der Reihenfolge von <see cref="Traegerschaft"/>.</summary>
    public static double[] Anteile(int jahr)
    {
        var s = new double[3]; foreach (var (j, a) in Gezaehlt.Value) if (Math.Abs(j - jahr) <= 5) for (int i = 0; i < 3; i++) s[i] += a[i]; double ganz = s.Sum(); if (ganz <= 0) throw new ArgumentException($"um {jahr} ist nichts gezählt"); return s.Select(x => x / ganz).ToArray();
    }
    public static Traegerschaft Lose(string berg, int nr, int jahr) { double x = new Zufall($"wem|{berg}|{nr}").Random(); var a = Anteile(jahr); return (Traegerschaft)(x < a[0] ? 0 : x < a[0] + a[1] ? 1 : 2); }

    /// <param name="ordner">Hier liegen die Zählung und der Stand der Welt, damit der nächste Lauf weitermacht.</param>
    public static int Zaehle(string ordner, int bis, double minuten, long saat, TextWriter aus)
    {
        Directory.CreateDirectory(ordner); string stand = Path.Combine(ordner, $"welt_{saat}.json"), liste = Path.Combine(ordner, $"fahrten_{saat}.csv"); Karrierewelt k;
        if (File.Exists(stand)) { var kern = KletterHilfe.Neu(99); kern.Uebernehme(SpielstandDatei.Laden(stand).Spielstand); k = kern.Karrierewelt!; } else k = Weltprobe.Neu(1000, saat);
        var zeilen = new List<string>(); k.Verteiler.Hoere<Meldung>("pruefung", m => { if (m is FahrtBeginnt { Fahrt: var f } && f.Art == Fahrtart.Expedition && k.Regeln.Berge.Finde(f.Ziel) is { Hoehe: >= 8000 } b) zeilen.Add(string.Join(';', k.Heute.Year, b.Id, k.Expeditionen.GehoertWem(f.Nr), f.Leute.Count, k.Expeditionen.Von(f.Nr)?.Art.ToString() ?? "", k.Expeditionen.Von(f.Nr)?.HochtraegerZahl ?? 0)); });
        var uhr = System.Diagnostics.Stopwatch.StartNew(); double laengstes = 0; while (k.Heute.Year <= bis && uhr.Elapsed.TotalMinutes + laengstes < minuten) { double ab = uhr.Elapsed.TotalMinutes; int j = k.Heute.Year; Weltprobe.Laufe(k, new DateOnly(j + 1, 1, 1)); File.AppendAllLines(liste, zeilen); zeilen.Clear(); SpielstandDatei.Speichern(stand, k.Kern.Speicherstand()); laengstes = Math.Max(laengstes, uhr.Elapsed.TotalMinutes - ab); aus.WriteLine($"{j} fertig nach {uhr.Elapsed.TotalMinutes:0.0} Minuten"); aus.Flush(); }
        return 0;
    }
}
