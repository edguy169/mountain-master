using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Eine Probe, die in Python und in C# läuft und genau dasselbe ergeben muss. Ab S1 kommt jede übertragene Probe dazu.</summary>
public interface IProbe
{
    string Name { get; }
    /// <summary>Zeitgrenze aus P324 (klick, szene, kopf, gegend, spielstand) oder test.</summary>
    string Grenze { get; }
    /// <summary>Das Python-Gegenstück vom Hauptordner aus, es muss mit --json ein JSON mit "ergebnis" und "zeit_s" schreiben und mit --voll zusätzlich die ersten Werte.</summary>
    string PythonSkript { get; }
    /// <summary>Datei in referenz/ mit dem Python-Ergebnis (--voll), falls Python nicht da ist.</summary>
    string Referenz { get; }
    JsonObject Lauf(bool voll);
    /// <summary>Braucht das Python-Gegenstück numpy und scipy? Fehlen sie, gilt die Referenzdatei.</summary>
    bool BrauchtNumpy => false;
    /// <summary>
    /// Die Rechenvorlage in Python ist überholt, seit die Regeln an der Wirklichkeit geeicht sind (EICHEN-D). Verglichen wird dann mit dem festgehaltenen Stand des Spiels in referenz/.
    /// Ändert sich eine Regel mit Absicht, schreibt MM_REFERENZ_SCHREIBEN=1 den neuen Stand.
    /// </summary>
    bool NurReferenz => false;
}

public sealed record ProbenErgebnis(string Name, bool Gleich, bool PythonVerglichen, string PythonQuelle, double PythonSekunden, double CSharpSekunden, string Grenze, IReadOnlyList<string> Unterschiede)
{
    public double GrenzeSekunden => Grenzen.Von(Grenze);
    public bool RotZeit => PythonSekunden > GrenzeSekunden || CSharpSekunden > GrenzeSekunden;
    public bool Gruen => Gleich && !RotZeit;
}

