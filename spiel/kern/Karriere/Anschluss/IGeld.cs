namespace MountainMaster.Kern.Karriere;

public enum Zahlgrund : byte { Reise, Ausruestung, Genehmigung, Traeger, Essen, Wohnen, Rettung, Familie, Umzug, Lernen, Sonstiges }
public enum Einnahme : byte { Lohn, Verein, Firma, Stiftung, Foerderer, Buch, Vortrag, Film, Fuehren, Verkauf, Sonstiges }
/// <summary>Woher Geld für eine Fahrt kommt (P142 bis P157).</summary>
public enum Geberart : byte { Firma, Stiftung, Foerderer, Verein, Staat, Verlag, Sender }

/// <summary>Bekommt jemand in dieser Zeit frei, und was kostet es ihn (P79)?</summary>
/// <param name="VerlorenerLohn">M für die Tage, die nicht bezahlt sind.</param>
/// <param name="Kuendigung">Er bekommt nur frei, wenn er kündigt.</param>
public sealed record Urlaubsauskunft(bool Geht, int VerlorenerLohn, bool Kuendigung);

/// <summary>Anschluss von Thema 6, Geld (WM5.1 bis WM5.4): Konto, Beruf, Urlaub, Wohnung, Ausrüstung und Geldgeber.</summary>
public interface IGeld
{
    // ---- Fragen ----
    /// <summary>Kennung des Berufs wie in daten/karriere.json, zum Beispiel TEACHER.</summary>
    string Beruf(int wer);
    /// <summary>Arbeitet er an diesem Tag? Nein am Wochenende, im Urlaub, außerhalb der Saison oder krank.</summary>
    bool Arbeitet(int wer, DateOnly tag);
    /// <summary>M im Monat, mit dem Lohn seines Landes (P160).</summary>
    int Lohn(int wer);
    /// <summary>Der Kontostand heute. Bei anderen wird erst hier nachgerechnet, was seit dem letzten Mal dazukam (P145).</summary>
    int Konto(int wer);
    /// <summary>Was im Monat übrig bleibt, kann auch weniger als nichts sein.</summary>
    int Ueberschuss(int wer);
    Urlaubsauskunft Urlaub(int wer, DateOnly von, DateOnly bis);
    /// <summary>Hat er dieses Teil, heil und passend? Kennung wie in daten/ausruestung.json.</summary>
    bool Hat(int wer, string teil);
    /// <summary>Was ihm für diese Art von Fahrt an Ausrüstung fehlt, in M.</summary>
    int FehlendeAusruestung(int wer, string ziel, Fahrtart art);

    // ---- Bitten ----
    /// <summary>Bezahlt etwas. Gibt nein und bucht nichts, wenn das Geld nicht reicht.</summary>
    bool Zahle(int wer, int betrag, Zahlgrund wofuer);
    void Bekomme(int wer, int betrag, Einnahme woher);
    /// <summary>Nimmt Urlaub oder kündigt, so wie es <see cref="Urlaub"/> gesagt hat. Gibt nein, wenn es nicht geht.</summary>
    bool NimmFrei(int wer, DateOnly von, DateOnly bis);
}

// Was Thema 6 meldet
public sealed record BerufGewechselt(int Wer, string Alt, string Neu) : Meldung;
/// <summary>Das Konto ist leer. Beim Spieler hält das Spiel an.</summary>
public sealed record GeldAus(int Wer) : Meldung;
/// <param name="FahrtNr">Die Fahrt, für die das Geld ist, 0 wenn es um keine bestimmte geht.</param>
public sealed record VertragGeschlossen(int Wer, Geberart Geber, string Name, int Betrag, int FahrtNr) : Meldung;
public sealed record VertragBeendet(int Wer, Geberart Geber, string Name) : Meldung;
