namespace MountainMaster.Kern;

/// <summary>
/// Wie weit man mit einem Talent kommt (Kapitel 2, Tabelle "Talent und Lernen"). Bis 8 kommt jeder. Elite darf im Hauptfeld
/// auf 9, außergewöhnliches Talent in wenigen Feldern auf 9 oder 10. Der Allrounder wird nirgends 10. Elite-Allrounder
/// dürfen in vier beliebigen der verwandten Fähigkeiten auf 9.
/// </summary>
public static class Hoechstwerte
{
    public const int FuerAlle = 8;
    public const int AllrounderEliteNeunen = 4;

    private sealed record Felder(Faehigkeit[] Haupt, Faehigkeit[] Bis10, Faehigkeit[] Bis9);

    private static readonly Faehigkeit[] Keine = Array.Empty<Faehigkeit>();

    private static readonly Faehigkeit[] AllrounderVerwandt =
        { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer, Faehigkeit.Ueberleben, Faehigkeit.Orientierung, Faehigkeit.Risiko, Faehigkeit.Nerven, Faehigkeit.Fuehrung };

    private static readonly Felder[] Tabelle =
    {
        new(Keine, Keine, AllrounderVerwandt),
        new(new[] { Faehigkeit.Fels, Faehigkeit.Kraft }, new[] { Faehigkeit.Fels, Faehigkeit.Kraft }, new[] { Faehigkeit.Nerven, Faehigkeit.Risiko, Faehigkeit.Ueberleben }),
        new(new[] { Faehigkeit.Eis, Faehigkeit.Fels, Faehigkeit.Risiko }, new[] { Faehigkeit.Eis, Faehigkeit.Fels }, new[] { Faehigkeit.Risiko, Faehigkeit.Nerven, Faehigkeit.Ueberleben }),
        new(new[] { Faehigkeit.Hoehe, Faehigkeit.Ausdauer }, new[] { Faehigkeit.Hoehe, Faehigkeit.Ausdauer }, new[] { Faehigkeit.Nerven, Faehigkeit.Ueberleben, Faehigkeit.Risiko }),
        new(new[] { Faehigkeit.Ausdauer, Faehigkeit.Nerven }, new[] { Faehigkeit.Ausdauer, Faehigkeit.Nerven }, new[] { Faehigkeit.Orientierung, Faehigkeit.Risiko, Faehigkeit.Kraft }),
        new(new[] { Faehigkeit.Ueberleben, Faehigkeit.Orientierung, Faehigkeit.Risiko }, new[] { Faehigkeit.Ueberleben, Faehigkeit.Orientierung }, new[] { Faehigkeit.Risiko, Faehigkeit.Nerven, Faehigkeit.Ausdauer }),
        new(new[] { Faehigkeit.Fuehrung, Faehigkeit.Risiko }, new[] { Faehigkeit.Fuehrung, Faehigkeit.Risiko }, new[] { Faehigkeit.Nerven, Faehigkeit.Orientierung, Faehigkeit.Ueberleben }),
    };

    /// <summary>Die Fähigkeiten, die zum Schwerpunkt gehören (Spalte Hauptfeld). Der Allrounder hat keine.</summary>
    public static IReadOnlyList<Faehigkeit> Hauptfeld(Schwerpunkt s) => Tabelle[(int)s].Haupt;

    /// <summary>Höchstwert einer einzelnen Fähigkeit. Für die Zählregel des Elite-Allrounders siehe <see cref="Passt"/>.</summary>
    public static int Fuer(Talentstufe t, Schwerpunkt s, Faehigkeit f)
    {
        var felder = Tabelle[(int)s];
        if (t == Talentstufe.Elite)
            return (s == Schwerpunkt.Allrounder ? felder.Bis9 : felder.Haupt).Contains(f) ? 9 : FuerAlle;
        if (t == Talentstufe.Aussergewoehnlich)
            return felder.Bis10.Contains(f) ? 10 : felder.Bis9.Contains(f) ? 9 : FuerAlle;
        return FuerAlle;
    }

    /// <summary>Halten diese zehn Werte alle Grenzen ein?</summary>
    public static bool Passt(Talentstufe t, Schwerpunkt s, IReadOnlyList<byte> werte)
    {
        if (werte.Count != Begriffe.AnzahlFaehigkeiten) return false;
        int neunen = 0;
        for (int i = 0; i < werte.Count; i++)
        {
            if (werte[i] < 1 || werte[i] > Fuer(t, s, (Faehigkeit)i)) return false;
            if (werte[i] > FuerAlle) neunen++;
        }
        return !(t == Talentstufe.Elite && s == Schwerpunkt.Allrounder && neunen > AllrounderEliteNeunen);
    }
}
