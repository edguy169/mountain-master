namespace MountainMaster.Kern;

// Was die Bewegung (S3a) vom Körper wissen will. Fragen ändert nie etwas.
public sealed partial class Koerper
{
    /// <summary>
    /// So viele Punkte ist er bei dieser Fähigkeit gerade schlechter, durch Verletzung, Krankheit, Kälte, Hunger und Durst.
    /// Immer 0 oder größer. <paramref name="feldwert"/> ist die Schwierigkeit der Stelle, denn Dauerschäden bei Fels und Eis zählen erst ab 5 (P121).
    /// </summary>
    public double Abzug(Faehigkeit f, double feldwert = 10) => 0;

    /// <summary>Was von der Fähigkeit gerade übrig ist, nie unter 0. Damit wird gerechnet, für Chance und Tempo.</summary>
    public double Koennen(Faehigkeit f, double feldwert = 10) => Math.Max(0, Wer[f] - Abzug(f, feldwert));

    /// <summary>
    /// So viele Punkte gehen beim Klettern zusätzlich von der Summe ab, aus Energie, Höhe, fehlender Anpassung und Verfassung.
    /// Immer 0 oder größer. Nicht dabei ist, was in <see cref="Abzug"/> steckt, und nicht dabei sind Wetter, Dunkelheit, Last und klamme Finger.
    /// </summary>
    public double Stellenabzug(double hoehe) => 0;

    /// <summary>Kann er gehen, und wievielmal so lang braucht er durch Verletzung und Verfassung (P322)? Höhe und Last sind nicht dabei.</summary>
    public Fortkommen Gehen => new(Kann.Selbst, 1);

    /// <summary>Dasselbe beim Klettern ab Wert 3.</summary>
    public Fortkommen Klettern => new(Kann.Selbst, 1);

    /// <summary>Abseilen geht auch mit kaputtem Bein, aber nicht mit kaputter Hand oder benommen (P322).</summary>
    public bool KannAbseilen => true;
}
