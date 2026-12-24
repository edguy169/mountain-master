namespace MountainMaster.Kern.Karriere;

/// <summary>Wie wichtig jemandem das Klettern ist (P267).</summary>
public enum Bedeutung : byte { Hobby, SehrWichtig, Lebensinhalt }

/// <summary>Ein Lebenstraum oder Ziel aus daten/ziele.json.</summary>
/// <param name="Nr">Nummer in daten/ziele.json.</param>
/// <param name="Berg">Kennung des Bergs, leer wenn es um keinen bestimmten geht.</param>
public sealed record Vorsatz(int Nr, string Berg);

/// <summary>Warum jemand nicht mitkommt (P149, P235, P247).</summary>
public enum Absagegrund : byte { Keiner, KeineZeit, KeinGeld, ZuSchwer, ZuLeicht, MagIhnNicht, Familie, Verletzt, AnderePlaene }

/// <param name="Grund">Bei einem Ja immer Keiner.</param>
public sealed record Zusage(bool Ja, Absagegrund Grund);

/// <summary>Anschluss von Thema 4, Planung (WM3.1 bis WM3.4): was jemand will, was er wann vorhat und mit wem er geht.</summary>
public interface IPlanung
{
    // ---- Fragen ----
    Bedeutung Bedeutung(int wer);
    /// <summary>Sein Lebenstraum (P216), nichts bei Hobbykletterern oder wenn er ihn aufgegeben hat.</summary>
    Vorsatz? Lebenstraum(int wer);
    /// <summary>Woran er gerade arbeitet, das Wichtigste zuerst (P217).</summary>
    IReadOnlyList<Vorsatz> Ziele(int wer);
    /// <summary>
    /// Würde er bei dieser Fahrt mitkommen, wenn <paramref name="fragt"/> ihn fragt (P233)? Eine reine Frage: Wer ihn wirklich fragt, ruft <see cref="Frage"/>.
    /// </summary>
    Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis);

    // ---- Bitten ----
    /// <summary>
    /// Fragt ihn wirklich. Die Antwort kommt über <paramref name="antwort"/>, bei anderen sofort, beim Spieler erst, wenn er entschieden hat. Sagt er zu, muss der Fragende ihn
    /// noch selbst auf die Fahrt setzen.
    /// </summary>
    /// <param name="antwort">Kennung einer eigenen Vormerkung des Fragenden. Sie kommt mit Wer = der Gefragte, Zahl = <paramref name="zahl"/> und Angabe = ja oder nein.</param>
    void Frage(int wer, int fragt, string ziel, DateOnly von, DateOnly bis, string antwort, long zahl);
    /// <summary>Etwas hat seine Pläne umgeworfen, er denkt in den nächsten Tagen neu nach (P343).</summary>
    void PlaneNeu(int wer);

    // ---- Nur vom Gerüst ----
    /// <summary>Einer ist ausgefallen. Fahren die anderen trotzdem? Gibt den Leiter, der alte oder ein neuer aus der Gruppe, oder nichts, dann platzt die Fahrt.</summary>
    int? FaehrtTrotzdem(Fahrt f, int ausgefallen);
}

// Was Thema 4 meldet
public sealed record ZielGesetzt(int Wer, Vorsatz Ziel) : Meldung;
/// <param name="Neu">Nichts, wenn er ihn aufgibt.</param>
public sealed record TraumGeaendert(int Wer, Vorsatz? Alt, Vorsatz? Neu) : Meldung;
public sealed record TraumErfuellt(int Wer, Vorsatz Traum) : Meldung;
public sealed record Zugesagt(int Wer, int Fragt, string Ziel) : Meldung;
public sealed record Abgesagt(int Wer, int Fragt, string Ziel, Absagegrund Grund) : Meldung;
