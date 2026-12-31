namespace MountainMaster.Kern.Welt;

/// <summary>Wann es hell ist (P303). Die Uhr geht überall nach der Sonne, um 12 Uhr steht sie am höchsten. Gegenstück zu wetter.py.</summary>
public static class Tageslicht
{
    private const double Grad = 180.0 / Math.PI, Bogen = Math.PI / 180.0;

    /// <summary>Wie hoch die Sonne steht, in Grad.</summary>
    public static double Sonne(double breite, DateOnly tag, double stunde)
    {
        double d = -23.44 * Math.Cos(2 * Math.PI * (tag.DayOfYear + 10) / 365) * Bogen, b = breite * Bogen;
        return Math.Asin(Math.Sin(b) * Math.Sin(d) + Math.Cos(b) * Math.Cos(d) * Math.Cos(15 * (stunde - 12) * Bogen)) * Grad;
    }

    /// <summary>Wo die Sonne steht, in Grad von Norden über Osten. Nur für Licht und Schatten in der 3D-Ansicht.</summary>
    public static double Richtung(double breite, DateOnly tag, double stunde)
    {
        double d = -23.44 * Math.Cos(2 * Math.PI * (tag.DayOfYear + 10) / 365) * Bogen, b = breite * Bogen, h = 15 * (stunde - 12) * Bogen;
        double g = Math.Atan2(-Math.Cos(d) * Math.Sin(h), Math.Sin(d) * Math.Cos(b) - Math.Cos(d) * Math.Cos(h) * Math.Sin(b)) * Grad;
        return g < 0 ? g + 360 : g;
    }

    /// <summary>
    /// Von wann bis wann man ohne Lampe etwas sieht, in Stunden auf die Minute genau. (0, 24) heißt immer, null heißt nie.
    /// </summary>
    /// <param name="unterHorizont">Dunkel ist es, wenn die Sonne mehr als so viele Grad unter dem Horizont steht (daten/wetter.json, licht).</param>
    public static (double Von, double Bis)? Hell(double breite, DateOnly tag, double unterHorizont)
    {
        int erste = -1, letzte = -1;
        for (int m = 0; m < 1440; m++)
            if (!(Sonne(breite, tag, m / 60.0) < -unterHorizont)) { if (erste < 0) erste = m; letzte = m; }
        return erste < 0 ? null : (erste / 60.0, letzte / 60.0 + 1 / 60.0);
    }
}