/// <summary>Lässt eine Probe in Python und in C# laufen und vergleicht Ergebnis und Zeit (S0.6, P313, P324).</summary>
public static class Probenvergleich
{
    /// <summary>Alle Proben, die es im Projekt gibt (jede Klasse mit <see cref="IProbe"/>), nach Namen sortiert.</summary>
    public static readonly IReadOnlyList<IProbe> Proben = typeof(IProbe).Assembly.GetTypes()
        .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IProbe).IsAssignableFrom(t)).Select(t => (IProbe)Activator.CreateInstance(t)!)
        .OrderBy(p => p.Name, StringComparer.Ordinal).ToList();

    public static List<ProbenErgebnis> Alle(string wurzel, string? python, TextWriter aus, Tempo tempo, string? filter = null)
    {
        var r = new List<ProbenErgebnis>();
        foreach (var p in Proben.Where(p => filter is null || p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))) r.Add(Eine(p, wurzel, python, aus, tempo));
        return r;
    }

    public static ProbenErgebnis Eine(IProbe p, string wurzel, string? python, TextWriter aus, Tempo tempo)
    {
        string? exe = python ?? PythonFinden();
        bool live = !p.NurReferenz && exe is not null && File.Exists(Path.Combine(wurzel, p.PythonSkript)) && (!p.BrauchtNumpy || HatNumpy(exe));
        // Mit Python läuft die kurze Fassung. Ohne Python wird gegen die Datei in referenz/ verglichen, die Python mit --voll geschrieben hat.
        bool voll = !live;

        var uhr = Stopwatch.StartNew();
        JsonObject cs = p.Lauf(voll);
        uhr.Stop();
        double csSek = uhr.Elapsed.TotalSeconds;
        if (p.NurReferenz && Environment.GetEnvironmentVariable("MM_REFERENZ_SCHREIBEN") == "1")
        {
            var neu = new JsonObject { ["ergebnis"] = cs.DeepClone(), ["zeit_s"] = Math.Round(csSek, 3) };
            foreach (string ordner in new[] { Path.Combine(wurzel, "spiel", "kern.tests", "referenz"), Path.Combine(AppContext.BaseDirectory, "referenz") }) File.WriteAllText(Path.Combine(ordner, p.Referenz), neu.ToJsonString() + "\n");
        }

        JsonNode? py;
        double pySek;
        string quelle;
        if (live)
        {
            (py, pySek) = PythonLaufen(exe!, Path.Combine(wurzel, p.PythonSkript), wurzel);
            quelle = $"Python live ({exe})";
        }
        else
        {
            string ref_ = Path.Combine(AppContext.BaseDirectory, "referenz", p.Referenz);
            if (!File.Exists(ref_)) throw new FileNotFoundException("Referenzdatei fehlt: " + ref_);
            var doc = JsonNode.Parse(File.ReadAllText(ref_))!;
            py = doc["ergebnis"]; pySek = doc["zeit_s"]!.GetValue<double>();
            quelle = p.NurReferenz ? "festgehaltener Stand des Spiels, ohne Python" : "Referenzdatei (Python nicht gefunden, Zeit stammt vom Rechner, der sie schrieb)";
        }
        tempo.Eintragen($"Probe {p.Name} in C#", p.Grenze, csSek);
        tempo.Eintragen($"Probe {p.Name} in Python", p.Grenze, pySek);
        var unterschiede = new List<string>();
        Vergleiche(py, cs, "", unterschiede);
        var erg = new ProbenErgebnis(p.Name, unterschiede.Count == 0, live, quelle, pySek, csSek, p.Grenze, unterschiede);
        aus.WriteLine($"{(erg.Gruen ? "ok  " : "ROT ")} Probe {p.Name,-12} Ergebnis {(erg.Gleich ? "gleich" : "VERSCHIEDEN")}, Python {pySek,7:0.00} s, C# {csSek,7:0.00} s (Grenze {p.Grenze} {erg.GrenzeSekunden:0.###} s)");
        aus.WriteLine($"     Python-Seite: {quelle}");
        foreach (string u in unterschiede.Take(10)) aus.WriteLine("     " + u);
        if (unterschiede.Count > 10) aus.WriteLine($"     ... und {unterschiede.Count - 10} weitere Unterschiede");
        return erg;
    }

    private static bool HatNumpy(string exe)
    {
        var psi = new ProcessStartInfo(exe) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        if (exe == "py") psi.ArgumentList.Add("-3");
        psi.ArgumentList.Add("-c"); psi.ArgumentList.Add("import numpy, scipy.sparse.csgraph");
        using var p = Process.Start(psi);
        return p is not null && p.WaitForExit(60000) && p.ExitCode == 0;
    }

    public static string? PythonFinden()
    {
        foreach (var (exe, arg) in new[] { ("python3", "--version"), ("python", "--version"), ("py", "-3 --version") })
        {
            try
            {
                var psi = new ProcessStartInfo(exe, arg) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
                using var pr = Process.Start(psi);
                if (pr is null) continue;
                pr.WaitForExit(5000);
                if (pr.ExitCode == 0) return exe == "py" ? "py" : exe;
            }
            catch (System.ComponentModel.Win32Exception) { }
        }
        return null;
    }

    private static (JsonNode? Ergebnis, double Sekunden) PythonLaufen(string exe, string skript, string wurzel)
    {
        var psi = new ProcessStartInfo(exe)
        {
            WorkingDirectory = wurzel, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
        };
        if (exe == "py") psi.ArgumentList.Add("-3");
        psi.ArgumentList.Add("-X"); psi.ArgumentList.Add("utf8");
        psi.ArgumentList.Add(skript); psi.ArgumentList.Add("--json");
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("Python ließ sich nicht starten");
        var err = p.StandardError.ReadToEndAsync();
        string aus = p.StandardOutput.ReadToEnd();
        if (!p.WaitForExit((int)(Grenzen.TestSekunden * 1000))) { p.Kill(true); throw new TimeoutException("Python lief länger als 20 Minuten"); }
        if (p.ExitCode != 0) throw new InvalidOperationException($"Python endete mit Fehler {p.ExitCode}: {err.Result}");
        var doc = JsonNode.Parse(aus)!;
        return (doc["ergebnis"], doc["zeit_s"]!.GetValue<double>());
    }

    /// <summary>Vergleicht zwei JSON-Bäume Wert für Wert. Jeder Unterschied kommt mit dem Pfad dorthin in die Liste.</summary>
    public static void Vergleiche(JsonNode? a, JsonNode? b, string pfad, List<string> unterschiede)
    {
        if (a is null || b is null)
        {
            if (!(a is null && b is null)) unterschiede.Add($"{Wo(pfad)}: Python {Kurz(a)}, C# {Kurz(b)}");
            return;
        }
        switch (a)
        {
            case JsonObject oa when b is JsonObject ob:
                foreach (var k in oa.Select(x => x.Key).Union(ob.Select(x => x.Key)))
                {
                    bool ha = oa.ContainsKey(k), hb = ob.ContainsKey(k);
                    if (ha && hb) Vergleiche(oa[k], ob[k], pfad + "/" + k, unterschiede);
                    else unterschiede.Add($"{Wo(pfad + "/" + k)}: {(ha ? "nur in Python" : "nur in C#")}");
                }
                return;
            case JsonArray aa when b is JsonArray ab:
                if (aa.Count != ab.Count) unterschiede.Add($"{Wo(pfad)}: Python {aa.Count} Werte, C# {ab.Count}");
                for (int i = 0; i < Math.Min(aa.Count, ab.Count); i++) Vergleiche(aa[i], ab[i], $"{pfad}[{i}]", unterschiede);
                return;
            case JsonValue va when b is JsonValue vb:
                if (va.ToJsonString() != vb.ToJsonString()) unterschiede.Add($"{Wo(pfad)}: Python {va.ToJsonString()}, C# {vb.ToJsonString()}");
                return;
            default:
                unterschiede.Add($"{Wo(pfad)}: verschiedene Form (Python {Kurz(a)}, C# {Kurz(b)})");
                return;
        }
    }

    private static string Wo(string pfad) => pfad.Length == 0 ? "(Ergebnis)" : pfad;
    private static string Kurz(JsonNode? n) => n is null ? "fehlt" : n.ToJsonString() is { Length: > 40 } s ? s[..40] + "..." : n.ToJsonString();
}
