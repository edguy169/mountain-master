namespace MountainMaster.Kern;

/// <summary>
/// Zählt jeden Zugriff auf eine Datei (Coding-Plan, "Tempo und Speicher von Anfang an"). Daten, Karten und Spielstände laufen hier durch.
/// Während einer Rechnung darf sich keine der Zahlen ändern, die Prüfungen sehen nach.
/// </summary>
public static class Dateizugriff
{
    private static long _gelesen, _geschrieben;

    /// <summary>Zahl der gelesenen Dateien seit dem Programmstart.</summary>
    public static long Gelesen => Interlocked.Read(ref _gelesen);
    /// <summary>Zahl der geschriebenen Dateien seit dem Programmstart.</summary>
    public static long Geschrieben => Interlocked.Read(ref _geschrieben);

    public static void ZaehleLesen() => Interlocked.Increment(ref _gelesen);
    public static void ZaehleSchreiben() => Interlocked.Increment(ref _geschrieben);

    public static byte[] LiesAlles(string pfad)
    {
        ZaehleLesen();
        return File.ReadAllBytes(pfad);
    }

    public static FileStream OeffneZumLesen(string pfad)
    {
        ZaehleLesen();
        return new FileStream(pfad, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16, FileOptions.SequentialScan);
    }
}
