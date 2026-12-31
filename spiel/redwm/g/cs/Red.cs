using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Ereignisse;

namespace MountainMaster.Tests.RedWM;

public static partial class Red
{
    static string? Option(string[] a, string name) { int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
    public static int Lauf(string[] a)
    {
        Directory.SetCurrentDirectory(Ort.Wurzel(Option(a, "--repo")));
        switch (a.Length > 1 ? a[1] : "")
        {
            case "ziel": Ziel(Option(a, "--faelle") ?? ""); return 0;
            case "lesen": Lesen(int.Parse(Option(a, "--saat") ?? "1"), int.Parse(Option(a, "--jahre") ?? "38"), int.Parse(Option(a, "--leute") ?? "300"), Option(a, "--nach")!); return 0;
            case "deckung": Deckung(int.Parse(Option(a, "--saat") ?? "1"), int.Parse(Option(a, "--jahre") ?? "38"), int.Parse(Option(a, "--leute") ?? "300"), Option(a, "--nach")!); return 0;
        }
        return 2;
    }

    /// <summary>Eine Karriere mit dem Testspieler der Ereignisprobe, dabei jeder gebaute Text gezählt.</summary>
    static void Deckung(int saat, int jahre, int leute, string nach)
    {
        var zahl = new Dictionary<string, int>(StringComparer.Ordinal);
        var werte = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        RedMarke.Hoert = (s, w) =>
        {
            if (!s.StartsWith("karriere_")) return;
            lock (zahl)
            {
                zahl[s] = zahl.GetValueOrDefault(s) + 1;
                if (!werte.TryGetValue(s, out var h)) werte[s] = h = new();
                foreach (var (k, v) in w)
                {
                    if (v.StartsWith('@')) { var i = v[1..].Split('|')[0]; zahl[i] = zahl.GetValueOrDefault(i) + 1; }
                    if (h.Count < 40) h.Add(k + "=" + v);
                }
            }
        };
        void Schreibe() { lock (zahl) File.WriteAllText(nach, JsonSerializer.Serialize(zahl.ToDictionary(x => x.Key, x => new { zahl = x.Value, werte = werte.GetValueOrDefault(x.Key)?.ToArray() ?? Array.Empty<string>() }))); }
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        try { Ereignisprobe.Lauf(saat, jahre, leute, "", new Halter(() => { Schreibe(); if (uhr.Elapsed.TotalMinutes > 17) throw new PruefungFehlt("Zeit um"); })); }
        catch (Exception e) { Console.WriteLine("ENDE: " + e.GetType().Name + " " + e.Message.Split('\n')[0]); Console.WriteLine(e.StackTrace); }
        Schreibe();
        Console.WriteLine($"fertig nach {uhr.Elapsed.TotalSeconds:0} s, {zahl.Count} Schlüssel");
    }

    /// <summary>Gibt die Jahreszeilen der Probe weiter und speichert dabei den Zwischenstand.</summary>
    sealed class Halter(Action jeZeile) : TextWriter
    {
        public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;
        public override void WriteLine(string? s) { Console.WriteLine(s); if (s?.Length > 4 && char.IsDigit(s[0])) jeZeile(); }
    }
}
