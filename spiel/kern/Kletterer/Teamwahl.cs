namespace MountainMaster.Kern;

/// <summary>
/// Was eine Route von einem Team verlangt (P334): die schwerste Stelle und die Fähigkeit, die dort zählt. Wie gut die Leute
/// sein müssen, rechnet <see cref="Spielkern.Passt"/> über die ganze Route.
/// </summary>
public sealed record Anspruch(Faehigkeit Faehigkeit, int Schwerste)
{
    /// <summary>
    /// ANNAHME: Ein "hoher Berg", an dem die Höhe zählt, beginnt bei 7.000 m wie bei Vereinen und Stiftungen.
    /// Offene Frage im Bericht S2.
    /// </summary>
    public const double HoherBergAbM = 7000;

    /// <summary>
    /// Wert einer Stelle mit Haken in Rissen (Konzept "Klettern mit Haken"), Stelle = Hakenwert der Karte: gute Risse 4,
    /// dünne 6, kaum Risse 8. Stelle 0 heißt, es gibt dort keine Haken. An reinen Bohrhakenstellen (Hakenwert 4) gilt
    /// beim Würfeln der Felswert der Stelle (Nachtrag S2.6).
    /// </summary>
    private static readonly int[] WertMitHaken = { 0, 4, 6, 8 };

    public Schwerpunkt Schwerpunkt => Faehigkeit switch
    {
        Faehigkeit.Fels => Schwerpunkt.FelsBigWall,
        Faehigkeit.Eis => Schwerpunkt.EisMixed,
        _ => Schwerpunkt.Hoehe,
    };

    /// <summary>
    /// Am hohen Berg zählt die Höhe, sonst Fels oder Eis. ANNAHME: Ist das Eis so schwer, dass Felsleute (im Eis
    /// <see cref="Vorlage.Abstand"/> darunter) zu schwach wären, kommen Leute für Eis und Mixed, die beides auf der
    /// Stufe können. Offene Frage im Bericht S2.
    /// </summary>
    public static Anspruch Aus(int fels, int eis, double gipfelM) =>
        new(gipfelM >= HoherBergAbM ? Faehigkeit.Hoehe : IstGemischt(fels, eis) ? Faehigkeit.Eis : Faehigkeit.Fels, Math.Max(fels, eis));

    private static bool IstGemischt(int fels, int eis) => eis > 0 && eis > fels - Vorlage.Abstand;

    /// <summary>
    /// Aus einer Route der Karte. Ohne <paramref name="frei"/> darf man an schweren Felsstellen mit Rissen Haken nehmen,
    /// dann zählt der Hakenwert, wenn er leichter ist.
    /// </summary>
    public static Anspruch Aus(Route route, double gipfelM, bool frei = false)
    {
        int fels = route.WertFels;
        if (!frei && route.Abschnitte.Any(a => a.Haken > 0))
            fels = route.Abschnitte.Max(a => a.Haken is > 0 and < 4 ? Math.Min(a.Fels, WertMitHaken[a.Haken]) : a.Fels);
        return Aus(fels, route.WertEis, gipfelM);
    }
}

/// <summary>Welche Stufe die Leute eines gewürfelten Teams haben (P334).</summary>
public static class Teamwahl
{
    public const int HoechstensDarunter = 1;
    /// <summary>Das Können liegt höchstens einen Punkt unter der schwersten Stelle (Entscheidung vom 24.12.2026, L5), auch wenn sich schwächere Leute auf der Route noch wohlfühlen würden.</summary>
    public static bool Nah(Vorlage vorlage, Anspruch anspruch) => vorlage.Werte()[(int)anspruch.Faehigkeit] >= anspruch.Schwerste - HoechstensDarunter;
    /// <summary>Hat eine Route keinen Verlauf in der Karte, zählt nur ihre schwerste Stelle.</summary>
    public static bool Gewachsen(Vorlage vorlage, Anspruch anspruch) => vorlage.Werte()[(int)anspruch.Faehigkeit] >= anspruch.Schwerste;

    /// <summary>
    /// Die Stufe je Person. Die niedrigste, die reicht, höchstens "im Land vorn". Reicht das nicht, ist genau einer
    /// Elite. Hat der Spieler selbst eine Stufe gewählt, gilt seine für alle.
    /// </summary>
    /// <param name="passt">Fühlen sich Leute nach dieser Vorlage auf der ganzen Route noch wohl? Ohne Angabe zählt die schwerste Stelle.</param>
    public static Vorlagenstufe[] Stufen(Anspruch anspruch, int anzahl, Vorlagenstufe? gewaehlt = null, Func<Vorlage, bool>? passt = null)
    {
        var stufen = new Vorlagenstufe[anzahl];
        if (gewaehlt is { } g)
        {
            Array.Fill(stufen, g);
            return stufen;
        }
        for (var s = Vorlagenstufe.Amateur; s <= Vorlagenstufe.ImLandVorn; s++)
            if (new Vorlage(anspruch.Schwerpunkt, s) is var v && Nah(v, anspruch) && (passt?.Invoke(v) ?? Gewachsen(v, anspruch)))
            {
                Array.Fill(stufen, s);
                return stufen;
            }
        Array.Fill(stufen, Vorlagenstufe.ImLandVorn);
        if (anzahl > 0) stufen[0] = Vorlagenstufe.Elite;
        return stufen;
    }
}
