using System.Diagnostics;

namespace MountainMaster.Kern;

/// <summary>Wartezeiten aus P324 (Startwerte), gemessen auf dem PC des Entwicklers. Dazu die Grenze für einen Test (20 Minuten, Coding-Plan).</summary>
public static class Grenzen
{
    public const double KlickSekunden = 0.2;      // Klick bis die Seite steht
    public const double SzeneSekunden = 1.0;      // nächste Szene am Berg
    public const double KopfSekunden = 0.5;       // ein neuer Kopf
    public const double GegendSekunden = 5.0;     // eine Gegend laden
    public const double SpielstandSekunden = 10.0; // einen Spielstand laden
    public const double TestSekunden = 1200.0;    // kein Test darf länger laufen

    public static double Von(string name) => name switch
    {
        "klick" => KlickSekunden,
        "szene" => SzeneSekunden,
        "kopf" => KopfSekunden,
        "gegend" => GegendSekunden,
        "spielstand" => SpielstandSekunden,
        "test" => TestSekunden,
        _ => throw new ArgumentException($"Unbekannte Grenze '{name}'", nameof(name)),
    };
}

/// <summary>Eine gemessene Zeit mit ihrer Grenze. Rot ist alles darüber.</summary>
public sealed record Zeitmessung(string Name, string Grenze, double Sekunden)
{
    public double GrenzeSekunden => Grenzen.Von(Grenze);
    public bool Rot => Sekunden > GrenzeSekunden;
    public override string ToString() => $"{(Rot ? "ROT " : "grün")} {Name,-44} {Sekunden,9:0.000} s  (Grenze {Grenze} {GrenzeSekunden:0.###} s)";
}

/// <summary>Sammelt Zeitmessungen. Jede Probe und jeder Test schreibt seine Zeit hier mit.</summary>
public sealed class Tempo
{
    private readonly List<Zeitmessung> _liste = new();
    public IReadOnlyList<Zeitmessung> Messungen => _liste;
    public bool AllesGruen => _liste.All(m => !m.Rot);

    public T Messen<T>(string name, string grenze, Func<T> f)
    {
        var uhr = Stopwatch.StartNew();
        T r = f();
        uhr.Stop();
        _liste.Add(new Zeitmessung(name, grenze, uhr.Elapsed.TotalSeconds));
        return r;
    }

    public void Messen(string name, string grenze, Action f) => Messen<object?>(name, grenze, () => { f(); return null; });

    public void Eintragen(string name, string grenze, double sekunden) => _liste.Add(new Zeitmessung(name, grenze, sekunden));
}
