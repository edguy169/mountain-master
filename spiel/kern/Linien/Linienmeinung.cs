namespace MountainMaster.Kern.Linien;

/// <summary>Was er sich zutraut (P325).</summary>
public enum Zutrauen : byte { Schafft, Schwer, ZuSchwer }

/// <summary>
/// Was der Kletterer zu einer Linie sagt, nur aus dem, was er weiß oder glaubt (P136). Ob der Vorschlag wirklich gut ist, sagt das Spiel nicht dazu.
/// </summary>
/// <param name="Schwerste">Der höchste Wert, der für ihn zählt, mit Haken der Hakenwert.</param>
/// <param name="Gefahr">0 bis 100, wie in der Wegsuche.</param>
/// <param name="SchlimmsteGefahr">Die gefährlichste Stelle, 0 bis 10.</param>
/// <param name="Unbekannt">Anteil der Felder, die er nie gesehen hat.</param>
/// <param name="TrautSich">Ist wenig genug unbekannt (5, 15 oder 30 %, P168)?</param>
/// <param name="Bohrhaken">So viele Bohrhaken bräuchte er nach seiner Meinung.</param>
/// <param name="Saetze">Was er sagt, das Wichtigste zuerst, höchstens drei Sätze.</param>
public sealed record Linienmeinung(double Stunden, int Tage, double LaengeM, double AufstiegM, double Schwerste, Zutrauen Zutrauen, bool MitHaken, double Gefahr, double SchlimmsteGefahr, double Unbekannt, bool TrautSich,
    int Bohrhaken, IReadOnlyList<TextRef> Saetze)
{
    /// <summary>Wo sie aufhört (P340).</summary>
    public Linienende Ende { get; init; }
    /// <summary>Hält am Ende nach seiner Meinung ein Stand zum Abseilen? Zählt nur, wenn sie in der Wand aufhört.</summary>
    public bool KannAbseilen { get; init; } = true;
    /// <summary>Muss man unterwegs einmal hinüberpendeln (P346)?</summary>
    public bool Pendelt { get; init; }
}

/// <summary>Sucht er auch Routen, die in der Wand enden (P340)? Für den Spieler und alle anderen gleich.</summary>
public enum Kurz : byte
{
    /// <summary>Nur bis oben.</summary>
    Nie,
    /// <summary>Auch kurze, wenn ihm die ganze Wand zu schwer ist.</summary>
    WennZuSchwer,
    /// <summary>Er hat nur einen Tag Zeit. Was länger dauert, fällt weg, und kurze kommen dazu, wenn die ganze Wand zu schwer oder zu lang ist.</summary>
    NurEinTag,
}

public enum Markierungsart : byte { Schwer, Gefahr }

/// <summary>Eine der schwersten oder gefährlichsten Stellen einer Linie, wie er sie sieht (P333).</summary>
/// <param name="Von">Erstes und letztes Glied der Linie.</param>
/// <param name="Feld">Das schlimmste Feld darin.</param>
/// <param name="Wert">Geschätzte Schwierigkeit 1 bis 10 oder Gefahr 0 bis 10.</param>
public sealed record Markierung(int Von, int Bis, int Feld, Markierungsart Art, double Wert);

/// <summary>Ein Umweg um eine markierte Stelle (P333).</summary>
/// <param name="Von">Ab diesem Glied der alten Linie ist etwas anders, bis <paramref name="Bis"/>.</param>
/// <param name="Felder">Was stattdessen kommt, ohne die beiden Glieder davor und dahinter.</param>
/// <param name="MehrStunden">Unter 0 geht es schneller.</param>
/// <param name="Schwerste">Der höchste Wert auf dem Umweg, der für ihn zählt.</param>
/// <param name="Gefahr">Die gefährlichste Stelle auf dem Umweg, 0 bis 10.</param>
public sealed record Umweg(Linie Linie, int Von, int Bis, IReadOnlyList<int> Felder, double MehrStunden, double Schwerste, double Gefahr, IReadOnlyList<TextRef> Saetze);

/// <summary>Eine Linie, die er selbst gefunden hat, mit seiner Meinung dazu.</summary>
/// <param name="Route">Die bekannte Route, der sie zu mehr als 70 % folgt, sonst null.</param>
/// <param name="Neu">Eine neue Route (P136), mindestens 30 % der Felder kennt noch keine. Ein Weg, auf dem man nirgends klettert, ist keine.</param>
public sealed record Vorschlag(Linie Linie, Route? Route, bool Neu, Linienmeinung Meinung);

/// <summary>Ein Platz, von dem aus man das Unbekannte an einer Linie sehen könnte (P171).</summary>
/// <param name="Sieht">So viele der unbekannten Felder.</param>
/// <param name="Stunden">Hinauf vom Ausgangspunkt, nach seiner Meinung.</param>
/// <param name="Tage">Hin, einen Tag schauen und zurück.</param>
public sealed record Aussichtsplatz(int Feld, int Sieht, int Unbekannt, double Stunden, int Tage);
