using System.Globalization;
using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Werte, die sich mit den Jahren ändern (P80). Vor dem ersten und nach dem letzten Jahr der Tabelle bleibt der Randwert stehen.</summary>
public static class Jahreswerte
{
    /// <summary>Ändert sich zwischen den Jahren der Tabelle gleichmäßig, jedes Jahr am 1. Januar.</summary>
    public static double Gleitend(IReadOnlyList<int> jahre, IReadOnlyList<double> werte, int jahr)
    {
        if (jahr <= jahre[0]) return werte[0];
        for (int i = 1; i < jahre.Count; i++)
            if (jahr <= jahre[i]) return werte[i - 1] + (werte[i] - werte[i - 1]) * (jahr - jahre[i - 1]) / (jahre[i] - jahre[i - 1]);
        return werte[jahre.Count - 1];
    }

    /// <summary>Springt am 1. Januar des genannten Jahres.</summary>
    public static double InStufen(IReadOnlyList<int> jahre, IReadOnlyList<double> werte, int jahr)
    {
        int i = jahre.Count - 1;
        while (i > 0 && jahre[i] > jahr) i--;
        return werte[i];
    }

    public static int[] Ganze(JsonElement liste) => liste.EnumerateArray().Select(e => e.GetInt32()).ToArray();
    public static double[] Zahlen(JsonElement liste) => liste.EnumerateArray().Select(e => e.GetDouble()).ToArray();

    /// <summary>Tabelle mit den Jahren als Namen, etwa {"1963": 6, "1982": 3.8}.</summary>
    public static (int[] Jahre, double[] Werte) Tabelle(JsonElement objekt)
    {
        var p = objekt.EnumerateObject().Where(x => x.Value.ValueKind == JsonValueKind.Number)
            .Select(x => (Jahr: int.Parse(x.Name, CultureInfo.InvariantCulture), Wert: x.Value.GetDouble())).OrderBy(x => x.Jahr).ToArray();
        return (p.Select(x => x.Jahr).ToArray(), p.Select(x => x.Wert).ToArray());
    }
}
