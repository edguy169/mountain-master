namespace MountainMaster.Kern.Karriere;

/// <summary>Eine Reise vom Wohnort zum ersten Tag des Anmarschs und wieder zurück (P73, P131).</summary>
/// <param name="TageHin">0, wenn man noch am selben Tag am Berg ist.</param>
/// <param name="Kosten">M für eine Person, hin und zurück, ohne Leben am Berg.</param>
/// <param name="Gehtage">Gehtage vom Ende der Straße bis zum Basislager, in eine Richtung (P74). Sie zählen schon als Tage am Berg.</param>
public sealed record Reiseweg(int TageHin, int TageZurueck, int Kosten, double Gehtage);

/// <summary>
/// Anschluss von Thema 1, Zeit (WM0.2 bis WM0.4). Es weiß, wie man wohin kommt und wann es dort gut ist, und rechnet, was am Berg geschieht, wenn der Spieler nicht dabei ist.
/// </summary>
public interface IZeit
{
    // ---- Fragen ----
    /// <summary>Der Weg dieser Person zu einem Ziel, mit den Preisen des Tages (P73, P74).</summary>
    Reiseweg Reise(int wer, string ziel, DateOnly tag);
    /// <summary>Die Monate mit gutem Wetter an diesem Ziel, von 1 bis 12 (P244).</summary>
    IReadOnlyList<int> GuteMonate(string ziel);
    /// <summary>So viele Tage braucht ein Team dort voraussichtlich, mit Anmarsch, Eingewöhnen, Reserve und Rückmarsch.</summary>
    int Bergtage(string ziel, Fahrtart art);
    /// <summary>Alle, die gerade an diesem Ziel sind.</summary>
    IReadOnlyList<Fahrt> WerIstAm(string ziel);

    // ---- Bitten, nur vom Gerüst ----
    /// <summary>
    /// Diese Fahrt ist ab heute am Berg, rechne sie. Wie genau, entscheidet Thema 1 (fern nur je Etappe ein Wurf, P117). Wenn sie fertig ist, kommt <see cref="BeendeBerg"/>,
    /// heute oder an einem späteren Tag.
    /// </summary>
    void RechneBerg(Fahrt f);
    /// <summary>Der Rückmarsch ist vorbei. Meldet die Gipfel und gibt die Fahrt mit <see cref="Fahrten.VomBerg"/> ans Gerüst zurück. Für andere ruft es Thema 1 selbst, für den Spieler der Kern.</summary>
    void BeendeBerg(Fahrt f, Bergergebnis ergebnis);
}

// Was Thema 1 meldet
/// <summary>Jemand war auf einem Gipfel. Kommt nach dem Rückmarsch, der Tag am Gipfel steht im Ergebnis.</summary>
public sealed record Gipfel(Fahrt Fahrt, Bergergebnis Ergebnis) : Meldung { public IReadOnlyList<int> Oben => Ergebnis.Oben; }
/// <summary>Eine andere Karte ist geladen (P312).</summary>
public sealed record KarteGewechselt(string Ordner) : Meldung;
