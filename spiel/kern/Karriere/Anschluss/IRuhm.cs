namespace MountainMaster.Kern.Karriere;

/// <summary>In welchem Abschnitt seiner Karriere jemand ist (P289 bis P291).</summary>
public enum Karrierestand : byte { Aktiv, Halbrente, Rente }

/// <summary>Was in der Chronik steht (P211).</summary>
public enum Chronikart : byte { Erstbesteigung, NeueRoute, ErsteImWinter, ErsterAllein, ErsteOhneFlasche, ErsteFrau, ErsterAusDemLand, Schnellste, Ueberschreitung, Direttissima }

/// <param name="Wer">Alle Beteiligten nach Nummer. Leer bei allem vor 1963 von Leuten, die nicht im Bestand stehen, dann steht der Name in <paramref name="Name"/>.</param>
public sealed record Chronikeintrag(DateOnly Tag, Chronikart Art, string Ziel, string Route, IReadOnlyList<int> Wer, string Name = "");

/// <summary>Anschluss von Thema 7, Ruhm (WM6.1 bis WM6.5): Ansehen in der Szene, Ruhm in der Öffentlichkeit, Chronik, News und Karriereende.</summary>
public interface IRuhm
{
    // ---- Fragen ----
    /// <summary>Was die Szene von ihm hält, die letzten Jahre zählen mehr (P32, P316).</summary>
    double Ansehen(int wer);
    /// <summary>Wie bekannt er in der Öffentlichkeit ist (P33).</summary>
    double Ruhm(int wer);
    /// <summary>Alles zusammen, was er je geleistet hat, ohne Rückgang.</summary>
    double Lebenswerk(int wer);
    Karrierestand Stand(int wer);
    /// <summary>Stand hier schon jemand oben? Ohne Route zählt der Gipfel, egal wie.</summary>
    bool SchonGeschafft(string ziel, string route = "");
    /// <summary>Die Geschichte eines Bergs, das Älteste zuerst.</summary>
    IReadOnlyList<Chronikeintrag> ChronikAm(string ziel);
    /// <summary>Die Rekorde einer Person, das Älteste zuerst.</summary>
    IReadOnlyList<Chronikeintrag> ChronikVon(int wer);
    /// <summary>Wie viele Einträge die Chronik hat. Der Spielstand darf nur mit ihr und den Leuten wachsen.</summary>
    int ChronikAnzahl { get; }
}

// Was Thema 7 meldet
public sealed record RekordGeschafft(Chronikeintrag Eintrag) : Meldung;
/// <param name="Ehrung">Kennung der Ehrung, etwa hall_of_fame.</param>
public sealed record Geehrt(int Wer, string Ehrung) : Meldung;
public sealed record KarriereGeaendert(int Wer, Karrierestand Alt, Karrierestand Neu) : Meldung;
public sealed record BuchErschienen(int Wer, string Kennung) : Meldung;
/// <summary>Der Spieler hat Post bekommen (P194).</summary>
public sealed record PostDa(int VonWem, long Nr) : Meldung;
