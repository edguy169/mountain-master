namespace MountainMaster.Kern;

/// <summary>Die fünf Stufen der Vorlagen. Die Zahl ist der Wert der Fähigkeiten im Schwerpunkt (P323).</summary>
public enum Vorlagenstufe { Amateur = 4, GuterAmateur = 5, SehrGut = 6, ImLandVorn = 7, Elite = 8 }

/// <summary>Eine Vorlage: Typ (Schwerpunkt) und Stufe. Vorlagen sparen Klicks und sind keine eigenen Regeln.</summary>
public sealed record Vorlage(Schwerpunkt Schwerpunkt, Vorlagenstufe Stufe)
{
    /// <summary>So viel liegt alles andere unter der Stufe.</summary>
    public const int Abstand = 2;

    /// <summary>Der Allrounder hat keine Fähigkeiten eines Schwerpunkts, bei ihm stehen alle zehn um so viel unter der Stufe (P334).</summary>
    public const int AllrounderAbstand = 1;

    public static readonly IReadOnlyList<Vorlage> Alle =
        Enum.GetValues<Schwerpunkt>().SelectMany(s => Enum.GetValues<Vorlagenstufe>().Select(t => new Vorlage(s, t))).ToArray();

    public byte[] Werte()
    {
        var haupt = Hoechstwerte.Hauptfeld(Schwerpunkt);
        return Enumerable.Range(0, Begriffe.AnzahlFaehigkeiten).Select(i =>
        {
            int abzug = Schwerpunkt == Schwerpunkt.Allrounder ? AllrounderAbstand : haupt.Contains((Faehigkeit)i) ? 0 : Abstand;
            return (byte)Math.Max(1, (int)Stufe - abzug);
        }).ToArray();
    }
}

/// <summary>Teams für den Prototyp (P323): gewürfelt oder aus Vorlagen. Selbst erstellte kommen aus <see cref="NeuerKletterer"/>.</summary>
public static class Teams
{
    /// <summary>
    /// Anteil der Frauen unter den erzeugten Kletterern nach Jahr (Tabelle im Konzept: 1963 und 1970 5 %, 1980 10 %,
    /// 1990 bis 2010 15 %, 2020 20 %). Zwischen zwei Spalten gilt die frühere.
    /// </summary>
    public static double Frauenanteil(int jahr) => jahr >= 2020 ? .20 : jahr >= 1990 ? .15 : jahr >= 1980 ? .10 : .05;

    /// <summary>Das Team zur Route (P334): Leute aus Vorlagen, Stufe nach <see cref="Teamwahl"/>. Die Figur des Spielers zählt nicht mit.</summary>
    public static List<Kletterer> Gewuerfelt(Anlage anlage, Kartei kartei, Zufall r, Anspruch anspruch, int anzahl, int jahr = Startregeln.ErstesJahr, Vorlagenstufe? stufe = null, Func<Vorlage, bool>? passt = null) =>
        Teamwahl.Stufen(anspruch, anzahl, stufe, passt).Select(s => AusVorlage(anlage, kartei, r, new Vorlage(anspruch.Schwerpunkt, s), jahr)).ToList();

    /// <summary>
    /// Kletterer der Welt ohne Bezug zu einer Route: wie mit den Zufallsknöpfen, das Land aber nach den Anteilen (P82).
    /// </summary>
    public static List<Kletterer> Mitkletterer(Anlage anlage, Kartei kartei, Zufall r, int anzahl, int jahr = Startregeln.ErstesJahr)
    {
        var team = new List<Kletterer>(anzahl);
        for (int i = 0; i < anzahl; i++)
        {
            var n = NeuerKletterer.Gewuerfelt(anlage, kartei, r, jahr, wieAndere: true);
            if (r.Random() < Frauenanteil(jahr))
            {
                n.Frau = true;
                if (!n.WuerfleName(r)) n.Frau = false;
                n.WuerfleAussehen(r);
            }
            team.Add(MitEigenemGesicht(anlage, n.Fertig(kartei, r), r));
        }
        return team;
    }

    /// <summary>Legt einen Kletterer nach der Vorlage an.</summary>
    public static Kletterer AusVorlage(Anlage anlage, Kartei kartei, Zufall r, Vorlage vorlage, int jahr = Startregeln.ErstesJahr) =>
        MitEigenemGesicht(anlage, NeuerKletterer.AusVorlage(anlage, kartei, r, vorlage, jahr, r.Random() < Frauenanteil(jahr), wieAndere: true).Fertig(kartei, r), r);

    /// <summary>
    /// Gewürfelte Leute bekommen ihr eigenes Gesicht aus ihrer Zahl (P313), nicht eines der 30 fertigen. Die 30 sind die
    /// Auswahl für den, der selbst baut.
    /// </summary>
    internal static Kletterer MitEigenemGesicht(Anlage anlage, Kletterer k, Zufall r)
    {
        k.Wahl = null;
        k.Zahl = r.RandRange(1L << 31);
        var codes = k.Eigenschaften.Select(nr => anlage.Eigenschaften[nr].Code).ToList();
        k.Miene = anlage.Gesichter.Miene(k.Zahl, codes, Gesichter.Jahrzehnt(k.Entstanden));
        return k;
    }
}
