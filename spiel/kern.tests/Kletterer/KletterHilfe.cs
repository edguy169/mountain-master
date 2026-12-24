using System.Collections;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

internal static class KletterHilfe
{
    /// <summary>Ein gestarteter Kern, einmal für alle Prüfungen der Kletterer (nur lesend benutzen).</summary>
    public static Spielkern Kern => _kern ??= Neu();
    private static Spielkern? _kern;

    public static Spielkern Neu(long startzahl = 1)
    {
        var k = new Spielkern(Ort.Wurzel(), startzahl);
        k.Starte();
        return k;
    }

    /// <summary>Alle öffentlichen Angaben zweier Kletterer. Kommt ein Feld dazu und wird nicht gespeichert, fällt es hier auf.</summary>
    public static void Gleich(Kletterer a, Kletterer b)
    {
        foreach (var p in typeof(Kletterer).GetProperties().Where(p => p.GetIndexParameters().Length == 0))
            Ist.Wahr(Wert(p.GetValue(a)) == Wert(p.GetValue(b)), $"{p.Name} von {a.Name}: {Wert(p.GetValue(a))} gegen {Wert(p.GetValue(b))}");
    }

    private static string Wert(object? o) => o switch
    {
        null => "-",
        string s => s,
        IEnumerable l => "[" + string.Join(",", l.Cast<object?>().Select(Wert)) + "]",
        IFormattable f => f.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
        _ => o.ToString() ?? "-",
    };
}
