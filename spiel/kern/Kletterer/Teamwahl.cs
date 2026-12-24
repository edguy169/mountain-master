namespace MountainMaster.Kern;

/// <summary>
/// Was eine Route von einem Team verlangt (P334): die schwerste Stelle und die Fähigkeit, die dort zählt, dazu wie viele
/// Höhenmeter der Route schwer sind (<see cref="SchwerM"/>, für die großen Wände).
/// </summary>
public sealed record Anspruch(Faehigkeit Faehigkeit, int Schwerste, double SchwerM = 0)
{
    /// <summary>Ab diesem Wert in Fels oder Eis zählen die Höhenmeter eines Abschnitts als schwer (Übergang bis S4.1).</summary>
    public const int SchwerAbWert = 4;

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
    public static Anspruch Aus(int fels, int eis, double gipfelM, double schwerM = 0) =>
        new(gipfelM >= HoherBergAbM ? Faehigkeit.Hoehe : IstGemischt(fels, eis) ? Faehigkeit.Eis : Faehigkeit.Fels, Math.Max(fels, eis), schwerM);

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
        double schwer = route.Abschnitte.Where(a => a.Fels >= SchwerAbWert || a.Eis >= SchwerAbWert).Sum(a => Math.Abs(a.Bis - a.Von));
        return Aus(fels, route.WertEis, gipfelM, schwer);
    }
}

/// <summary>Welche Stufe die Leute eines gewürfelten Teams haben (P334).</summary>
public static class Teamwahl
{
    /// <summary>
    /// Die eine Stelle für S4.1: Ist jemand nach dieser Vorlage der Route gewachsen? Bis das Entscheiden am Berg
    /// gebaut ist (P170), zählen die schwerste Stelle und, als Übergang, die Länge der schweren Abschnitte.
    /// </summary>
    public static bool Gewachsen(Vorlage vorlage, Anspruch anspruch) =>
        vorlage.Werte()[(int)anspruch.Faehigkeit] >= anspruch.Schwerste && vorlage.Stufe >= MindestensNachWand(anspruch.SchwerM);

    /// <summary>
    /// ÜBERGANG bis S4.1 genau rechnet (Nachtrag S2.6): Ab 300 m schweren Höhenmetern mindestens guter Amateur, ab 600 m
    /// (dort beginnen die großen Wände) mindestens sehr gut.
    /// </summary>
    public static Vorlagenstufe MindestensNachWand(double schwerM) =>
        schwerM >= 600 ? Vorlagenstufe.SehrGut : schwerM >= 300 ? Vorlagenstufe.GuterAmateur : Vorlagenstufe.Amateur;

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
