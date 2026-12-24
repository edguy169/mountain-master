namespace MountainMaster.Kern;

/// <summary>Was eine Route von einem Team verlangt (P334): die schwerste Stelle und die Fähigkeit, die dort zählt.</summary>
public sealed record Anspruch(Faehigkeit Faehigkeit, int Schwerste)
{
    /// <summary>
    /// ANNAHME: Ein "hoher Berg", an dem die Höhe zählt, beginnt bei 7.000 m wie bei Vereinen und Stiftungen.
    /// Offene Frage im Bericht S2.
    /// </summary>
    public const double HoherBergAbM = 7000;

    /// <summary>
    /// Wert einer Stelle mit Haken (Konzept "Klettern mit Haken"), Stelle = Hakenwert der Karte: gute Risse 4, dünne 6,
    /// kaum Risse 8, glatt mit Bohrhaken 4. Stelle 0 heißt, es gibt dort keine Haken.
    /// </summary>
    private static readonly int[] WertMitHaken = { 0, 4, 6, 8, 4 };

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
    /// Aus einer Route der Karte. Ohne <paramref name="frei"/> darf man an schweren Felsstellen Haken nehmen, dann zählt
    /// der Hakenwert, wenn er leichter ist.
    /// </summary>
    public static Anspruch Aus(Route route, double gipfelM, bool frei = false)
    {
        int fels = route.WertFels;
        if (!frei && route.Abschnitte.Any(a => a.Haken > 0))
            fels = route.Abschnitte.Max(a => a.Haken is > 0 and < 5 ? Math.Min(a.Fels, WertMitHaken[a.Haken]) : a.Fels);
        return Aus(fels, route.WertEis, gipfelM);
    }
}

/// <summary>Welche Stufe die Leute eines gewürfelten Teams haben (P334).</summary>
public static class Teamwahl
{
    /// <summary>
    /// Die eine Stelle für S4.1: Ist jemand nach dieser Vorlage der Route gewachsen? Bis das Entscheiden am Berg
    /// gebaut ist (P170), zählt nur die schwerste Stelle.
    /// </summary>
    public static bool Gewachsen(Vorlage vorlage, Anspruch anspruch) => vorlage.Werte()[(int)anspruch.Faehigkeit] >= anspruch.Schwerste;

    /// <summary>
    /// Die Stufe je Person. Die niedrigste, die reicht, höchstens "im Land vorn". Reicht das nicht, ist genau einer
    /// Elite. Hat der Spieler selbst eine Stufe gewählt, gilt seine für alle.
    /// </summary>
    public static Vorlagenstufe[] Stufen(Anspruch anspruch, int anzahl, Vorlagenstufe? gewaehlt = null)
    {
        var stufen = new Vorlagenstufe[anzahl];
        if (gewaehlt is { } g)
        {
            Array.Fill(stufen, g);
            return stufen;
        }
        for (var s = Vorlagenstufe.Amateur; s <= Vorlagenstufe.ImLandVorn; s++)
            if (Gewachsen(new Vorlage(anspruch.Schwerpunkt, s), anspruch))
            {
                Array.Fill(stufen, s);
                return stufen;
            }
        Array.Fill(stufen, Vorlagenstufe.ImLandVorn);
        if (anzahl > 0) stufen[0] = Vorlagenstufe.Elite;
        return stufen;
    }
}
