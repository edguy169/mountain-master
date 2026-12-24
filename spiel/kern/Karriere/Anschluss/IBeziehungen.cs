namespace MountainMaster.Kern.Karriere;

/// <summary>Wo sich zwei kennengelernt haben (P198, P305).</summary>
public enum Kennenlernort : byte { VonFrueher, Klettergarten, Huette, Verein, Tour, UeberFreunde, Beruf }

/// <summary>Was der Partner zu einer Fahrt sagt (P255, P257).</summary>
public enum Familienantwort : byte { KeinPartner, Einverstanden, Ungern, Streit }

/// <summary>Anschluss von Thema 3, Beziehungen (WM2.1, WM2.2, WM5.5, WM5.6, WM4.5): wer wen kennt und mag, Familie und Mentor.</summary>
public interface IBeziehungen
{
    // ---- Fragen ----
    /// <summary>Wie sehr <paramref name="wer"/> dem anderen vertraut, 0 bis 100. Bei Fremden der Grundwert 50 (P48).</summary>
    double Vertrauen(int wer, int zu);
    double Sympathie(int wer, int zu);
    bool Kennt(int wer, int zu);
    /// <summary>Alle Lebenden, die er kennt, nach Nummer.</summary>
    IReadOnlyList<int> Bekannte(int wer);
    /// <summary>Lebt er mit jemandem zusammen oder ist er verheiratet? Der Partner muss nicht klettern.</summary>
    bool HatPartner(int wer);
    /// <summary>Kinder, die noch zuhause leben.</summary>
    int Kinder(int wer);
    /// <summary>Was die Familie dazu sagt, wenn er in dieser Zeit weg ist (P255). Eine reine Frage, gestritten wird erst, wenn er wirklich fährt.</summary>
    Familienantwort WasSagtDieFamilie(int wer, string ziel, DateOnly von, DateOnly bis);
    /// <summary>Die Nummer seines Mentors oder nichts (P273).</summary>
    int? Mentor(int wer);

    // ---- Bitten ----
    /// <summary>Zwei lernen sich kennen, auf beiden Seiten. Kennen sie sich schon, passiert nichts.</summary>
    void LerntKennen(int a, int b, Kennenlernort wo);
    /// <summary>Etwas zwischen zweien hat sich geändert, so wie es <paramref name="wer"/> sieht. Für die andere Richtung noch einmal rufen.</summary>
    void Aendere(int wer, int zu, double vertrauen, double sympathie);
    /// <summary>Er hat Zeit mit seiner Familie oder mit Freunden verbracht, in ganzen freien Tagen.</summary>
    void ZeitZusammen(int wer, double tage);
}

// Was Thema 3 meldet
public sealed record Kennengelernt(int A, int B, Kennenlernort Wo) : Meldung;
public sealed record Zerstritten(int A, int B) : Meldung;
/// <param name="Partner">Nummer des Partners, 0 wenn er nicht klettert und nicht im Bestand steht.</param>
public sealed record Zusammengekommen(int Wer, int Partner) : Meldung;
public sealed record Geheiratet(int Wer, int Partner) : Meldung;
/// <param name="Nummer">Das wievielte Kind es ist.</param>
public sealed record KindGeboren(int Elternteil, int Nummer) : Meldung;
public sealed record Getrennt(int Wer, int Partner) : Meldung;
public sealed record MentorGefunden(int Schueler, int Mentor) : Meldung;
/// <summary>Jemand hat eine Absprache gebrochen (P238).</summary>
public sealed record AbspracheGebrochen(int Wer, int Gegen, int FahrtNr) : Meldung;
