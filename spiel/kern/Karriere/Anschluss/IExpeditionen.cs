namespace MountainMaster.Kern.Karriere;

public enum Genehmigungsstand : byte
{
    /// <summary>Hier braucht man keine.</summary>
    Unnoetig,
    /// <summary>Man braucht eine und kann sie beantragen.</summary>
    Noetig,
    /// <summary>Das Land ist in dieser Zeit zu.</summary>
    Gesperrt,
}

/// <param name="VorlaufMonate">So früh muss der Antrag da sein (P12, P185).</param>
/// <param name="Preis">M für die ganze Gruppe.</param>
public sealed record Genehmigungsauskunft(Genehmigungsstand Stand, int VorlaufMonate = 0, int Preis = 0, string Land = "");

/// <summary>Anschluss von Thema 5, Expeditionen (WM4.1 bis WM4.4): Einladungen, große Teams, Genehmigungen, Vereine, Staaten, Firmen und Hochträger.</summary>
public interface IExpeditionen
{
    // ---- Fragen ----
    /// <summary>Braucht man für dieses Ziel an diesem Tag eine Genehmigung, und bekäme man sie (P185)?</summary>
    Genehmigungsauskunft Genehmigung(string ziel, DateOnly tag, int leute);
    /// <summary>Hat diese Fahrt ihre Genehmigung oder braucht sie keine?</summary>
    bool DarfLos(int fahrtNr);
    /// <summary>Der Alpenverein oder der Kader, zu dem er gehört, leer ohne (P275, P279).</summary>
    string Verein(int wer);
    /// <summary>Leitet er gerade eine Expedition oder bereitet er eine vor?</summary>
    bool Organisiert(int wer);
    /// <summary>Material, das jemand an diesem Ziel zurückgelassen hat, in kg (P241).</summary>
    double Eingelagert(int wer, string ziel);

    // ---- Bitten ----
    /// <summary>Stellt den Antrag für eine geplante Fahrt. Die Antwort kommt später mit <see cref="GenehmigungEntschieden"/>.</summary>
    void Beantrage(int fahrtNr);
    /// <summary>Lädt jemanden auf eine geplante Fahrt ein (P232). Er antwortet später mit <see cref="Zugesagt"/> oder <see cref="Abgesagt"/>.</summary>
    void LadeEin(int fahrtNr, int wer);
}

// Was Thema 5 meldet
public sealed record Eingeladen(int Wer, int VonWem, int FahrtNr) : Meldung;
/// <summary>Eine große Fahrt steht fest und spricht sich herum.</summary>
public sealed record ExpeditionAngekuendigt(int FahrtNr, string Geber) : Meldung;
public sealed record GenehmigungEntschieden(int FahrtNr, bool Erteilt) : Meldung;
/// <summary>Ein Hochträger ist jetzt ein eigener Bergsteiger (P165).</summary>
public sealed record HochtraegerAufgestiegen(int Wer) : Meldung;
