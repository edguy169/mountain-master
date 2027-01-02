using System.Diagnostics;
using System.Reflection;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Markiert eine Prüfung. <see cref="Grenze"/> ist die Zeitgrenze aus P324 (klick, szene, kopf, gegend, spielstand) oder test (20 Minuten).</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class PruefungAttribute : Attribute
{
    public string Grenze { get; }
    public PruefungAttribute(string grenze = "test") => Grenze = grenze;
}

/// <summary>Schlägt eine Prüfung fehl, kommt es mit einem Satz in einfachen Worten hierher.</summary>
public sealed class PruefungFehlt : Exception
{
    public PruefungFehlt(string text) : base(text) { }
}

/// <summary>Hier fehlt etwas, ohne das die Prüfung nicht laufen kann, etwa eine Karte aus dem Kartenprojekt. Sie zählt dann weder als grün noch als rot, steht aber da.</summary>
public sealed class PruefungFaelltAus : Exception
{
    public PruefungFaelltAus(string text) : base(text) { }
}

public static class Ist
{
    public static void Wahr(bool bedingung, string text) { if (!bedingung) throw new PruefungFehlt(text); }

    public static void Gleich<T>(T erwartet, T ist, string text)
    {
        if (!EqualityComparer<T>.Default.Equals(erwartet, ist)) throw new PruefungFehlt($"{text} (erwartet {erwartet}, gefunden {ist})");
    }

    public static void Folge<T>(IReadOnlyList<T> erwartet, IReadOnlyList<T> ist, string text)
    {
        if (erwartet.Count != ist.Count) throw new PruefungFehlt($"{text} (erwartet {erwartet.Count} Werte, gefunden {ist.Count})");
        for (int i = 0; i < erwartet.Count; i++)
            if (!EqualityComparer<T>.Default.Equals(erwartet[i], ist[i])) throw new PruefungFehlt($"{text} (an Stelle {i} erwartet {erwartet[i]}, gefunden {ist[i]})");
    }

    public static T Wirft<T>(Action a, string text) where T : Exception
    {
        try { a(); }
        catch (T e) { return e; }
        catch (Exception e) { throw new PruefungFehlt($"{text} (falscher Fehler {e.GetType().Name}: {e.Message})"); }
        throw new PruefungFehlt($"{text} (es kam kein Fehler)");
    }

    public static void Enthaelt(string heu, string nadel, string text)
    {
        if (!heu.Contains(nadel, StringComparison.Ordinal)) throw new PruefungFehlt($"{text} (gesucht '{nadel}' in '{heu}')");
    }
}

/// <summary>Läuft alle Prüfungen (Methoden mit [Pruefung]) und schreibt die Zeit jeder einzelnen mit. Rot ist alles über der Grenze.</summary>
public static class PruefungLauf
{
    public static (int Gruen, int Rot, int Aus, Tempo Tempo) Alle(Func<string, bool>? filter = null, TextWriter? aus = null)
    {
        aus ??= Console.Out;
        var tempo = new Tempo();
        int gruen = 0, rot = 0, faelltAus = 0;
        var methoden = Assembly.GetExecutingAssembly().GetTypes()
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static).Select(m => (t, m, a: m.GetCustomAttribute<PruefungAttribute>())))
            .Where(x => x.a is not null)
            .OrderBy(x => x.t.Name, StringComparer.Ordinal).ThenBy(x => x.m.MetadataToken)
            .ToList();
        foreach (var (typ, m, attr) in methoden)
        {
            string name = $"{typ.Name}.{m.Name}";
            if (filter is not null && !filter(name)) continue;
            var uhr = Stopwatch.StartNew();
            string? fehler = null;
            try { m.Invoke(null, null); }
            catch (TargetInvocationException e) when (e.InnerException is PruefungFaelltAus) { aus.WriteLine($"fällt aus {name}: {e.InnerException.Message}"); faelltAus++; continue; }
            catch (TargetInvocationException a) { Exception e = a; while (e is TargetInvocationException && e.InnerException?.InnerException is not null && e.InnerException is TargetInvocationException) e = e.InnerException;   // Prüfungen rufen oft über Spiegelung
                fehler = e.InnerException is PruefungFehlt ? e.InnerException.Message : $"{e.InnerException?.GetType().Name}: {e.InnerException?.Message}\n{string.Join('\n', (e.InnerException?.StackTrace ?? "").Split('\n').Take(4))}"; }
            uhr.Stop();
            var z = new Zeitmessung(name, attr!.Grenze, uhr.Elapsed.TotalSeconds);
            tempo.Eintragen(name, attr.Grenze, z.Sekunden);
            bool ok = fehler is null && !z.Rot;
            if (ok) gruen++; else rot++;
            aus.WriteLine($"{(ok ? "ok   " : "ROT  ")} {name,-56} {z.Sekunden,8:0.000} s{(z.Rot ? $"  (über der Grenze {z.GrenzeSekunden:0.###} s)" : "")}");
            if (fehler is not null) aus.WriteLine("       " + fehler);
        }
        return (gruen, rot, faelltAus, tempo);
    }
}
