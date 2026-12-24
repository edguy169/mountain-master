namespace MountainMaster.Kern.Karriere;

/// <summary>Wie jemand gestorben ist. Was genau am Berg geschah, sagt <see cref="Todesursache"/> aus dem Körper des Kletterers.</summary>
public enum Todesart : byte { AmBerg, Verschollen, Krankheit, Alter, Unfall }

/// <summary>Anschluss von Thema 2, Leute (WM1.1 bis WM1.5): wer in der Welt ist, was er kann, wie es ihm geht und wann er stirbt.</summary>
public interface ILeute
{
    // ---- Fragen ----
    /// <summary>Was jemand heute wirklich kann, mit Form und Alter (P62, P121). Kann eine Kommazahl sein.</summary>
    double Koennen(int wer, Faehigkeit f);
    /// <summary>Wie viele Punkte ihm durch fehlende Form gerade fehlen, 0 bei voller Form (P62).</summary>
    double FehltForm(int wer, Faehigkeit f);
    /// <summary>Bis zu diesem Tag kann er wegen einer Verletzung oder Krankheit nicht klettern, sonst nichts.</summary>
    DateOnly? KrankBis(int wer);
    /// <summary>Lebt er, ist er gesund und klettert er noch?</summary>
    bool KannKlettern(int wer);

    // ---- Bitten ----
    /// <summary>Er hat trainiert (P77). <paramref name="tage"/> in ganzen freien Tagen, ein Abend zählt nur zum Teil.</summary>
    void Trainiert(int wer, Faehigkeit f, double tage);
    /// <summary>Er hat sich zuhause erholt.</summary>
    void Erholt(int wer, double tage);
    /// <summary>Er hat sich verletzt oder ist krank und fällt bis zu diesem Tag aus. Liegt er schon länger, gilt das spätere Datum.</summary>
    void Verletze(int wer, DateOnly bis, int schwere);
    /// <summary>Der eine Weg, auf dem jemand stirbt, egal wo und woran. Meldet <see cref="Gestorben"/>. Ist er schon tot, passiert nichts.</summary>
    /// <param name="ziel">Kennung des Bergs, leer wenn es nicht am Berg war.</param>
    void Stirbt(int wer, Todesart art, string ziel = "", Todesursache ursache = Todesursache.Keine);
    /// <summary>Er zieht um (P205). Wohnung und Kosten sind Sache von Thema 6.</summary>
    void ZiehtUm(int wer, string heimat);

    // ---- Nur vom Gerüst ----
    /// <summary>Füllt eine neue Welt, zuerst mit den vorgefertigten Figuren, dann mit gewürfelten, bis so viele da sind. Der Spieler steht schon im Bestand und zählt mit.</summary>
    void FuelleWelt(int zahl);
}

// Was Thema 2 meldet
public sealed record Gestorben(int Wer, Todesart Art, string Ziel, Todesursache Ursache) : Meldung;
/// <param name="Schwere">1 leicht, 2 mittel, 3 schwer, 4 lebensgefährlich, wie die Stufen im Körper des Kletterers.</param>
public sealed record Verletzt(int Wer, DateOnly Bis, int Schwere) : Meldung;
public sealed record Genesen(int Wer) : Meldung;
public sealed record Umgezogen(int Wer, string Von, string Nach) : Meldung;
public sealed record KoennenGestiegen(int Wer, Faehigkeit Faehigkeit, int Wert) : Meldung;
